using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectHuanShouPrayPointInfo : IMessage<ConfigDataSBSectHuanShouPrayPointInfo>, IMessage, IEquatable<ConfigDataSBSectHuanShouPrayPointInfo>, IDeepCloneable<ConfigDataSBSectHuanShouPrayPointInfo>
{
	public static Dictionary<int, List<ConfigDataSBSectHuanShouPrayPointInfo>> s_SeasonHuanShouPrayPoinList = new Dictionary<int, List<ConfigDataSBSectHuanShouPrayPointInfo>>();

	private static readonly MessageParser<ConfigDataSBSectHuanShouPrayPointInfo> _parser = new MessageParser<ConfigDataSBSectHuanShouPrayPointInfo>(() => new ConfigDataSBSectHuanShouPrayPointInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SeasonIdFieldNumber = 3;

	private int SeasonId_;

	public const int ImageFieldNumber = 4;

	private string Image_ = "";

	public const int ProduceItemsFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_ProduceItems_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> ProduceItems_ = CommonFields.DefaultItemInfos;

	public const int UnlockSectLevelFieldNumber = 6;

	private int UnlockSectLevel_;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public static bool AllHasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectHuanShouPrayPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectHuanShouPrayPointInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Image
	{
		get
		{
			return Image_;
		}
		set
		{
			Image_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> ProduceItems => ProduceItems_;

	[DebuggerNonUserCode]
	public int UnlockSectLevel
	{
		get
		{
			return UnlockSectLevel_;
		}
		set
		{
			UnlockSectLevel_ = value;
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

	public static List<ConfigDataSBSectHuanShouPrayPointInfo> GetSeasonAllHuanShouPrayPointInfo(int _1)
	{
		if (!AllHasInit)
		{
			ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouPrayPointInfo();
		}
		if (s_SeasonHuanShouPrayPoinList.ContainsKey(_1))
		{
			return s_SeasonHuanShouPrayPoinList.get_Item(_1);
		}
		return null;
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouPrayPointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouPrayPointInfo(ConfigDataSBSectHuanShouPrayPointInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SeasonId_ = _1.SeasonId_;
		Image_ = _1.Image_;
		ProduceItems_ = _1.ProduceItems_.Clone();
		UnlockSectLevel_ = _1.UnlockSectLevel_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouPrayPointInfo Clone()
	{
		return new ConfigDataSBSectHuanShouPrayPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectHuanShouPrayPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouPrayPointInfo _1)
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
		if (SeasonId != _1.SeasonId)
		{
			return false;
		}
		if (Image != _1.Image)
		{
			return false;
		}
		if (!ProduceItems_.Equals(_1.ProduceItems_))
		{
			return false;
		}
		if (UnlockSectLevel != _1.UnlockSectLevel)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (Image.Length != 0)
		{
			num ^= Image.GetHashCode();
		}
		num ^= ProduceItems_.GetHashCode();
		if (UnlockSectLevel != 0)
		{
			num ^= UnlockSectLevel.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (SeasonId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SeasonId);
		}
		if (Image.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Image);
		}
		ProduceItems_.WriteTo(_1, _repeated_ProduceItems_codec);
		if (UnlockSectLevel != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(UnlockSectLevel);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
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
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (Image.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Image);
		}
		num += ProduceItems_.CalculateSize(_repeated_ProduceItems_codec);
		if (UnlockSectLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockSectLevel);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectHuanShouPrayPointInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.SeasonId != 0)
		{
			SeasonId = _1.SeasonId;
		}
		if (_1.Image.Length != 0)
		{
			Image = _1.Image;
		}
		if (ProduceItems_ == CommonFields.DefaultItemInfos)
		{
			ProduceItems_ = CommonFields.TempItemInfos;
			ProduceItems_.Add(_1.ProduceItems_);
			if (ProduceItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				ProduceItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			ProduceItems_.Add(_1.ProduceItems_);
		}
		if (_1.UnlockSectLevel != 0)
		{
			UnlockSectLevel = _1.UnlockSectLevel;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
				SeasonId = _1.ReadInt32();
				break;
			case 34u:
				Image = string.Intern(_1.ReadString());
				break;
			case 42u:
				if (ProduceItems_ == CommonFields.DefaultItemInfos)
				{
					ProduceItems_ = CommonFields.TempItemInfos;
					ProduceItems_.AddEntriesFrom(_1, _repeated_ProduceItems_codec);
					if (ProduceItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						ProduceItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					ProduceItems_.AddEntriesFrom(_1, _repeated_ProduceItems_codec);
				}
				break;
			case 48u:
				UnlockSectLevel = _1.ReadInt32();
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
