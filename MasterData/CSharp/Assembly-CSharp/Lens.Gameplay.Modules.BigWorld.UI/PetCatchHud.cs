using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Tools.TimelineExtensions.PetCatch;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class PetCatchHud : PetCatchHudBase
{
	public enum HudState
	{
		None,
		Show,
		Hide,
		Open
	}

	public enum ESwitchState
	{
		None,
		Hide,
		Show
	}

	public enum EDisplayType
	{
		None,
		Normal,
		Rage,
		FierceMonster,
		StoryMonster,
		HighLevel,
		WeeklyLimit
	}

	private RectTransform m_rectTransform;

	private RectTransform m_parentTransform;

	private EntityHandle m_catchMaster;

	private Transform m_target;

	private Vector4 m_offset;

	public string anim_hud_open = "anim_hud_open";

	public string anim_hud_hide = "anim_hud_hide";

	public string anim_hud_show = "anim_hud_show";

	public Animation hudAnimation;

	public string greenbg1;

	public string greenbg2;

	public string yellowbg1;

	public string yellowbg2;

	public string redbg1;

	public string redbg2;

	public LImage bg1;

	public LImage bg2;

	public GameObject switchA;

	public GameObject switchB;

	public GameObject switchRoot;

	public GameObject effectGreen;

	public GameObject effectYellow;

	public GameObject effectRed;

	public GameObject kuangbao;

	public GameObject xiongshou;

	public GameObject juqing;

	public GameObject highLevel;

	public GameObject weeklyLimit;

	public GameObject special;

	public GameObject newObj;

	public GameObject newObjNor;

	public GameObject newObjReddot;

	public GameObject hudRoot;

	public Animation switchAnimation;

	public Animation newAnimation;

	public Animation specialAnimation;

	public string anim_switch_show = "anim_switch_show";

	public string anim_switch_hide = "anim_switch_hide";

	public string anim_switch_click = "anim_switch_click";

	public string anim_tag_kibo_new_show = "anim_tag_kibo_new_show";

	public string anim_tag_kibo_new_fade = "anim_tag_kibo_new_fade";

	public string anim_tag_kibo_new_hide = "anim_tag_kibo_new_hide";

	public string anim_tag_kibo_special_show = "anim_tag_kibo_special_show";

	public string anim_tag_kibo_special_fade = "anim_tag_kibo_special_fade";

	public string anim_tag_kibo_special_hide = "anim_tag_kibo_special_hide";

	private HudState m_state;

	private ESwitchState m_switchState = ESwitchState.Hide;

	private CanvasGroup m_CanvasGroup;

	private bool m_isNewTagNormal;

	private bool m_isSpecialTagNormal;

	private int m_monitorId;

	private int m_entityId;

	protected void RegisterEvents()
	{
		AzurWorld.PetCatchManagerMgr.RegisterPetCatchEventHandler(OnPetCatchEventHandler);
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshPetCatchHistoryInfos, OnPetCatchHistoryInfoUpdate);
		LuaShitManager.GetTable("L_PetStore")?.DoStoreListenCallFunc("refreshPetCatchFoodBuff", OnFoodInfoUpdate);
	}

	protected void UnRegisterEvents()
	{
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshPetCatchHistoryInfos, OnPetCatchHistoryInfoUpdate);
		AzurWorld.PetCatchManagerMgr.RemovePetCatchEventHandler(OnPetCatchEventHandler);
		LuaShitManager.GetTable("L_PetStore")?.DoStoreUnListenCallFunc("refreshPetCatchFoodBuff", OnFoodInfoUpdate);
	}

	private void Awake()
	{
		m_rectTransform = transform as RectTransform;
		m_parentTransform = transform.parent as RectTransform;
		m_CanvasGroup = transform.GetOrAddComponent<CanvasGroup>();
		if (newObj != null && newObj.activeSelf)
		{
			newAnimation.Play(anim_tag_kibo_new_hide);
		}
		if (special != null)
		{
			special.SetActive(value: true);
			specialAnimation.Play(anim_tag_kibo_special_hide);
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		Entity entity = EntityManager.ControllingEntity.entity;
		if (entity != null)
		{
			if (entity is HeroEntity)
			{
				m_catchMaster = EntityManager.ControllingEntity;
			}
			OnHudStateChange(HudState.Show);
			RegisterEvents();
			m_entityId = entity.data.entityId;
			m_monitorId = ElementMonitorManager.RegisterCheck(m_entityId, OnElementCheck, OnAddElement, OnRemoveElement, callOnce: true);
			switchRoot.SetActive(value: false);
			switchB?.SetActive(value: false);
			switchA?.SetActive(value: false);
		}
	}

	private bool OnElementCheck(ElementSnapshot ele)
	{
		return GetFortuneElementIds().Contains(ele.elementId);
	}

	private void OnAddElement(ElementSnapshot element)
	{
		SetInfoAndShowSuccess(m_monsterEntity);
	}

	private void OnRemoveElement(ElementSnapshot element)
	{
		SetInfoAndShowSuccess(m_monsterEntity);
	}

	private void OnHudStateChange(HudState hudState)
	{
		if (m_state != hudState)
		{
			m_state = hudState;
			if (m_state == HudState.Show)
			{
				hudAnimation.Play(anim_hud_show);
			}
			else if (m_state == HudState.Open)
			{
				hudAnimation.Play(anim_hud_open);
			}
			else if (m_state == HudState.Hide)
			{
				hudAnimation.Play(anim_hud_hide);
			}
		}
	}

	protected override void OnDisable()
	{
		UnRegisterEvents();
		if (m_monitorId != 0)
		{
			ElementMonitorManager.UnRegisterCheck(m_entityId, m_monitorId);
		}
		m_monitorId = 0;
		m_entityId = 0;
		base.OnDisable();
	}

	protected override void OnSelctMonster()
	{
		switchAnimation.Play(anim_switch_click);
		AzurWorld.PetCatchManagerMgr.SelectMonster(m_monsterEntity);
	}

	private void OnPetCatchEventHandler(EntityHandle entity, EPetCatchEventType catchEventType, EPetCatchTimelineEventType catchtTimelineEvent)
	{
		switch (catchEventType)
		{
		case EPetCatchEventType.Catch_SelectBallChange:
			SetInfoAndShowSuccess(m_monsterEntity);
			break;
		case EPetCatchEventType.Catch_TimelineEvent:
			if (catchtTimelineEvent == EPetCatchTimelineEventType.Timeline_CameraToTarget)
			{
				OnHide();
			}
			break;
		case EPetCatchEventType.Catch_EnterCatchSucc:
			OnChangeAD();
			break;
		case EPetCatchEventType.Catch_SelectChange:
			if (m_catchMaster.GetEntity<HeroEntity>().data.catchProperty.curCatchMonster != null)
			{
				OnChangeAD();
				break;
			}
			OnSwitchState(ESwitchState.Hide);
			SwitchToNormalNewTag(isNormal: false);
			break;
		}
	}

	private void OnPetCatchHistoryInfoUpdate(EPetStoreEvent eventId, VarList args)
	{
		if (m_monsterEntity != null)
		{
			SetInfoAndShowSuccess(m_monsterEntity);
		}
	}

	private void OnFoodInfoUpdate()
	{
		if (m_monsterEntity != null)
		{
			SetInfoAndShowSuccess(m_monsterEntity);
		}
	}

	public void OnSwitchState(ESwitchState switchState)
	{
		if (m_switchState != switchState)
		{
			m_switchState = switchState;
			switch (switchState)
			{
			case ESwitchState.Hide:
				switchAnimation.Play(anim_switch_hide);
				break;
			case ESwitchState.Show:
				switchAnimation.Play(anim_switch_show);
				break;
			}
		}
	}

	private void OnChangeAD()
	{
		int catchMonsterIndex = AzurWorld.PetCatchManagerMgr.GetCatchMonsterIndex(m_monsterEntity);
		if (AzurWorld.PetCatchManagerMgr.GetSelectMonsterList().Count > 1)
		{
			if (catchMonsterIndex == AzurWorld.PetCatchManagerMgr.GetLeftIndex())
			{
				OnSwitchState(ESwitchState.Show);
			}
			else if (catchMonsterIndex == AzurWorld.PetCatchManagerMgr.GetRightIndex())
			{
				OnSwitchState(ESwitchState.Show);
			}
			else
			{
				OnSwitchState(ESwitchState.Hide);
			}
			if (catchMonsterIndex == AzurWorld.PetCatchManagerMgr.GetCatchCurSelectIndex())
			{
				RefreshRectState(_isLast: true);
			}
			else
			{
				RefreshRectState(_isLast: false);
			}
		}
		else
		{
			m_rectTransform.SetAsLastSibling();
			switchRoot.SetActive(value: false);
			RefreshRectState(_isLast: true);
		}
	}

	private void RefreshRectState(bool _isLast)
	{
		if (m_CanvasGroup != null)
		{
			if (_isLast)
			{
				m_rectTransform.SetAsLastSibling();
				m_CanvasGroup.alpha = 1f;
				SwitchToNormalNewTag(isNormal: true);
			}
			else
			{
				m_rectTransform.SetAsFirstSibling();
				m_CanvasGroup.alpha = 0.4f;
				SwitchToNormalNewTag(isNormal: false);
			}
		}
	}

	protected override void OnShowSuccess(float successValue)
	{
		BattleConfigData data = BattleConfigManager.Data;
		effectRed?.SetActive(value: false);
		effectYellow?.SetActive(value: false);
		effectGreen?.SetActive(value: false);
		if (successValue < (float)data.catchYellowColor)
		{
			bg1.LoadSprite(redbg1);
			bg2.LoadSprite(redbg2);
			effectRed?.SetActive(value: true);
		}
		else if (successValue >= (float)data.catchYellowColor && successValue < (float)data.catchGreenColor)
		{
			bg1.LoadSprite(yellowbg1);
			bg2.LoadSprite(yellowbg2);
			effectYellow?.SetActive(value: true);
		}
		else if (successValue >= (float)data.catchGreenColor)
		{
			bg1.LoadSprite(greenbg1);
			bg2.LoadSprite(greenbg2);
			effectGreen?.SetActive(value: true);
		}
	}

	public void SetTargetMonster(EntityHandle _monsterEntity)
	{
		m_monsterEntity = _monsterEntity;
		m_target = null;
		m_isNewTagNormal = false;
		m_isSpecialTagNormal = false;
		if (newObj.activeSelf)
		{
			newAnimation.Play(anim_tag_kibo_new_hide);
		}
		if (special.activeSelf)
		{
			specialAnimation.Play(anim_tag_kibo_special_hide);
		}
		if (_monsterEntity == null || !_monsterEntity.IsValid())
		{
			return;
		}
		AliveEntity entity = _monsterEntity.GetEntity<MonsterEntity>();
		if (entity == null || entity.data == null)
		{
			return;
		}
		TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(IdUtility.GetUnitId(entity.data));
		float w = ((data.GetBloodBarPos().Count > 3) ? data.GetBloodBarPos().get_Item(3) : 0f);
		m_offset = new Vector4(data.GetBloodBarPos().get_Item(0), data.GetBloodBarPos().get_Item(1), data.GetBloodBarPos().get_Item(2), w);
		if (entity.transform != null)
		{
			Transform transform = entity.model.GetTransform(data.bloodBarNode);
			if (transform == null)
			{
				transform = entity.model.GetTransform("HitPoint");
				m_offset = Vector4.zero;
			}
			m_target = transform;
		}
		SetInfoAndShowSuccess(m_monsterEntity);
		CheckSpecialAndNewTag();
	}

	private void LateUpdate()
	{
		UpdateFollow();
	}

	private void OnHide()
	{
		OnHudStateChange(HudState.Hide);
	}

	private void UpdateFollow()
	{
		if (m_monsterEntity == null || !m_monsterEntity.IsValid() || m_rectTransform == null || m_parentTransform == null || m_target == null)
		{
			return;
		}
		Vector3 zero = Vector3.zero;
		zero.y = m_offset.y;
		Vector3 position = m_target.position + zero;
		MonsterEntity entity = m_monsterEntity.GetEntity<MonsterEntity>();
		if (AzurWorld.PetCatchManagerMgr.IsInScreen(m_monsterEntity))
		{
			Vector3 vector = CameraManager.mainCamera.WorldToScreenPoint(position);
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, vector, CameraManager.uiCamera, out var localPoint))
			{
				float num = global::Azur.Gameplay.UI.UIManager.recorder.canvasScaler.referenceResolution.y / 2f - (float)TDGameTable.QueryInt(ConstType.PET_CATCH_HUD_SHOW_RANGE, 110);
				localPoint.y = Mathf.Clamp(localPoint.y, 0f - num, num);
				m_rectTransform.anchoredPosition = localPoint;
				OnHudStateChange(HudState.Open);
			}
			OnHudStateChange(HudState.Open);
			if (entity == null)
			{
				SetChildActive(EDisplayType.Normal);
			}
			else if (!AzurWorld.PetCatchManagerMgr.HasMythicalBeastPetCatchCount(entity.data.CatchType))
			{
				SetChildActive(EDisplayType.WeeklyLimit);
			}
			else if (!entity.data.catchProperty.skillCatchCatch)
			{
				SetChildActive(EDisplayType.Rage);
			}
			else if (entity.data.CatchType != MonsterData.ECatchType.Normal)
			{
				switch (entity.data.CatchType)
				{
				case MonsterData.ECatchType.FierceMonster:
					SetChildActive(EDisplayType.FierceMonster);
					break;
				case MonsterData.ECatchType.StoryEnemy:
					SetChildActive(EDisplayType.StoryMonster);
					break;
				}
			}
			else if (!entity.data.catchProperty.CheckLevelCanCatch(entity.data.level))
			{
				SetChildActive(EDisplayType.HighLevel);
			}
			else
			{
				SetChildActive(EDisplayType.Normal);
			}
		}
		else
		{
			OnHide();
			SetChildActive(EDisplayType.None);
		}
	}

	private void SetChildActive(EDisplayType displayType)
	{
		bool flag = displayType == EDisplayType.Normal;
		bool flag2 = displayType == EDisplayType.Rage;
		bool flag3 = displayType == EDisplayType.FierceMonster;
		bool flag4 = displayType == EDisplayType.StoryMonster;
		bool flag5 = displayType == EDisplayType.HighLevel;
		bool flag6 = displayType == EDisplayType.WeeklyLimit;
		if (hudRoot.activeSelf != flag)
		{
			hudRoot.SetActive(flag);
		}
		if (kuangbao.activeSelf != flag2)
		{
			kuangbao.SetActive(flag2);
		}
		if (xiongshou.activeSelf != flag3)
		{
			xiongshou.SetActive(flag3);
		}
		if (juqing.activeSelf != flag4)
		{
			juqing.SetActive(flag4);
		}
		if (highLevel.activeSelf != flag5)
		{
			highLevel.SetActive(flag5);
		}
		if (weeklyLimit != null && weeklyLimit.activeSelf != flag6)
		{
			weeklyLimit.SetActive(flag6);
		}
	}

	private void CheckSpecialAndNewTag()
	{
		bool flag = m_monsterEntity.GetEntity<MonsterEntity>().data.SpecialTypeParam != EMonsterSpecialType.Normal;
		special.SetActive(flag);
		if (!flag)
		{
			if (m_isSpecialTagNormal)
			{
				specialAnimation.Play(anim_tag_kibo_special_fade);
			}
			CheckNewTag();
		}
		else
		{
			specialAnimation.Play(anim_tag_kibo_special_show);
			newObj.SetActive(value: false);
		}
		m_isSpecialTagNormal = flag;
	}

	private void CheckNewTag()
	{
		MonsterEntity entity = m_monsterEntity.GetEntity<MonsterEntity>();
		int basePetId = entity.data.config.GetBasePetId();
		if (basePetId != 0)
		{
			bool flag = entity.data.CatchType == MonsterData.ECatchType.Normal;
			bool flag2 = !LuaShitManager.L_CatalogStore.DoFunc<int, bool>("isGetPet", basePetId) & flag;
			newObj.SetActive(flag2);
			if (flag2)
			{
				int catchMonsterIndex = AzurWorld.PetCatchManagerMgr.GetCatchMonsterIndex(m_monsterEntity);
				if (AzurWorld.PetCatchManagerMgr.GetSelectMonsterList().Count > 1)
				{
					SwitchToNormalNewTag(catchMonsterIndex == AzurWorld.PetCatchManagerMgr.GetLeftIndex());
				}
				else
				{
					SwitchToNormalNewTag(isNormal: true);
				}
			}
		}
		else
		{
			newObj.SetActive(value: false);
		}
	}

	private void SwitchToNormalNewTag(bool isNormal)
	{
		newObjReddot.SetActive(!isNormal);
		if (isNormal)
		{
			newAnimation.Play(anim_tag_kibo_new_show);
		}
		else if (m_isNewTagNormal)
		{
			newAnimation.Play(anim_tag_kibo_new_fade);
		}
		m_isNewTagNormal = isNormal;
	}
}
