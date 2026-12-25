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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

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
	public ConfigDataXiyouRelicChestInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouRelicChestInfo(ConfigDataXiyouRelicChestInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Icon_ = p1.Icon_;
		RelicWeightItemList_ = p1.RelicWeightItemList_.Clone();
		CandidateCount_ = p1.CandidateCount_;
		DescStrKey_ = p1.DescStrKey_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouRelicChestInfo Clone()
	{
		return new ConfigDataXiyouRelicChestInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataXiyouRelicChestInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouRelicChestInfo p1)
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
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (!RelicWeightItemList_.Equals(p1.RelicWeightItemList_))
		{
			return false;
		}
		if (CandidateCount != p1.CandidateCount)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Icon);
		}
		RelicWeightItemList_.WriteTo(p1, _repeated_RelicWeightItemList_codec);
		if (CandidateCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CandidateCount);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(DescStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataXiyouRelicChestInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (RelicWeightItemList_ == CommonFields.DefaultXiyouWeightItems)
		{
			RelicWeightItemList_ = CommonFields.TempXiyouWeightItems;
			RelicWeightItemList_.Add(p1.RelicWeightItemList_);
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
			RelicWeightItemList_.Add(p1.RelicWeightItemList_);
		}
		if (p1.CandidateCount != 0)
		{
			CandidateCount = p1.CandidateCount;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				Icon = string.Intern(p1.ReadString());
				break;
			case 34u:
				if (RelicWeightItemList_ == CommonFields.DefaultXiyouWeightItems)
				{
					RelicWeightItemList_ = CommonFields.TempXiyouWeightItems;
					RelicWeightItemList_.AddEntriesFrom(p1, _repeated_RelicWeightItemList_codec);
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
					RelicWeightItemList_.AddEntriesFrom(p1, _repeated_RelicWeightItemList_codec);
				}
				break;
			case 40u:
				CandidateCount = p1.ReadInt32();
				break;
			case 50u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
