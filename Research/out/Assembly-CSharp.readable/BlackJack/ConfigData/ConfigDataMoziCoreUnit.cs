using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMoziCoreUnit : IMessage<ConfigDataMoziCoreUnit>, IMessage, IEquatable<ConfigDataMoziCoreUnit>, IDeepCloneable<ConfigDataMoziCoreUnit>
{
	private static readonly MessageParser<ConfigDataMoziCoreUnit> _parser = new MessageParser<ConfigDataMoziCoreUnit>(() => new ConfigDataMoziCoreUnit());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int InherentBufIDFieldNumber = 3;

	private int InherentBufID_;

	public const int BossLevelFieldNumber = 4;

	private int BossLevel_;

	public const int BossSkillNumFieldNumber = 5;

	private int BossSkillNum_;

	public const int IconFieldNumber = 6;

	private string Icon_ = "";

	public const int SkillStageFieldNumber = 7;

	private int SkillStage_;

	public const int CoreQualityFieldNumber = 8;

	private int CoreQuality_;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public const int UnlockMessageStrKeyFieldNumber = 10;

	private string UnlockMessageStrKey_ = "";

	public const int WarningInfoStrKeyFieldNumber = 11;

	private string WarningInfoStrKey_ = "";

	public const int CoreTipsInfoStrKeyFieldNumber = 12;

	private string CoreTipsInfoStrKey_ = "";

	public const int CoreItemTipsInfoStrKeyFieldNumber = 13;

	private string CoreItemTipsInfoStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMoziCoreUnit> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMoziCoreUnitReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int InherentBufID
	{
		get
		{
			return InherentBufID_;
		}
		set
		{
			InherentBufID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossLevel
	{
		get
		{
			return BossLevel_;
		}
		set
		{
			BossLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossSkillNum
	{
		get
		{
			return BossSkillNum_;
		}
		set
		{
			BossSkillNum_ = value;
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
	public int SkillStage
	{
		get
		{
			return SkillStage_;
		}
		set
		{
			SkillStage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CoreQuality
	{
		get
		{
			return CoreQuality_;
		}
		set
		{
			CoreQuality_ = value;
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
	public string UnlockMessageStrKey
	{
		get
		{
			return UnlockMessageStrKey_;
		}
		set
		{
			UnlockMessageStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockMessage => ConfigDataUtils._0024Shb(UnlockMessageStrKey);

	[DebuggerNonUserCode]
	public string WarningInfoStrKey
	{
		get
		{
			return WarningInfoStrKey_;
		}
		set
		{
			WarningInfoStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string WarningInfo => ConfigDataUtils._0024Shb(WarningInfoStrKey);

	[DebuggerNonUserCode]
	public string CoreTipsInfoStrKey
	{
		get
		{
			return CoreTipsInfoStrKey_;
		}
		set
		{
			CoreTipsInfoStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CoreTipsInfo => ConfigDataUtils._0024Shb(CoreTipsInfoStrKey);

	[DebuggerNonUserCode]
	public string CoreItemTipsInfoStrKey
	{
		get
		{
			return CoreItemTipsInfoStrKey_;
		}
		set
		{
			CoreItemTipsInfoStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CoreItemTipsInfo => ConfigDataUtils._0024Shb(CoreItemTipsInfoStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMoziCoreUnit()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziCoreUnit(ConfigDataMoziCoreUnit p1)
		: this()
	{
		ID_ = p1.ID_;
		InherentBufID_ = p1.InherentBufID_;
		BossLevel_ = p1.BossLevel_;
		BossSkillNum_ = p1.BossSkillNum_;
		Icon_ = p1.Icon_;
		SkillStage_ = p1.SkillStage_;
		CoreQuality_ = p1.CoreQuality_;
		NameStrKey_ = p1.NameStrKey_;
		UnlockMessageStrKey_ = p1.UnlockMessageStrKey_;
		WarningInfoStrKey_ = p1.WarningInfoStrKey_;
		CoreTipsInfoStrKey_ = p1.CoreTipsInfoStrKey_;
		CoreItemTipsInfoStrKey_ = p1.CoreItemTipsInfoStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziCoreUnit Clone()
	{
		return new ConfigDataMoziCoreUnit(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMoziCoreUnit);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoziCoreUnit p1)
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
		if (InherentBufID != p1.InherentBufID)
		{
			return false;
		}
		if (BossLevel != p1.BossLevel)
		{
			return false;
		}
		if (BossSkillNum != p1.BossSkillNum)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (SkillStage != p1.SkillStage)
		{
			return false;
		}
		if (CoreQuality != p1.CoreQuality)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (UnlockMessageStrKey != p1.UnlockMessageStrKey)
		{
			return false;
		}
		if (WarningInfoStrKey != p1.WarningInfoStrKey)
		{
			return false;
		}
		if (CoreTipsInfoStrKey != p1.CoreTipsInfoStrKey)
		{
			return false;
		}
		if (CoreItemTipsInfoStrKey != p1.CoreItemTipsInfoStrKey)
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
		if (InherentBufID != 0)
		{
			num ^= InherentBufID.GetHashCode();
		}
		if (BossLevel != 0)
		{
			num ^= BossLevel.GetHashCode();
		}
		if (BossSkillNum != 0)
		{
			num ^= BossSkillNum.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (SkillStage != 0)
		{
			num ^= SkillStage.GetHashCode();
		}
		if (CoreQuality != 0)
		{
			num ^= CoreQuality.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (UnlockMessageStrKey.Length != 0)
		{
			num ^= UnlockMessageStrKey.GetHashCode();
		}
		if (WarningInfoStrKey.Length != 0)
		{
			num ^= WarningInfoStrKey.GetHashCode();
		}
		if (CoreTipsInfoStrKey.Length != 0)
		{
			num ^= CoreTipsInfoStrKey.GetHashCode();
		}
		if (CoreItemTipsInfoStrKey.Length != 0)
		{
			num ^= CoreItemTipsInfoStrKey.GetHashCode();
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
		if (InherentBufID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(InherentBufID);
		}
		if (BossLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BossLevel);
		}
		if (BossSkillNum != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BossSkillNum);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(Icon);
		}
		if (SkillStage != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(SkillStage);
		}
		if (CoreQuality != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CoreQuality);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(NameStrKey);
		}
		if (UnlockMessageStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(UnlockMessageStrKey);
		}
		if (WarningInfoStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(WarningInfoStrKey);
		}
		if (CoreTipsInfoStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(CoreTipsInfoStrKey);
		}
		if (CoreItemTipsInfoStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(CoreItemTipsInfoStrKey);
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
		if (InherentBufID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InherentBufID);
		}
		if (BossLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossLevel);
		}
		if (BossSkillNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossSkillNum);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (SkillStage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillStage);
		}
		if (CoreQuality != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CoreQuality);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (UnlockMessageStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockMessageStrKey);
		}
		if (WarningInfoStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WarningInfoStrKey);
		}
		if (CoreTipsInfoStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CoreTipsInfoStrKey);
		}
		if (CoreItemTipsInfoStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CoreItemTipsInfoStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMoziCoreUnit p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.InherentBufID != 0)
			{
				InherentBufID = p1.InherentBufID;
			}
			if (p1.BossLevel != 0)
			{
				BossLevel = p1.BossLevel;
			}
			if (p1.BossSkillNum != 0)
			{
				BossSkillNum = p1.BossSkillNum;
			}
			if (p1.Icon.Length != 0)
			{
				Icon = p1.Icon;
			}
			if (p1.SkillStage != 0)
			{
				SkillStage = p1.SkillStage;
			}
			if (p1.CoreQuality != 0)
			{
				CoreQuality = p1.CoreQuality;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.UnlockMessageStrKey.Length != 0)
			{
				UnlockMessageStrKey = p1.UnlockMessageStrKey;
			}
			if (p1.WarningInfoStrKey.Length != 0)
			{
				WarningInfoStrKey = p1.WarningInfoStrKey;
			}
			if (p1.CoreTipsInfoStrKey.Length != 0)
			{
				CoreTipsInfoStrKey = p1.CoreTipsInfoStrKey;
			}
			if (p1.CoreItemTipsInfoStrKey.Length != 0)
			{
				CoreItemTipsInfoStrKey = p1.CoreItemTipsInfoStrKey;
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
				InherentBufID = p1.ReadInt32();
				break;
			case 32u:
				BossLevel = p1.ReadInt32();
				break;
			case 40u:
				BossSkillNum = p1.ReadInt32();
				break;
			case 50u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 56u:
				SkillStage = p1.ReadInt32();
				break;
			case 64u:
				CoreQuality = p1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 82u:
				UnlockMessageStrKey = string.Intern(p1.ReadString());
				break;
			case 90u:
				WarningInfoStrKey = string.Intern(p1.ReadString());
				break;
			case 98u:
				CoreTipsInfoStrKey = string.Intern(p1.ReadString());
				break;
			case 106u:
				CoreItemTipsInfoStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
