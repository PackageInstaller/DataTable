using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SkillHeadAnnounceUIController : UIControllerBase
{
	private Camera m_camera;

	private SceneActorBase m_battleSceneActor;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_commonUIState;

	[AutoBind("./MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_mainRoot;

	[AutoBind("./MainRoot/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_iconUIState;

	[AutoBind("./MainRoot/IconGroup/SkillIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_skillIcon;

	[AutoBind("./MainRoot/IconGroup/TalentIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_talentIcon;

	[AutoBind("./MainRoot/NewIconGroup/NewSkillIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_newIcon;

	[AutoBind("./MainRoot/IconGroup/SlotBig/SoulImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_divineWeaponIcon;

	[AutoBind("./MainRoot/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_name;

	[AutoBind("./MainRoot/DebugRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_debugRoot;

	[AutoBind("./MainRoot/DebugRoot/DebugText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_debugText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_debugRoot.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
		m_battleSceneActor = null;
	}

	public float Initialize(SceneActorBase _1, EAnnounceType _1, int _1, int _1)
	{
		BattleSceneActor battleSceneActor = _1 as BattleSceneActor;
		BattleSceneFacilitie battleSceneFacilitie = _1 as BattleSceneFacilitie;
		if (battleSceneActor == null && battleSceneFacilitie == null)
		{
			return 0f;
		}
		float result = 0f;
		m_camera = gameObject.GetComponentInParent<Camera>();
		m_battleSceneActor = _1;
		BattleActorChar battleActorChar = ((battleSceneActor == null) ? null : battleSceneActor.BattleActorInfo.BattleActor);
		switch (_1)
		{
		case EAnnounceType.Buff:
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
			string effectSkinSkillIcon = CommonUtility.GetEffectSkinSkillIcon(battleActorChar, configDataActorBufInfo.Icon);
			switch (configDataActorBufInfo.TriggerBehaviorType)
			{
			case TriggerBehaviorType.TriggerBehaviorType_Skill:
				m_skillIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(effectSkinSkillIcon);
				m_iconUIState.SetToUIStateExtra("Skill");
				break;
			case TriggerBehaviorType.TriggerBehaviorType_Talent:
				m_talentIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(effectSkinSkillIcon);
				m_iconUIState.SetToUIStateExtra("Talent");
				break;
			case TriggerBehaviorType.TriggerBehaviorType_Soul:
				m_skillIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(effectSkinSkillIcon);
				m_iconUIState.SetToUIStateExtra("Soul");
				break;
			case TriggerBehaviorType.TriggerBehaviorType_Trinket:
				m_skillIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(effectSkinSkillIcon);
				m_iconUIState.SetToUIStateExtra("Equip");
				break;
			case TriggerBehaviorType.TriggerBehaviorType_DivineWeapon:
				m_divineWeaponIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(effectSkinSkillIcon);
				m_iconUIState.SetToUIStateExtra("GodWeapon");
				break;
			default:
				m_skillIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(effectSkinSkillIcon);
				m_iconUIState.SetToUIStateExtra("Skill");
				break;
			}
			m_name.text = ConfigDataUtils._0024MGb(configDataActorBufInfo.NameDescStrKey);
			m_commonUIState.SetToUIStateExtra("Show");
			result = m_commonUIState.GetMaxTweenDurationByUIState("Show");
			break;
		}
		case EAnnounceType.Skill:
		{
			ConfigDataSkillInfo configDataSkillInfo3 = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
			m_name.text = ConfigDataUtils._0024MGb(configDataSkillInfo3.NameStrKey);
			m_skillIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(CommonUtility.GetEffectSkinSkillIcon(battleActorChar, configDataSkillInfo3.Icon));
			m_iconUIState.SetToUIStateExtra("Skill");
			m_commonUIState.SetToUIStateExtra("Show");
			result = m_commonUIState.GetMaxTweenDurationByUIState("Show");
			break;
		}
		case EAnnounceType.SkillChange:
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
			ConfigDataSkillInfo configDataSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
			string format2 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_SkillXActivated);
			m_name.text = string.Format(format2, ConfigDataUtils._0024MGb(configDataSkillInfo2.NameStrKey));
			m_skillIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(CommonUtility.GetEffectSkinSkillIcon(battleActorChar, configDataSkillInfo.Icon));
			m_newIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataSkillInfo2.Icon);
			m_iconUIState.SetToUIStateExtra("Skill");
			m_commonUIState.SetToUIStateExtra("Switch");
			result = m_commonUIState.GetMaxTweenDurationByUIState("Switch");
			break;
		}
		case EAnnounceType.PassiveSkillChange:
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_SkillXActivated);
			m_name.text = string.Format(format, ConfigDataUtils._0024MGb(configDataPassiveSkillInfo2.NameStrKey));
			m_skillIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(CommonUtility.GetEffectSkinSkillIcon(battleActorChar, configDataPassiveSkillInfo.Icon));
			m_newIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataPassiveSkillInfo2.Icon);
			m_iconUIState.SetToUIStateExtra("Skill");
			m_commonUIState.SetToUIStateExtra("Switch");
			result = m_commonUIState.GetMaxTweenDurationByUIState("Switch");
			break;
		}
		}
		ShowDebugText(_1, _1, _1);
		AudioPlayUtility.PlaySoundIndependently("Play_ui_combat_avatar_02");
		return result;
	}

	protected void LateUpdate()
	{
		if (!(m_camera == null) && !(m_battleSceneActor == null) && CheckIsInScreen(out var ))
		{
			m_mainRoot.SetActiveSafely(_1: true);
			.z = gameObject.GetComponentInParent<Canvas>().GetComponent<RectTransform>().anchoredPosition3D.z;
			gameObject.transform.position = m_camera.ViewportToWorldPoint();
		}
	}

	private bool CheckIsInScreen(out Vector3 _1)
	{
		Vector3 position = ((m_battleSceneActor is BattleSceneActor) ? ((BattleSceneActor)m_battleSceneActor).HudRoot : ((BattleSceneFacilitie)m_battleSceneActor).HudRoot).position + new Vector3(0f, 0.3f, 0f);
		_1 = MonoSingleton<BattleSceneCameraManager>.Instance.MainCamera.WorldToViewportPoint(position);
		return true;
	}

	private void ShowDebugText(EAnnounceType _1, int _1, int _1)
	{
	}

	private void ShowDebugText(string _1, params object[] _1)
	{
	}

	private void ShowDebugText(string _1)
	{
	}

	private void HideDebugText()
	{
	}
}
