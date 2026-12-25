using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouChooseEventInfo : IMessage<ConfigDataXiyouChooseEventInfo>, IMessage, IEquatable<ConfigDataXiyouChooseEventInfo>, IDeepCloneable<ConfigDataXiyouChooseEventInfo>
{
	private static readonly MessageParser<ConfigDataXiyouChooseEventInfo> _parser = new MessageParser<ConfigDataXiyouChooseEventInfo>(() => new ConfigDataXiyouChooseEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int XiyouEffectListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_XiyouEffectList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> XiyouEffectList_ = CommonFields.DefaultInts;

	public const int BackgroundFieldNumber = 4;

	private string Background_ = "";

	public const int BgPosXFieldNumber = 5;

	private int BgPosX_;

	public const int BgPosYFieldNumber = 6;

	private int BgPosY_;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 8;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouChooseEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouChooseEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> XiyouEffectList => XiyouEffectList_;

	[DebuggerNonUserCode]
	public string Background
	{
		get
		{
			return Background_;
		}
		set
		{
			Background_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int BgPosX
	{
		get
		{
			return BgPosX_;
		}
		set
		{
			BgPosX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BgPosY
	{
		get
		{
			return BgPosY_;
		}
		set
		{
			BgPosY_ = value;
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
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouChooseEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouChooseEventInfo(ConfigDataXiyouChooseEventInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		XiyouEffectList_ = p1.XiyouEffectList_.Clone();
		Background_ = p1.Background_;
		BgPosX_ = p1.BgPosX_;
		BgPosY_ = p1.BgPosY_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouChooseEventInfo Clone()
	{
		return new ConfigDataXiyouChooseEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataXiyouChooseEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouChooseEventInfo p1)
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
		if (!XiyouEffectList_.Equals(p1.XiyouEffectList_))
		{
			return false;
		}
		if (Background != p1.Background)
		{
			return false;
		}
		if (BgPosX != p1.BgPosX)
		{
			return false;
		}
		if (BgPosY != p1.BgPosY)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		num ^= XiyouEffectList_.GetHashCode();
		if (Background.Length != 0)
		{
			num ^= Background.GetHashCode();
		}
		if (BgPosX != 0)
		{
			num ^= BgPosX.GetHashCode();
		}
		if (BgPosY != 0)
		{
			num ^= BgPosY.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		XiyouEffectList_.WriteTo(p1, _repeated_XiyouEffectList_codec);
		if (Background.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Background);
		}
		if (BgPosX != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BgPosX);
		}
		if (BgPosY != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BgPosY);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(DescStrKey);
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
		num += XiyouEffectList_.CalculateSize(_repeated_XiyouEffectList_codec);
		if (Background.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Background);
		}
		if (BgPosX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BgPosX);
		}
		if (BgPosY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BgPosY);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXiyouChooseEventInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (XiyouEffectList_ == CommonFields.DefaultInts)
		{
			XiyouEffectList_ = CommonFields.TempInts;
			XiyouEffectList_.Add(p1.XiyouEffectList_);
			if (XiyouEffectList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				XiyouEffectList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			XiyouEffectList_.Add(p1.XiyouEffectList_);
		}
		if (p1.Background.Length != 0)
		{
			Background = p1.Background;
		}
		if (p1.BgPosX != 0)
		{
			BgPosX = p1.BgPosX;
		}
		if (p1.BgPosY != 0)
		{
			BgPosY = p1.BgPosY;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
			case 26u:
				if (XiyouEffectList_ == CommonFields.DefaultInts)
				{
					XiyouEffectList_ = CommonFields.TempInts;
					XiyouEffectList_.AddEntriesFrom(p1, _repeated_XiyouEffectList_codec);
					if (XiyouEffectList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						XiyouEffectList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					XiyouEffectList_.AddEntriesFrom(p1, _repeated_XiyouEffectList_codec);
				}
				break;
			case 34u:
				Background = string.Intern(p1.ReadString());
				break;
			case 40u:
				BgPosX = p1.ReadInt32();
				break;
			case 48u:
				BgPosY = p1.ReadInt32();
				break;
			case 58u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
