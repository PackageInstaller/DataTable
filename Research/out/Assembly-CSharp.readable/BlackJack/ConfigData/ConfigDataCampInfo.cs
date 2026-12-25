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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string UnlockInfo => ConfigDataUtils._0024Shb(UnlockInfoStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCampInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCampInfo(ConfigDataCampInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		Scene_ = p1.Scene_;
		MimImage_ = p1.MimImage_;
		CanChange_ = p1.CanChange_;
		StartTimeLine_ = p1.StartTimeLine_;
		Bgm_ = p1.Bgm_;
		WPBGMSetting_ = p1.WPBGMSetting_.Clone();
		NeedUnlock_ = p1.NeedUnlock_;
		IsInDoor_ = p1.IsInDoor_;
		NameStrKey_ = p1.NameStrKey_;
		UnlockInfoStrKey_ = p1.UnlockInfoStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCampInfo Clone()
	{
		return new ConfigDataCampInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCampInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCampInfo p1)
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
		if (Type != p1.Type)
		{
			return false;
		}
		if (Scene != p1.Scene)
		{
			return false;
		}
		if (MimImage != p1.MimImage)
		{
			return false;
		}
		if (CanChange != p1.CanChange)
		{
			return false;
		}
		if (StartTimeLine != p1.StartTimeLine)
		{
			return false;
		}
		if (Bgm != p1.Bgm)
		{
			return false;
		}
		if (!WPBGMSetting_.Equals(p1.WPBGMSetting_))
		{
			return false;
		}
		if (NeedUnlock != p1.NeedUnlock)
		{
			return false;
		}
		if (IsInDoor != p1.IsInDoor)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (UnlockInfoStrKey != p1.UnlockInfoStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Type != CampType.CampType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Type);
		}
		if (Scene.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Scene);
		}
		if (MimImage.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(MimImage);
		}
		if (CanChange)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(CanChange);
		}
		if (StartTimeLine != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(StartTimeLine);
		}
		if (Bgm.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(Bgm);
		}
		WPBGMSetting_.WriteTo(p1, _repeated_WPBGMSetting_codec);
		if (NeedUnlock)
		{
			p1.WriteRawTag(80);
			p1.WriteBool(NeedUnlock);
		}
		if (IsInDoor)
		{
			p1.WriteRawTag(88);
			p1.WriteBool(IsInDoor);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(NameStrKey);
		}
		if (UnlockInfoStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(UnlockInfoStrKey);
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
	public void MergeFrom(ConfigDataCampInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Type != CampType.CampType_Unknow)
		{
			Type = p1.Type;
		}
		if (p1.Scene.Length != 0)
		{
			Scene = p1.Scene;
		}
		if (p1.MimImage.Length != 0)
		{
			MimImage = p1.MimImage;
		}
		if (p1.CanChange)
		{
			CanChange = p1.CanChange;
		}
		if (p1.StartTimeLine != 0)
		{
			StartTimeLine = p1.StartTimeLine;
		}
		if (p1.Bgm.Length != 0)
		{
			Bgm = p1.Bgm;
		}
		if (WPBGMSetting_ == CommonFields.DefaultWPBGMs)
		{
			WPBGMSetting_ = CommonFields.TempWPBGMs;
			WPBGMSetting_.Add(p1.WPBGMSetting_);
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
			WPBGMSetting_.Add(p1.WPBGMSetting_);
		}
		if (p1.NeedUnlock)
		{
			NeedUnlock = p1.NeedUnlock;
		}
		if (p1.IsInDoor)
		{
			IsInDoor = p1.IsInDoor;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.UnlockInfoStrKey.Length != 0)
		{
			UnlockInfoStrKey = p1.UnlockInfoStrKey;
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
				Type_ = (CampType)p1.ReadEnum();
				break;
			case 34u:
				Scene = string.Intern(p1.ReadString());
				break;
			case 42u:
				MimImage = string.Intern(p1.ReadString());
				break;
			case 48u:
				CanChange = p1.ReadBool();
				break;
			case 56u:
				StartTimeLine = p1.ReadInt32();
				break;
			case 66u:
				Bgm = string.Intern(p1.ReadString());
				break;
			case 74u:
				if (WPBGMSetting_ == CommonFields.DefaultWPBGMs)
				{
					WPBGMSetting_ = CommonFields.TempWPBGMs;
					WPBGMSetting_.AddEntriesFrom(p1, _repeated_WPBGMSetting_codec);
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
					WPBGMSetting_.AddEntriesFrom(p1, _repeated_WPBGMSetting_codec);
				}
				break;
			case 80u:
				NeedUnlock = p1.ReadBool();
				break;
			case 88u:
				IsInDoor = p1.ReadBool();
				break;
			case 98u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 106u:
				UnlockInfoStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
