using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class HuanShouSkillUITask(string _1) : SBSectSkillUITask(_1)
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

	public static HuanShouSkillUITask StartUITask(UIIntent _1, int _1, SkillTypeEnum _1, bool _1 = false, int _1 = 0)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HuanShouSkillUITask).Name);
		uIIntentReturnable.SetParam(SBSectSkillUITask.ParamKey_SkillId, _1);
		uIIntentReturnable.SetParam(SBSectSkillUITask.ParamKey_SkillType, _1);
		uIIntentReturnable.SetParam(SBSectSkillUITask.ParamKey_BuffId, _1);
		uIIntentReturnable.SetParam(ParamKey_IsTalent, _1);
		HuanShouSkillUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable) as HuanShouSkillUITask;
		if (obj == null)
		{
			Debug.LogError("SBSectSkillUITask StartUITaskForCommonSkill failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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

	protected override void InitPipeLineCtx(UIIntent _1)
	{
		base.InitPipeLineCtx(_1);
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_isTalent = uIIntentCustom.GetStructParam<bool>(ParamKey_IsTalent);
		}
	}
}
