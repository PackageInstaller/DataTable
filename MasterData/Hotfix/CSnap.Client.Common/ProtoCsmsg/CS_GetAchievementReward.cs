using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_GetAchievementReward : IMessage<CS_GetAchievementReward>, IMessage, IEquatable<CS_GetAchievementReward>, IDeepCloneable<CS_GetAchievementReward>
{
	private static readonly MessageParser<CS_GetAchievementReward> _parser = new MessageParser<CS_GetAchievementReward>(() => new CS_GetAchievementReward());

	private UnknownFieldSet _unknownFields;

	public const int SystemIdFieldNumber = 1;

	private int systemId_;

	public const int AchievementIdFieldNumber = 2;

	private int achievementId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_GetAchievementReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AchievementReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SystemId
	{
		get
		{
			return systemId_;
		}
		set
		{
			systemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AchievementId
	{
		get
		{
			return achievementId_;
		}
		set
		{
			achievementId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_GetAchievementReward()
	{
	}

	[DebuggerNonUserCode]
	public CS_GetAchievementReward(CS_GetAchievementReward other)
		: this()
	{
		systemId_ = other.systemId_;
		achievementId_ = other.achievementId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_GetAchievementReward Clone()
	{
		return new CS_GetAchievementReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_GetAchievementReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_GetAchievementReward other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SystemId != other.SystemId)
		{
			return false;
		}
		if (AchievementId != other.AchievementId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SystemId != 0)
		{
			num ^= SystemId.GetHashCode();
		}
		if (AchievementId != 0)
		{
			num ^= AchievementId.GetHashCode();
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
		if (SystemId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(SystemId);
		}
		if (AchievementId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(AchievementId);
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
		if (SystemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SystemId);
		}
		if (AchievementId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AchievementId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_GetAchievementReward other)
	{
		if (other != null)
		{
			if (other.SystemId != 0)
			{
				SystemId = other.SystemId;
			}
			if (other.AchievementId != 0)
			{
				AchievementId = other.AchievementId;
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
				SystemId = input.ReadInt32();
				break;
			case 16u:
				AchievementId = input.ReadInt32();
				break;
			}
		}
	}
}
