using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Lens.Framework.UI;

public class LTextWithUnderline : MonoBehaviour
{
	[Header("组件引用")]
	[SerializeField]
	private LTextMeshProUGUI m_textComponent;

	[SerializeField]
	private LImage m_dotImagePrefab;

	[SerializeField]
	private float m_lineDotSpacing;

	[SerializeField]
	private bool m_autoUpdateDots = true;

	[SerializeField]
	private float m_fixedWidth;

	private List<LImage> m_dotImages = new List<LImage>();

	private RectTransform m_containerRect;

	private bool m_isUpdateScheduled;

	private string m_lastText;

	public void SetText(string txt)
	{
		if (m_textComponent != null)
		{
			m_textComponent.text = txt;
		}
		if (m_autoUpdateDots)
		{
			ForceUpdateDots();
		}
	}

	private void Awake()
	{
		EnsureContainer();
		InitializeTextComponent();
	}

	private void EnsureContainer()
	{
		if (m_containerRect == null)
		{
			InitializeContainer();
		}
	}

	private void InitializeContainer()
	{
		Transform transform = base.transform.Find("DotContainer");
		if (transform != null)
		{
			m_containerRect = transform.GetComponent<RectTransform>();
			if (m_containerRect != null)
			{
				return;
			}
		}
		GameObject gameObject = new GameObject("DotContainer");
		gameObject.transform.SetParent(base.transform, worldPositionStays: false);
		gameObject.transform.SetAsFirstSibling();
		m_containerRect = gameObject.AddComponent<RectTransform>();
		m_containerRect.anchorMin = Vector2.zero;
		m_containerRect.anchorMax = Vector2.one;
		m_containerRect.offsetMin = Vector2.zero;
		m_containerRect.offsetMax = Vector2.zero;
		m_containerRect.pivot = Vector2.zero;
	}

	private void InitializeTextComponent()
	{
		if (m_textComponent == null)
		{
			m_textComponent = GetComponent<LTextMeshProUGUI>();
			if (m_textComponent == null)
			{
				return;
			}
		}
		StartCoroutine(DelayedInitialization());
	}

	private IEnumerator DelayedInitialization()
	{
		yield return new WaitForEndOfFrame();
		if (m_autoUpdateDots)
		{
			SafeUpdateDots();
		}
	}

	private IEnumerator UpdateDotsCoroutine()
	{
		yield return null;
		UpdateDots();
	}

	public void UpdateDots()
	{
		EnsureContainer();
		if (m_dotImagePrefab == null || m_textComponent == null)
		{
			return;
		}
		ClearDots();
		TMP_TextInfo textInfo = m_textComponent.textInfo;
		if (textInfo == null)
		{
			return;
		}
		TMP_LineInfo[] lineInfo = textInfo.lineInfo;
		int lineCount = textInfo.lineCount;
		for (int i = 0; i < lineCount; i++)
		{
			if (lineInfo[i].characterCount != 0)
			{
				float width = lineInfo[i].width;
				CreateDotsForLine(width, i);
			}
		}
	}

	private void CreateDotsForLine(float lineWidth, int lineIndex)
	{
		EnsureContainer();
		if (!(lineWidth <= 0f) && !(m_dotImagePrefab == null))
		{
			float num = m_dotImagePrefab.rectTransform.rect.height;
			if (num <= 0f)
			{
				num = 10f;
			}
			float descender = m_textComponent.textInfo.lineInfo[lineIndex].descender;
			float num2 = m_textComponent.rectTransform.rect.height * m_textComponent.rectTransform.pivot.y;
			float y = descender + m_lineDotSpacing + num2;
			float x = 0f;
			float width = m_textComponent.rectTransform.rect.width;
			switch (m_textComponent.alignment)
			{
			case TextAlignmentOptions.Top:
			case TextAlignmentOptions.Center:
			case TextAlignmentOptions.Bottom:
			case TextAlignmentOptions.Baseline:
			case TextAlignmentOptions.Midline:
				x = (width - lineWidth) * 0.5f;
				break;
			case TextAlignmentOptions.TopRight:
			case TextAlignmentOptions.Right:
			case TextAlignmentOptions.BottomRight:
			case TextAlignmentOptions.BaselineRight:
			case TextAlignmentOptions.MidlineRight:
				x = width - lineWidth;
				break;
			}
			LImage component = AzurAssets.Instantiate(m_dotImagePrefab.gameObject, isAsync: false, m_containerRect).Result.GetComponent<LImage>();
			component.name = $"Dot_{lineIndex}";
			RectTransform rectTransform = component.rectTransform;
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.zero;
			rectTransform.pivot = Vector2.zero;
			if (m_fixedWidth > 0f)
			{
				lineWidth = m_fixedWidth;
			}
			rectTransform.sizeDelta = new Vector2(lineWidth, num);
			rectTransform.anchoredPosition = new Vector2(x, y);
			m_dotImages.Add(component);
		}
	}

	private void ClearDots()
	{
		EnsureContainer();
		m_dotImages.Clear();
		for (int i = 0; i < m_containerRect.childCount; i++)
		{
			Object.Destroy(m_containerRect.GetChild(i).gameObject);
		}
	}

	public void SetDotImagePrefab(LImage prefab)
	{
		m_dotImagePrefab = prefab;
		if (m_autoUpdateDots)
		{
			UpdateDots();
		}
	}

	public void SetLineDotSpacing(float spacing)
	{
		m_lineDotSpacing = spacing;
		if (m_autoUpdateDots)
		{
			UpdateDots();
		}
	}

	public void SetAutoUpdateDots(bool autoUpdate)
	{
		m_autoUpdateDots = autoUpdate;
	}

	public int GetDotCount()
	{
		return m_dotImages.Count;
	}

	public bool GetAutoUpdateDots()
	{
		return m_autoUpdateDots;
	}

	public void SafeUpdateDots()
	{
		if (!m_isUpdateScheduled)
		{
			m_isUpdateScheduled = true;
			StartCoroutine(UpdateDotsCoroutine());
		}
	}

	public void ForceUpdateDots()
	{
		if (m_textComponent != null)
		{
			m_textComponent.ForceMeshUpdate();
			StartCoroutine(ForceUpdateDotsCoroutine());
		}
	}

	private IEnumerator ForceUpdateDotsCoroutine()
	{
		yield return new WaitForEndOfFrame();
		UpdateDots();
	}

	public LTextMeshProUGUI GetTextComponent()
	{
		return m_textComponent;
	}

	public void SetTextComponent(LTextMeshProUGUI textComponent)
	{
		m_textComponent = textComponent;
	}

	private void OnDestroy()
	{
		ClearDots();
	}
}
