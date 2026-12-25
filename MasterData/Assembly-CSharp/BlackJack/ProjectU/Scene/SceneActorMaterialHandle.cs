using System;
using System.Reflection;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Scene;

public class SceneActorMaterialHandle
{
	public delegate void ActorStateChanged(ActorMaterialType p1, float p2, params object[] p3);

	public enum ActorMaterialType : byte
	{
		Normal,
		ActionEndGray,
		OutBattleGray,
		Skill_Common,
		Skill_Good,
		Skill_Bad,
		Summon,
		Retreat,
		DeadDissolve,
		Black,
		Transparent,
		OnHit
	}

	public enum SkillSelectType : byte
	{
		None,
		Damage,
		Heal,
		Common
	}

	public enum TransparentType : byte
	{
		None,
		GraduallyShow,
		ImmediatelyShow,
		GraduallyHide,
		ImmediatelyHide,
		ImmediatelyInCombatForceShow,
		ImmediatelyInCombatForceHide,
		SemiTransparent
	}

	public struct TransparentStruct(TransparentType p1, float p2) : IEquatable<TransparentStruct>
	{
		public TransparentType m_targetTransparentType = p1;

		public float m_duration = p2;

		public float m_transValue = -1f;

		private static readonly TransparentStruct m_graduallyShow = new TransparentStruct(TransparentType.GraduallyShow, 0.2f);

		private static readonly TransparentStruct m_graduallyHide = new TransparentStruct(TransparentType.GraduallyHide, 0.2f);

		private static readonly TransparentStruct m_immediatelyShow = new TransparentStruct(TransparentType.ImmediatelyShow, 0.01f);

		private static readonly TransparentStruct m_immediatelyHide = new TransparentStruct(TransparentType.ImmediatelyHide, 0.01f);

		private static readonly TransparentStruct m_immediatelyForceShowInCombat = new TransparentStruct(TransparentType.ImmediatelyInCombatForceShow, 0.01f);

		private static readonly TransparentStruct m_immediatelyForceHideInCombat = new TransparentStruct(TransparentType.ImmediatelyInCombatForceHide, 0.01f);

		public static TransparentStruct GraduallyShow => m_graduallyShow;

		public static TransparentStruct GraduallyHide => m_graduallyHide;

		public static TransparentStruct ImmediatelyShow => m_immediatelyShow;

		public static TransparentStruct ImmediatelyHide => m_immediatelyHide;

		public static TransparentStruct ImmediatelyForceShowInCombat => m_immediatelyForceShowInCombat;

		public static TransparentStruct ImmediatelyForceHideInCombat => m_immediatelyForceHideInCombat;

		public bool Equals(TransparentStruct p1)
		{
			if (m_targetTransparentType != p1.m_targetTransparentType)
			{
				return false;
			}
			if (m_duration != p1.m_duration)
			{
				return false;
			}
			return m_transValue == p1.m_transValue;
		}
	}

	public struct FogState(bool p1, float p2) : IEquatable<FogState>
	{
		public bool m_isInFog = p1;

		public float m_duration = p2;

		private static readonly FogState m_graduallyShow = new FogState(p1: false, 1f);

		private static readonly FogState m_graduallyHide = new FogState(p1: true, 1f);

		private static readonly FogState m_immediatelyShow = new FogState(p1: false, 0f);

		private static readonly FogState m_immediatelyHide = new FogState(p1: true, 0f);

		public static FogState GraduallyOutFog => m_graduallyShow;

		public static FogState GraduallyInFog => m_graduallyHide;

		public static FogState ImmediatelyOutFog => m_immediatelyShow;

		public static FogState ImmediatelyInFog => m_immediatelyHide;

		public bool Equals(FogState p1)
		{
			if (m_isInFog != p1.m_isInFog)
			{
				return false;
			}
			return m_duration != p1.m_duration;
		}
	}

	public struct Switch2CombatState(bool p1, bool p2, bool p3) : IEquatable<Switch2CombatState>
	{
		public bool m_inCombat = p1;

