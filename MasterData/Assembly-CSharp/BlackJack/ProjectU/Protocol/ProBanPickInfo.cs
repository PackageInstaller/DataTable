using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBanPickInfo : IMessage<ProBanPickInfo>, IMessage, IEquatable<ProBanPickInfo>, IDeepCloneable<ProBanPickInfo>
{
	private static readonly MessageParser<ProBanPickInfo> _parser = new MessageParser<ProBanPickInfo>(() => new ProBanPickInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int BanPickTypeFieldNumber = 2;

	private int BanPickType_;

	public const int RoundFieldNumber = 3;

	private int Round_;

	public const int TargetIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_TargetIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> TargetIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBanPickInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(223);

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
	public int BanPickType
	{
		get
		{
			return BanPickType_;
		}
		set
		{
			BanPickType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Round
	{
		get
		{
			return Round_;
		}
		set
		{
			Round_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TargetIds => TargetIds_;

	[DebuggerNonUserCode]
	public ProBanPickInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBanPickInfo(ProBanPickInfo _1)
		: this()
	{
		UserId_ = _1.UserId_;
		BanPickType_ = _1.BanPickType_;
		Round_ = _1.Round_;
		TargetIds_ = _1.TargetIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBanPickInfo Clone()
	{
		return new ProBanPickInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBanPickInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBanPickInfo _1)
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
		if (BanPickType != _1.BanPickType)
		{
			return false;
		}
		if (Round != _1.Round)
		{
			return false;
		}
		if (!TargetIds_.Equals(_1.TargetIds_))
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
		if (BanPickType != 0)
		{
			num ^= BanPickType.GetHashCode();
		}
		if (Round != 0)
		{
			num ^= Round.GetHashCode();
		}
		num ^= TargetIds_.GetHashCode();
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
		if (BanPickType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BanPickType);
		}
		if (Round != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Round);
		}
		TargetIds_.WriteTo(_1, _repeated_TargetIds_codec);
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
		if (BanPickType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BanPickType);
		}
		if (Round != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Round);
		}
		num += TargetIds_.CalculateSize(_repeated_TargetIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBanPickInfo _1)
	{
		if (_1 != null)
		{
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.BanPickType != 0)
			{
				BanPickType = _1.BanPickType;
			}
			if (_1.Round != 0)
			{
				Round = _1.Round;
			}
			TargetIds_.Add(_1.TargetIds_);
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
				BanPickType = _1.ReadInt32();
				break;
			case 24u:
				Round = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				TargetIds_.AddEntriesFrom(_1, _repeated_TargetIds_codec);
				break;
			}
		}
	}
}
