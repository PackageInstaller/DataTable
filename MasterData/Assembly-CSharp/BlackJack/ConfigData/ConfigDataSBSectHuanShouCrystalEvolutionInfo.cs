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
	public ConfigDataSBSectHuanShouCrystalEvolutionInfo(ConfigDataSBSectHuanShouCrystalEvolutionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NeedItem_ = p1.NeedItem_.Clone();
		RemoveAbility_ = p1.RemoveAbility_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalEvolutionInfo Clone()
	{
		return new ConfigDataSBSectHuanShouCrystalEvolutionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSBSectHuanShouCrystalEvolutionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouCrystalEvolutionInfo p1)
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
		if (!NeedItem_.Equals(p1.NeedItem_))
		{
			return false;
		}
		if (!RemoveAbility_.Equals(p1.RemoveAbility_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		NeedItem_.WriteTo(p1, _repeated_NeedItem_codec);
		RemoveAbility_.WriteTo(p1, _repeated_RemoveAbility_codec);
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
		num += NeedItem_.CalculateSize(_repeated_NeedItem_codec);
		num += RemoveAbility_.CalculateSize(_repeated_RemoveAbility_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectHuanShouCrystalEvolutionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (NeedItem_ == CommonFields.DefaultItemInfos)
		{
			NeedItem_ = CommonFields.TempItemInfos;
			NeedItem_.Add(p1.NeedItem_);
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
			NeedItem_.Add(p1.NeedItem_);
		}
		if (RemoveAbility_ == CommonFields.DefaultRemoveTermInfos)
		{
			RemoveAbility_ = CommonFields.TempRemoveTermInfos;
			RemoveAbility_.Add(p1.RemoveAbility_);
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
			RemoveAbility_.Add(p1.RemoveAbility_);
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
			case 26u:
				if (NeedItem_ == CommonFields.DefaultItemInfos)
				{
					NeedItem_ = CommonFields.TempItemInfos;
					NeedItem_.AddEntriesFrom(p1, _repeated_NeedItem_codec);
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
					NeedItem_.AddEntriesFrom(p1, _repeated_NeedItem_codec);
				}
				break;
			case 34u:
				if (RemoveAbility_ == CommonFields.DefaultRemoveTermInfos)
				{
					RemoveAbility_ = CommonFields.TempRemoveTermInfos;
					RemoveAbility_.AddEntriesFrom(p1, _repeated_RemoveAbility_codec);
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
					RemoveAbility_.AddEntriesFrom(p1, _repeated_RemoveAbility_codec);
				}
				break;
			}
		}
	}
}
