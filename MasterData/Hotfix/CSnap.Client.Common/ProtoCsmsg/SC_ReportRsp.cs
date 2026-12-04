using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_ReportRsp : IMessage<SC_ReportRsp>, IMessage, IEquatable<SC_ReportRsp>, IDeepCloneable<SC_ReportRsp>
{
	private static readonly MessageParser<SC_ReportRsp> _parser = new MessageParser<SC_ReportRsp>(() => new SC_ReportRsp());

	private UnknownFieldSet _unknownFields;

	public const int ErrCodeFieldNumber = 1;

	private int errCode_;

	public const int TargetUidFieldNumber = 2;

	private uint targetUid_;

	public const int ReportReasonFieldNumber = 3;

	private uint reportReason_;

	public const int ModelIdFieldNumber = 5;

	private uint modelId_;

	public const int BattleIdFieldNumber = 6;

	private uint battleId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_ReportRsp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ReportReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrCode
	{
		get
		{
			return errCode_;
		}
		set
		{
			errCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint TargetUid
	{
		get
		{
			return targetUid_;
		}
		set
		{
			targetUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ReportReason
	{
		get
		{
			return reportReason_;
		}
		set
		{
			reportReason_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ModelId
	{
		get
		{
			return modelId_;
		}
		set
		{
			modelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BattleId
	{
		get
		{
			return battleId_;
		}
		set
		{
			battleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_ReportRsp()
	{
	}

	[DebuggerNonUserCode]
	public SC_ReportRsp(SC_ReportRsp other)
		: this()
	{
		errCode_ = other.errCode_;
		targetUid_ = other.targetUid_;
		reportReason_ = other.reportReason_;
		modelId_ = other.modelId_;
		battleId_ = other.battleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ReportRsp Clone()
	{
		return new SC_ReportRsp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ReportRsp);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ReportRsp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrCode != other.ErrCode)
		{
			return false;
		}
		if (TargetUid != other.TargetUid)
		{
			return false;
		}
		if (ReportReason != other.ReportReason)
		{
			return false;
		}
		if (ModelId != other.ModelId)
		{
			return false;
		}
		if (BattleId != other.BattleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrCode != 0)
		{
			num ^= ErrCode.GetHashCode();
		}
		if (TargetUid != 0)
		{
			num ^= TargetUid.GetHashCode();
		}
		if (ReportReason != 0)
		{
			num ^= ReportReason.GetHashCode();
		}
		if (ModelId != 0)
		{
			num ^= ModelId.GetHashCode();
		}
		if (BattleId != 0)
		{
			num ^= BattleId.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (ErrCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrCode);
		}
		if (TargetUid != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(TargetUid);
		}
		if (ReportReason != 0)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(ReportReason);
		}
		if (ModelId != 0)
		{
			output.WriteRawTag(40);
			output.WriteUInt32(ModelId);
		}
		if (BattleId != 0)
		{
			output.WriteRawTag(48);
			output.WriteUInt32(BattleId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ErrCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrCode);
		}
		if (TargetUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(TargetUid);
		}
		if (ReportReason != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ReportReason);
		}
		if (ModelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ModelId);
		}
		if (BattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BattleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ReportRsp other)
	{
		if (other != null)
		{
			if (other.ErrCode != 0)
			{
				ErrCode = other.ErrCode;
			}
			if (other.TargetUid != 0)
			{
				TargetUid = other.TargetUid;
			}
			if (other.ReportReason != 0)
			{
				ReportReason = other.ReportReason;
			}
			if (other.ModelId != 0)
			{
				ModelId = other.ModelId;
			}
			if (other.BattleId != 0)
			{
				BattleId = other.BattleId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				ErrCode = input.ReadInt32();
				break;
			case 16u:
				TargetUid = input.ReadUInt32();
				break;
			case 24u:
				ReportReason = input.ReadUInt32();
				break;
			case 40u:
				ModelId = input.ReadUInt32();
				break;
			case 48u:
				BattleId = input.ReadUInt32();
				break;
			}
		}
	}
}
