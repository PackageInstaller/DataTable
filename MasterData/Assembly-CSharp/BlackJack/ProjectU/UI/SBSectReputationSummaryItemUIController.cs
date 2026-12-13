using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectReputationSummaryItemUIController : ScrollItemBaseUIController
{
	public Action<int> EventOnGetMissionReward;

	private int m_missionConfigId;

	private List<BagItem> m_tempList = new List<BagItem>();

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rewardParent;

	[AutoBind("./TagGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_tag;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_getBtnCtrl;

	[AutoBind("./ButtonGroup/Claimable", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_getBtn;

	[AutoBind("./ProgressGroup/ProgessBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progessBar;

	[AutoBind("./ProgressGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_getBtn.OnClick.AddListener(OnClick);
	}

	public void UpdateItem(ILBGamePlayerProcessingMissionBase _1)
	{
		m_missionConfigId = _1._0024SHe();
		int num = _1._0024uHe();
		int num2 = _1._0024THe();
		bool flag = _1._0024tHe();
		UpdateInfo(_1._0024RHe(), num2, num, _1: false, flag);
	}

	public void UpdateItem(ConfigDataMissionInfo _1)
	{
		m_missionConfigId = _1.ID;
		int num = _1._0024tjb(0);
		UpdateInfo(_1, num, num, true, false);
	}

	private void UpdateInfo(ConfigDataMissionInfo _1, int _1, int _1, bool _1, bool _1)
	{
		m_descText.text = ConfigDataUtils._0024MGb(_1.DescStrKey);
		m_tag.SetActiveSafely(_1.MissionType == MissionType.MissionType_SBSectReputationWeekly);
		int num = GameStaticVar.gamePlayer._0024SXD(_1.ID);
		m_tempList.Clear();
		CommonLogicUtil.ConvertDropIdToBagItemBaseImp(num, m_tempList);
		m_rewardParent.SetActiveSafely(m_tempList.Count > 0);
		if (m_rewardParent.GetComponentInChildren<CommonItemIconUIController>() == null)
		{
			CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_rewardParent));
			commonItemIconUIController.Init();
			commonItemIconUIController.RegisterDefaultItemClick();
		}
		if (m_tempList.Count > 0)
		{
			m_rewardParent.GetComponentInChildren<CommonItemIconUIController>().SetItemInfo(m_tempList.get_Item(0));
		}
		m_progessBar.fillAmount = (float)_1 * 1f / (float)_1;
		m_valueText.text = $"<size=28><color=#F19149FF>{_1}</color></size>/{_1}";
		m_valueText.verticalOverflow = VerticalWrapMode.Overflow;
		m_getBtn.interactable = _1;
		CommonUIStateController getBtnCtrl = m_getBtnCtrl;
		string text;
		if (_1)
		{
			text = "AlreadyReceived";
		}
		else
		{
			text = (_1 ? "Claimable" : "Unclaimable");
		}
		getBtnCtrl.SetToUIStateExtra(text);
	}

	private void OnClick()
	{
		if (EventOnGetMissionReward != null)
		{
			EventOnGetMissionReward(m_missionConfigId);
		}
	}
}
