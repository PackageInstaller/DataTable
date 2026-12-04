using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_RechargeSuccess : IMessage<SC_RechargeSuccess>, IMessage, IEquatable<SC_RechargeSuccess>, IDeepCloneable<SC_RechargeSuccess>
{
	private static readonly MessageParser<SC_RechargeSuccess> _parser = new MessageParser<SC_RechargeSuccess>(() => new SC_RechargeSuccess());

	private UnknownFieldSet _unknownFields;

	public const int RechargeIdFieldNumber = 1;

	private int rechargeId_;

	public const int FirstRechargeFieldNumber = 2;

	private bool firstRecharge_;

	public const int TransparentFieldNumber = 3;

	private string transparent_ = "";

	public const int AdvertisingParamsFieldNumber = 4;

	private static readonly MapField<string, string>.Codec _map_advertisingParams_codec = new MapField<string, string>.Codec(FieldCodec.ForString(10u), FieldCodec.ForString(18u), 34u);

	private readonly MapField<string, string> advertisingParams_ = new MapField<string, string>();

	public const int AmountFieldNumber = 5;

	private int amount_;

	public const int SourceFieldNumber = 6;

	private int source_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_RechargeSuccess> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SdkPayReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RechargeId
	{
		get
		{
			return rechargeId_;
		}
		set
		{
			rechargeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FirstRecharge
	{
		get
		{
			return firstRecharge_;
		}
		set
		{
			firstRecharge_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Transparent
	{
		get
		{
			return transparent_;
		}
		set
		{
			transparent_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<string, string> AdvertisingParams => advertisingParams_;

	[DebuggerNonUserCode]
	public int Amount
	{
		get
		{
			return amount_;
		}
		set
		{
			amount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Source
	{
		get
		{
			return source_;
		}
		set
		{
			source_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_RechargeSuccess()
	{
	}

	[DebuggerNonUserCode]
	public SC_RechargeSuccess(SC_RechargeSuccess other)
		: this()
	{
		rechargeId_ = other.rechargeId_;
		firstRecharge_ = other.firstRecharge_;
		transparent_ = other.transparent_;
		advertisingParams_ = other.advertisingParams_.Clone();
		amount_ = other.amount_;
		source_ = other.source_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_RechargeSuccess Clone()
	{
		return new SC_RechargeSuccess(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_RechargeSuccess);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_RechargeSuccess other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RechargeId != other.RechargeId)
		{
			return false;
		}
		if (FirstRecharge != other.FirstRecharge)
		{
			return false;
		}
		if (Transparent != other.Transparent)
		{
			return false;
		}
		if (!AdvertisingParams.Equals(other.AdvertisingParams))
		{
			return false;
		}
		if (Amount != other.Amount)
		{
			return false;
		}
		if (Source != other.Source)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RechargeId != 0)
		{
			num ^= RechargeId.GetHashCode();
		}
		if (FirstRecharge)
		{
			num ^= FirstRecharge.GetHashCode();
		}
		if (Transparent.Length != 0)
		{
			num ^= Transparent.GetHashCode();
		}
		num ^= AdvertisingParams.GetHashCode();
		if (Amount != 0)
		{
			num ^= Amount.GetHashCode();
		}
		if (Source != 0)
		{
			num ^= Source.GetHashCode();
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
		if (RechargeId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(RechargeId);
		}
		if (FirstRecharge)
		{
			output.WriteRawTag(16);
			output.WriteBool(FirstRecharge);
		}
		if (Transparent.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(Transparent);
		}
		advertisingParams_.WriteTo(output, _map_advertisingParams_codec);
		if (Amount != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(Amount);
		}
		if (Source != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(Source);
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
		if (RechargeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RechargeId);
		}
		if (FirstRecharge)
		{
			num += 2;
		}
		if (Transparent.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Transparent);
		}
		num += advertisingParams_.CalculateSize(_map_advertisingParams_codec);
		if (Amount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Amount);
		}
		if (Source != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Source);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_RechargeSuccess other)
	{
		if (other != null)
		{
			if (other.RechargeId != 0)
			{
				RechargeId = other.RechargeId;
			}
			if (other.FirstRecharge)
			{
				FirstRecharge = other.FirstRecharge;
			}
			if (other.Transparent.Length != 0)
			{
				Transparent = other.Transparent;
			}
			advertisingParams_.Add(other.advertisingParams_);
			if (other.Amount != 0)
			{
				Amount = other.Amount;
			}
			if (other.Source != 0)
			{
				Source = other.Source;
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
				RechargeId = input.ReadInt32();
				break;
			case 16u:
				FirstRecharge = input.ReadBool();
				break;
			case 26u:
				Transparent = input.ReadString();
				break;
			case 34u:
				advertisingParams_.AddEntriesFrom(input, _map_advertisingParams_codec);
				break;
			case 40u:
				Amount = input.ReadInt32();
				break;
			case 48u:
				Source = input.ReadInt32();
				break;
			}
		}
	}
}
