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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(148);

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
	public MatchExtendRule(MatchExtendRule p1)
		: this()
	{
		Type_ = p1.Type_;
		Lower_ = p1.Lower_;
		Upper_ = p1.Upper_;
		LoopNum_ = p1.LoopNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MatchExtendRule Clone()
	{
		return new MatchExtendRule(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MatchExtendRule);
	}

	[DebuggerNonUserCode]
	public bool Equals(MatchExtendRule p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Type != p1.Type)
		{
			return false;
		}
		if (Lower != p1.Lower)
		{
			return false;
		}
		if (Upper != p1.Upper)
		{
			return false;
		}
		if (LoopNum != p1.LoopNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Type != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Type);
		}
		if (Lower != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Lower);
		}
		if (Upper != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Upper);
		}
		if (LoopNum != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(LoopNum);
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
	public void MergeFrom(MatchExtendRule p1)
	{
		if (p1 != null)
		{
			if (p1.Type != 0)
			{
				Type = p1.Type;
			}
			if (p1.Lower != 0)
			{
				Lower = p1.Lower;
			}
			if (p1.Upper != 0)
			{
				Upper = p1.Upper;
			}
			if (p1.LoopNum != 0)
			{
				LoopNum = p1.LoopNum;
			}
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
				Type = p1.ReadInt32();
				break;
			case 16u:
				Lower = p1.ReadInt32();
				break;
			case 24u:
				Upper = p1.ReadInt32();
				break;
			case 32u:
				LoopNum = p1.ReadInt32();
				break;
			}
		}
	}
}
