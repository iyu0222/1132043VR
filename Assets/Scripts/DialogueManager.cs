using System.Collections;
using UnityEngine;
using TMPro;

[System.Serializable]
public class DialogueLine
{
    public string speaker;
    [TextArea(2, 4)] public string text;
}

public class DialogueManager : MonoBehaviour
{
    [Header("Dialogue")]
    public DialogueLine[] lines;
    public float typingSpeed = 0.03f;

    [Header("UI")]
    public GameObject dialoguePanel;
    public TMP_Text speakerText;
    public TMP_Text dialogueText;
    public TMP_Text nextButtonText;
    public GameObject talkButton;

    [Header("NPC Interaction")]
    public Transform player;
    public Transform npc;
    public Animator npcAnimator;
    public float interactionDistance = 2f;
    public bool autoStartWhenNear = true;
    public string talkingParameter = "IsTalking";

    private int index = 0;
    private bool typing = false;
    private bool isDialogueActive = false;
    private bool isPlayerNear = false;
    private bool hasTalkingParameter = false;

    void Start()
    {
        if (player == null || npc == null)
            Debug.LogWarning("DialogueManager: Player or Npc is not assigned, so distance is not checked.", this);

        if (npcAnimator != null)
        {
            foreach (AnimatorControllerParameter p in npcAnimator.parameters)
            {
                if (p.name == talkingParameter && p.type == AnimatorControllerParameterType.Bool)
                    hasTalkingParameter = true;
            }
        }

        dialoguePanel.SetActive(false);
        isPlayerNear = CheckPlayerNear();

        if (isPlayerNear && autoStartWhenNear)
            StartDialogue();
        else
            UpdateTalkButton();
    }

    void Update()
    {
        bool near = CheckPlayerNear();
        if (near == isPlayerNear)
            return;

        isPlayerNear = near;

        if (isPlayerNear)
        {
            if (autoStartWhenNear)
                StartDialogue();
            else
                UpdateTalkButton();
        }
        else
        {
            CloseDialogue();
        }
    }

    bool CheckPlayerNear()
    {
        if (player == null || npc == null)
            return true;

        Vector3 offset = player.position - npc.position;
        offset.y = 0f;
        return offset.magnitude <= interactionDistance;
    }

    public void StartDialogue()
    {
        if (!isPlayerNear || isDialogueActive)
            return;

        if (lines == null || lines.Length == 0)
            return;

        index = 0;
        isDialogueActive = true;

        dialoguePanel.SetActive(true);
        talkButton.SetActive(false);
        SetTalking(true);

        ShowLine();
    }

    public void Next()
    {
        if (!isDialogueActive)
            return;

        if (typing)
        {
            StopAllCoroutines();
            dialogueText.maxVisibleCharacters = 99999;
            typing = false;
            return;
        }

        index++;

        if (index < lines.Length)
            ShowLine();
        else
            CloseDialogue();
    }

    void ShowLine()
    {
        speakerText.text = lines[index].speaker;
        dialogueText.text = lines[index].text;
        nextButtonText.text = index == lines.Length - 1 ? "Close" : "Next";

        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        typing = true;

        dialogueText.maxVisibleCharacters = 0;
        dialogueText.ForceMeshUpdate();
        int total = dialogueText.textInfo.characterCount;

        for (int i = 0; i <= total; i++)
        {
            dialogueText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(typingSpeed);
        }

        typing = false;
    }

    public void CloseDialogue()
    {
        StopAllCoroutines();
        typing = false;
        isDialogueActive = false;

        dialoguePanel.SetActive(false);
        SetTalking(false);
        UpdateTalkButton();
    }

    void UpdateTalkButton()
    {
        talkButton.SetActive(isPlayerNear && !isDialogueActive);
    }

    void SetTalking(bool talking)
    {
        if (npcAnimator != null && hasTalkingParameter)
            npcAnimator.SetBool(talkingParameter, talking);
    }
}
