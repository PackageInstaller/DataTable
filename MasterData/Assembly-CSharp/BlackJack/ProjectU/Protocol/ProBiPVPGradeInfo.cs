using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBiPVPGradeInfo : IMessage<ProBiPVPGradeInfo>, IMessage, IEquatable<ProBiPVPGradeInfo>, IDeepCloneable<ProBiPVPGradeInfo>
{
	private static readonly MessageParser<ProBiPVPGradeInfo> _parser = new MessageParser<ProBiPVPGradeInfo>(() => new ProBiPVPGradeInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int AdjustmentFieldNumber = 2;

	private int Adjustment_;

	public const int BiRoundInfosFieldNumber = 3;

	private static readonly FieldCodec<ProBiPVPRoudInfo> _repeated_BiRoundInfos_codec = FieldCodec.ForMessage(26u, ProBiPVPRoudInfo.Parser);

	private readonly RepeatedField<ProBiPVPRoudInfo> BiRoundInfos_ = new RepeatedField<ProBiPVPRoudInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBiPVPGradeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(48);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Adjustment
	{
		get
		{
			return Adjustment_;
		}
		set
		{
			Adjustment_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBiPVPRoudInfo> BiRoundInfos => BiRoundInfos_;

	[DebuggerNonUserCode]
	public ProBiPVPGradeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBiPVPGradeInfo(ProBiPVPGradeInfo _1)
		: this()
	{
		UserId_ = _1.UserId_;
		Adjustment_ = _1.Adjustment_;
		BiRoundInfos_ = _1.BiRoundInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBiPVPGradeInfo Clone()
	{
		return new ProBiPVPGradeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBiPVPGradeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBiPVPGradeInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (Adjustment != _1.Adjustment)
		{
			return false;
		}
		if (!BiRoundInfos_.Equals(_1.BiRoundInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (Adjustment != 0)
		{
			num ^= Adjustment.GetHashCode();
		}
		num ^= BiRoundInfos_.GetHashCode();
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
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
		}
		if (Adjustment != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Adjustment);
		}
		BiRoundInfos_.WriteTo(_1, _repeated_BiRoundInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (Adjustment != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Adjustment);
		}
		num += BiRoundInfos_.CalculateSize(_repeated_BiRoundInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBiPVPGradeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.Adjustment != 0)
			{
				Adjustment = _1.Adjustment;
			}
			BiRoundInfos_.Add(_1.BiRoundInfos_);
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
			case 10u:
				UserId = _1.ReadString();
				break;
			case 16u:
				Adjustment = _1.ReadInt32();
				break;
			case 26u:
				BiRoundInfos_.AddEntriesFrom(_1, _repeated_BiRoundInfos_codec);
				break;
			}
		}
	}
}
