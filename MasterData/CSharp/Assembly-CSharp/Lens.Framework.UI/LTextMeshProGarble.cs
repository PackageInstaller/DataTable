using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[ExecuteAlways]
[RequireComponent(typeof(LTextMeshProUGUI))]
public class LTextMeshProGarble : MonoBehaviour, IMeshModifier, ITextMeshProWriterPlay
{
	private const int STATUS_NULL = -1;

	private const int STATUS_WRITER_END = -2;

	private bool isDirty;

	private float m_CurrentTime;

	private int translatedIndex;

	private int lastWriterIndex;

	private string lastTxt;

	private TextPreprocessor textPreprocessor;

	private List<LTextMeshProUGUI> children = new List<LTextMeshProUGUI>();

	private StringBuilder stringBuilder = new StringBuilder();

	[Tooltip("字体大小")]
	public int fontSize = 70;

	[Tooltip("字符间隔")]
	public float characterSpace = 13f;

	[Tooltip("乱码边距")]
	public float padding = 5f;

	[Tooltip("转码速度")]
	public float timeInterval = 0.05f;

	[Tooltip("打字延迟")]
	public float writerDelay = 0.1f;

	public LTextMeshProUGUI mainText { get; set; }

	public List<TextPreprocessor.CustomRichResult> customRichResults { get; set; }

	public string RichLabel => "garble";

	private void Awake()
	{
		translatedIndex = -1;
		mainText = GetComponent<LTextMeshProUGUI>();
		textPreprocessor = mainText.textPreprocessor as TextPreprocessor;
		if (textPreprocessor == null)
		{
			textPreprocessor = new TextPreprocessor();
			mainText.textPreprocessor = textPreprocessor;
		}
		textPreprocessor.AddCustomRichLabel(RichLabel);
	}

	private void OnEnable()
	{
		mainText.OnPreRenderText += PreRender;
	}

	private void OnDisable()
	{
		mainText.OnPreRenderText -= PreRender;
	}

	private void Update()
	{
		if (isDirty)
		{
			isDirty = false;
			GenerateChild();
		}
		else if (translatedIndex >= 0)
		{
			m_CurrentTime += Time.deltaTime;
			if (m_CurrentTime > timeInterval)
			{
				m_CurrentTime = 0f;
				Translate();
			}
		}
		else
		{
			if (translatedIndex != -2)
			{
				return;
			}
			m_CurrentTime += Time.deltaTime;
			if (m_CurrentTime > writerDelay)
			{
				m_CurrentTime = 0f;
				translatedIndex = -1;
				if (TryGetComponent<LTextMeshProWriter>(out var component))
				{
					component.SetPause(pause: false);
				}
			}
		}
	}

