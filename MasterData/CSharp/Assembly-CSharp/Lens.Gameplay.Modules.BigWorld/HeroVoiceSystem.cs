using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.UI.BlackMask;

namespace Lens.Gameplay.Modules.BigWorld;

public class HeroVoiceSystem : AliveVoiceSystem, ISystem, IClass, ITransmit
{
	private int ComboTarget1 = -1;

	private int ComboTarget2 = -1;

	private int ComboTarget3 = -1;

	protected override bool InBattleField => EntityManager.ControllingHeroEntity == m_entity;

	private EntityHandle m_heroEntity => m_entity;

	private void AddComboHandlers()
	{
		m_transmitFunc.Add(186, OnComboChange);
	}

	private void OnFightWin(ITransmitArgs args)
	{
		PlayVoice(AliveVoiceManager.VoiceType.EVoiceFightWin);
	}

	private void OnCatchHandler(ITransmitArgs args)
	{
		PlayVoice(AliveVoiceManager.VoiceType.EVoicePetCatch);
	}

	private void OnComboChange(ITransmitArgs args)
	{
		if (ComboTarget1 == -1)
		{
			ComboTarget1 = GetComboTargetData(AliveVoiceManager.VoiceType.EVoiceComboTarget1);
			ComboTarget2 = GetComboTargetData(AliveVoiceManager.VoiceType.EVoiceComboTarget2);
			ComboTarget3 = GetComboTargetData(AliveVoiceManager.VoiceType.EVoiceComboTarget3);
		}
		GenericIntTransmitArgs genericIntTransmitArgs = (GenericIntTransmitArgs)(object)args;
		if (genericIntTransmitArgs.value == ComboTarget1)
		{
			PlayVoice(AliveVoiceManager.VoiceType.EVoiceComboTarget1);
		}
		else if (genericIntTransmitArgs.value == ComboTarget2)
		{
			PlayVoice(AliveVoiceManager.VoiceType.EVoiceComboTarget2);
		}
		else if (genericIntTransmitArgs.value == ComboTarget3)
		{
			PlayVoice(AliveVoiceManager.VoiceType.EVoiceComboTarget3);
		}
	}

