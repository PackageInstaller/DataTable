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

	public string SceneDesc => ConfigDataUtils._0024Shb(SceneDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationNormalBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationNormalBattleInfo(ConfigDataGDTribulationNormalBattleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleSceneID_ = p1.BattleSceneID_;
		FirstPassDropId_ = p1.FirstPassDropId_;
		DeforeDialogueId_ = p1.DeforeDialogueId_;
		AfterDialogueId_ = p1.AfterDialogueId_;
		SceneDescStrKey_ = p1.SceneDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationNormalBattleInfo Clone()
	{
		return new ConfigDataGDTribulationNormalBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGDTribulationNormalBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationNormalBattleInfo p1)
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
		if (BattleSceneID != p1.BattleSceneID)
		{
			return false;
		}
		if (FirstPassDropId != p1.FirstPassDropId)
		{
			return false;
		}
		if (DeforeDialogueId != p1.DeforeDialogueId)
		{
			return false;
		}
		if (AfterDialogueId != p1.AfterDialogueId)
		{
			return false;
		}
		if (SceneDescStrKey != p1.SceneDescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (BattleSceneID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleSceneID);
		}
		if (FirstPassDropId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(FirstPassDropId);
		}
		if (DeforeDialogueId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DeforeDialogueId);
		}
		if (AfterDialogueId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(AfterDialogueId);
		}
		if (SceneDescStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(SceneDescStrKey);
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
	public void MergeFrom(ConfigDataGDTribulationNormalBattleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BattleSceneID != 0)
			{
				BattleSceneID = p1.BattleSceneID;
			}
			if (p1.FirstPassDropId != 0)
			{
				FirstPassDropId = p1.FirstPassDropId;
			}
			if (p1.DeforeDialogueId != 0)
			{
				DeforeDialogueId = p1.DeforeDialogueId;
			}
			if (p1.AfterDialogueId != 0)
			{
				AfterDialogueId = p1.AfterDialogueId;
			}
			if (p1.SceneDescStrKey.Length != 0)
			{
				SceneDescStrKey = p1.SceneDescStrKey;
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
				BattleSceneID = p1.ReadInt32();
				break;
			case 32u:
				FirstPassDropId = p1.ReadInt32();
				break;
			case 40u:
				DeforeDialogueId = p1.ReadInt32();
				break;
			case 48u:
				AfterDialogueId = p1.ReadInt32();
				break;
			case 58u:
				SceneDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
