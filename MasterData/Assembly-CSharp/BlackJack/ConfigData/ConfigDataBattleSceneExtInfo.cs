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
	public ConfigDataBattleSceneExtInfo(ConfigDataBattleSceneExtInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		YongLevel_ = p1.YongLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneExtInfo Clone()
	{
		return new ConfigDataBattleSceneExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleSceneExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleSceneExtInfo p1)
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
		if (YongLevel != p1.YongLevel)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (YongLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(YongLevel);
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
	public void MergeFrom(ConfigDataBattleSceneExtInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.YongLevel != 0)
			{
				YongLevel = p1.YongLevel;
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
				YongLevel = p1.ReadInt32();
				break;
			}
		}
	}
}
