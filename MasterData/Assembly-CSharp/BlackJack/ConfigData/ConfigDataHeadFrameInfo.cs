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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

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

	public string Source => ConfigDataUtils._0024kGb(SourceStrKey);

	[DebuggerNonUserCode]
	public ConfigDataHeadFrameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHeadFrameInfo(ConfigDataHeadFrameInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SortID_ = _1.SortID_;
		ResourcePath_ = _1.ResourcePath_;
		Rank_ = _1.Rank_;
		IsHide_ = _1.IsHide_;
		PeakArenaSeasonId_ = _1.PeakArenaSeasonId_;
		GroupId_ = _1.GroupId_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		SourceStrKey_ = _1.SourceStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHeadFrameInfo Clone()
	{
		return new ConfigDataHeadFrameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHeadFrameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHeadFrameInfo _1)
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
		if (SortID != _1.SortID)
		{
			return false;
		}
		if (ResourcePath != _1.ResourcePath)
		{
			return false;
		}
		if (Rank != _1.Rank)
		{
			return false;
		}
		if (IsHide != _1.IsHide)
		{
			return false;
		}
		if (PeakArenaSeasonId != _1.PeakArenaSeasonId)
		{
			return false;
		}
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (SourceStrKey != _1.SourceStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SortID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SortID);
		}
		if (ResourcePath.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(ResourcePath);
		}
		if (Rank != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Rank);
		}
		if (IsHide)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsHide);
		}
		if (PeakArenaSeasonId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(PeakArenaSeasonId);
		}
		if (GroupId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(GroupId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(DescStrKey);
		}
		if (SourceStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(SourceStrKey);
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
	public void MergeFrom(ConfigDataHeadFrameInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SortID != 0)
			{
				SortID = _1.SortID;
			}
			if (_1.ResourcePath.Length != 0)
			{
				ResourcePath = _1.ResourcePath;
			}
			if (_1.Rank != 0)
			{
				Rank = _1.Rank;
			}
			if (_1.IsHide)
			{
				IsHide = _1.IsHide;
			}
			if (_1.PeakArenaSeasonId != 0)
			{
				PeakArenaSeasonId = _1.PeakArenaSeasonId;
			}
			if (_1.GroupId != 0)
			{
				GroupId = _1.GroupId;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			if (_1.DescStrKey.Length != 0)
			{
				DescStrKey = _1.DescStrKey;
			}
			if (_1.SourceStrKey.Length != 0)
			{
				SourceStrKey = _1.SourceStrKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				SortID = _1.ReadInt32();
				break;
			case 34u:
				ResourcePath = string.Intern(_1.ReadString());
				break;
			case 40u:
				Rank = _1.ReadInt32();
				break;
			case 48u:
				IsHide = _1.ReadBool();
				break;
			case 56u:
				PeakArenaSeasonId = _1.ReadInt32();
				break;
			case 64u:
				GroupId = _1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 90u:
				SourceStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
