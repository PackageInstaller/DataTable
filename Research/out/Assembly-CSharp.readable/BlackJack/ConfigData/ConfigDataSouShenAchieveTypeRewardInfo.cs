using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenAchieveTypeRewardInfo : IMessage<ConfigDataSouShenAchieveTypeRewardInfo>, IMessage, IEquatable<ConfigDataSouShenAchieveTypeRewardInfo>, IDeepCloneable<ConfigDataSouShenAchieveTypeRewardInfo>
{
	private static readonly MessageParser<ConfigDataSouShenAchieveTypeRewardInfo> _parser = new MessageParser<ConfigDataSouShenAchieveTypeRewardInfo>(() => new ConfigDataSouShenAchieveTypeRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NeedPointFieldNumber = 3;

	private int NeedPoint_;

	public const int RewardDropIdFieldNumber = 4;

	private int RewardDropId_;

	public const int RewardCardIDFieldNumber = 5;

	private int RewardCardID_;

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 7;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenAchieveTypeRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenAchieveTypeRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NeedPoint
	{
		get
		{
			return NeedPoint_;
		}
		set
		{
			NeedPoint_ = value;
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
	public int RewardCardID
	{
		get
		{
			return RewardCardID_;
		}
		set
		{
			RewardCardID_ = value;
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
	public ConfigDataSouShenAchieveTypeRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenAchieveTypeRewardInfo(ConfigDataSouShenAchieveTypeRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NeedPoint_ = p1.NeedPoint_;
		RewardDropId_ = p1.RewardDropId_;
		RewardCardID_ = p1.RewardCardID_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenAchieveTypeRewardInfo Clone()
	{
		return new ConfigDataSouShenAchieveTypeRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenAchieveTypeRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenAchieveTypeRewardInfo p1)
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
		if (NeedPoint != p1.NeedPoint)
		{
			return false;
		}
		if (RewardDropId != p1.RewardDropId)
		{
			return false;
		}
		if (RewardCardID != p1.RewardCardID)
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
		if (NeedPoint != 0)
		{
			num ^= NeedPoint.GetHashCode();
		}
		if (RewardDropId != 0)
		{
			num ^= RewardDropId.GetHashCode();
		}
		if (RewardCardID != 0)
		{
			num ^= RewardCardID.GetHashCode();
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
		if (NeedPoint != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NeedPoint);
		}
		if (RewardDropId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RewardDropId);
		}
		if (RewardCardID != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(RewardCardID);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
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
		if (NeedPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedPoint);
		}
		if (RewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardDropId);
		}
		if (RewardCardID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardCardID);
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
	public void MergeFrom(ConfigDataSouShenAchieveTypeRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.NeedPoint != 0)
			{
				NeedPoint = p1.NeedPoint;
			}
			if (p1.RewardDropId != 0)
			{
				RewardDropId = p1.RewardDropId;
			}
			if (p1.RewardCardID != 0)
			{
				RewardCardID = p1.RewardCardID;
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
				NeedPoint = p1.ReadInt32();
				break;
			case 32u:
				RewardDropId = p1.ReadInt32();
				break;
			case 40u:
				RewardCardID = p1.ReadInt32();
				break;
			case 50u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
