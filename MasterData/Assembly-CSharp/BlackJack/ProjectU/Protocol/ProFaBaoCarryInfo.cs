using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFaBaoCarryInfo : IMessage<ProFaBaoCarryInfo>, IMessage, IEquatable<ProFaBaoCarryInfo>, IDeepCloneable<ProFaBaoCarryInfo>
{
	private static readonly MessageParser<ProFaBaoCarryInfo> _parser = new MessageParser<ProFaBaoCarryInfo>(() => new ProFaBaoCarryInfo());

	private UnknownFieldSet _unknownFields;

	public const int CarryIdFieldNumber = 1;

	private int CarryId_;

	public const int FaBaoIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_FaBaoIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> FaBaoIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProFaBaoCarryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FaBaoReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CarryId
	{
		get
		{
			return CarryId_;
		}
		set
		{
			CarryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FaBaoIds => FaBaoIds_;

	[DebuggerNonUserCode]
	public ProFaBaoCarryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFaBaoCarryInfo(ProFaBaoCarryInfo p1)
		: this()
	{
		CarryId_ = p1.CarryId_;
		FaBaoIds_ = p1.FaBaoIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFaBaoCarryInfo Clone()
	{
		return new ProFaBaoCarryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFaBaoCarryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFaBaoCarryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CarryId != p1.CarryId)
		{
			return false;
		}
		if (!FaBaoIds_.Equals(p1.FaBaoIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CarryId != 0)
		{
			num ^= CarryId.GetHashCode();
		}
		num ^= FaBaoIds_.GetHashCode();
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
		if (CarryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CarryId);
		}
		FaBaoIds_.WriteTo(p1, _repeated_FaBaoIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CarryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CarryId);
		}
		num += FaBaoIds_.CalculateSize(_repeated_FaBaoIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFaBaoCarryInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CarryId != 0)
			{
				CarryId = p1.CarryId;
			}
			FaBaoIds_.Add(p1.FaBaoIds_);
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
				CarryId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				FaBaoIds_.AddEntriesFrom(p1, _repeated_FaBaoIds_codec);
				break;
			}
		}
	}
}
