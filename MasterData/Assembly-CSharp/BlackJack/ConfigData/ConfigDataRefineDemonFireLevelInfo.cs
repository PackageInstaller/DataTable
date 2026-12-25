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
	public ConfigDataRefineDemonFireLevelInfo(ConfigDataRefineDemonFireLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RefineDemonFireLevel_ = p1.RefineDemonFireLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonFireLevelInfo Clone()
	{
		return new ConfigDataRefineDemonFireLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRefineDemonFireLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRefineDemonFireLevelInfo p1)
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
		if (RefineDemonFireLevel != p1.RefineDemonFireLevel)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (RefineDemonFireLevel != RefineDemonFireLevel.RefineDemonFireLevel_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)RefineDemonFireLevel);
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
	public void MergeFrom(ConfigDataRefineDemonFireLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.RefineDemonFireLevel != RefineDemonFireLevel.RefineDemonFireLevel_Unknow)
			{
				RefineDemonFireLevel = p1.RefineDemonFireLevel;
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
				RefineDemonFireLevel_ = (RefineDemonFireLevel)p1.ReadEnum();
				break;
			}
		}
	}
}
