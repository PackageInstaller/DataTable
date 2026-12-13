using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DelegateMissionDataSectionNtf : IMessage<DelegateMissionDataSectionNtf>, IMessage, IEquatable<DelegateMissionDataSectionNtf>, IDeepCloneable<DelegateMissionDataSectionNtf>
{
	private static readonly MessageParser<DelegateMissionDataSectionNtf> _parser = new MessageParser<DelegateMissionDataSectionNtf>(() => new DelegateMissionDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int SlotFieldNumber = 2;

	private int Slot_;

	public const int UnlockMissionsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_UnlockMissions_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> UnlockMissions_ = new RepeatedField<int>();

	public const int ProcessingMissionsFieldNumber = 4;

	private static readonly FieldCodec<ProProcessingDelegateMissionInfo> _repeated_ProcessingMissions_codec = FieldCodec.ForMessage(34u, ProProcessingDelegateMissionInfo.Parser);

	private readonly RepeatedField<ProProcessingDelegateMissionInfo> ProcessingMissions_ = new RepeatedField<ProProcessingDelegateMissionInfo>();

	public const int CompletedMissionsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_CompletedMissions_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> CompletedMissions_ = new RepeatedField<int>();

	public const int WaitUnlockInfosFieldNumber = 6;

	private static readonly FieldCodec<ProWaitUnlockDelegateMissionInfo> _repeated_WaitUnlockInfos_codec = FieldCodec.ForMessage(50u, ProWaitUnlockDelegateMissionInfo.Parser);

	private readonly RepeatedField<ProWaitUnlockDelegateMissionInfo> WaitUnlockInfos_ = new RepeatedField<ProWaitUnlockDelegateMissionInfo>();

	public const int WaitCooperateInfosFieldNumber = 7;

	private static readonly FieldCodec<ProWaitCooperateDelegateMissionInfo> _repeated_WaitCooperateInfos_codec = FieldCodec.ForMessage(58u, ProWaitCooperateDelegateMissionInfo.Parser);

	private readonly RepeatedField<ProWaitCooperateDelegateMissionInfo> WaitCooperateInfos_ = new RepeatedField<ProWaitCooperateDelegateMissionInfo>();

	public const int DailyFregmentCharactersFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_DailyFregmentCharacters_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> DailyFregmentCharacters_ = new RepeatedField<int>();

	public const int DailyAccpetTimesFieldNumber = 9;

	private static readonly FieldCodec<ProDictionary> _repeated_DailyAccpetTimes_codec = FieldCodec.ForMessage(74u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> DailyAccpetTimes_ = new RepeatedField<ProDictionary>();

	public const int DailyPushlishCooperateTimesFieldNumber = 10;

	private int DailyPushlishCooperateTimes_;

	public const int DailyPushblishSharedTimesFieldNumber = 11;

	private int DailyPushblishSharedTimes_;

	public const int PendingMissionsFieldNumber = 12;

	private static readonly FieldCodec<ProPendingDelegateMissionInfo> _repeated_PendingMissions_codec = FieldCodec.ForMessage(98u, ProPendingDelegateMissionInfo.Parser);

	private readonly RepeatedField<ProPendingDelegateMissionInfo> PendingMissions_ = new RepeatedField<ProPendingDelegateMissionInfo>();

	public const int DelegateId2LastSetCharIdsFieldNumber = 13;

	private static readonly MapField<int, ProInt32List>.Codec _map_DelegateId2LastSetCharIds_codec = new MapField<int, ProInt32List>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProInt32List.Parser), 106u);

	private readonly MapField<int, ProInt32List> DelegateId2LastSetCharIds_ = new MapField<int, ProInt32List>();

	[DebuggerNonUserCode]
	public static MessageParser<DelegateMissionDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Slot
	{
		get
		{
			return Slot_;
		}
		set
		{
			Slot_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockMissions => UnlockMissions_;

	[DebuggerNonUserCode]
	public RepeatedField<ProProcessingDelegateMissionInfo> ProcessingMissions => ProcessingMissions_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedMissions => CompletedMissions_;

	[DebuggerNonUserCode]
	public RepeatedField<ProWaitUnlockDelegateMissionInfo> WaitUnlockInfos => WaitUnlockInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProWaitCooperateDelegateMissionInfo> WaitCooperateInfos => WaitCooperateInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DailyFregmentCharacters => DailyFregmentCharacters_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> DailyAccpetTimes => DailyAccpetTimes_;

	[DebuggerNonUserCode]
	public int DailyPushlishCooperateTimes
	{
		get
		{
			return DailyPushlishCooperateTimes_;
		}
		set
		{
			DailyPushlishCooperateTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailyPushblishSharedTimes
	{
		get
		{
			return DailyPushblishSharedTimes_;
		}
		set
		{
			DailyPushblishSharedTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPendingDelegateMissionInfo> PendingMissions => PendingMissions_;

	[DebuggerNonUserCode]
	public MapField<int, ProInt32List> DelegateId2LastSetCharIds => DelegateId2LastSetCharIds_;

	[DebuggerNonUserCode]
	public DelegateMissionDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public DelegateMissionDataSectionNtf(DelegateMissionDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		Slot_ = _1.Slot_;
		UnlockMissions_ = _1.UnlockMissions_.Clone();
		ProcessingMissions_ = _1.ProcessingMissions_.Clone();
		CompletedMissions_ = _1.CompletedMissions_.Clone();
		WaitUnlockInfos_ = _1.WaitUnlockInfos_.Clone();
		WaitCooperateInfos_ = _1.WaitCooperateInfos_.Clone();
		DailyFregmentCharacters_ = _1.DailyFregmentCharacters_.Clone();
		DailyAccpetTimes_ = _1.DailyAccpetTimes_.Clone();
		DailyPushlishCooperateTimes_ = _1.DailyPushlishCooperateTimes_;
		DailyPushblishSharedTimes_ = _1.DailyPushblishSharedTimes_;
		PendingMissions_ = _1.PendingMissions_.Clone();
		DelegateId2LastSetCharIds_ = _1.DelegateId2LastSetCharIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DelegateMissionDataSectionNtf Clone()
	{
		return new DelegateMissionDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as DelegateMissionDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(DelegateMissionDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (Slot != _1.Slot)
		{
			return false;
		}
		if (!UnlockMissions_.Equals(_1.UnlockMissions_))
		{
			return false;
		}
		if (!ProcessingMissions_.Equals(_1.ProcessingMissions_))
		{
			return false;
		}
		if (!CompletedMissions_.Equals(_1.CompletedMissions_))
		{
			return false;
		}
		if (!WaitUnlockInfos_.Equals(_1.WaitUnlockInfos_))
		{
			return false;
		}
		if (!WaitCooperateInfos_.Equals(_1.WaitCooperateInfos_))
		{
			return false;
		}
		if (!DailyFregmentCharacters_.Equals(_1.DailyFregmentCharacters_))
		{
			return false;
		}
		if (!DailyAccpetTimes_.Equals(_1.DailyAccpetTimes_))
		{
			return false;
		}
		if (DailyPushlishCooperateTimes != _1.DailyPushlishCooperateTimes)
		{
			return false;
		}
		if (DailyPushblishSharedTimes != _1.DailyPushblishSharedTimes)
		{
			return false;
		}
		if (!PendingMissions_.Equals(_1.PendingMissions_))
		{
			return false;
		}
		if (!DelegateId2LastSetCharIds.Equals(_1.DelegateId2LastSetCharIds))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (Slot != 0)
		{
			num ^= Slot.GetHashCode();
		}
		num ^= UnlockMissions_.GetHashCode();
		num ^= ProcessingMissions_.GetHashCode();
		num ^= CompletedMissions_.GetHashCode();
		num ^= WaitUnlockInfos_.GetHashCode();
		num ^= WaitCooperateInfos_.GetHashCode();
		num ^= DailyFregmentCharacters_.GetHashCode();
		num ^= DailyAccpetTimes_.GetHashCode();
		if (DailyPushlishCooperateTimes != 0)
		{
			num ^= DailyPushlishCooperateTimes.GetHashCode();
		}
		if (DailyPushblishSharedTimes != 0)
		{
			num ^= DailyPushblishSharedTimes.GetHashCode();
		}
		num ^= PendingMissions_.GetHashCode();
		num ^= DelegateId2LastSetCharIds.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		if (Slot != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Slot);
		}
		UnlockMissions_.WriteTo(_1, _repeated_UnlockMissions_codec);
		ProcessingMissions_.WriteTo(_1, _repeated_ProcessingMissions_codec);
		CompletedMissions_.WriteTo(_1, _repeated_CompletedMissions_codec);
		WaitUnlockInfos_.WriteTo(_1, _repeated_WaitUnlockInfos_codec);
		WaitCooperateInfos_.WriteTo(_1, _repeated_WaitCooperateInfos_codec);
		DailyFregmentCharacters_.WriteTo(_1, _repeated_DailyFregmentCharacters_codec);
		DailyAccpetTimes_.WriteTo(_1, _repeated_DailyAccpetTimes_codec);
		if (DailyPushlishCooperateTimes != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(DailyPushlishCooperateTimes);
		}
		if (DailyPushblishSharedTimes != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(DailyPushblishSharedTimes);
		}
		PendingMissions_.WriteTo(_1, _repeated_PendingMissions_codec);
		DelegateId2LastSetCharIds_.WriteTo(_1, _map_DelegateId2LastSetCharIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		if (Slot != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Slot);
		}
		num += UnlockMissions_.CalculateSize(_repeated_UnlockMissions_codec);
		num += ProcessingMissions_.CalculateSize(_repeated_ProcessingMissions_codec);
		num += CompletedMissions_.CalculateSize(_repeated_CompletedMissions_codec);
		num += WaitUnlockInfos_.CalculateSize(_repeated_WaitUnlockInfos_codec);
		num += WaitCooperateInfos_.CalculateSize(_repeated_WaitCooperateInfos_codec);
		num += DailyFregmentCharacters_.CalculateSize(_repeated_DailyFregmentCharacters_codec);
		num += DailyAccpetTimes_.CalculateSize(_repeated_DailyAccpetTimes_codec);
		if (DailyPushlishCooperateTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyPushlishCooperateTimes);
		}
		if (DailyPushblishSharedTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyPushblishSharedTimes);
		}
		num += PendingMissions_.CalculateSize(_repeated_PendingMissions_codec);
		num += DelegateId2LastSetCharIds_.CalculateSize(_map_DelegateId2LastSetCharIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DelegateMissionDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.Slot != 0)
			{
				Slot = _1.Slot;
			}
			UnlockMissions_.Add(_1.UnlockMissions_);
			ProcessingMissions_.Add(_1.ProcessingMissions_);
			CompletedMissions_.Add(_1.CompletedMissions_);
			WaitUnlockInfos_.Add(_1.WaitUnlockInfos_);
			WaitCooperateInfos_.Add(_1.WaitCooperateInfos_);
			DailyFregmentCharacters_.Add(_1.DailyFregmentCharacters_);
			DailyAccpetTimes_.Add(_1.DailyAccpetTimes_);
			if (_1.DailyPushlishCooperateTimes != 0)
			{
				DailyPushlishCooperateTimes = _1.DailyPushlishCooperateTimes;
			}
			if (_1.DailyPushblishSharedTimes != 0)
			{
				DailyPushblishSharedTimes = _1.DailyPushblishSharedTimes;
			}
			PendingMissions_.Add(_1.PendingMissions_);
			DelegateId2LastSetCharIds_.Add(_1.DelegateId2LastSetCharIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 8u:
				Version = _1.ReadUInt32();
				break;
			case 16u:
				Slot = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				UnlockMissions_.AddEntriesFrom(_1, _repeated_UnlockMissions_codec);
				break;
			case 34u:
				ProcessingMissions_.AddEntriesFrom(_1, _repeated_ProcessingMissions_codec);
				break;
			case 40u:
			case 42u:
				CompletedMissions_.AddEntriesFrom(_1, _repeated_CompletedMissions_codec);
				break;
			case 50u:
				WaitUnlockInfos_.AddEntriesFrom(_1, _repeated_WaitUnlockInfos_codec);
				break;
			case 58u:
				WaitCooperateInfos_.AddEntriesFrom(_1, _repeated_WaitCooperateInfos_codec);
				break;
			case 64u:
			case 66u:
				DailyFregmentCharacters_.AddEntriesFrom(_1, _repeated_DailyFregmentCharacters_codec);
				break;
			case 74u:
				DailyAccpetTimes_.AddEntriesFrom(_1, _repeated_DailyAccpetTimes_codec);
				break;
			case 80u:
				DailyPushlishCooperateTimes = _1.ReadInt32();
				break;
			case 88u:
				DailyPushblishSharedTimes = _1.ReadInt32();
				break;
			case 98u:
				PendingMissions_.AddEntriesFrom(_1, _repeated_PendingMissions_codec);
				break;
			case 106u:
				DelegateId2LastSetCharIds_.AddEntriesFrom(_1, _map_DelegateId2LastSetCharIds_codec);
				break;
			}
		}
	}
}
