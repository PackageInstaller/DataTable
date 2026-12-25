using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataArenaBattleInfo : IMessage<ConfigDataArenaBattleInfo>, IMessage, IEquatable<ConfigDataArenaBattleInfo>, IDeepCloneable<ConfigDataArenaBattleInfo>
{
	public List<int> DefendAchievementIds = new List<int>();

	private static readonly MessageParser<ConfigDataArenaBattleInfo> _parser = new MessageParser<ConfigDataArenaBattleInfo>(() => new ConfigDataArenaBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleSceneIdFieldNumber = 3;

	private int BattleSceneId_;

	public const int WinRewardFieldNumber = 4;

	private int WinReward_;

	public const int DefendCameraXFieldNumber = 5;

	private int DefendCameraX_;

	public const int DefendCameraYFieldNumber = 6;

	private int DefendCameraY_;

	public const int ImageFieldNumber = 7;

	private string Image_ = "";

	public const int NameStrKeyFieldNumber = 8;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 9;

	private string DescStrKey_ = "";

	public const int DefendWinCondStrKeyFieldNumber = 10;

	private string DefendWinCondStrKey_ = "";

	public const int DefendLoseCondStrKeyFieldNumber = 11;

	private string DefendLoseCondStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataArenaBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataArenaBattleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WinReward
	{
		get
		{
			return WinReward_;
		}
		set
		{
			WinReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefendCameraX
	{
		get
		{
			return DefendCameraX_;
		}
		set
		{
			DefendCameraX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefendCameraY
	{
		get
		{
			return DefendCameraY_;
		}
		set
		{
			DefendCameraY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Image
	{
		get
		{
			return Image_;
		}
		set
		{
			Image_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string DefendWinCondStrKey
	{
		get
		{
			return DefendWinCondStrKey_;
		}
		set
		{
			DefendWinCondStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DefendWinCond => ConfigDataUtils._0024Shb(DefendWinCondStrKey);

	[DebuggerNonUserCode]
	public string DefendLoseCondStrKey
	{
		get
		{
			return DefendLoseCondStrKey_;
		}
		set
		{
			DefendLoseCondStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DefendLoseCond => ConfigDataUtils._0024Shb(DefendLoseCondStrKey);

	[DebuggerNonUserCode]
	public ConfigDataArenaBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaBattleInfo(ConfigDataArenaBattleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleSceneId_ = p1.BattleSceneId_;
		WinReward_ = p1.WinReward_;
		DefendCameraX_ = p1.DefendCameraX_;
		DefendCameraY_ = p1.DefendCameraY_;
		Image_ = p1.Image_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		DefendWinCondStrKey_ = p1.DefendWinCondStrKey_;
		DefendLoseCondStrKey_ = p1.DefendLoseCondStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaBattleInfo Clone()
	{
		return new ConfigDataArenaBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataArenaBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataArenaBattleInfo p1)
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
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (WinReward != p1.WinReward)
		{
			return false;
		}
		if (DefendCameraX != p1.DefendCameraX)
		{
			return false;
		}
		if (DefendCameraY != p1.DefendCameraY)
		{
			return false;
		}
		if (Image != p1.Image)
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
		if (DefendWinCondStrKey != p1.DefendWinCondStrKey)
		{
			return false;
		}
		if (DefendLoseCondStrKey != p1.DefendLoseCondStrKey)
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
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (WinReward != 0)
		{
			num ^= WinReward.GetHashCode();
		}
		if (DefendCameraX != 0)
		{
			num ^= DefendCameraX.GetHashCode();
		}
		if (DefendCameraY != 0)
		{
			num ^= DefendCameraY.GetHashCode();
		}
		if (Image.Length != 0)
		{
			num ^= Image.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (DefendWinCondStrKey.Length != 0)
		{
			num ^= DefendWinCondStrKey.GetHashCode();
		}
		if (DefendLoseCondStrKey.Length != 0)
		{
			num ^= DefendLoseCondStrKey.GetHashCode();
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
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleSceneId);
		}
		if (WinReward != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(WinReward);
		}
		if (DefendCameraX != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DefendCameraX);
		}
		if (DefendCameraY != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DefendCameraY);
		}
		if (Image.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(Image);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(DescStrKey);
		}
		if (DefendWinCondStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(DefendWinCondStrKey);
		}
		if (DefendLoseCondStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(DefendLoseCondStrKey);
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
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (WinReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinReward);
		}
		if (DefendCameraX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefendCameraX);
		}
		if (DefendCameraY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefendCameraY);
		}
		if (Image.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Image);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (DefendWinCondStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DefendWinCondStrKey);
		}
		if (DefendLoseCondStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DefendLoseCondStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataArenaBattleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BattleSceneId != 0)
			{
				BattleSceneId = p1.BattleSceneId;
			}
			if (p1.WinReward != 0)
			{
				WinReward = p1.WinReward;
			}
			if (p1.DefendCameraX != 0)
			{
				DefendCameraX = p1.DefendCameraX;
			}
			if (p1.DefendCameraY != 0)
			{
				DefendCameraY = p1.DefendCameraY;
			}
			if (p1.Image.Length != 0)
			{
				Image = p1.Image;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.DescStrKey.Length != 0)
			{
				DescStrKey = p1.DescStrKey;
			}
			if (p1.DefendWinCondStrKey.Length != 0)
			{
				DefendWinCondStrKey = p1.DefendWinCondStrKey;
			}
			if (p1.DefendLoseCondStrKey.Length != 0)
			{
				DefendLoseCondStrKey = p1.DefendLoseCondStrKey;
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
				BattleSceneId = p1.ReadInt32();
				break;
			case 32u:
				WinReward = p1.ReadInt32();
				break;
			case 40u:
				DefendCameraX = p1.ReadInt32();
				break;
			case 48u:
				DefendCameraY = p1.ReadInt32();
				break;
			case 58u:
				Image = string.Intern(p1.ReadString());
				break;
			case 66u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 74u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 82u:
				DefendWinCondStrKey = string.Intern(p1.ReadString());
				break;
			case 90u:
				DefendLoseCondStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