	private void GenerateChild()
	{
		translatedIndex = -1;
		customRichResults = textPreprocessor.GetCustomRichResult(RichLabel);
		if (customRichResults == null || customRichResults.Count == 0)
		{
			for (int i = 0; i < children.Count; i++)
			{
				children.get_Item(i).gameObject.SetActive(value: false);
			}
			return;
		}
		for (int j = 0; j < children.Count; j++)
		{
			children.get_Item(j).gameObject.SetActive(j < customRichResults.Count);
		}
		for (int k = 0; k < customRichResults.Count; k++)
		{
			if (k >= children.Count)
			{
				GameObject gameObject = new GameObject(RichLabel, typeof(LTextMeshProUGUI));
				RectTransform rectTransform = gameObject.transform as RectTransform;
				gameObject.layer = 5;
				gameObject.transform.SetParent(mainText.transform, worldPositionStays: false);
				rectTransform.pivot = new Vector2(0.5f, 0.5f);
				rectTransform.localScale = Vector3.one;
				LTextMeshProUGUI component = gameObject.GetComponent<LTextMeshProUGUI>();
				component.font = LTextAssetManager.Instance.GetTMPFont(ETMPFontType.Origin);
				component.color = mainText.color;
				component.enableWordWrapping = false;
				component.StyleCopyFrom(mainText.style);
				children.Add(component);
			}
			children.get_Item(k).alignment = TextAlignmentOptions.MidlineLeft;
			children.get_Item(k).rectTransform.pivot = Vector2.zero;
			children.get_Item(k).fontSize = fontSize;
			children.get_Item(k).characterSpacing = characterSpace;
			LTextMeshProWriter component2 = GetComponent<LTextMeshProWriter>();
			if (component2 == null || !component2.IsPlaying)
			{
				children.get_Item(k).text = GetRandom(customRichResults.get_Item(k).to - customRichResults.get_Item(k).from + 1);
			}
			TextPreprocessor.CustomRichResult customRichResult = customRichResults.get_Item(k);
			TMP_CharacterInfo tMP_CharacterInfo = mainText.textInfo.characterInfo[Math.Max(0, customRichResult.from - 1)];
			RectTransform rectTransform2 = children.get_Item(k).rectTransform;
			rectTransform2.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, tMP_CharacterInfo.topRight.y - tMP_CharacterInfo.bottomRight.y);
			rectTransform2.localPosition = new Vector3(tMP_CharacterInfo.bottomRight.x + padding, tMP_CharacterInfo.bottomRight.y, 0f);
		}
	}

	private void Translate()
	{
		TMP_TextInfo textInfo = mainText.textInfo;
		LTextMeshProUtilty.SetCharacterAlpha(textInfo, translatedIndex, 1f);
		mainText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
		for (int i = 0; i < customRichResults.Count; i++)
		{
			LTextMeshProUGUI lTextMeshProUGUI = children.get_Item(i);
			int num = customRichResults.get_Item(i).from;
			int to = customRichResults.get_Item(i).to;
			if (translatedIndex < num)
			{
				lTextMeshProUGUI.text = GetRandom(lTextMeshProUGUI.text.Length);
				continue;
			}
			if (translatedIndex > to)
			{
				lTextMeshProUGUI.text = string.Empty;
				continue;
			}
			lTextMeshProUGUI.text = GetRandom(to - translatedIndex);
			TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[Math.Max(0, translatedIndex)];
			lTextMeshProUGUI.rectTransform.localPosition = new Vector3(tMP_CharacterInfo.bottomRight.x + padding, lTextMeshProUGUI.rectTransform.localPosition.y, 0f);
			if (translatedIndex < to)
			{
				translatedIndex++;
				continue;
			}
			translatedIndex = -2;
			customRichResults.RemoveAt(i);
			lTextMeshProUGUI.gameObject.SetActive(value: false);
		}
	}

	private string GetRandom(int length)
	{
		stringBuilder.Clear();
		for (int i = 0; i < length; i++)
		{
			stringBuilder.Append((char)(65 + UnityEngine.Random.Range(0, 26)));
		}
		return stringBuilder.ToString();
	}

	public void PreRender(TMP_TextInfo textInfo)
	{
		if (mainText.text == lastTxt)
		{
			return;
		}
		lastTxt = mainText.text;
		customRichResults = textPreprocessor.GetCustomRichResult(RichLabel);
		for (int i = 0; i < customRichResults.Count; i++)
		{
			TextPreprocessor.CustomRichResult customRichResult = customRichResults.get_Item(i);
			for (int j = customRichResult.from; j <= customRichResult.to; j++)
			{
				if (j < textInfo.characterInfo.Length)
				{
					LTextMeshProUtilty.SetCharacterAlpha(textInfo, j, 0f);
				}
			}
		}
		mainText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
	}

	public void ModifyMesh(Mesh mesh)
	{
	}

	public void ModifyMesh(VertexHelper verts)
	{
		LTextMeshProWriter component = GetComponent<LTextMeshProWriter>();
		if (component == null || !component.IsPlaying)
		{
			isDirty = true;
		}
	}

	public void OnStartPlay(LTextMeshProWriter writer)
	{
		for (int i = 0; i < customRichResults.Count; i++)
		{
			if (i >= 0 && i < children.Count)
			{
				children.get_Item(i).text = string.Empty;
			}
		}
		translatedIndex = -1;
		lastWriterIndex = -1;
	}

	public void OnPlay(LTextMeshProWriter writer)
	{
		int num = (int)(writer.CurrentTime / writer.timeInterval);
		for (int i = 0; i < customRichResults.Count; i++)
		{
			if (i >= children.Count)
			{
				continue;
			}
			LTextMeshProUGUI lTextMeshProUGUI = children.get_Item(i);
			int num2 = customRichResults.get_Item(i).from;
			int to = customRichResults.get_Item(i).to;
			if (lTextMeshProUGUI == null)
			{
				continue;
			}
			if (num2 > num)
			{
				lTextMeshProUGUI.text = string.Empty;
			}
			else
			{
				if (num > to)
				{
					continue;
				}
				TMP_TextInfo textInfo = mainText.textInfo;
				for (int j = num2; j <= to; j++)
				{
					LTextMeshProUtilty.SetCharacterAlpha(textInfo, j, 0f);
				}
				if (num != lastWriterIndex)
				{
					lastWriterIndex = num;
					lTextMeshProUGUI.text = GetRandom(num - num2 + 1);
					if (num == to)
					{
						writer.SetWriteTo(num + 1);
						writer.SetPause(pause: true);
						translatedIndex = num2;
					}
				}
			}
		}
	}

	public void OnStopPlay(LTextMeshProWriter writer)
	{
		if (customRichResults == null)
		{
			return;
		}
		for (int i = 0; i < customRichResults.Count; i++)
		{
			if (i < children.Count)
			{
				children.get_Item(i).text = string.Empty;
			}
		}
	}
}
