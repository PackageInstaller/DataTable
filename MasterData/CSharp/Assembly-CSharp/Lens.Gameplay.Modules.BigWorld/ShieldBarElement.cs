using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class ShieldBarElement : BaseElement
{
	private bool m_isAdd;

	private int m_id;

	private AliveEntity m_currentEntity;

	private float m_tickTime;

	public int shieldElementid;

	private ConfigTShieldBarElementParams realConfig;

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		return true;
	}

	public void SetShieldBar()
	{
		m_tickTime = 0f;
		_ = BattleConfigManager.elementFormulaConfig;
		m_currentEntity = p_executor.GetEntity<AliveEntity>();
		_ = m_currentEntity.data;
		m_effectExecutorHandler = m_currentEntity.BindHandle;
		m_isAdd = true;
		ConfigTShieldBarElementParams configTShieldBarElementParams = realConfig;
		shieldElementid = configTShieldBarElementParams.shieldElementid;
		totalTime = configTShieldBarElementParams.shieldBarExistTime;
		RegisterShieldHud();
		UpdateShieldBar();
	}

	private void UpdateShieldBar()
	{
		ShieldHPBarChangeArgs shieldHPBarChangeArgs = new ShieldHPBarChangeArgs();
		shieldHPBarChangeArgs.attackEntity = attacker.GetEntity<AliveEntity>().data.entityId;
		shieldHPBarChangeArgs.executorEntity = executor.GetEntity<AliveEntity>().data.entityId;
		shieldHPBarChangeArgs.elementId = shieldElementid;
		shieldHPBarChangeArgs.current = executor.GetEntity<AliveEntity>().data.aliveProperty.GetShieldHP(shieldElementid);
		shieldHPBarChangeArgs.max = executor.GetEntity<AliveEntity>().data.aliveProperty.GetShieldMaxHp(shieldElementid);
		shieldHPBarChangeArgs.remainTime = totalTime - duration;
		executor.GetEntity<AliveEntity>().Transmit(ETransmitType.ShieldHPChange, shieldHPBarChangeArgs);
	}

	private void RegisterShieldHud()
	{
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.SheldBar);
		FloatBarToken floatBarToken = ClassManager.Get<FloatBarToken>();
		floatBarToken.owner = executor;
		floatBarToken.current = executor.GetEntity<AliveEntity>().data.aliveProperty.GetShieldHP(shieldElementid);
		floatBarToken.max = executor.GetEntity<AliveEntity>().data.aliveProperty.GetShieldMaxHp(shieldElementid);
		commonArgs.SetValue("userToken", (WorldHudDefine.IUserTokenData)floatBarToken);
		executor.GetEntity<AliveEntity>().Transmit(ETransmitType.RegisterHud, commonArgs);
		commonArgs.Free();
		TimerMgr.instance.Once((float d) =>
		{
			CommonArgs commonArgs2 = PoolManager.Instance.FastGet<CommonArgs>();
			commonArgs2.SetValue("hudType", WorldHudDefine.EWorldHudType.SheldBar);
			executor?.GetEntity<AliveEntity>()?.Transmit(ETransmitType.UnRegisterHud, commonArgs2);
		}, totalTime);
	}

	public override void Execute()
	{
		SetShieldBar();
		base.Execute();
	}

	public override void RemoteExecute()
	{
		base.RemoteExecute();
		SetShieldBar();
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		m_tickTime += deltaTime;
		if (m_tickTime > 0.1f)
		{
			UpdateShieldBar();
		}
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		realConfig = param.ReadAs<ConfigTShieldBarElementParams>();
		ParseBase(realConfig, source, verifyInfo);
		ConfigTShieldBarElementParams configTShieldBarElementParams = realConfig;
		isLasting = true;
		shieldElementid = configTShieldBarElementParams.shieldElementid;
	}

	protected override void OnInitTotalTime()
	{
		totalTime = realConfig.shieldBarExistTime;
	}

	public override void Combine(IElement element)
	{
		base.Combine(element);
		if (element.endTime > endTime)
		{
			totalTime = duration + element.totalTime;
		}
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		(element as ShieldBarElement).realConfig = realConfig;
	}

	public override void CollectAttributeEntries(List<AttributeEntry> attributeEntries)
	{
		base.CollectAttributeEntries(attributeEntries);
		AttributeEntry attributeEntry = ProtoFactory.Get<AttributeEntry>();
		attributeEntry.key = 0;
		attributeEntry.i32Value = m_id;
	}

	public override void OverrideAttributeEntries(List<AttributeEntry> attributeEntries)
	{
		base.OverrideAttributeEntries(attributeEntries);
		foreach (AttributeEntry attributeEntry in attributeEntries)
		{
			if (attributeEntry.key == 0)
			{
				m_id = attributeEntry.i32Value;
			}
		}
	}

	protected override void OnReset_Internal()
	{
		totalTime = 0f;
		m_currentEntity = null;
		realConfig = default;
	}

	protected override void OnRemoteReset_Internal()
	{
		totalTime = 0f;
		m_currentEntity = null;
	}
}
