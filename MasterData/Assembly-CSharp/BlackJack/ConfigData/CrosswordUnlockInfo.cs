using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class CrosswordUnlockInfo : IMessage<CrosswordUnlockInfo>, IMessage, IEquatable<CrosswordUnlockInfo>, IDeepCloneable<CrosswordUnlockInfo>
{
	private static readonly MessageParser<CrosswordUnlockInfo> _parser = new MessageParser<CrosswordUnlockInfo>(() => new CrosswordUnlockInfo());

	private UnknownFieldSet _unknownFields;

	public const int AchieveIdFieldNumber = 1;

	private int AchieveId_;

	public const int Word1FieldNumber = 2;

	private int Word1_;

	public const int Word2FieldNumber = 3;

	private int Word2_;

	[DebuggerNonUserCode]
	public static MessageParser<CrosswordUnlockInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(64);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int AchieveId
	{
		get
		{
			return AchieveId_;
		}
		set
		{
			AchieveId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Word1
	{
		get
		{
			return Word1_;
		}
		set
		{
			Word1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Word2
	{
		get
		{
			return Word2_;
		}
		set
		{
			Word2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CrosswordUnlockInfo()
	{
	}

	[DebuggerNonUserCode]
	public CrosswordUnlockInfo(CrosswordUnlockInfo p1)
		: this()
	{
		AchieveId_ = p1.AchieveId_;
		Word1_ = p1.Word1_;
		Word2_ = p1.Word2_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CrosswordUnlockInfo Clone()
	{
		return new CrosswordUnlockInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CrosswordUnlockInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CrosswordUnlockInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (AchieveId != p1.AchieveId)
		{
			return false;
		}
		if (Word1 != p1.Word1)
		{
			return false;
		}
		if (Word2 != p1.Word2)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AchieveId != 0)
		{
			num ^= AchieveId.GetHashCode();
		}
		if (Word1 != 0)
		{
			num ^= Word1.GetHashCode();
		}
		if (Word2 != 0)
		{
			num ^= Word2.GetHashCode();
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
		if (AchieveId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(AchieveId);
		}
		if (Word1 != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Word1);
		}
		if (Word2 != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Word2);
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
		if (AchieveId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AchieveId);
		}
		if (Word1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Word1);
		}
		if (Word2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Word2);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CrosswordUnlockInfo p1)
	{
		if (p1 != null)
		{
			if (p1.AchieveId != 0)
			{
				AchieveId = p1.AchieveId;
			}
			if (p1.Word1 != 0)
			{
				Word1 = p1.Word1;
			}
			if (p1.Word2 != 0)
			{
				Word2 = p1.Word2;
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
				AchieveId = p1.ReadInt32();
				break;
			case 16u:
				Word1 = p1.ReadInt32();
				break;
			case 24u:
				Word2 = p1.ReadInt32();
				break;
			}
		}
	}
}
