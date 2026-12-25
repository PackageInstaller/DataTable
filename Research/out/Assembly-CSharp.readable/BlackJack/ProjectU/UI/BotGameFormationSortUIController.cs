using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameFormationSortUIController : UIControllerBase
{
	private CharacterListItemUIController m_dragPreview;

	private readonly GameObjectPool<BotGameFormationSortItemUIController> m_heroItemPool = new GameObjectPool<BotGameFormationSortItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/SelectScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemRoot;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBgButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	[AutoBind("./Prefab/ItemPrefab", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_itemPrefab;

	[AutoBind("./Detail/AllHideButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_toggleAllButton;

	[AutoBind("./Detail/AllHideButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_toggleAllText;

	public event Action<int, int> EventOnSwap;

	public event Action<int> EventOnToggleHidden;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroItemPool.Setup(m_itemPrefab, m_heroItemRoot);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void InitPanel(int p1)
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath);
		for (int i = 0; i < p1; i++)
		{
			BotGameFormationSortItemUIController botGameFormationSortItemUIController = m_heroItemPool.Refresh(i, out var p2);
			if (p2)
			{
				botGameFormationSortItemUIController.Setup(this, asset);
			}
			botGameFormationSortItemUIController.InitSlot(i);
		}
		m_heroItemPool.DeactiveFrom(p1);
	}

	public void UpdatePanel(Dictionary<int, int> p1, HashSet<int> p2, bool p3, bool p4)
	{
		List<BotGameFormationSortItemUIController> list = m_heroItemPool.GetList();
		bool flag = false;
		for (int i = 0; i < p1.Count; i++)
		{
			int num = p1.get_Item(i);
			flag |= list.get_Item(i).Refresh(num, p3, p2.Contains(num));
		}
		m_toggleAllButton.SetActiveSafely(p3 & flag);
		if (p3 & flag)
		{
			m_toggleAllText.SetTextSafely((p4 ? StringTableId.StringTableId_AllShowTip : StringTableId.StringTableId_AllHideTip).GetString());
		}
	}

	internal void Swap(int p1, int p2)
	{
		EventOnSwap?.Invoke(p1, p2);
	}

	internal void ToggleHidden(int p1)
	{
		EventOnToggleHidden?.Invoke(p1);
	}

	internal bool TryShowDragPreview(CharacterListItemUIController p1, PointerEventData p2)
	{
		if (m_dragPreview != null && m_dragPreview.gameObject.activeSelf)
		{
			return false;
		}
		if (m_dragPreview == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath), p1.transform.parent, p3: false);
			gameObject.transform.SetParent(transform, worldPositionStays: true);
			CanvasGroup orAddComponent = gameObject.GetOrAddComponent<CanvasGroup>();
			orAddComponent.blocksRaycasts = false;
			orAddComponent.interactable = false;
			m_dragPreview = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(gameObject);
		}
		m_dragPreview.SetActiveSafely(p2: true);
		m_dragPreview.Initialize(p1.ShowInfo, p1.IndexCtrl, CharacterListItemUIController.CharacterListItemType.CharacterChg);
		m_dragPreview.SetFormationHidden(p1: false);
		MoveDragPreview(p2);
		return true;
	}

	internal void MoveDragPreview(PointerEventData p1)
	{
		if (RectTransformUtility.ScreenPointToWorldPointInRectangle((RectTransform)transform, p1.position, p1.pressEventCamera, out var worldPoint))
		{
			m_dragPreview.transform.position = worldPoint;
		}
	}

	internal void HideDragPreview()
	{
		m_dragPreview.SetActiveSafely(p2: false);
	}
}
