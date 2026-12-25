using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeDailyInternalUIController : UIControllerBase
{
	private GameObjectPool<CommonItemIconUIController> m_itemPool = new GameObjectPool<CommonItemIconUIController>();

	[AutoBind("./Group1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./TravelLevel/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNum;

	[AutoBind("./ItemGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./ItemGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./ItemGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./ItemGroup/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy4;

	[AutoBind("./ItemGroup2/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy5;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonGroup;

	[AutoBind("./ButtonGroup/GiveButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_giveButton;

	[AutoBind("./ButtonGroup/GotoButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_gotoButton;

	[AutoBind("./ButtonGroup/FinishButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_finishButton;

	[AutoBind("./ItemGroup/Text/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_completeNum;

	[AutoBind("./ItemGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup2;

	public StaticActor Actor { get; private set; }

	public HomeTravelCharacterInfo HomeCharInfo { get; private set; }

	public ConfigDataHomeCharacterDailyMissionInfo ConfDailyMissionInfo { get; private set; }

	public ConfigDataCharacterAchievementInfo ConfDailyAchievementInfo { get; private set; }

	public ILBStaticActorProcessingAchievement ProcessingAchievement { get; private set; }

	public event Action<HomeDailyInternalUIController> EventOnGive;

	public event Action<HomeDailyInternalUIController> EventOnGo;

	public event Action<HomeDailyInternalUIController> EventOnFinish;

	public void ShowView(StaticActor p1, HomeTravelCharacterInfo p2)
	{
		Actor = p1;
		HomeCharInfo = p2;
		int dailyMission = p2.DailyMission;
		ConfDailyMissionInfo = ConfigDataLoader.Instance.GetConfigDataHomeCharacterDailyMissionInfo(dailyMission);
		ConfDailyAchievementInfo = ((ConfDailyMissionInfo != null) ? ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(ConfDailyMissionInfo.ID) : null);
		ProcessingAchievement = ((ConfDailyMissionInfo != null) ? p1._0024mLd(ConfDailyMissionInfo.ID) : null);
		ShowInternal();
	}

	public void CleanCache()
	{
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_giveButton.onClick.AddListener(OnGiveCb);
		m_gotoButton.onClick.AddListener(OnGoCb);
		m_finishButton.onClick.AddListener(OnFinishCb);
		m_itemPool.Setup(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_itemDummy1);
	}

	private void ShowInternal()
	{
		ShowReward();
		ShowBtnGroup();
		m_descText.text = ConfigDataUtils._0024Shb(ConfDailyAchievementInfo.AchieveDescStrKey);
		m_textNum.text = ConfDailyMissionInfo.Exp.ToString();
		int homeReputationLeftCount = HomeUtility.GetHomeReputationLeftCount();
		m_completeNum.text = homeReputationLeftCount + "/" + ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_HomeDailyMissionCountLimit);
	}

	private void ShowReward()
	{
		int dropReward = ConfDailyAchievementInfo.DropReward;
		CharacterAchievementCompleteType completeType = ConfDailyAchievementInfo.CompleteType;
		List<BagItem> p = new List<BagItem>();
		CommonLogicUtil.ConvertDropIdToBagItemBase(dropReward, out p);
		m_itemPool.Deactive();
		GameObject[] array = new GameObject[4] { m_itemDummy1, m_itemDummy2, m_itemDummy3, m_itemDummy4 };
		for (int i = 0; i < array.Length && i < p.Count; i++)
		{
			bool p2 = false;
			CommonItemIconUIController commonItemIconUIController = m_itemPool.Allocate(out p2, array[i]);
			commonItemIconUIController.SetItemInfo(p.get_Item(i), p2: false);
			commonItemIconUIController.RegisterDefaultItemClick();
		}
		m_itemGroup2.SetActiveSafely(p2: false);
		if (completeType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_RecoverItem)
		{
			m_itemGroup2.SetActiveSafely(p2: true);
			ItemInfo itemInfo = new ItemInfo();
			itemInfo.ItemId = ConfDailyAchievementInfo.P1;
			itemInfo.Count = ConfDailyAchievementInfo.P2;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfDailyAchievementInfo.P1);
			itemInfo.ItemType = configDataItemInfo.ItemType;
			int p3 = GameStaticVar.gamePlayer._0024Sud(ConfDailyAchievementInfo.P1, itemInfo.ItemType);
			bool p4 = false;
			CommonItemIconUIController commonItemIconUIController2 = m_itemPool.Allocate(out p4, m_itemDummy5);
			commonItemIconUIController2.SetItemInfo(itemInfo);
			commonItemIconUIController2.RegisterDefaultItemClick();
			string numberStr = UIUtility.GetNumberStr(p3, ConfDailyAchievementInfo.P2);
			commonItemIconUIController2.SetItemCountStr(numberStr);
			if (ProcessingAchievement != null && ProcessingAchievement._0024GLd())
			{
				commonItemIconUIController2.SetItemCountStr(ConfDailyAchievementInfo.P2.ToString());
			}
		}
	}

	private void ShowBtnGroup()
	{
		m_gotoButton.SetActiveSafely(p2: false);
		m_finishButton.SetActiveSafely(p2: false);
		m_giveButton.SetActiveSafely(p2: false);
		if (ProcessingAchievement == null || (ProcessingAchievement._0024GLd() && ProcessingAchievement._0024hLd()))
		{
			m_buttonGroup.SetActiveSafely(p2: false);
			return;
		}
		bool flag = ProcessingAchievement._0024GLd();
		bool flag2 = ProcessingAchievement._0024hLd();
		if (ProcessingAchievement._0024ELd().CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_RecoverItem)
		{
			if (!flag)
			{
				m_giveButton.SetActiveSafely(p2: true);
			}
			else if (!flag2)
			{
				m_finishButton.SetActiveSafely(p2: true);
			}
		}
		else if (!flag)
		{
			m_gotoButton.SetActiveSafely(p2: true);
		}
		else if (!flag2)
		{
			m_finishButton.SetActiveSafely(p2: true);
		}
	}

	private void OnGiveCb()
	{
		if (EventOnGive != null)
		{
			EventOnGive(this);
		}
	}

	private void OnGoCb()
	{
		if (EventOnGo != null)
		{
			EventOnGo(this);
		}
	}

	private void OnFinishCb()
	{
		if (EventOnFinish != null)
		{
			EventOnFinish(this);
		}
	}
}
