using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRankingListInfo : IMessage<ConfigDataRankingListInfo>, IMessage, IEquatable<ConfigDataRankingListInfo>, IDeepCloneable<ConfigDataRankingListInfo>
{
	private static readonly MessageParser<ConfigDataRankingListInfo> _parser = new MessageParser<ConfigDataRankingListInfo>(() => new ConfigDataRankingListInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GlobalRankingListFieldNumber = 3;

	private bool GlobalRankingList_;

	public const int NameStrKeyFieldNumber = 4;

	private string NameStrKey_ = "";

	public const int RankCharImageStrKeyFieldNumber = 5;

	private string RankCharImageStrKey_ = "";

	public const int RankCharNameStrKeyFieldNumber = 6;

	private string RankCharNameStrKey_ = "";

	public const int LeadboardStrKeyFieldNumber = 7;

	private string LeadboardStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRankingListInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRankingListInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool GlobalRankingList
	{
		get
		{
			return GlobalRankingList_;
		}
		set
		{
			GlobalRankingList_ = value;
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
	public string RankCharImageStrKey
	{
		get
		{
			return RankCharImageStrKey_;
		}
		set
		{
			RankCharImageStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string RankCharImageTxt => ConfigDataUtils._0024Shb(RankCharImageStrKey);

	[DebuggerNonUserCode]
	public string RankCharNameStrKey
	{
		get
		{
			return RankCharNameStrKey_;
		}
		set
		{
			RankCharNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string RankCharNameTxt => ConfigDataUtils._0024Shb(RankCharNameStrKey);

	[DebuggerNonUserCode]
	public string LeadboardStrKey
	{
		get
		{
			return LeadboardStrKey_;
		}
		set
		{
			LeadboardStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string LeadboardName => ConfigDataUtils._0024Shb(LeadboardStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRankingListInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRankingListInfo(ConfigDataRankingListInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GlobalRankingList_ = p1.GlobalRankingList_;
		NameStrKey_ = p1.NameStrKey_;
		RankCharImageStrKey_ = p1.RankCharImageStrKey_;
		RankCharNameStrKey_ = p1.RankCharNameStrKey_;
		LeadboardStrKey_ = p1.LeadboardStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRankingListInfo Clone()
	{
		return new ConfigDataRankingListInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRankingListInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRankingListInfo p1)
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
		if (GlobalRankingList != p1.GlobalRankingList)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (RankCharImageStrKey != p1.RankCharImageStrKey)
		{
			return false;
		}
		if (RankCharNameStrKey != p1.RankCharNameStrKey)
		{
			return false;
		}
		if (LeadboardStrKey != p1.LeadboardStrKey)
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
		if (GlobalRankingList)
		{
			num ^= GlobalRankingList.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (RankCharImageStrKey.Length != 0)
		{
			num ^= RankCharImageStrKey.GetHashCode();
		}
		if (RankCharNameStrKey.Length != 0)
		{
			num ^= RankCharNameStrKey.GetHashCode();
		}
		if (LeadboardStrKey.Length != 0)
		{
			num ^= LeadboardStrKey.GetHashCode();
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
		if (GlobalRankingList)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(GlobalRankingList);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(NameStrKey);
		}
		if (RankCharImageStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(RankCharImageStrKey);
		}
		if (RankCharNameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(RankCharNameStrKey);
		}
		if (LeadboardStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(LeadboardStrKey);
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
		if (GlobalRankingList)
		{
			num += 2;
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (RankCharImageStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RankCharImageStrKey);
		}
		if (RankCharNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RankCharNameStrKey);
		}
		if (LeadboardStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LeadboardStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRankingListInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.GlobalRankingList)
			{
				GlobalRankingList = p1.GlobalRankingList;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.RankCharImageStrKey.Length != 0)
			{
				RankCharImageStrKey = p1.RankCharImageStrKey;
			}
			if (p1.RankCharNameStrKey.Length != 0)
			{
				RankCharNameStrKey = p1.RankCharNameStrKey;
			}
			if (p1.LeadboardStrKey.Length != 0)
			{
				LeadboardStrKey = p1.LeadboardStrKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				GlobalRankingList = p1.ReadBool();
				break;
			case 34u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 42u:
				RankCharImageStrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				RankCharNameStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				LeadboardStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
