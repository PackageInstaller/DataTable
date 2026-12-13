using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WorldMapInfoDataSectionNtf : IMessage<WorldMapInfoDataSectionNtf>, IMessage, IEquatable<WorldMapInfoDataSectionNtf>, IDeepCloneable<WorldMapInfoDataSectionNtf>
{
	private static readonly MessageParser<WorldMapInfoDataSectionNtf> _parser = new MessageParser<WorldMapInfoDataSectionNtf>(() => new WorldMapInfoDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int CurWorldIdFieldNumber = 2;

	private uint CurWorldId_;

	public const int CompletedEventIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CompletedEventIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> CompletedEventIds_ = new RepeatedField<int>();

	public const int RandomEventsFieldNumber = 4;

	private static readonly FieldCodec<ProRandomEvent> _repeated_RandomEvents_codec = FieldCodec.ForMessage(34u, ProRandomEvent.Parser);

	private readonly RepeatedField<ProRandomEvent> RandomEvents_ = new RepeatedField<ProRandomEvent>();

	public const int WorldInfosFieldNumber = 5;

	private static readonly FieldCodec<ProWorldInfo> _repeated_WorldInfos_codec = FieldCodec.ForMessage(42u, ProWorldInfo.Parser);

	private readonly RepeatedField<ProWorldInfo> WorldInfos_ = new RepeatedField<ProWorldInfo>();

	public const int ChapterInfosFieldNumber = 6;

	private static readonly FieldCodec<ProWayPointChapterInfo> _repeated_ChapterInfos_codec = FieldCodec.ForMessage(50u, ProWayPointChapterInfo.Parser);

	private readonly RepeatedField<ProWayPointChapterInfo> ChapterInfos_ = new RepeatedField<ProWayPointChapterInfo>();

	public const int EventInfosFieldNumber = 7;

	private static readonly FieldCodec<ProWorldWayPointEventInfo> _repeated_EventInfos_codec = FieldCodec.ForMessage(58u, ProWorldWayPointEventInfo.Parser);

	private readonly RepeatedField<ProWorldWayPointEventInfo> EventInfos_ = new RepeatedField<ProWorldWayPointEventInfo>();

	public const int WorldGroupInfosFieldNumber = 8;

	private static readonly FieldCodec<ProDictionary> _repeated_WorldGroupInfos_codec = FieldCodec.ForMessage(66u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> WorldGroupInfos_ = new RepeatedField<ProDictionary>();

	[DebuggerNonUserCode]
	public static MessageParser<WorldMapInfoDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(2);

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
	public uint CurWorldId
	{
		get
		{
			return CurWorldId_;
		}
		set
		{
			CurWorldId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedEventIds => CompletedEventIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProRandomEvent> RandomEvents => RandomEvents_;

	[DebuggerNonUserCode]
	public RepeatedField<ProWorldInfo> WorldInfos => WorldInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProWayPointChapterInfo> ChapterInfos => ChapterInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProWorldWayPointEventInfo> EventInfos => EventInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> WorldGroupInfos => WorldGroupInfos_;

	[DebuggerNonUserCode]
	public WorldMapInfoDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public WorldMapInfoDataSectionNtf(WorldMapInfoDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		CurWorldId_ = _1.CurWorldId_;
		CompletedEventIds_ = _1.CompletedEventIds_.Clone();
		RandomEvents_ = _1.RandomEvents_.Clone();
		WorldInfos_ = _1.WorldInfos_.Clone();
		ChapterInfos_ = _1.ChapterInfos_.Clone();
		EventInfos_ = _1.EventInfos_.Clone();
		WorldGroupInfos_ = _1.WorldGroupInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WorldMapInfoDataSectionNtf Clone()
	{
		return new WorldMapInfoDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as WorldMapInfoDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(WorldMapInfoDataSectionNtf _1)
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
		if (CurWorldId != _1.CurWorldId)
		{
			return false;
		}
		if (!CompletedEventIds_.Equals(_1.CompletedEventIds_))
		{
			return false;
		}
		if (!RandomEvents_.Equals(_1.RandomEvents_))
		{
			return false;
		}
		if (!WorldInfos_.Equals(_1.WorldInfos_))
		{
			return false;
		}
		if (!ChapterInfos_.Equals(_1.ChapterInfos_))
		{
			return false;
		}
		if (!EventInfos_.Equals(_1.EventInfos_))
		{
			return false;
		}
		if (!WorldGroupInfos_.Equals(_1.WorldGroupInfos_))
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
		if (CurWorldId != 0)
		{
			num ^= CurWorldId.GetHashCode();
		}
		num ^= CompletedEventIds_.GetHashCode();
		num ^= RandomEvents_.GetHashCode();
		num ^= WorldInfos_.GetHashCode();
		num ^= ChapterInfos_.GetHashCode();
		num ^= EventInfos_.GetHashCode();
		num ^= WorldGroupInfos_.GetHashCode();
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
		if (CurWorldId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt32(CurWorldId);
		}
		CompletedEventIds_.WriteTo(_1, _repeated_CompletedEventIds_codec);
		RandomEvents_.WriteTo(_1, _repeated_RandomEvents_codec);
		WorldInfos_.WriteTo(_1, _repeated_WorldInfos_codec);
		ChapterInfos_.WriteTo(_1, _repeated_ChapterInfos_codec);
		EventInfos_.WriteTo(_1, _repeated_EventInfos_codec);
		WorldGroupInfos_.WriteTo(_1, _repeated_WorldGroupInfos_codec);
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
		if (CurWorldId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CurWorldId);
		}
		num += CompletedEventIds_.CalculateSize(_repeated_CompletedEventIds_codec);
		num += RandomEvents_.CalculateSize(_repeated_RandomEvents_codec);
		num += WorldInfos_.CalculateSize(_repeated_WorldInfos_codec);
		num += ChapterInfos_.CalculateSize(_repeated_ChapterInfos_codec);
		num += EventInfos_.CalculateSize(_repeated_EventInfos_codec);
		num += WorldGroupInfos_.CalculateSize(_repeated_WorldGroupInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WorldMapInfoDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.CurWorldId != 0)
			{
				CurWorldId = _1.CurWorldId;
			}
			CompletedEventIds_.Add(_1.CompletedEventIds_);
			RandomEvents_.Add(_1.RandomEvents_);
			WorldInfos_.Add(_1.WorldInfos_);
			ChapterInfos_.Add(_1.ChapterInfos_);
			EventInfos_.Add(_1.EventInfos_);
			WorldGroupInfos_.Add(_1.WorldGroupInfos_);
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
				CurWorldId = _1.ReadUInt32();
				break;
			case 24u:
			case 26u:
				CompletedEventIds_.AddEntriesFrom(_1, _repeated_CompletedEventIds_codec);
				break;
			case 34u:
				RandomEvents_.AddEntriesFrom(_1, _repeated_RandomEvents_codec);
				break;
			case 42u:
				WorldInfos_.AddEntriesFrom(_1, _repeated_WorldInfos_codec);
				break;
			case 50u:
				ChapterInfos_.AddEntriesFrom(_1, _repeated_ChapterInfos_codec);
				break;
			case 58u:
				EventInfos_.AddEntriesFrom(_1, _repeated_EventInfos_codec);
				break;
			case 66u:
				WorldGroupInfos_.AddEntriesFrom(_1, _repeated_WorldGroupInfos_codec);
				break;
			}
		}
	}
}
