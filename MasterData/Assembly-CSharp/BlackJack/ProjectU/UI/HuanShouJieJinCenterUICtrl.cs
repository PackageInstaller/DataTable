using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouJieJinCenterUICtrl : UIControllerBase
{
	private HuanShouJieJinUITask m_belongTask;

	private SBSectHuanShouCrystalPlanInfo m_huanShouPlate;

	private HuanShouPlateUIController m_plateCenterCtrl;

	private HuanShouListUITask.E_HuanShouType m_huanShouType;

	private int m_index;

	private GameObjectPool<HuanShouJieJinCenterActiveIemCtrl> m_pool = new GameObjectPool<HuanShouJieJinCenterActiveIemCtrl>();

	private List<ActiveCondition> m_mainConds = new List<ActiveCondition>();

	private List<ActiveCondition> m_allConds = new List<ActiveCondition>();

	[AutoBind("./PlateDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_plateDummy;

	[AutoBind("./LeftTopGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./LeftTopGroup/PaintButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_paintButton;

	[AutoBind("./LeftTopGroup/RegroupButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_regroupButton;

	[AutoBind("./BottomGroup/AttributesPanel/DescriptionPanel/BuffGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./BottomGroup/AttributesPanel/DescriptionPanel/TitleGroup/InactivateGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_inactivateGroup;

	[AutoBind("./BottomGroup/AttributesPanel/DescriptionPanel/SwitchButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_switchButton;

	[AutoBind("./BottomGroup/AttributesPanel/DescriptionPanel/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./BottomGroup/ActivateGroup/TopGroup/MainCrystal/LayoutGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_layoutGroupMain;

	[AutoBind("./BottomGroup/ActivateGroup/TopGroup/MainCrystal/LayoutGroup/IconGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_iconGroupMain;

	[AutoBind("./BottomGroup/ActivateGroup/BottomGroup/TotalCrystal/LayoutGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_layoutGroupTotal;

	[AutoBind("./BottomGroup/ActivateGroup/BottomGroup/TotalCrystal/LayoutGroup/IconGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_iconGroupTotal;

	[AutoBind("./BottomGroup/AttributesPanel/DescriptionPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_descriptionPanel;

	[AutoBind("./BottomGroup/ActivateGroup/TopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_topGroup;

	[AutoBind("./BottomGroup/AttributesPanel/DescriptionPanel/ActivateSwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_activateSwitchState;

	[AutoBind("./BottomGroup/AttributesPanel/DescriptionPanel/BuffGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_buffGroup;

	public int Index => m_index;

	public event Action<SBSectHuanShouCrystalPlanInfo, int> EventOnPlateIndexClick;

	public void SetBelongTask(HuanShouJieJinUITask _1)
	{
		m_belongTask = _1;
	}

	public void UpdatePanel(SBSectHuanShouCrystalPlanInfo _1, HuanShouListUITask.E_HuanShouType _1)
	{
		m_huanShouPlate = _1;
		if (m_huanShouPlate == null)
		{
			Debug.LogError("in HuanShouJieJinCenterUICtrl, get plate error !!!");
			return;
		}
		m_huanShouType = _1;
		ShowInternal();
	}

	public void CleanCache()
	{
		m_index = 0;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.Setup(m_iconGroupMain, m_layoutGroupMain);
		m_iconGroupMain.SetActiveSafely(_1: false);
		m_iconGroupTotal.SetActiveSafely(_1: false);
	}

	private void ShowInternal()
	{
		ConfigDataSBSectHuanShouCrystalPlateInfo configDataSBSectHuanShouCrystalPlateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(m_huanShouPlate.PlateId);
		if (m_plateCenterCtrl != null)
		{
			UnityEngine.Object.DestroyImmediate(m_plateCenterCtrl.gameObject);
			m_plateCenterCtrl = null;
		}
		if (m_plateCenterCtrl == null)
		{
			m_plateCenterCtrl = HuanShouPlateUIController.CreateItemIcon(m_plateDummy.transform, configDataSBSectHuanShouCrystalPlateInfo);
			HuanShouPlateUIController plateCenterCtrl = m_plateCenterCtrl;
			plateCenterCtrl.EventOnClick = (Action<SBSectHuanShouCrystalPlanInfo, int>)Delegate.Combine(plateCenterCtrl.EventOnClick, new Action<SBSectHuanShouCrystalPlanInfo, int>(OnClick));
		}
		m_plateCenterCtrl.ShowView(m_huanShouPlate);
		m_nameText.text = HuanShouUtils.GetPlanName(m_huanShouPlate.Name, m_huanShouPlate.PlanIdx);
		m_iconImage.sprite = AssetUtility.GetSprite(configDataSBSectHuanShouCrystalPlateInfo.Icon);
		bool flag = HuanShouUtils.IsCrystalPlateActive(m_huanShouPlate);
		m_inactivateGroup.SetActiveSafely(!flag);
		m_text.text = configDataSBSectHuanShouCrystalPlateInfo.FeatureTermStr;
		m_plateCenterCtrl.SetIndexSel(m_index);
		m_descriptionPanel.SetToUIStateExtra("Normal");
		List<SBSectHuanShouCrystalPlanInfo> list = GameStaticVar.gamePlayer._0024wXD().FindAll((SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo) => sBSectHuanShouCrystalPlanInfo?._0024vlb() ?? false);
		m_regroupButton.SetActiveSafely(list.Count > 1 && m_huanShouType == HuanShouListUITask.E_HuanShouType.List);
		ShowActiveCond();
		m_buffGroup.SetToUIStateExtra(flag ? "Normal" : "Gray");
		m_activateSwitchState.SetToUIStateExtra("Inactivate", true);
	}

	public void ShowPlateActiveAni(bool _1)
	{
		if (HuanShouUtils.IsCrystalPlateActive(m_huanShouPlate) && !_1)
		{
			m_activateSwitchState.SetToUIStateExtra("Activate");
		}
	}

	private void OnClick(SBSectHuanShouCrystalPlanInfo _1, int _1)
	{
		m_index = _1;
		m_plateCenterCtrl.SetIndexSel(_1);
		if (EventOnPlateIndexClick != null)
		{
			EventOnPlateIndexClick(_1, _1);
		}
		long valueSafely = _1.SlotCrystalIdList.GetValueSafely(_1, 0L);
		if (valueSafely > 0)
		{
			SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = GameStaticVar.gamePlayer._0024RXD(valueSafely);
			HuanShouCrystalTipUITask.StartUITask(m_belongTask.CurrentIntent, _1.PlanIdx, _1, sBSectHuanShouCrystalInstance, null, E_HuanShouCrystalTip.ShowBtn, m_plateCenterCtrl.gameObject);
		}
	}

	private void ShowActiveCond()
	{
		RepeatedField<ActiveCondition> featureActiveConditions = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(m_huanShouPlate.PlateId).FeatureActiveConditions;
		m_mainConds.Clear();
		m_allConds.Clear();
		foreach (ActiveCondition item in featureActiveConditions)
		{
			if (item.P3 == 1)
			{
				m_mainConds.Add(item);
			}
			else
			{
				m_allConds.Add(item);
			}
		}
		m_pool.Deactive(_1: false);
		foreach (ActiveCondition mainCond in m_mainConds)
		{
			bool  = false;
			m_pool.Allocate(out , m_layoutGroupMain).ShowItem(mainCond, m_huanShouPlate);
		}
		foreach (ActiveCondition allCond in m_allConds)
		{
			bool _2 = false;
			m_pool.Allocate(out _2, m_layoutGroupTotal).ShowItem(allCond, m_huanShouPlate);
		}
		m_topGroup.SetToUIStateExtra((m_mainConds.Count == 0) ? "State1" : "Normal");
	}
}
