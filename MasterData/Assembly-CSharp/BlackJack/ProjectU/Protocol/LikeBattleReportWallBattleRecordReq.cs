using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class LikeBattleReportWallBattleRecordReq : IMessage<LikeBattleReportWallBattleRecordReq>, IMessage, IEquatable<LikeBattleReportWallBattleRecordReq>, IDeepCloneable<LikeBattleReportWallBattleRecordReq>
{
	private static readonly MessageParser<LikeBattleReportWallBattleRecordReq> _parser = new MessageParser<LikeBattleReportWallBattleRecordReq>(() => new LikeBattleReportWallBattleRecordReq());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int IsLikeFieldNumber = 2;

	private bool IsLike_;

	[DebuggerNonUserCode]
	public static MessageParser<LikeBattleReportWallBattleRecordReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReportWallReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public LikeBattleReportWallBattleRecordReq()
	{
	}

	[DebuggerNonUserCode]
	public LikeBattleReportWallBattleRecordReq(LikeBattleReportWallBattleRecordReq _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		IsLike_ = _1.IsLike_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LikeBattleReportWallBattleRecordReq Clone()
	{
		return new LikeBattleReportWallBattleRecordReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as LikeBattleReportWallBattleRecordReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(LikeBattleReportWallBattleRecordReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(InstanceId);
		}
		if (IsLike)
		{
			_1.WriteRawTag(16);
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
	public void MergeFrom(LikeBattleReportWallBattleRecordReq _1)
	{
		if (_1 != null)
		{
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
				InstanceId = _1.ReadUInt64();
				break;
			case 16u:
				IsLike = _1.ReadBool();
				break;
			}
		}
	}
}
