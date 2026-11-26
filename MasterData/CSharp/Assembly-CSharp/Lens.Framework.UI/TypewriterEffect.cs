using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[RequireComponent(typeof(TextMeshProUGUI))]
public class TypewriterEffect : MonoBehaviour
{
	[Header("Settings")]
	[SerializeField]
	private float typingSpeed = 0.05f;

	private TextMeshProUGUI m_textComponent;

	private Coroutine m_typingCoroutine;

	private bool m_isTyping;

	private RectTransform m_rectTransform;

	private RectTransform m_targetRectTransform;

	private RectTransform m_contentRectTransform;

	private int m_nowLine;

	private float m_normal;

	private bool isRefreshTarget;

	public event Action OnTypingCompleted;

	private void Awake()
	{
		m_textComponent = GetComponent<TextMeshProUGUI>();
		m_rectTransform = GetComponent<RectTransform>();
	}

	public void StartTyping(string content)
	{
		m_textComponent.maxVisibleCharacters = 0;
		if (m_isTyping)
		{
			StopCoroutine(m_typingCoroutine);
		}
		m_textComponent.text = content;
		m_typingCoroutine = StartCoroutine(TypeText());
	}

	public void StartTyping(string content, RectTransform targetRectTransform, RectTransform contentRecRectTransform = null, float normal = 0f)
	{
		isRefreshTarget = true;
		m_targetRectTransform = targetRectTransform;
		m_contentRectTransform = contentRecRectTransform;
		m_normal = normal;
		StartTyping(content);
	}

	private IEnumerator TypeText()
	{
		m_isTyping = true;
		m_textComponent.ForceMeshUpdate();
		yield return null;
		TMP_TextInfo textInfo = m_textComponent.textInfo;
		m_textComponent.maxVisibleCharacters = int.MaxValue;
		m_textComponent.ForceMeshUpdate();
		List<int> list = new List<int>();
		for (int i = 0; i < textInfo.characterCount; i++)
		{
			if (textInfo.characterInfo[i].isVisible)
			{
				list.Add(i);
			}
		}
		m_textComponent.maxVisibleCharacters = 0;
		foreach (int item in list)
		{
			m_textComponent.maxVisibleCharacters = item + 1;
			if (isRefreshTarget)
			{
				RefreshLayoutGroup(textInfo, item + 1);
			}
			yield return new WaitForSecondsRealtime(typingSpeed);
		}
		m_isTyping = false;
		OnTypingCompleted?.Invoke();
	}

	public void SkipTyping()
	{
		if (m_isTyping)
		{
			StopCoroutine(m_typingCoroutine);
			m_textComponent.maxVisibleCharacters = m_textComponent.textInfo.characterCount;
			m_isTyping = false;
			OnTypingCompleted?.Invoke();
		}
	}

	public void ResetMaxCharacter()
	{
		m_textComponent.maxVisibleCharacters = int.MaxValue;
	}

	public void SetTypingSpeed(float speed)
	{
		typingSpeed = speed;
	}

	public void SetCompletedCallback(Action action)
	{
		OnTypingCompleted = action;
	}

	public void RemoveCompletedCallback()
	{
		OnTypingCompleted = null;
	}

	public void OnTypingComplete(bool whetherFinish)
	{
		TMP_TextInfo textInfo = m_textComponent.textInfo;
		RefreshLayoutGroup(textInfo, 0, whetherFinish);
	}

	private void RefreshLayoutGroup(TMP_TextInfo textInfo, int index = 0, bool whetherFinish = false)
	{
		float num = 0f;
		int num2 = 0;
		for (int i = 0; i < textInfo.lineCount; i++)
		{
			TMP_LineInfo tMP_LineInfo = textInfo.lineInfo[i];
			int firstCharacterIndex = tMP_LineInfo.firstCharacterIndex;
			int num3 = firstCharacterIndex + tMP_LineInfo.characterCount;
			if (firstCharacterIndex <= index && index <= num3)
			{
				num2 = i + 1;
				break;
			}
		}
		if (whetherFinish)
		{
			num2 = textInfo.lineCount;
		}
		if (m_nowLine < num2)
		{
			for (int j = 0; j < num2; j++)
			{
				Vector2 min = textInfo.lineInfo[j].lineExtents.min;
				float num4 = textInfo.lineInfo[j].lineExtents.max.y - min.y;
				num += num4;
			}
			if (m_textComponent.alignment == TextAlignmentOptions.Center)
			{
				num += m_textComponent.margin.z + m_textComponent.margin.w;
			}
			m_rectTransform.sizeDelta = new Vector2(m_rectTransform.sizeDelta.x, num);
			if (m_targetRectTransform != null)
			{
				m_targetRectTransform.sizeDelta = new Vector2(m_targetRectTransform.sizeDelta.x, m_normal + num);
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_targetRectTransform);
			}
			if (m_contentRectTransform != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_contentRectTransform);
			}
			m_nowLine = num2;
		}
	}

	public void OnDestroy()
	{
		RemoveCompletedCallback();
	}
}
