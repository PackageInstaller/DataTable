using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoulLevelInfo : IMessage<ConfigDataSoulLevelInfo>, IMessage, IEquatable<ConfigDataSoulLevelInfo>, IDeepCloneable<ConfigDataSoulLevelInfo>
{
	private static readonly MessageParser<ConfigDataSoulLevelInfo> _parser = new MessageParser<ConfigDataSoulLevelInfo>(() => new ConfigDataSoulLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ExpFieldNumber = 3;

	private int Exp_;

	public const int UnlockCountFieldNumber = 4;

	private int UnlockCount_;

	public const int NeedPlayerLevelFieldNumber = 5;

	private int NeedPlayerLevel_;

	public const int KeepRatioFieldNumber = 6;

	private int KeepRatio_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSoulLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoulLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockCount
	{
		get
		{
			return UnlockCount_;
		}
		set
		{
			UnlockCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NeedPlayerLevel
	{
		get
		{
			return NeedPlayerLevel_;
		}
		set
		{
			NeedPlayerLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KeepRatio
	{
		get
		{
			return KeepRatio_;
		}
		set
		{
			KeepRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulLevelInfo(ConfigDataSoulLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Exp_ = p1.Exp_;
		UnlockCount_ = p1.UnlockCount_;
		NeedPlayerLevel_ = p1.NeedPlayerLevel_;
		KeepRatio_ = p1.KeepRatio_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulLevelInfo Clone()
	{
		return new ConfigDataSoulLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSoulLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulLevelInfo p1)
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
		if (Exp != p1.Exp)
		{
			return false;
		}
		if (UnlockCount != p1.UnlockCount)
		{
			return false;
		}
		if (NeedPlayerLevel != p1.NeedPlayerLevel)
		{
			return false;
		}
		if (KeepRatio != p1.KeepRatio)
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
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		if (UnlockCount != 0)
		{
			num ^= UnlockCount.GetHashCode();
		}
		if (NeedPlayerLevel != 0)
		{
			num ^= NeedPlayerLevel.GetHashCode();
		}
		if (KeepRatio != 0)
		{
			num ^= KeepRatio.GetHashCode();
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
		if (Exp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Exp);
		}
		if (UnlockCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(UnlockCount);
		}
		if (NeedPlayerLevel != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(NeedPlayerLevel);
		}
		if (KeepRatio != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(KeepRatio);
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
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (UnlockCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockCount);
		}
		if (NeedPlayerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedPlayerLevel);
		}
		if (KeepRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KeepRatio);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoulLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Exp != 0)
			{
				Exp = p1.Exp;
			}
			if (p1.UnlockCount != 0)
			{
				UnlockCount = p1.UnlockCount;
			}
			if (p1.NeedPlayerLevel != 0)
			{
				NeedPlayerLevel = p1.NeedPlayerLevel;
			}
			if (p1.KeepRatio != 0)
			{
				KeepRatio = p1.KeepRatio;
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
				Exp = p1.ReadInt32();
				break;
			case 32u:
				UnlockCount = p1.ReadInt32();
				break;
			case 40u:
				NeedPlayerLevel = p1.ReadInt32();
				break;
			case 48u:
				KeepRatio = p1.ReadInt32();
				break;
			}
		}
	}
}
