using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHeadFrameInfo : IMessage<ConfigDataHeadFrameInfo>, IMessage, IEquatable<ConfigDataHeadFrameInfo>, IDeepCloneable<ConfigDataHeadFrameInfo>
{
	private static readonly MessageParser<ConfigDataHeadFrameInfo> _parser = new MessageParser<ConfigDataHeadFrameInfo>(() => new ConfigDataHeadFrameInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SortIDFieldNumber = 3;

	private int SortID_;

	public const int ResourcePathFieldNumber = 4;

	private string ResourcePath_ = "";

	public const int RankFieldNumber = 5;

	private int Rank_;

	public const int IsHideFieldNumber = 6;

	private bool IsHide_;

	public const int PeakArenaSeasonIdFieldNumber = 7;

	private int PeakArenaSeasonId_;

	public const int GroupIdFieldNumber = 8;

	private int GroupId_;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 10;

	private string DescStrKey_ = "";

	public const int SourceStrKeyFieldNumber = 11;

	private string SourceStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHeadFrameInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHeadFrameInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SortID
	{
		get
		{
			return SortID_;
		}
		set
		{
			SortID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ResourcePath
	{
		get
		{
			return ResourcePath_;
		}
		set
		{
			ResourcePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Rank
	{
		get
		{
			return Rank_;
		}
		set
		{
			Rank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsHide
	{
		get
		{
			return IsHide_;
		}
		set
		{
			IsHide_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PeakArenaSeasonId
	{
		get
		{
			return PeakArenaSeasonId_;
		}
		set
		{
			PeakArenaSeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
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
	public string SourceStrKey
	{
		get
		{
			return SourceStrKey_;
		}
		set
		{
			SourceStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Source => ConfigDataUtils._0024Shb(SourceStrKey);

	[DebuggerNonUserCode]
	public ConfigDataHeadFrameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHeadFrameInfo(ConfigDataHeadFrameInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SortID_ = p1.SortID_;
		ResourcePath_ = p1.ResourcePath_;
		Rank_ = p1.Rank_;
		IsHide_ = p1.IsHide_;
		PeakArenaSeasonId_ = p1.PeakArenaSeasonId_;
		GroupId_ = p1.GroupId_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		SourceStrKey_ = p1.SourceStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHeadFrameInfo Clone()
	{
		return new ConfigDataHeadFrameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHeadFrameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHeadFrameInfo p1)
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
		if (SortID != p1.SortID)
		{
			return false;
		}
		if (ResourcePath != p1.ResourcePath)
		{
			return false;
		}
		if (Rank != p1.Rank)
		{
			return false;
		}
		if (IsHide != p1.IsHide)
		{
			return false;
		}
		if (PeakArenaSeasonId != p1.PeakArenaSeasonId)
		{
			return false;
		}
		if (GroupId != p1.GroupId)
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
		if (SourceStrKey != p1.SourceStrKey)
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
		if (SortID != 0)
		{
			num ^= SortID.GetHashCode();
		}
		if (ResourcePath.Length != 0)
		{
			num ^= ResourcePath.GetHashCode();
		}
		if (Rank != 0)
		{
			num ^= Rank.GetHashCode();
		}
		if (IsHide)
		{
			num ^= IsHide.GetHashCode();
		}
		if (PeakArenaSeasonId != 0)
		{
			num ^= PeakArenaSeasonId.GetHashCode();
		}
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (SourceStrKey.Length != 0)
		{
			num ^= SourceStrKey.GetHashCode();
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
		if (SortID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SortID);
		}
		if (ResourcePath.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(ResourcePath);
		}
		if (Rank != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Rank);
		}
		if (IsHide)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsHide);
		}
		if (PeakArenaSeasonId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(PeakArenaSeasonId);
		}
		if (GroupId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(GroupId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(DescStrKey);
		}
		if (SourceStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(SourceStrKey);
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
		if (SortID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortID);
		}
		if (ResourcePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ResourcePath);
		}
		if (Rank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rank);
		}
		if (IsHide)
		{
			num += 2;
		}
		if (PeakArenaSeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PeakArenaSeasonId);
		}
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (SourceStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SourceStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHeadFrameInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SortID != 0)
			{
				SortID = p1.SortID;
			}
			if (p1.ResourcePath.Length != 0)
			{
				ResourcePath = p1.ResourcePath;
			}
			if (p1.Rank != 0)
			{
				Rank = p1.Rank;
			}
			if (p1.IsHide)
			{
				IsHide = p1.IsHide;
			}
			if (p1.PeakArenaSeasonId != 0)
			{
				PeakArenaSeasonId = p1.PeakArenaSeasonId;
			}
			if (p1.GroupId != 0)
			{
				GroupId = p1.GroupId;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.DescStrKey.Length != 0)
			{
				DescStrKey = p1.DescStrKey;
			}
			if (p1.SourceStrKey.Length != 0)
			{
				SourceStrKey = p1.SourceStrKey;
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
				SortID = p1.ReadInt32();
				break;
			case 34u:
				ResourcePath = string.Intern(p1.ReadString());
				break;
			case 40u:
				Rank = p1.ReadInt32();
				break;
			case 48u:
				IsHide = p1.ReadBool();
				break;
			case 56u:
				PeakArenaSeasonId = p1.ReadInt32();
				break;
			case 64u:
				GroupId = p1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 82u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 90u:
				SourceStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