		public bool m_positive = p2;

		public bool m_blackInFog = p3;

		private static readonly Switch2CombatState m_positiveSwitch2CombatScene = new Switch2CombatState(p1: true, p2: true, p3: false);

		private static readonly Switch2CombatState m_passiveSwitch2CombatScene = new Switch2CombatState(p1: true, p2: false, p3: false);

		private static readonly Switch2CombatState m_passiveBlackInFogSwitch2CombatScene = new Switch2CombatState(p1: true, p2: false, p3: true);

		private static readonly Switch2CombatState m_switch2BattleScene = new Switch2CombatState(p1: false, p2: true, p3: false);

		public static Switch2CombatState PositiveSwitch2CombatScene => m_positiveSwitch2CombatScene;

		public static Switch2CombatState PassiveSwitch2CombatScene => m_passiveSwitch2CombatScene;

		public static Switch2CombatState PassiveBlackInFogSwitch2CombatScene => m_passiveBlackInFogSwitch2CombatScene;

		public static Switch2CombatState Switch2BattleScene => m_switch2BattleScene;

		public bool Equals(Switch2CombatState p1)
		{
			if (m_inCombat != p1.m_inCombat)
			{
				return false;
			}
			if (m_blackInFog != p1.m_blackInFog)
			{
				return false;
			}
			return m_positive == p1.m_positive;
		}
	}

	private readonly PropertyBinder<SceneActorMaterialHandle> m_binder = new PropertyBinder<SceneActorMaterialHandle>();

	private float m_transValue = 1f;

	private readonly BindableProperty<bool> m_isActionEnd = new BindableProperty<bool>();

	private readonly BindableProperty<bool> m_isGray = new BindableProperty<bool>();

	private readonly BindableProperty<Switch2CombatState> m_isSwitch2Combat = new BindableProperty<Switch2CombatState>();

	private readonly BindableProperty<TransparentStruct> m_transparent = new BindableProperty<TransparentStruct>();

	private readonly BindableProperty<bool> m_isSummon = new BindableProperty<bool>();

	private readonly BindableProperty<bool> m_isRetreat = new BindableProperty<bool>();

	private readonly BindableProperty<int> m_onHitInfo = new BindableProperty<int>();

	private readonly BindableProperty<int> m_skillSelectInfo = new BindableProperty<int>();

	private readonly BindableProperty<bool> m_isDead = new BindableProperty<bool>();

	private readonly BindableProperty<bool> m_isBlack = new BindableProperty<bool>();

	private readonly BindableProperty<FogState> m_inFogState = new BindableProperty<FogState>();

	private readonly BindableProperty<bool> m_isStone = new BindableProperty<bool>();

	public bool IsActionEnd
	{
		get
		{
			return m_isActionEnd.Value;
		}
		set
		{
			m_isActionEnd.Value = value;
		}
	}

	public bool IsGray
	{
		get
		{
			return m_isGray.Value;
		}
		set
		{
			m_isGray.Value = value;
		}
	}

	public bool IsStone
	{
		get
		{
			return m_isStone.Value;
		}
		set
		{
			m_isStone.Value = value;
		}
	}

	public TransparentStruct Transparent
	{
		get
		{
			return m_transparent.Value;
		}
		set
		{
			m_transparent.Value = value;
		}
	}

	public float TransparentValue
	{
		get
		{
			return m_transValue;
		}
		set
		{
			m_transValue = value;
		}
	}

	public bool IsSummon
	{
		get
		{
			return m_isSummon.Value;
		}
		set
		{
			m_isSummon.Value = value;
		}
	}

	public bool IsRetreat
	{
		get
		{
			return m_isRetreat.Value;
		}
		set
		{
			m_isRetreat.Value = value;
		}
	}

	public ActorSign OnHitInfo
	{
		get
		{
			return (ActorSign)m_onHitInfo.Value;
		}
		set
		{
			m_onHitInfo.Value = (int)value;
		}
	}

