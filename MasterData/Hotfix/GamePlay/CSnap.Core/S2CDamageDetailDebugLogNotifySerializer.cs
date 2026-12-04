#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class S2CDamageDetailDebugLogNotifySerializer : ComponentSerializer<S2CDamageDetailDebugLogNotify>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 171;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		DamageSettlementContext damageSettlementContext = lhs.ReadValueType<DamageSettlementContext>();
		DamageSettlementContext damageSettlementContext2 = rhs.ReadValueType<DamageSettlementContext>();
		flag = flag && damageSettlementContext.ValueEquals(damageSettlementContext2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, damageSettlementContext, damageSettlementContext2);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<BDRaiseDebug>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<BDRaiseDebug>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		S2CDamageDetailDebugLogNotify s2CDamageDetailDebugLogNotify = ComponentSerializer<S2CDamageDetailDebugLogNotify>.Cast(lhs);
		S2CDamageDetailDebugLogNotify s2CDamageDetailDebugLogNotify2 = ComponentSerializer<S2CDamageDetailDebugLogNotify>.Cast(rhs);
		if (s2CDamageDetailDebugLogNotify == null || s2CDamageDetailDebugLogNotify2 == null)
		{
			return false;
		}
		bool flag = true && s2CDamageDetailDebugLogNotify.SettlementContext.ValueEquals(s2CDamageDetailDebugLogNotify2.SettlementContext);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CDamageDetailDebugLogNotify.BDRaiseDebugs == s2CDamageDetailDebugLogNotify2.BDRaiseDebugs;
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CDamageDetailDebugLogNotify.Tags == s2CDamageDetailDebugLogNotify2.Tags;
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CDamageDetailDebugLogNotify.Consumed.Equals(s2CDamageDetailDebugLogNotify2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CDamageDetailDebugLogNotify.RequestFrame.Equals(s2CDamageDetailDebugLogNotify2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CDamageDetailDebugLogNotify.CheckEntityID.Equals(s2CDamageDetailDebugLogNotify2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CDamageDetailDebugLogNotify.CheckKeepFrame.Equals(s2CDamageDetailDebugLogNotify2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CDamageDetailDebugLogNotify.UnDiscard.Equals(s2CDamageDetailDebugLogNotify2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && s2CDamageDetailDebugLogNotify.WaitCheckEntity.Equals(s2CDamageDetailDebugLogNotify2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		S2CDamageDetailDebugLogNotify s2CDamageDetailDebugLogNotify = ComponentSerializer<S2CDamageDetailDebugLogNotify>.Cast(from);
		S2CDamageDetailDebugLogNotify s2CDamageDetailDebugLogNotify2 = ComponentSerializer<S2CDamageDetailDebugLogNotify>.Cast(to);
		if (s2CDamageDetailDebugLogNotify == null || s2CDamageDetailDebugLogNotify2 == null)
		{
			return;
		}
		s2CDamageDetailDebugLogNotify2.SettlementContext = s2CDamageDetailDebugLogNotify.SettlementContext;
		s2CDamageDetailDebugLogNotify2.BDRaiseDebugs.Clear();
		foreach (BDRaiseDebug bDRaiseDebug in s2CDamageDetailDebugLogNotify.BDRaiseDebugs)
		{
			s2CDamageDetailDebugLogNotify2.BDRaiseDebugs.Add(bDRaiseDebug);
		}
		s2CDamageDetailDebugLogNotify2.BDRaiseDebugs.Version = s2CDamageDetailDebugLogNotify.BDRaiseDebugs.Version;
		s2CDamageDetailDebugLogNotify2.Tags.Clear();
		foreach (int tag in s2CDamageDetailDebugLogNotify.Tags)
		{
			s2CDamageDetailDebugLogNotify2.Tags.Add(tag);
		}
		s2CDamageDetailDebugLogNotify2.Tags.Version = s2CDamageDetailDebugLogNotify.Tags.Version;
		s2CDamageDetailDebugLogNotify2.Consumed = s2CDamageDetailDebugLogNotify.Consumed;
		s2CDamageDetailDebugLogNotify2.RequestFrame = s2CDamageDetailDebugLogNotify.RequestFrame;
		s2CDamageDetailDebugLogNotify2.CheckEntityID = s2CDamageDetailDebugLogNotify.CheckEntityID;
		s2CDamageDetailDebugLogNotify2.CheckKeepFrame = s2CDamageDetailDebugLogNotify.CheckKeepFrame;
		s2CDamageDetailDebugLogNotify2.UnDiscard = s2CDamageDetailDebugLogNotify.UnDiscard;
		s2CDamageDetailDebugLogNotify2.WaitCheckEntity = s2CDamageDetailDebugLogNotify.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		S2CDamageDetailDebugLogNotify s2CDamageDetailDebugLogNotify = ComponentSerializer<S2CDamageDetailDebugLogNotify>.Cast(component);
		if (s2CDamageDetailDebugLogNotify != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddValueType(s2CDamageDetailDebugLogNotify.SettlementContext);
			stream.AddValueVersionList(s2CDamageDetailDebugLogNotify.BDRaiseDebugs);
			stream.AddValueVersionList(s2CDamageDetailDebugLogNotify.Tags);
			stream.AddUInt(s2CDamageDetailDebugLogNotify.RequestFrame);
			stream.AddUInt(s2CDamageDetailDebugLogNotify.CheckEntityID);
			stream.AddUInt(s2CDamageDetailDebugLogNotify.CheckKeepFrame);
			ulong num = 0uL;
			if (s2CDamageDetailDebugLogNotify.Consumed)
			{
				num |= 1;
			}
			if (s2CDamageDetailDebugLogNotify.UnDiscard)
			{
				num |= 2;
			}
			if (s2CDamageDetailDebugLogNotify.WaitCheckEntity)
			{
				num |= 4;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		S2CDamageDetailDebugLogNotify s2CDamageDetailDebugLogNotify = ComponentSerializer<S2CDamageDetailDebugLogNotify>.Cast(component);
		if (s2CDamageDetailDebugLogNotify == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		DamageSettlementContext damageSettlementContext = stream.ReadValueType<DamageSettlementContext>();
		if (!damageSettlementContext.ValueEquals(s2CDamageDetailDebugLogNotify.SettlementContext))
		{
			s2CDamageDetailDebugLogNotify.SettlementContext = damageSettlementContext;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(s2CDamageDetailDebugLogNotify.BDRaiseDebugs);
		}
		else
		{
			stream.ReadValueVersionList(s2CDamageDetailDebugLogNotify.BDRaiseDebugs);
		}
		if (flag)
		{
			stream.ReadValueVersionList(s2CDamageDetailDebugLogNotify.Tags);
		}
		else
		{
			stream.ReadValueVersionList(s2CDamageDetailDebugLogNotify.Tags);
		}
		uint num = stream.ReadUInt();
		if (num != s2CDamageDetailDebugLogNotify.RequestFrame)
		{
			s2CDamageDetailDebugLogNotify.RequestFrame = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != s2CDamageDetailDebugLogNotify.CheckEntityID)
		{
			s2CDamageDetailDebugLogNotify.CheckEntityID = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != s2CDamageDetailDebugLogNotify.CheckKeepFrame)
		{
			s2CDamageDetailDebugLogNotify.CheckKeepFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		s2CDamageDetailDebugLogNotify.Consumed = (num4 & 1) != 0;
		s2CDamageDetailDebugLogNotify.UnDiscard = (num4 & 2) != 0;
		s2CDamageDetailDebugLogNotify.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
