using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectHuanShouCrystalDecomposeInfo : IMessage<ConfigDataSBSectHuanShouCrystalDecomposeInfo>, IMessage, IEquatable<ConfigDataSBSectHuanShouCrystalDecomposeInfo>, IDeepCloneable<ConfigDataSBSectHuanShouCrystalDecomposeInfo>
{
	private static readonly MessageParser<ConfigDataSBSectHuanShouCrystalDecomposeInfo> _parser = new MessageParser<ConfigDataSBSectHuanShouCrystalDecomposeInfo>(() => new ConfigDataSBSectHuanShouCrystalDecomposeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelRangeMinFieldNumber = 3;

	private int LevelRangeMin_;

	public const int LevelRangeMaxFieldNumber = 4;

	private int LevelRangeMax_;

	public const int ProduceItemsFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_ProduceItems_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> ProduceItems_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectHuanShouCrystalDecomposeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectHuanShouCrystalDecomposeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int LevelRangeMin
	{
		get
		{
			return LevelRangeMin_;
		}
		set
		{
			LevelRangeMin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelRangeMax
	{
		get
		{
			return LevelRangeMax_;
		}
		set
		{
			LevelRangeMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> ProduceItems => ProduceItems_;

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalDecomposeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalDecomposeInfo(ConfigDataSBSectHuanShouCrystalDecomposeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LevelRangeMin_ = _1.LevelRangeMin_;
		LevelRangeMax_ = _1.LevelRangeMax_;
		ProduceItems_ = _1.ProduceItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalDecomposeInfo Clone()
	{
		return new ConfigDataSBSectHuanShouCrystalDecomposeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectHuanShouCrystalDecomposeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouCrystalDecomposeInfo _1)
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
		if (LevelRangeMin != _1.LevelRangeMin)
		{
			return false;
		}
		if (LevelRangeMax != _1.LevelRangeMax)
		{
			return false;
		}
		if (!ProduceItems_.Equals(_1.ProduceItems_))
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
		if (LevelRangeMin != 0)
		{
			num ^= LevelRangeMin.GetHashCode();
		}
		if (LevelRangeMax != 0)
		{
			num ^= LevelRangeMax.GetHashCode();
		}
		num ^= ProduceItems_.GetHashCode();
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
		if (LevelRangeMin != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LevelRangeMin);
		}
		if (LevelRangeMax != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(LevelRangeMax);
		}
		ProduceItems_.WriteTo(_1, _repeated_ProduceItems_codec);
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
		if (LevelRangeMin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelRangeMin);
		}
		if (LevelRangeMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelRangeMax);
		}
		num += ProduceItems_.CalculateSize(_repeated_ProduceItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectHuanShouCrystalDecomposeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.LevelRangeMin != 0)
		{
			LevelRangeMin = _1.LevelRangeMin;
		}
		if (_1.LevelRangeMax != 0)
		{
			LevelRangeMax = _1.LevelRangeMax;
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
				LevelRangeMin = _1.ReadInt32();
				break;
			case 32u:
				LevelRangeMax = _1.ReadInt32();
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
			}
		}
	}
}
