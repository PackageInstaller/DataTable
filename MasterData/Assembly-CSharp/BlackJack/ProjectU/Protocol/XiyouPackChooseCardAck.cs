using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouPackChooseCardAck : IMessage<XiyouPackChooseCardAck>, IMessage, IEquatable<XiyouPackChooseCardAck>, IDeepCloneable<XiyouPackChooseCardAck>
{
	private static readonly MessageParser<XiyouPackChooseCardAck> _parser = new MessageParser<XiyouPackChooseCardAck>(() => new XiyouPackChooseCardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int IndexListFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_IndexList_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> IndexList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<XiyouPackChooseCardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> IndexList => IndexList_;

	[DebuggerNonUserCode]
	public XiyouPackChooseCardAck()
	{
	}

	[DebuggerNonUserCode]
	public XiyouPackChooseCardAck(XiyouPackChooseCardAck p1)
		: this()
	{
		Result_ = p1.Result_;
		IndexList_ = p1.IndexList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouPackChooseCardAck Clone()
	{
		return new XiyouPackChooseCardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouPackChooseCardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouPackChooseCardAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!IndexList_.Equals(p1.IndexList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= IndexList_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		IndexList_.WriteTo(p1, _repeated_IndexList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += IndexList_.CalculateSize(_repeated_IndexList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouPackChooseCardAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			IndexList_.Add(p1.IndexList_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				IndexList_.AddEntriesFrom(p1, _repeated_IndexList_codec);
				break;
			}
		}
	}
}
