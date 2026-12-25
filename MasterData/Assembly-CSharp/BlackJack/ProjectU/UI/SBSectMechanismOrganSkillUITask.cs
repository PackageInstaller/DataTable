using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganSkillUITask(string p1) : SBSectSkillUITask(p1)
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

	public static SBSectMechanismOrganSkillUITask StartUITask(UIIntent p1, int p2, int p3, SkillTypeEnum p4, int p5 = 0)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SBSectMechanismOrganSkillUITask).Name);
		uIIntentReturnable.SetParam(SBSectSkillUITask.ParamKey_SkillId, p3);
		uIIntentReturnable.SetParam(SBSectSkillUITask.ParamKey_SkillType, p4);
		uIIntentReturnable.SetParam(SBSectSkillUITask.ParamKey_BuffId, p5);
		uIIntentReturnable.SetParam(ParamKey_OrganId, p2);
		SBSectMechanismOrganSkillUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable) as SBSectMechanismOrganSkillUITask;
		if (obj == null)
		{
			Debug.LogError("start SBSectMechanismOrganSkillUITask failed.");
		}
		return obj;
	}

	public static SBSectMechanismOrganSkillUITask StartUITaskForCommonSkill(UIIntent p1, int p2, SkillTypeEnum p3, int p4 = 0)
	{
		return SBSectSkillUITask.StartUITaskForCommonSkill(p1, typeof(SBSectMechanismOrganSkillUITask).Name, p2, p3, p4) as SBSectMechanismOrganSkillUITask;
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
		bool p = m_currMode == "CommonSkillMode" || SBSectMechanismUIUtil.GetOrganLevel(m_organId) >= m_skillUnlockLevel;
		base.UpdateView();
		m_mainCtrl.UpdateLockTip(p, m_skillUnlockLevel);
	}

	protected override void InitPipeLineCtx(UIIntent p1)
	{
		base.InitPipeLineCtx(p1);
		if (p1 is UIIntentCustom uIIntentCustom)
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
