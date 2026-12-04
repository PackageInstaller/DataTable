#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class ClientAntiCheatStateReliable_WEAPONSerializer : ComponentSerializer<ClientAntiCheatStateReliable_WEAPON>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 66;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		WEAPONCheatData wEAPONCheatData = lhs.ReadValueType<WEAPONCheatData>();
		WEAPONCheatData wEAPONCheatData2 = rhs.ReadValueType<WEAPONCheatData>();
		flag = flag && wEAPONCheatData.ValueEquals(wEAPONCheatData2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, wEAPONCheatData, wEAPONCheatData2);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		ClientAntiCheatStateReliable_WEAPON clientAntiCheatStateReliable_WEAPON = ComponentSerializer<ClientAntiCheatStateReliable_WEAPON>.Cast(lhs);
		ClientAntiCheatStateReliable_WEAPON clientAntiCheatStateReliable_WEAPON2 = ComponentSerializer<ClientAntiCheatStateReliable_WEAPON>.Cast(rhs);
		if (clientAntiCheatStateReliable_WEAPON == null || clientAntiCheatStateReliable_WEAPON2 == null)
		{
			return false;
		}
		bool flag = true && clientAntiCheatStateReliable_WEAPON.CheatedFireIndices == clientAntiCheatStateReliable_WEAPON2.CheatedFireIndices;
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_WEAPON.CheatData.ValueEquals(clientAntiCheatStateReliable_WEAPON2.CheatData);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_WEAPON.PlayerEntityID.Equals(clientAntiCheatStateReliable_WEAPON2.PlayerEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_WEAPON.CurRoleEntityID.Equals(clientAntiCheatStateReliable_WEAPON2.CurRoleEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_WEAPON.ANTICHEATEVENTTYPE.Equals(clientAntiCheatStateReliable_WEAPON2.ANTICHEATEVENTTYPE);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_WEAPON.Consumed.Equals(clientAntiCheatStateReliable_WEAPON2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_WEAPON.RequestFrame.Equals(clientAntiCheatStateReliable_WEAPON2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_WEAPON.CheckEntityID.Equals(clientAntiCheatStateReliable_WEAPON2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_WEAPON.CheckKeepFrame.Equals(clientAntiCheatStateReliable_WEAPON2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_WEAPON.UnDiscard.Equals(clientAntiCheatStateReliable_WEAPON2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && clientAntiCheatStateReliable_WEAPON.WaitCheckEntity.Equals(clientAntiCheatStateReliable_WEAPON2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ClientAntiCheatStateReliable_WEAPON clientAntiCheatStateReliable_WEAPON = ComponentSerializer<ClientAntiCheatStateReliable_WEAPON>.Cast(from);
		ClientAntiCheatStateReliable_WEAPON clientAntiCheatStateReliable_WEAPON2 = ComponentSerializer<ClientAntiCheatStateReliable_WEAPON>.Cast(to);
		if (clientAntiCheatStateReliable_WEAPON == null || clientAntiCheatStateReliable_WEAPON2 == null)
		{
			return;
		}
		clientAntiCheatStateReliable_WEAPON2.CheatedFireIndices.Clear();
		foreach (int cheatedFireIndex in clientAntiCheatStateReliable_WEAPON.CheatedFireIndices)
		{
			clientAntiCheatStateReliable_WEAPON2.CheatedFireIndices.Add(cheatedFireIndex);
		}
		clientAntiCheatStateReliable_WEAPON2.CheatedFireIndices.Version = clientAntiCheatStateReliable_WEAPON.CheatedFireIndices.Version;
		clientAntiCheatStateReliable_WEAPON2.CheatData = clientAntiCheatStateReliable_WEAPON.CheatData;
		clientAntiCheatStateReliable_WEAPON2.PlayerEntityID = clientAntiCheatStateReliable_WEAPON.PlayerEntityID;
		clientAntiCheatStateReliable_WEAPON2.CurRoleEntityID = clientAntiCheatStateReliable_WEAPON.CurRoleEntityID;
		clientAntiCheatStateReliable_WEAPON2.ANTICHEATEVENTTYPE = clientAntiCheatStateReliable_WEAPON.ANTICHEATEVENTTYPE;
		clientAntiCheatStateReliable_WEAPON2.Consumed = clientAntiCheatStateReliable_WEAPON.Consumed;
		clientAntiCheatStateReliable_WEAPON2.RequestFrame = clientAntiCheatStateReliable_WEAPON.RequestFrame;
		clientAntiCheatStateReliable_WEAPON2.CheckEntityID = clientAntiCheatStateReliable_WEAPON.CheckEntityID;
		clientAntiCheatStateReliable_WEAPON2.CheckKeepFrame = clientAntiCheatStateReliable_WEAPON.CheckKeepFrame;
		clientAntiCheatStateReliable_WEAPON2.UnDiscard = clientAntiCheatStateReliable_WEAPON.UnDiscard;
		clientAntiCheatStateReliable_WEAPON2.WaitCheckEntity = clientAntiCheatStateReliable_WEAPON.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ClientAntiCheatStateReliable_WEAPON clientAntiCheatStateReliable_WEAPON = ComponentSerializer<ClientAntiCheatStateReliable_WEAPON>.Cast(component);
		if (clientAntiCheatStateReliable_WEAPON != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddValueVersionList(clientAntiCheatStateReliable_WEAPON.CheatedFireIndices);
			stream.AddValueType(clientAntiCheatStateReliable_WEAPON.CheatData);
			stream.AddUInt(clientAntiCheatStateReliable_WEAPON.PlayerEntityID);
			stream.AddUInt(clientAntiCheatStateReliable_WEAPON.CurRoleEntityID);
			stream.AddUInt(clientAntiCheatStateReliable_WEAPON.ANTICHEATEVENTTYPE);
			stream.AddUInt(clientAntiCheatStateReliable_WEAPON.RequestFrame);
			stream.AddUInt(clientAntiCheatStateReliable_WEAPON.CheckEntityID);
			stream.AddUInt(clientAntiCheatStateReliable_WEAPON.CheckKeepFrame);
			ulong num = 0uL;
			if (clientAntiCheatStateReliable_WEAPON.Consumed)
			{
				num |= 1;
			}
			if (clientAntiCheatStateReliable_WEAPON.UnDiscard)
			{
				num |= 2;
			}
			if (clientAntiCheatStateReliable_WEAPON.WaitCheckEntity)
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
		ClientAntiCheatStateReliable_WEAPON clientAntiCheatStateReliable_WEAPON = ComponentSerializer<ClientAntiCheatStateReliable_WEAPON>.Cast(component);
		if (clientAntiCheatStateReliable_WEAPON == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		if (flag)
		{
			stream.ReadValueVersionList(clientAntiCheatStateReliable_WEAPON.CheatedFireIndices);
		}
		else
		{
			stream.ReadValueVersionList(clientAntiCheatStateReliable_WEAPON.CheatedFireIndices);
		}
		WEAPONCheatData wEAPONCheatData = stream.ReadValueType<WEAPONCheatData>();
		if (!wEAPONCheatData.ValueEquals(clientAntiCheatStateReliable_WEAPON.CheatData))
		{
			clientAntiCheatStateReliable_WEAPON.CheatData = wEAPONCheatData;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != clientAntiCheatStateReliable_WEAPON.PlayerEntityID)
		{
			clientAntiCheatStateReliable_WEAPON.PlayerEntityID = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != clientAntiCheatStateReliable_WEAPON.CurRoleEntityID)
		{
			clientAntiCheatStateReliable_WEAPON.CurRoleEntityID = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != clientAntiCheatStateReliable_WEAPON.ANTICHEATEVENTTYPE)
		{
			clientAntiCheatStateReliable_WEAPON.ANTICHEATEVENTTYPE = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != clientAntiCheatStateReliable_WEAPON.RequestFrame)
		{
			clientAntiCheatStateReliable_WEAPON.RequestFrame = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != clientAntiCheatStateReliable_WEAPON.CheckEntityID)
		{
			clientAntiCheatStateReliable_WEAPON.CheckEntityID = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != clientAntiCheatStateReliable_WEAPON.CheckKeepFrame)
		{
			clientAntiCheatStateReliable_WEAPON.CheckKeepFrame = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		clientAntiCheatStateReliable_WEAPON.Consumed = (num7 & 1) != 0;
		clientAntiCheatStateReliable_WEAPON.UnDiscard = (num7 & 2) != 0;
		clientAntiCheatStateReliable_WEAPON.WaitCheckEntity = (num7 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
