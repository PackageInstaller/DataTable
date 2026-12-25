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

public class XiYouMainUIController : UIControllerBase
{
	private XiYouMainUITask m_belongTask;

	private XiYouUnitShowInfo m_unitShowInfo;

	private ConfigDataUnrealSeaInfo m_curSeaInfo;

	private ILBOperationalActivityBase m_activityBase;

	public List<Transform> m_dummyTras = new List<Transform>();

	public List<SpineActor> m_spineActor = new List<SpineActor>();

	private PlayerCurrencyUIController m_currencyCtrl;

	private bool m_isPlaySpeech;

	public GameObjectPool<XiYouMainUIItemController> m_itemCtrl = new GameObjectPool<XiYouMainUIItemController>();

	private bool m_draging;

	private XiYouMainUIItemController m_dragHeroItem;

	public List<XiYouDummyUIItemController> m_dummyCtrls = new List<XiYouDummyUIItemController>();

	public SpineActor m_timelineSpine;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/Main/CurtainGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_curtainGroup;

	[AutoBind("./Root/Main", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_main;

	[AutoBind("./Root/Main/OpeningButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_openingButton;

	[AutoBind("./Root/Main/TopGroup/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rightButton;

	[AutoBind("./Root/Main/TopGroup/ChapterText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterText;

	[AutoBind("./Root/Main/TopGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Root/BGGroup/ScenesGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_scenesGroup;

	[AutoBind("./Root/LeftButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_leftButton;

	[AutoBind("./Root/Main/TopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_topGroup;

	[AutoBind("./Root/Main/LayoutGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_layoutGroup;

	[AutoBind("./Root/Main/StartPerformingButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_startPerformingButton;

	[AutoBind("./Root/Main/StartPerformingButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_startPerformCtrl;

	[AutoBind("./Root/Main/LayoutGroup/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftGroup;

	[AutoBind("./Root/Main/LayoutGroup/LeftGroup/LeftScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Root/Main/LayoutGroup/LeftGroup/LeftScrollView/Viewport/Content/PiyingItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_piyingDummy;

	[AutoBind("./Root/Main/DragingRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dragingRoot;

	[AutoBind("./Root/Main/SpineTimeLineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineTimeLineDummy;

	[AutoBind("./Root/Main/DragingRoot2/PiyingDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_dragPiyingDummy;

	[AutoBind("./Root/Main/PlotDescriptionPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_plotDescriptionPanel;

	[AutoBind("./Root/Main/PlotDescriptionPanel/BGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_plotDescText;

	[AutoBind("./Root/Main/OnlyDialogue", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_onlyDialogue;

	[AutoBind("./Root/Main/OnlyDialogue/DialogueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dialogueGroup;

	[AutoBind("./Root/Main/OnlyDialogue/DialogueGroup/WenBenText", AutoBindAttribute.InitState.NotInit, false)]
	public ActiveText m_wenBenText;

	[AutoBind("./Root/Main/OnlyDialogue/DialogueGroup/TimuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dialogueTitleText;

	[AutoBind("./Root/Main/DragingRoot/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_dummy1;

	[AutoBind("./Root/Main/DragingRoot/Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_dummy2;

	[AutoBind("./Root/Main/DragingRoot/Dummy3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_dummy3;

	[AutoBind("./Root/Main/DragingRoot/Dummy4", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_dummy4;

	[AutoBind("./Root/Main/DragingRoot/Dummy5", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_dummy5;

	[AutoBind("./Root/Main/PlotDescriptionPanel/HandsetState", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_handsetState;

	[AutoBind("./Root/Main/PlotDescriptionPanel/HandsetState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_handsetStateCtrl;

	[AutoBind("./Root/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	private int m_selectItemId;

	public Dictionary<int, int> m_selIds = new Dictionary<int, int>();

	private int m_dragPosIndex;

	public event Action<int> EventOnClick;

	public event Action<int> EventOnDragBeginInFormation;

	public event Action<Vector2> EventOnDragEndInFormation;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel()
	{
		if (m_curSeaInfo == null || m_unitShowInfo == null || m_unitShowInfo.m_xiYouShowConf == null)
		{
			Debug.LogError("in  XiYouMainUIController, curSeaInfo or m_unitShowInfo is null !!!!");
			return;
		}
		AddSelIds();
		ShowTitle();
		ShowFormation();
		UpdateSpine();
	}

	public void SetInfo(ConfigDataUnrealSeaInfo p1, XiYouUnitShowInfo p2)
	{
		m_curSeaInfo = p1;
		m_unitShowInfo = p2;
	}

	public void CleanCache()
	{
		ClearCharActor();
		m_selIds.Clear();
	}

	public void AddSelIds()
	{
		if (!m_unitShowInfo.m_isComplete)
		{
			return;
		}
		m_selIds.Clear();
		foreach (SectionShow item in m_unitShowInfo.m_xiYouShowConf.SectionShow)
		{
			m_selIds.Add(item.PosIndex, item.ItemId);
		}
	}

	public void Tick(float p1)
	{
	}

	public void ShowDescPanel(string p1, string p2 = null, bool p3 = true)
	{
		if (!string.IsNullOrEmpty(p1))
		{
			m_plotDescriptionPanel.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
			{
				if (p3)
				{
					m_plotDescriptionPanel.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag2) =>
					{
						m_plotDescriptionPanel.SetActiveSafely(p2: false);
					});
				}
			});
			m_plotDescriptionPanel.SetActiveSafely(p2: true);
			m_plotDescText.text = p1;
		}
		PlaySpeech(p2);
	}

	private void PlaySpeech(string p1)
	{
		if (!string.IsNullOrEmpty(p1))
		{
			m_handsetStateCtrl.SetToUIStateExtra(m_isPlaySpeech ? "Highlight" : "Normal", p2: true);
			m_isPlaySpeech = true;
			m_handsetStateCtrl.SetToUIStateExtra(m_isPlaySpeech ? "Highlight" : "Normal", p2: true);
			AudioPlayUtility.PlaySpeechSound(p1, () =>
			{
				m_isPlaySpeech = false;
				m_handsetStateCtrl.SetToUIStateExtra(m_isPlaySpeech ? "Highlight" : "Normal");
			});
		}
		else
		{
			m_handsetStateCtrl.SetActiveSafely(p2: false);
		}
	}

	public void SetBelongTask(XiYouMainUITask p1)
	{
		m_belongTask = p1;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_topGroup);
		m_currencyCtrl.InitCurrencyInfo(ShowCurrencyType.Energy);
		m_itemCtrl.Setup(m_piyingDummy, m_content);
		m_piyingDummy.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_piyingDummy.gameObject);
		if (m_dragHeroItem == null)
		{
			m_dragHeroItem = GameObjectUtility.AddControllerToGameObject<XiYouMainUIItemController>(m_dragPiyingDummy.gameObject);
			m_dragHeroItem.DisableUpdate();
			m_dragHeroItem.SetActiveSafely(p2: false);
		}
		AddDummyTra(m_dummy1.transform, 0);
		AddDummyTra(m_dummy2.transform, 1);
		AddDummyTra(m_dummy3.transform, 2);
		AddDummyTra(m_dummy4.transform, 3);
		AddDummyTra(m_dummy5.transform, 4);
		m_handsetState.onClick.AddListener(OnSoundClick);
		m_explainButton.onClick.AddListener(() =>
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Xiyou);
		});
	}

	private void AddDummyTra(Transform p1, int p2)
	{
		m_dummyTras.Add(p1.transform);
		XiYouDummyUIItemController xiYouDummyUIItemController = GameObjectUtility.AddControllerToGameObject<XiYouDummyUIItemController>(p1.gameObject);
		xiYouDummyUIItemController.InitDragEvent(OnDummyItemDragBegin, OnDummyItemDragIng, OnDummyItemDragEnd);
		xiYouDummyUIItemController.EnableUpdate(p1: false);
		xiYouDummyUIItemController.SetPosIndex(p2);
		m_dummyCtrls.Add(xiYouDummyUIItemController);
	}

	private void ShowFormation()
	{
		m_itemCtrl.Deactive();
		foreach (int showItem in m_unitShowInfo.m_xiYouShowConf.ShowItems)
		{
			ConfigDataUnrealSeaXiYouItem configDataUnrealSeaXiYouItem = ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouItem(showItem);
			bool p = false;
			XiYouMainUIItemController xiYouMainUIItemController = m_itemCtrl.Allocate(out p);
			if (p)
			{
				xiYouMainUIItemController.InitDragEvent(OnHeroItemDragBegin, OnHeroItemDraging, OnHeroItemDragEnd, OnHeroItemClick);
			}
			xiYouMainUIItemController.ShowItem(configDataUnrealSeaXiYouItem, m_selIds.ContainsValue(showItem));
		}
	}

	public void ShowNextSeaInfo(int p1)
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1);
		ConfigDataUnrealSeaLineExtInfo configDataUnrealSeaLineExtInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLineExtInfo(p1);
		if (configDataUnrealSeaInfo == null || configDataUnrealSeaLineExtInfo == null)
		{
			return;
		}
		m_chapterText.text = configDataUnrealSeaInfo.Name;
		LineSectionInfo valueSafely = configDataUnrealSeaLineExtInfo.LineSections.GetValueSafely(0);
		if (valueSafely != null)
		{
			if (valueSafely.SectionType == UnrealSeaLineSectionType.UnrealSeaLineSectionType_Dialog)
			{
				ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(valueSafely.SectionId);
				ConfigDataUnrealSeaDialogSectionInfoXYEx configDataUnrealSeaDialogSectionInfoXYEx = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfoXYEx(valueSafely.SectionId);
				m_nameText.text = configDataUnrealSeaDialogSectionInfoXYEx.Name;
			}
			else
			{
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(valueSafely.SectionId);
				m_nameText.text = configDataUnrealSeaBattleSectionInfo.Name;
			}
		}
	}

	private void ShowTitle()
	{
		m_chapterText.text = m_curSeaInfo.Scenario;
		if (m_unitShowInfo != null)
		{
			m_nameText.text = m_unitShowInfo.m_name;
			if (!string.IsNullOrEmpty(m_unitShowInfo.m_xiYouShowConf.BGState))
			{
				m_scenesGroup.SetToUIStateExtra(m_unitShowInfo.m_xiYouShowConf.BGState);
			}
		}
	}

	private void OnSoundClick()
	{
		if (!m_isPlaySpeech)
		{
			PlaySpeech(m_unitShowInfo.m_xiYouShowConf.ContentSound);
		}
	}

	public void UpdateSpine()
	{
		ClearCharActor();
		foreach (KeyValuePair<int, int> selId in m_selIds)
		{
			Transform valueSafely = m_dummyTras.GetValueSafely(selId.Key);
			if (!(valueSafely == null) && selId.Value > 0)
			{
				SpineActor item = XiYouUtils.CreateSpine(ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouItem(selId.Value).Spine, valueSafely.gameObject);
				m_spineActor.Add(item);
			}
		}
		ShowDummySign();
		if (m_startPerformCtrl.gameObject.activeSelf && m_unitShowInfo != null)
		{
			m_startPerformCtrl.SetToUIStateExtra((m_selIds.Count == m_unitShowInfo.m_xiYouShowConf.SectionShow.Count) ? "Common" : "Grey");
		}
	}

	public void ShowDummySign()
	{
		for (int i = 0; i < m_dummyCtrls.Count; i++)
		{
			XiYouDummyUIItemController xiYouDummyUIItemController = m_dummyCtrls.get_Item(i);
			bool flag = !m_selIds.ContainsKey(i);
			SectionShow sectionShow = IsIndexDummyActive(i);
			flag = flag && sectionShow != null;
			xiYouDummyUIItemController.ShowDummy(flag, sectionShow);
			xiYouDummyUIItemController.EnableUpdate(m_selIds.ContainsKey(i));
			if (flag && m_draging && m_selectItemId > 0)
			{
				ConfigDataUnrealSeaXiYouItem configDataUnrealSeaXiYouItem = ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouItem(m_selectItemId);
				ConfigDataUnrealSeaXiYouItem configDataUnrealSeaXiYouItem2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouItem(sectionShow.ItemId);
				if (configDataUnrealSeaXiYouItem != null && configDataUnrealSeaXiYouItem.ItemType == configDataUnrealSeaXiYouItem2.ItemType)
				{
					xiYouDummyUIItemController.ShowPlaceState(configDataUnrealSeaXiYouItem.ItemType);
				}
			}
		}
	}

	public void SetSpineActive(bool p1)
	{
		foreach (SpineActor item in m_spineActor)
		{
			item.SetActiveSafely(p1);
		}
		for (int i = 0; i < m_dummyCtrls.Count; i++)
		{
			XiYouDummyUIItemController xiYouDummyUIItemController = m_dummyCtrls.get_Item(i);
			bool flag = !m_selIds.ContainsKey(i);
			SectionShow sectionShow = IsIndexDummyActive(i);
			flag = (flag && sectionShow != null) & p1;
			xiYouDummyUIItemController.ShowDummy(flag, sectionShow);
		}
	}

	public void CreateTimeLineSpine()
	{
		ClearTimeSpine();
		if (m_unitShowInfo == null || m_unitShowInfo.m_xiYouShowConf == null)
		{
			Debug.LogError("in CreateTimeLineSpine, conf error ~~~~");
		}
		else
		{
			m_timelineSpine = XiYouUtils.CreateSpine(m_unitShowInfo.m_xiYouShowConf.ShowSpineAsset, m_spineTimeLineDummy);
		}
	}

	public void ClearTimeSpine()
	{
		if (m_timelineSpine != null)
		{
			GameObject obj = m_timelineSpine.gameObject;
			UnityEngine.Object.DestroyImmediate(m_timelineSpine);
			UnityEngine.Object.DestroyImmediate(obj);
		}
		m_timelineSpine = null;
	}

	private SectionShow IsIndexDummyActive(int p1)
	{
		if (m_unitShowInfo == null || m_unitShowInfo.m_xiYouShowConf == null)
		{
			return null;
		}
		return m_unitShowInfo.m_xiYouShowConf.SectionShow.Find((SectionShow sectionShow) => sectionShow.PosIndex == p1);
	}

	public void SetWenBenText(int p1)
	{
		ConfigDataUnrealSeaXiYouShowDialogue configDataUnrealSeaXiYouShowDialogue = ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouShowDialogue(p1);
		if (configDataUnrealSeaXiYouShowDialogue != null)
		{
			m_onlyDialogue.SetActiveSafely(p2: true);
			m_dialogueTitleText.text = configDataUnrealSeaXiYouShowDialogue.Title;
			m_wenBenText.PlaySpeed(configDataUnrealSeaXiYouShowDialogue.Content, ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_DialogTextPlaySpeed));
			AudioPlayUtility.PlaySpeechSound(configDataUnrealSeaXiYouShowDialogue.SpeechAudio);
		}
		else
		{
			m_dialogueTitleText.text = "";
			m_wenBenText.SetText("", p2: true);
			m_onlyDialogue.SetActiveSafely(p2: false);
		}
	}

	public void ClearCharActor()
	{
		foreach (SpineActor item in m_spineActor)
		{
			if (item != null)
			{
				GameObject obj = item.gameObject;
				UnityEngine.Object.DestroyImmediate(item);
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}
		m_spineActor.Clear();
	}

	public int CheckIsFormationGrid(Vector2 p1)
	{
		RectTransform rectTransform = null;
		for (int i = 0; i < m_dummyTras.Count; i++)
		{
			rectTransform = m_dummyTras.get_Item(i) as RectTransform;
			GameObject gameObject = UIUtility.FindChildGameObject(rectTransform.gameObject, "CheckDummy", p3: false);
			if (gameObject != null)
			{
				rectTransform = gameObject.transform as RectTransform;
			}
			if (IsIndexDummyActive(i) != null && IsItemInRect(rectTransform, m_dragHeroItem.transform as RectTransform))
			{
				return i;
			}
		}
		return -1;
	}

	public bool IsItemInRect(RectTransform p1, RectTransform p2)
	{
		Vector3 vector = p2.position - p1.position;
		string[] array = new string[6] { "tra name is ", p1.name, "  deltPos is ", null, null, null };
		Vector3 vector2 = vector;
		array[3] = vector2.ToString();
		array[4] = "      tra.sizeDelta is ";
		array[5] = p1.sizeDelta.ToString();
		Debug.LogWarning(string.Concat(array));
		if (Mathf.Abs(vector.y) * 100f < p1.sizeDelta.y / 2f && Mathf.Abs(vector.x) * 100f < p1.sizeDelta.x / 2f)
		{
			return true;
		}
		return false;
	}

	public void UpdateDragImageInfo(int p1)
	{
		ConfigDataUnrealSeaXiYouItem configDataUnrealSeaXiYouItem = ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouItem(p1);
		if (configDataUnrealSeaXiYouItem != null)
		{
			m_dragHeroItem.ShowItem(configDataUnrealSeaXiYouItem);
			m_dragHeroItem.SetActiveSafely(p2: true);
		}
	}

	public void SetDragImagePos(Vector2 p1)
	{
		m_dragHeroItem.SetRectPosition(p1);
	}

	public void ReleaseDragImage()
	{
		m_dragHeroItem.SetActiveSafely(p2: false);
	}

	private void OnHeroItemDragBegin(int p1, Vector2 p2)
	{
		m_draging = true;
		m_selectItemId = p1;
		UpdateDragImageInfo(p1);
		SetDragImagePos(p2);
		ShowDummySign();
		if (EventOnDragBeginInFormation != null)
		{
			EventOnDragBeginInFormation(p1);
		}
	}

	private void OnHeroItemDraging(Vector2 p1)
	{
		SetDragImagePos(p1);
	}

	private void OnHeroItemDragEnd(Vector2 p1)
	{
		if (!m_draging)
		{
			return;
		}
		m_draging = false;
		ReleaseDragImage();
		int num = CheckIsFormationGrid(p1);
		if (num >= 0 && CheckPosInvalid(m_selectItemId, num))
		{
			if (m_selIds.ContainsValue(m_selectItemId))
			{
				int key = 0;
				foreach (KeyValuePair<int, int> selId in m_selIds)
				{
					if (selId.Value == m_selectItemId)
					{
						key = selId.Key;
					}
				}
				m_selIds.Remove(key);
			}
			if (m_selIds.ContainsKey(num))
			{
				m_selIds.set_Item(num, m_selectItemId);
			}
			else
			{
				m_selIds.Add(num, m_selectItemId);
			}
			ConfigDataUnrealSeaXiYouItem configDataUnrealSeaXiYouItem = ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouItem(m_selectItemId);
			if (configDataUnrealSeaXiYouItem != null && !string.IsNullOrEmpty(configDataUnrealSeaXiYouItem.Sound))
			{
				AudioPlayUtility.PlaySoundIndependently(configDataUnrealSeaXiYouItem.Sound);
			}
		}
		UpdateSpine();
		ShowFormation();
		m_selectItemId = 0;
	}

	private bool CheckPosInvalid(int p1, int p2)
	{
		bool flag = false;
		ConfigDataUnrealSeaXiYouItem configDataUnrealSeaXiYouItem = ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouItem(p1);
		SectionShow sectionShow = m_unitShowInfo.m_xiYouShowConf.SectionShow.Find((SectionShow sectionShow2) => sectionShow2.PosIndex == p2);
		if (sectionShow != null && configDataUnrealSeaXiYouItem != null)
		{
			ConfigDataUnrealSeaXiYouItem configDataUnrealSeaXiYouItem2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouItem(sectionShow.ItemId);
			if (configDataUnrealSeaXiYouItem2 != null && configDataUnrealSeaXiYouItem2.ItemType == configDataUnrealSeaXiYouItem.ItemType)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_XiyouFormationTip1);
		}
		return flag;
	}

	private void OnHeroItemClick(ConfigDataUnrealSeaXiYouItem p1)
	{
		if (m_draging)
		{
			return;
		}
		ReleaseDragImage();
		foreach (KeyValuePair<int, int> selId in m_selIds)
		{
			if (selId.Value == p1.ID)
			{
				m_selIds.Remove(selId.Key);
				break;
			}
		}
		UpdateSpine();
		ShowFormation();
	}

	private void OnDummyItemDragBegin(int p1, Vector2 p2)
	{
		if (m_belongTask.ShowState != XiYouMainUITask.XiYouShowState.Show)
		{
			int value = 0;
			if (m_selIds.TryGetValue(p1, out value))
			{
				m_draging = true;
				m_dragPosIndex = p1;
				UpdateDragImageInfo(value);
				SetDragImagePos(p2);
			}
		}
	}

	private void OnDummyItemDragIng(Vector2 p1)
	{
		if (m_draging)
		{
			SetDragImagePos(p1);
		}
	}

	private void OnDummyItemDragEnd(Vector2 p1)
	{
		if (!m_draging)
		{
			return;
		}
		m_draging = false;
		ReleaseDragImage();
		int value = 0;
		if (!m_selIds.TryGetValue(m_dragPosIndex, out value))
		{
			return;
		}
		int num = CheckDragInOtherDummy();
		if (num >= 0)
		{
			if (!CheckPosInvalid(value, num))
			{
				return;
			}
			int value2 = 0;
			if (m_selIds.TryGetValue(num, out value2))
			{
				m_selIds.set_Item(num, value);
				m_selIds.set_Item(m_dragPosIndex, value2);
			}
			else
			{
				m_selIds.Add(num, value);
				m_selIds.Remove(m_dragPosIndex);
			}
		}
		else if (IsInScrollRect(m_leftGroup.transform as RectTransform, m_dragHeroItem.transform as RectTransform))
		{
			m_selIds.Remove(m_dragPosIndex);
		}
		UpdateSpine();
		ShowFormation();
	}

	private bool IsInScrollRect(RectTransform p1, RectTransform p2)
	{
		Vector3 vector = p2.position - p1.position;
		Vector3 vector2 = vector;
		Debug.LogWarning("deltPos is " + vector2.ToString());
		if (Mathf.Abs(vector.y) < 1f)
		{
			return true;
		}
		return false;
	}

	private int CheckDragInOtherDummy()
	{
		int result = -1;
		for (int i = 0; i < m_dummyCtrls.Count; i++)
		{
			if (IsIndexDummyActive(i) != null && i != m_dragPosIndex)
			{
				RectTransform p = m_dummyCtrls.get_Item(i).transform as RectTransform;
				if (IsItemInRect(p, m_dragHeroItem.transform as RectTransform))
				{
					result = i;
					break;
				}
			}
		}
		return result;
	}
}
