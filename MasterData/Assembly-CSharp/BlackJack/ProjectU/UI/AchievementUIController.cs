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
		gameObject.SetActiveSafely(_1: false);
		m_assistGroupBtn.onClick.AddListener(CloseAssistGroup);
		m_assistPanelObj.AddComponent<PopWindowPositionAdjustComponent>().Init(new Vector2(0.5f, 1.5f), m_assistGroup);
		m_assistGroup.SetActiveSafely(_1: false);
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		AchievementItemUIController achievementItemUIController = GameObjectUtility.AddControllerToGameObject<AchievementItemUIController>(_1.obj);
		_1.AddComponent(achievementItemUIController);
	}

	public void UpdateView(ConfigDataBattleSceneInfo _1, List<int> _1 = null, bool _1 = true, bool _1 = false, BattleType _1 = BattleType.BattleType_None, BattleResultDataCollection _1 = null)
	{
		m_battleSceneId = _1.ID;
		m_needPlay = true;
		m_pool.ReleaseAll();
		m_uncompList.Clear();
		m_compeletedList.Clear();
		m_compeletingList.Clear();
		m_itemCtrlList.Clear();
		m_isAbyssChallengeNewHard = _1 == BattleType.BattleType_AbysslChallengeNewHard && GameStaticVar.gamePlayer._0024ebD().SecondBattleSceneId != _1.ID;
		List<ConfigDataBattleAchievementInfo> list = BattleHelper._0024VUb(_1, _1);
		if (list != null)
		{
			foreach (ConfigDataBattleAchievementInfo item in list)
			{
				if (!item.IsHide)
				{
					bool flag = ((!m_isAbyssChallengeNewHard) ? AchievementUtility.IsAchievementCompleted(item.ID) : (_1 != null && SoulAbyssNewHardUtil.IsAchievementComp(item.ID)));
					List<ConfigDataBattleAchievementInfo> list2;
					if (_1 != null && _1.Contains(item.ID))
					{
						list2 = m_compeletingList;
					}
					else
					{
						list2 = ((!flag) ? m_uncompList : m_compeletedList);
					}
					list2.Add(item);
				}
			}
		}
		ShowItemList(m_compeletingList, AchievementItemUIController.EState.Completing, _1);
		ShowItemList(m_uncompList, AchievementItemUIController.EState.Normal, _1);
		ShowItemList(m_compeletedList, AchievementItemUIController.EState.Complete, _1);
		m_returnBtnClickable = false;
		m_promptToggle.SetToggle(BattleStaticVar.achievementBattleSceneId == m_battleSceneId, _1: true);
		m_promptToggle.SetActiveSafely(_1);
		m_text.SetActiveSafely(_1: false);
		if (_1 == BattleType.BattleType_RiftReview)
		{
			m_text.SetActiveSafely(_1: true);
			m_text.text = StringTableId.StringTableId_RiftReviewTip3.GetString();
		}
		StringTableId stringTableId = ((_1 == BattleType.BattleType_GDTribulation) ? StringTableId.StringTableId_AchievementInfo1 : StringTableId.StringTableId_AchievementInfo0);
		m_promptToggleTxt.SetTextSafely(ConfigDataUtils._0024KGb(stringTableId));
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
				itemCtrl.SetState(AchievementItemUIController.EState.Completing, _1: true);
				itemCtrl.canStart = false;
			}
		}
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			gameObject.SetActiveSafely(_1: false);
			End();
		});
	}

	protected override void OnStartProcess()
	{
		gameObject.SetActiveSafely(_1: true);
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			StartSequence();
		});
	}

	protected override void OnSequenceEnd(IBattleResultProcess _1)
	{
		m_returnBtnClickable = true;
	}

	private void ShowItemList(List<ConfigDataBattleAchievementInfo> _1, AchievementItemUIController.EState _1, bool _1)
	{
		foreach (ConfigDataBattleAchievementInfo item in _1)
		{
			AchievementItemUIController achievementItemUIController = m_pool.FetchComponent<AchievementItemUIController>();
			achievementItemUIController.ActionOnBufClick = null;
			if (m_isAbyssChallengeNewHard)
			{
				achievementItemUIController.ActionOnBufClick = OnBufClick;
			}
			achievementItemUIController.UpdateView(item, _1, m_isAbyssChallengeNewHard);
			if (_1 == AchievementItemUIController.EState.Completing)
			{
				achievementItemUIController.SetState(AchievementItemUIController.EState.Normal);
				achievementItemUIController.canStart = true;
			}
			else
			{
				achievementItemUIController.SetState(_1);
				achievementItemUIController.canStart = false;
			}
			m_itemCtrlList.Add(achievementItemUIController);
			AddProcess(achievementItemUIController);
		}
	}

	private void OnToggleChanged(bool _1)
	{
		BattleStaticVar.achievementBattleSceneId = (_1 ? m_battleSceneId : 0);
	}

	private void OnBufClick(ConfigDataBattleAchievementInfo _1, GameObject _1)
	{
		if (_1 != null)
		{
			ConfigDataAbysslChallengeAchieveAssistInfo configDataAbysslChallengeAchieveAssistInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeAchieveAssistInfo(_1.NewHardAssistId);
			if (configDataAbysslChallengeAchieveAssistInfo != null)
			{
				m_assistGroup.SetActiveSafely(_1: true);
				m_assistPanelObj.GetComponent<PopWindowPositionAdjustComponent>().AdjustPosition(_1);
				m_assistDescText.SetTextSafely($"「{configDataAbysslChallengeAchieveAssistInfo.AssistName}」{configDataAbysslChallengeAchieveAssistInfo.AssistDesc}");
			}
		}
	}

	private void CloseAssistGroup()
	{
		m_assistGroup.SetActiveSafely(_1: false);
	}
}
