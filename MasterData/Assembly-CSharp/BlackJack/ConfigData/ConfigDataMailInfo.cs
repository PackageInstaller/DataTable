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

	public string Title => ConfigDataUtils._0024kGb(TitleStrKey);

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

	public string Content => ConfigDataUtils._0024kGb(ContentStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMailInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMailInfo(ConfigDataMailInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VersionTag_ = _1.VersionTag_;
		MailType_ = _1.MailType_;
		Attachments_ = _1.Attachments_.Clone();
		ExpiredTime_ = _1.ExpiredTime_;
		ReadExpiredTime_ = _1.ReadExpiredTime_;
		GotDeleted_ = _1.GotDeleted_;
		FuncType_ = _1.FuncType_;
		JumpFuncType_ = _1.JumpFuncType_;
		TitleStrKey_ = _1.TitleStrKey_;
		ContentStrKey_ = _1.ContentStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMailInfo Clone()
	{
		return new ConfigDataMailInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMailInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMailInfo _1)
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
		if (MailType != _1.MailType)
		{
			return false;
		}
		if (!Attachments_.Equals(_1.Attachments_))
		{
			return false;
		}
		if (ExpiredTime != _1.ExpiredTime)
		{
			return false;
		}
		if (ReadExpiredTime != _1.ReadExpiredTime)
		{
			return false;
		}
		if (GotDeleted != _1.GotDeleted)
		{
			return false;
		}
		if (FuncType != _1.FuncType)
		{
			return false;
		}
		if (JumpFuncType != _1.JumpFuncType)
		{
			return false;
		}
		if (TitleStrKey != _1.TitleStrKey)
		{
			return false;
		}
		if (ContentStrKey != _1.ContentStrKey)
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
		if (MailType != MailType.MailType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)MailType);
		}
		Attachments_.WriteTo(_1, _repeated_Attachments_codec);
		if (ExpiredTime != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteUInt32(ExpiredTime);
		}
		if (ReadExpiredTime != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteUInt32(ReadExpiredTime);
		}
		if (GotDeleted)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(GotDeleted);
		}
		if (FuncType != GameFunctionType.GameFunctionType_None)
		{
			_1.WriteRawTag(72);
			_1.WriteEnum((int)FuncType);
		}
		if (JumpFuncType != GameFunctionType.GameFunctionType_None)
		{
			_1.WriteRawTag(80);
			_1.WriteEnum((int)JumpFuncType);
		}
		if (TitleStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(TitleStrKey);
		}
		if (ContentStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(ContentStrKey);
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
	public void MergeFrom(ConfigDataMailInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.VersionTag != 0)
		{
			VersionTag = _1.VersionTag;
		}
		if (_1.MailType != MailType.MailType_Unknow)
		{
			MailType = _1.MailType;
		}
		if (Attachments_ == CommonFields.DefaultItemInfos)
		{
			Attachments_ = CommonFields.TempItemInfos;
			Attachments_.Add(_1.Attachments_);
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
			Attachments_.Add(_1.Attachments_);
		}
		if (_1.ExpiredTime != 0)
		{
			ExpiredTime = _1.ExpiredTime;
		}
		if (_1.ReadExpiredTime != 0)
		{
			ReadExpiredTime = _1.ReadExpiredTime;
		}
		if (_1.GotDeleted)
		{
			GotDeleted = _1.GotDeleted;
		}
		if (_1.FuncType != GameFunctionType.GameFunctionType_None)
		{
			FuncType = _1.FuncType;
		}
		if (_1.JumpFuncType != GameFunctionType.GameFunctionType_None)
		{
			JumpFuncType = _1.JumpFuncType;
		}
		if (_1.TitleStrKey.Length != 0)
		{
			TitleStrKey = _1.TitleStrKey;
		}
		if (_1.ContentStrKey.Length != 0)
		{
			ContentStrKey = _1.ContentStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 32u:
				MailType_ = (MailType)_1.ReadEnum();
				break;
			case 42u:
				if (Attachments_ == CommonFields.DefaultItemInfos)
				{
					Attachments_ = CommonFields.TempItemInfos;
					Attachments_.AddEntriesFrom(_1, _repeated_Attachments_codec);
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
					Attachments_.AddEntriesFrom(_1, _repeated_Attachments_codec);
				}
				break;
			case 48u:
				ExpiredTime = _1.ReadUInt32();
				break;
			case 56u:
				ReadExpiredTime = _1.ReadUInt32();
				break;
			case 64u:
				GotDeleted = _1.ReadBool();
				break;
			case 72u:
				FuncType_ = (GameFunctionType)_1.ReadEnum();
				break;
			case 80u:
				JumpFuncType_ = (GameFunctionType)_1.ReadEnum();
				break;
			case 90u:
				TitleStrKey = string.Intern(_1.ReadString());
				break;
			case 98u:
				ContentStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
