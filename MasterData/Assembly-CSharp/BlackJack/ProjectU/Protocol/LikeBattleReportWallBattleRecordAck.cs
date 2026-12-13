using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class LikeBattleReportWallBattleRecordAck : IMessage<LikeBattleReportWallBattleRecordAck>, IMessage, IEquatable<LikeBattleReportWallBattleRecordAck>, IDeepCloneable<LikeBattleReportWallBattleRecordAck>
{
	private static readonly MessageParser<LikeBattleReportWallBattleRecordAck> _parser = new MessageParser<LikeBattleReportWallBattleRecordAck>(() => new LikeBattleReportWallBattleRecordAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int InstanceIdFieldNumber = 2;

	private ulong InstanceId_;

	public const int IsLikeFieldNumber = 3;

	private bool IsLike_;

	[DebuggerNonUserCode]
	public static MessageParser<LikeBattleReportWallBattleRecordAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReportWallReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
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
	public bool IsLike
	{
		get
		{
			return IsLike_;
		}
		set
		{
			IsLike_ = value;
		}
	}

	[DebuggerNonUserCode]
	public LikeBattleReportWallBattleRecordAck()
	{
	}

	[DebuggerNonUserCode]
	public LikeBattleReportWallBattleRecordAck(LikeBattleReportWallBattleRecordAck _1)
		: this()
	{
		Result_ = _1.Result_;
		InstanceId_ = _1.InstanceId_;
		IsLike_ = _1.IsLike_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LikeBattleReportWallBattleRecordAck Clone()
	{
		return new LikeBattleReportWallBattleRecordAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as LikeBattleReportWallBattleRecordAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(LikeBattleReportWallBattleRecordAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (IsLike != _1.IsLike)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (IsLike)
		{
			num ^= IsLike.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(InstanceId);
		}
		if (IsLike)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsLike);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (IsLike)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LikeBattleReportWallBattleRecordAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
			}
			if (_1.IsLike)
			{
				IsLike = _1.IsLike;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				InstanceId = _1.ReadUInt64();
				break;
			case 24u:
				IsLike = _1.ReadBool();
				break;
			}
		}
	}
}
