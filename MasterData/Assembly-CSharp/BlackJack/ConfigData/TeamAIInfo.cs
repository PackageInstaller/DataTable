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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(220);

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
	public TeamAIInfo(TeamAIInfo _1)
		: this()
	{
		TeamId_ = _1.TeamId_;
		TeamAIType_ = _1.TeamAIType_;
		Param1_ = _1.Param1_;
		Param2_ = _1.Param2_;
		Param3_ = _1.Param3_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamAIInfo Clone()
	{
		return new TeamAIInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TeamAIInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamAIInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TeamId != _1.TeamId)
		{
			return false;
		}
		if (TeamAIType != _1.TeamAIType)
		{
			return false;
		}
		if (Param1 != _1.Param1)
		{
			return false;
		}
		if (Param2 != _1.Param2)
		{
			return false;
		}
		if (Param3 != _1.Param3)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (TeamId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TeamId);
		}
		if (TeamAIType != TeamAIType.TeamAIType_Default)
		{
			_1.WriteRawTag(16);
			_1.WriteEnum((int)TeamAIType);
		}
		if (Param1 != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Param1);
		}
		if (Param2 != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Param2);
		}
		if (Param3 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Param3);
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
	public void MergeFrom(TeamAIInfo _1)
	{
		if (_1 != null)
		{
			if (_1.TeamId != 0)
			{
				TeamId = _1.TeamId;
			}
			if (_1.TeamAIType != TeamAIType.TeamAIType_Default)
			{
				TeamAIType = _1.TeamAIType;
			}
			if (_1.Param1 != 0)
			{
				Param1 = _1.Param1;
			}
			if (_1.Param2 != 0)
			{
				Param2 = _1.Param2;
			}
			if (_1.Param3 != 0)
			{
				Param3 = _1.Param3;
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
				TeamId = _1.ReadInt32();
				break;
			case 16u:
				TeamAIType_ = (TeamAIType)_1.ReadEnum();
				break;
			case 24u:
				Param1 = _1.ReadInt32();
				break;
			case 32u:
				Param2 = _1.ReadInt32();
				break;
			case 40u:
				Param3 = _1.ReadInt32();
				break;
			}
		}
	}
}
