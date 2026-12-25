using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMailInfo : IMessage<ConfigDataMailInfo>, IMessage, IEquatable<ConfigDataMailInfo>, IDeepCloneable<ConfigDataMailInfo>
{
	private static readonly MessageParser<ConfigDataMailInfo> _parser = new MessageParser<ConfigDataMailInfo>(() => new ConfigDataMailInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int MailTypeFieldNumber = 4;

	private MailType MailType_;

	public const int AttachmentsFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_Attachments_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Attachments_ = CommonFields.DefaultItemInfos;

	public const int ExpiredTimeFieldNumber = 6;

	private uint ExpiredTime_;

	public const int ReadExpiredTimeFieldNumber = 7;

	private uint ReadExpiredTime_;

	public const int GotDeletedFieldNumber = 8;

	private bool GotDeleted_;

	public const int FuncTypeFieldNumber = 9;

	private GameFunctionType FuncType_;

	public const int JumpFuncTypeFieldNumber = 10;

	private GameFunctionType JumpFuncType_;

	public const int TitleStrKeyFieldNumber = 11;

	private string TitleStrKey_ = "";

	public const int ContentStrKeyFieldNumber = 12;

	private string ContentStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMailInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMailInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MailType MailType
	{
		get
		{
			return MailType_;
		}
		set
		{
			MailType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Attachments => Attachments_;

	[DebuggerNonUserCode]
	public uint ExpiredTime
	{
		get
		{
			return ExpiredTime_;
		}
		set
		{
			ExpiredTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ReadExpiredTime
	{
		get
		{
			return ReadExpiredTime_;
		}
		set
		{
			ReadExpiredTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool GotDeleted
	{
		get
		{
			return GotDeleted_;
		}
		set
		{
			GotDeleted_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GameFunctionType FuncType
	{
		get
		{
			return FuncType_;
		}
		set
		{
			FuncType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GameFunctionType JumpFuncType
	{
		get
		{
			return JumpFuncType_;
		}
		set
		{
			JumpFuncType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024Shb(TitleStrKey);

	[DebuggerNonUserCode]
	public string ContentStrKey
	{
		get
		{
			return ContentStrKey_;
		}
		set
		{
			ContentStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Content => ConfigDataUtils._0024Shb(ContentStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMailInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMailInfo(ConfigDataMailInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		MailType_ = p1.MailType_;
		Attachments_ = p1.Attachments_.Clone();
		ExpiredTime_ = p1.ExpiredTime_;
		ReadExpiredTime_ = p1.ReadExpiredTime_;
		GotDeleted_ = p1.GotDeleted_;
		FuncType_ = p1.FuncType_;
		JumpFuncType_ = p1.JumpFuncType_;
		TitleStrKey_ = p1.TitleStrKey_;
		ContentStrKey_ = p1.ContentStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMailInfo Clone()
	{
		return new ConfigDataMailInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMailInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMailInfo p1)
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
		if (MailType != p1.MailType)
		{
			return false;
		}
		if (!Attachments_.Equals(p1.Attachments_))
		{
			return false;
		}
		if (ExpiredTime != p1.ExpiredTime)
		{
			return false;
		}
		if (ReadExpiredTime != p1.ReadExpiredTime)
		{
			return false;
		}
		if (GotDeleted != p1.GotDeleted)
		{
			return false;
		}
		if (FuncType != p1.FuncType)
		{
			return false;
		}
		if (JumpFuncType != p1.JumpFuncType)
		{
			return false;
		}
		if (TitleStrKey != p1.TitleStrKey)
		{
			return false;
		}
		if (ContentStrKey != p1.ContentStrKey)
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
		if (MailType != MailType.MailType_Unknow)
		{
			num ^= MailType.GetHashCode();
		}
		num ^= Attachments_.GetHashCode();
		if (ExpiredTime != 0)
		{
			num ^= ExpiredTime.GetHashCode();
		}
		if (ReadExpiredTime != 0)
		{
			num ^= ReadExpiredTime.GetHashCode();
		}
		if (GotDeleted)
		{
			num ^= GotDeleted.GetHashCode();
		}
		if (FuncType != GameFunctionType.GameFunctionType_None)
		{
			num ^= FuncType.GetHashCode();
		}
		if (JumpFuncType != GameFunctionType.GameFunctionType_None)
		{
			num ^= JumpFuncType.GetHashCode();
		}
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
		}
		if (ContentStrKey.Length != 0)
		{
			num ^= ContentStrKey.GetHashCode();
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
		if (MailType != MailType.MailType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)MailType);
		}
		Attachments_.WriteTo(p1, _repeated_Attachments_codec);
		if (ExpiredTime != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteUInt32(ExpiredTime);
		}
		if (ReadExpiredTime != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteUInt32(ReadExpiredTime);
		}
		if (GotDeleted)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(GotDeleted);
		}
		if (FuncType != GameFunctionType.GameFunctionType_None)
		{
			p1.WriteRawTag(72);
			p1.WriteEnum((int)FuncType);
		}
		if (JumpFuncType != GameFunctionType.GameFunctionType_None)
		{
			p1.WriteRawTag(80);
			p1.WriteEnum((int)JumpFuncType);
		}
		if (TitleStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(TitleStrKey);
		}
		if (ContentStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(ContentStrKey);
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
		if (MailType != MailType.MailType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MailType);
		}
		num += Attachments_.CalculateSize(_repeated_Attachments_codec);
		if (ExpiredTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ExpiredTime);
		}
		if (ReadExpiredTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ReadExpiredTime);
		}
		if (GotDeleted)
		{
			num += 2;
		}
		if (FuncType != GameFunctionType.GameFunctionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FuncType);
		}
		if (JumpFuncType != GameFunctionType.GameFunctionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JumpFuncType);
		}
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (ContentStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ContentStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMailInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.VersionTag != 0)
		{
			VersionTag = p1.VersionTag;
		}
		if (p1.MailType != MailType.MailType_Unknow)
		{
			MailType = p1.MailType;
		}
		if (Attachments_ == CommonFields.DefaultItemInfos)
		{
			Attachments_ = CommonFields.TempItemInfos;
			Attachments_.Add(p1.Attachments_);
			if (Attachments_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Attachments_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Attachments_.Add(p1.Attachments_);
		}
		if (p1.ExpiredTime != 0)
		{
			ExpiredTime = p1.ExpiredTime;
		}
		if (p1.ReadExpiredTime != 0)
		{
			ReadExpiredTime = p1.ReadExpiredTime;
		}
		if (p1.GotDeleted)
		{
			GotDeleted = p1.GotDeleted;
		}
		if (p1.FuncType != GameFunctionType.GameFunctionType_None)
		{
			FuncType = p1.FuncType;
		}
		if (p1.JumpFuncType != GameFunctionType.GameFunctionType_None)
		{
			JumpFuncType = p1.JumpFuncType;
		}
		if (p1.TitleStrKey.Length != 0)
		{
			TitleStrKey = p1.TitleStrKey;
		}
		if (p1.ContentStrKey.Length != 0)
		{
			ContentStrKey = p1.ContentStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 32u:
				MailType_ = (MailType)p1.ReadEnum();
				break;
			case 42u:
				if (Attachments_ == CommonFields.DefaultItemInfos)
				{
					Attachments_ = CommonFields.TempItemInfos;
					Attachments_.AddEntriesFrom(p1, _repeated_Attachments_codec);
					if (Attachments_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Attachments_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Attachments_.AddEntriesFrom(p1, _repeated_Attachments_codec);
				}
				break;
			case 48u:
				ExpiredTime = p1.ReadUInt32();
				break;
			case 56u:
				ReadExpiredTime = p1.ReadUInt32();
				break;
			case 64u:
				GotDeleted = p1.ReadBool();
				break;
			case 72u:
				FuncType_ = (GameFunctionType)p1.ReadEnum();
				break;
			case 80u:
				JumpFuncType_ = (GameFunctionType)p1.ReadEnum();
				break;
			case 90u:
				TitleStrKey = string.Intern(p1.ReadString());
				break;
			case 98u:
				ContentStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
