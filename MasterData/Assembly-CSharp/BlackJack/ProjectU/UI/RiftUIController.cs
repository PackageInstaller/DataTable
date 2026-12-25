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

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataRiftChapterInfo p1)
	{
		m_cuRiftChapterInfo = p1;
		UpdateBookListView();
		UpdateEnhanceView();
		UpdateTitleGroup();
		UpdateCurBg();
		UpdateTianDiCollect();
	}

	public void UpdateChallengeActivity(ILBOperationalActivityBase p1)
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		ConfigDataAchievementActivityExtInfo configDataAchievementActivityExtInfo = ConfigDataLoader.Instance.GetConfigDataAchievementActivityExtInfo((p1 != null && p1._0024kke(currServerTime)) ? p1._0024eke() : 0);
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
		if (p1 != null && p1._0024kke(currServerTime))
		{
			m_challengeActivityTimeText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_NoviceSpeedTime), UIUtility.TimeSpanToString(p1._0024hke() - currServerTime)));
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
				child.SetActiveSafely(p2: true);
				RiftBookItemUIController riftBookItemUIController = GameObjectUtility.AddControllerToGameObject<RiftBookItemUIController>(child);
				riftBookItemUIController.Init(list.get_Item(num), OnToggleChange);
				m_bookItemList.Add(riftBookItemUIController);
			}
			else
			{
				child.SetActiveSafely(p2: false);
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
			RiftUIChapterItemController riftUIChapterItemController = m_chapterCtrlPool.Allocate(out var p);
			if (riftUIChapterItemController != null)
			{
				int iD = item.Value.ID;
				int p2 = 0;
				bool p3 = m_playerContext.GamePlayer._0024RXD(iD, out p2);
				RiftChapterBehavieInfo p4 = m_playerContext.GamePlayer._0024TAD(iD);
				riftUIChapterItemController.Initialize(item.Value, num, p4, p3);
				if (p)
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
		m_enhanceViewItem.gameObject.SetActiveSafely(p2: false);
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
			GameObject p = AssetUtility.GetAsset(m_lastChapterBg) as GameObject;
			m_curSelectBg = GameObjectInstanteUtil.Instantiate(p);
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

	private void PlayEnterVideo(int p1)
	{
		ConfigDataRiftBookInfo configDataRiftBookInfo = ConfigDataLoader.Instance.GetConfigDataRiftBookInfo(p1);
		if (configDataRiftBookInfo == null)
		{
			return;
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataRiftBookInfo.CutInVideoID);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				RiftUtils.SetPVRedPoint(p1);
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
			m_curChapterDescText.text = ConfigDataUtils._0024Shb(chapterConfInfo.DescStrKey);
			ConfigDataRiftChapterInfo riftChapterInfo = RiftUtils.GetRiftChapterInfo(RiftChapterDifficult.RiftChapterDifficult_Normal, chapterConfInfo);
			RiftChapterBehavieInfo p = m_playerContext.GamePlayer._0024TAD(riftChapterInfo?.ID ?? 0);
			ConfigDataRiftChapterInfo riftChapterInfo2 = RiftUtils.GetRiftChapterInfo(RiftChapterDifficult.RiftChapterDifficult_Hard, chapterConfInfo);
			RiftChapterBehavieInfo p2 = m_playerContext.GamePlayer._0024TAD(riftChapterInfo2?.ID ?? 0);
			ConfigDataRiftChapterInfo riftChapterInfo3 = RiftUtils.GetRiftChapterInfo(RiftChapterDifficult.RiftChapterDifficult_Difficult, chapterConfInfo);
			RiftChapterBehavieInfo p3 = m_playerContext.GamePlayer._0024TAD(riftChapterInfo3?.ID ?? 0);
			SetGroupInfo(m_normalGroup, p, riftChapterInfo);
			SetGroupInfo(m_hardGroup, p2, riftChapterInfo2);
			SetGroupInfo(m_difficultGroup, p3, riftChapterInfo3);
		}
	}

	private void SetGroupInfo(GameObject p1, RiftChapterBehavieInfo p2, ConfigDataRiftChapterInfo p3)
	{
		if (!(null == p1))
		{
			p1.SetActive(p2 != null && p3 != null);
			if (p3 != null && p2 != null)
			{
				SetTitleValue(p1.transform.Find("Star").gameObject, (p2 == null) ? string.Empty : p2.m_gotStarCount.ToString(), GetChapterSCountMax(p3.ID).ToString());
				SetTitleValue(p1.transform.Find("Ach").gameObject, (p2 == null) ? string.Empty : RiftUtils.GetBattleShowAchNum(p2.m_gainedAchievements).ToString(), GetChapterAchCountMax(p3.ID).ToString());
				SetTitleValue(p1.transform.Find("Chest").gameObject, (p2 == null) ? string.Empty : p2.m_levelTreaurseIds.Count.ToString(), GetChapterBoxCountMax(p3.ID).ToString());
			}
		}
	}

	private void SetTitleValue(GameObject p1, string p2, string p3)
	{
		if (!(null == p1))
		{
			Text component = p1.transform.Find("ValueText").GetComponent<Text>();
			if ((bool)component)
			{
				component.text = p2;
			}
			Text component2 = p1.transform.Find("DenominatorText").GetComponent<Text>();
			if ((bool)component)
			{
				component2.text = p3;
			}
		}
	}

	private int GetChapterSCountMax(int p1)
	{
		int num = 0;
		foreach (ConfigDataRiftSectionInfo riftSectionInfo in ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p1).RiftSectionInfos)
		{
			if (riftSectionInfo.RiftLevelInfo != null && riftSectionInfo.SectionBehavieType == RiftSectionBehavieType.RiftSectionBehavieType_Scenario)
			{
				num += 3;
			}
		}
		return num;
	}

	private int GetChapterAchCountMax(int p1)
	{
		int num = 0;
		foreach (ConfigDataRiftSectionInfo riftSectionInfo in ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p1).RiftSectionInfos)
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

	private int GetChapterBoxCountMax(int p1)
	{
		int num = 0;
		foreach (ConfigDataRiftSectionInfo riftSectionInfo in ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p1).RiftSectionInfos)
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

	private void SetChapterItem(RiftUIChapterItemController p1)
	{
		m_curChapterItemCtrl = p1;
		m_cuRiftChapterInfo = m_curChapterItemCtrl.ChapterConfInfo;
		UpdateTitleGroup();
		UpdateCurBg();
		if (EventOnChangeRiftChapter != null)
		{
			EventOnChangeRiftChapter(m_cuRiftChapterInfo);
		}
	}

	private void OnChapterIconClick(RiftUIChapterItemController p1)
	{
		if (p1.IsInDrag())
		{
			return;
		}
		if (p1 == m_curChapterItemCtrl)
		{
			if (EventOnSelectRiftChapter != null)
			{
				EventOnSelectRiftChapter(p1.ChapterConfInfo);
			}
		}
		else
		{
			m_enhanceView.SetHorizontalTargetItemIndex(p1);
		}
	}

	private void OnChapterIconSelect(RiftUIChapterItemController p1)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_ShiZhiXi_ChapterChooseAnim");
		SetChapterItem(p1);
	}

	private void SetIndexBook(int p1)
	{
		m_cuRiftBookInfo = ConfigDataLoader.Instance.GetConfigDataRiftBookInfo(p1);
		UpdateEnhanceView();
		UpdateTitleGroup();
	}

	private void OnToggleChange(int p1)
	{
		m_cuRiftChapterInfo = RiftUtils.GetLatestChapterInfo(p1);
		SetIndexBook(p1);
		if (EventOnToggleChange != null)
		{
			EventOnToggleChange(p1);
		}
	}

	public void SetSelectBook(int p1)
	{
		m_cuRiftChapterInfo = RiftUtils.GetLatestChapterInfo(p1);
		SetIndexBook(p1);
		foreach (RiftBookItemUIController bookItem in m_bookItemList)
		{
			bookItem.SetOn(p1);
		}
		EventOnToggleChange?.Invoke(p1);
	}
}
