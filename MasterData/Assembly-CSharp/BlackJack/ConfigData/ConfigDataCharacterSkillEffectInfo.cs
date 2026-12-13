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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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

	public string UnLockDesText => ConfigDataUtils._0024MGb(UnLockDesTextStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterSkillEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterSkillEffectInfo(ConfigDataCharacterSkillEffectInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CharId_ = _1.CharId_;
		Suffix_ = _1.Suffix_;
		Icon_ = _1.Icon_;
		Drama_ = _1.Drama_;
		CooperateCharId_ = _1.CooperateCharId_;
		NameStrKey_ = _1.NameStrKey_;
		UnLockDesTextStrKey_ = _1.UnLockDesTextStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterSkillEffectInfo Clone()
	{
		return new ConfigDataCharacterSkillEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterSkillEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterSkillEffectInfo _1)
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
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (Suffix != _1.Suffix)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (Drama != _1.Drama)
		{
			return false;
		}
		if (CooperateCharId != _1.CooperateCharId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (UnLockDesTextStrKey != _1.UnLockDesTextStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharId);
		}
		if (Suffix.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Suffix);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Icon);
		}
		if (Drama.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Drama);
		}
		if (CooperateCharId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(CooperateCharId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(NameStrKey);
		}
		if (UnLockDesTextStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(UnLockDesTextStrKey);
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
	public void MergeFrom(ConfigDataCharacterSkillEffectInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.Suffix.Length != 0)
			{
				Suffix = _1.Suffix;
			}
			if (_1.Icon.Length != 0)
			{
				Icon = _1.Icon;
			}
			if (_1.Drama.Length != 0)
			{
				Drama = _1.Drama;
			}
			if (_1.CooperateCharId != 0)
			{
				CooperateCharId = _1.CooperateCharId;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			if (_1.UnLockDesTextStrKey.Length != 0)
			{
				UnLockDesTextStrKey = _1.UnLockDesTextStrKey;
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
				CharId = _1.ReadInt32();
				break;
			case 34u:
				Suffix = string.Intern(_1.ReadString());
				break;
			case 42u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 50u:
				Drama = string.Intern(_1.ReadString());
				break;
			case 56u:
				CooperateCharId = _1.ReadInt32();
				break;
			case 66u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				UnLockDesTextStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
