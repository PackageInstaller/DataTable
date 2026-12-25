using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouJieJinPanChooseUICtrl : UIControllerBase
{
	public GameObjectPool<HuanShouJieJinPanToggleCtrl> m_togglePool = new GameObjectPool<HuanShouJieJinPanToggleCtrl>();

	public UIToggleGroup m_toggleGroup = new UIToggleGroup();

	private SBSectHuanShouCrystalPlanInfo m_planInfo;

	public Action<int> ActionOnToggleClick;

	private List<ConfigDataSBSectHuanShouCrystalPlateInfo> m_data;

	private HuanShouPlateUIController m_plateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/LeftGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/RightGroup/ConditionButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_conditionButton;

	[AutoBind("./Root/RightGroup/UseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_useButton;

	[AutoBind("./Root/RightGroup/HuanShouDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_huanShouDummy;

	[AutoBind("./Root/LeftGroup/ScrollView/Viewport/Content/Plan1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_togglePrefab;

	[AutoBind("./Root/LeftGroup/ScrollView1/Viewport/Content/BefallGroup1/VerbLayout/Verb1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activeText;

	[AutoBind("./Root/LeftGroup/ScrollView1/Viewport/Content/BefallGroup2/VerbLayout/Verb1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_featureText;

	[AutoBind("./Root/LeftGroup/HuanShouNameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_togglePrefab.SetActiveSafely(p2: false);
		m_togglePool.Setup(m_togglePrefab, m_togglePrefab.transform.parent.gameObject);
		m_toggleGroup.actionOnSelectionChanged = OnToggleClick;
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateData(List<ConfigDataSBSectHuanShouCrystalPlateInfo> p1, SBSectHuanShouCrystalPlanInfo p2)
	{
		m_data = p1;
		m_togglePool.Deactive();
		m_toggleGroup.ClearToggle();
		foreach (ConfigDataSBSectHuanShouCrystalPlateInfo item in p1)
		{
			HuanShouJieJinPanToggleCtrl huanShouJieJinPanToggleCtrl = m_togglePool.Allocate(out var _);
			huanShouJieJinPanToggleCtrl.UpdateView(item);
			m_toggleGroup.AddToggle(huanShouJieJinPanToggleCtrl);
		}
	}

	public void UpdateView(int p1)
	{
		m_toggleGroup.Select(p1, p2: true);
		ConfigDataSBSectHuanShouCrystalPlateInfo valueSafely = m_data.GetValueSafely(p1);
		UpdateInfoView(valueSafely);
		bool flag = GameStaticVar.gamePlayer._0024zee(valueSafely.ID);
		m_conditionButton.SetActiveSafely(!flag);
		m_useButton.SetActiveSafely(flag);
		GameStaticVar.gamePlayer._0024CEe().GetValueSafely(p1);
		if (m_plateCtrl != null)
		{
			UnityEngine.Object.DestroyImmediate(m_plateCtrl.gameObject);
		}
		m_plateCtrl = HuanShouPlateUIController.CreateItemIcon(m_huanShouDummy, valueSafely);
		m_plateCtrl.ShowView(valueSafely.ID);
		m_plateCtrl.SetAllAddVisible(p1: false);
		m_nameText.text = ConfigDataUtils._0024Shb(valueSafely.NameKey);
	}

	private void UpdateInfoView(ConfigDataSBSectHuanShouCrystalPlateInfo p1)
	{
		if (p1 == null)
		{
			Debug.LogError("in UpdateInfoView, conf error !!!!");
			return;
		}
		m_activeText.text = ConfigDataUtils._0024Shb(p1.ActiveConditionStrKey);
		m_featureText.text = ConfigDataUtils._0024Shb(p1.FeatureTermStrKey);
	}

	private void OnToggleClick(int p1)
	{
		if (ActionOnToggleClick != null)
		{
			ActionOnToggleClick(p1);
		}
	}
}
