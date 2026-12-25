using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharStatisticalData : IMessage<ProCharStatisticalData>, IMessage, IEquatable<ProCharStatisticalData>, IDeepCloneable<ProCharStatisticalData>
{
	private static readonly MessageParser<ProCharStatisticalData> _parser = new MessageParser<ProCharStatisticalData>(() => new ProCharStatisticalData());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int DataFieldNumber = 2;

	private static readonly FieldCodec<ProStatisticalData> _repeated_Data_codec = FieldCodec.ForMessage(18u, ProStatisticalData.Parser);

	private readonly RepeatedField<ProStatisticalData> Data_ = new RepeatedField<ProStatisticalData>();

	[DebuggerNonUserCode]
	public static MessageParser<ProCharStatisticalData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(104);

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
	public RepeatedField<ProStatisticalData> Data => Data_;

	[DebuggerNonUserCode]
	public ProCharStatisticalData()
	{
	}

	[DebuggerNonUserCode]
	public ProCharStatisticalData(ProCharStatisticalData p1)
		: this()
	{
		CharId_ = p1.CharId_;
		Data_ = p1.Data_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharStatisticalData Clone()
	{
		return new ProCharStatisticalData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharStatisticalData);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharStatisticalData p1)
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
		if (!Data_.Equals(p1.Data_))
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
		num ^= Data_.GetHashCode();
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
		Data_.WriteTo(p1, _repeated_Data_codec);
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
		num += Data_.CalculateSize(_repeated_Data_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharStatisticalData p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			Data_.Add(p1.Data_);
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
				Data_.AddEntriesFrom(p1, _repeated_Data_codec);
				break;
			}
		}
	}
}