	private int GetComboTargetData(AliveVoiceManager.VoiceType _type)
	{
		TDBattleMessageUnitrule voiceUnitRule = AliveVoiceManager.GetVoiceUnitRule(_type);
		if (voiceUnitRule == null)
		{
			return -1;
		}
		if (voiceUnitRule.GetEventParameter().Count < 0)
		{
			return -1;
		}
		return voiceUnitRule.GetEventParameter().get_Item(0);
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
		m_voice = TDBaseTable<TDHeroTable, TDHero, int>.GetData(m_entity.entity.data.configId).voice;
		m_proprietaryKibo = TDBaseTable<TDHeroTable, TDHero, int>.GetData(m_entity.entity.data.configId).kiboId;
		m_transmitFunc.Add(60, OnSwitchHeroComplete);
		m_transmitFunc.Add(177, OnSkillStart);
		m_transmitFunc.Add(109, OnWeakBreak);
		m_transmitFunc.Add(53, OnJump);
		m_transmitFunc.Add(13, SkillStart);
		m_transmitFunc.Add(184, OnEnterWitchTime);
		m_transmitFunc.Add(14, OnPetSkillStart);
		AddComboHandlers();
		m_transmitFunc.Add(188, OnElementOverMaximum);
		m_transmitFunc.Add(189, OnElementBomb);
		m_transmitFunc.Add(241, OnDischangeHandler);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.EnterExitRider, OnEnterExitRider);
	}

	public override void OnReset()
	{
		base.OnReset();
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.EnterExitRider, OnEnterExitRider);
	}

	private void OnEnterExitRider(BaseTriggerParams obj)
	{
		if (obj is EnterExitRiderTriggerParams enterExitRiderTriggerParams && enterExitRiderTriggerParams.entity == m_heroEntity && enterExitRiderTriggerParams.enter && !BlackMaskManager.Instance.IsAnyShowing)
		{
			PlayVoice(AliveVoiceManager.VoiceType.EVoiceMountRide);
		}
	}

	private void OnSkillStart(ITransmitArgs args)
	{
		if (args is OnSkillStartTransmitArgs onSkillStartTransmitArgs)
		{
			AliveEntity entity = m_heroEntity.GetEntity<AliveEntity>();
			if (entity.data.skillProperty.GetSkill(onSkillStartTransmitArgs.skillId) == entity.data.skillProperty.GetSkillBySlot(201))
			{
				PlayVoice(AliveVoiceManager.VoiceType.EVoiceHeroExit);
			}
		}
	}

	private void OnPetSkillStart(ITransmitArgs args)
	{
		bool flag = false;
		EntityHandle entityHandle = m_entity.GetEntity<HeroEntity>()?.data?.petEntity;
		if (m_proprietaryKibo != null && entityHandle != null && entityHandle.IsValid())
		{
			flag = m_proprietaryKibo.Contains(entityHandle.entity.data.configId);
		}
		if (flag)
		{
			PlayVoice(AliveVoiceManager.VoiceType.EProprietaryKiboSkill);
		}
		else
		{
			PlayVoice(AliveVoiceManager.VoiceType.ESummonBattle);
		}
	}

	private void OnSwitchHeroComplete(ITransmitArgs args)
	{
		if (BattleManager.IsInBattle(m_entity) && EntityManager.MainPlayer != null && EntityManager.ControllingHeroEntity == m_entity)
		{
			PlayVoice(AliveVoiceManager.VoiceType.EVoiceHeroEnter);
		}
	}

	protected override void OnHeal(float value, float nowHp, float maxHp)
	{
		if (!InBattleField)
		{
			return;
		}
		TDBattleMessageUnitrule voiceUnitRule = AliveVoiceManager.GetVoiceUnitRule(AliveVoiceManager.VoiceType.EVoiceHeal);
		if (!(voiceUnitRule == null) && voiceUnitRule.GetEventParameter().Count >= 0)
		{
			float num = (float)voiceUnitRule.GetEventParameter().get_Item(0) / 10000f;
			float num2 = maxHp - nowHp;
			if (MyMath.Min(value, num2) / maxHp > num)
			{
				PlayVoice(AliveVoiceManager.VoiceType.EVoiceHeal);
			}
		}
	}

	protected override void OnHurt(float value, float nowHp, float maxHp)
	{
		if (!InBattleField)
		{
			return;
		}
		TDBattleMessageUnitrule voiceUnitRule = AliveVoiceManager.GetVoiceUnitRule(AliveVoiceManager.VoiceType.EVoiceGreatHurt);
		if (!(voiceUnitRule == null) && voiceUnitRule.GetEventParameter().Count >= 0)
		{
			float num = (float)voiceUnitRule.GetEventParameter().get_Item(0) / 10000f;
			if (MyMath.Min(value, nowHp) / maxHp > num)
			{
				PlayVoice(AliveVoiceManager.VoiceType.EVoiceGreatHurt);
			}
			else
			{
				PlayVoice(AliveVoiceManager.VoiceType.EVoiceHurt);
			}
		}
	}

	protected override void OnDanger(float value, float nowHp, float maxHp)
	{
		if (!InBattleField)
		{
			return;
		}
		TDBattleMessageUnitrule voiceUnitRule = AliveVoiceManager.GetVoiceUnitRule(AliveVoiceManager.VoiceType.EVoiceInDanger);
		if (!(voiceUnitRule == null) && voiceUnitRule.GetEventParameter().Count >= 1)
		{
			float num = (float)voiceUnitRule.GetEventParameter().get_Item(0) / 10000f;
			if (MyMath.Max(0, nowHp - value) / maxHp < num)
			{
				PlayVoice(AliveVoiceManager.VoiceType.EVoiceInDanger);
			}
		}
	}

	private void OnWeakBreak(ITransmitArgs args)
	{
		PlayVoice(AliveVoiceManager.VoiceType.EVoiceBreak);
	}

	private void OnJump(ITransmitArgs args)
	{
		PlayVoice(AliveVoiceManager.VoiceType.EVoiceJump);
	}

	private void SkillStart(ITransmitArgs args)
	{
		if (!(args is SkillTransmitArgs skillTransmitArgs))
		{
			return;
		}
		if (skillTransmitArgs.slot == 5)
		{
			bool flag = false;
			EntityHandle entityHandle = m_entity.GetEntity<HeroEntity>()?.data?.petEntity;
			if (m_proprietaryKibo != null && entityHandle != null && entityHandle.IsValid())
			{
				flag = m_proprietaryKibo.Contains(entityHandle.entity.data.configId);
			}
			if (flag)
			{
				PlayVoice(AliveVoiceManager.VoiceType.EProprietaryKiboSkill);
			}
			else
			{
				PlayVoice(AliveVoiceManager.VoiceType.ESummonBattle);
			}
		}
		if (skillTransmitArgs.slot == 101 || skillTransmitArgs.slot == 102)
		{
			PlayVoice(AliveVoiceManager.VoiceType.EVoiceEvade);
		}
	}

	private void OnEnterWitchTime(ITransmitArgs args)
	{
		PlayVoice(AliveVoiceManager.VoiceType.EVoiceEnterWitchTime);
	}

	private void OnElementOverMaximum(ITransmitArgs args)
	{
		PlayVoice(AliveVoiceManager.VoiceType.EElementOverMaximum);
	}

	private void OnDischangeHandler(ITransmitArgs args)
	{
		PlayVoice(AliveVoiceManager.VoiceType.EDischargeAble);
	}

	private void OnElementBomb(ITransmitArgs args)
	{
		PlayVoice(AliveVoiceManager.VoiceType.EElementBomb);
	}
}
