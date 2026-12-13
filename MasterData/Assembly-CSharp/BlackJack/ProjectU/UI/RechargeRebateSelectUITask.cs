using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class RechargeRebateSelectUITask(string _1) : UITask(_1)
{
	private RechargeRebateSelectUIController m_mainCtrl;

	private int m_multiRewordsInfoId;

	private EmbedMissionInfoForClient m_missionInfo;

	private Action<int> m_actionOnSelectReward;

	private const string m_multiRewordsInfoIdKey = "m_multiRewordsInfoId";

	private const string m_missionInfoKey = "m_missionInfo";

	private const string m_actionOnSelectRewardKey = "m_actionOnSelectReward";

	protected readonly LayerDesc[] m_layerDescs = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SelectPackageUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/AcitivtyPrefab02_ABS/SelectPackageUIPanel.prefab",
			m_isUILayer = true
		}
	};

	protected readonly UIControllerDesc[] m_ctrlDess = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SelectPackageUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RechargeRebateSelectUIController"),
			m_ctrlName = "RechargeRebateSelectUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescs;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDess;

	public static RechargeRebateSelectUITask StartRechargeRebateSelectUITask(int _1, EmbedMissionInfoForClient _1, Action<int> _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(RechargeRebateSelectUITask).Name);
		uIIntentCustom.SetParam("m_multiRewordsInfoId", _1);
		uIIntentCustom.SetParam("m_missionInfo", _1);
		uIIntentCustom.SetParam("m_actionOnSelectReward", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as RechargeRebateSelectUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitBeforePipeline(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitBeforePipeline(_1);
		return base.OnResume(_1, _1);
	}

	private void InitBeforePipeline(UIIntent _1)
	{
		m_multiRewordsInfoId = 0;
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_multiRewordsInfoId = uIIntentCustom.GetStructParam<int>("m_multiRewordsInfoId");
			m_missionInfo = uIIntentCustom.GetClassParam<EmbedMissionInfoForClient>("m_missionInfo");
			m_actionOnSelectReward = uIIntentCustom.GetClassParam<Action<int>>("m_actionOnSelectReward");
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as RechargeRebateSelectUIController;
		m_mainCtrl.ActionOnSelectReward = OnSelectReward;
		m_mainCtrl.ActionOnCancel = OnCancel;
	}

	protected override void UpdateView()
	{
		m_mainCtrl.Show(m_multiRewordsInfoId, m_missionInfo);
	}

	private void OnSelectReward(int _1)
	{
		m_mainCtrl.Close(() =>
		{
			if (m_actionOnSelectReward != null)
			{
				m_actionOnSelectReward(_1);
			}
			Stop();
		});
	}

	private void OnCancel()
	{
		m_mainCtrl.Close(() =>
		{
			if (m_actionOnSelectReward != null)
			{
				m_actionOnSelectReward(-1);
			}
			Stop();
		});
	}
}
