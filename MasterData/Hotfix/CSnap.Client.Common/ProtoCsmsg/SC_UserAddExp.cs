using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_UserAddExp : IMessage<SC_UserAddExp>, IMessage, IEquatable<SC_UserAddExp>, IDeepCloneable<SC_UserAddExp>
{
	private static readonly MessageParser<SC_UserAddExp> _parser = new MessageParser<SC_UserAddExp>(() => new SC_UserAddExp());

	private UnknownFieldSet _unknownFields;

	public const int LevelFieldNumber = 1;

	private int level_;

	public const int ExpFieldNumber = 2;

	private long exp_;

	public const int RewardFieldNumber = 3;

	private static readonly MapField<int, long>.Codec _map_reward_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 26u);

	private readonly MapField<int, long> reward_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_UserAddExp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(11);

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
	public long Exp
	{
		get
		{
			return exp_;
		}
		set
		{
			exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> Reward => reward_;

	[DebuggerNonUserCode]
	public SC_UserAddExp()
	{
	}

	[DebuggerNonUserCode]
	public SC_UserAddExp(SC_UserAddExp other)
		: this()
	{
		level_ = other.level_;
		exp_ = other.exp_;
		reward_ = other.reward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UserAddExp Clone()
	{
		return new SC_UserAddExp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UserAddExp);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UserAddExp other)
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
		if (Exp != other.Exp)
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
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Exp != 0L)
		{
			num ^= Exp.GetHashCode();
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
		if (Level != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Level);
		}
		if (Exp != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(Exp);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Exp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Exp);
		}
		num += reward_.CalculateSize(_map_reward_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UserAddExp other)
	{
		if (other != null)
		{
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.Exp != 0L)
			{
				Exp = other.Exp;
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
				Level = input.ReadInt32();
				break;
			case 16u:
				Exp = input.ReadInt64();
				break;
			case 26u:
				reward_.AddEntriesFrom(input, _map_reward_codec);
				break;
			}
		}
	}
}
