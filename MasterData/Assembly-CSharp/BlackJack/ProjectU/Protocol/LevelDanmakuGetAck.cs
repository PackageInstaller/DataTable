using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class LevelDanmakuGetAck : IMessage<LevelDanmakuGetAck>, IMessage, IEquatable<LevelDanmakuGetAck>, IDeepCloneable<LevelDanmakuGetAck>
{
	private static readonly MessageParser<LevelDanmakuGetAck> _parser = new MessageParser<LevelDanmakuGetAck>(() => new LevelDanmakuGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int LevelDanmakuFieldNumber = 2;

	private ProLevelDanmaku LevelDanmaku_;

	[DebuggerNonUserCode]
	public static MessageParser<LevelDanmakuGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DanmakuReflection.Descriptor.MessageTypes.get_Item(1);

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
	public ProLevelDanmaku LevelDanmaku
	{
		get
		{
			return LevelDanmaku_;
		}
		set
		{
			LevelDanmaku_ = value;
		}
	}

	[DebuggerNonUserCode]
	public LevelDanmakuGetAck()
	{
	}

	[DebuggerNonUserCode]
	public LevelDanmakuGetAck(LevelDanmakuGetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		LevelDanmaku_ = ((_1.LevelDanmaku_ != null) ? _1.LevelDanmaku_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LevelDanmakuGetAck Clone()
	{
		return new LevelDanmakuGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as LevelDanmakuGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(LevelDanmakuGetAck _1)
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
		if (!object.Equals(LevelDanmaku, _1.LevelDanmaku))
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
		if (LevelDanmaku_ != null)
		{
			num ^= LevelDanmaku.GetHashCode();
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
		if (LevelDanmaku_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(LevelDanmaku);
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
		if (LevelDanmaku_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LevelDanmaku);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LevelDanmakuGetAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.LevelDanmaku_ != null)
		{
			if (LevelDanmaku_ == null)
			{
				LevelDanmaku_ = new ProLevelDanmaku();
			}
			LevelDanmaku.MergeFrom(_1.LevelDanmaku);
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
				if (LevelDanmaku_ == null)
				{
					LevelDanmaku_ = new ProLevelDanmaku();
				}
				_1.ReadMessage(LevelDanmaku_);
				break;
			}
		}
	}
}
