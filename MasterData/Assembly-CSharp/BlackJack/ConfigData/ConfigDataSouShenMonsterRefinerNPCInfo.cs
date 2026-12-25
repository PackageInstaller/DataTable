using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenMonsterRefinerNPCInfo : IMessage<ConfigDataSouShenMonsterRefinerNPCInfo>, IMessage, IEquatable<ConfigDataSouShenMonsterRefinerNPCInfo>, IDeepCloneable<ConfigDataSouShenMonsterRefinerNPCInfo>
{
	private static readonly MessageParser<ConfigDataSouShenMonsterRefinerNPCInfo> _parser = new MessageParser<ConfigDataSouShenMonsterRefinerNPCInfo>(() => new ConfigDataSouShenMonsterRefinerNPCInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MonsterRefinerFieldNumber = 3;

	private int MonsterRefiner_;

	public const int NPCCardGroupIdFieldNumber = 4;

	private int NPCCardGroupId_;

	public const int NpcCardActionIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_NpcCardActionIdList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> NpcCardActionIdList_ = CommonFields.DefaultInts;

	public const int ActorAiFieldNumber = 6;

	private int ActorAi_;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public const int DescriptionStrKeyFieldNumber = 8;

	private string DescriptionStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenMonsterRefinerNPCInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenMonsterRefinerNPCInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MonsterRefiner
	{
		get
		{
			return MonsterRefiner_;
		}
		set
		{
			MonsterRefiner_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NPCCardGroupId
	{
		get
		{
			return NPCCardGroupId_;
		}
		set
		{
			NPCCardGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> NpcCardActionIdList => NpcCardActionIdList_;

	[DebuggerNonUserCode]
	public int ActorAi
	{
		get
		{
			return ActorAi_;
		}
		set
		{
			ActorAi_ = value;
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
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024Shb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSouShenMonsterRefinerNPCInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenMonsterRefinerNPCInfo(ConfigDataSouShenMonsterRefinerNPCInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MonsterRefiner_ = p1.MonsterRefiner_;
		NPCCardGroupId_ = p1.NPCCardGroupId_;
		NpcCardActionIdList_ = p1.NpcCardActionIdList_.Clone();
		ActorAi_ = p1.ActorAi_;
		NameStrKey_ = p1.NameStrKey_;
		DescriptionStrKey_ = p1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenMonsterRefinerNPCInfo Clone()
	{
		return new ConfigDataSouShenMonsterRefinerNPCInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenMonsterRefinerNPCInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenMonsterRefinerNPCInfo p1)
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
		if (MonsterRefiner != p1.MonsterRefiner)
		{
			return false;
		}
		if (NPCCardGroupId != p1.NPCCardGroupId)
		{
			return false;
		}
		if (!NpcCardActionIdList_.Equals(p1.NpcCardActionIdList_))
		{
			return false;
		}
		if (ActorAi != p1.ActorAi)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescriptionStrKey != p1.DescriptionStrKey)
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
		if (MonsterRefiner != 0)
		{
			num ^= MonsterRefiner.GetHashCode();
		}
		if (NPCCardGroupId != 0)
		{
			num ^= NPCCardGroupId.GetHashCode();
		}
		num ^= NpcCardActionIdList_.GetHashCode();
		if (ActorAi != 0)
		{
			num ^= ActorAi.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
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
		if (MonsterRefiner != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MonsterRefiner);
		}
		if (NPCCardGroupId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(NPCCardGroupId);
		}
		NpcCardActionIdList_.WriteTo(p1, _repeated_NpcCardActionIdList_codec);
		if (ActorAi != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ActorAi);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(DescriptionStrKey);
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
		if (MonsterRefiner != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterRefiner);
		}
		if (NPCCardGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NPCCardGroupId);
		}
		num += NpcCardActionIdList_.CalculateSize(_repeated_NpcCardActionIdList_codec);
		if (ActorAi != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorAi);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenMonsterRefinerNPCInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.MonsterRefiner != 0)
		{
			MonsterRefiner = p1.MonsterRefiner;
		}
		if (p1.NPCCardGroupId != 0)
		{
			NPCCardGroupId = p1.NPCCardGroupId;
		}
		if (NpcCardActionIdList_ == CommonFields.DefaultInts)
		{
			NpcCardActionIdList_ = CommonFields.TempInts;
			NpcCardActionIdList_.Add(p1.NpcCardActionIdList_);
			if (NpcCardActionIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				NpcCardActionIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			NpcCardActionIdList_.Add(p1.NpcCardActionIdList_);
		}
		if (p1.ActorAi != 0)
		{
			ActorAi = p1.ActorAi;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = p1.DescriptionStrKey;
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
				MonsterRefiner = p1.ReadInt32();
				break;
			case 32u:
				NPCCardGroupId = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (NpcCardActionIdList_ == CommonFields.DefaultInts)
				{
					NpcCardActionIdList_ = CommonFields.TempInts;
					NpcCardActionIdList_.AddEntriesFrom(p1, _repeated_NpcCardActionIdList_codec);
					if (NpcCardActionIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						NpcCardActionIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					NpcCardActionIdList_.AddEntriesFrom(p1, _repeated_NpcCardActionIdList_codec);
				}
				break;
			case 48u:
				ActorAi = p1.ReadInt32();
				break;
			case 58u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				DescriptionStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
