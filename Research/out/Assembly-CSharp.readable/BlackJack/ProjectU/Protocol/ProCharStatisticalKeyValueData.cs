using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharStatisticalKeyValueData : IMessage<ProCharStatisticalKeyValueData>, IMessage, IEquatable<ProCharStatisticalKeyValueData>, IDeepCloneable<ProCharStatisticalKeyValueData>
{
	private static readonly MessageParser<ProCharStatisticalKeyValueData> _parser = new MessageParser<ProCharStatisticalKeyValueData>(() => new ProCharStatisticalKeyValueData());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int KeyDataFieldNumber = 2;

	private static readonly FieldCodec<ProStatisticalKeyValueData> _repeated_KeyData_codec = FieldCodec.ForMessage(18u, ProStatisticalKeyValueData.Parser);

	private readonly RepeatedField<ProStatisticalKeyValueData> KeyData_ = new RepeatedField<ProStatisticalKeyValueData>();

	[DebuggerNonUserCode]
	public static MessageParser<ProCharStatisticalKeyValueData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(105);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProStatisticalKeyValueData> KeyData => KeyData_;

	[DebuggerNonUserCode]
	public ProCharStatisticalKeyValueData()
	{
	}

	[DebuggerNonUserCode]
	public ProCharStatisticalKeyValueData(ProCharStatisticalKeyValueData p1)
		: this()
	{
		CharId_ = p1.CharId_;
		KeyData_ = p1.KeyData_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharStatisticalKeyValueData Clone()
	{
		return new ProCharStatisticalKeyValueData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharStatisticalKeyValueData);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharStatisticalKeyValueData p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (!KeyData_.Equals(p1.KeyData_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		num ^= KeyData_.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		KeyData_.WriteTo(p1, _repeated_KeyData_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		num += KeyData_.CalculateSize(_repeated_KeyData_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharStatisticalKeyValueData p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			KeyData_.Add(p1.KeyData_);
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
				CharId = p1.ReadInt32();
				break;
			case 18u:
				KeyData_.AddEntriesFrom(p1, _repeated_KeyData_codec);
				break;
			}
		}
	}
}
