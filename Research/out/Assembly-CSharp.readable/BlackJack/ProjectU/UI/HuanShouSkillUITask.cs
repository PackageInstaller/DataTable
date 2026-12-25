using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class HuanShouSkillUITask(string p1) : SBSectSkillUITask(p1)
{
	private static string ParamKey_IsTalent = "IsTalent";

	private bool m_isTalent;

	private HuanShouSkillUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanShouSkillDescUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouSkillDescUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouSkillDescUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouSkillUIController"),
			m_ctrlName = "HuanShouSkillUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HuanShouSkillUITask StartUITask(UIIntent p1, int p2, SkillTypeEnum p3, bool p4 = false, int p5 = 0)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(HuanShouSkillUITask).Name);
		uIIntentReturnable.SetParam(SBSectSkillUITask.ParamKey_SkillId, p2);
		uIIntentReturnable.SetParam(SBSectSkillUITask.ParamKey_SkillType, p3);
		uIIntentReturnable.SetParam(SBSectSkillUITask.ParamKey_BuffId, p5);
		uIIntentReturnable.SetParam(ParamKey_IsTalent, p4);
		HuanShouSkillUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable) as HuanShouSkillUITask;
		if (obj == null)
		{
			Debug.LogError("SBSectSkillUITask StartUITaskForCommonSkill failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as HuanShouSkillUIController;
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
		base.UpdateView();
		m_mainCtrl.UpdateCostInfo(m_skillId, m_skillType, m_isTalent);
	}

	protected override void InitPipeLineCtx(UIIntent p1)
	{
		base.InitPipeLineCtx(p1);
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_isTalent = uIIntentCustom.GetStructParam<bool>(ParamKey_IsTalent);
		}
	}
}
