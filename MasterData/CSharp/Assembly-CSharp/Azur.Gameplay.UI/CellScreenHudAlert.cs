using AK.Wwise;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.WorldScreenHud;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using TMPro;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellScreenHudAlert : UIModule
{
	private const string ACTIVE_MONSTER_ROOT = "active_MonsterRoot";

	private const string ACTIVE_NPC_ROOT = "active_NpcRoot";

	private const string ACTIVE_ALERT_FX = "active_AlertFX";

	private const string FILL_AMOUNT_MONSTER_WEAK_ALERT = "fillAmount_monsterWeakAlert";

	private const string FILL_AMOUNT_NPC_WEAK_ALERT = "fillAmount_NpcWeakAlert";

	private const string ACTIVE_NPC_A_LERT_FX = "active_NpcALertFX";

	private const string ACTIVE_NPC_NORMAL_BG = "active_NpcNormalBg";

	private const string ACTIVE_NPC_ALERT_BG = "active_NpcAlertBg";

	private const string ACTIVE_NPC_ALERT_FX2 = "active_NpcAlertFX2";

	private GameObjectBinderWrapBool m_activeMonsterRoot;

	private GameObjectBinderWrapBool m_activeNpcRoot;

	private GameObjectBinderWrapBool m_activeAlertFx;

	private LImageBinderWrapFloat m_fillAmountMonsterWeakAlert;

	private LImageBinderWrapFloat m_fillAmountNpcWeakAlert;

	private GameObjectBinderWrapBool m_activeNpcAlertFx;

	private GameObjectBinderWrapBool m_activeNpcNormalBg;

	private GameObjectBinderWrapBool m_activeNpcAlertBg;

	private GameObjectBinderWrapBool m_activeNpcAlertFx2;

	private const string HUD_POINT = "hudPoint";

	private const string UI_STATE_CONTROLLER_ALERT_STATE = "uiStateController_AlertState";

	private const string ANIMATOR_WEAK_ALERT_FX = "animator_weakAlertFX";

	private const string TEXT_ALERT_VALUE = "text_AlertValue";

	private const string ANIM_NPC_ROOT = "anim_npcRoot";

	private const string PARTICLE_SYSTEM_RING = "particleSystem_ring";

	private const string ANIM_NPC_ALERT = "anim_npcAlert";

	private const string IMAGE_WEAK_ALERT = "image_weakAlert";

	private const string IMAGE_STRONG_ALERT = "image_strongAlert";

	private WorldScreenHudPoint m_hudPoint;

	private LUIStateController m_uiStateControllerAlertState;

	private Animator m_animatorWeakAlertFx;

	private TextMeshProUGUI m_textAlertValue;

	private Animation m_animNpcRoot;

	private ParticleSystem m_particleSystemRing;

	private Animation m_animNpcAlert;

	private LImage m_imageWeakAlert;

	private LImage m_imageStrongAlert;

	private Material m_NpcAlertMaterial;

	private bool m_IsMonster;

	private bool m_IsNPC;

	private EAlertType m_LastType;

	private float m_CurAlertValue;

	private bool isFirstAlert;

	private bool isAlertAnimChangeToStrong;

	private bool isAlertAnimChangeToWeak;

	private bool isAlertAnimFind;

	private float crossFadeTime = 0.1f;

	public AlertScreenHudEntity hudEntity { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_hudPoint = bind.GetComponent<WorldScreenHudPoint>("hudPoint");
		m_uiStateControllerAlertState = bind.GetComponent<LUIStateController>("uiStateController_AlertState");
		m_animatorWeakAlertFx = bind.GetComponent<Animator>("animator_weakAlertFX");
		m_textAlertValue = bind.GetComponent<TextMeshProUGUI>("text_AlertValue");
		m_animNpcRoot = bind.GetComponent<Animation>("anim_npcRoot");
		m_particleSystemRing = bind.GetComponent<ParticleSystem>("particleSystem_ring");
		m_animNpcAlert = bind.GetComponent<Animation>("anim_npcAlert");
		m_imageWeakAlert = bind.GetComponent<LImage>("image_weakAlert");
		m_imageStrongAlert = bind.GetComponent<LImage>("image_strongAlert");
		m_activeMonsterRoot = new GameObjectBinderWrapBool("active_MonsterRoot", bind);
		m_activeNpcRoot = new GameObjectBinderWrapBool("active_NpcRoot", bind);
		m_activeAlertFx = new GameObjectBinderWrapBool("active_AlertFX", bind);
		m_fillAmountMonsterWeakAlert = new LImageBinderWrapFloat("fillAmount_monsterWeakAlert", bind);
		m_fillAmountNpcWeakAlert = new LImageBinderWrapFloat("fillAmount_NpcWeakAlert", bind);
		m_activeNpcAlertFx = new GameObjectBinderWrapBool("active_NpcALertFX", bind);
		m_activeNpcNormalBg = new GameObjectBinderWrapBool("active_NpcNormalBg", bind);
		m_activeNpcAlertBg = new GameObjectBinderWrapBool("active_NpcAlertBg", bind);
		m_activeNpcAlertFx2 = new GameObjectBinderWrapBool("active_NpcAlertFX2", bind);
	}

	public override void Created()
	{
		ParticleSystemRenderer component = m_particleSystemRing.GetComponent<ParticleSystemRenderer>();
		m_NpcAlertMaterial = component.MaterialGet("CellScreenHudAlert");
		m_animNpcAlert.playAutomatically = false;
	}

	public override void Destroy()
	{
		base.Destroy();
		if (m_NpcAlertMaterial != null)
		{
			m_NpcAlertMaterial.DestroyRendererGet("CellScreenHudAlert");
		}
	}

	public void SetHudEntity(AlertScreenHudEntity hudEntity, RectTransform viewRect)
	{
		if (this.hudEntity != hudEntity)
		{
			if (hudEntity == null || !hudEntity.isValid)
			{
				string name = m_animNpcRoot.clip.name;
				AnimationState animationState = m_animNpcRoot.get_Item(name);
				m_animNpcRoot.Play(name);
				animationState.time = 0f;
				m_animNpcRoot.Sample();
				m_animNpcRoot.Stop();
				m_activeNpcRoot.Value = false;
				this.hudEntity = null;
			}
			else
			{
				this.hudEntity = hudEntity;
			}
			m_hudPoint.Init(viewRect, hudEntity, isAutoUpdate: true);
			if (hudEntity != null)
			{
				m_hudPoint.RefreshTargetPos(hudEntity, viewRect);
			}
			isFirstAlert = true;
			isAlertAnimChangeToStrong = false;
			isAlertAnimChangeToWeak = false;
			isAlertAnimFind = false;
			Color color = m_imageWeakAlert.color;
			m_imageWeakAlert.color = new Color(color.r, color.g, color.b, 1f);
			Color color2 = m_imageStrongAlert.color;
			m_imageStrongAlert.color = new Color(color2.r, color2.g, color2.b, 0f);
			m_activeNpcAlertFx.Value = false;
			m_activeNpcNormalBg.Value = true;
			m_activeNpcAlertBg.Value = false;
			m_activeNpcAlertFx2.Value = false;
			Refresh();
		}
	}

	public void Refresh()
	{
		EntityHandle entityHandle = hudEntity?.entityHandle;
		m_IsNPC = entityHandle?.GetEntity<NpcEntity>() != null && entityHandle.GetEntity<NpcEntity>().IsValid() && entityHandle.GetEntity<NpcEntity>().data.alertData.isNpcAlert;
		m_IsMonster = entityHandle?.GetEntity<MonsterEntity>() != null && entityHandle.GetEntity<MonsterEntity>().IsValid();
		bool flag = m_IsMonster && hudEntity.isVisible;
		bool flag2 = m_IsNPC && hudEntity.isVisible;
		m_activeMonsterRoot.Value = flag;
		m_activeNpcRoot.Value = flag2;
		if (!flag && !flag2)
		{
			return;
		}
		WorldAlertData worldAlertData = (flag2 ? entityHandle.GetEntity<NpcEntity>().data.alertData : entityHandle.GetEntity<MonsterEntity>().data.alertData);
		EAlertType alertType = worldAlertData.alertType;
		m_CurAlertValue = worldAlertData.alertValue;
		switch (alertType)
		{
		case EAlertType.None:
			if (m_IsMonster)
			{
				m_activeAlertFx.Value = false;
			}
			if (m_IsNPC)
			{
				if (!isFirstAlert)
				{
					isFirstAlert = true;
				}
				m_activeNpcNormalBg.Value = true;
				m_activeNpcAlertBg.Value = false;
				m_activeNpcAlertFx2.Value = false;
				m_fillAmountNpcWeakAlert.Value = 0f;
				m_animNpcRoot?.CrossFade("anim_hud_alert_npc_idle", crossFadeTime);
			}
			break;
		case EAlertType.Weak:
			if (m_IsNPC)
			{
				if (isFirstAlert)
				{
					AudioManager.Play("Play_SFX_System_UI_Tracking_Detected");
					isFirstAlert = false;
				}
				m_activeNpcNormalBg.Value = false;
				m_activeNpcAlertBg.Value = true;
				m_activeNpcAlertFx2.Value = true;
				m_fillAmountNpcWeakAlert.Value = (m_CurAlertValue - worldAlertData.alertWeakEdge) / (worldAlertData.alertStrongEdge - worldAlertData.alertWeakEdge);
				float t = (m_CurAlertValue - worldAlertData.alertWeakEdge) / (worldAlertData.alertStrongEdge - worldAlertData.alertWeakEdge);
				if ((double)Mathf.Lerp(0f, 1f, t) >= 0.5)
				{
					if (!isAlertAnimChangeToStrong)
					{
						m_animNpcAlert?.CrossFade("anim_hud_alert_npc_change", crossFadeTime);
						AudioManager.Play("Play_SFX_System_UI_Tracking_Alert");
						isAlertAnimChangeToStrong = true;
					}
					isAlertAnimChangeToWeak = false;
				}
				else
				{
					if (!isAlertAnimChangeToWeak)
					{
						m_animNpcAlert?.CrossFade("anim_hud_alert_npc_change2", crossFadeTime);
						isAlertAnimChangeToWeak = true;
					}
					isAlertAnimChangeToStrong = false;
				}
				m_NpcAlertMaterial.SetVector("_MaskTex_ST", new Vector4(1f, 1f, Mathf.Lerp(-0.5f, 0.25f, t), 0f));
				if (m_LastType == EAlertType.None)
				{
					m_animNpcRoot?.CrossFade("anim_hud_alert_npc_search_new", crossFadeTime);
				}
			}
			else if (m_IsMonster)
			{
				m_activeAlertFx.Value = true;
				m_fillAmountMonsterWeakAlert.Value = (m_CurAlertValue - worldAlertData.alertWeakEdge) / (worldAlertData.alertStrongEdge - worldAlertData.alertWeakEdge);
				if (m_LastType == EAlertType.Strong)
				{
					m_animatorWeakAlertFx.Play("anim_hud_alert_1");
				}
			}
			break;
		case EAlertType.Strong:
			if (m_IsNPC)
			{
				m_fillAmountNpcWeakAlert.Value = 1f;
				if (m_LastType != EAlertType.Strong && !isAlertAnimFind)
				{
					m_animNpcRoot?.CrossFade("anim_hud_alert_npc_find", crossFadeTime);
					AudioManager.Play("Play_SFX_System_UI_Tracking_Failed");
					isAlertAnimFind = true;
				}
			}
			else if (m_IsMonster)
			{
				m_activeAlertFx.Value = true;
				m_animatorWeakAlertFx.Play("anim_hud_alert_3");
			}
			break;
		}
		m_LastType = alertType;
		if (HudAlertComponent.IsShowAlertValue)
		{
			m_textAlertValue.text = worldAlertData.alertValue.ToString();
		}
	}
}
