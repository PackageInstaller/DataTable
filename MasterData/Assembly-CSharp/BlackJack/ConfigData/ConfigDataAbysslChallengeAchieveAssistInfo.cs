using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAbysslChallengeAchieveAssistInfo : IMessage<ConfigDataAbysslChallengeAchieveAssistInfo>, IMessage, IEquatable<ConfigDataAbysslChallengeAchieveAssistInfo>, IDeepCloneable<ConfigDataAbysslChallengeAchieveAssistInfo>
{
	private static readonly MessageParser<ConfigDataAbysslChallengeAchieveAssistInfo> _parser = new MessageParser<ConfigDataAbysslChallengeAchieveAssistInfo>(() => new ConfigDataAbysslChallengeAchieveAssistInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int IconFieldNumber = 4;

	private string Icon_ = "";

	public const int SceneNameStrKeyFieldNumber = 5;

	private string SceneNameStrKey_ = "";

	public const int AssistDescStrKeyFieldNumber = 6;

	private string AssistDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAbysslChallengeAchieveAssistInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAbysslChallengeAchieveAssistInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SceneNameStrKey
	{
		get
		{
			return SceneNameStrKey_;
		}
		set
		{
			SceneNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string AssistName => ConfigDataUtils._0024MGb(SceneNameStrKey);

	[DebuggerNonUserCode]
	public string AssistDescStrKey
	{
		get
		{
			return AssistDescStrKey_;
		}
		set
		{
			AssistDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string AssistDesc => ConfigDataUtils._0024MGb(AssistDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeAchieveAssistInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeAchieveAssistInfo(ConfigDataAbysslChallengeAchieveAssistInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VersionTag_ = _1.VersionTag_;
		Icon_ = _1.Icon_;
		SceneNameStrKey_ = _1.SceneNameStrKey_;
		AssistDescStrKey_ = _1.AssistDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeAchieveAssistInfo Clone()
	{
		return new ConfigDataAbysslChallengeAchieveAssistInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAbysslChallengeAchieveAssistInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeAchieveAssistInfo _1)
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
		if (VersionTag != _1.VersionTag)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (SceneNameStrKey != _1.SceneNameStrKey)
		{
			return false;
		}
		if (AssistDescStrKey != _1.AssistDescStrKey)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (SceneNameStrKey.Length != 0)
		{
			num ^= SceneNameStrKey.GetHashCode();
		}
		if (AssistDescStrKey.Length != 0)
		{
			num ^= AssistDescStrKey.GetHashCode();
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
		if (VersionTag != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(VersionTag);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Icon);
		}
		if (SceneNameStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(SceneNameStrKey);
		}
		if (AssistDescStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(AssistDescStrKey);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (SceneNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SceneNameStrKey);
		}
		if (AssistDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AssistDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAbysslChallengeAchieveAssistInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.VersionTag != 0)
			{
				VersionTag = _1.VersionTag;
			}
			if (_1.Icon.Length != 0)
			{
				Icon = _1.Icon;
			}
			if (_1.SceneNameStrKey.Length != 0)
			{
				SceneNameStrKey = _1.SceneNameStrKey;
			}
			if (_1.AssistDescStrKey.Length != 0)
			{
				AssistDescStrKey = _1.AssistDescStrKey;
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
				VersionTag = _1.ReadInt32();
				break;
			case 34u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 42u:
				SceneNameStrKey = string.Intern(_1.ReadString());
				break;
			case 50u:
				AssistDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
