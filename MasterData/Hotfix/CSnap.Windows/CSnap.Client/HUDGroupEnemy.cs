#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class HUDGroupEnemy : HUDGroupItemView, IHUDStatusParent
{
	[Header("请勿修改名称或者挪动层级")]
	public Transform numberArea;

	public CanvasGroup numberAreaCanvasGroup;

	public TextMeshProUGUI number;

	public Image numberBg;

	public Transform stateArea;

	public CanvasGroup stateAreaCanvasGroup;

	[SerializeField]
	private GameObject go_InvincibleShow;

	private HUDStatusItemView m_StatusView;

	private HUDNameItemView m_NameView;

	[SerializeField]
	private Transform m_headTransform;

	private bool _headTransformValid;

	private bool _hasCheckedHeadTransform;

	public HUDRevengeIndicatorItemView RevengeIndicatorItemView;

	private uint playerEntityId;

	public override bool CullingGroupVisible
	{
		get
		{
			return _cullingGroupVisible;
		}
		set
		{
			_cullingGroupVisible = value;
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
				_hasCheckedHeadTransform = true;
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

	public uint bindingPlayerEntityId { get; private set; }

	public uint bindingRoleEntityId { get; private set; }

	protected override void OnTakenDamage(ApplyDamageInfo damageInfo)
	{
	}

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.EnemyPlayer;
	}

	public override void OnCreate(uint ownerEntityId)
	{
		base.OnCreate(ownerEntityId);
		Log.Publish($"[HUDPanel] HUDGroupEnemy OnCreate OwnerEntityId:{ownerEntityId}");
		bindingRoleEntityId = ownerEntityId;
		EntityActor ownerEntityActor = OwnerEntityActor;
		if (ownerEntityActor != null)
		{
			RoleHudLogicSocket roleHudLogicSocket = ownerEntityActor.FindLogicSocket<RoleHudLogicSocket>();
			if ((object)roleHudLogicSocket != null && roleHudLogicSocket.BMeshLoadComplete)
			{
				m_headTransform = HUDGroupItemView.GetHeadTransform(ownerEntityActor);
				if (m_headTransform == null)
				{
					Debug.LogError($"[HUDPanel] HeadTransForm  Null {ownerEntityId}");
				}
			}
		}
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.MaxArmor);
		int i = 0;
		for (int num = aryHudItemView.Length; i < num; i++)
		{
			HUDBaseItemView hUDBaseItemView = aryHudItemView[i];
			if (hUDBaseItemView.IsHudType(EHUDType.Armor) && finalPropertyValue <= 0f)
			{
				hUDBaseItemView.SetActive(bValue: false);
			}
			else if (hUDBaseItemView.IsHudType(EHUDType.Shopping))
			{
				m_StatusView = hUDBaseItemView as HUDStatusItemView;
			}
			else if (hUDBaseItemView.IsHudType(EHUDType.Name))
			{
				m_NameView = hUDBaseItemView as HUDNameItemView;
			}
			else
			{
				hUDBaseItemView.SetActive(bValue: true);
			}
		}
		m_StatusView?.SetParentReferences(this, m_NameView);
		m_StatusView?.RefreshStatus();
		ForceDisplay = PawnUtil.IsRevengeTarget(MonoSingleton<UIViewManager>.Instance.GetWorld(), ownerEntityId, out playerEntityId);
		if (ForceDisplay)
		{
			RevengeIndicatorItemView?.ShowAIHud(ownerEntityId);
		}
	}

	public override void Recycle()
	{
		m_headTransform = null;
		playerEntityId = 0u;
		ForceDisplay = false;
		SpecialDisplay = false;
		m_NameView = null;
		base.Recycle();
	}

	public override void AddListeners()
	{
		base.AddListeners();
		Signals.Get<DisplayRevengeIndicator>().AddListener(OnDisplayRevengeIndicatorEvent);
		Signals.Get<HideRevengeIndicator>().AddListener(OnHideRevengeIndicatorEvent);
	}

	public override void RemoveListeners()
	{
		base.RemoveListeners();
		Signals.Get<HideRevengeIndicator>().RemoveListener(OnHideRevengeIndicatorEvent);
		Signals.Get<DisplayRevengeIndicator>().RemoveListener(OnDisplayRevengeIndicatorEvent);
	}

	protected override float GetUIHeight()
	{
		if (HeadTransform != null)
		{
			return m_headTransform.position.y + OverrideUIHeight;
		}
		return base.GetUIHeight();
	}

	protected override void RefreshHUDState(float deltaTime)
	{
	}

	public override void OnAimed()
	{
	}

	public void SetBindPlayerEntityId(uint entityId)
	{
		bindingPlayerEntityId = entityId;
	}

	public void SetStateUIPanelState(bool state, float moveUpDistance)
	{
		stateArea.gameObject.SetActive(state);
		if (stateArea.gameObject.activeSelf)
		{
			numberArea.localPosition = new Vector3(0f, moveUpDistance, 0f);
		}
		else
		{
			numberArea.localPosition = new Vector3(0f, 0f, 0f);
		}
	}

	public void SetStateAreaState(bool state)
	{
		stateAreaCanvasGroup.alpha = (state ? 1 : 0);
		m_StatusView?.RefreshStatus();
	}

	public void SetNumberIndexAndSprite(int index)
	{
		number.text = IntToStringCache.ToStringCached(index + 1);
		Color color = UIUtils.StringToColor(UIUtils.s_ARY_UI_PLAYER_COLOR[index]);
		numberBg.color = color;
	}

	public void OnDisplayRevengeIndicatorEvent(FAIHudInfo info)
	{
		ShowAIHud(info.OwnerEntityId);
	}

	public void OnHideRevengeIndicatorEvent(FAIHudInfo info)
	{
		HideAIHud(info.OwnerEntityId);
	}

	public void ShowAIHud(uint matchEntityId)
	{
		ForceDisplay = playerEntityId == matchEntityId;
		if (ForceDisplay)
		{
			RevengeIndicatorItemView?.ShowAIHud(CacheOwnerEntityId);
		}
	}

	public void HideAIHud(uint matchEntityId)
	{
		if (playerEntityId == matchEntityId)
		{
			RevengeIndicatorItemView?.HideAIHud(CacheOwnerEntityId);
			ForceDisplay = false;
		}
	}

	public void FreshShoppingState()
	{
		Entity entity = OwnerWorld?.GetEntity(bindingPlayerEntityId);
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
		if (!(stateAreaCanvasGroup != null) || !(stateAreaCanvasGroup.alpha > 0f) || !(stateArea != null) || !stateArea.gameObject.activeSelf)
		{
			numberArea.gameObject.SetActive(value: true);
		}
		else
		{
			numberArea.gameObject.SetActive(!hasStatus);
		}
	}
}
