using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMountainEventNodeInfo : IMessage<ConfigDataMountainEventNodeInfo>, IMessage, IEquatable<ConfigDataMountainEventNodeInfo>, IDeepCloneable<ConfigDataMountainEventNodeInfo>
{
	private static readonly MessageParser<ConfigDataMountainEventNodeInfo> _parser = new MessageParser<ConfigDataMountainEventNodeInfo>(() => new ConfigDataMountainEventNodeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Rewards_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> Rewards_ = CommonFields.DefaultInts;

	public const int NormalDialogRewardsFieldNumber = 4;

	private static readonly FieldCodec<ItemInfo> _repeated_NormalDialogRewards_codec = FieldCodec.ForMessage(34u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> NormalDialogRewards_ = CommonFields.DefaultItemInfos;

	public const int BetterDialogRewardsFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_BetterDialogRewards_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> BetterDialogRewards_ = CommonFields.DefaultItemInfos;

	public const int BestDialogRewardsFieldNumber = 6;

	private static readonly FieldCodec<ItemInfo> _repeated_BestDialogRewards_codec = FieldCodec.ForMessage(50u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> BestDialogRewards_ = CommonFields.DefaultItemInfos;

	public const int ModelIdFieldNumber = 7;

	private int ModelId_;

	public const int Event1FieldNumber = 8;

	private static readonly FieldCodec<MountainEventRandom> _repeated_Event1_codec = FieldCodec.ForMessage(66u, MountainEventRandom.Parser);

	private RepeatedField<MountainEventRandom> Event1_ = CommonFields.DefaultMountainEventRandoms;

	public const int Event2FieldNumber = 9;

	private static readonly FieldCodec<MountainEventRandom> _repeated_Event2_codec = FieldCodec.ForMessage(74u, MountainEventRandom.Parser);

	private RepeatedField<MountainEventRandom> Event2_ = CommonFields.DefaultMountainEventRandoms;

	public const int Event3FieldNumber = 10;

	private static readonly FieldCodec<MountainEventRandom> _repeated_Event3_codec = FieldCodec.ForMessage(82u, MountainEventRandom.Parser);

	private RepeatedField<MountainEventRandom> Event3_ = CommonFields.DefaultMountainEventRandoms;

	public const int BGMFieldNumber = 11;

	private string BGM_ = "";

	public const int SweepDropIdFieldNumber = 12;

	private int SweepDropId_;

	public const int NameStrKeyFieldNumber = 13;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 14;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMountainEventNodeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMountainEventNodeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> NormalDialogRewards => NormalDialogRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> BetterDialogRewards => BetterDialogRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> BestDialogRewards => BestDialogRewards_;

	[DebuggerNonUserCode]
	public int ModelId
	{
		get
		{
			return ModelId_;
		}
		set
		{
			ModelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<MountainEventRandom> Event1 => Event1_;

	[DebuggerNonUserCode]
	public RepeatedField<MountainEventRandom> Event2 => Event2_;

	[DebuggerNonUserCode]
	public RepeatedField<MountainEventRandom> Event3 => Event3_;

	[DebuggerNonUserCode]
	public string BGM
	{
		get
		{
			return BGM_;
		}
		set
		{
			BGM_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int SweepDropId
	{
		get
		{
			return SweepDropId_;
		}
		set
		{
			SweepDropId_ = value;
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
	public ConfigDataMountainEventNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainEventNodeInfo(ConfigDataMountainEventNodeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Rewards_ = p1.Rewards_.Clone();
		NormalDialogRewards_ = p1.NormalDialogRewards_.Clone();
		BetterDialogRewards_ = p1.BetterDialogRewards_.Clone();
		BestDialogRewards_ = p1.BestDialogRewards_.Clone();
		ModelId_ = p1.ModelId_;
		Event1_ = p1.Event1_.Clone();
		Event2_ = p1.Event2_.Clone();
		Event3_ = p1.Event3_.Clone();
		BGM_ = p1.BGM_;
		SweepDropId_ = p1.SweepDropId_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainEventNodeInfo Clone()
	{
		return new ConfigDataMountainEventNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMountainEventNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainEventNodeInfo p1)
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
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		if (!NormalDialogRewards_.Equals(p1.NormalDialogRewards_))
		{
			return false;
		}
		if (!BetterDialogRewards_.Equals(p1.BetterDialogRewards_))
		{
			return false;
		}
		if (!BestDialogRewards_.Equals(p1.BestDialogRewards_))
		{
			return false;
		}
		if (ModelId != p1.ModelId)
		{
			return false;
		}
		if (!Event1_.Equals(p1.Event1_))
		{
			return false;
		}
		if (!Event2_.Equals(p1.Event2_))
		{
			return false;
		}
		if (!Event3_.Equals(p1.Event3_))
		{
			return false;
		}
		if (BGM != p1.BGM)
		{
			return false;
		}
		if (SweepDropId != p1.SweepDropId)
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
		num ^= Rewards_.GetHashCode();
		num ^= NormalDialogRewards_.GetHashCode();
		num ^= BetterDialogRewards_.GetHashCode();
		num ^= BestDialogRewards_.GetHashCode();
		if (ModelId != 0)
		{
			num ^= ModelId.GetHashCode();
		}
		num ^= Event1_.GetHashCode();
		num ^= Event2_.GetHashCode();
		num ^= Event3_.GetHashCode();
		if (BGM.Length != 0)
		{
			num ^= BGM.GetHashCode();
		}
		if (SweepDropId != 0)
		{
			num ^= SweepDropId.GetHashCode();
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
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		NormalDialogRewards_.WriteTo(p1, _repeated_NormalDialogRewards_codec);
		BetterDialogRewards_.WriteTo(p1, _repeated_BetterDialogRewards_codec);
		BestDialogRewards_.WriteTo(p1, _repeated_BestDialogRewards_codec);
		if (ModelId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ModelId);
		}
		Event1_.WriteTo(p1, _repeated_Event1_codec);
		Event2_.WriteTo(p1, _repeated_Event2_codec);
		Event3_.WriteTo(p1, _repeated_Event3_codec);
		if (BGM.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(BGM);
		}
		if (SweepDropId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(SweepDropId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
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
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		num += NormalDialogRewards_.CalculateSize(_repeated_NormalDialogRewards_codec);
		num += BetterDialogRewards_.CalculateSize(_repeated_BetterDialogRewards_codec);
		num += BestDialogRewards_.CalculateSize(_repeated_BestDialogRewards_codec);
		if (ModelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModelId);
		}
		num += Event1_.CalculateSize(_repeated_Event1_codec);
		num += Event2_.CalculateSize(_repeated_Event2_codec);
		num += Event3_.CalculateSize(_repeated_Event3_codec);
		if (BGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BGM);
		}
		if (SweepDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepDropId);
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
	public void MergeFrom(ConfigDataMountainEventNodeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Rewards_ == CommonFields.DefaultInts)
		{
			Rewards_ = CommonFields.TempInts;
			Rewards_.Add(p1.Rewards_);
			if (Rewards_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Rewards_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Rewards_.Add(p1.Rewards_);
		}
		if (NormalDialogRewards_ == CommonFields.DefaultItemInfos)
		{
			NormalDialogRewards_ = CommonFields.TempItemInfos;
			NormalDialogRewards_.Add(p1.NormalDialogRewards_);
			if (NormalDialogRewards_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				NormalDialogRewards_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			NormalDialogRewards_.Add(p1.NormalDialogRewards_);
		}
		if (BetterDialogRewards_ == CommonFields.DefaultItemInfos)
		{
			BetterDialogRewards_ = CommonFields.TempItemInfos;
			BetterDialogRewards_.Add(p1.BetterDialogRewards_);
			if (BetterDialogRewards_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				BetterDialogRewards_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			BetterDialogRewards_.Add(p1.BetterDialogRewards_);
		}
		if (BestDialogRewards_ == CommonFields.DefaultItemInfos)
		{
			BestDialogRewards_ = CommonFields.TempItemInfos;
			BestDialogRewards_.Add(p1.BestDialogRewards_);
			if (BestDialogRewards_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				BestDialogRewards_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			BestDialogRewards_.Add(p1.BestDialogRewards_);
		}
		if (p1.ModelId != 0)
		{
			ModelId = p1.ModelId;
		}
		if (Event1_ == CommonFields.DefaultMountainEventRandoms)
		{
			Event1_ = CommonFields.TempMountainEventRandoms;
			Event1_.Add(p1.Event1_);
			if (Event1_.Count != 0)
			{
				CommonFields.TempMountainEventRandoms = new RepeatedField<MountainEventRandom>();
			}
			else
			{
				Event1_ = CommonFields.DefaultMountainEventRandoms;
			}
		}
		else
		{
			Event1_.Add(p1.Event1_);
		}
		if (Event2_ == CommonFields.DefaultMountainEventRandoms)
		{
			Event2_ = CommonFields.TempMountainEventRandoms;
			Event2_.Add(p1.Event2_);
			if (Event2_.Count != 0)
			{
				CommonFields.TempMountainEventRandoms = new RepeatedField<MountainEventRandom>();
			}
			else
			{
				Event2_ = CommonFields.DefaultMountainEventRandoms;
			}
		}
		else
		{
			Event2_.Add(p1.Event2_);
		}
		if (Event3_ == CommonFields.DefaultMountainEventRandoms)
		{
			Event3_ = CommonFields.TempMountainEventRandoms;
			Event3_.Add(p1.Event3_);
			if (Event3_.Count != 0)
			{
				CommonFields.TempMountainEventRandoms = new RepeatedField<MountainEventRandom>();
			}
			else
			{
				Event3_ = CommonFields.DefaultMountainEventRandoms;
			}
		}
		else
		{
			Event3_.Add(p1.Event3_);
		}
		if (p1.BGM.Length != 0)
		{
			BGM = p1.BGM;
		}
		if (p1.SweepDropId != 0)
		{
			SweepDropId = p1.SweepDropId;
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
				if (Rewards_ == CommonFields.DefaultInts)
				{
					Rewards_ = CommonFields.TempInts;
					Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
					if (Rewards_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Rewards_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				}
				break;
			case 34u:
				if (NormalDialogRewards_ == CommonFields.DefaultItemInfos)
				{
					NormalDialogRewards_ = CommonFields.TempItemInfos;
					NormalDialogRewards_.AddEntriesFrom(p1, _repeated_NormalDialogRewards_codec);
					if (NormalDialogRewards_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						NormalDialogRewards_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					NormalDialogRewards_.AddEntriesFrom(p1, _repeated_NormalDialogRewards_codec);
				}
				break;
			case 42u:
				if (BetterDialogRewards_ == CommonFields.DefaultItemInfos)
				{
					BetterDialogRewards_ = CommonFields.TempItemInfos;
					BetterDialogRewards_.AddEntriesFrom(p1, _repeated_BetterDialogRewards_codec);
					if (BetterDialogRewards_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						BetterDialogRewards_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					BetterDialogRewards_.AddEntriesFrom(p1, _repeated_BetterDialogRewards_codec);
				}
				break;
			case 50u:
				if (BestDialogRewards_ == CommonFields.DefaultItemInfos)
				{
					BestDialogRewards_ = CommonFields.TempItemInfos;
					BestDialogRewards_.AddEntriesFrom(p1, _repeated_BestDialogRewards_codec);
					if (BestDialogRewards_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						BestDialogRewards_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					BestDialogRewards_.AddEntriesFrom(p1, _repeated_BestDialogRewards_codec);
				}
				break;
			case 56u:
				ModelId = p1.ReadInt32();
				break;
			case 66u:
				if (Event1_ == CommonFields.DefaultMountainEventRandoms)
				{
					Event1_ = CommonFields.TempMountainEventRandoms;
					Event1_.AddEntriesFrom(p1, _repeated_Event1_codec);
					if (Event1_.Count != 0)
					{
						CommonFields.TempMountainEventRandoms = new RepeatedField<MountainEventRandom>();
					}
					else
					{
						Event1_ = CommonFields.DefaultMountainEventRandoms;
					}
				}
				else
				{
					Event1_.AddEntriesFrom(p1, _repeated_Event1_codec);
				}
				break;
			case 74u:
				if (Event2_ == CommonFields.DefaultMountainEventRandoms)
				{
					Event2_ = CommonFields.TempMountainEventRandoms;
					Event2_.AddEntriesFrom(p1, _repeated_Event2_codec);
					if (Event2_.Count != 0)
					{
						CommonFields.TempMountainEventRandoms = new RepeatedField<MountainEventRandom>();
					}
					else
					{
						Event2_ = CommonFields.DefaultMountainEventRandoms;
					}
				}
				else
				{
					Event2_.AddEntriesFrom(p1, _repeated_Event2_codec);
				}
				break;
			case 82u:
				if (Event3_ == CommonFields.DefaultMountainEventRandoms)
				{
					Event3_ = CommonFields.TempMountainEventRandoms;
					Event3_.AddEntriesFrom(p1, _repeated_Event3_codec);
					if (Event3_.Count != 0)
					{
						CommonFields.TempMountainEventRandoms = new RepeatedField<MountainEventRandom>();
					}
					else
					{
						Event3_ = CommonFields.DefaultMountainEventRandoms;
					}
				}
				else
				{
					Event3_.AddEntriesFrom(p1, _repeated_Event3_codec);
				}
				break;
			case 90u:
				BGM = string.Intern(p1.ReadString());
				break;
			case 96u:
				SweepDropId = p1.ReadInt32();
				break;
			case 106u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 114u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
