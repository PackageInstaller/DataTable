using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouPackChooseCardReq : IMessage<XiyouPackChooseCardReq>, IMessage, IEquatable<XiyouPackChooseCardReq>, IDeepCloneable<XiyouPackChooseCardReq>
{
	private static readonly MessageParser<XiyouPackChooseCardReq> _parser = new MessageParser<XiyouPackChooseCardReq>(() => new XiyouPackChooseCardReq());

	private UnknownFieldSet _unknownFields;

	public const int IndexListFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_IndexList_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> IndexList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<XiyouPackChooseCardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> IndexList => IndexList_;

	[DebuggerNonUserCode]
	public XiyouPackChooseCardReq()
	{
	}

	[DebuggerNonUserCode]
	public XiyouPackChooseCardReq(XiyouPackChooseCardReq p1)
		: this()
	{
		IndexList_ = p1.IndexList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouPackChooseCardReq Clone()
	{
		return new XiyouPackChooseCardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouPackChooseCardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouPackChooseCardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		num += IndexList_.CalculateSize(_repeated_IndexList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouPackChooseCardReq p1)
	{
		if (p1 != null)
		{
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
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				IndexList_.AddEntriesFrom(p1, _repeated_IndexList_codec);
			}
		}
	}
}
