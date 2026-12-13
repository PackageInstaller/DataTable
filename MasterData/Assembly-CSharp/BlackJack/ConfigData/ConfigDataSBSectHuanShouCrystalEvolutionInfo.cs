using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectHuanShouCrystalEvolutionInfo : IMessage<ConfigDataSBSectHuanShouCrystalEvolutionInfo>, IMessage, IEquatable<ConfigDataSBSectHuanShouCrystalEvolutionInfo>, IDeepCloneable<ConfigDataSBSectHuanShouCrystalEvolutionInfo>
{
	private static readonly MessageParser<ConfigDataSBSectHuanShouCrystalEvolutionInfo> _parser = new MessageParser<ConfigDataSBSectHuanShouCrystalEvolutionInfo>(() => new ConfigDataSBSectHuanShouCrystalEvolutionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NeedItemFieldNumber = 3;

	private static readonly FieldCodec<ItemInfo> _repeated_NeedItem_codec = FieldCodec.ForMessage(26u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> NeedItem_ = CommonFields.DefaultItemInfos;

	public const int RemoveAbilityFieldNumber = 4;

	private static readonly FieldCodec<RemoveTermInfo> _repeated_RemoveAbility_codec = FieldCodec.ForMessage(34u, RemoveTermInfo.Parser);

	private RepeatedField<RemoveTermInfo> RemoveAbility_ = CommonFields.DefaultRemoveTermInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectHuanShouCrystalEvolutionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectHuanShouCrystalEvolutionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ItemInfo> NeedItem => NeedItem_;

	[DebuggerNonUserCode]
	public RepeatedField<RemoveTermInfo> RemoveAbility => RemoveAbility_;

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalEvolutionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalEvolutionInfo(ConfigDataSBSectHuanShouCrystalEvolutionInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NeedItem_ = _1.NeedItem_.Clone();
		RemoveAbility_ = _1.RemoveAbility_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalEvolutionInfo Clone()
	{
		return new ConfigDataSBSectHuanShouCrystalEvolutionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectHuanShouCrystalEvolutionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouCrystalEvolutionInfo _1)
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
		if (!NeedItem_.Equals(_1.NeedItem_))
		{
			return false;
		}
		if (!RemoveAbility_.Equals(_1.RemoveAbility_))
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
		num ^= NeedItem_.GetHashCode();
		num ^= RemoveAbility_.GetHashCode();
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
		NeedItem_.WriteTo(_1, _repeated_NeedItem_codec);
		RemoveAbility_.WriteTo(_1, _repeated_RemoveAbility_codec);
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
		num += NeedItem_.CalculateSize(_repeated_NeedItem_codec);
		num += RemoveAbility_.CalculateSize(_repeated_RemoveAbility_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectHuanShouCrystalEvolutionInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (NeedItem_ == CommonFields.DefaultItemInfos)
		{
			NeedItem_ = CommonFields.TempItemInfos;
			NeedItem_.Add(_1.NeedItem_);
			if (NeedItem_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				NeedItem_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			NeedItem_.Add(_1.NeedItem_);
		}
		if (RemoveAbility_ == CommonFields.DefaultRemoveTermInfos)
		{
			RemoveAbility_ = CommonFields.TempRemoveTermInfos;
			RemoveAbility_.Add(_1.RemoveAbility_);
			if (RemoveAbility_.Count != 0)
			{
				CommonFields.TempRemoveTermInfos = new RepeatedField<RemoveTermInfo>();
			}
			else
			{
				RemoveAbility_ = CommonFields.DefaultRemoveTermInfos;
			}
		}
		else
		{
			RemoveAbility_.Add(_1.RemoveAbility_);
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
				if (NeedItem_ == CommonFields.DefaultItemInfos)
				{
					NeedItem_ = CommonFields.TempItemInfos;
					NeedItem_.AddEntriesFrom(_1, _repeated_NeedItem_codec);
					if (NeedItem_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						NeedItem_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					NeedItem_.AddEntriesFrom(_1, _repeated_NeedItem_codec);
				}
				break;
			case 34u:
				if (RemoveAbility_ == CommonFields.DefaultRemoveTermInfos)
				{
					RemoveAbility_ = CommonFields.TempRemoveTermInfos;
					RemoveAbility_.AddEntriesFrom(_1, _repeated_RemoveAbility_codec);
					if (RemoveAbility_.Count != 0)
					{
						CommonFields.TempRemoveTermInfos = new RepeatedField<RemoveTermInfo>();
					}
					else
					{
						RemoveAbility_ = CommonFields.DefaultRemoveTermInfos;
					}
				}
				else
				{
					RemoveAbility_.AddEntriesFrom(_1, _repeated_RemoveAbility_codec);
				}
				break;
			}
		}
	}
}
