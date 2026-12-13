using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouRelicChestInfo : IMessage<ConfigDataXiyouRelicChestInfo>, IMessage, IEquatable<ConfigDataXiyouRelicChestInfo>, IDeepCloneable<ConfigDataXiyouRelicChestInfo>
{
	public Dictionary<int, int> RelicId2Weight = new Dictionary<int, int>();

	private static readonly MessageParser<ConfigDataXiyouRelicChestInfo> _parser = new MessageParser<ConfigDataXiyouRelicChestInfo>(() => new ConfigDataXiyouRelicChestInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IconFieldNumber = 3;

	private string Icon_ = "";

	public const int RelicWeightItemListFieldNumber = 4;

	private static readonly FieldCodec<XiyouWeightItem> _repeated_RelicWeightItemList_codec = FieldCodec.ForMessage(34u, XiyouWeightItem.Parser);

	private RepeatedField<XiyouWeightItem> RelicWeightItemList_ = CommonFields.DefaultXiyouWeightItems;

	public const int CandidateCountFieldNumber = 5;

	private int CandidateCount_;

	public const int DescStrKeyFieldNumber = 6;

	private string DescStrKey_ = "";

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouRelicChestInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouRelicChestInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<XiyouWeightItem> RelicWeightItemList => RelicWeightItemList_;

	[DebuggerNonUserCode]
	public int CandidateCount
	{
		get
		{
			return CandidateCount_;
		}
		set
		{
			CandidateCount_ = value;
		}
	}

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
	public ConfigDataXiyouRelicChestInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouRelicChestInfo(ConfigDataXiyouRelicChestInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Icon_ = _1.Icon_;
		RelicWeightItemList_ = _1.RelicWeightItemList_.Clone();
		CandidateCount_ = _1.CandidateCount_;
		DescStrKey_ = _1.DescStrKey_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouRelicChestInfo Clone()
	{
		return new ConfigDataXiyouRelicChestInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXiyouRelicChestInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouRelicChestInfo _1)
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
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (!RelicWeightItemList_.Equals(_1.RelicWeightItemList_))
		{
			return false;
		}
		if (CandidateCount != _1.CandidateCount)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		num ^= RelicWeightItemList_.GetHashCode();
		if (CandidateCount != 0)
		{
			num ^= CandidateCount.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Icon);
		}
		RelicWeightItemList_.WriteTo(_1, _repeated_RelicWeightItemList_codec);
		if (CandidateCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CandidateCount);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(DescStrKey);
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
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		num += RelicWeightItemList_.CalculateSize(_repeated_RelicWeightItemList_codec);
		if (CandidateCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CandidateCount);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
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
	public void MergeFrom(ConfigDataXiyouRelicChestInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (RelicWeightItemList_ == CommonFields.DefaultXiyouWeightItems)
		{
			RelicWeightItemList_ = CommonFields.TempXiyouWeightItems;
			RelicWeightItemList_.Add(_1.RelicWeightItemList_);
			if (RelicWeightItemList_.Count != 0)
			{
				CommonFields.TempXiyouWeightItems = new RepeatedField<XiyouWeightItem>();
			}
			else
			{
				RelicWeightItemList_ = CommonFields.DefaultXiyouWeightItems;
			}
		}
		else
		{
			RelicWeightItemList_.Add(_1.RelicWeightItemList_);
		}
		if (_1.CandidateCount != 0)
		{
			CandidateCount = _1.CandidateCount;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
			case 26u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 34u:
				if (RelicWeightItemList_ == CommonFields.DefaultXiyouWeightItems)
				{
					RelicWeightItemList_ = CommonFields.TempXiyouWeightItems;
					RelicWeightItemList_.AddEntriesFrom(_1, _repeated_RelicWeightItemList_codec);
					if (RelicWeightItemList_.Count != 0)
					{
						CommonFields.TempXiyouWeightItems = new RepeatedField<XiyouWeightItem>();
					}
					else
					{
						RelicWeightItemList_ = CommonFields.DefaultXiyouWeightItems;
					}
				}
				else
				{
					RelicWeightItemList_.AddEntriesFrom(_1, _repeated_RelicWeightItemList_codec);
				}
				break;
			case 40u:
				CandidateCount = _1.ReadInt32();
				break;
			case 50u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
