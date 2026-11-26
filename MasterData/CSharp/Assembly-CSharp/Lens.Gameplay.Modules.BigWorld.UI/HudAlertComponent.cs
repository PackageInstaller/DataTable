using AK.Wwise;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur.WorldHud;
using TMPro;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudAlertComponent : HudSubBaseComponent
{
	public static bool IsShowAlertValue;

	public GameObject monsterRoot;

	public GameObject npcRoot;

	public GameObject emojiRoot;

	public CanvasGroup emojiCanvasGroup;

	public GameObject effectRoot;

	public LUIStateController alertStateController;

	public TextMeshProUGUI alertValueText;

	private float m_curAlertValue;

	private float m_LastAlertValue = -1f;

	private AliveHandler m_AliveHandler;

	private bool? m_EntityVisible;

	private EAlertType m_LastAlertAnimationType;

	public GameObject AlertFx;

	public Animator FXAnimator;

	public LImage m_weakImg;

	public LImage imageWeakAlert;

	public LImage imageStrongAlert;

	public LImage npcAlertBar;

	public Animation npcRootAnim;

	public Animation npcAlertAnim;

	public ParticleSystem particleSystemRing;

	public GameObject npcAlertFX;

	public GameObject npcNormalBg;

	public GameObject npcAlertBg;

	public GameObject npcAlertFX2;

	private Material npcAlertMaterial;

	private bool m_IsMonster;

	private bool m_IsNPC;

	private EAlertType lastType;

	private bool isFirstAlert;

	private bool isAlertAnimChangeToStrong;

	private bool isAlertAnimChangeToWeak;

	private bool isAlertAnimFind;

	private float crossFadeTime = 0.1f;

	public override void Reset2Cache()
	{
		m_AliveHandler?.RemoveOnShowActiveChangeHandler(OnOwnerShowActiveChanged);
		m_AliveHandler = null;
		m_EntityVisible = null;
		AlertFx?.SetActive(value: false);
		m_LastAlertAnimationType = EAlertType.None;
		base.Reset2Cache();
		m_LastAlertValue = -1f;
	}

	public override void Init(HudSysView view)
	{
		m_AliveHandler?.RemoveOnShowActiveChangeHandler(OnOwnerShowActiveChanged);
		m_EntityVisible = null;
		m_LastAlertValue = -1f;
		m_LastAlertAnimationType = EAlertType.None;
		base.Init(view);
		ParticleSystemRenderer component = particleSystemRing.GetComponent<ParticleSystemRenderer>();
		npcAlertMaterial = component.MaterialGet("HudAlertComponent");
		string animation = npcRootAnim.clip.name;
		AnimationState animationState = npcRootAnim.get_Item(animation);
		npcRootAnim.Play(animation);
		animationState.time = 0f;
		npcRootAnim.Sample();
		npcRootAnim.Stop();
		isFirstAlert = true;
		isAlertAnimChangeToStrong = false;
		isAlertAnimChangeToWeak = false;
		isAlertAnimFind = false;
		m_IsMonster = false;
		m_IsNPC = false;
		lastType = EAlertType.None;
		UpdateDisplayMode(lastType);
		Color color = imageWeakAlert.color;
		imageWeakAlert.color = new Color(color.r, color.g, color.b, 1f);
		Color color2 = imageStrongAlert.color;
		imageStrongAlert.color = new Color(color2.r, color2.g, color2.b, 0f);
		npcAlertFX.SetActive(value: false);
		AlertFx.SetActive(value: false);
		npcNormalBg.SetActive(value: false);
		npcAlertBg.SetActive(value: false);
		npcAlertFX2.SetActive(value: false);
		m_AliveHandler = (view?.userToken as AlertToken)?.owner?.GetEntity<AliveEntity>()?.handler;
		m_AliveHandler?.AddOnShowActiveChangeHandler(OnOwnerShowActiveChanged);
	}

	private void OnOwnerShowActiveChanged(bool visible, int entityId)
	{
		if (m_EntityVisible != visible)
		{
			Refresh();
		}
	}

	public override void Refresh()
	{
		DoRefresh();
	}

	public override bool UpdateOffscreenState()
	{
		if (m_View == null)
		{
			return false;
		}
		DoRefresh();
		if (!(AlertFx != null) || !AlertFx.activeSelf)
		{
			if (effectRoot != null)
			{
				return effectRoot.activeInHierarchy;
			}
			return false;
		}
		return true;
	}

	private void DoRefresh()
	{
		if (m_View == null)
		{
			return;
		}
		EntityHandle entityHandle = (m_View.userToken as AlertToken)?.owner;
		AliveEntity aliveEntity = entityHandle?.GetEntity<AliveEntity>();
		bool flag = entityHandle != null && entityHandle.IsValid() && aliveEntity?.data != null && aliveEntity.data.controlProperty.show;
		m_EntityVisible = flag;
		bool flag2 = flag && (aliveEntity.avatarBehaviour == null || aliveEntity.avatarBehaviour.renderBev.GetFadeVal() > 0f);
		m_View.SetVisible(flag2, WorldHudDefine.EHudHideReason.EntityInvalid);
		if (!flag2)
		{
			AlertFx?.SetActive(value: false);
			if (aliveEntity is MonsterEntity { data: { } data } && data.alertData.alertValue == 0f)
			{
				m_LastAlertAnimationType = EAlertType.None;
			}
			m_LastAlertValue = -1f;
			return;
		}
		MonsterEntity entity = entityHandle.GetEntity<MonsterEntity>();
		NpcEntity entity2 = entityHandle.GetEntity<NpcEntity>();
		m_IsNPC = entity2?.data.alertData.isNpcAlert ?? false;
		m_IsMonster = entity != null;
		WorldAlertData alertData = entity2?.data.alertData ?? entity.data.alertData;
		UpdateDisplayMode(alertData.alertType);
		if (Mathf.Approximately(m_LastAlertValue, alertData.alertValue))
		{
			UpdateAlertAnimation(alertData);
			return;
		}
		ShowAlert(alertData);
		m_LastAlertValue = alertData.alertValue;
	}

	public void ShowAlert(WorldAlertData alertData)
	{
		bool flag = alertData.hudShowMode != EAlertHudShowMode.ScreenHud;
		bool flag2 = flag && m_IsMonster;
		if (monsterRoot.activeSelf != flag2)
		{
			monsterRoot.SetActive(flag2);
		}
		bool flag3 = (m_IsNPC & flag) && (alertData.hudShowMode == EAlertHudShowMode.WorldHudForceShow || alertData.alertType != EAlertType.None);
		if (npcRoot.activeSelf != flag3)
		{
			npcRoot.SetActive(flag3);
		}
		if (!flag2 && !flag3)
		{
			m_View.DataHandler.SetVisible(visble: false, WorldHudDefine.EHudHideReason.NoAlert);
			UpdateAlertAnimation(alertData);
			return;
		}
		EAlertType alertType = alertData.alertType;
		m_curAlertValue = alertData.alertValue;
		switch (alertType)
		{
		case EAlertType.None:
			if (m_IsMonster)
			{
				AlertFx.SetActive(value: false);
				m_View.DataHandler.SetVisible(visble: false, WorldHudDefine.EHudHideReason.NoAlert);
			}
			if (m_IsNPC && alertData.hudShowMode == EAlertHudShowMode.WorldHudForceShow)
			{
				if (!isFirstAlert)
				{
					isFirstAlert = true;
				}
				npcNormalBg.SetActive(value: true);
				npcAlertBg.SetActive(value: false);
				npcAlertFX2.SetActive(value: false);
				m_View.DataHandler.SetVisible(visble: true, WorldHudDefine.EHudHideReason.NoAlert);
				npcAlertBar.fillAmount = 0f;
				npcRootAnim?.CrossFade("anim_hud_alert_npc_idle", crossFadeTime);
			}
			break;
		case EAlertType.Weak:
			npcNormalBg.SetActive(value: false);
			npcAlertBg.SetActive(value: true);
			npcAlertFX2.SetActive(value: true);
			m_View.DataHandler.SetVisible(visble: true, WorldHudDefine.EHudHideReason.NoAlert);
			if (m_IsNPC)
			{
				if (isFirstAlert)
				{
					AudioManager.Play("Play_SFX_System_UI_Tracking_Detected");
					isFirstAlert = false;
				}
				npcAlertBar.fillAmount = (m_curAlertValue - alertData.alertWeakEdge) / (alertData.alertStrongEdge - alertData.alertWeakEdge);
				float t = (m_curAlertValue - alertData.alertWeakEdge) / (alertData.alertStrongEdge - alertData.alertWeakEdge);
				if ((double)Mathf.Lerp(0f, 1f, t) >= 0.5)
				{
					if (!isAlertAnimChangeToStrong)
					{
						npcAlertAnim?.CrossFade("anim_hud_alert_npc_change", crossFadeTime);
						AudioManager.Play("Play_SFX_System_UI_Tracking_Alert");
						isAlertAnimChangeToStrong = true;
					}
					isAlertAnimChangeToWeak = false;
				}
				else
				{
					if (!isAlertAnimChangeToWeak)
					{
						npcAlertAnim?.CrossFade("anim_hud_alert_npc_change2", crossFadeTime);
						isAlertAnimChangeToWeak = true;
					}
					isAlertAnimChangeToStrong = false;
				}
				npcAlertMaterial.SetTextureOffset("_MaskTex", new Vector2(Mathf.Lerp(-0.5f, 0.25f, t), 0f));
				if (lastType == EAlertType.None)
				{
					npcRootAnim?.CrossFade("anim_hud_alert_npc_search_new", crossFadeTime);
				}
			}
			else if (m_IsMonster)
			{
				m_weakImg.fillAmount = (m_curAlertValue - alertData.alertWeakEdge) / (alertData.alertStrongEdge - alertData.alertWeakEdge);
			}
			break;
		case EAlertType.Strong:
			m_View.DataHandler.SetVisible(visble: true, WorldHudDefine.EHudHideReason.NoAlert);
			if (m_IsNPC)
			{
				npcAlertBar.fillAmount = 1f;
				if (lastType != EAlertType.Strong && !isAlertAnimFind)
				{
					npcRootAnim?.CrossFade("anim_hud_alert_npc_find", crossFadeTime);
					AudioManager.Play("Play_SFX_System_UI_Tracking_Failed");
					isAlertAnimFind = true;
				}
			}
			break;
		}
		UpdateAlertAnimation(alertData);
		lastType = alertType;
		if (IsShowAlertValue)
		{
			alertValueText.text = alertData.alertValue.ToString();
		}
	}

	private void UpdateDisplayMode(EAlertType alertType)
	{
		bool flag = m_IsMonster && m_View.IsCulled;
		float num = (flag ? 0f : 1f);
		if (emojiCanvasGroup.alpha != num)
		{
			emojiCanvasGroup.alpha = num;
		}
		if (effectRoot.activeSelf != flag)
		{
			effectRoot.SetActive(flag);
		}
		string toUIState = "Common";
		if (flag && alertType == EAlertType.Weak)
		{
			toUIState = "WeakAlert";
		}
		else if (flag && alertType == EAlertType.Strong)
		{
			toUIState = "StrongAlert";
		}
		alertStateController.SetToUIState(toUIState);
	}

	private void UpdateAlertAnimation(WorldAlertData alertData)
	{
		if (alertData.alertValue == 0f)
		{
			m_LastAlertAnimationType = EAlertType.None;
			return;
		}
		EAlertType alertType = alertData.alertType;
		bool flag = m_LastAlertAnimationType != EAlertType.None;
		if (!m_IsMonster || alertType == EAlertType.None || !monsterRoot.activeInHierarchy || (!flag && m_View.IsCulled))
		{
			return;
		}
		bool activeSelf = AlertFx.activeSelf;
		if (!activeSelf)
		{
			AlertFx.SetActive(value: true);
		}
		if (FXAnimator.isActiveAndEnabled && !((flag && m_LastAlertAnimationType == alertType) & activeSelf))
		{
			Animator fXAnimator = FXAnimator;
			string stateName;
			if (alertType == EAlertType.Strong)
			{
				stateName = "anim_hud_alert_3";
			}
			else
			{
				stateName = (flag ? "anim_hud_alert_2" : "anim_hud_alert_1");
			}
			fXAnimator.Play(stateName);
			m_LastAlertAnimationType = alertType;
		}
	}

	private void OnDestroy()
	{
		m_AliveHandler?.RemoveOnShowActiveChangeHandler(OnOwnerShowActiveChanged);
		m_AliveHandler = null;
		npcAlertMaterial?.DestroyRendererGet("HudAlertComponent");
		npcAlertMaterial = null;
	}
}
