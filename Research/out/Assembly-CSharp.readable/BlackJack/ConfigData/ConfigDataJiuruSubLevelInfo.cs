using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJiuruSubLevelInfo : IMessage<ConfigDataJiuruSubLevelInfo>, IMessage, IEquatable<ConfigDataJiuruSubLevelInfo>, IDeepCloneable<ConfigDataJiuruSubLevelInfo>
{
	private static readonly MessageParser<ConfigDataJiuruSubLevelInfo> _parser = new MessageParser<ConfigDataJiuruSubLevelInfo>(() => new ConfigDataJiuruSubLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleSceneIdFieldNumber = 3;

	private int BattleSceneId_;

	public const int TypeFieldNumber = 4;

	private ActorSign Type_;

	public const int AffixIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_AffixIdList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> AffixIdList_ = CommonFields.DefaultInts;

	public const int RecommendHeroIdListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_RecommendHeroIdList_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> RecommendHeroIdList_ = CommonFields.DefaultInts;

	public const int TeamCapacityFieldNumber = 7;

	private int TeamCapacity_;

	public const int TeamMaxCountFieldNumber = 8;

	private int TeamMaxCount_;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 10;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJiuruSubLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJiuruSubLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public ActorSign Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AffixIdList => AffixIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RecommendHeroIdList => RecommendHeroIdList_;

	[DebuggerNonUserCode]
	public int TeamCapacity
	{
		get
		{
			return TeamCapacity_;
		}
		set
		{
			TeamCapacity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamMaxCount
	{
		get
		{
			return TeamMaxCount_;
		}
		set
		{
			TeamMaxCount_ = value;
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
	public ConfigDataJiuruSubLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuruSubLevelInfo(ConfigDataJiuruSubLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleSceneId_ = p1.BattleSceneId_;
		Type_ = p1.Type_;
		AffixIdList_ = p1.AffixIdList_.Clone();
		RecommendHeroIdList_ = p1.RecommendHeroIdList_.Clone();
		TeamCapacity_ = p1.TeamCapacity_;
		TeamMaxCount_ = p1.TeamMaxCount_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuruSubLevelInfo Clone()
	{
		return new ConfigDataJiuruSubLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataJiuruSubLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuruSubLevelInfo p1)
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
		if (Type != p1.Type)
		{
			return false;
		}
		if (!AffixIdList_.Equals(p1.AffixIdList_))
		{
			return false;
		}
		if (!RecommendHeroIdList_.Equals(p1.RecommendHeroIdList_))
		{
			return false;
		}
		if (TeamCapacity != p1.TeamCapacity)
		{
			return false;
		}
		if (TeamMaxCount != p1.TeamMaxCount)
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
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (Type != ActorSign.ActorSign_Unknow)
		{
			num ^= Type.GetHashCode();
		}
		num ^= AffixIdList_.GetHashCode();
		num ^= RecommendHeroIdList_.GetHashCode();
		if (TeamCapacity != 0)
		{
			num ^= TeamCapacity.GetHashCode();
		}
		if (TeamMaxCount != 0)
		{
			num ^= TeamMaxCount.GetHashCode();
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
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleSceneId);
		}
		if (Type != ActorSign.ActorSign_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Type);
		}
		AffixIdList_.WriteTo(p1, _repeated_AffixIdList_codec);
		RecommendHeroIdList_.WriteTo(p1, _repeated_RecommendHeroIdList_codec);
		if (TeamCapacity != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(TeamCapacity);
		}
		if (TeamMaxCount != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(TeamMaxCount);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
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
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (Type != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		num += AffixIdList_.CalculateSize(_repeated_AffixIdList_codec);
		num += RecommendHeroIdList_.CalculateSize(_repeated_RecommendHeroIdList_codec);
		if (TeamCapacity != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamCapacity);
		}
		if (TeamMaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamMaxCount);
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
	public void MergeFrom(ConfigDataJiuruSubLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (p1.Type != ActorSign.ActorSign_Unknow)
		{
			Type = p1.Type;
		}
		if (AffixIdList_ == CommonFields.DefaultInts)
		{
			AffixIdList_ = CommonFields.TempInts;
			AffixIdList_.Add(p1.AffixIdList_);
			if (AffixIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AffixIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AffixIdList_.Add(p1.AffixIdList_);
		}
		if (RecommendHeroIdList_ == CommonFields.DefaultInts)
		{
			RecommendHeroIdList_ = CommonFields.TempInts;
			RecommendHeroIdList_.Add(p1.RecommendHeroIdList_);
			if (RecommendHeroIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RecommendHeroIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RecommendHeroIdList_.Add(p1.RecommendHeroIdList_);
		}
		if (p1.TeamCapacity != 0)
		{
			TeamCapacity = p1.TeamCapacity;
		}
		if (p1.TeamMaxCount != 0)
		{
			TeamMaxCount = p1.TeamMaxCount;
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
				Type_ = (ActorSign)p1.ReadEnum();
				break;
			case 40u:
			case 42u:
				if (AffixIdList_ == CommonFields.DefaultInts)
				{
					AffixIdList_ = CommonFields.TempInts;
					AffixIdList_.AddEntriesFrom(p1, _repeated_AffixIdList_codec);
					if (AffixIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AffixIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AffixIdList_.AddEntriesFrom(p1, _repeated_AffixIdList_codec);
				}
				break;
			case 48u:
			case 50u:
				if (RecommendHeroIdList_ == CommonFields.DefaultInts)
				{
					RecommendHeroIdList_ = CommonFields.TempInts;
					RecommendHeroIdList_.AddEntriesFrom(p1, _repeated_RecommendHeroIdList_codec);
					if (RecommendHeroIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RecommendHeroIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RecommendHeroIdList_.AddEntriesFrom(p1, _repeated_RecommendHeroIdList_codec);
				}
				break;
			case 56u:
				TeamCapacity = p1.ReadInt32();
				break;
			case 64u:
				TeamMaxCount = p1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 82u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
