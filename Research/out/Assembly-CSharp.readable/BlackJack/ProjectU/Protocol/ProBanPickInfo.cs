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
	public ProBanPickInfo(ProBanPickInfo p1)
		: this()
	{
		UserId_ = p1.UserId_;
		BanPickType_ = p1.BanPickType_;
		Round_ = p1.Round_;
		TargetIds_ = p1.TargetIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBanPickInfo Clone()
	{
		return new ProBanPickInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBanPickInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBanPickInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (BanPickType != p1.BanPickType)
		{
			return false;
		}
		if (Round != p1.Round)
		{
			return false;
		}
		if (!TargetIds_.Equals(p1.TargetIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(UserId);
		}
		if (BanPickType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BanPickType);
		}
		if (Round != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Round);
		}
		TargetIds_.WriteTo(p1, _repeated_TargetIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProBanPickInfo p1)
	{
		if (p1 != null)
		{
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			if (p1.BanPickType != 0)
			{
				BanPickType = p1.BanPickType;
			}
			if (p1.Round != 0)
			{
				Round = p1.Round;
			}
			TargetIds_.Add(p1.TargetIds_);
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
			case 10u:
				UserId = p1.ReadString();
				break;
			case 16u:
				BanPickType = p1.ReadInt32();
				break;
			case 24u:
				Round = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				TargetIds_.AddEntriesFrom(p1, _repeated_TargetIds_codec);
				break;
			}
		}
	}
}
