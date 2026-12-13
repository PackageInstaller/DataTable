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
	public ConfigDataPVPLobbyBattleModeInfo(ConfigDataPVPLobbyBattleModeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleTeamId_ = _1.BattleTeamId_;
		BanpicGroupId_ = _1.BanpicGroupId_;
		FormationCharNum_ = _1.FormationCharNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPVPLobbyBattleModeInfo Clone()
	{
		return new ConfigDataPVPLobbyBattleModeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPVPLobbyBattleModeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPVPLobbyBattleModeInfo _1)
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
		if (BattleTeamId != _1.BattleTeamId)
		{
			return false;
		}
		if (BanpicGroupId != _1.BanpicGroupId)
		{
			return false;
		}
		if (FormationCharNum != _1.FormationCharNum)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (BattleTeamId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleTeamId);
		}
		if (BanpicGroupId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BanpicGroupId);
		}
		if (FormationCharNum != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(FormationCharNum);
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
	public void MergeFrom(ConfigDataPVPLobbyBattleModeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.BattleTeamId != 0)
			{
				BattleTeamId = _1.BattleTeamId;
			}
			if (_1.BanpicGroupId != 0)
			{
				BanpicGroupId = _1.BanpicGroupId;
			}
			if (_1.FormationCharNum != 0)
			{
				FormationCharNum = _1.FormationCharNum;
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
				BattleTeamId = _1.ReadInt32();
				break;
			case 32u:
				BanpicGroupId = _1.ReadInt32();
				break;
			case 40u:
				FormationCharNum = _1.ReadInt32();
				break;
			}
		}
	}
}
