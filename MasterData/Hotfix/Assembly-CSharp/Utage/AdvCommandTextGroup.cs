using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using LogEngine;
using UnityEngine;

namespace Utage;

public class AdvCommandTextGroup : AdvCommandWithDelayBase
{
	public class TextItem
	{
		public string Text = "";

		public int TextSize = 24;

		public float OffsetX;

		public float OffsetY;

		public float Rotation;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public AdvGraphicObjectTextGroup textGroup;

		public AdvCommandTextGroup _003C_003E4__this;

		public AdvScenarioThread thread;

		public _003C_003Ec__DisplayClass13_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003COnStart_003Eb__0(Timer x)
		{
			textGroup.Load(_003C_003E4__this._textList, _003C_003E4__this._fadeInTime);
			_003C_003E4__this.OnComplete(thread);
		}
	}

	private readonly string _layer;

	private readonly string _textGroupId;

	private readonly Vector2 _groupPosition;

	private readonly float _scale;

	private readonly string _rawTextListStr;

	private List<TextItem> _textList = new List<TextItem>();

	private readonly float _fadeInTime;

	private readonly float _delay;

	public AdvCommandTextGroup(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		_textGroupId = ParseCell<string>(AdvColumnName.Arg1);
		float val = 0f;
		float val2 = 0f;
		TryParseCell<float>(AdvColumnName.Arg2, out val);
		TryParseCell<float>(AdvColumnName.Arg3, out val2);
		_groupPosition = new Vector2(val, val2);
		_scale = ParseCellOptional(AdvColumnName.Arg4, 1f);
		_rawTextListStr = ParseCellOptional(AdvColumnName.Arg5, string.Empty);
		_fadeInTime = ParseCellOptional(AdvColumnName.Arg6, 0f);
		_delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
		_layer = ParseCellOptional(AdvColumnName.Arg8, "物品中");
		ParseTextList(_rawTextListStr);
		LoggerHelper.InfoFormat("[AdvCommandTextGroup] groupId={0}, position=({1},{2}), scale={3}, fadeInTime={4}, delay={5}, layer={6}, textCount={7}", _textGroupId, _groupPosition.x, _groupPosition.y, _scale, _fadeInTime, _delay, _layer, _textList.Count);
		LoggerHelper.InfoFormat(BuildTextListDebugString());
	}

	private string BuildTextListDebugString()
	{
		if (_textList == null || _textList.Count == 0)
		{
			return "<empty>";
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < _textList.Count; i++)
		{
			TextItem textItem = _textList.get_Item(i);
			stringBuilder.AppendFormat("[{0}] id={1}, offset=({2},{3}), rot={4}", i, textItem.Text, textItem.OffsetX, textItem.OffsetY, textItem.Rotation);
			if (i < _textList.Count - 1)
			{
				stringBuilder.AppendLine();
			}
		}
		return stringBuilder.ToString();
	}

	private void ParseTextList(string raw)
	{
		_textList.Clear();
		if (string.IsNullOrEmpty(raw))
		{
			return;
		}
		string[] array = raw.Split(';');
		foreach (string text in array)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				continue;
			}
			string[] array2 = text.Split(',');
			if (array2.Length < 3)
			{
				continue;
			}
			string text2 = array2[0];
			if (int.TryParse(array2[0], out var result))
			{
				LLFBLBLFAAI dataById = LKPKEOCIFAI.AENIHOLPBII.GetDataById(result, ignoreEmpty: true);
				if (dataById != null)
				{
					text2 = dataById.HNDLKEIBMHO.EFBNCCHMFCE;
				}
			}
			TextItem item = new TextItem
			{
				Text = text2,
				OffsetX = ParseFloat(array2, 1),
				OffsetY = ParseFloat(array2, 2),
				Rotation = ((array2.Length > 3) ? ParseFloat(array2, 3) : 0f)
			};
			_textList.Add(item);
		}
		Debug.Log($"[AdvCommandTextGroup] Parsed {_textList.Count} text items.");
	}

	private float ParseFloat(string[] parts, int index)
	{
		if (index >= parts.Length)
		{
			return 0f;
		}
		float.TryParse(parts[index], out var result);
		return result;
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals12 = new _003C_003Ec__DisplayClass13_0();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.thread = thread;
		AdvGraphicLayer advGraphicLayer = engine.GraphicManager.FindLayer(_layer);
		if (advGraphicLayer == null)
		{
			Debug.LogError("未能找到Layer(" + _layer + ")");
			return;
		}
		AdvGraphicObject advGraphicObject = engine.GraphicManager.FindObject(_textGroupId);
		if (advGraphicObject == null)
		{
			AdvGraphicInfo grapic = new AdvGraphicInfo("Text", _textGroupId, "TextGroup");
			advGraphicObject = advGraphicLayer.GetObjectCreateIfMissing(_textGroupId, grapic);
		}
		CS_0024_003C_003E8__locals12.textGroup = advGraphicObject.TargetObject as AdvGraphicObjectTextGroup;
		CS_0024_003C_003E8__locals12.textGroup.transform.localPosition = _groupPosition;
		CS_0024_003C_003E8__locals12.textGroup.transform.localScale = Vector3.one * _scale;
		if (_delay > 0f)
		{
			Timer = advGraphicObject.gameObject.AddComponent<Timer>();
			Timer.AutoDestroy = true;
			Timer.StartTimer(0f, unscaled: false, null, null, (Timer x) =>
			{
				CS_0024_003C_003E8__locals12.textGroup.Load(CS_0024_003C_003E8__locals12._003C_003E4__this._textList, CS_0024_003C_003E8__locals12._003C_003E4__this._fadeInTime);
				CS_0024_003C_003E8__locals12._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals12.thread);
			}, _delay);
		}
		else
		{
			CS_0024_003C_003E8__locals12.textGroup.Load(_textList, _fadeInTime);
			OnComplete(CS_0024_003C_003E8__locals12.thread);
		}
	}

	protected override void OnSkip(AdvEngine engine)
	{
		if (Timer != null)
		{
			Timer.SkipToEnd();
		}
	}
}
