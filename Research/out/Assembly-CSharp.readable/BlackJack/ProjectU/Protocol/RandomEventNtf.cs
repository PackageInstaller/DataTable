using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RandomEventNtf : IMessage<RandomEventNtf>, IMessage, IEquatable<RandomEventNtf>, IDeepCloneable<RandomEventNtf>
{
	private static readonly MessageParser<RandomEventNtf> _parser = new MessageParser<RandomEventNtf>(() => new RandomEventNtf());

	private UnknownFieldSet _unknownFields;

	public const int RandomEventFieldNumber = 1;

	private ProRandomEvent RandomEvent_;

	[DebuggerNonUserCode]
	public static MessageParser<RandomEventNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WorldMapReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProRandomEvent RandomEvent
	{
		get
		{
			return RandomEvent_;
		}
		set
		{
			RandomEvent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RandomEventNtf()
	{
	}

	[DebuggerNonUserCode]
	public RandomEventNtf(RandomEventNtf p1)
		: this()
	{
		RandomEvent_ = ((p1.RandomEvent_ != null) ? p1.RandomEvent_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RandomEventNtf Clone()
	{
		return new RandomEventNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RandomEventNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(RandomEventNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(RandomEvent, p1.RandomEvent))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RandomEvent_ != null)
		{
			num ^= RandomEvent.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (RandomEvent_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(RandomEvent);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (RandomEvent_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RandomEvent);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RandomEventNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.RandomEvent_ != null)
		{
			if (RandomEvent_ == null)
			{
				RandomEvent_ = new ProRandomEvent();
			}
			RandomEvent.MergeFrom(p1.RandomEvent);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				continue;
			}
			if (RandomEvent_ == null)
			{
				RandomEvent_ = new ProRandomEvent();
			}
			p1.ReadMessage(RandomEvent_);
		}
	}
}
