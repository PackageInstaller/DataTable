using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[ExecuteAlways]
[RequireComponent(typeof(LTextMeshProUGUI))]
public class LTextMeshProRuby : MonoBehaviour, ITextPreprocessor, IMeshModifier, ITextMeshProWriterPlay
{
	[Header("Ruby Prefab Settings")]
	public LTextMeshProUGUI rubyPrefab;

	public float offsetY = 20f;

	private bool isDirty;

	private string lastTxt;

	private StringBuilder stringBuilder;

	private LTextMeshProUGUI _mainText;

	private TextPreprocessor textPreprocessor;

	private List<LTextMeshProUGUI> _activeRubies = new List<LTextMeshProUGUI>();

	private List<TextPreprocessor.CustomRichResult> customRichResults = new List<TextPreprocessor.CustomRichResult>();

	public int Count => customRichResults.Count;

	protected void Awake()
	{
		_mainText = GetComponent<LTextMeshProUGUI>();
		textPreprocessor = _mainText.textPreprocessor as TextPreprocessor;
		if (textPreprocessor == null)
		{
			textPreprocessor = new TextPreprocessor();
			_mainText.textPreprocessor = textPreprocessor;
		}
		textPreprocessor.AddCustomRichLabel("ruby");
		textPreprocessor.AddPreprocessor(this);
	}

	public LTextMeshProUGUI GetRubyTextMeshPro(int index)
	{
		if (index < 0 || index >= _activeRubies.Count)
		{
			return null;
		}
		return _activeRubies.get_Item(index);
	}

	public Vector2Int GetRubyPosition(int index)
	{
		if (customRichResults == null || index < 0 || index >= customRichResults.Count)
		{
			return Vector2Int.zero;
		}
		return new Vector2Int(customRichResults.get_Item(index).from, customRichResults.get_Item(index).to);
	}

	public string PreprocessText(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		customRichResults = textPreprocessor.GetCustomRichResult("ruby");
		if (customRichResults == null || customRichResults.Count == 0)
		{
			return text;
		}
		if (stringBuilder == null)
		{
			stringBuilder = new StringBuilder();
		}
		else
		{
			stringBuilder.Clear();
		}
		int num = 0;
		for (int i = 0; i < customRichResults.Count; i++)
		{
			TextPreprocessor.CustomRichResult customRichResult = customRichResults.get_Item(i);
			int length = customRichResult.originTo - customRichResult.originFrom + 1;
			stringBuilder.Append(text, num, customRichResult.originFrom - num);
			string text2 = text.Substring(customRichResult.originFrom, length);
			float x = _mainText.GetPreferredValues(text2).x;
			float x2 = rubyPrefab.GetPreferredValues(customRichResult.option).x;
			float num2 = 0f;
			if (x2 > x)
			{
				num2 = (x2 - x) / 2f;
			}
			if (num2 > 0f)
			{
				stringBuilder.Append($"\u200b<nobr><space={num2}>");
			}
			else
			{
				stringBuilder.Append("<nobr>");
			}
			stringBuilder.Append(text2);
			if (num2 > 0f)
			{
				stringBuilder.Append($"<space={num2}></nobr>");
			}
			else
			{
				stringBuilder.Append("</nobr>");
			}
			num = customRichResult.originTo + 1;
		}
		if (num < text.Length)
		{
			stringBuilder.Append(text, num, text.Length - num);
		}
		return stringBuilder.ToString();
	}

