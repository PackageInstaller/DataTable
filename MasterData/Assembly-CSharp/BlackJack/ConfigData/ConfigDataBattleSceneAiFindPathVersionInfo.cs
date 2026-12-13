using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleSceneAiFindPathVersionInfo : IMessage<ConfigDataBattleSceneAiFindPathVersionInfo>, IMessage, IEquatable<ConfigDataBattleSceneAiFindPathVersionInfo>, IDeepCloneable<ConfigDataBattleSceneAiFindPathVersionInfo>
{
	private static readonly MessageParser<ConfigDataBattleSceneAiFindPathVersionInfo> _parser = new MessageParser<ConfigDataBattleSceneAiFindPathVersionInfo>(() => new ConfigDataBattleSceneAiFindPathVersionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AiFindPathVersionFieldNumber = 3;

	private int AiFindPathVersion_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleSceneAiFindPathVersionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleSceneAiFindPathVersionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int AiFindPathVersion
	{
		get
		{
			return AiFindPathVersion_;
		}
		set
		{
			AiFindPathVersion_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneAiFindPathVersionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneAiFindPathVersionInfo(ConfigDataBattleSceneAiFindPathVersionInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		AiFindPathVersion_ = _1.AiFindPathVersion_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneAiFindPathVersionInfo Clone()
	{
		return new ConfigDataBattleSceneAiFindPathVersionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleSceneAiFindPathVersionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleSceneAiFindPathVersionInfo _1)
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
		if (AiFindPathVersion != _1.AiFindPathVersion)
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
		if (AiFindPathVersion != 0)
		{
			num ^= AiFindPathVersion.GetHashCode();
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
		if (AiFindPathVersion != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(AiFindPathVersion);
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
		if (AiFindPathVersion != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AiFindPathVersion);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleSceneAiFindPathVersionInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.AiFindPathVersion != 0)
			{
				AiFindPathVersion = _1.AiFindPathVersion;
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
				AiFindPathVersion = _1.ReadInt32();
				break;
			}
		}
	}
}
