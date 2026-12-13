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
	public ConfigDataGuildBattlePveLevelGroupInfo(ConfigDataGuildBattlePveLevelGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LibraryID_ = _1.LibraryID_;
		LevelList_ = _1.LevelList_.Clone();
		PveHeroRandomList_ = _1.PveHeroRandomList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattlePveLevelGroupInfo Clone()
	{
		return new ConfigDataGuildBattlePveLevelGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGuildBattlePveLevelGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildBattlePveLevelGroupInfo _1)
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
		if (LibraryID != _1.LibraryID)
		{
			return false;
		}
		if (!LevelList_.Equals(_1.LevelList_))
		{
			return false;
		}
		if (!PveHeroRandomList_.Equals(_1.PveHeroRandomList_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (LibraryID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LibraryID);
		}
		LevelList_.WriteTo(_1, _repeated_LevelList_codec);
		PveHeroRandomList_.WriteTo(_1, _repeated_PveHeroRandomList_codec);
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
	public void MergeFrom(ConfigDataGuildBattlePveLevelGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.LibraryID != 0)
		{
			LibraryID = _1.LibraryID;
		}
		if (LevelList_ == CommonFields.DefaultLevel2IDs)
		{
			LevelList_ = CommonFields.TempLevel2IDs;
			LevelList_.Add(_1.LevelList_);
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
			LevelList_.Add(_1.LevelList_);
		}
		if (PveHeroRandomList_ == CommonFields.DefaultInts)
		{
			PveHeroRandomList_ = CommonFields.TempInts;
			PveHeroRandomList_.Add(_1.PveHeroRandomList_);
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
			PveHeroRandomList_.Add(_1.PveHeroRandomList_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				LibraryID = _1.ReadInt32();
				break;
			case 34u:
				if (LevelList_ == CommonFields.DefaultLevel2IDs)
				{
					LevelList_ = CommonFields.TempLevel2IDs;
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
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
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
				}
				break;
			case 40u:
			case 42u:
				if (PveHeroRandomList_ == CommonFields.DefaultInts)
				{
					PveHeroRandomList_ = CommonFields.TempInts;
					PveHeroRandomList_.AddEntriesFrom(_1, _repeated_PveHeroRandomList_codec);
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
					PveHeroRandomList_.AddEntriesFrom(_1, _repeated_PveHeroRandomList_codec);
				}
				break;
			}
		}
	}
}
