using Azur.Core.MMap;
using Gameplay.Modules.BigWorld.Core.Enum;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(16)]
public class FreezeFrameElement : BaseElement
{
	private bool m_freezeSource;

	private bool m_freezeTarget;

	private bool m_freezeBullet;

	private bool m_stopHitEffect;

	private bool m_stopSourceEffect;

	private int m_frameCount;

	private bool m_stopEffect;

	private int interpolateFrameCount;

	private MyCurve m_timeScaleCurve;

	private bool m_freezeSourceIgnoreGlobalScale;

	private bool m_freezeTargetIgnoreGlobalScale;

	private bool isMainControl;

	public override bool BeforeExecute()
	{
		EEntityBackgroundState eEntityBackgroundState = p_attacker.GetData<AliveData>()?.GetBackgroundState() ?? EEntityBackgroundState.None;
		isMainControl = eEntityBackgroundState == EEntityBackgroundState.Controlling;
		if (eEntityBackgroundState != EEntityBackgroundState.Controlling)
		{
			return false;
		}
		return base.BeforeExecute();
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (isMainControl)
		{
			AliveData data = p_attacker.GetData<AliveData>();
			if (data == null || data.GetBackgroundState() != EEntityBackgroundState.Controlling)
			{
				free = true;
			}
		}
	}

	public override void PreRemoteExecute()
	{
		base.ExecuteEffect();
		EnterFreezeFrame();
		base.PreRemoteExecute();
	}

	public override void ExecuteEffect()
	{
		if (!p_attacker.GetEntity<AliveEntity>().data.isMainControl || !isRemote)
		{
			base.ExecuteEffect();
			EnterFreezeFrame();
		}
	}

	private void EnterFreezeFrame()
	{
		if (m_freezeSource)
		{
			SkillUtility.EnterFreezeFrame(m_frameCount, m_stopSourceEffect, stopHitEffect: true, p_attackerData, m_timeScaleCurve, interpolateFrameCount, m_freezeSourceIgnoreGlobalScale);
		}
		if (m_freezeTarget)
		{
			SkillUtility.EnterFreezeFrame(m_frameCount, m_stopEffect, m_stopHitEffect, p_executeData, m_timeScaleCurve, -1, m_freezeTargetIgnoreGlobalScale);
		}
		if (m_freezeBullet)
		{
			Entity entity = p_creator.entity;
			if (entity != null && entity.data is BulletData data)
			{
				SkillUtility.EnterFreezeFrame(m_frameCount, m_stopEffect, m_stopHitEffect, data, m_timeScaleCurve);
			}
		}
	}

	public override void Combine(IElement element)
	{
		base.Combine(element);
		element.Execute();
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		ConfigTFreezeFrameElementParams configTFreezeFrameElementParams = param.ReadAs<ConfigTFreezeFrameElementParams>();
		ParseBase(configTFreezeFrameElementParams, source, verifyInfo);
		ConfigTFreezeFrameElementParams configTFreezeFrameElementParams2 = configTFreezeFrameElementParams;
		m_frameCount = configTFreezeFrameElementParams2.freezeFrameCount;
		m_freezeSource = configTFreezeFrameElementParams2.freezeSource;
		m_freezeTarget = configTFreezeFrameElementParams2.freezeTarget;
		m_freezeBullet = configTFreezeFrameElementParams2.freezeBullet;
		m_stopEffect = configTFreezeFrameElementParams2.freezeEffect;
		interpolateFrameCount = configTFreezeFrameElementParams2.interpolateFrameCount;
		m_stopHitEffect = configTFreezeFrameElementParams2.freezeHitEffect;
		m_stopSourceEffect = configTFreezeFrameElementParams2.freezeSourceffect;
		m_timeScaleCurve = configTFreezeFrameElementParams2.timeScaleCurve.ToMyCurve();
		m_freezeSourceIgnoreGlobalScale = configTFreezeFrameElementParams2.freezeSourceIgnoreGlobalScale;
		m_freezeTargetIgnoreGlobalScale = configTFreezeFrameElementParams2.freezeSourceIgnoreGlobalScale;
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		FreezeFrameElement obj = element as FreezeFrameElement;
		obj.m_frameCount = m_frameCount;
		obj.m_freezeSource = m_freezeSource;
		obj.m_freezeTarget = m_freezeTarget;
		obj.m_freezeBullet = m_freezeBullet;
		obj.m_stopEffect = m_stopEffect;
		obj.interpolateFrameCount = interpolateFrameCount;
		obj.m_stopHitEffect = m_stopHitEffect;
		obj.m_stopSourceEffect = m_stopSourceEffect;
		obj.m_timeScaleCurve = m_timeScaleCurve;
		obj.m_freezeSourceIgnoreGlobalScale = m_freezeSourceIgnoreGlobalScale;
		obj.m_freezeTargetIgnoreGlobalScale = m_freezeTargetIgnoreGlobalScale;
	}

	protected override void OnReset_Internal()
	{
		isMainControl = false;
	}
}
