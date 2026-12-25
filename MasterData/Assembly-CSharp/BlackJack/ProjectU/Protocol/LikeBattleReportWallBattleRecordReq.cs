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
	public LikeBattleReportWallBattleRecordReq(LikeBattleReportWallBattleRecordReq p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		IsLike_ = p1.IsLike_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LikeBattleReportWallBattleRecordReq Clone()
	{
		return new LikeBattleReportWallBattleRecordReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as LikeBattleReportWallBattleRecordReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(LikeBattleReportWallBattleRecordReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (IsLike != p1.IsLike)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(InstanceId);
		}
		if (IsLike)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsLike);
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
	public void MergeFrom(LikeBattleReportWallBattleRecordReq p1)
	{
		if (p1 != null)
		{
			if (p1.InstanceId != 0L)
			{
				InstanceId = p1.InstanceId;
			}
			if (p1.IsLike)
			{
				IsLike = p1.IsLike;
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
				InstanceId = p1.ReadUInt64();
				break;
			case 16u:
				IsLike = p1.ReadBool();
				break;
			}
		}
	}
}
