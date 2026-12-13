using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataEnclosureBufInfo : IMessage<ConfigDataEnclosureBufInfo>, IMessage, IEquatable<ConfigDataEnclosureBufInfo>, IDeepCloneable<ConfigDataEnclosureBufInfo>
{
	public static bool AllHasInit = false;

	public Dictionary<int, ConfigDataEnclosureBufLevelInfo> LevelConfigInfos = new Dictionary<int, ConfigDataEnclosureBufLevelInfo>();

	private static readonly MessageParser<ConfigDataEnclosureBufInfo> _parser = new MessageParser<ConfigDataEnclosureBufInfo>(() => new ConfigDataEnclosureBufInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PriorityFieldNumber = 3;

	private int Priority_;

	public const int ElapseTurnFieldNumber = 4;

	private int ElapseTurn_;

	public const int CharacterIDFieldNumber = 5;

	private int CharacterID_;

	public const int BuffListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_BuffList_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> BuffList_ = CommonFields.DefaultInts;

	public const int LevelInfosFieldNumber = 7;

	private static readonly FieldCodec<LevelInfo> _repeated_LevelInfos_codec = FieldCodec.ForMessage(58u, LevelInfo.Parser);

	private RepeatedField<LevelInfo> LevelInfos_ = CommonFields.DefaultLevelInfos;

	public const int BuffListWhenLeaveFieldNumber = 8;

	private static readonly FieldCodec<AddBufInfo> _repeated_BuffListWhenLeave_codec = FieldCodec.ForMessage(66u, AddBufInfo.Parser);

	private RepeatedField<AddBufInfo> BuffListWhenLeave_ = CommonFields.DefaultAddBufInfos;

	public int MaxLevel { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataEnclosureBufInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataEnclosureBufInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Priority
	{
		get
		{
			return Priority_;
		}
		set
		{
			Priority_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ElapseTurn
	{
		get
		{
			return ElapseTurn_;
		}
		set
		{
			ElapseTurn_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterID
	{
		get
		{
			return CharacterID_;
		}
		set
		{
			CharacterID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BuffList => BuffList_;

	[DebuggerNonUserCode]
	public RepeatedField<LevelInfo> LevelInfos => LevelInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<AddBufInfo> BuffListWhenLeave => BuffListWhenLeave_;

	[DebuggerNonUserCode]
	public ConfigDataEnclosureBufInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataEnclosureBufInfo(ConfigDataEnclosureBufInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Priority_ = _1.Priority_;
		ElapseTurn_ = _1.ElapseTurn_;
		CharacterID_ = _1.CharacterID_;
		BuffList_ = _1.BuffList_.Clone();
		LevelInfos_ = _1.LevelInfos_.Clone();
		BuffListWhenLeave_ = _1.BuffListWhenLeave_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataEnclosureBufInfo Clone()
	{
		return new ConfigDataEnclosureBufInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataEnclosureBufInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataEnclosureBufInfo _1)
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
		if (Priority != _1.Priority)
		{
			return false;
		}
		if (ElapseTurn != _1.ElapseTurn)
		{
			return false;
		}
		if (CharacterID != _1.CharacterID)
		{
			return false;
		}
		if (!BuffList_.Equals(_1.BuffList_))
		{
			return false;
		}
		if (!LevelInfos_.Equals(_1.LevelInfos_))
		{
			return false;
		}
		if (!BuffListWhenLeave_.Equals(_1.BuffListWhenLeave_))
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
		if (Priority != 0)
		{
			num ^= Priority.GetHashCode();
		}
		if (ElapseTurn != 0)
		{
			num ^= ElapseTurn.GetHashCode();
		}
		if (CharacterID != 0)
		{
			num ^= CharacterID.GetHashCode();
		}
		num ^= BuffList_.GetHashCode();
		num ^= LevelInfos_.GetHashCode();
		num ^= BuffListWhenLeave_.GetHashCode();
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
		if (Priority != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Priority);
		}
		if (ElapseTurn != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ElapseTurn);
		}
		if (CharacterID != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CharacterID);
		}
		BuffList_.WriteTo(_1, _repeated_BuffList_codec);
		LevelInfos_.WriteTo(_1, _repeated_LevelInfos_codec);
		BuffListWhenLeave_.WriteTo(_1, _repeated_BuffListWhenLeave_codec);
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
		if (Priority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Priority);
		}
		if (ElapseTurn != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ElapseTurn);
		}
		if (CharacterID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterID);
		}
		num += BuffList_.CalculateSize(_repeated_BuffList_codec);
		num += LevelInfos_.CalculateSize(_repeated_LevelInfos_codec);
		num += BuffListWhenLeave_.CalculateSize(_repeated_BuffListWhenLeave_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataEnclosureBufInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Priority != 0)
		{
			Priority = _1.Priority;
		}
		if (_1.ElapseTurn != 0)
		{
			ElapseTurn = _1.ElapseTurn;
		}
		if (_1.CharacterID != 0)
		{
			CharacterID = _1.CharacterID;
		}
		if (BuffList_ == CommonFields.DefaultInts)
		{
			BuffList_ = CommonFields.TempInts;
			BuffList_.Add(_1.BuffList_);
			if (BuffList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BuffList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BuffList_.Add(_1.BuffList_);
		}
		if (LevelInfos_ == CommonFields.DefaultLevelInfos)
		{
			LevelInfos_ = CommonFields.TempLevelInfos;
			LevelInfos_.Add(_1.LevelInfos_);
			if (LevelInfos_.Count != 0)
			{
				CommonFields.TempLevelInfos = new RepeatedField<LevelInfo>();
			}
			else
			{
				LevelInfos_ = CommonFields.DefaultLevelInfos;
			}
		}
		else
		{
			LevelInfos_.Add(_1.LevelInfos_);
		}
		if (BuffListWhenLeave_ == CommonFields.DefaultAddBufInfos)
		{
			BuffListWhenLeave_ = CommonFields.TempAddBufInfos;
			BuffListWhenLeave_.Add(_1.BuffListWhenLeave_);
			if (BuffListWhenLeave_.Count != 0)
			{
				CommonFields.TempAddBufInfos = new RepeatedField<AddBufInfo>();
			}
			else
			{
				BuffListWhenLeave_ = CommonFields.DefaultAddBufInfos;
			}
		}
		else
		{
			BuffListWhenLeave_.Add(_1.BuffListWhenLeave_);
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
				Priority = _1.ReadInt32();
				break;
			case 32u:
				ElapseTurn = _1.ReadInt32();
				break;
			case 40u:
				CharacterID = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (BuffList_ == CommonFields.DefaultInts)
				{
					BuffList_ = CommonFields.TempInts;
					BuffList_.AddEntriesFrom(_1, _repeated_BuffList_codec);
					if (BuffList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BuffList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BuffList_.AddEntriesFrom(_1, _repeated_BuffList_codec);
				}
				break;
			case 58u:
				if (LevelInfos_ == CommonFields.DefaultLevelInfos)
				{
					LevelInfos_ = CommonFields.TempLevelInfos;
					LevelInfos_.AddEntriesFrom(_1, _repeated_LevelInfos_codec);
					if (LevelInfos_.Count != 0)
					{
						CommonFields.TempLevelInfos = new RepeatedField<LevelInfo>();
					}
					else
					{
						LevelInfos_ = CommonFields.DefaultLevelInfos;
					}
				}
				else
				{
					LevelInfos_.AddEntriesFrom(_1, _repeated_LevelInfos_codec);
				}
				break;
			case 66u:
				if (BuffListWhenLeave_ == CommonFields.DefaultAddBufInfos)
				{
					BuffListWhenLeave_ = CommonFields.TempAddBufInfos;
					BuffListWhenLeave_.AddEntriesFrom(_1, _repeated_BuffListWhenLeave_codec);
					if (BuffListWhenLeave_.Count != 0)
					{
						CommonFields.TempAddBufInfos = new RepeatedField<AddBufInfo>();
					}
					else
					{
						BuffListWhenLeave_ = CommonFields.DefaultAddBufInfos;
					}
				}
				else
				{
					BuffListWhenLeave_.AddEntriesFrom(_1, _repeated_BuffListWhenLeave_codec);
				}
				break;
			}
		}
	}
}
