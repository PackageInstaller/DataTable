using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class BPass : IMessage<BPass>, IMessage, IEquatable<BPass>, IDeepCloneable<BPass>
{
	private static readonly MessageParser<BPass> _parser = new MessageParser<BPass>(() => new BPass());

	private UnknownFieldSet _unknownFields;

	public const int LevelFieldNumber = 1;

	private int level_;

	public const int StageFieldNumber = 2;

	private int stage_;

	public const int ExpFieldNumber = 3;

	private int exp_;

	public const int LevelRewardFlagFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_levelRewardFlag_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> levelRewardFlag_ = new RepeatedField<int>();

	public const int HighLevelRewardFlagFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_highLevelRewardFlag_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> highLevelRewardFlag_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<BPass> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattlePassReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Stage
	{
		get
		{
			return stage_;
		}
		set
		{
			stage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Exp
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
	public RepeatedField<int> LevelRewardFlag => levelRewardFlag_;

	[DebuggerNonUserCode]
	public RepeatedField<int> HighLevelRewardFlag => highLevelRewardFlag_;

	[DebuggerNonUserCode]
	public BPass()
	{
	}

	[DebuggerNonUserCode]
	public BPass(BPass other)
		: this()
	{
		level_ = other.level_;
		stage_ = other.stage_;
		exp_ = other.exp_;
		levelRewardFlag_ = other.levelRewardFlag_.Clone();
		highLevelRewardFlag_ = other.highLevelRewardFlag_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public BPass Clone()
	{
		return new BPass(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as BPass);
	}

	[DebuggerNonUserCode]
	public bool Equals(BPass other)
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
		if (Stage != other.Stage)
		{
			return false;
		}
		if (Exp != other.Exp)
		{
			return false;
		}
		if (!levelRewardFlag_.Equals(other.levelRewardFlag_))
		{
			return false;
		}
		if (!highLevelRewardFlag_.Equals(other.highLevelRewardFlag_))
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
		if (Stage != 0)
		{
			num ^= Stage.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		num ^= levelRewardFlag_.GetHashCode();
		num ^= highLevelRewardFlag_.GetHashCode();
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
		if (Stage != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Stage);
		}
		if (Exp != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Exp);
		}
		levelRewardFlag_.WriteTo(output, _repeated_levelRewardFlag_codec);
		highLevelRewardFlag_.WriteTo(output, _repeated_highLevelRewardFlag_codec);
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
		if (Stage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Stage);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		num += levelRewardFlag_.CalculateSize(_repeated_levelRewardFlag_codec);
		num += highLevelRewardFlag_.CalculateSize(_repeated_highLevelRewardFlag_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BPass other)
	{
		if (other != null)
		{
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.Stage != 0)
			{
				Stage = other.Stage;
			}
			if (other.Exp != 0)
			{
				Exp = other.Exp;
			}
			levelRewardFlag_.Add(other.levelRewardFlag_);
			highLevelRewardFlag_.Add(other.highLevelRewardFlag_);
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
				Stage = input.ReadInt32();
				break;
			case 24u:
				Exp = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				levelRewardFlag_.AddEntriesFrom(input, _repeated_levelRewardFlag_codec);
				break;
			case 40u:
			case 42u:
				highLevelRewardFlag_.AddEntriesFrom(input, _repeated_highLevelRewardFlag_codec);
				break;
			}
		}
	}
}
