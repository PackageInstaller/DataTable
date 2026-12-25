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
	public ConfigDataCrushingBlowBuf(ConfigDataCrushingBlowBuf p1)
		: this()
	{
		ID_ = p1.ID_;
		LevelDiff_ = p1.LevelDiff_;
		BuffID_ = p1.BuffID_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCrushingBlowBuf Clone()
	{
		return new ConfigDataCrushingBlowBuf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCrushingBlowBuf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCrushingBlowBuf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (LevelDiff != p1.LevelDiff)
		{
			return false;
		}
		if (BuffID != p1.BuffID)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (LevelDiff != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LevelDiff);
		}
		if (BuffID != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BuffID);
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
	public void MergeFrom(ConfigDataCrushingBlowBuf p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.LevelDiff != 0)
			{
				LevelDiff = p1.LevelDiff;
			}
			if (p1.BuffID != 0)
			{
				BuffID = p1.BuffID;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				LevelDiff = p1.ReadInt32();
				break;
			case 32u:
				BuffID = p1.ReadInt32();
				break;
			}
		}
	}
}
