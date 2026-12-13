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

public class BFPanelMissionThreeItemController : MonoBehaviour
{
	private List<BagItem> m_temBagItems = new List<BagItem>();

	private ConfigDataMissionInfo m_curMission;

	public GameObject m_itemshow;

	public ButtonEx m_btnGet;

	public Text m_completeNumText;

	public CommonUIStateController m_btnStateCtrl;

	public CommonUIStateController m_stateCtrl;

	private event Action<int> m_eventOnClick;

	private void Awake()
	{
		m_itemshow = transform.Find("IconGroup").gameObject;
		m_btnGet = transform.Find("GotoButton").GetComponent<ButtonEx>();
		m_btnGet.onClick.AddListener(OnBtnClick);
		m_completeNumText = transform.Find("CompleteGroup/CompleteNumText").GetComponent<Text>();
		m_btnStateCtrl = m_btnGet.GetComponent<CommonUIStateController>();
		m_stateCtrl = GetComponent<CommonUIStateController>();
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
		m_btnStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Grey");
		m_stateCtrl.SetToUIStateExtra(flag2 ? "Taken" : "Complete");
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024URD(_1);
		int num = m_curMission._0024Pjb(0);
		m_btnGet.SetActiveSafely(!flag2);
		string text;
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			text = iLBGamePlayerProcessingMissionBase._0024HBe().ToString();
		}
		else
		{
			text = ((flag2 | flag) ? num.ToString() : "0");
		}
		m_completeNumText.text = text + "/" + num;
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

	private void OnBtnClick()
	{
		if (m_eventOnClick != null && m_curMission != null)
		{
			m_eventOnClick(m_curMission.ID);
		}
	}
}
