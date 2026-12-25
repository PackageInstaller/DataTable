using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulation3DSceneItemInfo : IMessage<ConfigDataGDTribulation3DSceneItemInfo>, IMessage, IEquatable<ConfigDataGDTribulation3DSceneItemInfo>, IDeepCloneable<ConfigDataGDTribulation3DSceneItemInfo>
{
	private static readonly MessageParser<ConfigDataGDTribulation3DSceneItemInfo> _parser = new MessageParser<ConfigDataGDTribulation3DSceneItemInfo>(() => new ConfigDataGDTribulation3DSceneItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RootNameFieldNumber = 3;

	private string RootName_ = "";

	public const int LevelIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_LevelIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> LevelIds_ = CommonFields.DefaultInts;

	public const int GroupIdFieldNumber = 5;

	private int GroupId_;

	public const int UnlockCondFieldNumber = 6;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockCond_codec = FieldCodec.ForMessage(50u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockCond_ = CommonFields.DefaultConditionInfos;

	public const int CompleteCondFieldNumber = 7;

	private static readonly FieldCodec<ConditionInfo> _repeated_CompleteCond_codec = FieldCodec.ForMessage(58u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> CompleteCond_ = CommonFields.DefaultConditionInfos;

	public const int NextLevelCompeletCondFieldNumber = 8;

	private static readonly FieldCodec<ConditionInfo> _repeated_NextLevelCompeletCond_codec = FieldCodec.ForMessage(66u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> NextLevelCompeletCond_ = CommonFields.DefaultConditionInfos;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public const int Desc1StrKeyFieldNumber = 10;

	private string Desc1StrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulation3DSceneItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulation3DSceneItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string RootName
	{
		get
		{
			return RootName_;
		}
		set
		{
			RootName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LevelIds => LevelIds_;

	[DebuggerNonUserCode]
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockCond => UnlockCond_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> CompleteCond => CompleteCond_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> NextLevelCompeletCond => NextLevelCompeletCond_;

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
	public string Desc1StrKey
	{
		get
		{
			return Desc1StrKey_;
		}
		set
		{
			Desc1StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc1 => ConfigDataUtils._0024Shb(Desc1StrKey);

	[DebuggerNonUserCode]
	public ConfigDataGDTribulation3DSceneItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulation3DSceneItemInfo(ConfigDataGDTribulation3DSceneItemInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RootName_ = p1.RootName_;
		LevelIds_ = p1.LevelIds_.Clone();
		GroupId_ = p1.GroupId_;
		UnlockCond_ = p1.UnlockCond_.Clone();
		CompleteCond_ = p1.CompleteCond_.Clone();
		NextLevelCompeletCond_ = p1.NextLevelCompeletCond_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		Desc1StrKey_ = p1.Desc1StrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulation3DSceneItemInfo Clone()
	{
		return new ConfigDataGDTribulation3DSceneItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGDTribulation3DSceneItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulation3DSceneItemInfo p1)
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
		if (RootName != p1.RootName)
		{
			return false;
		}
		if (!LevelIds_.Equals(p1.LevelIds_))
		{
			return false;
		}
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (!UnlockCond_.Equals(p1.UnlockCond_))
		{
			return false;
		}
		if (!CompleteCond_.Equals(p1.CompleteCond_))
		{
			return false;
		}
		if (!NextLevelCompeletCond_.Equals(p1.NextLevelCompeletCond_))
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (Desc1StrKey != p1.Desc1StrKey)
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
		if (RootName.Length != 0)
		{
			num ^= RootName.GetHashCode();
		}
		num ^= LevelIds_.GetHashCode();
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		num ^= UnlockCond_.GetHashCode();
		num ^= CompleteCond_.GetHashCode();
		num ^= NextLevelCompeletCond_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (Desc1StrKey.Length != 0)
		{
			num ^= Desc1StrKey.GetHashCode();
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
		if (RootName.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(RootName);
		}
		LevelIds_.WriteTo(p1, _repeated_LevelIds_codec);
		if (GroupId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(GroupId);
		}
		UnlockCond_.WriteTo(p1, _repeated_UnlockCond_codec);
		CompleteCond_.WriteTo(p1, _repeated_CompleteCond_codec);
		NextLevelCompeletCond_.WriteTo(p1, _repeated_NextLevelCompeletCond_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(NameStrKey);
		}
		if (Desc1StrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(Desc1StrKey);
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
		if (RootName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RootName);
		}
		num += LevelIds_.CalculateSize(_repeated_LevelIds_codec);
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		num += UnlockCond_.CalculateSize(_repeated_UnlockCond_codec);
		num += CompleteCond_.CalculateSize(_repeated_CompleteCond_codec);
		num += NextLevelCompeletCond_.CalculateSize(_repeated_NextLevelCompeletCond_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (Desc1StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc1StrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGDTribulation3DSceneItemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.RootName.Length != 0)
		{
			RootName = p1.RootName;
		}
		if (LevelIds_ == CommonFields.DefaultInts)
		{
			LevelIds_ = CommonFields.TempInts;
			LevelIds_.Add(p1.LevelIds_);
			if (LevelIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelIds_.Add(p1.LevelIds_);
		}
		if (p1.GroupId != 0)
		{
			GroupId = p1.GroupId;
		}
		if (UnlockCond_ == CommonFields.DefaultConditionInfos)
		{
			UnlockCond_ = CommonFields.TempConditionInfos;
			UnlockCond_.Add(p1.UnlockCond_);
			if (UnlockCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockCond_.Add(p1.UnlockCond_);
		}
		if (CompleteCond_ == CommonFields.DefaultConditionInfos)
		{
			CompleteCond_ = CommonFields.TempConditionInfos;
			CompleteCond_.Add(p1.CompleteCond_);
			if (CompleteCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				CompleteCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			CompleteCond_.Add(p1.CompleteCond_);
		}
		if (NextLevelCompeletCond_ == CommonFields.DefaultConditionInfos)
		{
			NextLevelCompeletCond_ = CommonFields.TempConditionInfos;
			NextLevelCompeletCond_.Add(p1.NextLevelCompeletCond_);
			if (NextLevelCompeletCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				NextLevelCompeletCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			NextLevelCompeletCond_.Add(p1.NextLevelCompeletCond_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.Desc1StrKey.Length != 0)
		{
			Desc1StrKey = p1.Desc1StrKey;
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
			case 26u:
				RootName = string.Intern(p1.ReadString());
				break;
			case 32u:
			case 34u:
				if (LevelIds_ == CommonFields.DefaultInts)
				{
					LevelIds_ = CommonFields.TempInts;
					LevelIds_.AddEntriesFrom(p1, _repeated_LevelIds_codec);
					if (LevelIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelIds_.AddEntriesFrom(p1, _repeated_LevelIds_codec);
				}
				break;
			case 40u:
				GroupId = p1.ReadInt32();
				break;
			case 50u:
				if (UnlockCond_ == CommonFields.DefaultConditionInfos)
				{
					UnlockCond_ = CommonFields.TempConditionInfos;
					UnlockCond_.AddEntriesFrom(p1, _repeated_UnlockCond_codec);
					if (UnlockCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockCond_.AddEntriesFrom(p1, _repeated_UnlockCond_codec);
				}
				break;
			case 58u:
				if (CompleteCond_ == CommonFields.DefaultConditionInfos)
				{
					CompleteCond_ = CommonFields.TempConditionInfos;
					CompleteCond_.AddEntriesFrom(p1, _repeated_CompleteCond_codec);
					if (CompleteCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						CompleteCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					CompleteCond_.AddEntriesFrom(p1, _repeated_CompleteCond_codec);
				}
				break;
			case 66u:
				if (NextLevelCompeletCond_ == CommonFields.DefaultConditionInfos)
				{
					NextLevelCompeletCond_ = CommonFields.TempConditionInfos;
					NextLevelCompeletCond_.AddEntriesFrom(p1, _repeated_NextLevelCompeletCond_codec);
					if (NextLevelCompeletCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						NextLevelCompeletCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					NextLevelCompeletCond_.AddEntriesFrom(p1, _repeated_NextLevelCompeletCond_codec);
				}
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 82u:
				Desc1StrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
