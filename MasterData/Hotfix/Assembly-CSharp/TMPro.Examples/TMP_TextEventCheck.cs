using UnityEngine;

namespace TMPro.Examples;

public class TMP_TextEventCheck : MonoBehaviour
{
	public TMP_TextEventHandler TextEventHandler;

	private TMP_Text m_TextComponent;

	private void OnEnable()
	{
		if (TextEventHandler != null)
		{
			m_TextComponent = TextEventHandler.GetComponent<TMP_Text>();
			TextEventHandler.onCharacterSelection.AddListener(OnCharacterSelection);
			TextEventHandler.onSpriteSelection.AddListener(OnSpriteSelection);
			TextEventHandler.onWordSelection.AddListener(OnWordSelection);
			TextEventHandler.onLineSelection.AddListener(OnLineSelection);
			TextEventHandler.onLinkSelection.AddListener(OnLinkSelection);
		}
	}

	private void OnDisable()
	{
		if (TextEventHandler != null)
		{
			TextEventHandler.onCharacterSelection.RemoveListener(OnCharacterSelection);
			TextEventHandler.onSpriteSelection.RemoveListener(OnSpriteSelection);
			TextEventHandler.onWordSelection.RemoveListener(OnWordSelection);
			TextEventHandler.onLineSelection.RemoveListener(OnLineSelection);
			TextEventHandler.onLinkSelection.RemoveListener(OnLinkSelection);
		}
	}

	private void OnCharacterSelection(char c, int index)
	{
	}

	private void OnSpriteSelection(char c, int index)
	{
	}

	private void OnWordSelection(string word, int firstCharacterIndex, int length)
	{
	}

	private void OnLineSelection(string lineText, int firstCharacterIndex, int length)
	{
	}

	private void OnLinkSelection(string linkID, string linkText, int linkIndex)
	{
		if (m_TextComponent != null)
		{
			_ = ref m_TextComponent.textInfo.linkInfo[linkIndex];
		}
	}
}
