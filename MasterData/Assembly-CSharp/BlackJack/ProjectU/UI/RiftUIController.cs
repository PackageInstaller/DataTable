using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class RiftUIController : UIControllerBase
{
	private ConfigDataRiftBookInfo m_cuRiftBookInfo;

	private RiftUIChapterItemController m_curChapterItemCtrl;

	private GameObjectPool<RiftUIChapterItemController> m_chapterCtrlPool;

	private ConfigDataRiftChapterInfo m_cuRiftChapterInfo;

	private List<RiftBookItemUIController> m_bookItemList = new List<RiftBookItemUIController>();

	private GameObject m_curSelectBg;

	private string m_lastChapterBg;

	private int m_lastPVBookId;

	[AutoBind("./ChapterBGPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bg;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_quitBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ExplainButton;

	[AutoBind("./EnhanceScrollview", AutoBindAttribute.InitState.NotInit, false)]
	public EnhanceScrollView m_enhanceView;

	[AutoBind("./EnhanceScrollview/EnhanceItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enhanceViewItem;

	[AutoBind("./LevelListToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public EnhanceScrollView m_bookEnhanceView;

	[AutoBind("./LevelListToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bookItemRoot;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	[AutoBind("./ShiXiButton", AutoBindAttribute.InitState.Inactive, false)]
	public ButtonEx m_challengeActivityButton;

	[AutoBind("./ShiXiButton/TimeTextt", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_challengeActivityTimeText;

	[AutoBind("./LevelTypeDescScrollView/Viewport/Content/LevelTypeDescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curChapterDescText;

	[AutoBind("./LevelInfoGroup/AchGroup/Normal", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_normalGroup;

	[AutoBind("./LevelInfoGroup/AchGroup/Hard", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hardGroup;

	[AutoBind("./LevelInfoGroup/AchGroup/Difficult", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_difficultGroup;

	[AutoBind("./LevelInfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelInfoGroup;

	[AutoBind("./TianDiJiButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_TianDiCollectButton;

	[AutoBind("./TianDiJiButton/TagGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_TianDiCollecNewTip;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<ConfigDataRiftChapterInfo> EventOnSelectRiftChapter;

	public event Action<ConfigDataRiftChapterInfo> EventOnChangeRiftChapter;

	public event Action<int> EventOnToggleChange;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataRiftChapterInfo _1)
	{
		m_cuRiftChapterInfo = _1;
		UpdateBookListView();
		UpdateEnhanceView();
		UpdateTitleGroup();
		UpdateCurBg();
		UpdateTianDiCollect();
	}

	public void UpdateChallengeActivity(ILBOperationalActivityBase _1)
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		ConfigDataAchievementActivityExtInfo configDataAchievementActivityExtInfo = ConfigDataLoader.Instance.GetConfigDataAchievementActivityExtInfo((_1 != null && _1._0024vIe(currServerTime)) ? _1._0024pIe() : 0);
		int num = 0;
		if (configDataAchievementActivityExtInfo != null)
		{
			ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(configDataAchievementActivityExtInfo.Params.GetValueSafely(0, 0));
			if (configDataRiftChapterInfo != null)
			{
				num = configDataRiftChapterInfo.RiftBookInfo.ID;
			}
		}
		m_challengeActivityButton.SetActiveSafely(num == m_cuRiftBookInfo.ID);
		if (_1 != null && _1._0024vIe(currServerTime))
		{
			m_challengeActivityTimeText.SetTextSafely(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_NoviceSpeedTime), UIUtility.TimeSpanToString(_1._0024sIe() - currServerTime)));
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_chapterCtrlPool = new GameObjectPool<RiftUIChapterItemController>();
		m_chapterCtrlPool.Setup(m_enhanceViewItem, m_enhanceView.gameObject);
		m_bookItemList.Clear();
		List<int> list = ConfigDataLoader.Instance.GetAllConfigDataRiftBookInfo().Keys.ToList();
		list.Sort();
		int num = 0;
		foreach (GameObject child in m_bookItemRoot.GetChildren())
		{
			if (num < list.Count)
			{
				child.SetActiveSafely(_1: true);
				RiftBookItemUIController riftBookItemUIController = GameObjectUtility.AddControllerToGameObject<RiftBookItemUIController>(child);
				riftBookItemUIController.Init(list.get_Item(num), OnToggleChange);
				m_bookItemList.Add(riftBookItemUIController);
			}
			else
			{
				child.SetActiveSafely(_1: false);
			}
			num++;
		}
	}

	private void UpdateTianDiCollect()
	{
		m_TianDiCollecNewTip.SetActiveSafely(TianDiJiUITask.HasNewChapter());
		m_TianDiCollectButton.SetActiveSafely(TianDiJiUITask.IsOpen());
	}

	private void UpdateBookListView()
	{
		int num = 1;
		if (m_cuRiftChapterInfo != null)
		{
			num = m_cuRiftChapterInfo.RiftBookInfo.ID;
		}
		SetIndexBook(num);
		foreach (RiftBookItemUIController bookItem in m_bookItemList)
		{
			bookItem.SetOn(num);
		}
	}

	private void UpdateEnhanceView()
	{
		if (m_cuRiftBookInfo == null)
		{
			Debug.LogError("in UpdateEnhanceView, curBook is null ");
			return;
		}
		m_chapterCtrlPool.Deactive();
		m_enhanceView.listEnhanceItems.Clear();
		m_curChapterItemCtrl = null;
		Dictionary<int, ConfigDataRiftChapterInfo> allConfigDataRiftChapterInfo = ConfigDataLoader.Instance.GetAllConfigDataRiftChapterInfo();
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataRiftChapterInfo> item in allConfigDataRiftChapterInfo)
		{
			if (item.Value.Hard == RiftChapterDifficult.RiftChapterDifficult_Hard || !m_cuRiftBookInfo.Chapters.Contains(item.Value.ID))
			{
				continue;
			}
			RiftUIChapterItemController riftUIChapterItemController = m_chapterCtrlPool.Allocate(out var );
			if (riftUIChapterItemController != null)
			{
				int iD = item.Value.ID;
				int _2 = 0;
				bool flag = m_playerContext.GamePlayer._0024PWD(iD, out _2);
				RiftChapterBehavieInfo riftChapterBehavieInfo = m_playerContext.GamePlayer._0024RZd(iD);
				riftUIChapterItemController.Initialize(item.Value, num, riftChapterBehavieInfo, flag);
				if ()
				{
					riftUIChapterItemController.EventOnChapterItemClick += OnChapterIconClick;
					riftUIChapterItemController.EventOnChapterItemSelect += OnChapterIconSelect;
				}
			}
			m_enhanceView.listEnhanceItems.Add(riftUIChapterItemController);
			num++;
		}
		if (m_chapterCtrlPool.GetList().Count > 0)
		{
			if (m_cuRiftChapterInfo != null)
			{
				List<RiftUIChapterItemController> list = m_chapterCtrlPool.GetList();
				for (int i = 0; i < list.Count; i++)
				{
					ConfigDataRiftChapterInfo chapterConfInfo = list.get_Item(i).ChapterConfInfo;
					ConfigDataRiftChapterInfo riftChapterInfo = RiftUtils.GetRiftChapterInfo(RiftChapterDifficult.RiftChapterDifficult_Normal, chapterConfInfo);
					ConfigDataRiftChapterInfo riftChapterInfo2 = RiftUtils.GetRiftChapterInfo(RiftChapterDifficult.RiftChapterDifficult_Hard, chapterConfInfo);
					ConfigDataRiftChapterInfo riftChapterInfo3 = RiftUtils.GetRiftChapterInfo(RiftChapterDifficult.RiftChapterDifficult_Difficult, chapterConfInfo);
					if ((chapterConfInfo != null && chapterConfInfo.ID == m_cuRiftChapterInfo.ID) || (riftChapterInfo != null && riftChapterInfo.ID == m_cuRiftChapterInfo.ID) || (riftChapterInfo2 != null && riftChapterInfo2.ID == m_cuRiftChapterInfo.ID) || (riftChapterInfo3 != null && riftChapterInfo3.ID == m_cuRiftChapterInfo.ID))
					{
						m_curChapterItemCtrl = list.get_Item(i);
						break;
					}
				}
			}
			if (null == m_curChapterItemCtrl)
			{
				m_curChapterItemCtrl = m_chapterCtrlPool.GetList().get_Item(0);
			}
		}
		if (m_curChapterItemCtrl != null)
		{
			m_enhanceView.Initlize(m_curChapterItemCtrl.IndexCtrl);
		}
		m_enhanceViewItem.gameObject.SetActiveSafely(_1: false);
	}

	private void UpdateCurBg()
	{
		if (m_lastChapterBg != m_curChapterItemCtrl.ChapterConfInfo.ChapterBGPrefabName)
		{
			m_lastChapterBg = m_curChapterItemCtrl.ChapterConfInfo.ChapterBGPrefabName;
			if (m_curSelectBg != null)
			{
				UnityEngine.Object.Destroy(m_curSelectBg);
			}
			GameObject gameObject = AssetUtility.GetAsset(m_lastChapterBg) as GameObject;
			m_curSelectBg = GameObjectInstanteUtil.Instantiate(gameObject);
			m_curSelectBg.transform.SetParent(m_bg.transform, worldPositionStays: false);
		}
		if (m_lastPVBookId != m_curChapterItemCtrl.ChapterConfInfo.RiftBookInfo.ID)
		{
			m_lastPVBookId = m_curChapterItemCtrl.ChapterConfInfo.RiftBookInfo.ID;
			if (RiftUtils.NeedPlayPV(m_lastPVBookId))
			{
				PlayEnterVideo(m_lastPVBookId);
			}
		}
	}

	private void PlayEnterVideo(int _1)
	{
		ConfigDataRiftBookInfo configDataRiftBookInfo = ConfigDataLoader.Instance.GetConfigDataRiftBookInfo(_1);
		if (configDataRiftBookInfo == null)
		{
			return;
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataRiftBookInfo.CutInVideoID);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				RiftUtils.SetPVRedPoint(_1);
			});
		}
	}

	private void UpdateTitleGroup()
	{
		m_levelInfoGroup.SetActiveSafely(m_curChapterItemCtrl.IsUnLock);
		m_curChapterDescText.SetActiveSafely(m_curChapterItemCtrl.IsUnLock);
		if (m_curChapterItemCtrl.IsUnLock)
		{
			ConfigDataRiftChapterInfo chapterConfInfo = m_curChapterItemCtrl.ChapterConfInfo;
			m_curChapterDescText.text = ConfigDataUtils._0024MGb(chapterConfInfo.DescStrKey);
			ConfigDataRiftChapterInfo riftChapterInfo = RiftUtils.GetRiftChapterInfo(RiftChapterDifficult.RiftChapterDifficult_Normal, chapterConfInfo);
			RiftChapterBehavieInfo riftChapterBehavieInfo = m_playerContext.GamePlayer._0024RZd(riftChapterInfo?.ID ?? 0);
			ConfigDataRiftChapterInfo riftChapterInfo2 = RiftUtils.GetRiftChapterInfo(RiftChapterDifficult.RiftChapterDifficult_Hard, chapterConfInfo);
			RiftChapterBehavieInfo riftChapterBehavieInfo2 = m_playerContext.GamePlayer._0024RZd(riftChapterInfo2?.ID ?? 0);
			ConfigDataRiftChapterInfo riftChapterInfo3 = RiftUtils.GetRiftChapterInfo(RiftChapterDifficult.RiftChapterDifficult_Difficult, chapterConfInfo);
			RiftChapterBehavieInfo riftChapterBehavieInfo3 = m_playerContext.GamePlayer._0024RZd(riftChapterInfo3?.ID ?? 0);
			SetGroupInfo(m_normalGroup, riftChapterBehavieInfo, riftChapterInfo);
			SetGroupInfo(m_hardGroup, riftChapterBehavieInfo2, riftChapterInfo2);
			SetGroupInfo(m_difficultGroup, riftChapterBehavieInfo3, riftChapterInfo3);
		}
	}

	private void SetGroupInfo(GameObject _1, RiftChapterBehavieInfo _1, ConfigDataRiftChapterInfo _1)
	{
		if (!(null == _1))
		{
			_1.SetActive(_1 != null && _1 != null);
			if (_1 != null && _1 != null)
			{
				SetTitleValue(_1.transform.Find("Star").gameObject, (_1 == null) ? string.Empty : _1.m_gotStarCount.ToString(), GetChapterSCountMax(_1.ID).ToString());
				SetTitleValue(_1.transform.Find("Ach").gameObject, (_1 == null) ? string.Empty : RiftUtils.GetBattleShowAchNum(_1.m_gainedAchievements).ToString(), GetChapterAchCountMax(_1.ID).ToString());
				SetTitleValue(_1.transform.Find("Chest").gameObject, (_1 == null) ? string.Empty : _1.m_levelTreaurseIds.Count.ToString(), GetChapterBoxCountMax(_1.ID).ToString());
			}
		}
	}

	private void SetTitleValue(GameObject _1, string _1, string _1)
	{
		if (!(null == _1))
		{
			Text component = _1.transform.Find("ValueText").GetComponent<Text>();
			if ((bool)component)
			{
				component.text = _1;
			}
			Text component2 = _1.transform.Find("DenominatorText").GetComponent<Text>();
			if ((bool)component)
			{
				component2.text = _1;
			}
		}
	}

	private int GetChapterSCountMax(int _1)
	{
		int num = 0;
		foreach (ConfigDataRiftSectionInfo riftSectionInfo in ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(_1).RiftSectionInfos)
		{
			if (riftSectionInfo.RiftLevelInfo != null && riftSectionInfo.SectionBehavieType == RiftSectionBehavieType.RiftSectionBehavieType_Scenario)
			{
				num += 3;
			}
		}
		return num;
	}

	private int GetChapterAchCountMax(int _1)
	{
		int num = 0;
		foreach (ConfigDataRiftSectionInfo riftSectionInfo in ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(_1).RiftSectionInfos)
		{
			if (riftSectionInfo.RiftLevelInfo != null)
			{
				int battleSceneId = riftSectionInfo.RiftLevelInfo.BattleSceneId;
				ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleSceneId);
				if (configDataBattleSceneInfo != null)
				{
					num += RiftUtils.GetBattleShowAchNum(configDataBattleSceneInfo.BattleAchievementIds);
				}
			}
		}
		return num;
	}

	private int GetChapterBoxCountMax(int _1)
	{
		int num = 0;
		foreach (ConfigDataRiftSectionInfo riftSectionInfo in ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(_1).RiftSectionInfos)
		{
			if (riftSectionInfo.RiftLevelInfo != null)
			{
				int battleSceneId = riftSectionInfo.RiftLevelInfo.BattleSceneId;
				ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleSceneId);
				if (configDataBattleSceneInfo != null)
				{
					num += configDataBattleSceneInfo.BattleTreasureBoxIds.Count;
				}
			}
		}
		return num;
	}

	private void SetChapterItem(RiftUIChapterItemController _1)
	{
		m_curChapterItemCtrl = _1;
		m_cuRiftChapterInfo = m_curChapterItemCtrl.ChapterConfInfo;
		UpdateTitleGroup();
		UpdateCurBg();
		if (EventOnChangeRiftChapter != null)
		{
			EventOnChangeRiftChapter(m_cuRiftChapterInfo);
		}
	}

	private void OnChapterIconClick(RiftUIChapterItemController _1)
	{
		if (_1.IsInDrag())
		{
			return;
		}
		if (_1 == m_curChapterItemCtrl)
		{
			if (EventOnSelectRiftChapter != null)
			{
				EventOnSelectRiftChapter(_1.ChapterConfInfo);
			}
		}
		else
		{
			m_enhanceView.SetHorizontalTargetItemIndex(_1);
		}
	}

	private void OnChapterIconSelect(RiftUIChapterItemController _1)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_ShiZhiXi_ChapterChooseAnim");
		SetChapterItem(_1);
	}

	private void SetIndexBook(int _1)
	{
		m_cuRiftBookInfo = ConfigDataLoader.Instance.GetConfigDataRiftBookInfo(_1);
		UpdateEnhanceView();
		UpdateTitleGroup();
	}

	private void OnToggleChange(int _1)
	{
		m_cuRiftChapterInfo = RiftUtils.GetLatestChapterInfo(_1);
		SetIndexBook(_1);
		if (EventOnToggleChange != null)
		{
			EventOnToggleChange(_1);
		}
	}

	public void SetSelectBook(int _1)
	{
		m_cuRiftChapterInfo = RiftUtils.GetLatestChapterInfo(_1);
		SetIndexBook(_1);
		foreach (RiftBookItemUIController bookItem in m_bookItemList)
		{
			bookItem.SetOn(_1);
		}
		EventOnToggleChange?.Invoke(_1);
	}
}
