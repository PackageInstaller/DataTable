using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDunHuangMuralColorInfo : IMessage<ConfigDataDunHuangMuralColorInfo>, IMessage, IEquatable<ConfigDataDunHuangMuralColorInfo>, IDeepCloneable<ConfigDataDunHuangMuralColorInfo>
{
	private static readonly MessageParser<ConfigDataDunHuangMuralColorInfo> _parser = new MessageParser<ConfigDataDunHuangMuralColorInfo>(() => new ConfigDataDunHuangMuralColorInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RGBInitialFieldNumber = 3;

	private static readonly FieldCodec<DunHuangPaintColorRGBInfo> _repeated_RGBInitial_codec = FieldCodec.ForMessage(26u, DunHuangPaintColorRGBInfo.Parser);

	private RepeatedField<DunHuangPaintColorRGBInfo> RGBInitial_ = CommonFields.DefaultDunHuangPaintColorRGBInfos;

	public const int RGBFinalFieldNumber = 4;

	private static readonly FieldCodec<DunHuangPaintColorRGBInfo> _repeated_RGBFinal_codec = FieldCodec.ForMessage(34u, DunHuangPaintColorRGBInfo.Parser);

	private RepeatedField<DunHuangPaintColorRGBInfo> RGBFinal_ = CommonFields.DefaultDunHuangPaintColorRGBInfos;

	public const int AlphaInitialFieldNumber = 5;

	private int AlphaInitial_;

	public const int AlphaFinalFieldNumber = 6;

	private int AlphaFinal_;

	public const int UnlockItemFieldNumber = 7;

	private int UnlockItem_;

	public const int FrameIconFieldNumber = 8;

	private string FrameIcon_ = "";

	public const int ColorNameStrKeyFieldNumber = 9;

	private string ColorNameStrKey_ = "";

	public const int ColorDescStrKeyFieldNumber = 10;

	private string ColorDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDunHuangMuralColorInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDunHuangMuralColorInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<DunHuangPaintColorRGBInfo> RGBInitial => RGBInitial_;

	[DebuggerNonUserCode]
	public RepeatedField<DunHuangPaintColorRGBInfo> RGBFinal => RGBFinal_;

	[DebuggerNonUserCode]
	public int AlphaInitial
	{
		get
		{
			return AlphaInitial_;
		}
		set
		{
			AlphaInitial_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AlphaFinal
	{
		get
		{
			return AlphaFinal_;
		}
		set
		{
			AlphaFinal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockItem
	{
		get
		{
			return UnlockItem_;
		}
		set
		{
			UnlockItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string FrameIcon
	{
		get
		{
			return FrameIcon_;
		}
		set
		{
			FrameIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ColorNameStrKey
	{
		get
		{
			return ColorNameStrKey_;
		}
		set
		{
			ColorNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ColorName => ConfigDataUtils._0024kGb(ColorNameStrKey);

	[DebuggerNonUserCode]
	public string ColorDescStrKey
	{
		get
		{
			return ColorDescStrKey_;
		}
		set
		{
			ColorDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ColorDesc => ConfigDataUtils._0024kGb(ColorDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataDunHuangMuralColorInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDunHuangMuralColorInfo(ConfigDataDunHuangMuralColorInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RGBInitial_ = _1.RGBInitial_.Clone();
		RGBFinal_ = _1.RGBFinal_.Clone();
		AlphaInitial_ = _1.AlphaInitial_;
		AlphaFinal_ = _1.AlphaFinal_;
		UnlockItem_ = _1.UnlockItem_;
		FrameIcon_ = _1.FrameIcon_;
		ColorNameStrKey_ = _1.ColorNameStrKey_;
		ColorDescStrKey_ = _1.ColorDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDunHuangMuralColorInfo Clone()
	{
		return new ConfigDataDunHuangMuralColorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDunHuangMuralColorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDunHuangMuralColorInfo _1)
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
		if (!RGBInitial_.Equals(_1.RGBInitial_))
		{
			return false;
		}
		if (!RGBFinal_.Equals(_1.RGBFinal_))
		{
			return false;
		}
		if (AlphaInitial != _1.AlphaInitial)
		{
			return false;
		}
		if (AlphaFinal != _1.AlphaFinal)
		{
			return false;
		}
		if (UnlockItem != _1.UnlockItem)
		{
			return false;
		}
		if (FrameIcon != _1.FrameIcon)
		{
			return false;
		}
		if (ColorNameStrKey != _1.ColorNameStrKey)
		{
			return false;
		}
		if (ColorDescStrKey != _1.ColorDescStrKey)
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
		num ^= RGBInitial_.GetHashCode();
		num ^= RGBFinal_.GetHashCode();
		if (AlphaInitial != 0)
		{
			num ^= AlphaInitial.GetHashCode();
		}
		if (AlphaFinal != 0)
		{
			num ^= AlphaFinal.GetHashCode();
		}
		if (UnlockItem != 0)
		{
			num ^= UnlockItem.GetHashCode();
		}
		if (FrameIcon.Length != 0)
		{
			num ^= FrameIcon.GetHashCode();
		}
		if (ColorNameStrKey.Length != 0)
		{
			num ^= ColorNameStrKey.GetHashCode();
		}
		if (ColorDescStrKey.Length != 0)
		{
			num ^= ColorDescStrKey.GetHashCode();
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
		RGBInitial_.WriteTo(_1, _repeated_RGBInitial_codec);
		RGBFinal_.WriteTo(_1, _repeated_RGBFinal_codec);
		if (AlphaInitial != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(AlphaInitial);
		}
		if (AlphaFinal != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(AlphaFinal);
		}
		if (UnlockItem != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(UnlockItem);
		}
		if (FrameIcon.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(FrameIcon);
		}
		if (ColorNameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(ColorNameStrKey);
		}
		if (ColorDescStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(ColorDescStrKey);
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
		num += RGBInitial_.CalculateSize(_repeated_RGBInitial_codec);
		num += RGBFinal_.CalculateSize(_repeated_RGBFinal_codec);
		if (AlphaInitial != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AlphaInitial);
		}
		if (AlphaFinal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AlphaFinal);
		}
		if (UnlockItem != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockItem);
		}
		if (FrameIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FrameIcon);
		}
		if (ColorNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ColorNameStrKey);
		}
		if (ColorDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ColorDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDunHuangMuralColorInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (RGBInitial_ == CommonFields.DefaultDunHuangPaintColorRGBInfos)
		{
			RGBInitial_ = CommonFields.TempDunHuangPaintColorRGBInfos;
			RGBInitial_.Add(_1.RGBInitial_);
			if (RGBInitial_.Count != 0)
			{
				CommonFields.TempDunHuangPaintColorRGBInfos = new RepeatedField<DunHuangPaintColorRGBInfo>();
			}
			else
			{
				RGBInitial_ = CommonFields.DefaultDunHuangPaintColorRGBInfos;
			}
		}
		else
		{
			RGBInitial_.Add(_1.RGBInitial_);
		}
		if (RGBFinal_ == CommonFields.DefaultDunHuangPaintColorRGBInfos)
		{
			RGBFinal_ = CommonFields.TempDunHuangPaintColorRGBInfos;
			RGBFinal_.Add(_1.RGBFinal_);
			if (RGBFinal_.Count != 0)
			{
				CommonFields.TempDunHuangPaintColorRGBInfos = new RepeatedField<DunHuangPaintColorRGBInfo>();
			}
			else
			{
				RGBFinal_ = CommonFields.DefaultDunHuangPaintColorRGBInfos;
			}
		}
		else
		{
			RGBFinal_.Add(_1.RGBFinal_);
		}
		if (_1.AlphaInitial != 0)
		{
			AlphaInitial = _1.AlphaInitial;
		}
		if (_1.AlphaFinal != 0)
		{
			AlphaFinal = _1.AlphaFinal;
		}
		if (_1.UnlockItem != 0)
		{
			UnlockItem = _1.UnlockItem;
		}
		if (_1.FrameIcon.Length != 0)
		{
			FrameIcon = _1.FrameIcon;
		}
		if (_1.ColorNameStrKey.Length != 0)
		{
			ColorNameStrKey = _1.ColorNameStrKey;
		}
		if (_1.ColorDescStrKey.Length != 0)
		{
			ColorDescStrKey = _1.ColorDescStrKey;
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
				if (RGBInitial_ == CommonFields.DefaultDunHuangPaintColorRGBInfos)
				{
					RGBInitial_ = CommonFields.TempDunHuangPaintColorRGBInfos;
					RGBInitial_.AddEntriesFrom(_1, _repeated_RGBInitial_codec);
					if (RGBInitial_.Count != 0)
					{
						CommonFields.TempDunHuangPaintColorRGBInfos = new RepeatedField<DunHuangPaintColorRGBInfo>();
					}
					else
					{
						RGBInitial_ = CommonFields.DefaultDunHuangPaintColorRGBInfos;
					}
				}
				else
				{
					RGBInitial_.AddEntriesFrom(_1, _repeated_RGBInitial_codec);
				}
				break;
			case 34u:
				if (RGBFinal_ == CommonFields.DefaultDunHuangPaintColorRGBInfos)
				{
					RGBFinal_ = CommonFields.TempDunHuangPaintColorRGBInfos;
					RGBFinal_.AddEntriesFrom(_1, _repeated_RGBFinal_codec);
					if (RGBFinal_.Count != 0)
					{
						CommonFields.TempDunHuangPaintColorRGBInfos = new RepeatedField<DunHuangPaintColorRGBInfo>();
					}
					else
					{
						RGBFinal_ = CommonFields.DefaultDunHuangPaintColorRGBInfos;
					}
				}
				else
				{
					RGBFinal_.AddEntriesFrom(_1, _repeated_RGBFinal_codec);
				}
				break;
			case 40u:
				AlphaInitial = _1.ReadInt32();
				break;
			case 48u:
				AlphaFinal = _1.ReadInt32();
				break;
			case 56u:
				UnlockItem = _1.ReadInt32();
				break;
			case 66u:
				FrameIcon = string.Intern(_1.ReadString());
				break;
			case 74u:
				ColorNameStrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				ColorDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