	public SkillSelectType SkillSelectInfo
	{
		get
		{
			return (SkillSelectType)m_skillSelectInfo.Value;
		}
		set
		{
			m_skillSelectInfo.Value = (int)value;
		}
	}

	public bool IsDead
	{
		get
		{
			return m_isDead.Value;
		}
		set
		{
			m_isDead.Value = value;
		}
	}

	public bool IsBlack
	{
		get
		{
			return m_isBlack.Value;
		}
		set
		{
			m_isBlack.Value = value;
		}
	}

	public Switch2CombatState IsSwitch2Combat
	{
		get
		{
			return m_isSwitch2Combat.Value;
		}
		set
		{
			m_isSwitch2Combat.Value = value;
		}
	}

	public FogState InFogState
	{
		get
		{
			return m_inFogState.Value;
		}
		set
		{
			m_inFogState.Value = value;
		}
	}

	public event ActorStateChanged EventOnValueChange;

	public SceneActorMaterialHandle()
	{
		Initialize();
	}

	public void UnInitialize()
	{
		m_binder._0024Qpb(this);
		EventOnValueChange = null;
		m_transValue = 1f;
	}

	private void Initialize()
	{
		m_binder._0024Ppb<bool>("m_isActionEnd", EventOnActionEndValueChanged, BindingFlags.NonPublic);
		m_binder._0024Ppb<bool>("m_isGray", EventOnGrayValueChanged, BindingFlags.NonPublic);
		m_binder._0024Ppb<Switch2CombatState>("m_isSwitch2Combat", EventOnSwitch2CombatValueChanged, BindingFlags.NonPublic);
		m_binder._0024Ppb<TransparentStruct>("m_transparent", EventOnTransparentValueChanged, BindingFlags.NonPublic);
		m_binder._0024Ppb<bool>("m_isSummon", EventOnSummonValueChanged, BindingFlags.NonPublic);
		m_binder._0024Ppb<bool>("m_isRetreat", EventOnRetreatValueChanged, BindingFlags.NonPublic);
		m_binder._0024Ppb<int>("m_onHitInfo", EventOnOnHitValueChanged, BindingFlags.NonPublic);
		m_binder._0024Ppb<int>("m_skillSelectInfo", EventOnSkillSelectValueChanged, BindingFlags.NonPublic);
		m_binder._0024Ppb<bool>("m_isDead", EventOnDeadValueChanged, BindingFlags.NonPublic);
		m_binder._0024Ppb<bool>("m_isBlack", EventOnBlackValueChanged, BindingFlags.NonPublic);
		m_binder._0024Ppb<FogState>("m_inFogState", EventOnInFogValueChanged, BindingFlags.NonPublic);
		m_binder._0024Ppb<bool>("m_isStone", EventOnGrayValueChanged, BindingFlags.NonPublic);
		m_binder._0024qpb(this);
	}

	private void EventOnActionEndValueChanged(bool p1, bool p2)
	{
		ProcessActionEnd(0.2f);
	}

	private void EventOnGrayValueChanged(bool p1, bool p2)
	{
		ProcessGray();
	}

	private void EventOnSwitch2CombatValueChanged(Switch2CombatState p1, Switch2CombatState p2)
	{
		ProcessSwitch2Combat();
	}

	private void EventOnTransparentValueChanged(TransparentStruct p1, TransparentStruct p2)
	{
		ProcessTransparent();
	}

	private void EventOnSummonValueChanged(bool p1, bool p2)
	{
		ProcessSummon();
	}

	private void EventOnRetreatValueChanged(bool p1, bool p2)
	{
		ProcessRetreat();
	}

	private void EventOnOnHitValueChanged(int p1, int p2)
	{
		ProcessOnHit();
	}

	private void EventOnSkillSelectValueChanged(int p1, int p2)
	{
		ProcessSkillSelect();
	}

	private void EventOnDeadValueChanged(bool p1, bool p2)
	{
		ProcessDead();
	}

