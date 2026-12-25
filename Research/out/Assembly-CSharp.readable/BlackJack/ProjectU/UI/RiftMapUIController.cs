using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class RiftMapUIController : UIControllerBase
{
	private Dictionary<int, List<RiftMapItemBaseController>> m_dicLevelItems = new Dictionary<int, List<RiftMapItemBaseController>>();

	private List<RiftSectionBehavieInfo> m_showBehavieInfos = new List<RiftSectionBehavieInfo>();

	private RiftMapItemBaseController m_curLevelItemCtrl;

	private ConfigDataRiftChapterInfo m_chapterInfo;

	private RiftChapterBehavieInfo m_behavieInfo;

	private RiftMapChapterUIController m_mapChapterCtrl;

	private int m_sGradeNum;

	private int m_aGradeNum;

	private int m_bGradeNum;

	private GameObject m_curMapObj;

	private Dictionary<int, Dictionary<int, string>> m_toggleStates;

	public MultiDropViewCtrl m_easyMultiDropViewCtrl;

	public MultiDropViewCtrl m_hardMultiDropViewCtrl;

	public MultiDropViewCtrl m_guizhenMultiDropViewCtrl;

	private RiftYongBingButtonUIController m_yongBingButtonCtrl;

	[AutoBind("./StageInfoPanel/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bGButtonImage;

	[AutoBind("./StageInfoPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stageInfoState;

	[AutoBind("./Margin/RightToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_toggleGroupUIState;

	[AutoBind("./Margin/RightToggleGroup/ChangeEasyBtn", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_changeEasyBtn;

	[AutoBind("./Margin/RightToggleGroup/ChangeHardBtn", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_changeHardBtn;

	[AutoBind("./Margin/RightToggleGroup/ChangeHuizhenBtn", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_changeDifficultBtn;

	[AutoBind("./Margin/RightToggleGroup/UnderCircle/NormalEffectGrey/DoubleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_easyDoubleGroup;

	[AutoBind("./Margin/RightToggleGroup/UnderCircle/HardEffectGrey/DoubleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hardDoubleGroup;

	[AutoBind("./Margin/RightToggleGroup/UnderCircle/GuizhenEffectGrey/DoubleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_guizhenDoubleGroup;

	[AutoBind("./Margin/ChapterName/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_textGroupObj;

	[AutoBind("./Margin/ChapterName/TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curLevelName;

	[AutoBind("./Margin/ChapterName/TextGroup/ChapterCountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text ChapterCountText;

	[AutoBind("./Margin/ChapterName/TextGroup/ChapterNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text ChapterNameText;

	[AutoBind("./ProgressPanel/ProgressBroup/ChestButton3/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chestText3;

	[AutoBind("./ProgressPanel/ProgressBroup/ChestButton3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_chestButton3;

	[AutoBind("./ProgressPanel/ProgressBroup/ChestButton2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chestText2;

	[AutoBind("./ProgressPanel/ProgressBroup/ChestButton2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_chestButton2;

	[AutoBind("./ProgressPanel/ProgressBroup/ChestButton1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chestText1;

	[AutoBind("./ProgressPanel/ProgressBroup/ChestButton1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_chestButton1;

	[AutoBind("./ProgressPanel/ProgressBroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBarImage;

	[AutoBind("./ProgressPanel/AchGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achValueText;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ExplainButton;

	[AutoBind("./Margin/ChapterName/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_chapterSmallIcon;

	[AutoBind("./MaskImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_maskImage;

	[AutoBind("./ModianState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_modianStateCtrl;

	[AutoBind("./MoDian", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_modian;

	[AutoBind("./ChapterBGPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapGroup;

	[AutoBind("./ChapterBGPrefab/SimpleObj", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_aimObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Margin/Prefab/HardStageItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hardScrollItem;

	[AutoBind("./Margin/Prefab/GuizhenStageItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_difficultScrollItem;

	[AutoBind("./Margin/Prefab/NormalStageItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scrollItem;

	[AutoBind("./Margin/RiftMapRollView", AutoBindAttribute.InitState.NotInit, false)]
	public RollScrollView m_rollScrollView;

	[AutoBind("./Margin/RiftMapRollViewHide", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rollScrollViewHide;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	[AutoBind("./YongBinButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_yongBingButton;

	public ConfigDataRiftSectionInfo CurRiftSectionInfo
	{
		get
		{
			if (!(m_curLevelItemCtrl != null))
			{
				return null;
			}
			return m_curLevelItemCtrl.ConfSectionInfo;
		}
	}

	public RiftMapItemBaseController CurRiftSectionItem
	{
		get
		{
			if (!(m_curLevelItemCtrl != null))
			{
				return null;
			}
			return m_curLevelItemCtrl;
		}
	}

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<int, int> EventOnGetGradeReward;

	public event Action<int, RiftSectionContentType> EventOnEnterCb;

	public event Action<ConfigDataRiftChapterInfo> EventOnChangeChapter;

	public event Action<List<BagItem>> EventOnShowStarReward;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataRiftChapterInfo p1, RiftChapterBehavieInfo p2, ConfigDataRiftSectionInfo p3 = null)
	{
		m_curLevelItemCtrl = null;
		m_chapterInfo = p1;
		m_behavieInfo = p2;
		UpdateTitle();
		UpdateRollScroll(p3);
		UpdateEnterLevel();
		UpdateReward();
		UpdateMapChapterCtrl();
	}

	public void UpdateAftListUpdate(ConfigDataRiftChapterInfo p1, RiftChapterBehavieInfo p2, ConfigDataRiftSectionInfo p3 = null)
	{
		m_chapterInfo = p1;
		m_behavieInfo = p2;
		UpdateTitle();
		UpdateReward();
		UpdateRollScroll(p3);
		UpdateEnterLevel();
	}

	public void SetRiftMapInfo(ConfigDataRiftChapterInfo p1, RiftChapterBehavieInfo p2)
	{
		m_chapterInfo = p1;
		m_behavieInfo = p2;
		ShowGroupState();
	}

	public void ShowGroupState()
	{
		if (m_chapterInfo != null && m_toggleStates.ContainsKey((int)m_chapterInfo.Hard))
		{
			Dictionary<int, string> dictionary = m_toggleStates.get_Item((int)m_chapterInfo.Hard);
			if (dictionary.ContainsKey((int)m_chapterInfo.Hard))
			{
				string p = dictionary.get_Item((int)m_chapterInfo.Hard);
				m_toggleGroupUIState.SetToUIStateExtra(p);
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_chestButton1", OnBRewardCb);
		SetButtonClickListener("m_chestButton2", OnARewardCb);
		SetButtonClickListener("m_chestButton3", OnSRewardCb);
		m_changeEasyBtn.onClick.AddListener(OnChangeToEasyBtnCb);
		m_changeHardBtn.onClick.AddListener(OnChangeToHardBtnCb);
		m_changeDifficultBtn.onClick.AddListener(OnChangeToDifficultBtnCb);
		m_toggleStates = new Dictionary<int, Dictionary<int, string>>();
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
		Dictionary<int, string> dictionary3 = new Dictionary<int, string>();
		int num = 0;
		int num2 = 1;
		int num3 = 2;
		dictionary.Add(num, "StartNormal");
		dictionary.Add(num2, "NormalToHard");
		dictionary.Add(num3, "NormalToGuizhen");
		dictionary.Add(num + num2 * 10, "CanNotToHard1");
		dictionary.Add(num + num3 * 10, "CanNotToHard1");
		dictionary2.Add(num2, "StartHard");
		dictionary2.Add(num, "HardToNormal");
		dictionary2.Add(num3, "HardToGuizhen");
		dictionary2.Add(num2 + num3 * 10, "CanNotToHard2");
		dictionary3.Add(num3, "StarGuizhen");
		dictionary3.Add(num, "GuizhenToNormal");
		dictionary3.Add(num2, "GuizhenToHard");
		m_toggleStates.Add(num, dictionary);
		m_toggleStates.Add(num2, dictionary2);
		m_toggleStates.Add(num3, dictionary3);
		m_easyMultiDropViewCtrl = GameObjectUtility.AddControllerToGameObject<MultiDropViewCtrl>(m_easyDoubleGroup);
		m_hardMultiDropViewCtrl = GameObjectUtility.AddControllerToGameObject<MultiDropViewCtrl>(m_hardDoubleGroup);
		m_guizhenMultiDropViewCtrl = GameObjectUtility.AddControllerToGameObject<MultiDropViewCtrl>(m_guizhenDoubleGroup);
		m_yongBingButtonCtrl = GameObjectUtility.AddControllerToGameObject<RiftYongBingButtonUIController>(m_yongBingButton);
	}

	private void UpdateRollScroll(ConfigDataRiftSectionInfo p1 = null)
	{
		ClearLevelList();
		List<RiftMapItemBaseController> list = null;
		GetShowSectionInfo(m_behavieInfo.m_sectionInfos, ref m_showBehavieInfos);
		m_showBehavieInfos.Sort(SortSectionInfose);
		if (m_showBehavieInfos.Count > 0)
		{
			int hard = (int)ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(m_showBehavieInfos.get_Item(0).m_sectionId).ChapterInfo.Hard;
			list = (m_dicLevelItems.ContainsKey(hard) ? m_dicLevelItems.get_Item(hard) : null);
			if (list == null)
			{
				list = new List<RiftMapItemBaseController>();
				m_dicLevelItems.set_Item(hard, list);
			}
		}
		for (int i = 0; i < m_showBehavieInfos.Count; i++)
		{
			RiftSectionBehavieInfo riftSectionBehavieInfo = m_showBehavieInfos.get_Item(i);
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(riftSectionBehavieInfo.m_sectionId);
			RiftMapItemBaseController riftMapItemBaseController;
			if (i < list.Count)
			{
				riftMapItemBaseController = list.get_Item(i);
				CanvasGroup component = riftMapItemBaseController.gameObject.gameObject.GetComponent<CanvasGroup>();
				component.alpha = 1f;
				component.blocksRaycasts = true;
			}
			else
			{
				GameObject p2;
				if (configDataRiftSectionInfo.ChapterInfo.Hard != RiftChapterDifficult.RiftChapterDifficult_Normal)
				{
					p2 = ((configDataRiftSectionInfo.ChapterInfo.Hard == RiftChapterDifficult.RiftChapterDifficult_Hard) ? m_hardScrollItem : m_difficultScrollItem);
				}
				else
				{
					p2 = m_scrollItem;
				}
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(p2);
				gameObject.transform.SetParent(m_rollScrollView.transform, worldPositionStays: false);
				riftMapItemBaseController = GameObjectUtility.AddControllerToGameObject<RiftMapItemController>(gameObject);
				riftMapItemBaseController.EventOnItemClick += LevelItemClick;
				riftMapItemBaseController.EventOnItemSelect += LevelItemSelect;
				list.Add(riftMapItemBaseController);
			}
			riftMapItemBaseController.Initialize(configDataRiftSectionInfo, i, riftSectionBehavieInfo);
			m_rollScrollView.m_listRollItems.Add(riftMapItemBaseController);
		}
		if (list == null || !(m_curLevelItemCtrl == null))
		{
			return;
		}
		int num = ((m_showBehavieInfos.Count > 0) ? (m_showBehavieInfos.Count - 1) : 0);
		m_curLevelItemCtrl = ((list.Count > num) ? list.get_Item(num) : null);
		for (int j = 0; j < m_showBehavieInfos.Count; j++)
		{
			RiftSectionBehavieInfo riftSectionBehavieInfo2 = m_showBehavieInfos.get_Item(j);
			if (p1 != null && p1.ChapterInfo.ID == m_behavieInfo.m_id)
			{
				if (riftSectionBehavieInfo2.m_sectionId == p1.ID)
				{
					m_curLevelItemCtrl = list.get_Item(j);
					num = j;
					break;
				}
			}
			else if (riftSectionBehavieInfo2 != null && riftSectionBehavieInfo2.m_isUnlock && !riftSectionBehavieInfo2.m_isCompleted)
			{
				m_curLevelItemCtrl = list.get_Item(j);
				num = j;
				break;
			}
		}
		m_rollScrollView.Initlize(num);
	}

	private void GetShowSectionInfo(List<RiftSectionBehavieInfo> p1, ref List<RiftSectionBehavieInfo> p2)
	{
		p2.Clear();
		foreach (RiftSectionBehavieInfo item in p1)
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(item.m_sectionId);
			if (configDataRiftSectionInfo.SectionBehavieType == RiftSectionBehavieType.RiftSectionBehavieType_Hide)
			{
				if (item.m_isUnlock)
				{
					p2.Add(item);
				}
			}
			else if (configDataRiftSectionInfo.SectionContentType == RiftSectionContentType.RiftSectionContentType_Battle)
			{
				if (configDataRiftSectionInfo.SectionBehavieType == RiftSectionBehavieType.RiftSectionBehavieType_Event)
				{
					p2.Add(item);
				}
				else
				{
					p2.Add(item);
				}
			}
			else
			{
				p2.Add(item);
			}
		}
	}

	public void ClearLevelList()
	{
		foreach (KeyValuePair<int, List<RiftMapItemBaseController>> dicLevelItem in m_dicLevelItems)
		{
			foreach (RiftMapItemBaseController item in dicLevelItem.Value)
			{
				CanvasGroup component = item.gameObject.GetComponent<CanvasGroup>();
				component.alpha = 0f;
				component.blocksRaycasts = false;
			}
		}
		m_rollScrollView.Clear();
		m_curLevelItemCtrl = null;
	}

	public int SortSectionInfose(RiftSectionBehavieInfo p1, RiftSectionBehavieInfo p2)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1.m_sectionId);
		ConfigDataRiftSectionInfo configDataRiftSectionInfo2 = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p2.m_sectionId);
		if (configDataRiftSectionInfo.SortId != configDataRiftSectionInfo2.SortId)
		{
			return configDataRiftSectionInfo.SortId - configDataRiftSectionInfo2.SortId;
		}
		if (p1.m_isUnlock && !p2.m_isUnlock)
		{
			return -1;
		}
		if (!p1.m_isUnlock && p2.m_isUnlock)
		{
			return 1;
		}
		return p1.m_sectionId - p2.m_sectionId;
	}

	private void LevelItemClick(RiftMapItemBaseController p1)
	{
		if (null == p1)
		{
			return;
		}
		int p2 = 0;
		bool sectionUnLock = p1.SectionUnLock;
		bool flag = !sectionUnLock && p1.SectionBehavieInfo != null && m_playerContext != null && !m_playerContext.GamePlayer._0024rXD(p1.SectionBehavieInfo.m_sectionId, out p2) && p2 != 3311;
		if (((p1 == m_curLevelItemCtrl) & sectionUnLock) && EventOnEnterCb != null)
		{
			EventOnEnterCb(m_curLevelItemCtrl.SectionBehavieInfo.m_sectionId, m_curLevelItemCtrl.ConfSectionInfo.SectionContentType);
		}
		else if (!flag && sectionUnLock)
		{
			m_rollScrollView.SetTargetItemIndex(p1);
			m_curLevelItemCtrl = p1;
			UpdateEnterLevel();
			if (m_curLevelItemCtrl != null && m_curLevelItemCtrl.SectionUnLock)
			{
				m_mapChapterCtrl.SetCurSection(m_curLevelItemCtrl.ConfSectionInfo);
			}
		}
	}

	private void LevelItemSelect(RiftMapItemBaseController p1)
	{
		SetCurLevelItem(p1);
	}

	private void SetCurLevelItem(RiftMapItemBaseController p1)
	{
		m_curLevelItemCtrl = p1;
		UpdateEnterLevel();
		if (m_curLevelItemCtrl != null && m_mapChapterCtrl != null)
		{
			m_mapChapterCtrl.SetCurSection(m_curLevelItemCtrl.ConfSectionInfo);
		}
	}

	public void UpdateReward()
	{
		int num = m_playerContext.GamePlayer._0024SXD(m_chapterInfo.ID);
		RepeatedField<int> rewardNeedStarCounts = m_chapterInfo.RewardNeedStarCounts;
		RepeatedField<int> rewards = m_chapterInfo.Rewards;
		if (rewardNeedStarCounts.Count < 3 || rewards.Count < 3)
		{
			Debug.LogError("in UpdateReward ,reward error !");
			return;
		}
		m_achValueText.text = num.ToString();
		SetRewardProgress();
		SetSingRewardBtn(m_chestButton1, m_chestText1, GetRewardBtnStateName(0), rewardNeedStarCounts.get_Item(0));
		SetSingRewardBtn(m_chestButton2, m_chestText2, GetRewardBtnStateName(1), rewardNeedStarCounts.get_Item(1));
		SetSingRewardBtn(m_chestButton3, m_chestText3, GetRewardBtnStateName(2), rewardNeedStarCounts.get_Item(2));
	}

	private string GetRewardBtnStateName(int p1)
	{
		int p2 = 0;
		if (m_playerContext.GamePlayer._0024PXD(m_chapterInfo.ID, p1, out p2))
		{
			return "CanOpen";
		}
		if (p2 == 3305)
		{
			return "Open";
		}
		return "Normal";
	}

	private void SetRewardProgress()
	{
		int num = m_playerContext.GamePlayer._0024SXD(m_chapterInfo.ID);
		RepeatedField<int> rewardNeedStarCounts = m_chapterInfo.RewardNeedStarCounts;
		int num2 = rewardNeedStarCounts.get_Item(2);
		if (num < rewardNeedStarCounts.get_Item(0))
		{
			m_progressBarImage.fillAmount = (float)num / (float)rewardNeedStarCounts.get_Item(0) / 3f;
		}
		else if (num < rewardNeedStarCounts.get_Item(1))
		{
			m_progressBarImage.fillAmount = 0.333f + (float)(num - rewardNeedStarCounts.get_Item(0)) / (float)(rewardNeedStarCounts.get_Item(1) - rewardNeedStarCounts.get_Item(0)) / 3f;
		}
		else
		{
			m_progressBarImage.fillAmount = (float)num / (float)num2;
		}
	}

	private void SetSingRewardBtn(Button p1, Text p2, string p3, int p4)
	{
		p1.GetComponent<CommonUIStateController>().SetToUIStateExtra(p3);
		p2.text = p4.ToString();
	}

	public void UpdateYongBingButton(int p1)
	{
		m_yongBingButtonCtrl.UpdateItemByChapterId(p1, new Vector2(0.3f, -1.3f));
	}

	public void UpdateTitle()
	{
		ShowGroupState();
		ChapterCountText.text = ConfigDataUtils._0024Shb(m_chapterInfo.ChapterIndexStrKey);
		ChapterNameText.text = ConfigDataUtils._0024Shb(m_chapterInfo.NameStrKey);
		Dictionary<int, ConfigDataRiftBookInfo> allConfigDataRiftBookInfo = ConfigDataLoader.Instance.GetAllConfigDataRiftBookInfo();
		ConfigDataRiftBookInfo configDataRiftBookInfo = null;
		foreach (KeyValuePair<int, ConfigDataRiftBookInfo> item in allConfigDataRiftBookInfo)
		{
			ConfigDataRiftBookInfo value = item.Value;
			if (value.Chapters.Contains(m_chapterInfo.ID) || value.HardChapters.Contains(m_chapterInfo.ID))
			{
				configDataRiftBookInfo = value;
				break;
			}
		}
	}

	public void UpdateEnterLevel()
	{
		if (m_curLevelItemCtrl != null)
		{
			m_curLevelName.text = ConfigDataUtils._0024Shb(m_curLevelItemCtrl.ConfSectionInfo.NameStrKey);
		}
	}

	private void UpdateMapChapterCtrl()
	{
		if (m_mapChapterCtrl != null && !string.Equals(m_mapChapterCtrl.RiftChapterInfo.ChapterMapPrefabName, m_chapterInfo.ChapterMapPrefabName))
		{
			UnityEngine.Object.Destroy(m_curMapObj);
			m_mapChapterCtrl = null;
		}
		if (m_mapChapterCtrl == null && !string.IsNullOrEmpty(m_chapterInfo.ChapterMapPrefabName))
		{
			GameObject p = AssetUtility.GetAsset(m_chapterInfo.ChapterMapPrefabName) as GameObject;
			m_curMapObj = GameObjectInstanteUtil.Instantiate(p);
			m_curMapObj.transform.SetParent(m_mapGroup.transform, worldPositionStays: false);
		}
		if (m_curMapObj == null)
		{
			Debug.LogError("in UpdateMapChapterCtrl , get window error ");
			return;
		}
		StopMoDian();
		m_maskImage.sprite = AssetUtility.GetSprite(m_chapterInfo.RiftBookInfo.MaskImage);
		m_chapterSmallIcon.sprite = AssetUtility.GetSprite(m_chapterInfo.RiftBookInfo.LogoImage);
		m_chapterSmallIcon.SetNativeSize();
		m_mapChapterCtrl = GameObjectUtility.AddControllerToGameObject<RiftMapChapterUIController>(m_curMapObj);
		m_mapChapterCtrl.Initialize(m_chapterInfo, m_behavieInfo, m_aimObj);
		m_mapChapterCtrl.EventOnChangePos += OnEventChangePos;
		if (m_curLevelItemCtrl != null && m_curLevelItemCtrl.SectionUnLock)
		{
			m_mapChapterCtrl.SetCurSection(m_curLevelItemCtrl.ConfSectionInfo);
		}
	}

	public void UpdateMultiDropMark()
	{
		if (m_easyMultiDropViewCtrl != null)
		{
			bool item = MultiDropUIHelper.HasRiftMultiDrop(RiftChapterDifficult.RiftChapterDifficult_Normal).Item1;
			m_easyMultiDropViewCtrl.SetActive(item);
		}
		if (m_hardMultiDropViewCtrl != null)
		{
			bool item2 = MultiDropUIHelper.HasRiftMultiDrop(RiftChapterDifficult.RiftChapterDifficult_Hard).Item1;
			m_hardMultiDropViewCtrl.SetActive(item2);
		}
		if (m_guizhenMultiDropViewCtrl != null)
		{
			m_guizhenMultiDropViewCtrl.SetActive(p1: false);
		}
	}

	private void OnSRewardCb(UIControllerBase p1)
	{
		OnReceiveGradeReward(2);
	}

	private void OnARewardCb(UIControllerBase p1)
	{
		OnReceiveGradeReward(1);
	}

	private void OnBRewardCb(UIControllerBase p1)
	{
		OnReceiveGradeReward(0);
	}

	private void OnReceiveGradeReward(int p1)
	{
		int num = m_playerContext.GamePlayer._0024SXD(m_chapterInfo.ID);
		RepeatedField<int> rewardNeedStarCounts = m_chapterInfo.RewardNeedStarCounts;
		RepeatedField<int> rewards = m_chapterInfo.Rewards;
		if (p1 >= rewardNeedStarCounts.Count)
		{
			Debug.LogError("in OnReceiveGradeReward, reward error！");
			return;
		}
		int num2 = rewardNeedStarCounts.get_Item(p1);
		if (num >= num2)
		{
			if (EventOnGetGradeReward != null)
			{
				EventOnGetGradeReward(m_chapterInfo.ID, p1);
			}
			return;
		}
		int p2 = rewards.get_Item(p1);
		List<BagItem> p3 = new List<BagItem>();
		CommonLogicUtil.ConvertDropIdToBagItemBase(p2, out p3);
		if (EventOnShowStarReward != null)
		{
			EventOnShowStarReward(p3);
		}
	}

	private void OnChangeToEasyBtnCb()
	{
		OnChangeBtnCb(RiftChapterDifficult.RiftChapterDifficult_Normal);
	}

	private void OnChangeToHardBtnCb()
	{
		OnChangeBtnCb(RiftChapterDifficult.RiftChapterDifficult_Hard);
	}

	private void OnChangeToDifficultBtnCb()
	{
		OnChangeBtnCb(RiftChapterDifficult.RiftChapterDifficult_Difficult);
	}

	private void OnChangeBtnCb(RiftChapterDifficult p1)
	{
		if (m_chapterInfo != null && m_chapterInfo.Hard == p1)
		{
			return;
		}
		int p2 = 0;
		ConfigDataRiftChapterInfo riftChapterInfo = RiftUtils.GetRiftChapterInfo(p1, m_chapterInfo);
		int p3 = riftChapterInfo?.ID ?? 0;
		bool flag = m_playerContext.GamePlayer._0024RXD(p3, out p2);
		Dictionary<int, string> dictionary = (m_toggleStates.ContainsKey((int)m_chapterInfo.Hard) ? m_toggleStates.get_Item((int)m_chapterInfo.Hard) : null);
		if (!flag)
		{
			List<UnLockHintInfo> unlockList = ConditionDescribe.GetUnlockList(riftChapterInfo?.UnlockConditions);
			string p4 = ConfigDataUtils._0024Thb(p2);
			if (p2 == 3101)
			{
				p4 = p1 switch
				{
					RiftChapterDifficult.RiftChapterDifficult_Hard => ConfigDataUtils._0024thb(StringTableId.StringTableId_RiftHardChapterNotOpenHint), 
					RiftChapterDifficult.RiftChapterDifficult_Difficult => ConfigDataUtils._0024thb(StringTableId.StringTableId_RiftDifficultChapterNotOpenHint), 
					_ => ConfigDataUtils._0024thb(StringTableId.StringTableId_RiftNormalChapterNotOpenHint), 
				};
			}
			int key = (int)(m_chapterInfo.Hard + (int)p1 * 10);
			string text = ((dictionary != null && dictionary.ContainsKey(key)) ? dictionary.get_Item(key) : string.Empty);
			for (int i = 0; i < unlockList.Count; i++)
			{
				if (!unlockList.get_Item(i).isUnlock)
				{
					p4 = unlockList.get_Item(i).strHint;
					break;
				}
			}
			TipWindowUITask.ShowTipWindow(p4);
			if (!string.IsNullOrEmpty(text))
			{
				m_toggleGroupUIState.SetToUIStateExtra(text);
			}
		}
		else
		{
			if (EventOnChangeChapter != null)
			{
				EventOnChangeChapter(riftChapterInfo);
			}
			string text2 = ((dictionary != null && dictionary.ContainsKey((int)p1)) ? dictionary.get_Item((int)p1) : string.Empty);
			if (!string.IsNullOrEmpty(text2))
			{
				m_toggleGroupUIState.SetToUIStateExtra(text2, p2: false, p3: true, OnChangeStateFinish);
			}
		}
	}

	private void OnChangeStateFinish(bool p1)
	{
		if (p1)
		{
			ShowGroupState();
		}
	}

	private void OnEventChangePos()
	{
		if (m_chapterInfo != null && m_chapterInfo.RiftBookInfo != null && m_chapterInfo.RiftBookInfo.ID == 2 && null != m_modianStateCtrl)
		{
			m_modianStateCtrl.SetToUIStateExtra("Show");
		}
	}

	private void StopMoDian()
	{
		m_modian.SetActiveSafely(p2: false);
	}
}
