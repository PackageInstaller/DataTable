using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class LevelPower : IMessage<LevelPower>, IMessage, IEquatable<LevelPower>, IDeepCloneable<LevelPower>
{
	private static readonly MessageParser<LevelPower> _parser = new MessageParser<LevelPower>(() => new LevelPower());

	private UnknownFieldSet _unknownFields;

	public const int LevelFieldNumber = 1;

	private int Level_;

	public const int BattlePowerFieldNumber = 2;

	private int BattlePower_;

	[DebuggerNonUserCode]
	public static MessageParser<LevelPower> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(137);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattlePower
	{
		get
		{
			return BattlePower_;
		}
		set
		{
			BattlePower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public LevelPower()
	{
	}

	[DebuggerNonUserCode]
	public LevelPower(LevelPower p1)
		: this()
	{
		Level_ = p1.Level_;
		BattlePower_ = p1.BattlePower_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LevelPower Clone()
	{
		return new LevelPower(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as LevelPower);
	}

	[DebuggerNonUserCode]
	public bool Equals(LevelPower p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (BattlePower != p1.BattlePower)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (BattlePower != 0)
		{
			num ^= BattlePower.GetHashCode();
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
		if (Level != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Level);
		}
		if (BattlePower != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattlePower);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (BattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattlePower);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LevelPower p1)
	{
		if (p1 != null)
		{
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.BattlePower != 0)
			{
				BattlePower = p1.BattlePower;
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
				Level = p1.ReadInt32();
				break;
			case 16u:
				BattlePower = p1.ReadInt32();
				break;
			}
		}
	}
}
