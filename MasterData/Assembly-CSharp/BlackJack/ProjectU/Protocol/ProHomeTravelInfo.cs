using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomeTravelInfo : IMessage<ProHomeTravelInfo>, IMessage, IEquatable<ProHomeTravelInfo>, IDeepCloneable<ProHomeTravelInfo>
{
	private static readonly MessageParser<ProHomeTravelInfo> _parser = new MessageParser<ProHomeTravelInfo>(() => new ProHomeTravelInfo());

	private UnknownFieldSet _unknownFields;

	public const int CityIdFieldNumber = 1;

	private int CityId_;

	public const int CharacterIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CharacterIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CharacterIds_ = new RepeatedField<int>();

	public const int StartTimeFieldNumber = 3;

	private long StartTime_;

	public const int EndTimeFieldNumber = 4;

	private long EndTime_;

	public const int EventIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_EventIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> EventIds_ = new RepeatedField<int>();

	public const int CompleteAchievementIdsFieldNumber = 6;

	private static readonly FieldCodec<ProInt2BoolPair> _repeated_CompleteAchievementIds_codec = FieldCodec.ForMessage(50u, ProInt2BoolPair.Parser);

	private readonly RepeatedField<ProInt2BoolPair> CompleteAchievementIds_ = new RepeatedField<ProInt2BoolPair>();

	public const int EventTextProcessesFieldNumber = 7;

	private static readonly FieldCodec<ProHomeTravelEventTextProcessInfo> _repeated_EventTextProcesses_codec = FieldCodec.ForMessage(58u, ProHomeTravelEventTextProcessInfo.Parser);

	private readonly RepeatedField<ProHomeTravelEventTextProcessInfo> EventTextProcesses_ = new RepeatedField<ProHomeTravelEventTextProcessInfo>();

	public const int CustomIdFieldNumber = 8;

	private int CustomId_;

	public const int FoodIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_FoodIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> FoodIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProHomeTravelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(285);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CityId
	{
		get
		{
			return CityId_;
		}
		set
		{
			CityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CharacterIds => CharacterIds_;

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EventIds => EventIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProInt2BoolPair> CompleteAchievementIds => CompleteAchievementIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProHomeTravelEventTextProcessInfo> EventTextProcesses => EventTextProcesses_;

	[DebuggerNonUserCode]
	public int CustomId
	{
		get
		{
			return CustomId_;
		}
		set
		{
			CustomId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FoodIds => FoodIds_;

	[DebuggerNonUserCode]
	public ProHomeTravelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHomeTravelInfo(ProHomeTravelInfo p1)
		: this()
	{
		CityId_ = p1.CityId_;
		CharacterIds_ = p1.CharacterIds_.Clone();
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		EventIds_ = p1.EventIds_.Clone();
		CompleteAchievementIds_ = p1.CompleteAchievementIds_.Clone();
		EventTextProcesses_ = p1.EventTextProcesses_.Clone();
		CustomId_ = p1.CustomId_;
		FoodIds_ = p1.FoodIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeTravelInfo Clone()
	{
		return new ProHomeTravelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProHomeTravelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeTravelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CityId != p1.CityId)
		{
			return false;
		}
		if (!CharacterIds_.Equals(p1.CharacterIds_))
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		if (!EventIds_.Equals(p1.EventIds_))
		{
			return false;
		}
		if (!CompleteAchievementIds_.Equals(p1.CompleteAchievementIds_))
		{
			return false;
		}
		if (!EventTextProcesses_.Equals(p1.EventTextProcesses_))
		{
			return false;
		}
		if (CustomId != p1.CustomId)
		{
			return false;
		}
		if (!FoodIds_.Equals(p1.FoodIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CityId != 0)
		{
			num ^= CityId.GetHashCode();
		}
		num ^= CharacterIds_.GetHashCode();
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		num ^= EventIds_.GetHashCode();
		num ^= CompleteAchievementIds_.GetHashCode();
		num ^= EventTextProcesses_.GetHashCode();
		if (CustomId != 0)
		{
			num ^= CustomId.GetHashCode();
		}
		num ^= FoodIds_.GetHashCode();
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
		if (CityId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CityId);
		}
		CharacterIds_.WriteTo(p1, _repeated_CharacterIds_codec);
		if (StartTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(EndTime);
		}
		EventIds_.WriteTo(p1, _repeated_EventIds_codec);
		CompleteAchievementIds_.WriteTo(p1, _repeated_CompleteAchievementIds_codec);
		EventTextProcesses_.WriteTo(p1, _repeated_EventTextProcesses_codec);
		if (CustomId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CustomId);
		}
		FoodIds_.WriteTo(p1, _repeated_FoodIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityId);
		}
		num += CharacterIds_.CalculateSize(_repeated_CharacterIds_codec);
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		num += EventIds_.CalculateSize(_repeated_EventIds_codec);
		num += CompleteAchievementIds_.CalculateSize(_repeated_CompleteAchievementIds_codec);
		num += EventTextProcesses_.CalculateSize(_repeated_EventTextProcesses_codec);
		if (CustomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CustomId);
		}
		num += FoodIds_.CalculateSize(_repeated_FoodIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProHomeTravelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CityId != 0)
			{
				CityId = p1.CityId;
			}
			CharacterIds_.Add(p1.CharacterIds_);
			if (p1.StartTime != 0L)
			{
				StartTime = p1.StartTime;
			}
			if (p1.EndTime != 0L)
			{
				EndTime = p1.EndTime;
			}
			EventIds_.Add(p1.EventIds_);
			CompleteAchievementIds_.Add(p1.CompleteAchievementIds_);
			EventTextProcesses_.Add(p1.EventTextProcesses_);
			if (p1.CustomId != 0)
			{
				CustomId = p1.CustomId;
			}
			FoodIds_.Add(p1.FoodIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 8u:
				CityId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CharacterIds_.AddEntriesFrom(p1, _repeated_CharacterIds_codec);
				break;
			case 24u:
				StartTime = p1.ReadInt64();
				break;
			case 32u:
				EndTime = p1.ReadInt64();
				break;
			case 40u:
			case 42u:
				EventIds_.AddEntriesFrom(p1, _repeated_EventIds_codec);
				break;
			case 50u:
				CompleteAchievementIds_.AddEntriesFrom(p1, _repeated_CompleteAchievementIds_codec);
				break;
			case 58u:
				EventTextProcesses_.AddEntriesFrom(p1, _repeated_EventTextProcesses_codec);
				break;
			case 64u:
				CustomId = p1.ReadInt32();
				break;
			case 72u:
			case 74u:
				FoodIds_.AddEntriesFrom(p1, _repeated_FoodIds_codec);
				break;
			}
		}
	}
}
