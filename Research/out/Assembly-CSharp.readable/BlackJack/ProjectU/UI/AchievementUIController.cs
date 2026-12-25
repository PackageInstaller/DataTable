using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AchievementUIController : BattleResultProcessSequenceUIController, IAchievementUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./Detail/AchScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_pool;

	[AutoBind("./Detail/Prompt/PromptToggle", AutoBindAttribute.InitState.NotInit, false)]
	private CommonStateToggleUIController m_promptToggle;

	[AutoBind("./Detail/Prompt/PromptToggle/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_promptToggleTxt;

	[AutoBind("./Detail/Prompt/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	[AutoBind("./Detail/GrowingFastUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_assistGroup;

	[AutoBind("./Detail/GrowingFastUIPrefab/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_assistGroupBtn;

	[AutoBind("./Detail/GrowingFastUIPrefab/Root", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_assistPanelObj;

	[AutoBind("./Detail/GrowingFastUIPrefab/Root/DescGroup/DescTitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_assistDescText;

	private List<ConfigDataBattleAchievementInfo> m_uncompList = new List<ConfigDataBattleAchievementInfo>();

	private List<ConfigDataBattleAchievementInfo> m_compeletedList = new List<ConfigDataBattleAchievementInfo>();

	private List<ConfigDataBattleAchievementInfo> m_compeletingList = new List<ConfigDataBattleAchievementInfo>();

	private List<AchievementItemUIController> m_itemCtrlList = new List<AchievementItemUIController>();

	private int m_battleSceneId;

	private bool m_returnBtnClickable;

	private bool m_needPlay = true;

	private bool m_isAbyssChallengeNewHard;

	public override bool canStart
	{
		get
		{
			if (m_needPlay)
			{
				return base.canStart;
			}
			return false;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.Init(AssetUtility.GetAsset<GameObject>(ConstDefine.m_achievementItemResPath), OnItemInit);
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_returnBtnClickable = false;
		m_promptToggle.Initlize();
		m_promptToggle.actionOnToggleChanged = OnToggleChanged;
		gameObject.SetActiveSafely(p2: false);
		m_assistGroupBtn.onClick.AddListener(CloseAssistGroup);
		m_assistPanelObj.AddComponent<PopWindowPositionAdjustComponent>().Init(new Vector2(0.5f, 1.5f), m_assistGroup);
		m_assistGroup.SetActiveSafely(p2: false);
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		AchievementItemUIController p2 = GameObjectUtility.AddControllerToGameObject<AchievementItemUIController>(p1.obj);
		p1.AddComponent(p2);
	}

	public void UpdateView(ConfigDataBattleSceneInfo p1, List<int> p2 = null, bool p3 = true, bool p4 = false, BattleType p5 = BattleType.BattleType_None, BattleResultDataCollection p6 = null)
	{
		RefreshAchievements(p1, BattleHelper._0024HVb(p1, p5), p2, p3, p4, p5, p6);
	}

	public void UpdateAchievements(List<ConfigDataBattleAchievementInfo> p1, bool p2 = true)
	{
		RefreshAchievements(null, p1, null, p2, p5: false, BattleType.BattleType_None, null);
	}

	private void RefreshAchievements(ConfigDataBattleSceneInfo p1, List<ConfigDataBattleAchievementInfo> p2, List<int> p3, bool p4, bool p5, BattleType p6, BattleResultDataCollection p7)
	{
		m_battleSceneId = p1?.ID ?? 0;
		m_needPlay = true;
		m_pool.ReleaseAll();
		m_uncompList.Clear();
		m_compeletedList.Clear();
		m_compeletingList.Clear();
		m_itemCtrlList.Clear();
		m_isAbyssChallengeNewHard = p6 == BattleType.BattleType_AbysslChallengeNewHard && GameStaticVar.gamePlayer._0024EhD().SecondBattleSceneId != p1.ID;
		if (p2 != null)
		{
			foreach (ConfigDataBattleAchievementInfo item in p2)
			{
				if (!item.IsHide)
				{
					bool flag = ((!m_isAbyssChallengeNewHard) ? AchievementUtility.IsAchievementCompleted(item.ID) : (p7 != null && SoulAbyssNewHardUtil.IsAchievementComp(item.ID)));
					List<ConfigDataBattleAchievementInfo> list;
					if (p3 != null && p3.Contains(item.ID))
					{
						list = m_compeletingList;
					}
					else
					{
						list = ((!flag) ? m_uncompList : m_compeletedList);
					}
					list.Add(item);
				}
			}
		}
		ShowItemList(m_compeletingList, AchievementItemUIController.EState.Completing, p4);
		ShowItemList(m_uncompList, AchievementItemUIController.EState.Normal, p4);
		ShowItemList(m_compeletedList, AchievementItemUIController.EState.Complete, p4);
		m_returnBtnClickable = false;
		m_promptToggle.SetToggle(BattleStaticVar.achievementBattleSceneId == m_battleSceneId, p2: true);
		m_promptToggle.SetActiveSafely(p5);
		m_text.SetActiveSafely(p2: false);
		if (p6 == BattleType.BattleType_RiftReview)
		{
			m_text.SetActiveSafely(p2: true);
			m_text.text = StringTableId.StringTableId_RiftReviewTip3.GetString();
		}
		StringTableId p8 = ((p6 == BattleType.BattleType_GDTribulation) ? StringTableId.StringTableId_AchievementInfo1 : StringTableId.StringTableId_AchievementInfo0);
		m_promptToggleTxt.SetTextSafely(ConfigDataUtils._0024thb(p8));
	}

	public void SkipPlay()
	{
		m_needPlay = false;
	}

	private void OnReturnBtnClicked()
	{
		if (!m_returnBtnClickable)
		{
			return;
		}
		m_returnBtnClickable = false;
		foreach (AchievementItemUIController itemCtrl in m_itemCtrlList)
		{
			if (itemCtrl.canStart)
			{
				itemCtrl.SetState(AchievementItemUIController.EState.Completing, p2: true);
				itemCtrl.canStart = false;
			}
		}
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			gameObject.SetActiveSafely(p2: false);
			End();
		});
	}

	protected override void OnStartProcess()
	{
		gameObject.SetActiveSafely(p2: true);
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool p1) =>
		{
			StartSequence();
		});
	}

	protected override void OnSequenceEnd(IBattleResultProcess p1)
	{
		m_returnBtnClickable = true;
	}

	private void ShowItemList(List<ConfigDataBattleAchievementInfo> p1, AchievementItemUIController.EState p2, bool p3)
	{
		foreach (ConfigDataBattleAchievementInfo item in p1)
		{
			AchievementItemUIController achievementItemUIController = m_pool.FetchComponent<AchievementItemUIController>();
			achievementItemUIController.ActionOnBufClick = null;
			if (m_isAbyssChallengeNewHard)
			{
				achievementItemUIController.ActionOnBufClick = OnBufClick;
			}
			achievementItemUIController.UpdateView(item, p3, m_isAbyssChallengeNewHard);
			if (p2 == AchievementItemUIController.EState.Completing)
			{
				achievementItemUIController.SetState(AchievementItemUIController.EState.Normal);
				achievementItemUIController.canStart = true;
			}
			else
			{
				achievementItemUIController.SetState(p2);
				achievementItemUIController.canStart = false;
			}
			m_itemCtrlList.Add(achievementItemUIController);
			AddProcess(achievementItemUIController);
		}
	}

	private void OnToggleChanged(bool p1)
	{
		BattleStaticVar.achievementBattleSceneId = (p1 ? m_battleSceneId : 0);
	}

	private void OnBufClick(ConfigDataBattleAchievementInfo p1, GameObject p2)
	{
		if (p1 != null)
		{
			ConfigDataAbysslChallengeAchieveAssistInfo configDataAbysslChallengeAchieveAssistInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeAchieveAssistInfo(p1.NewHardAssistId);
			if (configDataAbysslChallengeAchieveAssistInfo != null)
			{
				m_assistGroup.SetActiveSafely(p2: true);
				m_assistPanelObj.GetComponent<PopWindowPositionAdjustComponent>().AdjustPosition(p2);
				m_assistDescText.SetTextSafely($"「{configDataAbysslChallengeAchieveAssistInfo.AssistName}」{configDataAbysslChallengeAchieveAssistInfo.AssistDesc}");
			}
		}
	}

	private void CloseAssistGroup()
	{
		m_assistGroup.SetActiveSafely(p2: false);
	}
}
