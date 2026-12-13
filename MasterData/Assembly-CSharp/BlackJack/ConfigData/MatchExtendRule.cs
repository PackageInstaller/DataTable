using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class MatchExtendRule : IMessage<MatchExtendRule>, IMessage, IEquatable<MatchExtendRule>, IDeepCloneable<MatchExtendRule>
{
	private static readonly MessageParser<MatchExtendRule> _parser = new MessageParser<MatchExtendRule>(() => new MatchExtendRule());

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private int Type_;

	public const int LowerFieldNumber = 2;

	private int Lower_;

	public const int UpperFieldNumber = 3;

	private int Upper_;

	public const int LoopNumFieldNumber = 4;

	private int LoopNum_;

	[DebuggerNonUserCode]
	public static MessageParser<MatchExtendRule> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(145);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Lower
	{
		get
		{
			return Lower_;
		}
		set
		{
			Lower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Upper
	{
		get
		{
			return Upper_;
		}
		set
		{
			Upper_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LoopNum
	{
		get
		{
			return LoopNum_;
		}
		set
		{
			LoopNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MatchExtendRule()
	{
	}

	[DebuggerNonUserCode]
	public MatchExtendRule(MatchExtendRule _1)
		: this()
	{
		Type_ = _1.Type_;
		Lower_ = _1.Lower_;
		Upper_ = _1.Upper_;
		LoopNum_ = _1.LoopNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MatchExtendRule Clone()
	{
		return new MatchExtendRule(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MatchExtendRule);
	}

	[DebuggerNonUserCode]
	public bool Equals(MatchExtendRule _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		if (Lower != _1.Lower)
		{
			return false;
		}
		if (Upper != _1.Upper)
		{
			return false;
		}
		if (LoopNum != _1.LoopNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Type != 0)
		{
			num ^= Type.GetHashCode();
		}
		if (Lower != 0)
		{
			num ^= Lower.GetHashCode();
		}
		if (Upper != 0)
		{
			num ^= Upper.GetHashCode();
		}
		if (LoopNum != 0)
		{
			num ^= LoopNum.GetHashCode();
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
		if (Type != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Type);
		}
		if (Lower != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Lower);
		}
		if (Upper != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Upper);
		}
		if (LoopNum != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(LoopNum);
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
		if (Type != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Type);
		}
		if (Lower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Lower);
		}
		if (Upper != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Upper);
		}
		if (LoopNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LoopNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MatchExtendRule _1)
	{
		if (_1 != null)
		{
			if (_1.Type != 0)
			{
				Type = _1.Type;
			}
			if (_1.Lower != 0)
			{
				Lower = _1.Lower;
			}
			if (_1.Upper != 0)
			{
				Upper = _1.Upper;
			}
			if (_1.LoopNum != 0)
			{
				LoopNum = _1.LoopNum;
			}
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
				Type = _1.ReadInt32();
				break;
			case 16u:
				Lower = _1.ReadInt32();
				break;
			case 24u:
				Upper = _1.ReadInt32();
				break;
			case 32u:
				LoopNum = _1.ReadInt32();
				break;
			}
		}
	}
}
