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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouChooseEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouChooseEventInfo(ConfigDataXiyouChooseEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		XiyouEffectList_ = _1.XiyouEffectList_.Clone();
		Background_ = _1.Background_;
		BgPosX_ = _1.BgPosX_;
		BgPosY_ = _1.BgPosY_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouChooseEventInfo Clone()
	{
		return new ConfigDataXiyouChooseEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXiyouChooseEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouChooseEventInfo _1)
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
		if (!XiyouEffectList_.Equals(_1.XiyouEffectList_))
		{
			return false;
		}
		if (Background != _1.Background)
		{
			return false;
		}
		if (BgPosX != _1.BgPosX)
		{
			return false;
		}
		if (BgPosY != _1.BgPosY)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		XiyouEffectList_.WriteTo(_1, _repeated_XiyouEffectList_codec);
		if (Background.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Background);
		}
		if (BgPosX != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BgPosX);
		}
		if (BgPosY != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BgPosY);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DescStrKey);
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
	public void MergeFrom(ConfigDataXiyouChooseEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (XiyouEffectList_ == CommonFields.DefaultInts)
		{
			XiyouEffectList_ = CommonFields.TempInts;
			XiyouEffectList_.Add(_1.XiyouEffectList_);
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
			XiyouEffectList_.Add(_1.XiyouEffectList_);
		}
		if (_1.Background.Length != 0)
		{
			Background = _1.Background;
		}
		if (_1.BgPosX != 0)
		{
			BgPosX = _1.BgPosX;
		}
		if (_1.BgPosY != 0)
		{
			BgPosY = _1.BgPosY;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
			case 26u:
				if (XiyouEffectList_ == CommonFields.DefaultInts)
				{
					XiyouEffectList_ = CommonFields.TempInts;
					XiyouEffectList_.AddEntriesFrom(_1, _repeated_XiyouEffectList_codec);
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
					XiyouEffectList_.AddEntriesFrom(_1, _repeated_XiyouEffectList_codec);
				}
				break;
			case 34u:
				Background = string.Intern(_1.ReadString());
				break;
			case 40u:
				BgPosX = _1.ReadInt32();
				break;
			case 48u:
				BgPosY = _1.ReadInt32();
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
