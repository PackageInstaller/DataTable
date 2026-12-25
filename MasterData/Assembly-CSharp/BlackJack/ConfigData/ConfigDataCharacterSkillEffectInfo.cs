using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterSkillEffectInfo : IMessage<ConfigDataCharacterSkillEffectInfo>, IMessage, IEquatable<ConfigDataCharacterSkillEffectInfo>, IDeepCloneable<ConfigDataCharacterSkillEffectInfo>
{
	private static readonly MessageParser<ConfigDataCharacterSkillEffectInfo> _parser = new MessageParser<ConfigDataCharacterSkillEffectInfo>(() => new ConfigDataCharacterSkillEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int SuffixFieldNumber = 4;

	private string Suffix_ = "";

	public const int IconFieldNumber = 5;

	private string Icon_ = "";

	public const int DramaFieldNumber = 6;

	private string Drama_ = "";

	public const int CooperateCharIdFieldNumber = 7;

	private int CooperateCharId_;

	public const int NameStrKeyFieldNumber = 8;

	private string NameStrKey_ = "";

	public const int UnLockDesTextStrKeyFieldNumber = 9;

	private string UnLockDesTextStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterSkillEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterSkillEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Suffix
	{
		get
		{
			return Suffix_;
		}
		set
		{
			Suffix_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string Drama
	{
		get
		{
			return Drama_;
		}
		set
		{
			Drama_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int CooperateCharId
	{
		get
		{
			return CooperateCharId_;
		}
		set
		{
			CooperateCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public string UnLockDesTextStrKey
	{
		get
		{
			return UnLockDesTextStrKey_;
		}
		set
		{
			UnLockDesTextStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnLockDesText => ConfigDataUtils._0024Shb(UnLockDesTextStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterSkillEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterSkillEffectInfo(ConfigDataCharacterSkillEffectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharId_ = p1.CharId_;
		Suffix_ = p1.Suffix_;
		Icon_ = p1.Icon_;
		Drama_ = p1.Drama_;
		CooperateCharId_ = p1.CooperateCharId_;
		NameStrKey_ = p1.NameStrKey_;
		UnLockDesTextStrKey_ = p1.UnLockDesTextStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterSkillEffectInfo Clone()
	{
		return new ConfigDataCharacterSkillEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterSkillEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterSkillEffectInfo p1)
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
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (Suffix != p1.Suffix)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (Drama != p1.Drama)
		{
			return false;
		}
		if (CooperateCharId != p1.CooperateCharId)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (UnLockDesTextStrKey != p1.UnLockDesTextStrKey)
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (Suffix.Length != 0)
		{
			num ^= Suffix.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (Drama.Length != 0)
		{
			num ^= Drama.GetHashCode();
		}
		if (CooperateCharId != 0)
		{
			num ^= CooperateCharId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (UnLockDesTextStrKey.Length != 0)
		{
			num ^= UnLockDesTextStrKey.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharId);
		}
		if (Suffix.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Suffix);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Icon);
		}
		if (Drama.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(Drama);
		}
		if (CooperateCharId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(CooperateCharId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(NameStrKey);
		}
		if (UnLockDesTextStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(UnLockDesTextStrKey);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (Suffix.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Suffix);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (Drama.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Drama);
		}
		if (CooperateCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CooperateCharId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (UnLockDesTextStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnLockDesTextStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterSkillEffectInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.Suffix.Length != 0)
			{
				Suffix = p1.Suffix;
			}
			if (p1.Icon.Length != 0)
			{
				Icon = p1.Icon;
			}
			if (p1.Drama.Length != 0)
			{
				Drama = p1.Drama;
			}
			if (p1.CooperateCharId != 0)
			{
				CooperateCharId = p1.CooperateCharId;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.UnLockDesTextStrKey.Length != 0)
			{
				UnLockDesTextStrKey = p1.UnLockDesTextStrKey;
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
				CharId = p1.ReadInt32();
				break;
			case 34u:
				Suffix = string.Intern(p1.ReadString());
				break;
			case 42u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 50u:
				Drama = string.Intern(p1.ReadString());
				break;
			case 56u:
				CooperateCharId = p1.ReadInt32();
				break;
			case 66u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 74u:
				UnLockDesTextStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
