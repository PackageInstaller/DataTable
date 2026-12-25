using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectHuanShouCrystalComposeInfo : IMessage<ConfigDataSBSectHuanShouCrystalComposeInfo>, IMessage, IEquatable<ConfigDataSBSectHuanShouCrystalComposeInfo>, IDeepCloneable<ConfigDataSBSectHuanShouCrystalComposeInfo>
{
	private static readonly MessageParser<ConfigDataSBSectHuanShouCrystalComposeInfo> _parser = new MessageParser<ConfigDataSBSectHuanShouCrystalComposeInfo>(() => new ConfigDataSBSectHuanShouCrystalComposeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RewardDropIdFieldNumber = 3;

	private int RewardDropId_;

	public const int RewardItemsFieldNumber = 4;

	private static readonly FieldCodec<ItemInfo> _repeated_RewardItems_codec = FieldCodec.ForMessage(34u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> RewardItems_ = CommonFields.DefaultItemInfos;

	public const int FragmentCountFieldNumber = 5;

	private int FragmentCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectHuanShouCrystalComposeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectHuanShouCrystalComposeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int RewardDropId
	{
		get
		{
			return RewardDropId_;
		}
		set
		{
			RewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> RewardItems => RewardItems_;

	[DebuggerNonUserCode]
	public int FragmentCount
	{
		get
		{
			return FragmentCount_;
		}
		set
		{
			FragmentCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalComposeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalComposeInfo(ConfigDataSBSectHuanShouCrystalComposeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RewardDropId_ = p1.RewardDropId_;
		RewardItems_ = p1.RewardItems_.Clone();
		FragmentCount_ = p1.FragmentCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalComposeInfo Clone()
	{
		return new ConfigDataSBSectHuanShouCrystalComposeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSBSectHuanShouCrystalComposeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouCrystalComposeInfo p1)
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
		if (RewardDropId != p1.RewardDropId)
		{
			return false;
		}
		if (!RewardItems_.Equals(p1.RewardItems_))
		{
			return false;
		}
		if (FragmentCount != p1.FragmentCount)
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
		if (RewardDropId != 0)
		{
			num ^= RewardDropId.GetHashCode();
		}
		num ^= RewardItems_.GetHashCode();
		if (FragmentCount != 0)
		{
			num ^= FragmentCount.GetHashCode();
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
		if (RewardDropId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RewardDropId);
		}
		RewardItems_.WriteTo(p1, _repeated_RewardItems_codec);
		if (FragmentCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FragmentCount);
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
		if (RewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardDropId);
		}
		num += RewardItems_.CalculateSize(_repeated_RewardItems_codec);
		if (FragmentCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FragmentCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectHuanShouCrystalComposeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.RewardDropId != 0)
		{
			RewardDropId = p1.RewardDropId;
		}
		if (RewardItems_ == CommonFields.DefaultItemInfos)
		{
			RewardItems_ = CommonFields.TempItemInfos;
			RewardItems_.Add(p1.RewardItems_);
			if (RewardItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				RewardItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			RewardItems_.Add(p1.RewardItems_);
		}
		if (p1.FragmentCount != 0)
		{
			FragmentCount = p1.FragmentCount;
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
				RewardDropId = p1.ReadInt32();
				break;
			case 34u:
				if (RewardItems_ == CommonFields.DefaultItemInfos)
				{
					RewardItems_ = CommonFields.TempItemInfos;
					RewardItems_.AddEntriesFrom(p1, _repeated_RewardItems_codec);
					if (RewardItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						RewardItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					RewardItems_.AddEntriesFrom(p1, _repeated_RewardItems_codec);
				}
				break;
			case 40u:
				FragmentCount = p1.ReadInt32();
				break;
			}
		}
	}
}
