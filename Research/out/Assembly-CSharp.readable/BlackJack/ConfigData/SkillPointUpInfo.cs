using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SkillPointUpInfo : IMessage<SkillPointUpInfo>, IMessage, IEquatable<SkillPointUpInfo>, IDeepCloneable<SkillPointUpInfo>
{
	private static readonly MessageParser<SkillPointUpInfo> _parser = new MessageParser<SkillPointUpInfo>(() => new SkillPointUpInfo());

	private UnknownFieldSet _unknownFields;

	public const int CostFieldNumber = 1;

	private int Cost_;

	public const int SPNumFieldNumber = 2;

	private int SPNum_;

	[DebuggerNonUserCode]
	public static MessageParser<SkillPointUpInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(193);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Cost
	{
		get
		{
			return Cost_;
		}
		set
		{
			Cost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SPNum
	{
		get
		{
			return SPNum_;
		}
		set
		{
			SPNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SkillPointUpInfo()
	{
	}

	[DebuggerNonUserCode]
	public SkillPointUpInfo(SkillPointUpInfo p1)
		: this()
	{
		Cost_ = p1.Cost_;
		SPNum_ = p1.SPNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SkillPointUpInfo Clone()
	{
		return new SkillPointUpInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SkillPointUpInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SkillPointUpInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Cost != p1.Cost)
		{
			return false;
		}
		if (SPNum != p1.SPNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Cost != 0)
		{
			num ^= Cost.GetHashCode();
		}
		if (SPNum != 0)
		{
			num ^= SPNum.GetHashCode();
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
		if (Cost != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Cost);
		}
		if (SPNum != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SPNum);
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
		if (Cost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Cost);
		}
		if (SPNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SPNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SkillPointUpInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Cost != 0)
			{
				Cost = p1.Cost;
			}
			if (p1.SPNum != 0)
			{
				SPNum = p1.SPNum;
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
				Cost = p1.ReadInt32();
				break;
			case 16u:
				SPNum = p1.ReadInt32();
				break;
			}
		}
	}
}
