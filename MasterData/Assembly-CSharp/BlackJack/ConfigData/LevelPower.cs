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
	public LevelPower(LevelPower _1)
		: this()
	{
		Level_ = _1.Level_;
		BattlePower_ = _1.BattlePower_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LevelPower Clone()
	{
		return new LevelPower(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as LevelPower);
	}

	[DebuggerNonUserCode]
	public bool Equals(LevelPower _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (BattlePower != _1.BattlePower)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Level != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Level);
		}
		if (BattlePower != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BattlePower);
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
	public void MergeFrom(LevelPower _1)
	{
		if (_1 != null)
		{
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.BattlePower != 0)
			{
				BattlePower = _1.BattlePower;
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
				Level = _1.ReadInt32();
				break;
			case 16u:
				BattlePower = _1.ReadInt32();
				break;
			}
		}
	}
}
