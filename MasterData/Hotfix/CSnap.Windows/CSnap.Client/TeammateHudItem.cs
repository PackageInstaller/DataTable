using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class TeammateHudItem : AUIItemView, IHUDStatusParent
{
	[Header("UI高度偏移")]
	[SerializeField]
	protected float OverrideUIHeight;

	[Header("请勿修改名称或者挪动层级")]
	public Transform numberArea;

	public CanvasGroup numberAreaCanvasGroup;

	public TextMeshProUGUI number;

	public Image numberBg;

	public Transform stateArea;

	private bool _stateAreaValid;

	private bool _hasCheckedStateArea;

	public CanvasGroup stateAreaCanvasGroup;

	private bool _stateAreaCanvasGroupValid;

	private bool _hasCheckedStateAreaCanvasGroup;

	[SerializeField]
	public HUDBaseItemView[] m_aryHudItem;

	[SerializeField]
	private GameObject go_InvincibleShow;

	private HUDHeadHpItemViewBse m_HpHeadView;

	private HUDStatusItemView m_StatusView;

	private HUDNameItemView m_NameView;

	private HUDLvItemView m_LvView;

	private bool _hpHeadViewValid;

	[SerializeField]
	private Transform m_headTransform;

	private bool _headTransformValid;

	private bool _hasCheckedHeadTransform;

	protected World OwnerWorld;

	public bool StateAreaValid
	{
		get
		{
			if (!_hasCheckedStateArea)
			{
				_stateAreaValid = stateArea != null;
				_hasCheckedStateArea = true;
			}
			return _stateAreaValid;
		}
	}

	public bool StateAreaCanvasGroupValid
	{
		get
		{
			if (!_hasCheckedStateAreaCanvasGroup)
			{
				_stateAreaCanvasGroupValid = stateAreaCanvasGroup != null;
				_hasCheckedStateAreaCanvasGroup = true;
			}
			return _stateAreaCanvasGroupValid;
		}
	}

	public bool HeadTransformValid
	{
		get
		{
			if (!_hasCheckedHeadTransform)
			{
				if (m_headTransform == null)
				{
					m_headTransform = HUDGroupItemView.GetHeadTransform(OwnerEntityActor);
				}
				_headTransformValid = m_headTransform != null;
				_hasCheckedHeadTransform = _headTransformValid;
			}
			return _headTransformValid;
		}
	}

	public Transform HeadTransform
	{
		get
		{
			if (HeadTransformValid)
			{
				return m_headTransform;
			}
			return null;
		}
	}

	public uint CacheOwnerEntityId { get; private set; }

	protected Entity OwnerEntity
	{
		get
		{
			if (OwnerWorld == null)
			{
				return null;
			}
			return OwnerWorld.GetEntity(CacheOwnerEntityId);
		}
	}

	protected EntityActor OwnerEntityActor
	{
		get
		{
			if (OwnerEntity == null)
			{
				return null;
			}
			return OwnerEntity.GetEntityActor<EntityActor>();
		}
	}

	public uint BindingPlayerEntityId { get; private set; }

	public void SetBindPlayerEntityId(uint entityId)
	{
		BindingPlayerEntityId = entityId;
	}

	public void OnCreate(uint roleEntityId)
	{
		OwnerWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		CacheOwnerEntityId = roleEntityId;
		HUDBaseItemView[] aryHudItem = m_aryHudItem;
		foreach (HUDBaseItemView hUDBaseItemView in aryHudItem)
		{
			hUDBaseItemView.OnCreate(roleEntityId);
			if (hUDBaseItemView.IsHudType(EHUDType.PlayerHp))
			{
				m_HpHeadView = hUDBaseItemView as HUDHeadHpItemViewBse;
				_hpHeadViewValid = m_HpHeadView != null;
				if (_hpHeadViewValid)
				{
					m_HpHeadView.DisplayTimeTotal = 0.5f;
				}
			}
			if (hUDBaseItemView.IsHudType(EHUDType.Shopping))
			{
				m_StatusView = hUDBaseItemView as HUDStatusItemView;
			}
			else if (hUDBaseItemView.IsHudType(EHUDType.Name))
			{
				m_NameView = hUDBaseItemView as HUDNameItemView;
			}
			else if (hUDBaseItemView.IsHudType(EHUDType.Lv))
			{
				m_LvView = hUDBaseItemView as HUDLvItemView;
			}
		}
		m_StatusView?.SetParentReferences(this, m_NameView);
		m_StatusView?.RefreshStatus();
		EntityActor ownerEntityActor = OwnerEntityActor;
		if (!(ownerEntityActor != null))
		{
			return;
		}
		RoleHudLogicSocket roleHudLogicSocket = ownerEntityActor.FindLogicSocket<RoleHudLogicSocket>();
		if ((object)roleHudLogicSocket != null && roleHudLogicSocket.BMeshLoadComplete)
		{
			m_headTransform = HUDGroupItemView.GetHeadTransform(ownerEntityActor);
			if (m_headTransform == null)
			{
				Debug.LogError($"[HUDPanel] HeadTransForm  Null {roleEntityId}");
			}
		}
	}

	public void Recycle()
	{
		HUDBaseItemView[] aryHudItem = m_aryHudItem;
		for (int i = 0; i < aryHudItem.Length; i++)
		{
			aryHudItem[i].Recycle();
		}
		uint cacheOwnerEntityId = (BindingPlayerEntityId = 0u);
		CacheOwnerEntityId = cacheOwnerEntityId;
		OwnerWorld = null;
		m_headTransform = null;
		_hpHeadViewValid = false;
		_hasCheckedHeadTransform = (_headTransformValid = false);
		m_LvView = null;
	}

	public void DoRefresh(float deltaTime)
	{
		HUDBaseItemView[] aryHudItem = m_aryHudItem;
		for (int i = 0; i < aryHudItem.Length; i++)
		{
			aryHudItem[i].DoRefresh(deltaTime);
		}
	}

	public float GetUIHeight()
	{
		if (HeadTransformValid)
		{
			return m_headTransform.position.y + OverrideUIHeight;
		}
		return 0f;
	}

	public void SetStateUIPanelState(bool state, float moveUpDistance, float moveLeftDistance)
	{
		stateArea.gameObject.SetActive(state);
		if (stateArea.gameObject.activeSelf)
		{
			if (stateAreaCanvasGroup.alpha > 0f && stateArea.gameObject.activeSelf)
			{
				numberArea.localPosition = new Vector3(0f - moveLeftDistance, moveUpDistance, 0f);
			}
			else
			{
				numberArea.localPosition = Vector3.zero;
			}
		}
	}

	public void SetNumberState(bool state)
	{
		numberArea.gameObject.SetActive(state);
	}

	public void SetStateAreaState(bool state)
	{
		stateAreaCanvasGroup.alpha = (state ? 1 : 0);
		HUDBaseItemView[] aryHudItem = m_aryHudItem;
		foreach (HUDBaseItemView hUDBaseItemView in aryHudItem)
		{
			if (hUDBaseItemView.IsHudType(EHUDType.HealEffect))
			{
				hUDBaseItemView.SetActive(state);
			}
		}
		m_StatusView?.RefreshStatus();
	}

	public void FreshActiveState()
	{
		if (StateAreaCanvasGroupValid && StateAreaValid)
		{
			_ = stateAreaCanvasGroup.alpha;
			if (_hpHeadViewValid)
			{
				bool parentActive = stateArea.gameObject.activeSelf && stateAreaCanvasGroup.alpha > 0f;
				m_HpHeadView.ParentActive = parentActive;
			}
		}
	}

	public void SetNumberIndexAndSprite(int index)
	{
		number.text = IntToStringCache.ToStringCached(index + 1);
		ColorUtility.TryParseHtmlString(UIUtils.s_ARY_UI_PLAYER_COLOR[index], out var _);
	}

	public void SetIsAlly(bool isAlly)
	{
		HUDBaseItemView[] aryHudItem = m_aryHudItem;
		foreach (HUDBaseItemView hUDBaseItemView in aryHudItem)
		{
			if (hUDBaseItemView.IsHudType(EHUDType.PlayerHp))
			{
				(hUDBaseItemView as HUDHeadPlayerHpItemView).SetIsAlly(isAlly);
			}
		}
	}

	public void SetHPColor(Color color)
	{
		HUDBaseItemView[] aryHudItem = m_aryHudItem;
		foreach (HUDBaseItemView hUDBaseItemView in aryHudItem)
		{
			if (hUDBaseItemView.IsHudType(EHUDType.Hp))
			{
				(hUDBaseItemView as HUDHeadHpItemView).SetHpColor(color);
			}
		}
	}

	public void FreshShoppingState()
	{
		Entity entity = OwnerWorld?.GetEntity(BindingPlayerEntityId);
		PlayerStoreComponent playerStoreComponent = ((entity != null) ? entity.GetComponent<PlayerStoreComponent>() : null);
		if (playerStoreComponent != null)
		{
			m_StatusView?.SetShoppingStatus(playerStoreComponent.isStoreOpen);
		}
	}

	public void RefreshInvincibleShow()
	{
		if (go_InvincibleShow != null)
		{
			go_InvincibleShow.SetActive(m_StatusView != null && m_StatusView.IsInvincible());
		}
	}

	public void SetNumberAreaVisibleByStatus(bool hasStatus)
	{
		if (!StateAreaCanvasGroupValid || !(stateAreaCanvasGroup.alpha > 0f) || !StateAreaValid || !stateArea.gameObject.activeSelf)
		{
			numberArea.gameObject.SetActive(value: true);
		}
		else
		{
			numberArea.gameObject.SetActive(!hasStatus);
		}
	}
}
