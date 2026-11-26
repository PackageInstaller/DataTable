using Azur.Core.MMap;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(16)]
public class BoardCastElement : BaseElement
{
	private ElementBoardCastEventType m_eventType;

	private int m_eventValue;

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		return true;
	}

	public override void Execute()
	{
		OnBoardCastEventTarget(p_executor);
		base.Execute();
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		ConfigTBoardCastElementParams configTBoardCastElementParams = param.ReadAs<ConfigTBoardCastElementParams>();
		ParseBase(configTBoardCastElementParams, source, verifyInfo);
		ConfigTBoardCastElementParams configTBoardCastElementParams2 = configTBoardCastElementParams;
		m_eventType = configTBoardCastElementParams2.eventType;
		m_eventValue = configTBoardCastElementParams2.eventValue;
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		BoardCastElement obj = element as BoardCastElement;
		obj.m_eventType = m_eventType;
		obj.m_eventValue = m_eventValue;
	}

	protected override void OnReset_Internal()
	{
		m_eventType = ElementBoardCastEventType.None;
		m_eventValue = 0;
	}

	private void OnBoardCastEventTarget(EntityHandle target)
	{
		if (target != null && target.IsValid() && m_eventType == ElementBoardCastEventType.CastHitTarget)
		{
			CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
			e.intArg = skillId;
			e.entityId = p_executeData.entityId;
			ExternalManager.DispatchEvent(EExternalEventType.BoardCastElement, e);
			ClassManager.Free(e);
		}
	}
}
