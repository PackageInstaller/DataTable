using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRefineDemonFireLevelInfo : IMessage<ConfigDataRefineDemonFireLevelInfo>, IMessage, IEquatable<ConfigDataRefineDemonFireLevelInfo>, IDeepCloneable<ConfigDataRefineDemonFireLevelInfo>
{
	private static readonly MessageParser<ConfigDataRefineDemonFireLevelInfo> _parser = new MessageParser<ConfigDataRefineDemonFireLevelInfo>(() => new ConfigDataRefineDemonFireLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RefineDemonFireLevelFieldNumber = 3;

	private RefineDemonFireLevel RefineDemonFireLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRefineDemonFireLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRefineDemonFireLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RefineDemonFireLevel RefineDemonFireLevel
	{
		get
		{
			return RefineDemonFireLevel_;
		}
		set
		{
			RefineDemonFireLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonFireLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonFireLevelInfo(ConfigDataRefineDemonFireLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RefineDemonFireLevel_ = _1.RefineDemonFireLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonFireLevelInfo Clone()
	{
		return new ConfigDataRefineDemonFireLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRefineDemonFireLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRefineDemonFireLevelInfo _1)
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
		if (RefineDemonFireLevel != _1.RefineDemonFireLevel)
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
		if (RefineDemonFireLevel != RefineDemonFireLevel.RefineDemonFireLevel_Unknow)
		{
			num ^= RefineDemonFireLevel.GetHashCode();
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
		if (RefineDemonFireLevel != RefineDemonFireLevel.RefineDemonFireLevel_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)RefineDemonFireLevel);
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
		if (RefineDemonFireLevel != RefineDemonFireLevel.RefineDemonFireLevel_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RefineDemonFireLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRefineDemonFireLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.RefineDemonFireLevel != RefineDemonFireLevel.RefineDemonFireLevel_Unknow)
			{
				RefineDemonFireLevel = _1.RefineDemonFireLevel;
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
				RefineDemonFireLevel_ = (RefineDemonFireLevel)_1.ReadEnum();
				break;
			}
		}
	}
}
