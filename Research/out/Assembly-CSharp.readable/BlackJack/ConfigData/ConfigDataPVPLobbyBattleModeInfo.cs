using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPVPLobbyBattleModeInfo : IMessage<ConfigDataPVPLobbyBattleModeInfo>, IMessage, IEquatable<ConfigDataPVPLobbyBattleModeInfo>, IDeepCloneable<ConfigDataPVPLobbyBattleModeInfo>
{
	private static readonly MessageParser<ConfigDataPVPLobbyBattleModeInfo> _parser = new MessageParser<ConfigDataPVPLobbyBattleModeInfo>(() => new ConfigDataPVPLobbyBattleModeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleTeamIdFieldNumber = 3;

	private int BattleTeamId_;

	public const int BanpicGroupIdFieldNumber = 4;

	private int BanpicGroupId_;

	public const int FormationCharNumFieldNumber = 5;

	private int FormationCharNum_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPVPLobbyBattleModeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPVPLobbyBattleModeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BattleTeamId
	{
		get
		{
			return BattleTeamId_;
		}
		set
		{
			BattleTeamId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BanpicGroupId
	{
		get
		{
			return BanpicGroupId_;
		}
		set
		{
			BanpicGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FormationCharNum
	{
		get
		{
			return FormationCharNum_;
		}
		set
		{
			FormationCharNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataPVPLobbyBattleModeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPVPLobbyBattleModeInfo(ConfigDataPVPLobbyBattleModeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleTeamId_ = p1.BattleTeamId_;
		BanpicGroupId_ = p1.BanpicGroupId_;
		FormationCharNum_ = p1.FormationCharNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPVPLobbyBattleModeInfo Clone()
	{
		return new ConfigDataPVPLobbyBattleModeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPVPLobbyBattleModeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPVPLobbyBattleModeInfo p1)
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
		if (BattleTeamId != p1.BattleTeamId)
		{
			return false;
		}
		if (BanpicGroupId != p1.BanpicGroupId)
		{
			return false;
		}
		if (FormationCharNum != p1.FormationCharNum)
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
		if (BattleTeamId != 0)
		{
			num ^= BattleTeamId.GetHashCode();
		}
		if (BanpicGroupId != 0)
		{
			num ^= BanpicGroupId.GetHashCode();
		}
		if (FormationCharNum != 0)
		{
			num ^= FormationCharNum.GetHashCode();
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
		if (BattleTeamId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleTeamId);
		}
		if (BanpicGroupId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BanpicGroupId);
		}
		if (FormationCharNum != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FormationCharNum);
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
		if (BattleTeamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleTeamId);
		}
		if (BanpicGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BanpicGroupId);
		}
		if (FormationCharNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FormationCharNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPVPLobbyBattleModeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BattleTeamId != 0)
			{
				BattleTeamId = p1.BattleTeamId;
			}
			if (p1.BanpicGroupId != 0)
			{
				BanpicGroupId = p1.BanpicGroupId;
			}
			if (p1.FormationCharNum != 0)
			{
				FormationCharNum = p1.FormationCharNum;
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
				BattleTeamId = p1.ReadInt32();
				break;
			case 32u:
				BanpicGroupId = p1.ReadInt32();
				break;
			case 40u:
				FormationCharNum = p1.ReadInt32();
				break;
			}
		}
	}
}
