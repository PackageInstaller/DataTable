using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BFMissionItemUIController : MonoBehaviour
{
	private List<BagItem> m_temBagItems = new List<BagItem>();

	private ConfigDataMissionInfo m_curMission;

	public GameObject m_itemshow;

	public ButtonEx m_btnGet;

	public CommonUIStateController m_btnStateCtrl;

	public Text m_txtName;

	public Text m_txtValue1;

	public Text m_txtValue2;

	private event Action<int> m_eventOnClick;

	private void Awake()
	{
		m_itemshow = transform.Find("ItemDummy").gameObject;
		m_btnGet = transform.Find("GetButton").GetComponent<ButtonEx>();
		m_btnGet.onClick.AddListener(OnBtnClick);
		m_btnStateCtrl = m_btnGet.GetComponent<CommonUIStateController>();
		m_txtName = transform.Find("NameText").GetComponent<Text>();
		m_txtValue1 = transform.Find("CountTextGroup/ValueText").GetComponent<Text>();
		m_txtValue2 = transform.Find("CountTextGroup/DenominatorText").GetComponent<Text>();
	}

	public void UpdateInfo(int _1, Action<int> _1)
	{
		m_eventOnClick = _1;
		m_curMission = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
		bool flag = OperateBackFlowUtil.CanGetMissionReward(_1);
		bool flag2 = OperateBackFlowUtil.IsMissionComplete(_1);
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || m_curMission == null)
		{
			return;
		}
		CommonUIStateController btnStateCtrl = m_btnStateCtrl;
		string text;
		if (flag2)
		{
			text = "Got";
		}
		else
		{
			text = (flag ? "Normal" : "Goto");
		}
		btnStateCtrl.SetToUIStateExtra(text);
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024URD(_1);
		int num = m_curMission._0024Pjb(0);
		bool flag3 = m_curMission.CompleteCondList.Count > 0 && !IsNotGotoMission(m_curMission.CompleteCondList.get_Item(0));
		bool flag4 = flag2 || flag || flag3;
		m_btnGet.SetActiveSafely(flag4);
		Text txtValue = m_txtValue1;
		string text2;
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			text2 = iLBGamePlayerProcessingMissionBase._0024HBe().ToString();
		}
		else
		{
			text2 = ((flag2 | flag) ? num.ToString() : "0");
		}
		txtValue.text = text2;
		m_txtValue2.text = num.ToString();
		if (m_curMission != null)
		{
			string text3 = ConfigDataUtils._0024kGb(m_curMission.TitleStrKey);
			m_txtName.text = text3;
		}
		CommonItemIconUIController commonItemIconUIController = null;
		if (m_itemshow.transform.childCount > 0)
		{
			commonItemIconUIController = m_itemshow.transform.GetChild(0).GetComponent<CommonItemIconUIController>();
		}
		if (commonItemIconUIController == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(m_itemshow.transform, worldPositionStays: false);
			commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		}
		commonItemIconUIController.SetActiveSafely(_1: false);
		if (m_curMission != null)
		{
			m_temBagItems.Clear();
			CommonLogicUtil.ConvertDropIdToBagItemBaseImp(m_curMission.DropReward, m_temBagItems);
			if (m_temBagItems.Count > 0)
			{
				commonItemIconUIController.SetActiveSafely(_1: true);
				commonItemIconUIController.SetItemInfo(m_temBagItems.get_Item(0));
				commonItemIconUIController.RegisterDefaultItemClick();
			}
		}
	}

	private bool IsNotGotoMission(MissionCompleteCondInfo _1)
	{
		return _1.CondType == MissionCompleteCondType.MissionCompleteCondType_PlayerLoginDays;
	}

	private void OnBtnClick()
	{
		if (m_eventOnClick != null && m_curMission != null)
		{
			m_eventOnClick(m_curMission.ID);
		}
	}
}
