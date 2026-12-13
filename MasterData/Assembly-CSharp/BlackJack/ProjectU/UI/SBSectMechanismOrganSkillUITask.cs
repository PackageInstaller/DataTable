using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganSkillUITask(string _1) : SBSectSkillUITask(_1)
{
	private static string ParamKey_OrganId = "OrganId";

	private int m_organId;

	private int m_skillUnlockLevel;

	private SBSectMechanismOrganSkillUIController m_mainCtrl;

	private const string m_organSkillMode = "OrganSkillMode";

	private const string m_commonSkillMode = "CommonSkillMode";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SBSectMechanismOrganSkillUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SBVOrganSkillDescUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectMechanismOrganSkillUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectMechanismOrganSkillUIController"),
			m_ctrlName = "SBSectMechanismOrganSkillUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SBSectMechanismOrganSkillUITask StartUITask(UIIntent _1, int _1, int _1, SkillTypeEnum _1, int _1 = 0)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SBSectMechanismOrganSkillUITask).Name);
		uIIntentReturnable.SetParam(SBSectSkillUITask.ParamKey_SkillId, _1);
		uIIntentReturnable.SetParam(SBSectSkillUITask.ParamKey_SkillType, _1);
		uIIntentReturnable.SetParam(SBSectSkillUITask.ParamKey_BuffId, _1);
		uIIntentReturnable.SetParam(ParamKey_OrganId, _1);
		SBSectMechanismOrganSkillUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable) as SBSectMechanismOrganSkillUITask;
		if (obj == null)
		{
			Debug.LogError("start SBSectMechanismOrganSkillUITask failed.");
		}
		return obj;
	}

	public static SBSectMechanismOrganSkillUITask StartUITaskForCommonSkill(UIIntent _1, int _1, SkillTypeEnum _1, int _1 = 0)
	{
		return SBSectSkillUITask.StartUITaskForCommonSkill(_1, typeof(SBSectMechanismOrganSkillUITask).Name, _1, _1, _1) as SBSectMechanismOrganSkillUITask;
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
			m_mainCtrl = m_uiCtrlArray[0] as SBSectMechanismOrganSkillUIController;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume && !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshPanel))
		{
			return;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganLevelInfo(m_organId) != null)
		{
			m_currMode = "OrganSkillMode";
			{
				foreach (ConfigDataSelfBuildSectOrganLevelInfo organLevelConfig in SBSectMechanismUIUtil.GetOrganLevelConfigList(m_organId))
				{
					if (organLevelConfig.SkillIdList.Contains(m_skillId))
					{
						m_skillUnlockLevel = organLevelConfig.OrganLevel;
						break;
					}
				}
				return;
			}
		}
		m_currMode = "CommonSkillMode";
	}

	protected override void UpdateView()
	{
		bool flag = m_currMode == "CommonSkillMode" || SBSectMechanismUIUtil.GetOrganLevel(m_organId) >= m_skillUnlockLevel;
		base.UpdateView();
		m_mainCtrl.UpdateLockTip(flag, m_skillUnlockLevel);
	}

	protected override void InitPipeLineCtx(UIIntent _1)
	{
		base.InitPipeLineCtx(_1);
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_organId = uIIntentCustom.GetStructParam<int>(ParamKey_OrganId);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
