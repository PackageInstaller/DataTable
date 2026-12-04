#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class AIReplicationStateComponentSerializer : ComponentSerializer<AIReplicationStateComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 26;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && (float)math.abs(num - num2) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		AICombatSate aICombatSate = (AICombatSate)lhs.ReadInt();
		AICombatSate aICombatSate2 = (AICombatSate)rhs.ReadInt();
		flag = flag && aICombatSate.ValueEquals(aICombatSate2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, aICombatSate, aICombatSate2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		EAnimCombatState eAnimCombatState = (EAnimCombatState)lhs.ReadByte();
		EAnimCombatState eAnimCombatState2 = (EAnimCombatState)rhs.ReadByte();
		flag = flag && eAnimCombatState.ValueEquals(eAnimCombatState2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, eAnimCombatState, eAnimCombatState2);
			return flag;
		}
		EAnimAimState eAnimAimState = (EAnimAimState)lhs.ReadByte();
		EAnimAimState eAnimAimState2 = (EAnimAimState)rhs.ReadByte();
		flag = flag && eAnimAimState.ValueEquals(eAnimAimState2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, eAnimAimState, eAnimAimState2);
			return flag;
		}
		EAISpecialState eAISpecialState = (EAISpecialState)lhs.ReadInt();
		EAISpecialState eAISpecialState2 = (EAISpecialState)rhs.ReadInt();
		flag = flag && eAISpecialState.ValueEquals(eAISpecialState2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, eAISpecialState, eAISpecialState2);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		AIReplicationStateComponent aIReplicationStateComponent = ComponentSerializer<AIReplicationStateComponent>.Cast(lhs);
		AIReplicationStateComponent aIReplicationStateComponent2 = ComponentSerializer<AIReplicationStateComponent>.Cast(rhs);
		if (aIReplicationStateComponent == null || aIReplicationStateComponent2 == null)
		{
			return false;
		}
		bool flag = true && math.abs(aIReplicationStateComponent.CurrentGauge - aIReplicationStateComponent2.CurrentGauge) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && aIReplicationStateComponent.CurrentCombatState.ValueEquals(aIReplicationStateComponent2.CurrentCombatState);
		if (!flag)
		{
			return flag;
		}
		flag = flag && aIReplicationStateComponent.CurrentTargetEntityId.Equals(aIReplicationStateComponent2.CurrentTargetEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && aIReplicationStateComponent.ShieldEnable.Equals(aIReplicationStateComponent2.ShieldEnable);
		if (!flag)
		{
			return flag;
		}
		flag = flag && aIReplicationStateComponent.AISkillGroupItemIds == aIReplicationStateComponent2.AISkillGroupItemIds;
		if (!flag)
		{
			return flag;
		}
		flag = flag && aIReplicationStateComponent.AnimCombatState.ValueEquals(aIReplicationStateComponent2.AnimCombatState);
		if (!flag)
		{
			return flag;
		}
		flag = flag && aIReplicationStateComponent.AnimAimState.ValueEquals(aIReplicationStateComponent2.AnimAimState);
		if (!flag)
		{
			return flag;
		}
		return flag && aIReplicationStateComponent.SpecialState.ValueEquals(aIReplicationStateComponent2.SpecialState);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		AIReplicationStateComponent aIReplicationStateComponent = ComponentSerializer<AIReplicationStateComponent>.Cast(from);
		AIReplicationStateComponent aIReplicationStateComponent2 = ComponentSerializer<AIReplicationStateComponent>.Cast(to);
		if (aIReplicationStateComponent == null || aIReplicationStateComponent2 == null)
		{
			return;
		}
		aIReplicationStateComponent2.CurrentGauge = aIReplicationStateComponent.CurrentGauge;
		aIReplicationStateComponent2.CurrentCombatState = aIReplicationStateComponent.CurrentCombatState;
		aIReplicationStateComponent2.CurrentTargetEntityId = aIReplicationStateComponent.CurrentTargetEntityId;
		aIReplicationStateComponent2.ShieldEnable = aIReplicationStateComponent.ShieldEnable;
		aIReplicationStateComponent2.AISkillGroupItemIds.Clear();
		foreach (int aISkillGroupItemId in aIReplicationStateComponent.AISkillGroupItemIds)
		{
			aIReplicationStateComponent2.AISkillGroupItemIds.Add(aISkillGroupItemId);
		}
		aIReplicationStateComponent2.AISkillGroupItemIds.Version = aIReplicationStateComponent.AISkillGroupItemIds.Version;
		aIReplicationStateComponent2.AnimCombatState = aIReplicationStateComponent.AnimCombatState;
		aIReplicationStateComponent2.AnimAimState = aIReplicationStateComponent.AnimAimState;
		aIReplicationStateComponent2.SpecialState = aIReplicationStateComponent.SpecialState;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		AIReplicationStateComponent aIReplicationStateComponent = ComponentSerializer<AIReplicationStateComponent>.Cast(component);
		if (aIReplicationStateComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt((int)math.round(aIReplicationStateComponent.CurrentGauge * 1000f));
			stream.AddInt((int)aIReplicationStateComponent.CurrentCombatState);
			stream.AddUInt(aIReplicationStateComponent.CurrentTargetEntityId);
			stream.AddValueVersionList(aIReplicationStateComponent.AISkillGroupItemIds);
			stream.AddByte((byte)aIReplicationStateComponent.AnimCombatState);
			stream.AddByte((byte)aIReplicationStateComponent.AnimAimState);
			stream.AddInt((int)aIReplicationStateComponent.SpecialState);
			ulong num = 0uL;
			if (aIReplicationStateComponent.ShieldEnable)
			{
				num |= 1;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		AIReplicationStateComponent aIReplicationStateComponent = ComponentSerializer<AIReplicationStateComponent>.Cast(component);
		if (aIReplicationStateComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		float num = (float)stream.ReadInt() / 1000f;
		if (num != aIReplicationStateComponent.CurrentGauge)
		{
			aIReplicationStateComponent.CurrentGauge = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		AICombatSate aICombatSate = (AICombatSate)stream.ReadInt();
		if (aICombatSate != aIReplicationStateComponent.CurrentCombatState)
		{
			aIReplicationStateComponent.CurrentCombatState = aICombatSate;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != aIReplicationStateComponent.CurrentTargetEntityId)
		{
			aIReplicationStateComponent.CurrentTargetEntityId = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(aIReplicationStateComponent.AISkillGroupItemIds);
		}
		else
		{
			stream.ReadValueVersionList(aIReplicationStateComponent.AISkillGroupItemIds);
		}
		EAnimCombatState eAnimCombatState = (EAnimCombatState)stream.ReadByte();
		if (eAnimCombatState != aIReplicationStateComponent.AnimCombatState)
		{
			aIReplicationStateComponent.AnimCombatState = eAnimCombatState;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		EAnimAimState eAnimAimState = (EAnimAimState)stream.ReadByte();
		if (eAnimAimState != aIReplicationStateComponent.AnimAimState)
		{
			aIReplicationStateComponent.AnimAimState = eAnimAimState;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		EAISpecialState eAISpecialState = (EAISpecialState)stream.ReadInt();
		if (eAISpecialState != aIReplicationStateComponent.SpecialState)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || aIReplicationStateComponent.Has_OnRep_SpecialState))
			{
				aIReplicationStateComponent.OnRep_SpecialState.SaveOldValueParam(aIReplicationStateComponent.SpecialState);
				aIReplicationStateComponent.OnRep_SpecialState.SaveNewValueParam(eAISpecialState);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(aIReplicationStateComponent.OnRep_SpecialState);
			}
			aIReplicationStateComponent.SpecialState = eAISpecialState;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num3 = stream.ReadByte();
		aIReplicationStateComponent.ShieldEnable = (num3 & 1) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
