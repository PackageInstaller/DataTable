using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulationNormalBattleInfo : IMessage<ConfigDataGDTribulationNormalBattleInfo>, IMessage, IEquatable<ConfigDataGDTribulationNormalBattleInfo>, IDeepCloneable<ConfigDataGDTribulationNormalBattleInfo>
{
	private static readonly MessageParser<ConfigDataGDTribulationNormalBattleInfo> _parser = new MessageParser<ConfigDataGDTribulationNormalBattleInfo>(() => new ConfigDataGDTribulationNormalBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleSceneIDFieldNumber = 3;

	private int BattleSceneID_;

	public const int FirstPassDropIdFieldNumber = 4;

	private int FirstPassDropId_;

	public const int DeforeDialogueIdFieldNumber = 5;

	private int DeforeDialogueId_;

	public const int AfterDialogueIdFieldNumber = 6;

	private int AfterDialogueId_;

	public const int SceneDescStrKeyFieldNumber = 7;

	private string SceneDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulationNormalBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulationNormalBattleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BattleSceneID
	{
		get
		{
			return BattleSceneID_;
		}
		set
		{
			BattleSceneID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstPassDropId
	{
		get
		{
			return FirstPassDropId_;
		}
		set
		{
			FirstPassDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DeforeDialogueId
	{
		get
		{
			return DeforeDialogueId_;
		}
		set
		{
			DeforeDialogueId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AfterDialogueId
	{
		get
		{
			return AfterDialogueId_;
		}
		set
		{
			AfterDialogueId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SceneDescStrKey
	{
		get
		{
			return SceneDescStrKey_;
		}
		set
		{
			SceneDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SceneDesc => ConfigDataUtils._0024kGb(SceneDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationNormalBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationNormalBattleInfo(ConfigDataGDTribulationNormalBattleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleSceneID_ = _1.BattleSceneID_;
		FirstPassDropId_ = _1.FirstPassDropId_;
		DeforeDialogueId_ = _1.DeforeDialogueId_;
		AfterDialogueId_ = _1.AfterDialogueId_;
		SceneDescStrKey_ = _1.SceneDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationNormalBattleInfo Clone()
	{
		return new ConfigDataGDTribulationNormalBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGDTribulationNormalBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationNormalBattleInfo _1)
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
		if (BattleSceneID != _1.BattleSceneID)
		{
			return false;
		}
		if (FirstPassDropId != _1.FirstPassDropId)
		{
			return false;
		}
		if (DeforeDialogueId != _1.DeforeDialogueId)
		{
			return false;
		}
		if (AfterDialogueId != _1.AfterDialogueId)
		{
			return false;
		}
		if (SceneDescStrKey != _1.SceneDescStrKey)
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
		if (BattleSceneID != 0)
		{
			num ^= BattleSceneID.GetHashCode();
		}
		if (FirstPassDropId != 0)
		{
			num ^= FirstPassDropId.GetHashCode();
		}
		if (DeforeDialogueId != 0)
		{
			num ^= DeforeDialogueId.GetHashCode();
		}
		if (AfterDialogueId != 0)
		{
			num ^= AfterDialogueId.GetHashCode();
		}
		if (SceneDescStrKey.Length != 0)
		{
			num ^= SceneDescStrKey.GetHashCode();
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
		if (BattleSceneID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleSceneID);
		}
		if (FirstPassDropId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(FirstPassDropId);
		}
		if (DeforeDialogueId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DeforeDialogueId);
		}
		if (AfterDialogueId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(AfterDialogueId);
		}
		if (SceneDescStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(SceneDescStrKey);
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
		if (BattleSceneID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneID);
		}
		if (FirstPassDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstPassDropId);
		}
		if (DeforeDialogueId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DeforeDialogueId);
		}
		if (AfterDialogueId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AfterDialogueId);
		}
		if (SceneDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SceneDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGDTribulationNormalBattleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.BattleSceneID != 0)
			{
				BattleSceneID = _1.BattleSceneID;
			}
			if (_1.FirstPassDropId != 0)
			{
				FirstPassDropId = _1.FirstPassDropId;
			}
			if (_1.DeforeDialogueId != 0)
			{
				DeforeDialogueId = _1.DeforeDialogueId;
			}
			if (_1.AfterDialogueId != 0)
			{
				AfterDialogueId = _1.AfterDialogueId;
			}
			if (_1.SceneDescStrKey.Length != 0)
			{
				SceneDescStrKey = _1.SceneDescStrKey;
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
				BattleSceneID = _1.ReadInt32();
				break;
			case 32u:
				FirstPassDropId = _1.ReadInt32();
				break;
			case 40u:
				DeforeDialogueId = _1.ReadInt32();
				break;
			case 48u:
				AfterDialogueId = _1.ReadInt32();
				break;
			case 58u:
				SceneDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
