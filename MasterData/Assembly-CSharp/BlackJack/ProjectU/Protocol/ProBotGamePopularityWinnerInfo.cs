using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGamePopularityWinnerInfo : IMessage<ProBotGamePopularityWinnerInfo>, IMessage, IEquatable<ProBotGamePopularityWinnerInfo>, IDeepCloneable<ProBotGamePopularityWinnerInfo>
{
	private static readonly MessageParser<ProBotGamePopularityWinnerInfo> _parser = new MessageParser<ProBotGamePopularityWinnerInfo>(() => new ProBotGamePopularityWinnerInfo());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int HeadIconFieldNumber = 2;

	private long HeadIcon_;

	public const int UserIdFieldNumber = 3;

	private string UserId_ = "";

	public const int NameFieldNumber = 4;

	private string Name_ = "";

	public const int EquipTitleIdFieldNumber = 5;

	private int EquipTitleId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGamePopularityWinnerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(52);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long HeadIcon
	{
		get
		{
			return HeadIcon_;
		}
		set
		{
			HeadIcon_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int EquipTitleId
	{
		get
		{
			return EquipTitleId_;
		}
		set
		{
			EquipTitleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGamePopularityWinnerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGamePopularityWinnerInfo(ProBotGamePopularityWinnerInfo p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		HeadIcon_ = p1.HeadIcon_;
		UserId_ = p1.UserId_;
		Name_ = p1.Name_;
		EquipTitleId_ = p1.EquipTitleId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGamePopularityWinnerInfo Clone()
	{
		return new ProBotGamePopularityWinnerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBotGamePopularityWinnerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGamePopularityWinnerInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (HeadIcon != p1.HeadIcon)
		{
			return false;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (Name != p1.Name)
		{
			return false;
		}
		if (EquipTitleId != p1.EquipTitleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (HeadIcon != 0L)
		{
			num ^= HeadIcon.GetHashCode();
		}
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (EquipTitleId != 0)
		{
			num ^= EquipTitleId.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (HeadIcon != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(HeadIcon);
		}
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(UserId);
		}
		if (Name.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Name);
		}
		if (EquipTitleId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(EquipTitleId);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (HeadIcon != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HeadIcon);
		}
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (EquipTitleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipTitleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGamePopularityWinnerInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.HeadIcon != 0L)
			{
				HeadIcon = p1.HeadIcon;
			}
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			if (p1.EquipTitleId != 0)
			{
				EquipTitleId = p1.EquipTitleId;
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
			case 8u:
				EntryId = p1.ReadInt32();
				break;
			case 16u:
				HeadIcon = p1.ReadInt64();
				break;
			case 26u:
				UserId = p1.ReadString();
				break;
			case 34u:
				Name = p1.ReadString();
				break;
			case 40u:
				EquipTitleId = p1.ReadInt32();
				break;
			}
		}
	}
}
