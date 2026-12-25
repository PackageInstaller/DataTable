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

	public void UpdateItem(ILBGamePlayerProcessingMissionBase p1)
	{
		m_missionConfigId = p1._0024Hje();
		int p2 = p1._0024jje();
		int p3 = p1._0024Ije();
		bool p4 = p1._0024ije();
		UpdateInfo(p1._0024Gje(), p3, p2, p4: false, p4);
	}

	public void UpdateItem(ConfigDataMissionInfo p1)
	{
		m_missionConfigId = p1.ID;
		int num = p1._0024zJb(0);
		UpdateInfo(p1, num, num, p4: true, p5: false);
	}

	private void UpdateInfo(ConfigDataMissionInfo p1, int p2, int p3, bool p4, bool p5)
	{
		m_descText.text = ConfigDataUtils._0024Shb(p1.DescStrKey);
		m_tag.SetActiveSafely(p1.MissionType == MissionType.MissionType_SBSectReputationWeekly);
		int p6 = GameStaticVar.gamePlayer._0024UYD(p1.ID);
		m_tempList.Clear();
		CommonLogicUtil.ConvertDropIdToBagItemBaseImp(p6, m_tempList);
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
		m_progessBar.fillAmount = (float)p2 * 1f / (float)p3;
		m_valueText.text = $"<size=28><color=#F19149FF>{p2}</color></size>/{p3}";
		m_valueText.verticalOverflow = VerticalWrapMode.Overflow;
		m_getBtn.interactable = p5;
		CommonUIStateController getBtnCtrl = m_getBtnCtrl;
		string p7;
		if (p4)
		{
			p7 = "AlreadyReceived";
		}
		else
		{
			p7 = (p5 ? "Claimable" : "Unclaimable");
		}
		getBtnCtrl.SetToUIStateExtra(p7);
	}

	private void OnClick()
	{
		if (EventOnGetMissionReward != null)
		{
			EventOnGetMissionReward(m_missionConfigId);
		}
	}
}
