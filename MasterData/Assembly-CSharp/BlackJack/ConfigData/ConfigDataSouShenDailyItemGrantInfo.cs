using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenDailyItemGrantInfo : IMessage<ConfigDataSouShenDailyItemGrantInfo>, IMessage, IEquatable<ConfigDataSouShenDailyItemGrantInfo>, IDeepCloneable<ConfigDataSouShenDailyItemGrantInfo>
{
	private static readonly MessageParser<ConfigDataSouShenDailyItemGrantInfo> _parser = new MessageParser<ConfigDataSouShenDailyItemGrantInfo>(() => new ConfigDataSouShenDailyItemGrantInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int YaoChenNumFieldNumber = 3;

	private int YaoChenNum_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenDailyItemGrantInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenDailyItemGrantInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int YaoChenNum
	{
		get
		{
			return YaoChenNum_;
		}
		set
		{
			YaoChenNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenDailyItemGrantInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenDailyItemGrantInfo(ConfigDataSouShenDailyItemGrantInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		YaoChenNum_ = _1.YaoChenNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenDailyItemGrantInfo Clone()
	{
		return new ConfigDataSouShenDailyItemGrantInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenDailyItemGrantInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenDailyItemGrantInfo _1)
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
		if (YaoChenNum != _1.YaoChenNum)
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
		if (YaoChenNum != 0)
		{
			num ^= YaoChenNum.GetHashCode();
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
		if (YaoChenNum != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(YaoChenNum);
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
		if (YaoChenNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(YaoChenNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenDailyItemGrantInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.YaoChenNum != 0)
			{
				YaoChenNum = _1.YaoChenNum;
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
				YaoChenNum = _1.ReadInt32();
				break;
			}
		}
	}
}
