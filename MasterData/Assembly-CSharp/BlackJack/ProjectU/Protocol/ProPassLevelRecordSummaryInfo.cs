using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPassLevelRecordSummaryInfo : IMessage<ProPassLevelRecordSummaryInfo>, IMessage, IEquatable<ProPassLevelRecordSummaryInfo>, IDeepCloneable<ProPassLevelRecordSummaryInfo>
{
	private static readonly MessageParser<ProPassLevelRecordSummaryInfo> _parser = new MessageParser<ProPassLevelRecordSummaryInfo>(() => new ProPassLevelRecordSummaryInfo());

	private UnknownFieldSet _unknownFields;

	public const int TurnCountFieldNumber = 1;

	private int TurnCount_;

	public const int BattlePowerFieldNumber = 2;

	private int BattlePower_;

	public const int CharInfoListFieldNumber = 3;

	private static readonly FieldCodec<ProPassLevelRecordCharInfo> _repeated_CharInfoList_codec = FieldCodec.ForMessage(26u, ProPassLevelRecordCharInfo.Parser);

	private readonly RepeatedField<ProPassLevelRecordCharInfo> CharInfoList_ = new RepeatedField<ProPassLevelRecordCharInfo>();

	public const int InstanceIdFieldNumber = 4;

	private ulong InstanceId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPassLevelRecordSummaryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PassLevelRecordReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TurnCount
	{
		get
		{
			return TurnCount_;
		}
		set
		{
			TurnCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattlePower
	{
		get
		{
			return BattlePower_;
		}
		set
		{
			BattlePower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPassLevelRecordCharInfo> CharInfoList => CharInfoList_;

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
	public ProPassLevelRecordSummaryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPassLevelRecordSummaryInfo(ProPassLevelRecordSummaryInfo p1)
		: this()
	{
		TurnCount_ = p1.TurnCount_;
		BattlePower_ = p1.BattlePower_;
		CharInfoList_ = p1.CharInfoList_.Clone();
		InstanceId_ = p1.InstanceId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPassLevelRecordSummaryInfo Clone()
	{
		return new ProPassLevelRecordSummaryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPassLevelRecordSummaryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPassLevelRecordSummaryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TurnCount != p1.TurnCount)
		{
			return false;
		}
		if (BattlePower != p1.BattlePower)
		{
			return false;
		}
		if (!CharInfoList_.Equals(p1.CharInfoList_))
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
		if (TurnCount != 0)
		{
			num ^= TurnCount.GetHashCode();
		}
		if (BattlePower != 0)
		{
			num ^= BattlePower.GetHashCode();
		}
		num ^= CharInfoList_.GetHashCode();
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
		if (TurnCount != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TurnCount);
		}
		if (BattlePower != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattlePower);
		}
		CharInfoList_.WriteTo(p1, _repeated_CharInfoList_codec);
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(32);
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
		if (TurnCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TurnCount);
		}
		if (BattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattlePower);
		}
		num += CharInfoList_.CalculateSize(_repeated_CharInfoList_codec);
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
	public void MergeFrom(ProPassLevelRecordSummaryInfo p1)
	{
		if (p1 != null)
		{
			if (p1.TurnCount != 0)
			{
				TurnCount = p1.TurnCount;
			}
			if (p1.BattlePower != 0)
			{
				BattlePower = p1.BattlePower;
			}
			CharInfoList_.Add(p1.CharInfoList_);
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
				TurnCount = p1.ReadInt32();
				break;
			case 16u:
				BattlePower = p1.ReadInt32();
				break;
			case 26u:
				CharInfoList_.AddEntriesFrom(p1, _repeated_CharInfoList_codec);
				break;
			case 32u:
				InstanceId = p1.ReadUInt64();
				break;
			}
		}
	}
}
