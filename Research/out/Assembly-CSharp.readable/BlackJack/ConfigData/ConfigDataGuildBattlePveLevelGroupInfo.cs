using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildBattlePveLevelGroupInfo : IMessage<ConfigDataGuildBattlePveLevelGroupInfo>, IMessage, IEquatable<ConfigDataGuildBattlePveLevelGroupInfo>, IDeepCloneable<ConfigDataGuildBattlePveLevelGroupInfo>
{
	private static readonly MessageParser<ConfigDataGuildBattlePveLevelGroupInfo> _parser = new MessageParser<ConfigDataGuildBattlePveLevelGroupInfo>(() => new ConfigDataGuildBattlePveLevelGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LibraryIDFieldNumber = 3;

	private int LibraryID_;

	public const int LevelListFieldNumber = 4;

	private static readonly FieldCodec<Level2ID> _repeated_LevelList_codec = FieldCodec.ForMessage(34u, Level2ID.Parser);

	private RepeatedField<Level2ID> LevelList_ = CommonFields.DefaultLevel2IDs;

	public const int PveHeroRandomListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_PveHeroRandomList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> PveHeroRandomList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildBattlePveLevelGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildBattlePveLevelGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int LibraryID
	{
		get
		{
			return LibraryID_;
		}
		set
		{
			LibraryID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<Level2ID> LevelList => LevelList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PveHeroRandomList => PveHeroRandomList_;

	[DebuggerNonUserCode]
	public ConfigDataGuildBattlePveLevelGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattlePveLevelGroupInfo(ConfigDataGuildBattlePveLevelGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LibraryID_ = p1.LibraryID_;
		LevelList_ = p1.LevelList_.Clone();
		PveHeroRandomList_ = p1.PveHeroRandomList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattlePveLevelGroupInfo Clone()
	{
		return new ConfigDataGuildBattlePveLevelGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildBattlePveLevelGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildBattlePveLevelGroupInfo p1)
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
		if (LibraryID != p1.LibraryID)
		{
			return false;
		}
		if (!LevelList_.Equals(p1.LevelList_))
		{
			return false;
		}
		if (!PveHeroRandomList_.Equals(p1.PveHeroRandomList_))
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
		if (LibraryID != 0)
		{
			num ^= LibraryID.GetHashCode();
		}
		num ^= LevelList_.GetHashCode();
		num ^= PveHeroRandomList_.GetHashCode();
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
		if (LibraryID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LibraryID);
		}
		LevelList_.WriteTo(p1, _repeated_LevelList_codec);
		PveHeroRandomList_.WriteTo(p1, _repeated_PveHeroRandomList_codec);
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
		if (LibraryID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LibraryID);
		}
		num += LevelList_.CalculateSize(_repeated_LevelList_codec);
		num += PveHeroRandomList_.CalculateSize(_repeated_PveHeroRandomList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildBattlePveLevelGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.LibraryID != 0)
		{
			LibraryID = p1.LibraryID;
		}
		if (LevelList_ == CommonFields.DefaultLevel2IDs)
		{
			LevelList_ = CommonFields.TempLevel2IDs;
			LevelList_.Add(p1.LevelList_);
			if (LevelList_.Count != 0)
			{
				CommonFields.TempLevel2IDs = new RepeatedField<Level2ID>();
			}
			else
			{
				LevelList_ = CommonFields.DefaultLevel2IDs;
			}
		}
		else
		{
			LevelList_.Add(p1.LevelList_);
		}
		if (PveHeroRandomList_ == CommonFields.DefaultInts)
		{
			PveHeroRandomList_ = CommonFields.TempInts;
			PveHeroRandomList_.Add(p1.PveHeroRandomList_);
			if (PveHeroRandomList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PveHeroRandomList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PveHeroRandomList_.Add(p1.PveHeroRandomList_);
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
				LibraryID = p1.ReadInt32();
				break;
			case 34u:
				if (LevelList_ == CommonFields.DefaultLevel2IDs)
				{
					LevelList_ = CommonFields.TempLevel2IDs;
					LevelList_.AddEntriesFrom(p1, _repeated_LevelList_codec);
					if (LevelList_.Count != 0)
					{
						CommonFields.TempLevel2IDs = new RepeatedField<Level2ID>();
					}
					else
					{
						LevelList_ = CommonFields.DefaultLevel2IDs;
					}
				}
				else
				{
					LevelList_.AddEntriesFrom(p1, _repeated_LevelList_codec);
				}
				break;
			case 40u:
			case 42u:
				if (PveHeroRandomList_ == CommonFields.DefaultInts)
				{
					PveHeroRandomList_ = CommonFields.TempInts;
					PveHeroRandomList_.AddEntriesFrom(p1, _repeated_PveHeroRandomList_codec);
					if (PveHeroRandomList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PveHeroRandomList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PveHeroRandomList_.AddEntriesFrom(p1, _repeated_PveHeroRandomList_codec);
				}
				break;
			}
		}
	}
}
