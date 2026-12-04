using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_UserLevelUp : IMessage<SC_UserLevelUp>, IMessage, IEquatable<SC_UserLevelUp>, IDeepCloneable<SC_UserLevelUp>
{
	private static readonly MessageParser<SC_UserLevelUp> _parser = new MessageParser<SC_UserLevelUp>(() => new SC_UserLevelUp());

	private UnknownFieldSet _unknownFields;

	public const int OrgLevelFieldNumber = 1;

	private int orgLevel_;

	public const int NewLevelFieldNumber = 2;

	private int newLevel_;

	public const int RewardFieldNumber = 3;

	private static readonly MapField<int, long>.Codec _map_reward_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 26u);

	private readonly MapField<int, long> reward_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_UserLevelUp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int OrgLevel
	{
		get
		{
			return orgLevel_;
		}
		set
		{
			orgLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NewLevel
	{
		get
		{
			return newLevel_;
		}
		set
		{
			newLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> Reward => reward_;

	[DebuggerNonUserCode]
	public SC_UserLevelUp()
	{
	}

	[DebuggerNonUserCode]
	public SC_UserLevelUp(SC_UserLevelUp other)
		: this()
	{
		orgLevel_ = other.orgLevel_;
		newLevel_ = other.newLevel_;
		reward_ = other.reward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UserLevelUp Clone()
	{
		return new SC_UserLevelUp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UserLevelUp);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UserLevelUp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OrgLevel != other.OrgLevel)
		{
			return false;
		}
		if (NewLevel != other.NewLevel)
		{
			return false;
		}
		if (!Reward.Equals(other.Reward))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OrgLevel != 0)
		{
			num ^= OrgLevel.GetHashCode();
		}
		if (NewLevel != 0)
		{
			num ^= NewLevel.GetHashCode();
		}
		num ^= Reward.GetHashCode();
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
		if (OrgLevel != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(OrgLevel);
		}
		if (NewLevel != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(NewLevel);
		}
		reward_.WriteTo(output, _map_reward_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OrgLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OrgLevel);
		}
		if (NewLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewLevel);
		}
		num += reward_.CalculateSize(_map_reward_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UserLevelUp other)
	{
		if (other != null)
		{
			if (other.OrgLevel != 0)
			{
				OrgLevel = other.OrgLevel;
			}
			if (other.NewLevel != 0)
			{
				NewLevel = other.NewLevel;
			}
			reward_.Add(other.reward_);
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
				OrgLevel = input.ReadInt32();
				break;
			case 16u:
				NewLevel = input.ReadInt32();
				break;
			case 26u:
				reward_.AddEntriesFrom(input, _map_reward_codec);
				break;
			}
		}
	}
}
