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

	public SBSectSkillUITask(string _1)
		: base(_1)
	{
	}

	protected static SBSectSkillUITask StartUITaskForCommonSkill(UIIntent _1, string _1, int _1, SkillTypeEnum _1, int _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, _1);
		uIIntentReturnable.SetParam(ParamKey_SkillId, _1);
		uIIntentReturnable.SetParam(ParamKey_SkillType, _1);
		uIIntentReturnable.SetParam(ParamKey_BuffId, _1);
		SBSectSkillUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable) as SBSectSkillUITask;
		if (obj == null)
		{
			Debug.LogError("SBSectSkillUITask StartUITaskForCommonSkill failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		EnablePipelineStateMask(PipeLineStateMaskType.RefreshPanel);
		InitPipeLineCtx(_1);
		return base.OnNewIntent(_1, _1);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("SBSectSkillUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnSkillDetailLinkClick(string _1, string _1)
	{
		Debug.Log("SBSectSkillUITask.OnSkillDetailLinkClick");
		if (_1.Equals("skill"))
		{
			int num = int.Parse(_1);
			m_mainCtrl.ShowSubSkillPanel(num, SBSectMechanismUIUtil.GetSkillType(num));
		}
		else if (_1.Equals("buff"))
		{
			int num2 = int.Parse(_1);
			m_mainCtrl.ShowSubBuffPanel(num2);
		}
	}

	protected virtual void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}
}
