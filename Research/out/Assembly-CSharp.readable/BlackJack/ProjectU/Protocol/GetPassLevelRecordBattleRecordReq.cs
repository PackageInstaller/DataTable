using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetPassLevelRecordBattleRecordReq : IMessage<GetPassLevelRecordBattleRecordReq>, IMessage, IEquatable<GetPassLevelRecordBattleRecordReq>, IDeepCloneable<GetPassLevelRecordBattleRecordReq>
{
	private static readonly MessageParser<GetPassLevelRecordBattleRecordReq> _parser = new MessageParser<GetPassLevelRecordBattleRecordReq>(() => new GetPassLevelRecordBattleRecordReq());

	private UnknownFieldSet _unknownFields;

	public const int BattleTypeFieldNumber = 1;

	private int BattleType_;

	public const int BattleSceneIdFieldNumber = 2;

	private int BattleSceneId_;

	public const int InstanceIdFieldNumber = 3;

	private ulong InstanceId_;

	[DebuggerNonUserCode]
	public static MessageParser<GetPassLevelRecordBattleRecordReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PassLevelRecordReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BattleType
	{
		get
		{
			return BattleType_;
		}
		set
		{
			BattleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GetPassLevelRecordBattleRecordReq()
	{
	}

	[DebuggerNonUserCode]
	public GetPassLevelRecordBattleRecordReq(GetPassLevelRecordBattleRecordReq p1)
		: this()
	{
		BattleType_ = p1.BattleType_;
		BattleSceneId_ = p1.BattleSceneId_;
		InstanceId_ = p1.InstanceId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetPassLevelRecordBattleRecordReq Clone()
	{
		return new GetPassLevelRecordBattleRecordReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GetPassLevelRecordBattleRecordReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetPassLevelRecordBattleRecordReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BattleType != p1.BattleType)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream p1)
	{
		if (BattleType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(BattleType);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattleSceneId);
		}
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteUInt64(InstanceId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetPassLevelRecordBattleRecordReq p1)
	{
		if (p1 != null)
		{
			if (p1.BattleType != 0)
			{
				BattleType = p1.BattleType;
			}
			if (p1.BattleSceneId != 0)
			{
				BattleSceneId = p1.BattleSceneId;
			}
			if (p1.InstanceId != 0L)
			{
				InstanceId = p1.InstanceId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				BattleType = p1.ReadInt32();
				break;
			case 16u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 24u:
				InstanceId = p1.ReadUInt64();
				break;
			}
		}
	}
}
