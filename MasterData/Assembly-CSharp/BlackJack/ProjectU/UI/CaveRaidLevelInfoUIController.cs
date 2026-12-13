using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Tools;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidLevelInfoUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/StageInfoGroup/UseItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_useItemDummy;

	[AutoBind("./Detail/StageInfoGroup/RewardItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rewardItemDummy1;

	[AutoBind("./Detail/StageInfoGroup/RewardItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rewardItemDummy2;

	[AutoBind("./Detail/StageInfoGroup/RewardItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rewardItemDummy3;

	[AutoBind("./Detail/StageInfoGroup/RewardItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rewardItemDummy4;

	[AutoBind("./Detail/StageInfoGroup/StoryDescText1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	[AutoBind("./Detail/StageInfoGroup/StoryTitleText2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDescTitle;

	[AutoBind("./Detail/StageInfoGroup/StoryDescText2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_itemDescText;

	[AutoBind("./Detail/StageInfoGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./Detail/StageInfoGroup/DifficultValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./Detail/StageInfoGroup/AngryGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_angryRoot;

	[AutoBind("./Detail/StageInfoGroup/ConditionGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_conditionPool;

	[AutoBind("./Detail/StageInfoGroup/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_startBtn;

	[AutoBind("./Detail/StageInfoGroup/AttackButton/EnergyImage/EnergyValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_energyCostText;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	[AutoBind("./Detail/StageInfoGroup/DangerousGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bossObj;

	[AutoBind("./Detail/StageInfoGroup/MapImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_mapImage;

	[AutoBind("./UseArrow", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_sweepTipTrans;

	public Action<int, int> actionOnStartBtnClicked;

	public Action actionOnItemClicked;

	public Action actionOnCloseEnd;

	private List<CommonItemIconUIController> m_rewardItemCtrlList = new List<CommonItemIconUIController>();

	private CommonItemIconUIController m_usedItemCtrl;

	private CaveRaidBattleNodeInfo m_nodeInfo;

	private ConfigDataMountainAssistCampInfo m_assistConfig;

	private int m_battleSceneId;

	private int m_usedItemId;

	private bool m_isAnimating;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_startBtn.onClick.AddListener(OnStartBtnClicked);
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		m_conditionPool.Init();
		InitItemCtrl(m_rewardItemDummy1);
		InitItemCtrl(m_rewardItemDummy2);
		InitItemCtrl(m_rewardItemDummy3);
		InitItemCtrl(m_rewardItemDummy4);
		m_usedItemCtrl = UIUtility.AttachCommonItemIconCtrl(m_useItemDummy.transform, _1: true, _1: false, OnItemClicked);
	}

	public void UpdateView(CaveRaidBattleNodeInfo _1)
	{
		m_nodeInfo = _1;
		this.SetActiveSafely(_1: true);
		m_mainStateCtrl.SetToUIStateExtra("Show");
		ConfigDataMountainBattleInfo configDataMountainBattleInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleInfo(_1.info.BattleId);
		m_battleSceneId = 0;
		int num = int.MinValue;
		for (int i = 0; i < configDataMountainBattleInfo.Battle.Count; i++)
		{
			int key = configDataMountainBattleInfo.Battle.get_Item(i).Key;
			if (key > num && key <= _1.config.Level)
			{
				num = key;
				m_battleSceneId = configDataMountainBattleInfo.Battle.get_Item(i).Value;
			}
		}
		m_sweepTipTrans.SetActiveSafely(CaveRaidSweepTipUITask.IsLastBossFight());
		m_bossObj.SetActiveSafely(_1.config.Type == MountainBattleNodeType.MountainBattleNodeType_Boss);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_battleSceneId);
		MountainCurrentNodeState mountainCurrentNodeState = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024Kyd();
		m_energyCostText.text = configDataMountainBattleInfo.EnergySuccess.ToString();
		SetConditions(ConfigDataUtils._0024MGb(configDataBattleSceneInfo.AttackWinDescStrKey));
		m_angryRoot.SetActiveSafely(mountainCurrentNodeState.BattleIsAngry);
		string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_LevelFormat);
		m_levelText.text = string.Format(format, _1.config.Level);
		m_nameText.text = configDataMountainBattleInfo.Name;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataMountainBattleInfo.CharacterID);
		if (configDataCharacterInfo != null && configDataCharacterInfo.GetCharacterShowInfo() != null)
		{
			m_mapImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterShowInfo().Head);
		}
		m_assistConfig = ConfigDataLoader.Instance.GetConfigDataMountainAssistCampInfo(_1.info.BattleAssistId);
		m_descText.text = ConfigDataUtils._0024MGb(m_assistConfig.DescStrKey);
		SetUseItem(null);
		UIUtility.RefreshItemCtrlListByDropGroup(m_rewardItemCtrlList, _1.config.Reward);
		m_isAnimating = false;
	}

	public void SetUseItem(BagItem _1)
	{
		if (_1 != null)
		{
			m_usedItemId = _1.m_itemId;
			m_usedItemCtrl.SetActiveSafely(_1: true);
			m_usedItemCtrl.SetItemInfo(_1, _1: false, CharacterDetailDataType.Normal);
			int num = -1;
			ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(_1.m_itemId);
			if (configDataMountainItemInfo.Type == MountainItemType.MountainItemType_AssistReplace)
			{
				for (int i = 0; i < configDataMountainItemInfo.FuncParam3.Count; i++)
				{
					IntPair intPair = configDataMountainItemInfo.FuncParam3.get_Item(i);
					if (intPair.Key == m_assistConfig.ID)
					{
						num = intPair.Value;
						break;
					}
				}
			}
			ConfigDataMountainAssistCampInfo configDataMountainAssistCampInfo = ConfigDataLoader.Instance.GetConfigDataMountainAssistCampInfo(num);
			if (configDataMountainAssistCampInfo != null)
			{
				FrameworkUnityUtil.SetGameObjectActive(m_itemDescTitle, _1: true);
				m_itemDescText.enabled = true;
				m_itemDescText.text = ConfigDataUtils._0024MGb(configDataMountainAssistCampInfo.DescStrKey);
			}
			else
			{
				FrameworkUnityUtil.SetGameObjectActive(m_itemDescTitle, _1: false);
				m_itemDescText.enabled = false;
			}
		}
		else
		{
			m_usedItemId = 0;
			FrameworkUnityUtil.SetGameObjectActive(m_itemDescTitle, _1: false);
			m_itemDescText.enabled = false;
			m_usedItemCtrl.SetActiveSafely(_1: false);
		}
	}

	private void SetConditions(string _1)
	{
		m_conditionPool.ReleaseAll();
		string[] array = _1.Split('/');
		for (int i = 0; i < array.Length; i++)
		{
			m_conditionPool.FetchComponent<Text>().text = array[i];
		}
	}

	private void OnStartBtnClicked()
	{
		if (actionOnStartBtnClicked != null)
		{
			actionOnStartBtnClicked(m_battleSceneId, m_usedItemId);
		}
	}

	private void OnCloseBtnClicked()
	{
		if (m_isAnimating)
		{
			return;
		}
		m_isAnimating = true;
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			m_isAnimating = false;
			if (actionOnCloseEnd != null)
			{
				actionOnCloseEnd();
			}
			this.SetActiveSafely(_1: false);
		});
	}

	private void OnItemClicked(UIControllerBase _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_usedItemId);
		if (configDataItemInfo == null)
		{
			return;
		}
		CommonUITask.Instance.ShowItemDescView(configDataItemInfo.ItemType, m_usedItemId, _1.gameObject);
		CommonUITask.Instance.SetItemDescUseBtn(_1: true, ItemDescUIController.EUseBtnState.UnLoad, () =>
		{
			if (actionOnItemClicked != null)
			{
				actionOnItemClicked();
			}
			SetUseItem(null);
		});
	}

	private void InitItemCtrl(GameObject _1)
	{
		CommonItemIconUIController item = UIUtility.AttachCommonItemIconCtrl(_1.transform, true, false);
		m_rewardItemCtrlList.Add(item);
	}
}
