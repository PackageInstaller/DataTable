using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class LevelDanmakuPostAck : IMessage<LevelDanmakuPostAck>, IMessage, IEquatable<LevelDanmakuPostAck>, IDeepCloneable<LevelDanmakuPostAck>
{
	private static readonly MessageParser<LevelDanmakuPostAck> _parser = new MessageParser<LevelDanmakuPostAck>(() => new LevelDanmakuPostAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryFieldNumber = 2;

	private ProPostDanmakuEntry Entry_;

	[DebuggerNonUserCode]
	public static MessageParser<LevelDanmakuPostAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DanmakuReflection.Descriptor.MessageTypes.get_Item(3);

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
	public ProPostDanmakuEntry Entry
	{
		get
		{
			return Entry_;
		}
		set
		{
			Entry_ = value;
		}
	}

	[DebuggerNonUserCode]
	public LevelDanmakuPostAck()
	{
	}

	[DebuggerNonUserCode]
	public LevelDanmakuPostAck(LevelDanmakuPostAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Entry_ = ((_1.Entry_ != null) ? _1.Entry_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LevelDanmakuPostAck Clone()
	{
		return new LevelDanmakuPostAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as LevelDanmakuPostAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(LevelDanmakuPostAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!object.Equals(Entry, _1.Entry))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (Entry_ != null)
		{
			num ^= Entry.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (Entry_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(Entry);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		if (Entry_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Entry);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LevelDanmakuPostAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.Entry_ != null)
		{
			if (Entry_ == null)
			{
				Entry_ = new ProPostDanmakuEntry();
			}
			Entry.MergeFrom(_1.Entry);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				if (Entry_ == null)
				{
					Entry_ = new ProPostDanmakuEntry();
				}
				_1.ReadMessage(Entry_);
				break;
			}
		}
	}
}
