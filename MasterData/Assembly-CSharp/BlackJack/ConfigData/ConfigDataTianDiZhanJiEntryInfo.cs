using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTianDiZhanJiEntryInfo : IMessage<ConfigDataTianDiZhanJiEntryInfo>, IMessage, IEquatable<ConfigDataTianDiZhanJiEntryInfo>, IDeepCloneable<ConfigDataTianDiZhanJiEntryInfo>
{
	public List<ConfigDataTianDiZhanJiScoreRewardInfo> ScoreRewardInfos = new List<ConfigDataTianDiZhanJiScoreRewardInfo>();

	public static Dictionary<int, ConfigDataTianDiZhanJiEntryInfo> Activity2Info = new Dictionary<int, ConfigDataTianDiZhanJiEntryInfo>();

	private static readonly MessageParser<ConfigDataTianDiZhanJiEntryInfo> _parser = new MessageParser<ConfigDataTianDiZhanJiEntryInfo>(() => new ConfigDataTianDiZhanJiEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIDFieldNumber = 3;

	private int ActivityID_;

	public const int ChallengeLevelIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ChallengeLevelIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ChallengeLevelIds_ = CommonFields.DefaultInts;

	public const int DaysSinceFuncOpenFieldNumber = 5;

	private int DaysSinceFuncOpen_;

	public const int UnrealSeaIdFieldNumber = 6;

	private int UnrealSeaId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTianDiZhanJiEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTianDiZhanJiEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ActivityID
	{
		get
		{
			return ActivityID_;
		}
		set
		{
			ActivityID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ChallengeLevelIds => ChallengeLevelIds_;

	[DebuggerNonUserCode]
	public int DaysSinceFuncOpen
	{
		get
		{
			return DaysSinceFuncOpen_;
		}
		set
		{
			DaysSinceFuncOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnrealSeaId
	{
		get
		{
			return UnrealSeaId_;
		}
		set
		{
			UnrealSeaId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiEntryInfo(ConfigDataTianDiZhanJiEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityID_ = _1.ActivityID_;
		ChallengeLevelIds_ = _1.ChallengeLevelIds_.Clone();
		DaysSinceFuncOpen_ = _1.DaysSinceFuncOpen_;
		UnrealSeaId_ = _1.UnrealSeaId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiEntryInfo Clone()
	{
		return new ConfigDataTianDiZhanJiEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTianDiZhanJiEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiZhanJiEntryInfo _1)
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
		if (ActivityID != _1.ActivityID)
		{
			return false;
		}
		if (!ChallengeLevelIds_.Equals(_1.ChallengeLevelIds_))
		{
			return false;
		}
		if (DaysSinceFuncOpen != _1.DaysSinceFuncOpen)
		{
			return false;
		}
		if (UnrealSeaId != _1.UnrealSeaId)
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
		if (ActivityID != 0)
		{
			num ^= ActivityID.GetHashCode();
		}
		num ^= ChallengeLevelIds_.GetHashCode();
		if (DaysSinceFuncOpen != 0)
		{
			num ^= DaysSinceFuncOpen.GetHashCode();
		}
		if (UnrealSeaId != 0)
		{
			num ^= UnrealSeaId.GetHashCode();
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
		if (ActivityID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActivityID);
		}
		ChallengeLevelIds_.WriteTo(_1, _repeated_ChallengeLevelIds_codec);
		if (DaysSinceFuncOpen != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DaysSinceFuncOpen);
		}
		if (UnrealSeaId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(UnrealSeaId);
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
		if (ActivityID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityID);
		}
		num += ChallengeLevelIds_.CalculateSize(_repeated_ChallengeLevelIds_codec);
		if (DaysSinceFuncOpen != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DaysSinceFuncOpen);
		}
		if (UnrealSeaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnrealSeaId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTianDiZhanJiEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ActivityID != 0)
		{
			ActivityID = _1.ActivityID;
		}
		if (ChallengeLevelIds_ == CommonFields.DefaultInts)
		{
			ChallengeLevelIds_ = CommonFields.TempInts;
			ChallengeLevelIds_.Add(_1.ChallengeLevelIds_);
			if (ChallengeLevelIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ChallengeLevelIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ChallengeLevelIds_.Add(_1.ChallengeLevelIds_);
		}
		if (_1.DaysSinceFuncOpen != 0)
		{
			DaysSinceFuncOpen = _1.DaysSinceFuncOpen;
		}
		if (_1.UnrealSeaId != 0)
		{
			UnrealSeaId = _1.UnrealSeaId;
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
				ActivityID = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (ChallengeLevelIds_ == CommonFields.DefaultInts)
				{
					ChallengeLevelIds_ = CommonFields.TempInts;
					ChallengeLevelIds_.AddEntriesFrom(_1, _repeated_ChallengeLevelIds_codec);
					if (ChallengeLevelIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ChallengeLevelIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ChallengeLevelIds_.AddEntriesFrom(_1, _repeated_ChallengeLevelIds_codec);
				}
				break;
			case 40u:
				DaysSinceFuncOpen = _1.ReadInt32();
				break;
			case 48u:
				UnrealSeaId = _1.ReadInt32();
				break;
			}
		}
	}
}