	private void EventOnBlackValueChanged(bool p1, bool p2)
	{
		ProcessBlack();
	}

	private void EventOnInFogValueChanged(FogState p1, FogState p2)
	{
		if (p1.m_isInFog != p2.m_isInFog)
		{
			ProcessInFog();
		}
	}

	private void ProcessActionEnd(float p1)
	{
		if (EventOnValueChange != null && !m_inFogState.Value.m_isInFog)
		{
			if (m_isSwitch2Combat.Value.m_inCombat)
			{
				EventOnValueChange(ActorMaterialType.Normal, 0f);
			}
			else
			{
				EventOnValueChange((m_isActionEnd.Value || m_isStone.Value) ? ActorMaterialType.ActionEndGray : ActorMaterialType.Normal, p1);
			}
		}
	}

	private void ProcessGray()
	{
		if (EventOnValueChange != null && !m_inFogState.Value.m_isInFog)
		{
			if (m_isSwitch2Combat.Value.m_inCombat)
			{
				EventOnValueChange(ActorMaterialType.Normal, 0f);
			}
			else if (m_isGray.Value)
			{
				EventOnValueChange(ActorMaterialType.OutBattleGray, 0f);
			}
			else
			{
				EventOnValueChange((m_isActionEnd.Value || m_isStone.Value) ? ActorMaterialType.ActionEndGray : ActorMaterialType.Normal, 0f);
			}
		}
	}

	private void ProcessTransparent()
	{
		if (EventOnValueChange != null && !m_inFogState.Value.m_isInFog)
		{
			if (m_transparent.Value.m_targetTransparentType == TransparentType.SemiTransparent)
			{
				ProcessSemiTransparent();
			}
			else if (m_transparent.Value.m_targetTransparentType == TransparentType.ImmediatelyInCombatForceShow || m_transparent.Value.m_targetTransparentType == TransparentType.ImmediatelyInCombatForceHide)
			{
				ProcessTransparentInCombat();
			}
			else if (m_isSwitch2Combat.Value.m_inCombat)
			{
				EventOnValueChange(ActorMaterialType.Normal, 0f);
			}
			else if (m_transparent.Value.m_targetTransparentType == TransparentType.GraduallyShow || m_transparent.Value.m_targetTransparentType == TransparentType.ImmediatelyShow)
			{
				ProcessActionEnd(m_transparent.Value.m_duration);
			}
			else if (m_transparent.Value.m_targetTransparentType == TransparentType.GraduallyHide || m_transparent.Value.m_targetTransparentType == TransparentType.ImmediatelyHide)
			{
				EventOnValueChange(ActorMaterialType.Transparent, m_transparent.Value.m_duration);
			}
		}
	}

	private void ProcessSemiTransparent()
	{
		if (EventOnValueChange != null)
		{
			EventOnValueChange(ActorMaterialType.Transparent, m_transparent.Value.m_duration, m_transparent.Value.m_transValue);
		}
	}

	private void ProcessTransparentInCombat()
	{
		if (EventOnValueChange != null)
		{
			if (m_transparent.Value.m_targetTransparentType == TransparentType.ImmediatelyInCombatForceShow)
			{
				EventOnValueChange(m_isActionEnd.Value ? ActorMaterialType.ActionEndGray : ActorMaterialType.Normal, m_transparent.Value.m_duration);
			}
			else if (m_transparent.Value.m_targetTransparentType == TransparentType.ImmediatelyInCombatForceHide)
			{
				EventOnValueChange(ActorMaterialType.Transparent, m_transparent.Value.m_duration);
			}
		}
	}

