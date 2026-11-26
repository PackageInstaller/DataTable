using System;
using System.Globalization;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Scenario;
using TMPro;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellScenarioCurrencyCostDayChange : UIModule
{
	protected const string TXT_DESC = "txt_desc";

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	private const string TXT_DESC_DOT_SAMPLE = "<size=16>··</size>";

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
	}

	public override void Created()
	{
	}

	public void SetData(CreditCardBillInfo billInfo)
	{
		TDGameEventsCulCredit data = TDBaseTable<TDGameEventsCulCreditTable, TDGameEventsCulCredit, int>.GetData(billInfo.type);
		if (data == null)
		{
			m_txtDesc.Value = string.Empty;
			MJLog.LogError("未获取到信用卡配置，type:{0}", billInfo.type);
		}
		else if (!string.IsNullOrEmpty(data.desc?.value))
		{
			SetData(data.desc.value, billInfo.money);
		}
	}

	public void SetData(string desc, int money)
	{
		string num = (-Math.Abs((long)money)).ToString(CultureInfo.InvariantCulture);
		m_txtDesc.Value = BuildDescText(desc, num);
	}

	public void SetValue(int value)
	{
		m_txtDesc.Value = value.ToString();
	}

	private string BuildDescText(string desc, string num)
	{
		if (!(m_txtDesc.bindData.obj is TMP_Text tMP_Text))
		{
			MJLog.LogError("CellScenarioCurrencyCostDayChange: missing TMP text binding.");
			return string.Empty;
		}
		tMP_Text.richText = true;
		tMP_Text.overrideColorTags = false;
		tMP_Text.enableAutoSizing = false;
		tMP_Text.horizontalAlignment = HorizontalAlignmentOptions.Left;
		float num2 = tMP_Text.rectTransform.rect.width - tMP_Text.margin.x - tMP_Text.margin.z;
		if (num2 <= 0f)
		{
			MJLog.LogError("CellScenarioCurrencyCostDayChange: invalid text width {0}.", num2);
			return string.Empty;
		}
		tMP_Text.enableWordWrapping = false;
		string text = StringTool.Format("<nobr><color=#FFFFFFFF>{0}</color></nobr>", num);
		float lineWidth = GetLineWidth(tMP_Text.GetTextInfo(text), 0);
		TMP_TextInfo textInfo = tMP_Text.GetTextInfo("<size=16>··</size>");
		float num3 = textInfo.characterInfo[1].origin - textInfo.characterInfo[0].origin;
		float num4 = GetLineWidth(textInfo, 0) - num3;
		tMP_Text.enableWordWrapping = true;
		if (lineWidth > num2 || num3 <= 0f || num4 <= 0f)
		{
			MJLog.LogError("CellScenarioCurrencyCostDayChange: cannot fit cost (width={0}, costWidth={1}, dotAdvance={2}).", num2, lineWidth, num3);
			return string.Empty;
		}
		TMP_TextInfo textInfo2 = tMP_Text.GetTextInfo(desc);
		float lineWidth2 = GetLineWidth(textInfo2, textInfo2.lineCount - 1);
		float num5 = num2 - lineWidth;
		string text2 = StringTool.Format("<pos={0}>{1}", num5.ToString("0.#####", CultureInfo.InvariantCulture), text);
		string arg = lineWidth2.ToString("0.#####", CultureInfo.InvariantCulture);
		if (lineWidth2 <= num5)
		{
			return StringTool.Format("{0}<pos={1}>{2}{3}", desc, arg, BuildFilledDots(num5 - lineWidth2, num4, num3), text2);
		}
		return StringTool.Format("{0}<pos={1}>{2}\n{3}{4}", desc, arg, BuildFilledDots(num2 - lineWidth2, num4, num3), BuildFilledDots(num5, num4, num3), text2);
	}

	private static float GetLineWidth(TMP_TextInfo textInfo, int lineIndex)
	{
		TMP_LineInfo tMP_LineInfo = textInfo.lineInfo[lineIndex];
		return tMP_LineInfo.maxAdvance - textInfo.characterInfo[tMP_LineInfo.firstCharacterIndex].origin;
	}

	private static string BuildFilledDots(float width, float dotWidth, float dotAdvance)
	{
		if (width < dotWidth)
		{
			return string.Empty;
		}
		int count = Mathf.FloorToInt((width - dotWidth) / dotAdvance) + 1;
		return StringTool.Format("<size=16>{0}</size>", new string('·', count));
	}
}
