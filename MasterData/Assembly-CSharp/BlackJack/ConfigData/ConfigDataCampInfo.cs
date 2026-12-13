using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCampInfo : IMessage<ConfigDataCampInfo>, IMessage, IEquatable<ConfigDataCampInfo>, IDeepCloneable<ConfigDataCampInfo>
{
	private static readonly MessageParser<ConfigDataCampInfo> _parser = new MessageParser<ConfigDataCampInfo>(() => new ConfigDataCampInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private CampType Type_;

	public const int SceneFieldNumber = 4;

	private string Scene_ = "";

	public const int MimImageFieldNumber = 5;

	private string MimImage_ = "";

	public const int CanChangeFieldNumber = 6;

	private bool CanChange_;

	public const int StartTimeLineFieldNumber = 7;

	private int StartTimeLine_;

	public const int BgmFieldNumber = 8;

	private string Bgm_ = "";

	public const int WPBGMSettingFieldNumber = 9;

	private static readonly FieldCodec<WPBGM> _repeated_WPBGMSetting_codec = FieldCodec.ForMessage(74u, WPBGM.Parser);

	private RepeatedField<WPBGM> WPBGMSetting_ = CommonFields.DefaultWPBGMs;

	public const int NeedUnlockFieldNumber = 10;

	private bool NeedUnlock_;

	public const int IsInDoorFieldNumber = 11;

	private bool IsInDoor_;

	public const int NameStrKeyFieldNumber = 12;

	private string NameStrKey_ = "";

	public const int UnlockInfoStrKeyFieldNumber = 13;

	private string UnlockInfoStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCampInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCampInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public CampType Type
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
	public string Scene
	{
		get
		{
			return Scene_;
		}
		set
		{
			Scene_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MimImage
	{
		get
		{
			return MimImage_;
		}
		set
		{
			MimImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool CanChange
	{
		get
		{
			return CanChange_;
		}
		set
		{
			CanChange_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartTimeLine
	{
		get
		{
			return StartTimeLine_;
		}
		set
		{
			StartTimeLine_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Bgm
	{
		get
		{
			return Bgm_;
		}
		set
		{
			Bgm_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<WPBGM> WPBGMSetting => WPBGMSetting_;

	[DebuggerNonUserCode]
	public bool NeedUnlock
	{
		get
		{
			return NeedUnlock_;
		}
		set
		{
			NeedUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsInDoor
	{
		get
		{
			return IsInDoor_;
		}
		set
		{
			IsInDoor_ = value;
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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public string UnlockInfoStrKey
	{
		get
		{
			return UnlockInfoStrKey_;
		}
		set
		{
			UnlockInfoStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockInfo => ConfigDataUtils._0024kGb(UnlockInfoStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCampInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCampInfo(ConfigDataCampInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Type_ = _1.Type_;
		Scene_ = _1.Scene_;
		MimImage_ = _1.MimImage_;
		CanChange_ = _1.CanChange_;
		StartTimeLine_ = _1.StartTimeLine_;
		Bgm_ = _1.Bgm_;
		WPBGMSetting_ = _1.WPBGMSetting_.Clone();
		NeedUnlock_ = _1.NeedUnlock_;
		IsInDoor_ = _1.IsInDoor_;
		NameStrKey_ = _1.NameStrKey_;
		UnlockInfoStrKey_ = _1.UnlockInfoStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCampInfo Clone()
	{
		return new ConfigDataCampInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCampInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCampInfo _1)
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
		if (Type != _1.Type)
		{
			return false;
		}
		if (Scene != _1.Scene)
		{
			return false;
		}
		if (MimImage != _1.MimImage)
		{
			return false;
		}
		if (CanChange != _1.CanChange)
		{
			return false;
		}
		if (StartTimeLine != _1.StartTimeLine)
		{
			return false;
		}
		if (Bgm != _1.Bgm)
		{
			return false;
		}
		if (!WPBGMSetting_.Equals(_1.WPBGMSetting_))
		{
			return false;
		}
		if (NeedUnlock != _1.NeedUnlock)
		{
			return false;
		}
		if (IsInDoor != _1.IsInDoor)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (UnlockInfoStrKey != _1.UnlockInfoStrKey)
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
		if (Type != CampType.CampType_Unknow)
		{
			num ^= Type.GetHashCode();
		}
		if (Scene.Length != 0)
		{
			num ^= Scene.GetHashCode();
		}
		if (MimImage.Length != 0)
		{
			num ^= MimImage.GetHashCode();
		}
		if (CanChange)
		{
			num ^= CanChange.GetHashCode();
		}
		if (StartTimeLine != 0)
		{
			num ^= StartTimeLine.GetHashCode();
		}
		if (Bgm.Length != 0)
		{
			num ^= Bgm.GetHashCode();
		}
		num ^= WPBGMSetting_.GetHashCode();
		if (NeedUnlock)
		{
			num ^= NeedUnlock.GetHashCode();
		}
		if (IsInDoor)
		{
			num ^= IsInDoor.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (UnlockInfoStrKey.Length != 0)
		{
			num ^= UnlockInfoStrKey.GetHashCode();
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
		if (Type != CampType.CampType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Type);
		}
		if (Scene.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Scene);
		}
		if (MimImage.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(MimImage);
		}
		if (CanChange)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(CanChange);
		}
		if (StartTimeLine != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(StartTimeLine);
		}
		if (Bgm.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(Bgm);
		}
		WPBGMSetting_.WriteTo(_1, _repeated_WPBGMSetting_codec);
		if (NeedUnlock)
		{
			_1.WriteRawTag(80);
			_1.WriteBool(NeedUnlock);
		}
		if (IsInDoor)
		{
			_1.WriteRawTag(88);
			_1.WriteBool(IsInDoor);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(NameStrKey);
		}
		if (UnlockInfoStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(UnlockInfoStrKey);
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
		if (Type != CampType.CampType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Scene.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Scene);
		}
		if (MimImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MimImage);
		}
		if (CanChange)
		{
			num += 2;
		}
		if (StartTimeLine != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartTimeLine);
		}
		if (Bgm.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Bgm);
		}
		num += WPBGMSetting_.CalculateSize(_repeated_WPBGMSetting_codec);
		if (NeedUnlock)
		{
			num += 2;
		}
		if (IsInDoor)
		{
			num += 2;
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (UnlockInfoStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockInfoStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCampInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Type != CampType.CampType_Unknow)
		{
			Type = _1.Type;
		}
		if (_1.Scene.Length != 0)
		{
			Scene = _1.Scene;
		}
		if (_1.MimImage.Length != 0)
		{
			MimImage = _1.MimImage;
		}
		if (_1.CanChange)
		{
			CanChange = _1.CanChange;
		}
		if (_1.StartTimeLine != 0)
		{
			StartTimeLine = _1.StartTimeLine;
		}
		if (_1.Bgm.Length != 0)
		{
			Bgm = _1.Bgm;
		}
		if (WPBGMSetting_ == CommonFields.DefaultWPBGMs)
		{
			WPBGMSetting_ = CommonFields.TempWPBGMs;
			WPBGMSetting_.Add(_1.WPBGMSetting_);
			if (WPBGMSetting_.Count != 0)
			{
				CommonFields.TempWPBGMs = new RepeatedField<WPBGM>();
			}
			else
			{
				WPBGMSetting_ = CommonFields.DefaultWPBGMs;
			}
		}
		else
		{
			WPBGMSetting_.Add(_1.WPBGMSetting_);
		}
		if (_1.NeedUnlock)
		{
			NeedUnlock = _1.NeedUnlock;
		}
		if (_1.IsInDoor)
		{
			IsInDoor = _1.IsInDoor;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.UnlockInfoStrKey.Length != 0)
		{
			UnlockInfoStrKey = _1.UnlockInfoStrKey;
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
				Type_ = (CampType)_1.ReadEnum();
				break;
			case 34u:
				Scene = string.Intern(_1.ReadString());
				break;
			case 42u:
				MimImage = string.Intern(_1.ReadString());
				break;
			case 48u:
				CanChange = _1.ReadBool();
				break;
			case 56u:
				StartTimeLine = _1.ReadInt32();
				break;
			case 66u:
				Bgm = string.Intern(_1.ReadString());
				break;
			case 74u:
				if (WPBGMSetting_ == CommonFields.DefaultWPBGMs)
				{
					WPBGMSetting_ = CommonFields.TempWPBGMs;
					WPBGMSetting_.AddEntriesFrom(_1, _repeated_WPBGMSetting_codec);
					if (WPBGMSetting_.Count != 0)
					{
						CommonFields.TempWPBGMs = new RepeatedField<WPBGM>();
					}
					else
					{
						WPBGMSetting_ = CommonFields.DefaultWPBGMs;
					}
				}
				else
				{
					WPBGMSetting_.AddEntriesFrom(_1, _repeated_WPBGMSetting_codec);
				}
				break;
			case 80u:
				NeedUnlock = _1.ReadBool();
				break;
			case 88u:
				IsInDoor = _1.ReadBool();
				break;
			case 98u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 106u:
				UnlockInfoStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
