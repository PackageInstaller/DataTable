using System;
using AK.Wwise;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI.Scenario;

public class CellTipLevelUp : UIModule
{
	protected const string TXT_DESC = "txt_desc";

	protected const string TXT_BEFORE_LV = "txt_beforeLv";

	protected const string TXT_CUR_LV = "txt_curLv";

	protected const string IMG_ICON1 = "img_icon1";

	protected const string IMG_ICON2 = "img_icon2";

	protected const string IMG_ICON3 = "img_icon3";

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBeforeLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurLv;

	protected LImageBinderWrap<string> m_imgIcon1;

	protected LImageBinderWrap<string> m_imgIcon2;

	protected LImageBinderWrap<string> m_imgIcon3;

	public Action<CellTipLevelUp> onCloseCallback;

	private Animation anim;

	private TimerComponent timer;

	public float time = 2f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_txtBeforeLv = new LTextMeshProUGUIBinderWrap<string>("txt_beforeLv", bind);
		m_txtCurLv = new LTextMeshProUGUIBinderWrap<string>("txt_curLv", bind);
		m_imgIcon1 = new LImageBinderWrap<string>("img_icon1", bind);
		m_imgIcon2 = new LImageBinderWrap<string>("img_icon2", bind);
		m_imgIcon3 = new LImageBinderWrap<string>("img_icon3", bind);
	}

	public override void Created()
	{
		anim = gameObject.GetComponent<Animation>();
		timer = AddComponent<TimerComponent>();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		timer.AddTimerOnce(OnTimerOut, time);
	}

	private void OnTimerOut(float t)
	{
		AnimationClip animationClip = ((anim != null) ? anim.GetClip("anim_ScenarioTips_TipLevelUp_out") : null);
		if (animationClip != null)
		{
			anim.Play("anim_ScenarioTips_TipLevelUp_out");
			timer.AddTimerOnce(OnTimerClose, animationClip.length);
		}
		else
		{
			OnTimerClose(0f);
		}
	}

	private void OnTimerClose(float t)
	{
		onCloseCallback?.Invoke(this);
	}

	public void SetData(string trainName, string icon, int beforeLv, int curLv, int trainId)
	{
		m_txtDesc.Value = GetDesc(trainId);
		m_txtBeforeLv.Value = GetLvDes(beforeLv);
		m_txtCurLv.Value = GetLvDes(curLv);
		if (!string.IsNullOrEmpty(icon))
		{
			m_imgIcon1.Value = icon;
			m_imgIcon2.Value = icon;
			m_imgIcon3.Value = icon;
		}
		AudioManager.Play("Play_SFX_System_UI_Cul_104001_Buff_Left_Big");
	}

	private string GetDesc(int trainId)
	{
		if (AzurWorld.scenarioManager.RuntimeData.ActivityID != 60002)
		{
			return "";
		}
		return trainId switch
		{
			1 => TDWordsTable.GetValue("Cul104001_pageScenarioTravel_cul104001_1028"), 
			2 => TDWordsTable.GetValue("Cul104001_pageScenarioTravel_cul104001_1027"), 
			3 => TDWordsTable.GetValue("Cul104001_pageScenarioTravel_cul104001_1029"), 
			4 => TDWordsTable.GetValue("Cul104001_pageScenarioTravel_cul104001_1030"), 
			_ => "", 
		};
	}

	private string GetLvDes(int level)
	{
		return level switch
		{
			1 => TDWordsTable.GetValue("Cul104001_pageScenarioTravel_cul104001_1031"), 
			2 => TDWordsTable.GetValue("Cul104001_pageScenarioTravel_cul104001_1032"), 
			3 => TDWordsTable.GetValue("Cul104001_pageScenarioTravel_cul104001_1033"), 
			4 => TDWordsTable.GetValue("Cul104001_pageScenarioTravel_cul104001_1034"), 
			5 => TDWordsTable.GetValue("Cul104001_pageScenarioTravel_cul104001_1035"), 
			_ => "", 
		};
	}
}
