using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserSurvivalLevelInfo : IMessage<UserSurvivalLevelInfo>, IMessage, IEquatable<UserSurvivalLevelInfo>, IDeepCloneable<UserSurvivalLevelInfo>
{
	private static readonly MessageParser<UserSurvivalLevelInfo> _parser = new MessageParser<UserSurvivalLevelInfo>(() => new UserSurvivalLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelFieldNumber = 1;

	private int level_;

	public const int BestPassTimeFieldNumber = 2;

	private int bestPassTime_;

	[DebuggerNonUserCode]
	public static MessageParser<UserSurvivalLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSurvivalReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BestPassTime
	{
		get
		{
			return bestPassTime_;
		}
		set
		{
			bestPassTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserSurvivalLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserSurvivalLevelInfo(UserSurvivalLevelInfo other)
		: this()
	{
		level_ = other.level_;
		bestPassTime_ = other.bestPassTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserSurvivalLevelInfo Clone()
	{
		return new UserSurvivalLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserSurvivalLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserSurvivalLevelInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (BestPassTime != other.BestPassTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (BestPassTime != 0)
		{
			num ^= BestPassTime.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (Level != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Level);
		}
		if (BestPassTime != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(BestPassTime);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (BestPassTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BestPassTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserSurvivalLevelInfo other)
	{
		if (other != null)
		{
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.BestPassTime != 0)
			{
				BestPassTime = other.BestPassTime;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				Level = input.ReadInt32();
				break;
			case 16u:
				BestPassTime = input.ReadInt32();
				break;
			}
		}
	}
}
