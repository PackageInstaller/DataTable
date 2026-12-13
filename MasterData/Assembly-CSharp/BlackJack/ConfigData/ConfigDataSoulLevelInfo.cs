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
	public ConfigDataSoulLevelInfo(ConfigDataSoulLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Exp_ = _1.Exp_;
		UnlockCount_ = _1.UnlockCount_;
		NeedPlayerLevel_ = _1.NeedPlayerLevel_;
		KeepRatio_ = _1.KeepRatio_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulLevelInfo Clone()
	{
		return new ConfigDataSoulLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSoulLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulLevelInfo _1)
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
		if (Exp != _1.Exp)
		{
			return false;
		}
		if (UnlockCount != _1.UnlockCount)
		{
			return false;
		}
		if (NeedPlayerLevel != _1.NeedPlayerLevel)
		{
			return false;
		}
		if (KeepRatio != _1.KeepRatio)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Exp != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Exp);
		}
		if (UnlockCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(UnlockCount);
		}
		if (NeedPlayerLevel != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(NeedPlayerLevel);
		}
		if (KeepRatio != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(KeepRatio);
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
	public void MergeFrom(ConfigDataSoulLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Exp != 0)
			{
				Exp = _1.Exp;
			}
			if (_1.UnlockCount != 0)
			{
				UnlockCount = _1.UnlockCount;
			}
			if (_1.NeedPlayerLevel != 0)
			{
				NeedPlayerLevel = _1.NeedPlayerLevel;
			}
			if (_1.KeepRatio != 0)
			{
				KeepRatio = _1.KeepRatio;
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
				Exp = _1.ReadInt32();
				break;
			case 32u:
				UnlockCount = _1.ReadInt32();
				break;
			case 40u:
				NeedPlayerLevel = _1.ReadInt32();
				break;
			case 48u:
				KeepRatio = _1.ReadInt32();
				break;
			}
		}
	}
}
