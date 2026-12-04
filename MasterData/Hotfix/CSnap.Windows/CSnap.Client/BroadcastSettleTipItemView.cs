using CSnap.Setting;
using UnityEngine;

namespace CSnap.Client;

public class BroadcastSettleTipItemView : BroadcastTipItemView
{
	[SerializeField]
	private CanvasGroup[] m_canvasGrps;

	[SerializeField]
	private UITextMeshPro txt_shadow;

	[SerializeField]
	private UITextMeshPro txt_en;

	[SerializeField]
	private UITextMeshPro txt_shadow_en;

	[SerializeField]
	private UITextMeshPro txt_english;

	private const string Ani_Victory = "Ani_BattlePVPResultPanelController_Victory_In";

	private const string Ani_Defeat = "Ani_BattlePVPResultPanelController_Fail_In";

	private const string Ani_Draw = "Ani_BattlePVPResultPanelController_Draw_In";

	private const string Ani_Complete = "Ani_BattlePVEResultPanelController_In";

	public override void OnEnter(ModeBroadcastPanelController.TraceData traceData)
	{
		ulong lanId = 0uL;
		if (traceData.tbTipConfig.Content.HasValue)
		{
			lanId = (ulong)traceData.tbTipConfig.Content.Value;
		}
		if (traceData.tipsConfigId == 1200)
		{
			OnEnter_FullScreen(traceData.tipsConfigId, lanId);
		}
		else
		{
			OnEnter_Normal(traceData.tipsConfigId, lanId);
		}
	}

	private void OnEnter_Normal(int cfgId, ulong lanId)
	{
		string empty = string.Empty;
		switch (cfgId)
		{
		case 900:
			m_canvasGrps[0].alpha = 1f;
			m_canvasGrps[1].alpha = 0f;
			m_canvasGrps[2].alpha = 0f;
			empty = "Ani_BattlePVPResultPanelController_Victory_In";
			break;
		case 1000:
			m_canvasGrps[0].alpha = 0f;
			m_canvasGrps[1].alpha = 1f;
			m_canvasGrps[2].alpha = 0f;
			empty = "Ani_BattlePVPResultPanelController_Fail_In";
			break;
		default:
		{
			m_canvasGrps[0].alpha = 0f;
			m_canvasGrps[1].alpha = 0f;
			m_canvasGrps[2].alpha = 1f;
			UITextMeshPro uITextMeshPro = null;
			UITextMeshPro uITextMeshPro2 = null;
			if (RuntimeSetting<LocalizationSetting>.inst.languageSelectType.Equals("en"))
			{
				uITextMeshPro = txt_en;
				uITextMeshPro2 = txt_shadow_en;
				text.SetText(string.Empty);
				txt_shadow.SetText(string.Empty);
			}
			else
			{
				uITextMeshPro = text;
				uITextMeshPro2 = txt_shadow;
				txt_en.SetText(string.Empty);
				txt_shadow_en.SetText(string.Empty);
			}
			uITextMeshPro.SetText(lanId);
			uITextMeshPro2.SetText(lanId);
			empty = "Ani_BattlePVPResultPanelController_Draw_In";
			break;
		}
		}
		if (anim != null)
		{
			anim.get_Item(empty).time = 0f;
			anim.Play(empty);
		}
	}

	private void OnEnter_FullScreen(int cfgId, ulong lanId)
	{
		UITextMeshPro uITextMeshPro = null;
		UITextMeshPro uITextMeshPro2 = null;
		if (RuntimeSetting<LocalizationSetting>.inst.languageSelectType.Equals("en"))
		{
			uITextMeshPro = txt_en;
			uITextMeshPro2 = txt_shadow_en;
			text.SetText(string.Empty);
			txt_shadow.SetText(string.Empty);
		}
		else
		{
			uITextMeshPro = text;
			uITextMeshPro2 = txt_shadow;
			txt_en.SetText(string.Empty);
			txt_shadow_en.SetText(string.Empty);
		}
		uITextMeshPro.SetText(lanId);
		uITextMeshPro2.SetText(lanId);
		txt_english.SetText(18112uL);
		string animation = "Ani_BattlePVEResultPanelController_In";
		if (anim != null)
		{
			anim.get_Item(animation).time = 0f;
			anim.Play(animation);
		}
	}
}
