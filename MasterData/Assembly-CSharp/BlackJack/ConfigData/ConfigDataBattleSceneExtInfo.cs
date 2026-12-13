using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleSceneExtInfo : IMessage<ConfigDataBattleSceneExtInfo>, IMessage, IEquatable<ConfigDataBattleSceneExtInfo>, IDeepCloneable<ConfigDataBattleSceneExtInfo>
{
	private static readonly MessageParser<ConfigDataBattleSceneExtInfo> _parser = new MessageParser<ConfigDataBattleSceneExtInfo>(() => new ConfigDataBattleSceneExtInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int YongLevelFieldNumber = 3;

	private int YongLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleSceneExtInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleSceneExtInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int YongLevel
	{
		get
		{
			return YongLevel_;
		}
		set
		{
			YongLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneExtInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneExtInfo(ConfigDataBattleSceneExtInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		YongLevel_ = _1.YongLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneExtInfo Clone()
	{
		return new ConfigDataBattleSceneExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleSceneExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleSceneExtInfo _1)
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
		if (YongLevel != _1.YongLevel)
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
		if (YongLevel != 0)
		{
			num ^= YongLevel.GetHashCode();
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
		if (YongLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(YongLevel);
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
		if (YongLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(YongLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleSceneExtInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.YongLevel != 0)
			{
				YongLevel = _1.YongLevel;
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
				YongLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
