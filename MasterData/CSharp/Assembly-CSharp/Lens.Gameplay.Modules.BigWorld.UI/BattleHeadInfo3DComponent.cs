using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class BattleHeadInfo3DComponent : UIBehaviour, IHeadInfoComponent, IHeadAsset
{
	public CommonBarComponent3D[] childComponents;

	public GameObject specialRoot;

	public CatchRejectView catchRejectView;

	public GameObject progressRoot;

	public Image progressFillImage;

	public TextMeshProUGUI numMinText;

	public TextMeshProUGUI numMaxText;

	public Vector3 scale = new Vector3(0.01f, 0.01f, 1f);

	public Transform rootPoint;

	public float MaxDistance = 100f;

	public float MinDistance = 3f;

	public float m_deadTime;

	public Animation shieldAnim;

	public string shieldToHpAnim = "anim_battle_hud_shield2hp";

	public string hpToShield = "anim_battle_hud_hp2shield";

	public CanvasGroup canvasGroup;

	private Vector3 scaleOnDistance = Vector3.one;

	private AliveEntity m_aliveEntity;

	private Vector4 m_offset;

	private Transform bindTransform;

	private bool m_isHide;

	private bool m_MainScreenSpecialHudVisible = true;

	private const bool EnableCatalogProgress = false;

	private bool m_rejectWasShowing;

	public InstantiateHandle instantiateHandle { get; set; }

	public void SetEntity(EntityHandle aliveEntity)
	{
		m_aliveEntity = aliveEntity.entity as AliveEntity;
		m_MainScreenSpecialHudVisible = true;
		if (m_aliveEntity is MonsterEntity monsterEntity && monsterEntity.data.SpecialTypeParam != EMonsterSpecialType.Normal && AzurWorld.SpecialMonsterHudManager != null && AzurWorld.SpecialMonsterHudManager.TryGetMainScreenHudVisible(monsterEntity.data.worldMapId, out var visible))
		{
			m_MainScreenSpecialHudVisible = visible;
		}
		m_aliveEntity.handler.aliveStateChangeHandler.Add(AliveStateChangeHandler);
		if (childComponents != null)
		{
			for (int i = 0; i < childComponents.Length; i++)
			{
				if (!(childComponents[i] == null))
				{
					childComponents[i].SetEntity(aliveEntity);
				}
			}
		}
		RefreshSpecialRoot();
		RefreshProgressRoot();
	}

	public void NotifyOtherComponentEvent(EBattleHeadInfoEventType type)
	{
		if (childComponents != null)
		{
			for (int i = 0; i < childComponents.Length; i++)
			{
				childComponents[i].OnReceiveOtherComponentEvent(type);
			}
		}
		OnReceiveOtherComponentEvent(type);
	}

	public void OnReceiveOtherComponentEvent(EBattleHeadInfoEventType type)
	{
		switch (type)
		{
		case EBattleHeadInfoEventType.ShieldToHp:
			shieldAnim?.Play(shieldToHpAnim);
			break;
		case EBattleHeadInfoEventType.HpToShield:
			shieldAnim?.Play(hpToShield);
			break;
		}
	}

	public void Init(IHeadInfoComponent parent)
	{
		SetComponentProperty();
		if (childComponents == null)
		{
			return;
		}
		for (int i = 0; i < childComponents.Length; i++)
		{
			if (!(childComponents[i] == null))
			{
				childComponents[i].Init(this);
			}
		}
	}

	protected void SetComponentProperty()
	{
		SetOffset();
		rootPoint.localScale = scale;
		if (m_aliveEntity.data.entityType != EEntityType.Item)
		{
			TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(IdUtility.GetUnitId(m_aliveEntity.data));
			if (m_aliveEntity.transform != null)
			{
				Transform transform = m_aliveEntity.model.GetTransform(data.bloodBarNode);
				bindTransform = ((transform != null) ? transform : m_aliveEntity.transform.GetRawTransform());
			}
		}
	}

	protected void SetOffset()
	{
		if (m_aliveEntity.data.entityType == EEntityType.Item)
		{
			m_offset = (m_aliveEntity.data as ItemData).summonProperty.itemHpBarOffset;
			return;
		}
		TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(IdUtility.GetUnitId(m_aliveEntity.data));
		float w = ((data.GetBloodBarPos().Count > 3) ? data.GetBloodBarPos().get_Item(3) : 0f);
		Vector4 offset = new Vector4(data.GetBloodBarPos().get_Item(0), data.GetBloodBarPos().get_Item(1), data.GetBloodBarPos().get_Item(2), w);
		m_offset = offset;
	}

	public void Release()
	{
		if (childComponents != null)
		{
			for (int i = 0; i < childComponents.Length; i++)
			{
				childComponents[i]?.Release();
			}
		}
		m_aliveEntity?.handler?.aliveStateChangeHandler.Remove(AliveStateChangeHandler);
		m_aliveEntity = null;
		bindTransform = null;
		m_deadTime = 0f;
		m_isHide = false;
		m_MainScreenSpecialHudVisible = true;
		PlaySpecialAnimation(visible: false);
		if (progressRoot != null)
		{
			progressRoot.SetActive(value: false);
		}
	}

	private void RefreshSpecialRoot()
	{
		if (!(specialRoot == null))
		{
			bool flag = false;
			if (m_aliveEntity is MonsterEntity monsterEntity)
			{
				flag = monsterEntity.data.SpecialTypeParam != EMonsterSpecialType.Normal;
			}
			PlaySpecialAnimation(flag && m_MainScreenSpecialHudVisible);
		}
	}

	public void SetMainScreenSpecialHudVisible(bool visible)
	{
		if (m_MainScreenSpecialHudVisible != visible)
		{
			m_MainScreenSpecialHudVisible = visible;
			RefreshSpecialRoot();
		}
	}

	private void PlaySpecialAnimation(bool visible)
	{
		if (specialRoot == null)
		{
			return;
		}
		if (!visible)
		{
			specialRoot.SetActive(value: false);
			return;
		}
		specialRoot.SetActive(value: true);
		Animation[] componentsInChildren = specialRoot.GetComponentsInChildren<Animation>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].get_Item("anim_tag_kibo_special_show") != null)
			{
				componentsInChildren[i].get_Item("anim_tag_kibo_special_show").wrapMode = WrapMode.ClampForever;
				componentsInChildren[i].Play("anim_tag_kibo_special_show");
				break;
			}
		}
	}

	private void RefreshProgressRoot()
	{
		bool flag = false;
		float fillAmount = 0f;
		int num = 0;
		int num2 = 0;
		if (progressRoot != null)
		{
			progressRoot.SetActive(flag);
		}
		if (flag)
		{
			if (progressFillImage != null)
			{
				progressFillImage.fillAmount = fillAmount;
			}
			if (numMinText != null)
			{
				numMinText.text = num.ToString();
			}
			if (numMaxText != null)
			{
				numMaxText.text = $"/{num2}";
			}
		}
	}

	private void AliveStateChangeHandler(EEntityAliveState obj)
	{
		if (obj == EEntityAliveState.Dying)
		{
			m_deadTime = TimeManager.globalDeltaTime;
		}
	}

	public void MonoUpdate()
	{
		if (m_aliveEntity == null || !m_aliveEntity.IsValid())
		{
			return;
		}
		m_isHide = IsHide();
		if (m_isHide)
		{
			return;
		}
		if (childComponents != null)
		{
			for (int i = 0; i < childComponents.Length; i++)
			{
				if (!(childComponents[i] == null))
				{
					childComponents[i].MonoUpdate();
				}
			}
		}
		RefreshRejectRoot();
	}

	private void RefreshRejectRoot()
	{
		if (catchRejectView == null)
		{
			return;
		}
		MonsterData monsterData = (m_aliveEntity as MonsterEntity)?.data;
		PetCatchManager.ECatchRejectReason reason = PetCatchManager.ECatchRejectReason.None;
		bool flag = monsterData != null && PetCatchManager.TryGetAimedRejectReason(monsterData, out reason);
		if (flag)
		{
			catchRejectView.SetReason(reason, monsterData);
			if (!m_rejectWasShowing)
			{
				PlaySpecialAnimation(visible: false);
			}
		}
		else if (m_rejectWasShowing)
		{
			catchRejectView.Hide();
			RefreshSpecialRoot();
		}
		m_rejectWasShowing = flag;
	}

	private bool IsHide()
	{
		if (m_aliveEntity == null || !m_aliveEntity.IsValid() || m_aliveEntity.data == null || m_aliveEntity.data.controlProperty == null)
		{
			return false;
		}
		AliveData data = m_aliveEntity.data;
		bool flag = !data.controlProperty.show;
		float num = data.aliveProperty.hp / data.aliveProperty.maxHp;
		if (data.aliveState != EEntityAliveState.Alive)
		{
			num = 0f;
		}
		Vector3 heroPos = GetHeroPos();
		Vector3 bindPos = GetBindPos();
		if (!(EntityManager.ControllingHeroEntity?.entity is AliveEntity aliveEntity) || !aliveEntity.IsValid())
		{
			return false;
		}
		if (aliveEntity is HeroEntity heroEntity && heroEntity.data.catchProperty.heroCatchState != HeroCatchState.None)
		{
			flag = true;
		}
		float num2 = Vector3.Distance(heroPos, bindPos);
		float num3 = BattleConfigManager.Data.hpBarMaxDisplayDistance;
		if (data.entityType == EEntityType.KiBo || data.entityType == EEntityType.KiBoMonster || data.entityType == EEntityType.DefenseTower || data.entityType == EEntityType.BaseTower)
		{
			num3 = BattleConfigManager.Data.hpBarMaxDisplayDistanceKiBoVersus;
		}
		bool flag2 = num2 > num3 && TimeManager.globalTime - data.damageRecordProperty.latestDamagedTime >= BattleConfigManager.Data.hpBarHurtDisplayTime;
		if (m_aliveEntity.data is PetData { fluentBehaviorType: EFluentBehaviorType.SwitchExit })
		{
			flag = true;
		}
		flag = (flag || (num <= 0f && IsDeadWaitTimeFinish())) | flag2;
		if (flag && transform?.position != FloatingBarManager.hidePos)
		{
			transform.position = FloatingBarManager.hidePos;
		}
		return flag;
	}

	private void UpdateTransform()
	{
		Vector3 bindPos = GetBindPos();
		Quaternion bindRot = GetBindRot();
		Vector3 zero = Vector3.zero;
		zero.y = m_offset.y;
		if (KiboDuelAPI.IsInKiBoArena())
		{
			zero.y += BattleConfigManager.Data.arenaHpBarOffset;
		}
		Vector4 offset = m_offset;
		offset.y = 0f;
		bindPos = bindPos + zero + bindRot * offset;
		transform.position = (m_isHide ? FloatingBarManager.hidePos : bindPos);
		Camera mainCamera = CameraManager.mainCamera;
		transform.forward = CameraManager.mainCamera.transform.forward;
		float num = Vector3.Distance(mainCamera.transform.position, transform.position);
		float num2;
		if (num < MinDistance)
		{
			num2 = num / MinDistance;
		}
		else
		{
			num2 = ((num > MaxDistance) ? (num / MaxDistance) : 1f);
		}
		scaleOnDistance.Set(num2, num2, num2);
		transform.localScale = scaleOnDistance;
	}

	private void LateUpdate()
	{
		if (m_aliveEntity != null)
		{
			UpdateTransform();
			RefreshStealthFade();
		}
	}

	public bool IsDeadWaitTimeFinish()
	{
		return TimeManager.globalTime - m_deadTime > BattleConfigManager.Data.deadHpBarRemoveTime;
	}

	protected Vector3 GetHeroPos()
	{
		_ = Vector3.zero;
		if (!(EntityManager.ControllingHeroEntity?.entity is AliveEntity aliveEntity) || !aliveEntity.IsValid())
		{
			return Vector3.zero;
		}
		if (!aliveEntity.data.transform.GetRawTransform())
		{
			return Vector3.zero;
		}
		return aliveEntity.data.transform.worldPosition;
	}

	protected Vector3 GetBindPos()
	{
		Vector3 result = Vector3.zero;
		if (bindTransform != null)
		{
			result = bindTransform.position;
		}
		else if (m_aliveEntity != null && m_aliveEntity.data != null && m_aliveEntity.data.transform.IsTransformValid())
		{
			result = m_aliveEntity.data.transform.worldPosition;
		}
		return result;
	}

	protected Quaternion GetBindRot()
	{
		Quaternion result = Quaternion.identity;
		if (m_aliveEntity.transform != null)
		{
			result = m_aliveEntity.transform.rotation;
		}
		return result;
	}

	protected void RefreshStealthFade()
	{
		if ((bool)canvasGroup && m_aliveEntity?.data?.controlProperty != null)
		{
			float stealthFade = m_aliveEntity.data.controlProperty.stealthFade;
			if (stealthFade >= 0f)
			{
				canvasGroup.alpha = stealthFade;
			}
			else
			{
				canvasGroup.alpha = 1f;
			}
		}
	}
}
