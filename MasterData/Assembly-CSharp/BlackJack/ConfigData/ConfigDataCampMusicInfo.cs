using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCampMusicInfo : IMessage<ConfigDataCampMusicInfo>, IMessage, IEquatable<ConfigDataCampMusicInfo>, IDeepCloneable<ConfigDataCampMusicInfo>
{
	private static readonly MessageParser<ConfigDataCampMusicInfo> _parser = new MessageParser<ConfigDataCampMusicInfo>(() => new ConfigDataCampMusicInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockConditionFieldNumber = 3;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockCondition_codec = FieldCodec.ForMessage(26u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockCondition_ = CommonFields.DefaultConditionInfos;

	public const int TypeFieldNumber = 4;

	private CampMusicType Type_;

	public const int MusicAssetPathFieldNumber = 5;

	private string MusicAssetPath_ = "";

	public const int MusicIconPathFieldNumber = 6;

	private string MusicIconPath_ = "";

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public const int UnlockErrorStrKeyFieldNumber = 8;

	private string UnlockErrorStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCampMusicInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCampMusicInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ConditionInfo> UnlockCondition => UnlockCondition_;

	[DebuggerNonUserCode]
	public CampMusicType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MusicAssetPath
	{
		get
		{
			return MusicAssetPath_;
		}
		set
		{
			MusicAssetPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MusicIconPath
	{
		get
		{
			return MusicIconPath_;
		}
		set
		{
			MusicIconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public string MusicName => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string UnlockErrorStrKey
	{
		get
		{
			return UnlockErrorStrKey_;
		}
		set
		{
			UnlockErrorStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockError => ConfigDataUtils._0024MGb(UnlockErrorStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCampMusicInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCampMusicInfo(ConfigDataCampMusicInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockCondition_ = _1.UnlockCondition_.Clone();
		Type_ = _1.Type_;
		MusicAssetPath_ = _1.MusicAssetPath_;
		MusicIconPath_ = _1.MusicIconPath_;
		NameStrKey_ = _1.NameStrKey_;
		UnlockErrorStrKey_ = _1.UnlockErrorStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCampMusicInfo Clone()
	{
		return new ConfigDataCampMusicInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCampMusicInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCampMusicInfo _1)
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
		if (!UnlockCondition_.Equals(_1.UnlockCondition_))
		{
			return false;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		if (MusicAssetPath != _1.MusicAssetPath)
		{
			return false;
		}
		if (MusicIconPath != _1.MusicIconPath)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (UnlockErrorStrKey != _1.UnlockErrorStrKey)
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
		num ^= UnlockCondition_.GetHashCode();
		if (Type != CampMusicType.CampMusicType_Unknow)
		{
			num ^= Type.GetHashCode();
		}
		if (MusicAssetPath.Length != 0)
		{
			num ^= MusicAssetPath.GetHashCode();
		}
		if (MusicIconPath.Length != 0)
		{
			num ^= MusicIconPath.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (UnlockErrorStrKey.Length != 0)
		{
			num ^= UnlockErrorStrKey.GetHashCode();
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
		UnlockCondition_.WriteTo(_1, _repeated_UnlockCondition_codec);
		if (Type != CampMusicType.CampMusicType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)Type);
		}
		if (MusicAssetPath.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(MusicAssetPath);
		}
		if (MusicIconPath.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(MusicIconPath);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
		}
		if (UnlockErrorStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(UnlockErrorStrKey);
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
		num += UnlockCondition_.CalculateSize(_repeated_UnlockCondition_codec);
		if (Type != CampMusicType.CampMusicType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (MusicAssetPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MusicAssetPath);
		}
		if (MusicIconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MusicIconPath);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (UnlockErrorStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockErrorStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCampMusicInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (UnlockCondition_ == CommonFields.DefaultConditionInfos)
		{
			UnlockCondition_ = CommonFields.TempConditionInfos;
			UnlockCondition_.Add(_1.UnlockCondition_);
			if (UnlockCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockCondition_.Add(_1.UnlockCondition_);
		}
		if (_1.Type != CampMusicType.CampMusicType_Unknow)
		{
			Type = _1.Type;
		}
		if (_1.MusicAssetPath.Length != 0)
		{
			MusicAssetPath = _1.MusicAssetPath;
		}
		if (_1.MusicIconPath.Length != 0)
		{
			MusicIconPath = _1.MusicIconPath;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.UnlockErrorStrKey.Length != 0)
		{
			UnlockErrorStrKey = _1.UnlockErrorStrKey;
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
			case 26u:
				if (UnlockCondition_ == CommonFields.DefaultConditionInfos)
				{
					UnlockCondition_ = CommonFields.TempConditionInfos;
					UnlockCondition_.AddEntriesFrom(_1, _repeated_UnlockCondition_codec);
					if (UnlockCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockCondition_.AddEntriesFrom(_1, _repeated_UnlockCondition_codec);
				}
				break;
			case 32u:
				Type_ = (CampMusicType)_1.ReadEnum();
				break;
			case 42u:
				MusicAssetPath = string.Intern(_1.ReadString());
				break;
			case 50u:
				MusicIconPath = string.Intern(_1.ReadString());
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				UnlockErrorStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
