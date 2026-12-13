using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataYunShanEntryInfo : IMessage<ConfigDataYunShanEntryInfo>, IMessage, IEquatable<ConfigDataYunShanEntryInfo>, IDeepCloneable<ConfigDataYunShanEntryInfo>
{
	private static readonly MessageParser<ConfigDataYunShanEntryInfo> _parser = new MessageParser<ConfigDataYunShanEntryInfo>(() => new ConfigDataYunShanEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int InitActorsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_InitActors_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> InitActors_ = CommonFields.DefaultInts;

	public const int UnlockGuardEventIdFieldNumber = 4;

	private int UnlockGuardEventId_;

	public const int UnlockRefineDemonEventIdFieldNumber = 5;

	private int UnlockRefineDemonEventId_;

	public const int CutInVideoIDFieldNumber = 6;

	private int CutInVideoID_;

	public const int SpBackgroundMusicFieldNumber = 7;

	private string SpBackgroundMusic_ = "";

	public const int SpBGUnlockEventIdFieldNumber = 8;

	private int SpBGUnlockEventId_;

	public const int FirstEventIdFieldNumber = 9;

	private int FirstEventId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataYunShanEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataYunShanEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> InitActors => InitActors_;

	[DebuggerNonUserCode]
	public int UnlockGuardEventId
	{
		get
		{
			return UnlockGuardEventId_;
		}
		set
		{
			UnlockGuardEventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockRefineDemonEventId
	{
		get
		{
			return UnlockRefineDemonEventId_;
		}
		set
		{
			UnlockRefineDemonEventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CutInVideoID
	{
		get
		{
			return CutInVideoID_;
		}
		set
		{
			CutInVideoID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SpBackgroundMusic
	{
		get
		{
			return SpBackgroundMusic_;
		}
		set
		{
			SpBackgroundMusic_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int SpBGUnlockEventId
	{
		get
		{
			return SpBGUnlockEventId_;
		}
		set
		{
			SpBGUnlockEventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstEventId
	{
		get
		{
			return FirstEventId_;
		}
		set
		{
			FirstEventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanEntryInfo(ConfigDataYunShanEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		InitActors_ = _1.InitActors_.Clone();
		UnlockGuardEventId_ = _1.UnlockGuardEventId_;
		UnlockRefineDemonEventId_ = _1.UnlockRefineDemonEventId_;
		CutInVideoID_ = _1.CutInVideoID_;
		SpBackgroundMusic_ = _1.SpBackgroundMusic_;
		SpBGUnlockEventId_ = _1.SpBGUnlockEventId_;
		FirstEventId_ = _1.FirstEventId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanEntryInfo Clone()
	{
		return new ConfigDataYunShanEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataYunShanEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataYunShanEntryInfo _1)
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
		if (!InitActors_.Equals(_1.InitActors_))
		{
			return false;
		}
		if (UnlockGuardEventId != _1.UnlockGuardEventId)
		{
			return false;
		}
		if (UnlockRefineDemonEventId != _1.UnlockRefineDemonEventId)
		{
			return false;
		}
		if (CutInVideoID != _1.CutInVideoID)
		{
			return false;
		}
		if (SpBackgroundMusic != _1.SpBackgroundMusic)
		{
			return false;
		}
		if (SpBGUnlockEventId != _1.SpBGUnlockEventId)
		{
			return false;
		}
		if (FirstEventId != _1.FirstEventId)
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
		num ^= InitActors_.GetHashCode();
		if (UnlockGuardEventId != 0)
		{
			num ^= UnlockGuardEventId.GetHashCode();
		}
		if (UnlockRefineDemonEventId != 0)
		{
			num ^= UnlockRefineDemonEventId.GetHashCode();
		}
		if (CutInVideoID != 0)
		{
			num ^= CutInVideoID.GetHashCode();
		}
		if (SpBackgroundMusic.Length != 0)
		{
			num ^= SpBackgroundMusic.GetHashCode();
		}
		if (SpBGUnlockEventId != 0)
		{
			num ^= SpBGUnlockEventId.GetHashCode();
		}
		if (FirstEventId != 0)
		{
			num ^= FirstEventId.GetHashCode();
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
		InitActors_.WriteTo(_1, _repeated_InitActors_codec);
		if (UnlockGuardEventId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(UnlockGuardEventId);
		}
		if (UnlockRefineDemonEventId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(UnlockRefineDemonEventId);
		}
		if (CutInVideoID != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CutInVideoID);
		}
		if (SpBackgroundMusic.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(SpBackgroundMusic);
		}
		if (SpBGUnlockEventId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SpBGUnlockEventId);
		}
		if (FirstEventId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(FirstEventId);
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
		num += InitActors_.CalculateSize(_repeated_InitActors_codec);
		if (UnlockGuardEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockGuardEventId);
		}
		if (UnlockRefineDemonEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockRefineDemonEventId);
		}
		if (CutInVideoID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CutInVideoID);
		}
		if (SpBackgroundMusic.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SpBackgroundMusic);
		}
		if (SpBGUnlockEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpBGUnlockEventId);
		}
		if (FirstEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstEventId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataYunShanEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (InitActors_ == CommonFields.DefaultInts)
		{
			InitActors_ = CommonFields.TempInts;
			InitActors_.Add(_1.InitActors_);
			if (InitActors_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InitActors_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InitActors_.Add(_1.InitActors_);
		}
		if (_1.UnlockGuardEventId != 0)
		{
			UnlockGuardEventId = _1.UnlockGuardEventId;
		}
		if (_1.UnlockRefineDemonEventId != 0)
		{
			UnlockRefineDemonEventId = _1.UnlockRefineDemonEventId;
		}
		if (_1.CutInVideoID != 0)
		{
			CutInVideoID = _1.CutInVideoID;
		}
		if (_1.SpBackgroundMusic.Length != 0)
		{
			SpBackgroundMusic = _1.SpBackgroundMusic;
		}
		if (_1.SpBGUnlockEventId != 0)
		{
			SpBGUnlockEventId = _1.SpBGUnlockEventId;
		}
		if (_1.FirstEventId != 0)
		{
			FirstEventId = _1.FirstEventId;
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
			case 26u:
				if (InitActors_ == CommonFields.DefaultInts)
				{
					InitActors_ = CommonFields.TempInts;
					InitActors_.AddEntriesFrom(_1, _repeated_InitActors_codec);
					if (InitActors_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InitActors_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InitActors_.AddEntriesFrom(_1, _repeated_InitActors_codec);
				}
				break;
			case 32u:
				UnlockGuardEventId = _1.ReadInt32();
				break;
			case 40u:
				UnlockRefineDemonEventId = _1.ReadInt32();
				break;
			case 48u:
				CutInVideoID = _1.ReadInt32();
				break;
			case 58u:
				SpBackgroundMusic = string.Intern(_1.ReadString());
				break;
			case 64u:
				SpBGUnlockEventId = _1.ReadInt32();
				break;
			case 72u:
				FirstEventId = _1.ReadInt32();
				break;
			}
		}
	}
}
