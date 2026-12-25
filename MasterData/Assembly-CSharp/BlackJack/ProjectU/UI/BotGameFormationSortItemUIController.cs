using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class BotGameFormationSortItemUIController : UIControllerBase, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	private BotGameFormationSortUIController m_owner;

	[AutoBind("./HideButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_hideButton;

	[AutoBind("./CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_cancelButton;

	[AutoBind("./Dummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_portraitRoot;

	private CharacterListItemUIController m_portrait;

	private int m_slot;

	private int m_charId;

	private int? m_dragPointerId;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_hideButton", OnToggleHiddenClick);
		SetButtonClickListener("m_cancelButton", OnToggleHiddenClick);
	}

	public void Setup(BotGameFormationSortUIController p1, GameObject p2)
	{
		m_owner = p1;
		GameObject p3 = GameObjectInstanteUtil.Instantiate(p2, m_portraitRoot, p3: false);
		m_portrait = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(p3);
	}

	public void InitSlot(int p1)
	{
		m_slot = p1;
		m_charId = -1;
	}

	public bool Refresh(int p1, bool p2, bool p3)
	{
		if (m_charId != p1)
		{
			m_charId = p1;
			StaticActor staticActor = ((p1 == 0) ? null : (GameStaticVar.gamePlayer._0024snD(p1) as StaticActor));
			m_portrait.SetActiveSafely(staticActor != null);
			if (staticActor != null)
			{
				m_portrait.Initialize(new CharacterShowInfo(staticActor), m_slot, CharacterListItemUIController.CharacterListItemType.CharacterChg);
			}
		}
		bool activeSelf = m_portrait.gameObject.activeSelf;
		if (activeSelf)
		{
			m_portrait.SetFormationHidden(p3);
		}
		m_hideButton.SetActiveSafely((activeSelf & p2) && !p3);
		m_cancelButton.SetActiveSafely(activeSelf & p2 & p3);
		return activeSelf;
	}

	public void OnBeginDrag(PointerEventData p1)
	{
		if (!m_dragPointerId.HasValue && p1.button == PointerEventData.InputButton.Left && !(p1.pointerPress != m_portrait.gameObject))
		{
			p1.eligibleForClick = false;
			if (m_owner.TryShowDragPreview(m_portrait, p1))
			{
				m_dragPointerId = p1.pointerId;
			}
		}
	}

	public void OnDrag(PointerEventData p1)
	{
		if (m_dragPointerId == p1.pointerId)
		{
			m_owner.MoveDragPreview(p1);
		}
	}

	public void OnEndDrag(PointerEventData p1)
	{
		if (m_dragPointerId == p1.pointerId)
		{
			m_dragPointerId = null;
			m_owner.HideDragPreview();
			BotGameFormationSortItemUIController botGameFormationSortItemUIController = p1.pointerCurrentRaycast.gameObject?.GetComponentInParent<BotGameFormationSortItemUIController>();
			if (botGameFormationSortItemUIController != null && botGameFormationSortItemUIController != this && botGameFormationSortItemUIController.m_owner == m_owner && botGameFormationSortItemUIController.m_portrait.gameObject.activeSelf)
			{
				m_owner.Swap(m_slot, botGameFormationSortItemUIController.m_slot);
			}
		}
	}

	private void OnDisable()
	{
		if (m_dragPointerId.HasValue)
		{
			m_dragPointerId = null;
			m_owner.HideDragPreview();
		}
	}

	private void OnToggleHiddenClick(UIControllerBase p1)
	{
		m_owner.ToggleHidden(m_charId);
	}
}
