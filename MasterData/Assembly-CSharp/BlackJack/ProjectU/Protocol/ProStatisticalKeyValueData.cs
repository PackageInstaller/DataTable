using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProStatisticalKeyValueData : IMessage<ProStatisticalKeyValueData>, IMessage, IEquatable<ProStatisticalKeyValueData>, IDeepCloneable<ProStatisticalKeyValueData>
{
	private static readonly MessageParser<ProStatisticalKeyValueData> _parser = new MessageParser<ProStatisticalKeyValueData>(() => new ProStatisticalKeyValueData());

	private UnknownFieldSet _unknownFields;

	public const int TypeIdFieldNumber = 1;

	private int TypeId_;

	public const int SubKeyDataFieldNumber = 2;

	private static readonly FieldCodec<StatisticalKeyValue> _repeated_SubKeyData_codec = FieldCodec.ForMessage(18u, StatisticalKeyValue.Parser);

	private readonly RepeatedField<StatisticalKeyValue> SubKeyData_ = new RepeatedField<StatisticalKeyValue>();

	[DebuggerNonUserCode]
	public static MessageParser<ProStatisticalKeyValueData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(103);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TypeId
	{
		get
		{
			return TypeId_;
		}
		set
		{
			TypeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<StatisticalKeyValue> SubKeyData => SubKeyData_;

	[DebuggerNonUserCode]
	public ProStatisticalKeyValueData()
	{
	}

	[DebuggerNonUserCode]
	public ProStatisticalKeyValueData(ProStatisticalKeyValueData p1)
		: this()
	{
		TypeId_ = p1.TypeId_;
		SubKeyData_ = p1.SubKeyData_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProStatisticalKeyValueData Clone()
	{
		return new ProStatisticalKeyValueData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProStatisticalKeyValueData);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProStatisticalKeyValueData p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TypeId != p1.TypeId)
		{
			return false;
		}
		if (!SubKeyData_.Equals(p1.SubKeyData_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TypeId != 0)
		{
			num ^= TypeId.GetHashCode();
		}
		num ^= SubKeyData_.GetHashCode();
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
		if (TypeId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TypeId);
		}
		SubKeyData_.WriteTo(p1, _repeated_SubKeyData_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (TypeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TypeId);
		}
		num += SubKeyData_.CalculateSize(_repeated_SubKeyData_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProStatisticalKeyValueData p1)
	{
		if (p1 != null)
		{
			if (p1.TypeId != 0)
			{
				TypeId = p1.TypeId;
			}
			SubKeyData_.Add(p1.SubKeyData_);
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
				TypeId = p1.ReadInt32();
				break;
			case 18u:
				SubKeyData_.AddEntriesFrom(p1, _repeated_SubKeyData_codec);
				break;
			}
		}
	}
}
