using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataStorySumCatalogInfo : IMessage<ConfigDataStorySumCatalogInfo>, IMessage, IEquatable<ConfigDataStorySumCatalogInfo>, IDeepCloneable<ConfigDataStorySumCatalogInfo>
{
	private static readonly MessageParser<ConfigDataStorySumCatalogInfo> _parser = new MessageParser<ConfigDataStorySumCatalogInfo>(() => new ConfigDataStorySumCatalogInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ChildIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ChildIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ChildIds_ = CommonFields.DefaultInts;

	public const int ItemIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ItemIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ItemIds_ = CommonFields.DefaultInts;

	public const int CataLogRewardsFieldNumber = 5;

	private static readonly FieldCodec<CatalogRewardInfo> _repeated_CataLogRewards_codec = FieldCodec.ForMessage(42u, CatalogRewardInfo.Parser);

	private RepeatedField<CatalogRewardInfo> CataLogRewards_ = CommonFields.DefaultCatalogRewardInfos;

	public const int TitleStateFieldNumber = 6;

	private string TitleState_ = "";

	public const int IsNewCollectionFieldNumber = 7;

	private bool IsNewCollection_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataStorySumCatalogInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataStorySumCatalogInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ChildIds => ChildIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ItemIds => ItemIds_;

	[DebuggerNonUserCode]
	public RepeatedField<CatalogRewardInfo> CataLogRewards => CataLogRewards_;

	[DebuggerNonUserCode]
	public string TitleState
	{
		get
		{
			return TitleState_;
		}
		set
		{
			TitleState_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsNewCollection
	{
		get
		{
			return IsNewCollection_;
		}
		set
		{
			IsNewCollection_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataStorySumCatalogInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataStorySumCatalogInfo(ConfigDataStorySumCatalogInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ChildIds_ = _1.ChildIds_.Clone();
		ItemIds_ = _1.ItemIds_.Clone();
		CataLogRewards_ = _1.CataLogRewards_.Clone();
		TitleState_ = _1.TitleState_;
		IsNewCollection_ = _1.IsNewCollection_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStorySumCatalogInfo Clone()
	{
		return new ConfigDataStorySumCatalogInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataStorySumCatalogInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStorySumCatalogInfo _1)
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
		if (!ChildIds_.Equals(_1.ChildIds_))
		{
			return false;
		}
		if (!ItemIds_.Equals(_1.ItemIds_))
		{
			return false;
		}
		if (!CataLogRewards_.Equals(_1.CataLogRewards_))
		{
			return false;
		}
		if (TitleState != _1.TitleState)
		{
			return false;
		}
		if (IsNewCollection != _1.IsNewCollection)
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
		num ^= ChildIds_.GetHashCode();
		num ^= ItemIds_.GetHashCode();
		num ^= CataLogRewards_.GetHashCode();
		if (TitleState.Length != 0)
		{
			num ^= TitleState.GetHashCode();
		}
		if (IsNewCollection)
		{
			num ^= IsNewCollection.GetHashCode();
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
		ChildIds_.WriteTo(_1, _repeated_ChildIds_codec);
		ItemIds_.WriteTo(_1, _repeated_ItemIds_codec);
		CataLogRewards_.WriteTo(_1, _repeated_CataLogRewards_codec);
		if (TitleState.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(TitleState);
		}
		if (IsNewCollection)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(IsNewCollection);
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
		num += ChildIds_.CalculateSize(_repeated_ChildIds_codec);
		num += ItemIds_.CalculateSize(_repeated_ItemIds_codec);
		num += CataLogRewards_.CalculateSize(_repeated_CataLogRewards_codec);
		if (TitleState.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleState);
		}
		if (IsNewCollection)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataStorySumCatalogInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ChildIds_ == CommonFields.DefaultInts)
		{
			ChildIds_ = CommonFields.TempInts;
			ChildIds_.Add(_1.ChildIds_);
			if (ChildIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ChildIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ChildIds_.Add(_1.ChildIds_);
		}
		if (ItemIds_ == CommonFields.DefaultInts)
		{
			ItemIds_ = CommonFields.TempInts;
			ItemIds_.Add(_1.ItemIds_);
			if (ItemIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ItemIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ItemIds_.Add(_1.ItemIds_);
		}
		if (CataLogRewards_ == CommonFields.DefaultCatalogRewardInfos)
		{
			CataLogRewards_ = CommonFields.TempCatalogRewardInfos;
			CataLogRewards_.Add(_1.CataLogRewards_);
			if (CataLogRewards_.Count != 0)
			{
				CommonFields.TempCatalogRewardInfos = new RepeatedField<CatalogRewardInfo>();
			}
			else
			{
				CataLogRewards_ = CommonFields.DefaultCatalogRewardInfos;
			}
		}
		else
		{
			CataLogRewards_.Add(_1.CataLogRewards_);
		}
		if (_1.TitleState.Length != 0)
		{
			TitleState = _1.TitleState;
		}
		if (_1.IsNewCollection)
		{
			IsNewCollection = _1.IsNewCollection;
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
				if (ChildIds_ == CommonFields.DefaultInts)
				{
					ChildIds_ = CommonFields.TempInts;
					ChildIds_.AddEntriesFrom(_1, _repeated_ChildIds_codec);
					if (ChildIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ChildIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ChildIds_.AddEntriesFrom(_1, _repeated_ChildIds_codec);
				}
				break;
			case 32u:
			case 34u:
				if (ItemIds_ == CommonFields.DefaultInts)
				{
					ItemIds_ = CommonFields.TempInts;
					ItemIds_.AddEntriesFrom(_1, _repeated_ItemIds_codec);
					if (ItemIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ItemIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ItemIds_.AddEntriesFrom(_1, _repeated_ItemIds_codec);
				}
				break;
			case 42u:
				if (CataLogRewards_ == CommonFields.DefaultCatalogRewardInfos)
				{
					CataLogRewards_ = CommonFields.TempCatalogRewardInfos;
					CataLogRewards_.AddEntriesFrom(_1, _repeated_CataLogRewards_codec);
					if (CataLogRewards_.Count != 0)
					{
						CommonFields.TempCatalogRewardInfos = new RepeatedField<CatalogRewardInfo>();
					}
					else
					{
						CataLogRewards_ = CommonFields.DefaultCatalogRewardInfos;
					}
				}
				else
				{
					CataLogRewards_.AddEntriesFrom(_1, _repeated_CataLogRewards_codec);
				}
				break;
			case 50u:
				TitleState = string.Intern(_1.ReadString());
				break;
			case 56u:
				IsNewCollection = _1.ReadBool();
				break;
			}
		}
	}
}