	private void ProcessSwitch2Combat()
	{
		if (EventOnValueChange == null)
		{
			return;
		}
		if (m_isSwitch2Combat.Value.m_inCombat)
		{
			if (m_inFogState.Value.m_isInFog)
			{
				if (m_isSwitch2Combat.Value.m_positive && BattleStaticVar.mainBattle._0024med() != BattleFogVisualFieldRuleType.ModifyByBuf)
				{
					EventOnValueChange(ActorMaterialType.Normal, 0f);
				}
				else if (m_isSwitch2Combat.Value.m_blackInFog)
				{
					EventOnValueChange(ActorMaterialType.Black, 0f);
				}
				else
				{
					EventOnValueChange(ActorMaterialType.Transparent, 0f);
				}
			}
			else
			{
				EventOnValueChange(ActorMaterialType.Normal, 0f);
			}
		}
		else if (m_inFogState.Value.m_isInFog)
		{
			EventOnValueChange(ActorMaterialType.Transparent, 0f);
		}
		else
		{
			ProcessTransparent();
		}
	}

	private void ProcessSummon()
	{
		if (EventOnValueChange != null && !m_inFogState.Value.m_isInFog && m_isSummon.Value)
		{
			EventOnValueChange(ActorMaterialType.Summon, 0.2f);
			IsSummon = false;
		}
	}

	private void ProcessRetreat()
	{
		if (EventOnValueChange != null && !m_inFogState.Value.m_isInFog && m_isRetreat.Value)
		{
			EventOnValueChange(ActorMaterialType.Retreat, 0.5f);
			IsRetreat = false;
		}
	}

	private void ProcessOnHit()
	{
		if (EventOnValueChange != null)
		{
			if (m_inFogState.Value.m_isInFog)
			{
				m_onHitInfo.Value = 32;
			}
			else if (m_onHitInfo.Value != 32)
			{
				EventOnValueChange(ActorMaterialType.OnHit, 0.5f, m_onHitInfo.Value);
				m_onHitInfo.Value = 32;
			}
		}
	}

	private void ProcessSkillSelect()
	{
		if (EventOnValueChange != null && !m_inFogState.Value.m_isInFog)
		{
			switch (m_skillSelectInfo.Value)
			{
			case 1:
				EventOnValueChange(ActorMaterialType.Skill_Bad, 0f);
				break;
			case 2:
				EventOnValueChange(ActorMaterialType.Skill_Good, 0f);
				break;
			case 3:
				EventOnValueChange(ActorMaterialType.Skill_Common, 0f);
				break;
			case 0:
				ProcessActionEnd(0f);
				break;
			}
		}
	}

	private void ProcessDead()
	{
		if (EventOnValueChange != null && m_isDead.Value)
		{
			EventOnValueChange(ActorMaterialType.DeadDissolve, BattlePipelineTimeSetting.Instance.m_waitTimeBeforeSceneDeadActorRemove);
		}
	}

	private void ProcessBlack()
	{
		if (EventOnValueChange != null)
		{
			EventOnValueChange(m_isBlack.Value ? ActorMaterialType.Black : ActorMaterialType.Normal, 0f);
		}
	}

	private void ProcessInFog()
	{
		if (EventOnValueChange == null)
		{
			return;
		}
		if (m_inFogState.Value.m_isInFog)
		{
			if (m_isSwitch2Combat.Value.m_inCombat)
			{
				if (m_isSwitch2Combat.Value.m_positive)
				{
					EventOnValueChange(ActorMaterialType.Normal, m_inFogState.Value.m_duration);
				}
				else
				{
					EventOnValueChange(ActorMaterialType.Black, m_inFogState.Value.m_duration);
				}
			}
			else
			{
				EventOnValueChange(ActorMaterialType.Transparent, m_inFogState.Value.m_duration);
			}
		}
		else if (m_isSwitch2Combat.Value.m_inCombat)
		{
			EventOnValueChange(ActorMaterialType.Normal, m_inFogState.Value.m_duration);
		}
		else if (m_isActionEnd.Value)
		{
			EventOnValueChange(ActorMaterialType.ActionEndGray, m_inFogState.Value.m_duration);
		}
		else
		{
			EventOnValueChange(ActorMaterialType.Normal, m_inFogState.Value.m_duration);
		}
	}
}
