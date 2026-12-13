using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FestivalWordUIController : UIControllerBase
{
	public Action<FestivalWordUITask.SendWordUIType> OnChgShowType;

	private CoupletsInfo m_coupletsInfo;

	private Dictionary<int, int> m_ownWords;

	private FestivalWordUITask.SendWordUIType m_curUIType;

	private List<FestivalWordItemUIController> m_wordItemUIControllers = new List<FestivalWordItemUIController>();

	private FestivalWordItemUIController m_askItemCtrl;

	public FestivalWordItemUIController m_followWordItemCtrl;

	private List<FestivalWordItemMyUIController> m_topWordCtrlLst = new List<FestivalWordItemMyUIController>();

	private List<FestivalWordItemMyUIController> m_leftWordCtrlLst = new List<FestivalWordItemMyUIController>();

	private List<FestivalWordItemMyUIController> m_rightWordCtrlLst = new List<FestivalWordItemMyUIController>();

	public FestivalSendWordUIController m_sendCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./ChangeState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_changeState;

	[AutoBind("./BKImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bKImage;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Detail/RightPanel/DarkGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_darkGroup;

	[AutoBind("./Detail/RightPanel/DarkGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_darkGroup1;

	[AutoBind("./Detail/RightPanel/LightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_lightGroup;

	[AutoBind("./Detail/RightPanel/LightGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_lightGroup1;

	[AutoBind("./Detail/MyFontGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_myFontGroup;

	[AutoBind("./Detail/SendFontGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sendFontGroup;

	[AutoBind("./Detail/LeftPanel/FontPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_fontPrefab;

	[AutoBind("./Detail/LeftPanel/DummyGroup/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftdummy1;

	[AutoBind("./Detail/LeftPanel/DummyGroup/Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftdummy2;

	[AutoBind("./Detail/LeftPanel/DummyGroup/Dummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftdummy3;

	[AutoBind("./Detail/LeftPanel/DummyGroup/Dummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftdummy4;

	[AutoBind("./Detail/LeftPanel/DummyGroup/Dummy5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftdummy5;

	[AutoBind("./Detail/LeftPanel/DummyGroup/Dummy6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftdummy6;

	[AutoBind("./Detail/LeftPanel/DummyGroup/Dummy7", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftdummy7;

	[AutoBind("./Detail/LeftPanel/DummyGroup/Dummy8", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftdummy8;

	[AutoBind("./Detail/LeftPanel/NeedTextDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_askWordDummy;

	[AutoBind("./Detail/MyFontGroup/RightGroup/FontPrefab", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_myFontPrefab;

	[AutoBind("./Detail/MyFontGroup/RightGroup/DummyGroup1/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightGroup1dummy1;

	[AutoBind("./Detail/MyFontGroup/RightGroup/DummyGroup1/Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightGroup1dummy2;

	[AutoBind("./Detail/MyFontGroup/RightGroup/DummyGroup1/Dummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightGroup1dummy3;

	[AutoBind("./Detail/MyFontGroup/RightGroup/DummyGroup1/Dummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightGroup1dummy4;

	[AutoBind("./Detail/MyFontGroup/RightGroup/DummyGroup1/Dummy5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightGroup1dummy5;

	[AutoBind("./Detail/MyFontGroup/RightGroup/DummyGroup1/Dummy6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightGroup1dummy6;

	[AutoBind("./Detail/MyFontGroup/RightGroup/DummyGroup1/Dummy7", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightGroup1dummy7;

	[AutoBind("./Detail/MyFontGroup/RightGroup/DummyGroup2/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightGroup2dummy1;

	[AutoBind("./Detail/MyFontGroup/RightGroup/DummyGroup2/Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightGroup2dummy2;

	[AutoBind("./Detail/MyFontGroup/RightGroup/DummyGroup2/Dummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightGroup2dummy3;

	[AutoBind("./Detail/MyFontGroup/RightGroup/DummyGroup2/Dummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightGroup2dummy4;

	[AutoBind("./Detail/MyFontGroup/RightGroup/DummyGroup2/Dummy5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightGroup2dummy5;

	[AutoBind("./Detail/MyFontGroup/RightGroup/DummyGroup2/Dummy6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightGroup2dummy6;

	[AutoBind("./Detail/MyFontGroup/RightGroup/DummyGroup2/Dummy7", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightGroup2dummy7;

	[AutoBind("./Detail/MyFontGroup/RightGroup/DummyGroupMid/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_midDummy1;

	[AutoBind("./Detail/MyFontGroup/RightGroup/DummyGroupMid/Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_midDummy2;

	[AutoBind("./Detail/MyFontGroup/RightGroup/DummyGroupMid/Dummy3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_midDummy3;

	[AutoBind("./Detail/MyFontGroup/RightGroup/DummyGroupMid/Dummy4", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_midDummy4;

	[AutoBind("./Detail/MyFontGroup/RightGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./Detail/MyFontGroup/RightGroup/MidFont", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_midFont;

	[AutoBind("./Detail/MyFontGroup/RightGroup/MidFont/FontTextGrey", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fontTextGrey;

	[AutoBind("./Detail/MyFontGroup/RightGroup/MidFont/FontText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fontText;

	[AutoBind("./Detail/MyFontGroup/RightGroup/MidFont/EffectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_effectImage;

	public ConfigDataWordsAuspiciousCoupletsInfo ConfWordsAuspiciousCoupletsInfo
	{
		get
		{
			if (m_coupletsInfo == null)
			{
				return null;
			}
			return ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousCoupletsInfo(m_coupletsInfo.m_coupletsId);
		}
	}

	public ConfigDataSpringFestivalInfo ConfSpringFestival
	{
		get
		{
			int num = GameStaticVar.gamePlayer._0024VuD();
			return ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(num);
		}
	}

	public event Action<int> EventOnAskWord;

	public event Action<EnvelopeSendItemUIController> OnActionSendWord;

	public event Action<FestivalWordItemMyUIController> EventOnFillWord;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowView(FestivalWordUITask.SendWordUIType _1, bool _1)
	{
		m_coupletsInfo = GameStaticVar.gamePlayer._0024PuD();
		m_ownWords = (from keyValuePair in GameStaticVar.gamePlayer._0024QuD()
			orderby keyValuePair.Value
			select keyValuePair).ToDictionary((KeyValuePair<int, int> keyValuePair) => keyValuePair.Key, (KeyValuePair<int, int> keyValuePair) => keyValuePair.Value);
		ChgPanelByType(_1, _1);
		HideFollowDragItem();
	}

	public void UpdateMyWord()
	{
		if (m_coupletsInfo == null)
		{
			Debug.LogError("UpdateMyWord UpdateMyWord error !!!!");
			return;
		}
		UpdateScroll(m_topWordCtrlLst, ConfWordsAuspiciousCoupletsInfo.TopScrollContent, ConfWordsAuspiciousCoupletsInfo.TopScroll, CoupletsScrollType.CoupletsScrollType_TopScroll);
		UpdateScroll(m_leftWordCtrlLst, ConfWordsAuspiciousCoupletsInfo.LeftScrollContent, ConfWordsAuspiciousCoupletsInfo.LeftScroll, CoupletsScrollType.CoupletsScrollType_LeftScroll);
		UpdateScroll(m_rightWordCtrlLst, ConfWordsAuspiciousCoupletsInfo.RightScrollContent, ConfWordsAuspiciousCoupletsInfo.RightScroll, CoupletsScrollType.CoupletsScrollType_RightScroll);
		int num = GameStaticVar.gamePlayer._0024quD().Count() + 1;
		int count = ConfigDataLoader.Instance.GetAllConfigDataWordsAuspiciousCoupletsInfo().Count;
		num = ((num > count) ? count : num);
		m_valueText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SpringFestivalTip2), num + "/" + count);
		int  = 0;
		bool flag = GameStaticVar.gamePlayer._0024NuD(out );
		m_fontText.SetActiveSafely(flag);
		m_effectImage.SetActiveSafely(flag);
	}

	public void ShowSendList(List<AskWordInfo> _1)
	{
		m_sendCtrl.ShowList(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_darkGroup.onClick.AddListener(OnMyWordCb);
		m_darkGroup1.onClick.AddListener(OnSendCb);
		GameObject[] array = new GameObject[8] { m_leftdummy1, m_leftdummy2, m_leftdummy3, m_leftdummy4, m_leftdummy5, m_leftdummy6, m_leftdummy7, m_leftdummy8 };
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			bool  = false;
			FestivalWordItemUIController item = GetMyWordItemCtrl(gameObject, typeof(FestivalWordItemUIController), out ) as FestivalWordItemUIController;
			m_wordItemUIControllers.Add(item);
		}
		GameObject[] array3 = new GameObject[4] { m_midDummy1, m_midDummy2, m_midDummy3, m_midDummy4 };
		AddWorldCtrlToList(array3, ref m_topWordCtrlLst);
		array = new GameObject[7] { m_rightGroup1dummy1, m_rightGroup1dummy2, m_rightGroup1dummy3, m_rightGroup1dummy4, m_rightGroup1dummy5, m_rightGroup1dummy6, m_rightGroup1dummy7 };
		AddWorldCtrlToList(array, ref m_leftWordCtrlLst);
		GameObject[] array4 = new GameObject[7] { m_rightGroup2dummy1, m_rightGroup2dummy2, m_rightGroup2dummy3, m_rightGroup2dummy4, m_rightGroup2dummy5, m_rightGroup2dummy6, m_rightGroup2dummy7 };
		AddWorldCtrlToList(array4, ref m_rightWordCtrlLst);
		m_myFontPrefab.SetActiveSafely(_1: false);
		m_followWordItemCtrl = GameObjectUtility.AddControllerToGameObject<FestivalWordItemUIController>(m_fontPrefab.gameObject);
		GameObject gameObject2 = GameObjectUtility.CloneGameObject(m_fontPrefab.gameObject, m_askWordDummy.transform);
		m_askItemCtrl = GameObjectUtility.AddControllerToGameObject<FestivalWordItemUIController>(gameObject2.gameObject);
		m_askItemCtrl.Hide();
		m_followWordItemCtrl.Hide();
		m_sendCtrl = GameObjectUtility.AddControllerToGameObject<FestivalSendWordUIController>(m_sendFontGroup);
	}

	private void AddWorldCtrlToList(GameObject[] _1, ref List<FestivalWordItemMyUIController> _1)
	{
		foreach (GameObject gameObject in _1)
		{
			bool _2 = false;
			FestivalWordItemMyUIController item = GetMyWordItemCtrl(gameObject, typeof(FestivalWordItemMyUIController), out _2) as FestivalWordItemMyUIController;
			_1.Add(item);
		}
	}

	private void ChgPanelByType(FestivalWordUITask.SendWordUIType _1, bool _1 = false)
	{
		m_curUIType = _1;
		UpdateRightToggle(_1);
		UpdateLeftView();
		UpdateGroupByType();
	}

	private void UpdateGroupByType(bool _1 = false)
	{
		m_changeState.SetToUIStateExtra((m_curUIType == FestivalWordUITask.SendWordUIType.MyWord) ? "MyFont" : "Sendfont", _1, false);
	}

	private void UpdateScroll(List<FestivalWordItemMyUIController> _1, List<int> _1, List<WordFillInfo> _1, CoupletsScrollType _1)
	{
		List<int> list = m_coupletsInfo.m_scrollType2FillWordIndexsDic.get_Item(_1);
		for (int i = 0; i < _1.Count; i++)
		{
			FestivalWordItemMyUIController festivalWordItemMyUIController = _1.get_Item(i);
			if (festivalWordItemMyUIController == null)
			{
				Debug.LogError("~~~~~~~~~~~~ UpdateScroll ~~~~~~~~~~~~~~~~~~~~");
			}
			else if (i < _1.Count)
			{
				festivalWordItemMyUIController.SetActiveSafely(_1: true);
				int num = 0;
				bool flag = list.Contains(i);
				WordFillInfo wordIndex = GetWordIndex(i, _1.get_Item(i), _1);
				festivalWordItemMyUIController.SetMyInfo(_1, wordIndex);
				festivalWordItemMyUIController.ShowItem(flag, _1.get_Item(i), num);
			}
			else
			{
				festivalWordItemMyUIController.Hide();
			}
		}
	}

	private WordFillInfo GetWordIndex(int _1, int _1, List<WordFillInfo> _1)
	{
		foreach (WordFillInfo item in _1)
		{
			if (item.WordId == _1 && item.WordIndex == _1)
			{
				return item;
			}
		}
		return null;
	}

	private void UpdateRightToggle(FestivalWordUITask.SendWordUIType _1)
	{
		m_darkGroup.SetActiveSafely(_1: false);
		m_darkGroup1.SetActiveSafely(_1: false);
		m_lightGroup.SetActiveSafely(_1: false);
		m_lightGroup1.SetActiveSafely(_1: false);
		switch (_1)
		{
		case FestivalWordUITask.SendWordUIType.MyWord:
			m_lightGroup.SetActiveSafely(_1: true);
			m_darkGroup1.SetActiveSafely(_1: true);
			break;
		case FestivalWordUITask.SendWordUIType.SendFriend:
			m_darkGroup.SetActiveSafely(_1: true);
			m_lightGroup1.SetActiveSafely(_1: true);
			break;
		}
	}

	private void UpdateLeftView()
	{
		if (ConfWordsAuspiciousCoupletsInfo == null)
		{
			Debug.LogError("~~~UpdateLeftView UpdateLeftView UpdateLeftView ConfWordsAuspiciousCoupletsInfo ~~~~~");
			return;
		}
		UpdateAskWord();
		List<WordFillInfo> list = new List<WordFillInfo>();
		if (ConfWordsAuspiciousCoupletsInfo.TopScroll.Count > 0)
		{
			list.AddRange(ConfWordsAuspiciousCoupletsInfo.TopScroll);
		}
		if (ConfWordsAuspiciousCoupletsInfo.LeftScroll.Count > 0)
		{
			list.AddRange(ConfWordsAuspiciousCoupletsInfo.LeftScroll);
		}
		if (ConfWordsAuspiciousCoupletsInfo.RightScroll.Count > 0)
		{
			list.AddRange(ConfWordsAuspiciousCoupletsInfo.RightScroll);
		}
		list.Sort(WordSort);
		for (int i = 0; i < m_wordItemUIControllers.Count; i++)
		{
			FestivalWordItemUIController festivalWordItemUIController = m_wordItemUIControllers.get_Item(i);
			if (i < list.Count)
			{
				festivalWordItemUIController.SetActiveSafely(_1: true);
				int value = 0;
				bool flag = m_ownWords.TryGetValue(list.get_Item(i).WordId, out value);
				festivalWordItemUIController.ShowItem(flag, list.get_Item(i).WordId, value);
			}
			else
			{
				festivalWordItemUIController.Hide();
			}
		}
	}

	private int WordSort(WordFillInfo _1, WordFillInfo _1)
	{
		if (_1 == null)
		{
			return -1;
		}
		if (_1 == null)
		{
			return -1;
		}
		return _1.WordId - _1.WordId;
	}

	private void UpdateAskWord()
	{
		int num = GameStaticVar.gamePlayer._0024ruD();
		m_askItemCtrl.Hide();
		if (num != 0)
		{
			m_askItemCtrl.ShowItem(_1: false, num, 0);
			m_askItemCtrl.UpdateNeedTextState();
		}
	}

	private FestivalWordItemBaseUIController GetMyWordItemCtrl(GameObject _1, Type _1, out bool _1)
	{
		_1 = false;
		FestivalWordItemMyUIController festivalWordItemMyUIController = null;
		festivalWordItemMyUIController = _1.GetComponentInChildren<FestivalWordItemMyUIController>();
		if (festivalWordItemMyUIController != null)
		{
			return festivalWordItemMyUIController;
		}
		_1 = true;
		if (_1 == typeof(FestivalWordItemUIController))
		{
			FestivalWordItemUIController festivalWordItemUIController = CreateItem<FestivalWordItemUIController>(m_fontPrefab.gameObject, _1);
			festivalWordItemUIController.EventOnBeginDrag += EventOnActionBeginDrag;
			festivalWordItemUIController.EventOnEndDrag += EventOnActionEndDrag;
			festivalWordItemUIController.EventOnDrag += EventOnActionDrag;
			return festivalWordItemUIController;
		}
		return CreateItem<FestivalWordItemMyUIController>(m_myFontPrefab.gameObject, _1);
	}

	private T CreateItem<T>(GameObject _1, GameObject _1) where T : FestivalWordItemBaseUIController
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(_1);
		T result = GameObjectUtility.AddControllerToGameObject<T>(gameObject);
		gameObject.transform.SetParent(_1.transform, worldPositionStays: false);
		gameObject.transform.localPosition = Vector3.zero;
		return result;
	}

	private void EventOnActionBeginDrag(FestivalWordItemUIController _1, PointerEventData _1)
	{
		Debug.Log("EventOnActionBeginDrag");
		CreateDraggingActionOrderItem(_1.m_wordId, _1.m_count, _1.transform.position, _1.m_isGet);
	}

	private void EventOnActionEndDrag(FestivalWordItemUIController _1, PointerEventData _1)
	{
		Debug.Log("EventOnActionEndDrag");
		DropDraggingActionOrderItem(_1.position);
	}

	private void EventOnActionDrag(FestivalWordItemUIController _1, PointerEventData _1)
	{
		MoveDraggingItem(_1.position);
	}

	private void CreateDraggingActionOrderItem(int _1, int _1, Vector3 _1, bool _1 = true)
	{
		if (_1 != 0 && !(m_followWordItemCtrl == null))
		{
			HideFollowDragItem();
			m_followWordItemCtrl.ShowItem(_1, _1, _1);
			UpdateFollowPos(_1);
		}
	}

	private void UpdateFollowPos(Vector3 _1)
	{
		m_followWordItemCtrl.transform.position = _1 + new Vector3(0f, 0.3f, 0f);
	}

	public void HideFollowDragItem()
	{
		if (!(m_followWordItemCtrl == null))
		{
			m_followWordItemCtrl.Hide();
		}
	}

	private void MoveDraggingItem(Vector3 _1)
	{
		if (!(m_followWordItemCtrl == null) && m_followWordItemCtrl.IsShow)
		{
			Camera componentInParent = GetComponentInParent<Camera>();
			if (RectTransformUtility.ScreenPointToWorldPointInRectangle(GetComponentInParent<Canvas>().transform as RectTransform, _1, componentInParent, out var worldPoint))
			{
				UpdateFollowPos(worldPoint);
			}
		}
	}

	private void DropDraggingActionOrderItem(Vector2 _1)
	{
		if (m_followWordItemCtrl == null)
		{
			return;
		}
		Camera componentInParent = GetComponentInParent<Camera>();
		if (RectTransformUtility.RectangleContainsScreenPoint(m_askWordDummy.transform as RectTransform, _1, componentInParent))
		{
			AskWordImpl(m_followWordItemCtrl.m_wordId);
			HideFollowDragItem();
			return;
		}
		if (m_curUIType == FestivalWordUITask.SendWordUIType.MyWord)
		{
			FestivalWordItemMyUIController festivalWordItemMyUIController = CheckWordDragCtrl(m_topWordCtrlLst, _1);
			if (festivalWordItemMyUIController == null)
			{
				festivalWordItemMyUIController = CheckWordDragCtrl(m_leftWordCtrlLst, _1);
				if (festivalWordItemMyUIController == null)
				{
					festivalWordItemMyUIController = CheckWordDragCtrl(m_rightWordCtrlLst, _1);
				}
			}
			if (festivalWordItemMyUIController != null)
			{
				FillWordImp(festivalWordItemMyUIController);
			}
		}
		HideFollowDragItem();
	}

	private FestivalWordItemMyUIController CheckWordDragCtrl(List<FestivalWordItemMyUIController> _1, Vector2 _1)
	{
		if (m_followWordItemCtrl == null || !m_followWordItemCtrl.IsShow)
		{
			return null;
		}
		Camera componentInParent = GetComponentInParent<Camera>();
		foreach (FestivalWordItemMyUIController item in _1)
		{
			if (item.gameObject.activeSelf && !item.m_isGet && RectTransformUtility.RectangleContainsScreenPoint(item.transform as RectTransform, _1, componentInParent) && item.FillInfo != null && item.FillInfo.WordId == m_followWordItemCtrl.m_wordId)
			{
				return item;
			}
		}
		return null;
	}

	private void FillWordImp(FestivalWordItemMyUIController _1)
	{
		if (EventOnFillWord != null)
		{
			EventOnFillWord(_1);
		}
	}

	private void AskWordImpl(int _1)
	{
		if (EventOnAskWord != null)
		{
			EventOnAskWord(_1);
		}
	}

	private void OnMyWordCb()
	{
		if (m_curUIType != FestivalWordUITask.SendWordUIType.MyWord)
		{
			OnChgShowType(FestivalWordUITask.SendWordUIType.MyWord);
		}
	}

	private void OnSendCb()
	{
		if (m_curUIType != FestivalWordUITask.SendWordUIType.SendFriend)
		{
			OnChgShowType(FestivalWordUITask.SendWordUIType.SendFriend);
		}
	}
}
