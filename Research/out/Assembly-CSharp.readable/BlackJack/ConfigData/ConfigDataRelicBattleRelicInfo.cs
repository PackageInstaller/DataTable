using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRelicBattleRelicInfo : IMessage<ConfigDataRelicBattleRelicInfo>, IMessage, IEquatable<ConfigDataRelicBattleRelicInfo>, IDeepCloneable<ConfigDataRelicBattleRelicInfo>
{
	private static readonly MessageParser<ConfigDataRelicBattleRelicInfo> _parser = new MessageParser<ConfigDataRelicBattleRelicInfo>(() => new ConfigDataRelicBattleRelicInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RefBufIdFieldNumber = 3;

	private int RefBufId_;

	public const int ResPathFieldNumber = 4;

	private string ResPath_ = "";

	public const int ShowSkillIdFieldNumber = 5;

	private int ShowSkillId_;

	public const int ShowBuffListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_ShowBuffList_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> ShowBuffList_ = CommonFields.DefaultInts;

	public const int ShowBattleAssistListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_ShowBattleAssistList_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> ShowBattleAssistList_ = CommonFields.DefaultInts;

	public const int prefabPathFieldNumber = 8;

	private string prefabPath_ = "";

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRelicBattleRelicInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRelicBattleRelicInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int RefBufId
	{
		get
		{
			return RefBufId_;
		}
		set
		{
			RefBufId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ResPath
	{
		get
		{
			return ResPath_;
		}
		set
		{
			ResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ShowSkillId
	{
		get
		{
			return ShowSkillId_;
		}
		set
		{
			ShowSkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ShowBuffList => ShowBuffList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ShowBattleAssistList => ShowBattleAssistList_;

	[DebuggerNonUserCode]
	public string prefabPath
	{
		get
		{
			return prefabPath_;
		}
		set
		{
			prefabPath_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public ConfigDataRelicBattleRelicInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRelicBattleRelicInfo(ConfigDataRelicBattleRelicInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RefBufId_ = p1.RefBufId_;
		ResPath_ = p1.ResPath_;
		ShowSkillId_ = p1.ShowSkillId_;
		ShowBuffList_ = p1.ShowBuffList_.Clone();
		ShowBattleAssistList_ = p1.ShowBattleAssistList_.Clone();
		prefabPath_ = p1.prefabPath_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRelicBattleRelicInfo Clone()
	{
		return new ConfigDataRelicBattleRelicInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRelicBattleRelicInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRelicBattleRelicInfo p1)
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
		if (RefBufId != p1.RefBufId)
		{
			return false;
		}
		if (ResPath != p1.ResPath)
		{
			return false;
		}
		if (ShowSkillId != p1.ShowSkillId)
		{
			return false;
		}
		if (!ShowBuffList_.Equals(p1.ShowBuffList_))
		{
			return false;
		}
		if (!ShowBattleAssistList_.Equals(p1.ShowBattleAssistList_))
		{
			return false;
		}
		if (prefabPath != p1.prefabPath)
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
		if (RefBufId != 0)
		{
			num ^= RefBufId.GetHashCode();
		}
		if (ResPath.Length != 0)
		{
			num ^= ResPath.GetHashCode();
		}
		if (ShowSkillId != 0)
		{
			num ^= ShowSkillId.GetHashCode();
		}
		num ^= ShowBuffList_.GetHashCode();
		num ^= ShowBattleAssistList_.GetHashCode();
		if (prefabPath.Length != 0)
		{
			num ^= prefabPath.GetHashCode();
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
		if (RefBufId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RefBufId);
		}
		if (ResPath.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(ResPath);
		}
		if (ShowSkillId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ShowSkillId);
		}
		ShowBuffList_.WriteTo(p1, _repeated_ShowBuffList_codec);
		ShowBattleAssistList_.WriteTo(p1, _repeated_ShowBattleAssistList_codec);
		if (prefabPath.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(prefabPath);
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
		if (RefBufId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefBufId);
		}
		if (ResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ResPath);
		}
		if (ShowSkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowSkillId);
		}
		num += ShowBuffList_.CalculateSize(_repeated_ShowBuffList_codec);
		num += ShowBattleAssistList_.CalculateSize(_repeated_ShowBattleAssistList_codec);
		if (prefabPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(prefabPath);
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
	public void MergeFrom(ConfigDataRelicBattleRelicInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.RefBufId != 0)
		{
			RefBufId = p1.RefBufId;
		}
		if (p1.ResPath.Length != 0)
		{
			ResPath = p1.ResPath;
		}
		if (p1.ShowSkillId != 0)
		{
			ShowSkillId = p1.ShowSkillId;
		}
		if (ShowBuffList_ == CommonFields.DefaultInts)
		{
			ShowBuffList_ = CommonFields.TempInts;
			ShowBuffList_.Add(p1.ShowBuffList_);
			if (ShowBuffList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ShowBuffList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ShowBuffList_.Add(p1.ShowBuffList_);
		}
		if (ShowBattleAssistList_ == CommonFields.DefaultInts)
		{
			ShowBattleAssistList_ = CommonFields.TempInts;
			ShowBattleAssistList_.Add(p1.ShowBattleAssistList_);
			if (ShowBattleAssistList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ShowBattleAssistList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ShowBattleAssistList_.Add(p1.ShowBattleAssistList_);
		}
		if (p1.prefabPath.Length != 0)
		{
			prefabPath = p1.prefabPath;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				RefBufId = p1.ReadInt32();
				break;
			case 34u:
				ResPath = string.Intern(p1.ReadString());
				break;
			case 40u:
				ShowSkillId = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (ShowBuffList_ == CommonFields.DefaultInts)
				{
					ShowBuffList_ = CommonFields.TempInts;
					ShowBuffList_.AddEntriesFrom(p1, _repeated_ShowBuffList_codec);
					if (ShowBuffList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ShowBuffList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ShowBuffList_.AddEntriesFrom(p1, _repeated_ShowBuffList_codec);
				}
				break;
			case 56u:
			case 58u:
				if (ShowBattleAssistList_ == CommonFields.DefaultInts)
				{
					ShowBattleAssistList_ = CommonFields.TempInts;
					ShowBattleAssistList_.AddEntriesFrom(p1, _repeated_ShowBattleAssistList_codec);
					if (ShowBattleAssistList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ShowBattleAssistList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ShowBattleAssistList_.AddEntriesFrom(p1, _repeated_ShowBattleAssistList_codec);
				}
				break;
			case 66u:
				prefabPath = string.Intern(p1.ReadString());
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
