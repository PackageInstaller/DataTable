using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/TextMeshPro/NovelText")]
public class TextMeshProNovelText : MonoBehaviour
{
	private float delay;

	[SerializeField]
	private TextMeshProRuby rubyPrefab;

	[SerializeField]
	private bool remakeLargeRuby = true;

	[SerializeField]
	private bool debugLogError = true;

	[SerializeField]
	private bool checkOverFlow = true;

	[SerializeField]
	private bool checkOverFlowInEditor;

	private TMP_Text textMeshPro;

	private List<TextMeshProRubyInfo> rubyInfoList = new List<TextMeshProRubyInfo>();

	private List<TextMeshProRuby> rubyObjectList = new List<TextMeshProRuby>();

	private bool CanStartFade;

	private UguiTextFadeTMP Fade;

	private bool RemakeLargeRuby => remakeLargeRuby;

	private bool DebugLogError => debugLogError;

	private bool CheckOverFlow => checkOverFlow;

	private bool CheckOverFlowInEditor => checkOverFlowInEditor;

	public TMP_Text TextMeshPro => LHNGKALMHLN.MCJFCCOOKJM(this, ref textMeshPro);

	public int MaxVisibleCharacters
	{
		get
		{
			return TextMeshPro.maxVisibleCharacters;
		}
		set
		{
			if (TextMeshPro.maxVisibleCharacters != value)
			{
				TextMeshPro.maxVisibleCharacters = value;
				UpdateVisibleIndex();
			}
		}
	}

	public Color Color
	{
		get
		{
			return TextMeshPro.color;
		}
		set
		{
			TextMeshPro.color = value;
			foreach (TextMeshProRuby rubyObject in RubyObjectList)
			{
				rubyObject.SetColor(value);
			}
		}
	}

	public Vector3 CurrentEndPosition
	{
		get
		{
			if (HasChanged)
			{
				ForceUpdate();
			}
			int num = TextMeshPro.maxVisibleCharacters - 1;
			TMP_TextInfo textInfo = TextMeshPro.textInfo;
			int num2 = textInfo.characterInfo.Length;
			if (num < 0 || num2 <= num)
			{
				Debug.LogFormat("index={0} len={1} ", num, num2);
				return TextMeshPro.rectTransform.anchoredPosition3D;
			}
			TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[num];
			TMP_LineInfo tMP_LineInfo = textInfo.lineInfo[tMP_CharacterInfo.lineNumber];
			Vector3 bottomRight = tMP_CharacterInfo.bottomRight;
			bottomRight.y = tMP_LineInfo.baseline;
			return bottomRight;
		}
	}

	private TextData TextData { get; set; }

	private List<TextMeshProRubyInfo> RubyInfoList => rubyInfoList;

	private List<TextMeshProRuby> RubyObjectList => rubyObjectList;

	private bool HasChanged { get; set; }

	private bool Speed { get; set; }

	public void ClearDelay()
	{
		delay = 0f;
	}

	public void SetNovelTextData(TextData textData, int length)
	{
		delay = 0f;
		TextData = textData;
		HasChanged = true;
	}

	public void SetText(string text)
	{
		delay = 0f;
		TextData = new TextData(text);
		HasChanged = true;
	}

	public void SetDelayNovelTextData(TextData textData, float delay = 0f)
	{
		TextMeshPro.text = "";
		if ((bool)Fade)
		{
			Fade.enabled = false;
		}
		TextData = textData;
		this.delay = delay;
		HasChanged = true;
	}

	public void SetDelayText(string text, float delay = 0f)
	{
		TextMeshPro.text = "";
		if ((bool)Fade)
		{
			Fade.enabled = false;
		}
		TextData = new TextData(text);
		this.delay = delay;
		HasChanged = true;
	}

	public void Clear()
	{
		SetNovelTextData(TextData.Empty, 0);
	}

	private void Awake()
	{
		Fade = GetComponent<UguiTextFadeTMP>();
	}

	private void Update()
	{
		if (HasChanged)
		{
			ForceUpdate();
		}
	}

	public void ForceUpdate(bool ignoreActiveState = false)
	{
		if (TextData == null || delay > 0f)
		{
			delay -= Time.deltaTime;
			return;
		}
		ForceUpdateSub(ignoreActiveState, remakingLargeRuby: false);
		if (CheckRemakeRuby())
		{
			ForceUpdateSub(ignoreActiveState, remakingLargeRuby: true);
		}
		HasChanged = false;
	}

