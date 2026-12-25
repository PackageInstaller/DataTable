using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class TeamAIInfo : IMessage<TeamAIInfo>, IMessage, IEquatable<TeamAIInfo>, IDeepCloneable<TeamAIInfo>
{
	private static readonly MessageParser<TeamAIInfo> _parser = new MessageParser<TeamAIInfo>(() => new TeamAIInfo());

	private UnknownFieldSet _unknownFields;

	public const int TeamIdFieldNumber = 1;

	private int TeamId_;

	public const int TeamAITypeFieldNumber = 2;

	private TeamAIType TeamAIType_;

	public const int Param1FieldNumber = 3;

	private int Param1_;

	public const int Param2FieldNumber = 4;

	private int Param2_;

	public const int Param3FieldNumber = 5;

	private int Param3_;

	[DebuggerNonUserCode]
	public static MessageParser<TeamAIInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(225);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TeamId
	{
		get
		{
			return TeamId_;
		}
		set
		{
			TeamId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TeamAIType TeamAIType
	{
		get
		{
			return TeamAIType_;
		}
		set
		{
			TeamAIType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param1
	{
		get
		{
			return Param1_;
		}
		set
		{
			Param1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param2
	{
		get
		{
			return Param2_;
		}
		set
		{
			Param2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param3
	{
		get
		{
			return Param3_;
		}
		set
		{
			Param3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TeamAIInfo()
	{
	}

	[DebuggerNonUserCode]
	public TeamAIInfo(TeamAIInfo p1)
		: this()
	{
		TeamId_ = p1.TeamId_;
		TeamAIType_ = p1.TeamAIType_;
		Param1_ = p1.Param1_;
		Param2_ = p1.Param2_;
		Param3_ = p1.Param3_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamAIInfo Clone()
	{
		return new TeamAIInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TeamAIInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamAIInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TeamId != p1.TeamId)
		{
			return false;
		}
		if (TeamAIType != p1.TeamAIType)
		{
			return false;
		}
		if (Param1 != p1.Param1)
		{
			return false;
		}
		if (Param2 != p1.Param2)
		{
			return false;
		}
		if (Param3 != p1.Param3)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TeamId != 0)
		{
			num ^= TeamId.GetHashCode();
		}
		if (TeamAIType != TeamAIType.TeamAIType_Default)
		{
			num ^= TeamAIType.GetHashCode();
		}
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
		}
		if (Param2 != 0)
		{
			num ^= Param2.GetHashCode();
		}
		if (Param3 != 0)
		{
			num ^= Param3.GetHashCode();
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
		if (TeamId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TeamId);
		}
		if (TeamAIType != TeamAIType.TeamAIType_Default)
		{
			p1.WriteRawTag(16);
			p1.WriteEnum((int)TeamAIType);
		}
		if (Param1 != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Param1);
		}
		if (Param2 != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Param2);
		}
		if (Param3 != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Param3);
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
		if (TeamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamId);
		}
		if (TeamAIType != TeamAIType.TeamAIType_Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TeamAIType);
		}
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		if (Param2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param2);
		}
		if (Param3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param3);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TeamAIInfo p1)
	{
		if (p1 != null)
		{
			if (p1.TeamId != 0)
			{
				TeamId = p1.TeamId;
			}
			if (p1.TeamAIType != TeamAIType.TeamAIType_Default)
			{
				TeamAIType = p1.TeamAIType;
			}
			if (p1.Param1 != 0)
			{
				Param1 = p1.Param1;
			}
			if (p1.Param2 != 0)
			{
				Param2 = p1.Param2;
			}
			if (p1.Param3 != 0)
			{
				Param3 = p1.Param3;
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
				TeamId = p1.ReadInt32();
				break;
			case 16u:
				TeamAIType_ = (TeamAIType)p1.ReadEnum();
				break;
			case 24u:
				Param1 = p1.ReadInt32();
				break;
			case 32u:
				Param2 = p1.ReadInt32();
				break;
			case 40u:
				Param3 = p1.ReadInt32();
				break;
			}
		}
	}
}
