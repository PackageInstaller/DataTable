using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXianJianGameEnemyInfo : IMessage<ConfigDataXianJianGameEnemyInfo>, IMessage, IEquatable<ConfigDataXianJianGameEnemyInfo>, IDeepCloneable<ConfigDataXianJianGameEnemyInfo>
{
	private static readonly MessageParser<ConfigDataXianJianGameEnemyInfo> _parser = new MessageParser<ConfigDataXianJianGameEnemyInfo>(() => new ConfigDataXianJianGameEnemyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int HpFieldNumber = 3;

	private int Hp_;

	public const int SpeedFieldNumber = 4;

	private int Speed_;

	public const int XianJianKilledEffectTypeFieldNumber = 5;

	private XianJianKilledEffectType XianJianKilledEffectType_;

	public const int XianJianKilledEffectValueFieldNumber = 6;

	private int XianJianKilledEffectValue_;

	public const int XianJianKilledEffectValueExtraFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_XianJianKilledEffectValueExtra_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> XianJianKilledEffectValueExtra_ = CommonFields.DefaultInts;

	public const int XianJianArriveEffectTypeFieldNumber = 8;

	private XianJianArriveEffectType XianJianArriveEffectType_;

	public const int XianJianArriveEffectValueFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_XianJianArriveEffectValue_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> XianJianArriveEffectValue_ = CommonFields.DefaultInts;

	public const int FirstChangeRouteSecondFieldNumber = 10;

	private int FirstChangeRouteSecond_;

	public const int PrefabResPathFieldNumber = 11;

	private string PrefabResPath_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXianJianGameEnemyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXianJianGameEnemyInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Hp
	{
		get
		{
			return Hp_;
		}
		set
		{
			Hp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Speed
	{
		get
		{
			return Speed_;
		}
		set
		{
			Speed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public XianJianKilledEffectType XianJianKilledEffectType
	{
		get
		{
			return XianJianKilledEffectType_;
		}
		set
		{
			XianJianKilledEffectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int XianJianKilledEffectValue
	{
		get
		{
			return XianJianKilledEffectValue_;
		}
		set
		{
			XianJianKilledEffectValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> XianJianKilledEffectValueExtra => XianJianKilledEffectValueExtra_;

	[DebuggerNonUserCode]
	public XianJianArriveEffectType XianJianArriveEffectType
	{
		get
		{
			return XianJianArriveEffectType_;
		}
		set
		{
			XianJianArriveEffectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> XianJianArriveEffectValue => XianJianArriveEffectValue_;

	[DebuggerNonUserCode]
	public int FirstChangeRouteSecond
	{
		get
		{
			return FirstChangeRouteSecond_;
		}
		set
		{
			FirstChangeRouteSecond_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PrefabResPath
	{
		get
		{
			return PrefabResPath_;
		}
		set
		{
			PrefabResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGameEnemyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGameEnemyInfo(ConfigDataXianJianGameEnemyInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Hp_ = p1.Hp_;
		Speed_ = p1.Speed_;
		XianJianKilledEffectType_ = p1.XianJianKilledEffectType_;
		XianJianKilledEffectValue_ = p1.XianJianKilledEffectValue_;
		XianJianKilledEffectValueExtra_ = p1.XianJianKilledEffectValueExtra_.Clone();
		XianJianArriveEffectType_ = p1.XianJianArriveEffectType_;
		XianJianArriveEffectValue_ = p1.XianJianArriveEffectValue_.Clone();
		FirstChangeRouteSecond_ = p1.FirstChangeRouteSecond_;
		PrefabResPath_ = p1.PrefabResPath_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGameEnemyInfo Clone()
	{
		return new ConfigDataXianJianGameEnemyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataXianJianGameEnemyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXianJianGameEnemyInfo p1)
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
		if (Hp != p1.Hp)
		{
			return false;
		}
		if (Speed != p1.Speed)
		{
			return false;
		}
		if (XianJianKilledEffectType != p1.XianJianKilledEffectType)
		{
			return false;
		}
		if (XianJianKilledEffectValue != p1.XianJianKilledEffectValue)
		{
			return false;
		}
		if (!XianJianKilledEffectValueExtra_.Equals(p1.XianJianKilledEffectValueExtra_))
		{
			return false;
		}
		if (XianJianArriveEffectType != p1.XianJianArriveEffectType)
		{
			return false;
		}
		if (!XianJianArriveEffectValue_.Equals(p1.XianJianArriveEffectValue_))
		{
			return false;
		}
		if (FirstChangeRouteSecond != p1.FirstChangeRouteSecond)
		{
			return false;
		}
		if (PrefabResPath != p1.PrefabResPath)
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
		if (Hp != 0)
		{
			num ^= Hp.GetHashCode();
		}
		if (Speed != 0)
		{
			num ^= Speed.GetHashCode();
		}
		if (XianJianKilledEffectType != XianJianKilledEffectType.XianJianKilledEffectType_Unknow)
		{
			num ^= XianJianKilledEffectType.GetHashCode();
		}
		if (XianJianKilledEffectValue != 0)
		{
			num ^= XianJianKilledEffectValue.GetHashCode();
		}
		num ^= XianJianKilledEffectValueExtra_.GetHashCode();
		if (XianJianArriveEffectType != XianJianArriveEffectType.XianJianArriveEffectType_Unknow)
		{
			num ^= XianJianArriveEffectType.GetHashCode();
		}
		num ^= XianJianArriveEffectValue_.GetHashCode();
		if (FirstChangeRouteSecond != 0)
		{
			num ^= FirstChangeRouteSecond.GetHashCode();
		}
		if (PrefabResPath.Length != 0)
		{
			num ^= PrefabResPath.GetHashCode();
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
		if (Hp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Hp);
		}
		if (Speed != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Speed);
		}
		if (XianJianKilledEffectType != XianJianKilledEffectType.XianJianKilledEffectType_Unknow)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)XianJianKilledEffectType);
		}
		if (XianJianKilledEffectValue != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(XianJianKilledEffectValue);
		}
		XianJianKilledEffectValueExtra_.WriteTo(p1, _repeated_XianJianKilledEffectValueExtra_codec);
		if (XianJianArriveEffectType != XianJianArriveEffectType.XianJianArriveEffectType_Unknow)
		{
			p1.WriteRawTag(64);
			p1.WriteEnum((int)XianJianArriveEffectType);
		}
		XianJianArriveEffectValue_.WriteTo(p1, _repeated_XianJianArriveEffectValue_codec);
		if (FirstChangeRouteSecond != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(FirstChangeRouteSecond);
		}
		if (PrefabResPath.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(PrefabResPath);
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
		if (Hp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Hp);
		}
		if (Speed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Speed);
		}
		if (XianJianKilledEffectType != XianJianKilledEffectType.XianJianKilledEffectType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)XianJianKilledEffectType);
		}
		if (XianJianKilledEffectValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(XianJianKilledEffectValue);
		}
		num += XianJianKilledEffectValueExtra_.CalculateSize(_repeated_XianJianKilledEffectValueExtra_codec);
		if (XianJianArriveEffectType != XianJianArriveEffectType.XianJianArriveEffectType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)XianJianArriveEffectType);
		}
		num += XianJianArriveEffectValue_.CalculateSize(_repeated_XianJianArriveEffectValue_codec);
		if (FirstChangeRouteSecond != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstChangeRouteSecond);
		}
		if (PrefabResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PrefabResPath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXianJianGameEnemyInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Hp != 0)
		{
			Hp = p1.Hp;
		}
		if (p1.Speed != 0)
		{
			Speed = p1.Speed;
		}
		if (p1.XianJianKilledEffectType != XianJianKilledEffectType.XianJianKilledEffectType_Unknow)
		{
			XianJianKilledEffectType = p1.XianJianKilledEffectType;
		}
		if (p1.XianJianKilledEffectValue != 0)
		{
			XianJianKilledEffectValue = p1.XianJianKilledEffectValue;
		}
		if (XianJianKilledEffectValueExtra_ == CommonFields.DefaultInts)
		{
			XianJianKilledEffectValueExtra_ = CommonFields.TempInts;
			XianJianKilledEffectValueExtra_.Add(p1.XianJianKilledEffectValueExtra_);
			if (XianJianKilledEffectValueExtra_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				XianJianKilledEffectValueExtra_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			XianJianKilledEffectValueExtra_.Add(p1.XianJianKilledEffectValueExtra_);
		}
		if (p1.XianJianArriveEffectType != XianJianArriveEffectType.XianJianArriveEffectType_Unknow)
		{
			XianJianArriveEffectType = p1.XianJianArriveEffectType;
		}
		if (XianJianArriveEffectValue_ == CommonFields.DefaultInts)
		{
			XianJianArriveEffectValue_ = CommonFields.TempInts;
			XianJianArriveEffectValue_.Add(p1.XianJianArriveEffectValue_);
			if (XianJianArriveEffectValue_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				XianJianArriveEffectValue_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			XianJianArriveEffectValue_.Add(p1.XianJianArriveEffectValue_);
		}
		if (p1.FirstChangeRouteSecond != 0)
		{
			FirstChangeRouteSecond = p1.FirstChangeRouteSecond;
		}
		if (p1.PrefabResPath.Length != 0)
		{
			PrefabResPath = p1.PrefabResPath;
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
				Hp = p1.ReadInt32();
				break;
			case 32u:
				Speed = p1.ReadInt32();
				break;
			case 40u:
				XianJianKilledEffectType_ = (XianJianKilledEffectType)p1.ReadEnum();
				break;
			case 48u:
				XianJianKilledEffectValue = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (XianJianKilledEffectValueExtra_ == CommonFields.DefaultInts)
				{
					XianJianKilledEffectValueExtra_ = CommonFields.TempInts;
					XianJianKilledEffectValueExtra_.AddEntriesFrom(p1, _repeated_XianJianKilledEffectValueExtra_codec);
					if (XianJianKilledEffectValueExtra_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						XianJianKilledEffectValueExtra_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					XianJianKilledEffectValueExtra_.AddEntriesFrom(p1, _repeated_XianJianKilledEffectValueExtra_codec);
				}
				break;
			case 64u:
				XianJianArriveEffectType_ = (XianJianArriveEffectType)p1.ReadEnum();
				break;
			case 72u:
			case 74u:
				if (XianJianArriveEffectValue_ == CommonFields.DefaultInts)
				{
					XianJianArriveEffectValue_ = CommonFields.TempInts;
					XianJianArriveEffectValue_.AddEntriesFrom(p1, _repeated_XianJianArriveEffectValue_codec);
					if (XianJianArriveEffectValue_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						XianJianArriveEffectValue_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					XianJianArriveEffectValue_.AddEntriesFrom(p1, _repeated_XianJianArriveEffectValue_codec);
				}
				break;
			case 80u:
				FirstChangeRouteSecond = p1.ReadInt32();
				break;
			case 90u:
				PrefabResPath = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