	public void GenerateRubyOverlays()
	{
		if (_mainText.text == lastTxt)
		{
			return;
		}
		if (customRichResults == null || customRichResults.Count == 0)
		{
			for (int i = 0; i < _activeRubies.Count; i++)
			{
				_activeRubies.get_Item(i).gameObject.SetActive(value: false);
			}
		}
		lastTxt = _mainText.text;
		for (int j = 0; j < _activeRubies.Count; j++)
		{
			_activeRubies.get_Item(j).gameObject.SetActive(j < customRichResults.Count);
		}
		TMP_TextInfo textInfo = _mainText.textInfo;
		for (int k = 0; k < customRichResults.Count; k++)
		{
			TextPreprocessor.CustomRichResult customRichResult = customRichResults.get_Item(k);
			float num = float.MaxValue;
			float num2 = float.MinValue;
			float num3 = float.MinValue;
			bool flag = false;
			int num4 = -1;
			for (int l = 0; l < textInfo.characterInfo.Length; l++)
			{
				TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[l];
				if (tMP_CharacterInfo.isVisible)
				{
					num4++;
					if (num4 > customRichResult.to)
					{
						break;
					}
					if (num4 >= customRichResult.from)
					{
						num = Mathf.Min(num, tMP_CharacterInfo.bottomLeft.x);
						num2 = Mathf.Max(num2, tMP_CharacterInfo.bottomRight.x);
						num3 = Mathf.Max(num3, tMP_CharacterInfo.topLeft.y);
						flag = true;
					}
				}
			}
			if (flag)
			{
				float x = (num + num2) / 2f;
				Vector3 localPosition = new Vector3(x, num3 + offsetY, 0f);
				LTextMeshProUGUI orCreateRuby = GetOrCreateRuby(k);
				orCreateRuby.text = customRichResult.option;
				orCreateRuby.rectTransform.localPosition = localPosition;
				if (GetComponent<LTextMeshProWriter>() != null)
				{
					orCreateRuby.ForceMeshUpdate();
					orCreateRuby.SetAllCharactersAlpha(0);
				}
			}
		}
	}

	private LTextMeshProUGUI GetOrCreateRuby(int index)
	{
		if (index < _activeRubies.Count)
		{
			return _activeRubies.get_Item(index);
		}
		LTextMeshProUGUI lTextMeshProUGUI = Object.Instantiate(rubyPrefab, _mainText.transform);
		lTextMeshProUGUI.rectTransform.pivot = new Vector2(0.5f, 0f);
		_activeRubies.Add(lTextMeshProUGUI);
		return lTextMeshProUGUI;
	}

	private void LateUpdate()
	{
		if (isDirty)
		{
			GenerateRubyOverlays();
			isDirty = false;
		}
	}

	public void ModifyMesh(Mesh mesh)
	{
	}

	public void ModifyMesh(VertexHelper verts)
	{
		isDirty = true;
	}

	public void OnStartPlay(LTextMeshProWriter writer)
	{
		for (int i = 0; i < customRichResults.Count; i++)
		{
			if (i >= 0 && i < _activeRubies.Count)
			{
				_activeRubies.get_Item(i).SetAllCharactersAlpha(0);
			}
		}
	}

	public void OnPlay(LTextMeshProWriter writer)
	{
		int num = (int)(writer.CurrentTime / writer.timeInterval);
		for (int i = 0; i < customRichResults.Count; i++)
		{
			if (i < 0 || i >= _activeRubies.Count)
			{
				continue;
			}
			LTextMeshProUGUI lTextMeshProUGUI = _activeRubies.get_Item(i);
			int num2 = customRichResults.get_Item(i).from;
			int to = customRichResults.get_Item(i).to;
			if (!(lTextMeshProUGUI == null) && num2 <= num)
			{
				TMP_TextInfo textInfo = lTextMeshProUGUI.textInfo;
				float num3 = (float)(to - num2 + 1) * writer.timeInterval;
				float deltaTime = writer.CurrentTime - (float)(num2 - 1) * writer.timeInterval;
				for (int j = 0; j < textInfo.characterCount; j++)
				{
					writer.SetCharacterAlpha(textInfo, j, deltaTime, num3 / (float)textInfo.characterCount);
				}
				lTextMeshProUGUI.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
			}
		}
	}

	public void OnStopPlay(LTextMeshProWriter writer)
	{
		for (int i = 0; i < customRichResults.Count; i++)
		{
			if (i >= 0 && i < _activeRubies.Count)
			{
				_activeRubies.get_Item(i).SetAllCharactersAlpha(1);
			}
		}
	}
}
