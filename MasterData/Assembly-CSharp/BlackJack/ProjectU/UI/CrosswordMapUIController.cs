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
		m_mapNodeItemObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<CrosswordDicItemUIController>(m_wordItemObj);
		m_wordDicItemPool.Setup(m_wordItemObj, m_wordDicRoot);
		m_wordItemObj.SetActiveSafely(p2: false);
		CrosswordPointDescComponent crosswordPointDescComponent = GameObjectUtility.AddControllerToGameObject<CrosswordPointDescComponent>(m_wordDicPanelStateCtrl.gameObject);
		crosswordPointDescComponent.SetGameObject(m_wordDicPanelStateCtrl.gameObject, p2: true, null, m_wordDicBgRoot);
		crosswordPointDescComponent.EventOnClose += OnWordDicPanelClose;
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset("Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_Tianzi/UI_Tianzi_hou_Graphic_Prefab.prefab"), m_bgSpineRoot1.transform) as GameObject;
		m_bgCtrl1 = gameObject.GetComponent<SkeletonGraphic>();
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		if (m_bgCtrl1.AnimationState == null)
		{
			m_bgCtrl1.Initialize(overwrite: false);
		}
		if (p1)
		{
			m_bgCtrl1.AnimationState.SetAnimation(0, "hou_A", loop: false);
			m_bgCtrl1.AnimationState.AddAnimation(0, "hou_B", loop: true, 0f);
		}
		else
		{
			m_bgCtrl1.AnimationState.SetAnimation(0, "hou_C", loop: false);
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void InitPanel(int p1, List<int> p2, List<int> p3, List<CrosswordAnswerInfo> p4)
	{
		StopAllCoroutines();
		m_canvasCamera = transform.GetComponentInParent<Camera>();
		m_allWordIdList = p2;
		m_mapNodeItemPool.Deactive();
		m_mapNodeItemList.Clear();
		ConfigDataCrosswordMapInfo configDataCrosswordMapInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordMapInfo(p1);
		List<ConfigDataCrosswordMapNodeInfo> list = new List<ConfigDataCrosswordMapNodeInfo>();
		foreach (ConfigDataCrosswordMapNodeInfo value in ConfigDataLoader.Instance.GetAllConfigDataCrosswordMapNodeInfo().Values)
		{
			if (value.MapId == p1)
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
				bool p5 = false;
				CrosswordMapNodeItemUIController crosswordMapNodeItemUIController = m_mapNodeItemPool.Allocate(out p5);
				if (p5)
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
		for (i = 0; i < p2.Count; i++)
		{
			bool p6 = false;
			CrosswordDicItemUIController crosswordDicItemUIController = m_wordDicItemPool.Allocate(out p6);
			if (p6)
			{
				crosswordDicItemUIController.InitEvent();
				crosswordDicItemUIController.EventOnItemClick += OnDicItemClick;
				crosswordDicItemUIController.EventOnItemDragStart += OnButtonDragStart;
				crosswordDicItemUIController.EventOnItemDragging += OnButtonDragging;
				crosswordDicItemUIController.EventOnItemDragEnd += OnButtonDragEnd;
			}
			crosswordDicItemUIController.Init(p2.get_Item(i), i, p3.Contains(i));
			bool p7 = p4.Find((CrosswordAnswerInfo crosswordAnswerInfo) => crosswordAnswerInfo.WordId == i) != null;
			crosswordDicItemUIController.UpdateItem(p7, p2: false, p3: false, p4: false);
			m_wordDicItemList.Add(crosswordDicItemUIController);
		}
		ShowOrCloseDicPanel(p1: false, p2: true);
		HideDragItem(p1: true);
		m_mapContent.anchoredPosition = Vector2.zero;
	}

	public void UpdateDicPanel(List<CrosswordAnswerInfo> p1, List<CrosswordAnswerInfo> p2, List<CrosswordAnswerInfo> p3, int p4)
	{
		foreach (CrosswordDicItemUIController item in m_wordDicItemList)
		{
			bool p5 = p2.Find((CrosswordAnswerInfo crosswordAnswerInfo) => crosswordAnswerInfo.WordId == item.Index) != null;
			bool p6 = p3.Find((CrosswordAnswerInfo crosswordAnswerInfo) => crosswordAnswerInfo.WordId == item.Index) != null;
			bool p7 = p1.Find((CrosswordAnswerInfo crosswordAnswerInfo) => crosswordAnswerInfo.WordId == item.Index) != null;
			item.UpdateItem(p7, p4 == item.Index, p5, p6);
		}
	}

	public void UpdateMap(List<CrosswordAnswerInfo> p1, List<CrosswordAnswerInfo> p2, List<CrosswordAnswerInfo> p3, int p4, bool p5)
	{
		foreach (CrosswordMapNodeItemUIController mapNodeItem in m_mapNodeItemList)
		{
			ConfigDataCrosswordMapNodeInfo nodeConfig = ConfigDataLoader.Instance.GetConfigDataCrosswordMapNodeInfo(mapNodeItem.NodeId);
			CrosswordAnswerInfo crosswordAnswerInfo = p1.Find((CrosswordAnswerInfo crosswordAnswerInfo2) => crosswordAnswerInfo2.PosX == nodeConfig.PosX && crosswordAnswerInfo2.PosY == nodeConfig.PosY);
			bool p6 = p2.Find((CrosswordAnswerInfo crosswordAnswerInfo2) => crosswordAnswerInfo2.PosX == nodeConfig.PosX && crosswordAnswerInfo2.PosY == nodeConfig.PosY) != null;
			bool p7 = p3.Find((CrosswordAnswerInfo crosswordAnswerInfo2) => crosswordAnswerInfo2.PosX == nodeConfig.PosX && crosswordAnswerInfo2.PosY == nodeConfig.PosY) != null;
			if (crosswordAnswerInfo == null)
			{
				mapNodeItem.UpdateItem(0, 0, p7, p6, p5: false, !p5);
			}
			else
			{
				mapNodeItem.UpdateItem(m_allWordIdList.IsIndexValid(crosswordAnswerInfo.WordId) ? m_allWordIdList.get_Item(crosswordAnswerInfo.WordId) : 0, crosswordAnswerInfo.WordId, p7, p6, p4 == crosswordAnswerInfo.WordId, !p5);
			}
		}
	}

	public void UpdateCompCount(int p1, int p2)
	{
		m_bestRewardText.SetTextSafely((!CrosswordUtil.IsRewardPanelOpen()) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_NotUnlocked) : string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelTip), UIUtility.GetChineseNumbers(Mathf.Min(GameStaticVar.gamePlayer._0024mwd(), p2))));
		m_curCompCountText.SetTextSafely($"{Mathf.Min(p1, p2)}/{p2}");
	}

	public void UpdateDragItem(int p1)
	{
		m_dragItemRoot.SetActiveSafely(p2: true);
		int p2 = m_allWordIdList.get_Item(p1);
		CommonUIStateController component = m_dragItemObj.GetComponent<CommonUIStateController>();
		Text componentInChildren = m_dragItemObj.GetComponentInChildren<Text>();
		if (component != null)
		{
			component.SetToUIStateExtra("Show");
		}
		ConfigDataCrosswordDictionaryInfo configDataCrosswordDictionaryInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordDictionaryInfo(p2);
		if (configDataCrosswordDictionaryInfo != null)
		{
			componentInChildren.SetTextSafely(configDataCrosswordDictionaryInfo.WordStr);
		}
		else
		{
			componentInChildren.SetTextSafely(string.Empty);
		}
	}

	public void UpdateDragItemPos(Vector2 p1)
	{
		m_dragItemObj.SetActiveSafely(p2: true);
		m_dragItemRoot.SetActiveSafely(p2: true);
		RectTransform component = m_dragItemRoot.GetComponent<RectTransform>();
		RectTransform component2 = m_dragItemObj.GetComponent<RectTransform>();
		if (m_canvasCamera == null)
		{
			m_canvasCamera = transform.GetComponentInParent<Camera>();
		}
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(component, p1, m_canvasCamera, out var localPoint))
		{
			component2.anchoredPosition = localPoint;
		}
	}

	public void HideDragItem(bool p1 = false)
	{
		CommonUIStateController component = m_dragItemObj.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component.SetToUIStateExtra("Close", p1, p3: true, (bool flag) =>
			{
				m_dragItemRoot.SetActiveSafely(p2: false);
			});
		}
		else
		{
			m_dragItemObj.SetActiveSafely(p2: false);
			m_dragItemRoot.SetActiveSafely(p2: false);
		}
	}

	public CrosswordMapNodeItemUIController GetDragCrashItem(Vector2 p1)
	{
		RectTransform component = m_mapRoot.GetComponent<RectTransform>();
		if (m_canvasCamera == null)
		{
			m_canvasCamera = transform.GetComponentInParent<Camera>();
		}
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(component, p1, m_canvasCamera, out var localPoint))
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

	public void ShowOrCloseDicPanel(bool p1, bool p2, int p3 = 0)
	{
		if (p1 && ConfigDataLoader.Instance.GetConfigDataCrosswordMapNodeInfo(p3) != null)
		{
			foreach (CrosswordMapNodeItemUIController mapNodeItem in m_mapNodeItemList)
			{
				if (mapNodeItem.NodeId == p3)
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
		m_wordDicPanelStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2, p3: false);
		m_viewStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2, p3: false);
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

	private void OnDicItemClick(int p1)
	{
		if (EventOnDicItemClick != null)
		{
			EventOnDicItemClick(p1);
		}
	}

	private void OnButtonClick(int p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(p1);
		}
	}

	private void OnButtonDragStart(int p1)
	{
		if (EventOnItemDragStart != null)
		{
			EventOnItemDragStart(p1);
		}
	}

	private void OnButtonDragging(Vector2 p1)
	{
		if (EventOnItemDragging != null)
		{
			EventOnItemDragging(p1);
		}
	}

	private void OnButtonDragEnd(Vector2 p1)
	{
		if (EventOnItemDragEnd != null)
		{
			EventOnItemDragEnd(p1);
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
