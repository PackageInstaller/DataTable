using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCTriditionalStyleLevelInfo : IMessage<ConfigDataCTriditionalStyleLevelInfo>, IMessage, IEquatable<ConfigDataCTriditionalStyleLevelInfo>, IDeepCloneable<ConfigDataCTriditionalStyleLevelInfo>
{
	private static readonly MessageParser<ConfigDataCTriditionalStyleLevelInfo> _parser = new MessageParser<ConfigDataCTriditionalStyleLevelInfo>(() => new ConfigDataCTriditionalStyleLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelTypeFieldNumber = 3;

	private CTriditionalStyleLevelType LevelType_;

	public const int PreLevelIdFieldNumber = 4;

	private int PreLevelId_;

	public const int BattleSceneIdFieldNumber = 5;

	private int BattleSceneId_;

	public const int FirstPassDropIdFieldNumber = 6;

	private int FirstPassDropId_;

	public const int WinMinScoreFieldNumber = 7;

	private int WinMinScore_;

	public const int BufGroupListFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_BufGroupList_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> BufGroupList_ = CommonFields.DefaultInts;

	public const int LevelNameStrKeyFieldNumber = 9;

	private string LevelNameStrKey_ = "";

	public ConfigDataCTriditionalStyleExtLevelInfo ExtInfo { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCTriditionalStyleLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCTriditionalStyleLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public CTriditionalStyleLevelType LevelType
	{
		get
		{
			return LevelType_;
		}
		set
		{
			LevelType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PreLevelId
	{
		get
		{
			return PreLevelId_;
		}
		set
		{
			PreLevelId_ = value;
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
	public int WinMinScore
	{
		get
		{
			return WinMinScore_;
		}
		set
		{
			WinMinScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BufGroupList => BufGroupList_;

	[DebuggerNonUserCode]
	public string LevelNameStrKey
	{
		get
		{
			return LevelNameStrKey_;
		}
		set
		{
			LevelNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string LevelName => ConfigDataUtils._0024Shb(LevelNameStrKey);

	public IList<int> GetInitSecretItemBufs()
	{
		if (ExtInfo == null)
		{
			return new List<int>();
		}
		return ExtInfo.InitSecretItems;
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleLevelInfo(ConfigDataCTriditionalStyleLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LevelType_ = p1.LevelType_;
		PreLevelId_ = p1.PreLevelId_;
		BattleSceneId_ = p1.BattleSceneId_;
		FirstPassDropId_ = p1.FirstPassDropId_;
		WinMinScore_ = p1.WinMinScore_;
		BufGroupList_ = p1.BufGroupList_.Clone();
		LevelNameStrKey_ = p1.LevelNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleLevelInfo Clone()
	{
		return new ConfigDataCTriditionalStyleLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCTriditionalStyleLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCTriditionalStyleLevelInfo p1)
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
		if (LevelType != p1.LevelType)
		{
			return false;
		}
		if (PreLevelId != p1.PreLevelId)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (FirstPassDropId != p1.FirstPassDropId)
		{
			return false;
		}
		if (WinMinScore != p1.WinMinScore)
		{
			return false;
		}
		if (!BufGroupList_.Equals(p1.BufGroupList_))
		{
			return false;
		}
		if (LevelNameStrKey != p1.LevelNameStrKey)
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
		if (LevelType != CTriditionalStyleLevelType.CTriditionalStyleLevelType_Unknow)
		{
			num ^= LevelType.GetHashCode();
		}
		if (PreLevelId != 0)
		{
			num ^= PreLevelId.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (FirstPassDropId != 0)
		{
			num ^= FirstPassDropId.GetHashCode();
		}
		if (WinMinScore != 0)
		{
			num ^= WinMinScore.GetHashCode();
		}
		num ^= BufGroupList_.GetHashCode();
		if (LevelNameStrKey.Length != 0)
		{
			num ^= LevelNameStrKey.GetHashCode();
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
		if (LevelType != CTriditionalStyleLevelType.CTriditionalStyleLevelType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)LevelType);
		}
		if (PreLevelId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(PreLevelId);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BattleSceneId);
		}
		if (FirstPassDropId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(FirstPassDropId);
		}
		if (WinMinScore != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(WinMinScore);
		}
		BufGroupList_.WriteTo(p1, _repeated_BufGroupList_codec);
		if (LevelNameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(LevelNameStrKey);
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
		if (LevelType != CTriditionalStyleLevelType.CTriditionalStyleLevelType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LevelType);
		}
		if (PreLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreLevelId);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (FirstPassDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstPassDropId);
		}
		if (WinMinScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinMinScore);
		}
		num += BufGroupList_.CalculateSize(_repeated_BufGroupList_codec);
		if (LevelNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LevelNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCTriditionalStyleLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.LevelType != CTriditionalStyleLevelType.CTriditionalStyleLevelType_Unknow)
		{
			LevelType = p1.LevelType;
		}
		if (p1.PreLevelId != 0)
		{
			PreLevelId = p1.PreLevelId;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (p1.FirstPassDropId != 0)
		{
			FirstPassDropId = p1.FirstPassDropId;
		}
		if (p1.WinMinScore != 0)
		{
			WinMinScore = p1.WinMinScore;
		}
		if (BufGroupList_ == CommonFields.DefaultInts)
		{
			BufGroupList_ = CommonFields.TempInts;
			BufGroupList_.Add(p1.BufGroupList_);
			if (BufGroupList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BufGroupList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BufGroupList_.Add(p1.BufGroupList_);
		}
		if (p1.LevelNameStrKey.Length != 0)
		{
			LevelNameStrKey = p1.LevelNameStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				LevelType_ = (CTriditionalStyleLevelType)p1.ReadEnum();
				break;
			case 32u:
				PreLevelId = p1.ReadInt32();
				break;
			case 40u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 48u:
				FirstPassDropId = p1.ReadInt32();
				break;
			case 56u:
				WinMinScore = p1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (BufGroupList_ == CommonFields.DefaultInts)
				{
					BufGroupList_ = CommonFields.TempInts;
					BufGroupList_.AddEntriesFrom(p1, _repeated_BufGroupList_codec);
					if (BufGroupList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BufGroupList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BufGroupList_.AddEntriesFrom(p1, _repeated_BufGroupList_codec);
				}
				break;
			case 74u:
				LevelNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
