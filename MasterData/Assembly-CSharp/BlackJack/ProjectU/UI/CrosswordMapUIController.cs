using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CrosswordMapUIController : UIControllerBase
{
	private Camera m_canvasCamera;

	private List<int> m_allWordIdList = new List<int>();

	private GameObjectPool<CrosswordMapNodeItemUIController> m_mapNodeItemPool = new GameObjectPool<CrosswordMapNodeItemUIController>();

	private List<CrosswordMapNodeItemUIController> m_mapNodeItemList = new List<CrosswordMapNodeItemUIController>();

	private GameObjectPool<CrosswordDicItemUIController> m_wordDicItemPool = new GameObjectPool<CrosswordDicItemUIController>();

	private List<CrosswordDicItemUIController> m_wordDicItemList = new List<CrosswordDicItemUIController>();

	private SkeletonGraphic m_bgCtrl1;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_detailRect;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_mapContent;

	[AutoBind("./Detail/ScrollView/Viewport/Content/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapRoot;

	[AutoBind("./Detail/ScrollView/Viewport/Content/TextGroup/FontItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapNodeItemObj;

	[AutoBind("./Detail/ScrollView/Viewport", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_viewStateCtrl;

	[AutoBind("./FontLibraryPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_wordDicPanelStateCtrl;

	[AutoBind("./FontLibraryPanel/BG", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_wordDicPanelRect;

	[AutoBind("./FontLibraryPanel/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_wordDicPanelCloseButton;

	[AutoBind("./FontLibraryPanel/BG", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_wordDicBgRoot;

	[AutoBind("./FontLibraryPanel/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_wordDicRoot;

	[AutoBind("./FontLibraryPanel/ScrollView/Viewport/Content/FontLibraryItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_wordItemObj;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dragItemRoot;

	[AutoBind("./Prefab/BigFontItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dragItemObj;

	[AutoBind("./Detail/ScrollView/Viewport/Content/RewardPanel/FontItem", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardPanelButton;

	[AutoBind("./Detail/ScrollView/Viewport/Content/RewardPanel/ProgressGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curCompCountText;

	[AutoBind("./Detail/ScrollView/Viewport/Content/RewardPanel/LevelGroup/FontText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bestRewardText;

	[AutoBind("./Detail/ScrollView/Viewport/Content/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GridLayoutGroup m_mapLayout;

	[AutoBind("./Detail/ScrollView/Viewport/Content/HouDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bgSpineRoot1;

	public event Action<int> EventOnItemClick;

	public event Action<int> EventOnDicItemClick;

	public event Action<int> EventOnItemDragStart;

	public event Action<Vector2> EventOnItemDragEnd;

	public event Action<Vector2> EventOnItemDragging;

	public event Action<UIControllerBase> EventOnWordDicPanelClose;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<CrosswordMapNodeItemUIController>(m_mapNodeItemObj);
		m_mapNodeItemPool.Setup(m_mapNodeItemObj, m_mapRoot);
		m_mapNodeItemObj.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<CrosswordDicItemUIController>(m_wordItemObj);
		m_wordDicItemPool.Setup(m_wordItemObj, m_wordDicRoot);
		m_wordItemObj.SetActiveSafely(_1: false);
		CrosswordPointDescComponent crosswordPointDescComponent = GameObjectUtility.AddControllerToGameObject<CrosswordPointDescComponent>(m_wordDicPanelStateCtrl.gameObject);
		crosswordPointDescComponent.SetGameObject(m_wordDicPanelStateCtrl.gameObject, _1: true, null, m_wordDicBgRoot);
		crosswordPointDescComponent.EventOnClose += OnWordDicPanelClose;
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset("Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_Tianzi/UI_Tianzi_hou_Graphic_Prefab.prefab"), m_bgSpineRoot1.transform) as GameObject;
		m_bgCtrl1 = gameObject.GetComponent<SkeletonGraphic>();
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		if (m_bgCtrl1.AnimationState == null)
		{
			m_bgCtrl1.Initialize(overwrite: false);
		}
		if (_1)
		{
			m_bgCtrl1.AnimationState.SetAnimation(0, "hou_A", loop: false);
			m_bgCtrl1.AnimationState.AddAnimation(0, "hou_B", loop: true, 0f);
		}
		else
		{
			m_bgCtrl1.AnimationState.SetAnimation(0, "hou_C", loop: false);
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void InitPanel(int _1, List<int> _1, List<int> _1, List<CrosswordAnswerInfo> _1)
	{
		StopAllCoroutines();
		m_canvasCamera = transform.GetComponentInParent<Camera>();
		m_allWordIdList = _1;
		m_mapNodeItemPool.Deactive();
		m_mapNodeItemList.Clear();
		ConfigDataCrosswordMapInfo configDataCrosswordMapInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordMapInfo(_1);
		List<ConfigDataCrosswordMapNodeInfo> list = new List<ConfigDataCrosswordMapNodeInfo>();
		foreach (ConfigDataCrosswordMapNodeInfo value in ConfigDataLoader.Instance.GetAllConfigDataCrosswordMapNodeInfo().Values)
		{
			if (value.MapId == _1)
			{
				list.Add(value);
			}
		}
		m_mapLayout.constraintCount = configDataCrosswordMapInfo.SizeX;
		for (int indexY = 0; indexY < configDataCrosswordMapInfo.SizeY; indexY++)
		{
			int indexX;
			for (indexX = 0; indexX < configDataCrosswordMapInfo.SizeX; indexX++)
			{
				bool _2 = false;
				CrosswordMapNodeItemUIController crosswordMapNodeItemUIController = m_mapNodeItemPool.Allocate(out _2);
				if (_2)
				{
					crosswordMapNodeItemUIController.EventOnItemClick += OnButtonClick;
					crosswordMapNodeItemUIController.EventOnItemDragStart += OnButtonDragStart;
					crosswordMapNodeItemUIController.EventOnItemDragging += OnButtonDragging;
					crosswordMapNodeItemUIController.EventOnItemDragEnd += OnButtonDragEnd;
				}
				ConfigDataCrosswordMapNodeInfo configDataCrosswordMapNodeInfo = list.Find((ConfigDataCrosswordMapNodeInfo configDataCrosswordMapNodeInfo2) => configDataCrosswordMapNodeInfo2.PosX == indexX && configDataCrosswordMapNodeInfo2.PosY == indexY);
				if (configDataCrosswordMapNodeInfo != null)
				{
					crosswordMapNodeItemUIController.InitInfo(configDataCrosswordMapNodeInfo.ID);
					m_mapNodeItemList.Add(crosswordMapNodeItemUIController);
				}
				else
				{
					crosswordMapNodeItemUIController.InitInfo(0);
				}
			}
		}
		m_wordDicItemPool.Deactive();
		m_wordDicItemList.Clear();
		int i;
		for (i = 0; i < _1.Count; i++)
		{
			bool _3 = false;
			CrosswordDicItemUIController crosswordDicItemUIController = m_wordDicItemPool.Allocate(out _3);
			if (_3)
			{
				crosswordDicItemUIController.InitEvent();
				crosswordDicItemUIController.EventOnItemClick += OnDicItemClick;
				crosswordDicItemUIController.EventOnItemDragStart += OnButtonDragStart;
				crosswordDicItemUIController.EventOnItemDragging += OnButtonDragging;
				crosswordDicItemUIController.EventOnItemDragEnd += OnButtonDragEnd;
			}
			crosswordDicItemUIController.Init(_1.get_Item(i), i, _1.Contains(i));
			bool flag = _1.Find((CrosswordAnswerInfo crosswordAnswerInfo) => crosswordAnswerInfo.WordId == i) != null;
			crosswordDicItemUIController.UpdateItem(flag, false, false, false);
			m_wordDicItemList.Add(crosswordDicItemUIController);
		}
		ShowOrCloseDicPanel(false, true);
		HideDragItem(_1: true);
		m_mapContent.anchoredPosition = Vector2.zero;
	}

	public void UpdateDicPanel(List<CrosswordAnswerInfo> _1, List<CrosswordAnswerInfo> _1, List<CrosswordAnswerInfo> _1, int _1)
	{
		foreach (CrosswordDicItemUIController item in m_wordDicItemList)
		{
			bool flag = _1.Find((CrosswordAnswerInfo crosswordAnswerInfo) => crosswordAnswerInfo.WordId == item.Index) != null;
			bool flag2 = _1.Find((CrosswordAnswerInfo crosswordAnswerInfo) => crosswordAnswerInfo.WordId == item.Index) != null;
			bool flag3 = _1.Find((CrosswordAnswerInfo crosswordAnswerInfo) => crosswordAnswerInfo.WordId == item.Index) != null;
			item.UpdateItem(flag3, _1 == item.Index, flag, flag2);
		}
	}

	public void UpdateMap(List<CrosswordAnswerInfo> _1, List<CrosswordAnswerInfo> _1, List<CrosswordAnswerInfo> _1, int _1, bool _1)
	{
		foreach (CrosswordMapNodeItemUIController mapNodeItem in m_mapNodeItemList)
		{
			ConfigDataCrosswordMapNodeInfo nodeConfig = ConfigDataLoader.Instance.GetConfigDataCrosswordMapNodeInfo(mapNodeItem.NodeId);
			CrosswordAnswerInfo crosswordAnswerInfo = _1.Find((CrosswordAnswerInfo crosswordAnswerInfo2) => crosswordAnswerInfo2.PosX == nodeConfig.PosX && crosswordAnswerInfo2.PosY == nodeConfig.PosY);
			bool flag = _1.Find((CrosswordAnswerInfo crosswordAnswerInfo2) => crosswordAnswerInfo2.PosX == nodeConfig.PosX && crosswordAnswerInfo2.PosY == nodeConfig.PosY) != null;
			bool flag2 = _1.Find((CrosswordAnswerInfo crosswordAnswerInfo2) => crosswordAnswerInfo2.PosX == nodeConfig.PosX && crosswordAnswerInfo2.PosY == nodeConfig.PosY) != null;
			if (crosswordAnswerInfo == null)
			{
				mapNodeItem.UpdateItem(0, 0, flag2, flag, _1: false, !_1);
			}
			else
			{
				mapNodeItem.UpdateItem(m_allWordIdList.IsIndexValid(crosswordAnswerInfo.WordId) ? m_allWordIdList.get_Item(crosswordAnswerInfo.WordId) : 0, crosswordAnswerInfo.WordId, flag2, flag, _1 == crosswordAnswerInfo.WordId, !_1);
			}
		}
	}

	public void UpdateCompCount(int _1, int _1)
	{
		m_bestRewardText.SetTextSafely((!CrosswordUtil.IsRewardPanelOpen()) ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_NotUnlocked) : string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_LevelTip), UIUtility.GetChineseNumbers(Mathf.Min(GameStaticVar.gamePlayer._0024gQd(), _1))));
		m_curCompCountText.SetTextSafely($"{Mathf.Min(_1, _1)}/{_1}");
	}

	public void UpdateDragItem(int _1)
	{
		m_dragItemRoot.SetActiveSafely(_1: true);
		int num = m_allWordIdList.get_Item(_1);
		CommonUIStateController component = m_dragItemObj.GetComponent<CommonUIStateController>();
		Text componentInChildren = m_dragItemObj.GetComponentInChildren<Text>();
		if (component != null)
		{
			component.SetToUIStateExtra("Show");
		}
		ConfigDataCrosswordDictionaryInfo configDataCrosswordDictionaryInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordDictionaryInfo(num);
		if (configDataCrosswordDictionaryInfo != null)
		{
			componentInChildren.SetTextSafely(configDataCrosswordDictionaryInfo.WordStr);
		}
		else
		{
			componentInChildren.SetTextSafely(string.Empty);
		}
	}

	public void UpdateDragItemPos(Vector2 _1)
	{
		m_dragItemObj.SetActiveSafely(_1: true);
		m_dragItemRoot.SetActiveSafely(_1: true);
		RectTransform component = m_dragItemRoot.GetComponent<RectTransform>();
		RectTransform component2 = m_dragItemObj.GetComponent<RectTransform>();
		if (m_canvasCamera == null)
		{
			m_canvasCamera = transform.GetComponentInParent<Camera>();
		}
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(component, _1, m_canvasCamera, out var localPoint))
		{
			component2.anchoredPosition = localPoint;
		}
	}

	public void HideDragItem(bool _1 = false)
	{
		CommonUIStateController component = m_dragItemObj.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component.SetToUIStateExtra("Close", _1, _1: true, delegate
			{
				m_dragItemRoot.SetActiveSafely(_1: false);
			});
		}
		else
		{
			m_dragItemObj.SetActiveSafely(_1: false);
			m_dragItemRoot.SetActiveSafely(_1: false);
		}
	}

	public CrosswordMapNodeItemUIController GetDragCrashItem(Vector2 _1)
	{
		RectTransform component = m_mapRoot.GetComponent<RectTransform>();
		if (m_canvasCamera == null)
		{
			m_canvasCamera = transform.GetComponentInParent<Camera>();
		}
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(component, _1, m_canvasCamera, out var localPoint))
		{
			RectTransform component2 = m_dragItemObj.GetComponent<RectTransform>();
			localPoint.x -= (component2.pivot.x - 0.5f) * component2.rect.width;
			localPoint.y -= (component2.pivot.y - 0.5f) * component2.rect.height;
			foreach (CrosswordMapNodeItemUIController mapNodeItem in m_mapNodeItemList)
			{
				float num = mapNodeItem.Rect.anchoredPosition.x - mapNodeItem.Rect.rect.width / 2f;
				float num2 = mapNodeItem.Rect.anchoredPosition.x + mapNodeItem.Rect.rect.width / 2f;
				float num3 = mapNodeItem.Rect.anchoredPosition.y + mapNodeItem.Rect.rect.height / 2f;
				float num4 = mapNodeItem.Rect.anchoredPosition.y - mapNodeItem.Rect.rect.height / 2f;
				if (localPoint.x < num2 && localPoint.x > num && localPoint.y < num3 && localPoint.y > num4 && !mapNodeItem.IsEmpty && !mapNodeItem.IsFix)
				{
					return mapNodeItem;
				}
			}
		}
		return null;
	}

	public void ShowOrCloseDicPanel(bool _1, bool _1, int _1 = 0)
	{
		if (_1 && ConfigDataLoader.Instance.GetConfigDataCrosswordMapNodeInfo(_1) != null)
		{
			foreach (CrosswordMapNodeItemUIController mapNodeItem in m_mapNodeItemList)
			{
				if (mapNodeItem.NodeId == _1)
				{
					Vector2 localPoint = default;
					RectTransformUtility.ScreenPointToLocalPointInRectangle(m_detailRect, RectTransformUtility.WorldToScreenPoint(m_canvasCamera, mapNodeItem.Rect.position), m_canvasCamera, out localPoint);
					if (localPoint.x + m_detailRect.rect.width / 2f + mapNodeItem.Rect.rect.width / 2f > m_detailRect.rect.width - m_wordDicPanelRect.rect.width)
					{
						StopAllCoroutines();
						StartCoroutine(MoveContent());
						break;
					}
				}
			}
		}
		m_wordDicPanelStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close", _1, false);
		m_viewStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close", _1, false);
	}

	private IEnumerator MoveContent()
	{
		float totalLength = m_wordDicPanelRect.rect.width;
		float totalTime = 0.2f;
		float time = 0f;
		float preFactor = 0f;
		while (time <= totalTime)
		{
			time += Time.deltaTime;
			float num = Mathf.Clamp01(time / totalTime);
			Vector2 anchoredPosition = m_mapContent.anchoredPosition;
			anchoredPosition.x -= (num - preFactor) * totalLength;
			m_mapContent.anchoredPosition = anchoredPosition;
			preFactor = num;
			yield return null;
		}
	}

	private void OnDicItemClick(int _1)
	{
		if (EventOnDicItemClick != null)
		{
			EventOnDicItemClick(_1);
		}
	}

	private void OnButtonClick(int _1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(_1);
		}
	}

	private void OnButtonDragStart(int _1)
	{
		if (EventOnItemDragStart != null)
		{
			EventOnItemDragStart(_1);
		}
	}

	private void OnButtonDragging(Vector2 _1)
	{
		if (EventOnItemDragging != null)
		{
			EventOnItemDragging(_1);
		}
	}

	private void OnButtonDragEnd(Vector2 _1)
	{
		if (EventOnItemDragEnd != null)
		{
			EventOnItemDragEnd(_1);
		}
	}

	private void OnWordDicPanelClose()
	{
		if (EventOnWordDicPanelClose != null)
		{
			EventOnWordDicPanelClose(this);
		}
	}
}
