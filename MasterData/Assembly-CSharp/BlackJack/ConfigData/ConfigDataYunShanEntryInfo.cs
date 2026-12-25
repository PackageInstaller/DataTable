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
	public ConfigDataYunShanEntryInfo(ConfigDataYunShanEntryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		InitActors_ = p1.InitActors_.Clone();
		UnlockGuardEventId_ = p1.UnlockGuardEventId_;
		UnlockRefineDemonEventId_ = p1.UnlockRefineDemonEventId_;
		CutInVideoID_ = p1.CutInVideoID_;
		SpBackgroundMusic_ = p1.SpBackgroundMusic_;
		SpBGUnlockEventId_ = p1.SpBGUnlockEventId_;
		FirstEventId_ = p1.FirstEventId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanEntryInfo Clone()
	{
		return new ConfigDataYunShanEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataYunShanEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataYunShanEntryInfo p1)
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
		if (!InitActors_.Equals(p1.InitActors_))
		{
			return false;
		}
		if (UnlockGuardEventId != p1.UnlockGuardEventId)
		{
			return false;
		}
		if (UnlockRefineDemonEventId != p1.UnlockRefineDemonEventId)
		{
			return false;
		}
		if (CutInVideoID != p1.CutInVideoID)
		{
			return false;
		}
		if (SpBackgroundMusic != p1.SpBackgroundMusic)
		{
			return false;
		}
		if (SpBGUnlockEventId != p1.SpBGUnlockEventId)
		{
			return false;
		}
		if (FirstEventId != p1.FirstEventId)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		InitActors_.WriteTo(p1, _repeated_InitActors_codec);
		if (UnlockGuardEventId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(UnlockGuardEventId);
		}
		if (UnlockRefineDemonEventId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(UnlockRefineDemonEventId);
		}
		if (CutInVideoID != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(CutInVideoID);
		}
		if (SpBackgroundMusic.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(SpBackgroundMusic);
		}
		if (SpBGUnlockEventId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SpBGUnlockEventId);
		}
		if (FirstEventId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(FirstEventId);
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
	public void MergeFrom(ConfigDataYunShanEntryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (InitActors_ == CommonFields.DefaultInts)
		{
			InitActors_ = CommonFields.TempInts;
			InitActors_.Add(p1.InitActors_);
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
			InitActors_.Add(p1.InitActors_);
		}
		if (p1.UnlockGuardEventId != 0)
		{
			UnlockGuardEventId = p1.UnlockGuardEventId;
		}
		if (p1.UnlockRefineDemonEventId != 0)
		{
			UnlockRefineDemonEventId = p1.UnlockRefineDemonEventId;
		}
		if (p1.CutInVideoID != 0)
		{
			CutInVideoID = p1.CutInVideoID;
		}
		if (p1.SpBackgroundMusic.Length != 0)
		{
			SpBackgroundMusic = p1.SpBackgroundMusic;
		}
		if (p1.SpBGUnlockEventId != 0)
		{
			SpBGUnlockEventId = p1.SpBGUnlockEventId;
		}
		if (p1.FirstEventId != 0)
		{
			FirstEventId = p1.FirstEventId;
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
			case 26u:
				if (InitActors_ == CommonFields.DefaultInts)
				{
					InitActors_ = CommonFields.TempInts;
					InitActors_.AddEntriesFrom(p1, _repeated_InitActors_codec);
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
					InitActors_.AddEntriesFrom(p1, _repeated_InitActors_codec);
				}
				break;
			case 32u:
				UnlockGuardEventId = p1.ReadInt32();
				break;
			case 40u:
				UnlockRefineDemonEventId = p1.ReadInt32();
				break;
			case 48u:
				CutInVideoID = p1.ReadInt32();
				break;
			case 58u:
				SpBackgroundMusic = string.Intern(p1.ReadString());
				break;
			case 64u:
				SpBGUnlockEventId = p1.ReadInt32();
				break;
			case 72u:
				FirstEventId = p1.ReadInt32();
				break;
			}
		}
	}
}
