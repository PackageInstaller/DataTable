using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectSkillUITask : UITask
{
	protected enum PipeLineStateMaskType
	{
		RefreshPanel
	}

	protected static string ParamKey_SkillId = "SkillId";

	protected static string ParamKey_SkillType = "SkillType";

	protected static string ParamKey_BuffId = "ParamKey_BuffId";

	protected int m_skillId;

	protected int m_buffId;

	protected SkillTypeEnum m_skillType;

	private SBSectSkillUIController m_mainCtrl;

	public SBSectSkillUITask(string p1)
		: base(p1)
	{
	}

	protected static SBSectSkillUITask StartUITaskForCommonSkill(UIIntent p1, string p2, int p3, SkillTypeEnum p4, int p5)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, p2);
		uIIntentReturnable.SetParam(ParamKey_SkillId, p3);
		uIIntentReturnable.SetParam(ParamKey_SkillType, p4);
		uIIntentReturnable.SetParam(ParamKey_BuffId, p5);
		SBSectSkillUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable) as SBSectSkillUITask;
		if (obj == null)
		{
			Debug.LogError("SBSectSkillUITask StartUITaskForCommonSkill failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		EnablePipelineStateMask(PipeLineStateMaskType.RefreshPanel);
		InitPipeLineCtx(p1);
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backBGButton", null);
			m_mainCtrl.EventOnContentLinkTextClick -= OnSkillDetailLinkClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SBSectSkillUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
			m_mainCtrl.EventOnContentLinkTextClick += OnSkillDetailLinkClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_skillId, m_skillType, m_buffId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("SBSectSkillUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnSkillDetailLinkClick(string p1, string p2)
	{
		Debug.Log("SBSectSkillUITask.OnSkillDetailLinkClick");
		if (p1.Equals("skill"))
		{
			int p3 = int.Parse(p2);
			m_mainCtrl.ShowSubSkillPanel(p3, SBSectMechanismUIUtil.GetSkillType(p3));
		}
		else if (p1.Equals("buff"))
		{
			int p4 = int.Parse(p2);
			m_mainCtrl.ShowSubBuffPanel(p4);
		}
	}

	protected virtual void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_skillId = uIIntentCustom.GetStructParam<int>(ParamKey_SkillId);
			m_skillType = uIIntentCustom.GetStructParam<SkillTypeEnum>(ParamKey_SkillType);
			m_buffId = uIIntentCustom.GetStructParam<int>(ParamKey_BuffId);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}
}
