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

	public string AssistName => ConfigDataUtils._0024Shb(SceneNameStrKey);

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

	public string AssistDesc => ConfigDataUtils._0024Shb(AssistDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeAchieveAssistInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeAchieveAssistInfo(ConfigDataAbysslChallengeAchieveAssistInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		Icon_ = p1.Icon_;
		SceneNameStrKey_ = p1.SceneNameStrKey_;
		AssistDescStrKey_ = p1.AssistDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeAchieveAssistInfo Clone()
	{
		return new ConfigDataAbysslChallengeAchieveAssistInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataAbysslChallengeAchieveAssistInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeAchieveAssistInfo p1)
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
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (SceneNameStrKey != p1.SceneNameStrKey)
		{
			return false;
		}
		if (AssistDescStrKey != p1.AssistDescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (VersionTag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VersionTag);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Icon);
		}
		if (SceneNameStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(SceneNameStrKey);
		}
		if (AssistDescStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(AssistDescStrKey);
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
	public void MergeFrom(ConfigDataAbysslChallengeAchieveAssistInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.VersionTag != 0)
			{
				VersionTag = p1.VersionTag;
			}
			if (p1.Icon.Length != 0)
			{
				Icon = p1.Icon;
			}
			if (p1.SceneNameStrKey.Length != 0)
			{
				SceneNameStrKey = p1.SceneNameStrKey;
			}
			if (p1.AssistDescStrKey.Length != 0)
			{
				AssistDescStrKey = p1.AssistDescStrKey;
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
				VersionTag = p1.ReadInt32();
				break;
			case 34u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 42u:
				SceneNameStrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				AssistDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
