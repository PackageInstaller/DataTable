using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaDialogSectionInfo : IMessage<ConfigDataUnrealSeaDialogSectionInfo>, IMessage, IEquatable<ConfigDataUnrealSeaDialogSectionInfo>, IDeepCloneable<ConfigDataUnrealSeaDialogSectionInfo>
{
	private static readonly MessageParser<ConfigDataUnrealSeaDialogSectionInfo> _parser = new MessageParser<ConfigDataUnrealSeaDialogSectionInfo>(() => new ConfigDataUnrealSeaDialogSectionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int DialogIdFieldNumber = 4;

	private int DialogId_;

	public const int PlayerExpRewardFieldNumber = 5;

	private int PlayerExpReward_;

	public const int RewardDropIdFieldNumber = 6;

	private int RewardDropId_;

	public const int CommonRewardDropIdFieldNumber = 7;

	private int CommonRewardDropId_;

	public const int CutInVideoIdFieldNumber = 8;

	private int CutInVideoId_;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public ConfigDataUnrealSeaInfo Belong { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaDialogSectionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaDialogSectionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogId
	{
		get
		{
			return DialogId_;
		}
		set
		{
			DialogId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerExpReward
	{
		get
		{
			return PlayerExpReward_;
		}
		set
		{
			PlayerExpReward_ = value;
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
	public int CommonRewardDropId
	{
		get
		{
			return CommonRewardDropId_;
		}
		set
		{
			CommonRewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CutInVideoId
	{
		get
		{
			return CutInVideoId_;
		}
		set
		{
			CutInVideoId_ = value;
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
	public ConfigDataUnrealSeaDialogSectionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaDialogSectionInfo(ConfigDataUnrealSeaDialogSectionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		DialogId_ = p1.DialogId_;
		PlayerExpReward_ = p1.PlayerExpReward_;
		RewardDropId_ = p1.RewardDropId_;
		CommonRewardDropId_ = p1.CommonRewardDropId_;
		CutInVideoId_ = p1.CutInVideoId_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaDialogSectionInfo Clone()
	{
		return new ConfigDataUnrealSeaDialogSectionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnrealSeaDialogSectionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaDialogSectionInfo p1)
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
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (DialogId != p1.DialogId)
		{
			return false;
		}
		if (PlayerExpReward != p1.PlayerExpReward)
		{
			return false;
		}
		if (RewardDropId != p1.RewardDropId)
		{
			return false;
		}
		if (CommonRewardDropId != p1.CommonRewardDropId)
		{
			return false;
		}
		if (CutInVideoId != p1.CutInVideoId)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (DialogId != 0)
		{
			num ^= DialogId.GetHashCode();
		}
		if (PlayerExpReward != 0)
		{
			num ^= PlayerExpReward.GetHashCode();
		}
		if (RewardDropId != 0)
		{
			num ^= RewardDropId.GetHashCode();
		}
		if (CommonRewardDropId != 0)
		{
			num ^= CommonRewardDropId.GetHashCode();
		}
		if (CutInVideoId != 0)
		{
			num ^= CutInVideoId.GetHashCode();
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
		if (VersionTag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VersionTag);
		}
		if (DialogId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DialogId);
		}
		if (PlayerExpReward != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(PlayerExpReward);
		}
		if (RewardDropId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(RewardDropId);
		}
		if (CommonRewardDropId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(CommonRewardDropId);
		}
		if (CutInVideoId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CutInVideoId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (DialogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogId);
		}
		if (PlayerExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExpReward);
		}
		if (RewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardDropId);
		}
		if (CommonRewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CommonRewardDropId);
		}
		if (CutInVideoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CutInVideoId);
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
	public void MergeFrom(ConfigDataUnrealSeaDialogSectionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.VersionTag != 0)
			{
				VersionTag = p1.VersionTag;
			}
			if (p1.DialogId != 0)
			{
				DialogId = p1.DialogId;
			}
			if (p1.PlayerExpReward != 0)
			{
				PlayerExpReward = p1.PlayerExpReward;
			}
			if (p1.RewardDropId != 0)
			{
				RewardDropId = p1.RewardDropId;
			}
			if (p1.CommonRewardDropId != 0)
			{
				CommonRewardDropId = p1.CommonRewardDropId;
			}
			if (p1.CutInVideoId != 0)
			{
				CutInVideoId = p1.CutInVideoId;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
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
				VersionTag = p1.ReadInt32();
				break;
			case 32u:
				DialogId = p1.ReadInt32();
				break;
			case 40u:
				PlayerExpReward = p1.ReadInt32();
				break;
			case 48u:
				RewardDropId = p1.ReadInt32();
				break;
			case 56u:
				CommonRewardDropId = p1.ReadInt32();
				break;
			case 64u:
				CutInVideoId = p1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
