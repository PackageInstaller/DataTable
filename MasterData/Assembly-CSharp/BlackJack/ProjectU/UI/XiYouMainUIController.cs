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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close"));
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

	public void SetInfo(ConfigDataUnrealSeaInfo _1, XiYouUnitShowInfo _1)
	{
		m_curSeaInfo = _1;
		m_unitShowInfo = _1;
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

	public void Tick(float _1)
	{
	}

	public void ShowDescPanel(string _1, string _1 = null, bool _1 = true)
	{
		if (!string.IsNullOrEmpty(_1))
		{
			m_plotDescriptionPanel.SetToUIStateExtra("Show", _1: false, _1: true, delegate
			{
				if (_1)
				{
					m_plotDescriptionPanel.SetToUIStateExtra("Close", _1: false, _1: true, delegate
					{
						m_plotDescriptionPanel.SetActiveSafely(_1: false);
					});
				}
			});
			m_plotDescriptionPanel.SetActiveSafely(_1: true);
			m_plotDescText.text = _1;
		}
		PlaySpeech(_1);
	}

	private void PlaySpeech(string _1)
	{
		if (!string.IsNullOrEmpty(_1))
		{
			m_handsetStateCtrl.SetToUIStateExtra(m_isPlaySpeech ? "Highlight" : "Normal", true);
			m_isPlaySpeech = true;
			m_handsetStateCtrl.SetToUIStateExtra(m_isPlaySpeech ? "Highlight" : "Normal", true);
			AudioPlayUtility.PlaySpeechSound(_1, () =>
			{
				m_isPlaySpeech = false;
				m_handsetStateCtrl.SetToUIStateExtra(m_isPlaySpeech ? "Highlight" : "Normal");
			});
		}
		else
		{
			m_handsetStateCtrl.SetActiveSafely(_1: false);
		}
	}

	public void SetBelongTask(XiYouMainUITask _1)
	{
		m_belongTask = _1;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_topGroup);
		m_currencyCtrl.InitCurrencyInfo(ShowCurrencyType.Energy);
		m_itemCtrl.Setup(m_piyingDummy, m_content);
		m_piyingDummy.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_piyingDummy.gameObject);
		if (m_dragHeroItem == null)
		{
			m_dragHeroItem = GameObjectUtility.AddControllerToGameObject<XiYouMainUIItemController>(m_dragPiyingDummy.gameObject);
			m_dragHeroItem.DisableUpdate();
			m_dragHeroItem.SetActiveSafely(_1: false);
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

	private void AddDummyTra(Transform _1, int _1)
	{
		m_dummyTras.Add(_1.transform);
		XiYouDummyUIItemController xiYouDummyUIItemController = GameObjectUtility.AddControllerToGameObject<XiYouDummyUIItemController>(_1.gameObject);
		xiYouDummyUIItemController.InitDragEvent(OnDummyItemDragBegin, OnDummyItemDragIng, OnDummyItemDragEnd);
		xiYouDummyUIItemController.EnableUpdate(_1: false);
		xiYouDummyUIItemController.SetPosIndex(_1);
		m_dummyCtrls.Add(xiYouDummyUIItemController);
	}

	private void ShowFormation()
	{
		m_itemCtrl.Deactive();
		foreach (int showItem in m_unitShowInfo.m_xiYouShowConf.ShowItems)
		{
			ConfigDataUnrealSeaXiYouItem configDataUnrealSeaXiYouItem = ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouItem(showItem);
			bool  = false;
			XiYouMainUIItemController xiYouMainUIItemController = m_itemCtrl.Allocate(out );
			if ()
			{
				xiYouMainUIItemController.InitDragEvent(OnHeroItemDragBegin, OnHeroItemDraging, OnHeroItemDragEnd, OnHeroItemClick);
			}
			xiYouMainUIItemController.ShowItem(configDataUnrealSeaXiYouItem, m_selIds.ContainsValue(showItem));
		}
	}

	public void ShowNextSeaInfo(int _1)
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		ConfigDataUnrealSeaLineExtInfo configDataUnrealSeaLineExtInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLineExtInfo(_1);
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

	public void SetSpineActive(bool _1)
	{
		foreach (SpineActor item in m_spineActor)
		{
			item.SetActiveSafely(_1);
		}
		for (int i = 0; i < m_dummyCtrls.Count; i++)
		{
			XiYouDummyUIItemController xiYouDummyUIItemController = m_dummyCtrls.get_Item(i);
			bool flag = !m_selIds.ContainsKey(i);
			SectionShow sectionShow = IsIndexDummyActive(i);
			flag = (flag && sectionShow != null) & _1;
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

	private SectionShow IsIndexDummyActive(int _1)
	{
		if (m_unitShowInfo == null || m_unitShowInfo.m_xiYouShowConf == null)
		{
			return null;
		}
		return m_unitShowInfo.m_xiYouShowConf.SectionShow.Find((SectionShow sectionShow) => sectionShow.PosIndex == _1);
	}

	public void SetWenBenText(int _1)
	{
		ConfigDataUnrealSeaXiYouShowDialogue configDataUnrealSeaXiYouShowDialogue = ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouShowDialogue(_1);
		if (configDataUnrealSeaXiYouShowDialogue != null)
		{
			m_onlyDialogue.SetActiveSafely(_1: true);
			m_dialogueTitleText.text = configDataUnrealSeaXiYouShowDialogue.Title;
			m_wenBenText.PlaySpeed(configDataUnrealSeaXiYouShowDialogue.Content, ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_DialogTextPlaySpeed));
			AudioPlayUtility.PlaySpeechSound(configDataUnrealSeaXiYouShowDialogue.SpeechAudio);
		}
		else
		{
			m_dialogueTitleText.text = "";
			m_wenBenText.SetText("", _1: true);
			m_onlyDialogue.SetActiveSafely(_1: false);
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

	public int CheckIsFormationGrid(Vector2 _1)
	{
		RectTransform rectTransform = null;
		for (int i = 0; i < m_dummyTras.Count; i++)
		{
			rectTransform = m_dummyTras.get_Item(i) as RectTransform;
			GameObject gameObject = UIUtility.FindChildGameObject(rectTransform.gameObject, "CheckDummy", _1: false);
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

	public bool IsItemInRect(RectTransform _1, RectTransform _1)
	{
		Vector3 vector = _1.position - _1.position;
		string[] array = new string[6] { "tra name is ", _1.name, "  deltPos is ", null, null, null };
		Vector3 vector2 = vector;
		array[3] = vector2.ToString();
		array[4] = "      tra.sizeDelta is ";
		array[5] = _1.sizeDelta.ToString();
		Debug.LogWarning(string.Concat(array));
		if (Mathf.Abs(vector.y) * 100f < _1.sizeDelta.y / 2f && Mathf.Abs(vector.x) * 100f < _1.sizeDelta.x / 2f)
		{
			return true;
		}
		return false;
	}

	public void UpdateDragImageInfo(int _1)
	{
		ConfigDataUnrealSeaXiYouItem configDataUnrealSeaXiYouItem = ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouItem(_1);
		if (configDataUnrealSeaXiYouItem != null)
		{
			m_dragHeroItem.ShowItem(configDataUnrealSeaXiYouItem);
			m_dragHeroItem.SetActiveSafely(_1: true);
		}
	}

	public void SetDragImagePos(Vector2 _1)
	{
		m_dragHeroItem.SetRectPosition(_1);
	}

	public void ReleaseDragImage()
	{
		m_dragHeroItem.SetActiveSafely(_1: false);
	}

	private void OnHeroItemDragBegin(int _1, Vector2 _1)
	{
		m_draging = true;
		m_selectItemId = _1;
		UpdateDragImageInfo(_1);
		SetDragImagePos(_1);
		ShowDummySign();
		if (EventOnDragBeginInFormation != null)
		{
			EventOnDragBeginInFormation(_1);
		}
	}

	private void OnHeroItemDraging(Vector2 _1)
	{
		SetDragImagePos(_1);
	}

	private void OnHeroItemDragEnd(Vector2 _1)
	{
		if (!m_draging)
		{
			return;
		}
		m_draging = false;
		ReleaseDragImage();
		int num = CheckIsFormationGrid(_1);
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

	private bool CheckPosInvalid(int _1, int _1)
	{
		bool flag = false;
		ConfigDataUnrealSeaXiYouItem configDataUnrealSeaXiYouItem = ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouItem(_1);
		SectionShow sectionShow = m_unitShowInfo.m_xiYouShowConf.SectionShow.Find((SectionShow sectionShow2) => sectionShow2.PosIndex == _1);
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

	private void OnHeroItemClick(ConfigDataUnrealSeaXiYouItem _1)
	{
		if (m_draging)
		{
			return;
		}
		ReleaseDragImage();
		foreach (KeyValuePair<int, int> selId in m_selIds)
		{
			if (selId.Value == _1.ID)
			{
				m_selIds.Remove(selId.Key);
				break;
			}
		}
		UpdateSpine();
		ShowFormation();
	}

	private void OnDummyItemDragBegin(int _1, Vector2 _1)
	{
		if (m_belongTask.ShowState != XiYouMainUITask.XiYouShowState.Show)
		{
			int value = 0;
			if (m_selIds.TryGetValue(_1, out value))
			{
				m_draging = true;
				m_dragPosIndex = _1;
				UpdateDragImageInfo(value);
				SetDragImagePos(_1);
			}
		}
	}

	private void OnDummyItemDragIng(Vector2 _1)
	{
		if (m_draging)
		{
			SetDragImagePos(_1);
		}
	}

	private void OnDummyItemDragEnd(Vector2 _1)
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

	private bool IsInScrollRect(RectTransform _1, RectTransform _1)
	{
		Vector3 vector = _1.position - _1.position;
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
				RectTransform rectTransform = m_dummyCtrls.get_Item(i).transform as RectTransform;
				if (IsItemInRect(rectTransform, m_dragHeroItem.transform as RectTransform))
				{
					result = i;
					break;
				}
			}
		}
		return result;
	}
}
