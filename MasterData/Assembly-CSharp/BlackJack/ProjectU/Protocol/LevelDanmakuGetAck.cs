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
	public LevelDanmakuGetAck(LevelDanmakuGetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		LevelDanmaku_ = ((p1.LevelDanmaku_ != null) ? p1.LevelDanmaku_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LevelDanmakuGetAck Clone()
	{
		return new LevelDanmakuGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as LevelDanmakuGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(LevelDanmakuGetAck p1)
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
		if (!object.Equals(LevelDanmaku, p1.LevelDanmaku))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (LevelDanmaku_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(LevelDanmaku);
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
	public void MergeFrom(LevelDanmakuGetAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.LevelDanmaku_ != null)
		{
			if (LevelDanmaku_ == null)
			{
				LevelDanmaku_ = new ProLevelDanmaku();
			}
			LevelDanmaku.MergeFrom(p1.LevelDanmaku);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 18u:
				if (LevelDanmaku_ == null)
				{
					LevelDanmaku_ = new ProLevelDanmaku();
				}
				p1.ReadMessage(LevelDanmaku_);
				break;
			}
		}
	}
}
