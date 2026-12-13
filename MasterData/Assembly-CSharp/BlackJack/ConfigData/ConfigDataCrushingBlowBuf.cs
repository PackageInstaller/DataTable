using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCrushingBlowBuf : IMessage<ConfigDataCrushingBlowBuf>, IMessage, IEquatable<ConfigDataCrushingBlowBuf>, IDeepCloneable<ConfigDataCrushingBlowBuf>
{
	private static readonly MessageParser<ConfigDataCrushingBlowBuf> _parser = new MessageParser<ConfigDataCrushingBlowBuf>(() => new ConfigDataCrushingBlowBuf());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelDiffFieldNumber = 3;

	private int LevelDiff_;

	public const int BuffIDFieldNumber = 4;

	private int BuffID_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCrushingBlowBuf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCrushingBlowBufReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelDiff
	{
		get
		{
			return LevelDiff_;
		}
		set
		{
			LevelDiff_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BuffID
	{
		get
		{
			return BuffID_;
		}
		set
		{
			BuffID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCrushingBlowBuf()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCrushingBlowBuf(ConfigDataCrushingBlowBuf _1)
		: this()
	{
		ID_ = _1.ID_;
		LevelDiff_ = _1.LevelDiff_;
		BuffID_ = _1.BuffID_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCrushingBlowBuf Clone()
	{
		return new ConfigDataCrushingBlowBuf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCrushingBlowBuf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCrushingBlowBuf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (LevelDiff != _1.LevelDiff)
		{
			return false;
		}
		if (BuffID != _1.BuffID)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (LevelDiff != 0)
		{
			num ^= LevelDiff.GetHashCode();
		}
		if (BuffID != 0)
		{
			num ^= BuffID.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (LevelDiff != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LevelDiff);
		}
		if (BuffID != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BuffID);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (LevelDiff != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelDiff);
		}
		if (BuffID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffID);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCrushingBlowBuf _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.LevelDiff != 0)
			{
				LevelDiff = _1.LevelDiff;
			}
			if (_1.BuffID != 0)
			{
				BuffID = _1.BuffID;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				LevelDiff = _1.ReadInt32();
				break;
			case 32u:
				BuffID = _1.ReadInt32();
				break;
			}
		}
	}
}
