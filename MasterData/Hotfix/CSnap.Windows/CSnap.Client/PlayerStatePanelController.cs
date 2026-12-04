using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using Main.Client;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class PlayerStatePanelController : LobbyBasePanelController
{
	[SerializeField]
	private HUDBaseItemView[] m_aryHUDItemView;

	private MonoPlayerStatePanelController monoData;

	private uint m_localPlayerEntityId;

	private World _attachWorld;

	private HudState _hudState = HudState.ShowMiniMap | HudState.PlayerDead | HudState.GameResultHideUI;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3)
		{
			return;
		}
		_attachWorld = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = PawnUtil.LocalRoleEntity(_attachWorld);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IMessageSystem>("MessageService").AddListenerCB<uint, uint>(5001u, OnCharacterChangeNotify);
		if (entity != null)
		{
			m_localPlayerEntityId = entity.ID;
			entity.GetComponent<PropertyComponent, Game>().RegisterOnValueChangeEvent(EPropertyEnum.Health, OnCharacterHealthChange);
			entity.GetComponent<PropertyComponent, Game>().RegisterOnValueChangeEvent(EPropertyEnum.Armor, OnCharacterArmorChange);
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(_attachWorld, m_localPlayerEntityId, EPropertyEnum.MaxArmor);
			monoData.animationArmor.gameObject.SetActive(finalPropertyValue > 0f);
		}
		int i = 0;
		for (int num = m_aryHUDItemView.Length; i < num; i++)
		{
			HUDBaseItemView hUDBaseItemView = m_aryHUDItemView[i];
			if (entity == null)
			{
				hUDBaseItemView.SetActive(bValue: false);
				continue;
			}
			hUDBaseItemView.SetActive(bValue: true);
			hUDBaseItemView.OnCreate(m_localPlayerEntityId);
		}
		monoData.sliderHpDelay.SetValueWithoutNotify(0f);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 3)
		{
			Entity entity = PawnUtil.LocalRoleEntity(_attachWorld);
			if (entity != null)
			{
				entity.GetComponent<PropertyComponent, Game>().UnRegisterOnValueChangeEvent(EPropertyEnum.Health, OnCharacterHealthChange);
				entity.GetComponent<PropertyComponent, Game>().UnRegisterOnValueChangeEvent(EPropertyEnum.Armor, OnCharacterArmorChange);
			}
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IMessageSystem>("MessageService").RemoveListenerCB<uint, uint>(5001u, OnCharacterChangeNotify);
			int i = 0;
			for (int num = m_aryHUDItemView.Length; i < num; i++)
			{
				m_aryHUDItemView[i].Recycle();
			}
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (_attachWorld != null && m_localPlayerEntityId != 0)
		{
			RefreshUI(m_localPlayerEntityId);
		}
		float deltaTime = Time.deltaTime;
		int i = 0;
		for (int num = m_aryHUDItemView.Length; i < num; i++)
		{
			HUDBaseItemView hUDBaseItemView = m_aryHUDItemView[i];
			hUDBaseItemView.DoRefresh(deltaTime);
			if (hUDBaseItemView.IsHudType(EHUDType.Buff))
			{
				HUDBuffItemView obj = hUDBaseItemView as HUDBuffItemView;
				obj.SetAlpha((obj.BuffMap.Count > 0) ? 1 : 0);
			}
		}
	}

	private void OnCharacterHealthChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		RefreshUI(m_localPlayerEntityId);
		if (!(oldValue <= 0f) && !(newValue >= oldValue))
		{
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(_attachWorld, m_localPlayerEntityId, EPropertyEnum.MaxHealth);
			monoData.sliderHpDelay.SetValueWithoutNotify((finalPropertyValue == 0f) ? 1f : Mathf.Clamp01(oldValue / finalPropertyValue));
			monoData.animationHeadhp.Play();
		}
	}

	private void OnCharacterArmorChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		RefreshUI(m_localPlayerEntityId);
		if (!(oldValue <= 0f) && !(newValue >= oldValue))
		{
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(_attachWorld, m_localPlayerEntityId, EPropertyEnum.MaxArmor);
			monoData.sliderArmorDelay.SetValueWithoutNotify((finalPropertyValue == 0f) ? 1f : Mathf.Clamp01(oldValue / finalPropertyValue));
			monoData.animationArmor.Play();
		}
	}

	private void OnCharacterChangeNotify(uint oldEntityID, uint newEntityID)
	{
		Entity entity = _attachWorld.GetEntity(m_localPlayerEntityId);
		if (entity != null)
		{
			entity.GetComponent<PropertyComponent, Game>().UnRegisterOnValueChangeEvent(EPropertyEnum.Health, OnCharacterHealthChange);
			entity.GetComponent<PropertyComponent, Game>().UnRegisterOnValueChangeEvent(EPropertyEnum.Armor, OnCharacterArmorChange);
		}
		Entity entity2 = _attachWorld.GetEntity(newEntityID);
		m_localPlayerEntityId = newEntityID;
		RefreshUI(newEntityID);
		entity2.GetComponent<PropertyComponent, Game>().RegisterOnValueChangeEvent(EPropertyEnum.Health, OnCharacterHealthChange);
		entity2.GetComponent<PropertyComponent, Game>().RegisterOnValueChangeEvent(EPropertyEnum.Armor, OnCharacterArmorChange);
		int i = 0;
		for (int num = m_aryHUDItemView.Length; i < num; i++)
		{
			HUDBaseItemView obj = m_aryHUDItemView[i];
			obj.SetActive(bValue: true);
			obj.Recycle();
			obj.OnCreate(newEntityID);
		}
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(_attachWorld, m_localPlayerEntityId, EPropertyEnum.MaxArmor);
		monoData.animationArmor.gameObject.SetActive(finalPropertyValue > 0f);
	}

	private void RefreshUI(uint entityID)
	{
		if (CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(entityID) != null)
		{
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(_attachWorld, m_localPlayerEntityId, EPropertyEnum.MaxArmor);
			float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(_attachWorld, m_localPlayerEntityId, EPropertyEnum.Armor);
			float finalPropertyValue3 = GamePlayStaticUtils.GetFinalPropertyValue(_attachWorld, m_localPlayerEntityId, EPropertyEnum.MaxHealth);
			float finalPropertyValue4 = GamePlayStaticUtils.GetFinalPropertyValue(_attachWorld, m_localPlayerEntityId, EPropertyEnum.Health);
			monoData.sliderArmorTrue.SetValueWithoutNotify((finalPropertyValue == 0f) ? 1f : Mathf.Clamp01(finalPropertyValue2 / finalPropertyValue));
			monoData.sliderHpTrue.SetValueWithoutNotify((finalPropertyValue3 == 0f) ? 1f : Mathf.Clamp01(finalPropertyValue4 / finalPropertyValue3));
		}
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoPlayerStatePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
