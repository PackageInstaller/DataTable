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
	public ProStatisticalKeyValueData(ProStatisticalKeyValueData _1)
		: this()
	{
		TypeId_ = _1.TypeId_;
		SubKeyData_ = _1.SubKeyData_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProStatisticalKeyValueData Clone()
	{
		return new ProStatisticalKeyValueData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProStatisticalKeyValueData);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProStatisticalKeyValueData _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TypeId != _1.TypeId)
		{
			return false;
		}
		if (!SubKeyData_.Equals(_1.SubKeyData_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (TypeId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TypeId);
		}
		SubKeyData_.WriteTo(_1, _repeated_SubKeyData_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProStatisticalKeyValueData _1)
	{
		if (_1 != null)
		{
			if (_1.TypeId != 0)
			{
				TypeId = _1.TypeId;
			}
			SubKeyData_.Add(_1.SubKeyData_);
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
				TypeId = _1.ReadInt32();
				break;
			case 18u:
				SubKeyData_.AddEntriesFrom(_1, _repeated_SubKeyData_codec);
				break;
			}
		}
	}
}
