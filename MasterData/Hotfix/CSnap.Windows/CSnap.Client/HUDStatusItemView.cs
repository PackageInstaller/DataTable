using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using UnityEngine.UI;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class HUDStatusItemView : HUDBaseItemView
{
	private struct CurStatusInfo
	{
		public int _currentDisplayStatus;

		public float _duration;

		public float _startTime;

		public float _currentTime;

		public int _monitorPassiveSkillId;

		public float _elapsedTime => Mathf.Clamp(_currentTime - _startTime, 0f, _duration);

		public void Reset()
		{
			_currentDisplayStatus = 0;
			_duration = 0f;
			_startTime = 0f;
			_currentTime = 0f;
			_monitorPassiveSkillId = 0;
		}
	}

	private uint m_OwnerPlayerEntityId;

	private HashSet<int> _activeStatuses = new HashSet<int>();

	private StatusEffectComponent.OnStatusEffectChange _onStatusChanged;

	private IHUDStatusParent _statusParent;

	private HUDNameItemView _nameItemView;

	public Image img_Icon;

	public UITextMeshPro txt_State;

	public GameObject go_Fill;

	public Image img_Fill;

	private StaticLayoutGroup layoutGroup;

	private bool _isNeedRefreshStatus;

	private CurStatusInfo _curStatusInfo;

	public override void OnCreate(uint ownerEntityId)
	{
		base.OnCreate(ownerEntityId);
		_curStatusInfo.Reset();
		SetActive(bValue: false);
		layoutGroup = gameObject.GetComponent<StaticLayoutGroup>();
		Entity entity = OwnerWorld.GetEntity(ownerEntityId);
		RoleAvatarInfoComponent roleAvatarInfoComponent = ((entity != null) ? entity.GetComponent<RoleAvatarInfoComponent>() : null);
		if (roleAvatarInfoComponent != null)
		{
			m_OwnerPlayerEntityId = roleAvatarInfoComponent.PlayerEntityId;
		}
		_onStatusChanged = OnStatusChanged;
		RegisterStatusListener();
		InitializeActiveStatuses();
		RefreshStatus();
	}

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.Shopping;
	}

	public void SetParentReferences(IHUDStatusParent parent, HUDNameItemView nameView)
	{
		_statusParent = parent;
		_nameItemView = nameView;
	}

	private void OnStatusChanged(StatusEffectChangeInfo info)
	{
		EStatusEffectType statusType = info.StatusType;
		if (statusType != EStatusEffectType.None)
		{
			if (info.ChangeType == EStatusEffectChangeType.Add)
			{
				_activeStatuses.Add((int)statusType);
			}
			else if (info.ChangeType == EStatusEffectChangeType.Remove)
			{
				_activeStatuses.Remove((int)statusType);
			}
			RefreshStatus();
		}
	}

	public void SetShoppingStatus(bool isOpen)
	{
		if (isOpen)
		{
			Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(OwnerEntity, OwnerWorld);
			if (!OwnerEntity.HasTag(35) || !WeaponStateUtil.GetWeaponIsRaiseGun(currentWeaponEntity))
			{
				_activeStatuses.Add(999);
			}
		}
		else
		{
			_activeStatuses.Remove(999);
		}
		RefreshStatus();
	}

	public bool IsInvincible()
	{
		return _activeStatuses.Contains(7);
	}

	private HpBarStatus GetHighestPriorityStatus()
	{
		int num = -1;
		HpBarStatus result = null;
		Tables tables = OwnerWorld?.GetService<IPbConfigService>(EServiceType.PbConfig)?.GetTables();
		if (tables == null)
		{
			return null;
		}
		foreach (int activeStatus in _activeStatuses)
		{
			HpBarStatus hpBarStatus = tables.TbHpBarStatus.Get(activeStatus);
			if (hpBarStatus != null && hpBarStatus.Priority > num)
			{
				num = hpBarStatus.Priority;
				result = hpBarStatus;
			}
		}
		return result;
	}

	public void RefreshStatus()
	{
		_isNeedRefreshStatus = true;
	}

	public void RefreshStatusImpl()
	{
		HpBarStatus highestPriorityStatus = GetHighestPriorityStatus();
		if (highestPriorityStatus != null)
		{
			_curStatusInfo._currentDisplayStatus = highestPriorityStatus.Id;
			if (txt_State != null)
			{
				txt_State.SetText((ulong)highestPriorityStatus.StatuName);
			}
			if (img_Icon != null)
			{
				UIUtils.SetImageAsync(highestPriorityStatus.Icon, img_Icon);
			}
			bool flag = _curStatusInfo._currentDisplayStatus < 21;
			go_Fill?.SetActive(flag);
			if (flag && img_Fill != null)
			{
				img_Fill.fillAmount = 1f;
			}
			SetActive(bValue: true);
			_nameItemView?.SetVisibleByStatus(hasStatus: true);
			_statusParent?.SetNumberAreaVisibleByStatus(hasStatus: true);
		}
		else
		{
			_curStatusInfo._currentDisplayStatus = 0;
			SetActive(bValue: false);
			_nameItemView?.SetVisibleByStatus(hasStatus: false);
			_statusParent?.SetNumberAreaVisibleByStatus(hasStatus: false);
		}
		RefreshTraceShowPassive();
		_statusParent?.RefreshInvincibleShow();
		if (layoutGroup != null)
		{
			layoutGroup.RefreshLayout();
		}
	}

	public override void DoRefresh(float deltaTime)
	{
		if (_isNeedRefreshStatus)
		{
			RefreshStatusImpl();
			_isNeedRefreshStatus = false;
		}
		if (bActive && _curStatusInfo._currentDisplayStatus != 0 && _curStatusInfo._currentDisplayStatus < 21 && !(img_Fill == null) && !(go_Fill == null) && go_Fill.activeSelf)
		{
			float value = 0f;
			_curStatusInfo._currentTime = Time.time;
			if (_curStatusInfo._duration > 0f)
			{
				float elapsedTime = _curStatusInfo._elapsedTime;
				value = (_curStatusInfo._duration - elapsedTime) / _curStatusInfo._duration;
			}
			value = Mathf.Clamp01(value);
			if (!BDUtils.ApproximatelyEqual(img_Fill.fillAmount, value))
			{
				img_Fill.fillAmount = value;
			}
		}
	}

	private void RefreshTraceShowPassive()
	{
		_curStatusInfo._currentTime = 0f;
		_curStatusInfo._duration = 0f;
		_curStatusInfo._startTime = 0f;
		if (bActive && _curStatusInfo._currentDisplayStatus != 0 && _curStatusInfo._currentDisplayStatus < 21 && !(img_Fill == null) && !(go_Fill == null) && go_Fill.activeSelf)
		{
			float num = 1f;
			GetLongestPassive(StatusEffectHandler.GetPropertyEnumByStatusType((EStatusEffectType)_curStatusInfo._currentDisplayStatus), out var PassiveSkillId, out var elapsedTime, out var duration);
			if (duration > 0f)
			{
				num = (duration - elapsedTime) / duration;
				_curStatusInfo._duration = duration;
				_curStatusInfo._startTime = Time.time - elapsedTime;
				_curStatusInfo._currentTime = Time.time;
				_curStatusInfo._monitorPassiveSkillId = PassiveSkillId;
			}
			else
			{
				_curStatusInfo._duration = 0f;
				num = 0f;
			}
			img_Fill.fillAmount = Mathf.Clamp01(num);
		}
	}

	private void GetLongestPassive(EPropertyEnum propertyEnum, out int PassiveSkillId, out float elapsedTime, out float duration)
	{
		PassiveSkillId = 0;
		elapsedTime = -1f;
		duration = -1f;
		float num = -1f;
		if (OwnerEntity == null)
		{
			return;
		}
		BuffComponent component = OwnerEntity.GetComponent<BuffComponent, Game>();
		PassiveSkillComponent component2 = OwnerEntity.GetComponent<PassiveSkillComponent, Game>();
		foreach (BuffBase buffInstance in component.AppendBuffData.buffInstanceList)
		{
			if (buffInstance.bIsActive && !buffInstance.bIsNeedRemove && buffInstance.ShowPassiveSkillID != 0 && buffInstance is PropertyChangeBuff propertyChangeBuff && propertyChangeBuff != null && propertyChangeBuff.GetModifyPropertyEnum() == propertyEnum && component2.PassiveSkillComp.AllSkillDic.TryGetValue(buffInstance.ShowPassiveSkillID, out PassiveSkillBase value) && value != null && value.IsRunning && value.PassiveLifeType != EPassiveLifeType.Always)
			{
				float passiveSkillElapsedTime = value.GetPassiveSkillElapsedTime();
				float passiveSkillExpectedTotalDuration = value.GetPassiveSkillExpectedTotalDuration();
				float num2 = passiveSkillExpectedTotalDuration - passiveSkillElapsedTime;
				if (num2 > num)
				{
					elapsedTime = passiveSkillElapsedTime;
					duration = passiveSkillExpectedTotalDuration;
					num = num2;
					PassiveSkillId = value.SkillID;
				}
			}
		}
	}

	private void OnPassiveSkillAdd(PassiveSkillAddMsgArgs args)
	{
		if (_curStatusInfo._monitorPassiveSkillId != 0 && args.PassiveSkillBase?.SkillID == _curStatusInfo._monitorPassiveSkillId)
		{
			RefreshStatus();
		}
	}

	private void RegisterStatusListener()
	{
		(OwnerEntity?.GetComponent<StatusEffectComponent, Game>())?.RegisterOnStatusChangeEvent(_onStatusChanged);
		if (OwnerWorld != null && OwnerEntity != null)
		{
			OwnerWorld.GetService<IMessageSystem>("MessageService").AddListenerCB<PassiveSkillAddMsgArgs>(9013u, OwnerEntity.ID, OnPassiveSkillAdd);
		}
	}

	private void UnregisterStatusListener()
	{
		_ = OwnerEntity?.ID;
		(OwnerEntity?.GetComponent<StatusEffectComponent, Game>())?.UnRegisterOnStatusChangeEvent(_onStatusChanged);
		if (OwnerWorld != null && OwnerEntity != null)
		{
			OwnerWorld.GetService<IMessageSystem>("MessageService").RemoveListenerCB<PassiveSkillAddMsgArgs>(9013u, OwnerEntity.ID, OnPassiveSkillAdd);
		}
	}

	private void InitializeActiveStatuses()
	{
		_activeStatuses.Clear();
		for (int i = 0; i < 21; i++)
		{
			EStatusEffectType eStatusEffectType = (EStatusEffectType)i;
			if (StatusEffectHandler.IsInStatusState(OwnerWorld, OwnerEntity.ID, eStatusEffectType))
			{
				_activeStatuses.Add((int)eStatusEffectType);
			}
		}
		Entity entity = OwnerWorld?.GetEntity(m_OwnerPlayerEntityId);
		PlayerStoreComponent playerStoreComponent = ((entity != null) ? entity.GetComponent<PlayerStoreComponent>() : null);
		if (playerStoreComponent != null && playerStoreComponent.isStoreOpen)
		{
			_activeStatuses.Add(999);
		}
	}

	public override void Recycle()
	{
		UnregisterStatusListener();
		_activeStatuses.Clear();
		_curStatusInfo.Reset();
		_statusParent = null;
		_nameItemView = null;
		base.Recycle();
	}

	public override void SetActive(bool bValue)
	{
		base.SetActive(bValue);
		if (!IsCanvasGroupValid)
		{
			gameObject.SetActive(bValue);
		}
	}
}
