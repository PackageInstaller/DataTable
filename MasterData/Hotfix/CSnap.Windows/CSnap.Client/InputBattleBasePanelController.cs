using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using Main.Client;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public abstract class InputBattleBasePanelController : BattleBasePanelController
{
	private bool IsFirstUpdate;

	protected float currentCdTime = 1f;

	protected float maxCdTime = 1f;

	protected int cacheScreenWidth;

	protected int cacheScreenHeight;

	protected float RefreshAreaTime;

	protected ScreenOrientation cacheScreenOrientation;

	private uint m_curRoleEntityId;

	[SerializeField]
	protected bool IsForbidden;

	protected abstract EPropertyEnum Property { get; }

	protected override void OnBattleDelayOpen()
	{
		base.OnBattleDelayOpen();
		IsFirstUpdate = true;
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 3)
		{
			IMessageSystem service = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IMessageSystem>("MessageService");
			service.AddListenerCB<FRefreshButtonCD>(9011u, OnRefreshButtonCD);
			service.AddListenerCB<uint, uint>(5001u, ChangeCharacterNotify);
			Signals.Get<CloseSetUpInputServiceArea>().AddListener(SignalSetUpInputServiceArea);
			Signals.Get<MobileInputDownSignal>().AddListener(OnMobileDownInputSignal);
			Signals.Get<MobileInputUpSignal>().AddListener(OnMobileUpInputSignal);
			Signals.Get<ReconnectBattleSignal>().AddListener(OnReconnectSuccess);
			InitElement();
			Refresh();
		}
	}

	protected virtual void InitElement()
	{
	}

	protected override void OnClose()
	{
		base.OnClose();
		IMessageSystem messageSystem = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IMessageSystem>("MessageService");
		if (messageSystem != null)
		{
			messageSystem.RemoveListenerCB<FRefreshButtonCD>(9011u, OnRefreshButtonCD);
			messageSystem.RemoveListenerCB<uint, uint>(5001u, ChangeCharacterNotify);
		}
		Signals.Get<CloseSetUpInputServiceArea>().RemoveListener(SignalSetUpInputServiceArea);
		Signals.Get<MobileInputDownSignal>().RemoveListener(OnMobileDownInputSignal);
		Signals.Get<MobileInputUpSignal>().RemoveListener(OnMobileUpInputSignal);
		Signals.Get<ReconnectBattleSignal>().RemoveListener(OnReconnectSuccess);
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			Entity entity = PawnUtil.LocalRoleEntity(world);
			if (entity != null)
			{
				m_curRoleEntityId = entity.ID;
			}
		}
		RefreshPropertyEvent(m_curRoleEntityId, bRegist: false);
	}

	protected virtual void OnReconnectSuccess(bool bValue)
	{
		Refresh();
	}

	protected override void OnBattleUpdate()
	{
		if (IsFirstUpdate)
		{
			SetUpInputServiceArea();
			SetUpUIRangeArea();
			IsFirstUpdate = false;
		}
		if (cacheScreenWidth != Screen.width || cacheScreenHeight != Screen.height || cacheScreenOrientation != Screen.orientation)
		{
			RefreshAreaTime = Time.time + 3f;
			cacheScreenWidth = Screen.width;
			cacheScreenHeight = Screen.height;
			cacheScreenOrientation = Screen.orientation;
		}
		if (Time.time < RefreshAreaTime)
		{
			SetUpInputServiceArea();
			SetUpUIRangeArea();
		}
		currentCdTime += Time.deltaTime;
		if (currentCdTime > maxCdTime)
		{
			currentCdTime = maxCdTime + 0.01f;
		}
	}

	public override void OnSettingChange()
	{
		SetUpInputServiceArea();
	}

	public override void ExistOperationCustom(bool save = false)
	{
		base.ExistOperationCustom(save);
		SetUpInputServiceArea();
	}

	public virtual void SignalSetUpInputServiceArea(string screenId, bool setEnable)
	{
		if (screenId == ScreenId)
		{
			SetUpInputServiceArea(setEnable);
		}
	}

	public virtual void SetUpInputServiceArea()
	{
	}

	public virtual void SetUpUIRangeArea(bool setEnable = true)
	{
	}

	protected virtual void OnMobileDownInputSignal(int iBtnIdx)
	{
	}

	protected virtual void OnMobileUpInputSignal(int iBtnIdx)
	{
	}

	public Vector2 GetScreenSize(RectTransform trans)
	{
		if (trans != null && trans.parent != null)
		{
			return trans.localScale * trans.rect.size * transform.parent.localScale * CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetScaleFactor();
		}
		return Vector2.zero;
	}

	public Vector2 GetScreenPos(RectTransform trans)
	{
		Vector2 result = Vector2.zero;
		if (trans != null)
		{
			Camera uICamera = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetUICamera();
			bool flag = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetCanvas().renderMode == RenderMode.ScreenSpaceCamera;
			result = (((bool)uICamera & flag) ? uICamera.WorldToScreenPoint(trans.position) : trans.position);
			result += (new Vector2(0.5f, 0.5f) - trans.pivot) * trans.sizeDelta;
		}
		return result;
	}

	public Vector3 GetWorldPosScreenPosWithMainCamera(Vector3 worldPos)
	{
		if ((object)Camera.main == null)
		{
			return Vector3.zero;
		}
		return Camera.main.WorldToScreenPoint(worldPos);
	}

	public void RefreshButtonCD(FRefreshButtonCD info)
	{
		OnRefreshButtonCD(info);
	}

	protected virtual void OnRefreshButtonCD(FRefreshButtonCD info)
	{
	}

	protected virtual void OnForbiddenChange(bool bForbidden)
	{
	}

	protected void OnPropertyValueChange(PropertyChangeInfo propertyChangeInfo)
	{
		float newValue = propertyChangeInfo.newValue;
		IsForbidden = newValue > 0f;
		OnForbiddenChange(IsForbidden);
	}

	private void RefreshPropertyEvent(uint roleEntityId, bool bRegist)
	{
		if (Property == EPropertyEnum.None)
		{
			return;
		}
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return;
		}
		PropertyComponent propertyComponent = world.GetEntity(roleEntityId)?.GetComponent<PropertyComponent, Game>();
		if (propertyComponent != null)
		{
			if (bRegist)
			{
				propertyComponent.RegisterOnValueChangeEvent(Property, OnPropertyValueChange);
				float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, roleEntityId, Property);
				OnPropertyValueChange(new PropertyChangeInfo
				{
					newValue = finalPropertyValue
				});
			}
			else
			{
				propertyComponent.UnRegisterOnValueChangeEvent(Property, OnPropertyValueChange);
			}
		}
	}

	protected virtual void ChangeCharacterNotify(uint oldEntityID, uint newEntityID)
	{
		m_curRoleEntityId = newEntityID;
		RefreshPropertyEvent(oldEntityID, bRegist: false);
		RefreshPropertyEvent(newEntityID, bRegist: true);
	}

	protected virtual void Refresh()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		SetUpInputServiceArea(setEnable: true);
		RefreshProperty();
	}

	protected void RefreshProperty()
	{
		if (Property != EPropertyEnum.None)
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			RefreshPropertyEvent(m_curRoleEntityId, bRegist: false);
			Entity entity = PawnUtil.LocalRoleEntity(world);
			if (entity != null)
			{
				m_curRoleEntityId = entity.ID;
				RefreshPropertyEvent(m_curRoleEntityId, bRegist: true);
			}
		}
	}
}