	private bool CheckRemakeRuby()
	{
		if (!RemakeLargeRuby)
		{
			return false;
		}
		foreach (TextMeshProRubyInfo rubyInfo in RubyInfoList)
		{
			if (rubyInfo.RemakeCspace > 0f)
			{
				return true;
			}
		}
		return false;
	}

	private void ForceUpdateSub(bool ignoreActiveState, bool remakingLargeRuby)
	{
		string text = MakeTextMeshProString(remakingLargeRuby);
		if (Fade != null)
		{
			TextMeshPro.text = "";
			TextMeshPro.ForceMeshUpdate(ignoreActiveState);
			MakeRubyTextObjects();
			Fade.enabled = true;
			Fade.ACFNDJNNABB(text);
		}
		else
		{
			TextMeshPro.text = text;
			TextMeshPro.ForceMeshUpdate(ignoreActiveState);
			MakeRubyTextObjects();
		}
	}

	private string MakeTextMeshProString(bool remakingLargeRuby)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (remakingLargeRuby)
		{
			List<TextMeshProRubyInfo> list = new List<TextMeshProRubyInfo>();
			list.AddRange(RubyInfoList);
			MakeTextMeshProString(stringBuilder, remakingLargeRuby, list);
		}
		else
		{
			MakeTextMeshProString(stringBuilder, remakingLargeRuby, null);
		}
		return stringBuilder.ToString();
	}

	private void MakeTextMeshProString(StringBuilder builder, bool remakingLargeRuby, List<TextMeshProRubyInfo> oldRubyList)
	{
		RubyInfoList.Clear();
		TextMeshProRubyInfo textMeshProRubyInfo = null;
		int num = 0;
		int num2 = 0;
		foreach (IParsedTextData parsedData in TextData.ParsedText.ParsedDataList)
		{
			if (parsedData is CharData)
			{
				CharData charData = parsedData as CharData;
				if (TextData.CharList.get_Item(num) != charData)
				{
					Debug.LogError("テキストの解析が失敗しています");
					continue;
				}
				CharData.CustomCharaInfo customInfo = charData.CustomInfo;
				if (!customInfo.IsEmoji && !customInfo.IsDash)
				{
					builder.Append(charData.Char);
					num2++;
				}
				num++;
			}
			else
			{
				if (!(parsedData is TagData))
				{
					continue;
				}
				TagData tagData = parsedData as TagData;
				if (!tagData.IgnoreTagString)
				{
					builder.Append(tagData.TagString);
				}
				switch (tagData.TagName)
				{
				case "ruby":
					textMeshProRubyInfo = new TextMeshProRubyInfo(tagData.TagArg, num2, isEmphasis: false);
					builder.Append("<nobr>");
					if (remakingLargeRuby)
					{
						int num4 = RubyInfoList.Count;
						if (num4 >= oldRubyList.Count)
						{
							Debug.LogErrorFormat("Ramke Ruby error index={0} oldRubyList.Count={1}", num4, oldRubyList.Count);
							num4 = oldRubyList.Count - 1;
						}
						float remakeCspace = oldRubyList.get_Item(num4).RemakeCspace;
						builder.Append("<space=").Append(remakeCspace).Append(">");
						builder.Append("<cspace=").Append(remakeCspace).Append(">");
					}
					break;
				case "/ruby":
					if (remakingLargeRuby)
					{
						int num5 = RubyInfoList.Count;
						if (num5 >= oldRubyList.Count)
						{
							Debug.LogErrorFormat("Ramke Ruby error index={0} oldRubyList.Count={1}", num5, oldRubyList.Count);
							num5 = oldRubyList.Count - 1;
						}
						float remakeCspace2 = oldRubyList.get_Item(num5).RemakeCspace;
						builder.Append("</cspace>");
						builder.Append("<space=").Append(remakeCspace2).Append(">");
					}
					textMeshProRubyInfo.SetEndIndex(num2 - 1);
					RubyInfoList.Add(textMeshProRubyInfo);
					builder.Append("</nobr>");
					break;
				case "em":
					textMeshProRubyInfo = new TextMeshProRubyInfo(tagData.TagArg, num2, isEmphasis: true);
					break;
				case "/em":
				{
					int beginIndex = textMeshProRubyInfo.BeginIndex;
					int num3 = num2 - 1;
					string ruby = textMeshProRubyInfo.Ruby;
					for (int i = beginIndex; i <= num3; i++)
					{
						RubyInfoList.Add(new TextMeshProRubyInfo(ruby, i, i));
					}
					break;
				}
				}
			}
		}
	}

	private void MakeRubyTextObjects()
	{
		foreach (TextMeshProRuby rubyObject in RubyObjectList)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(rubyObject.gameObject);
			}
			else
			{
				Object.DestroyImmediate(rubyObject.gameObject);
			}
		}
		RubyObjectList.Clear();
		TMP_TextInfo textInfo = TextMeshPro.textInfo;
		foreach (TextMeshProRubyInfo rubyInfo in RubyInfoList)
		{
			AddRubyTextObject(textInfo, rubyInfo);
		}
		UpdateVisibleIndex();
		HasChanged = false;
	}

	private void UpdateVisibleIndex()
	{
		if (RubyObjectList.Count <= 0)
		{
			return;
		}
		int visibleIndex = TextMeshPro.maxVisibleCharacters - 1;
		foreach (TextMeshProRuby rubyObject in RubyObjectList)
		{
			rubyObject.SetVisibleIndex(visibleIndex);
		}
	}

	private void AddRubyTextObject(TMP_TextInfo textInfo, TextMeshProRubyInfo rubyInfo)
	{
		if (string.IsNullOrEmpty(rubyInfo.Ruby) || rubyPrefab == null)
		{
			return;
		}
		int num = textInfo.characterInfo.Length;
		if (rubyInfo.BeginIndex >= num || rubyInfo.EndIndex >= num)
		{
			Debug.LogError("RubyIndex Error");
			return;
		}
		GameObject gameObject = LHNGKALMHLN.JHJLOGNEDBN(transform, rubyPrefab.gameObject);
		gameObject.hideFlags = HideFlags.DontSave;
		TextMeshProRuby component = gameObject.GetComponent<TextMeshProRuby>();
		component.Init(textInfo, rubyInfo, GetPivotOffset());
		if (component.RubyWidth > component.TextWidth)
		{
			int num2 = rubyInfo.EndIndex - rubyInfo.BeginIndex + 1 + 1;
			float remakeCspace = (component.RubyWidth - component.TextWidth) / (float)num2 + TextMeshPro.characterSpacing;
			rubyInfo.RemakeCspace = remakeCspace;
		}
		RubyObjectList.Add(component);
	}

	private Vector2 GetPivotOffset()
	{
		if (TextMeshPro.transform is RectTransform)
		{
			RectTransform obj = TextMeshPro.transform as RectTransform;
			Rect rect = obj.rect;
			Vector2 pivot = obj.pivot;
			float x = (pivot.x - 0.5f) * rect.width;
			float y = (pivot.y - 0.5f) * rect.height;
			return new Vector2(x, y);
		}
		return Vector2.zero;
	}

	internal bool TryCheckCaracterCount(string text, out int count, out string errorString)
	{
		SetText(text);
		if (!CheckOverFlowInEditor)
		{
			count = TextData.CharList.Count;
			errorString = "";
			return true;
		}
		ForceUpdate(ignoreActiveState: true);
		if (!TextMeshPro.isTextOverflowing)
		{
			count = TextMeshPro.textInfo.characterCount;
			errorString = "";
			return true;
		}
		int firstOverflowCharacterIndex = TextMeshPro.firstOverflowCharacterIndex;
		int length = text.Length;
		count = length - firstOverflowCharacterIndex;
		if (length <= firstOverflowCharacterIndex || firstOverflowCharacterIndex + count - 1 > length)
		{
			errorString = $"Index over overflowIndex={firstOverflowCharacterIndex} len={length} count ={count}";
			Debug.LogError(errorString);
		}
		else
		{
			errorString = $"Index over overflowIndex={firstOverflowCharacterIndex} len={length} count ={count}";
			errorString = errorString + text.Substring(0, firstOverflowCharacterIndex) + TextParserBase.AddTag(text.Substring(firstOverflowCharacterIndex, count - 1), "color", "red");
		}
		return false;
	}
}
