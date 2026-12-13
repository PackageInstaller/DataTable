using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCelebrityStoryEntryInfo : IMessage<ProCelebrityStoryEntryInfo>, IMessage, IEquatable<ProCelebrityStoryEntryInfo>, IDeepCloneable<ProCelebrityStoryEntryInfo>
{
	private static readonly MessageParser<ProCelebrityStoryEntryInfo> _parser = new MessageParser<ProCelebrityStoryEntryInfo>(() => new ProCelebrityStoryEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int UnlockOriginIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_UnlockOriginIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> UnlockOriginIds_ = new RepeatedField<int>();

	public const int EndingTimesFieldNumber = 2;

	private static readonly MapField<int, int>.Codec _map_EndingTimes_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<int, int> EndingTimes_ = new MapField<int, int>();

	public const int GameTimesFieldNumber = 3;

	private int GameTimes_;

	public const int HisHighScoreFieldNumber = 4;

	private static readonly MapField<int, int>.Codec _map_HisHighScore_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 34u);

	private readonly MapField<int, int> HisHighScore_ = new MapField<int, int>();

	public const int EntryIdFieldNumber = 5;

	private int EntryId_;

	public const int CurGameInfoFieldNumber = 6;

	private ProCelebrityStoryGameInfo CurGameInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCelebrityStoryEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CelebrityStoryReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockOriginIds => UnlockOriginIds_;

	[DebuggerNonUserCode]
	public MapField<int, int> EndingTimes => EndingTimes_;

	[DebuggerNonUserCode]
	public int GameTimes
	{
		get
		{
			return GameTimes_;
		}
		set
		{
			GameTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> HisHighScore => HisHighScore_;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCelebrityStoryGameInfo CurGameInfo
	{
		get
		{
			return CurGameInfo_;
		}
		set
		{
			CurGameInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCelebrityStoryEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCelebrityStoryEntryInfo(ProCelebrityStoryEntryInfo _1)
		: this()
	{
		UnlockOriginIds_ = _1.UnlockOriginIds_.Clone();
		EndingTimes_ = _1.EndingTimes_.Clone();
		GameTimes_ = _1.GameTimes_;
		HisHighScore_ = _1.HisHighScore_.Clone();
		EntryId_ = _1.EntryId_;
		CurGameInfo_ = ((_1.CurGameInfo_ != null) ? _1.CurGameInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCelebrityStoryEntryInfo Clone()
	{
		return new ProCelebrityStoryEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCelebrityStoryEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCelebrityStoryEntryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!UnlockOriginIds_.Equals(_1.UnlockOriginIds_))
		{
			return false;
		}
		if (!EndingTimes.Equals(_1.EndingTimes))
		{
			return false;
		}
		if (GameTimes != _1.GameTimes)
		{
			return false;
		}
		if (!HisHighScore.Equals(_1.HisHighScore))
		{
			return false;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (!object.Equals(CurGameInfo, _1.CurGameInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= UnlockOriginIds_.GetHashCode();
		num ^= EndingTimes.GetHashCode();
		if (GameTimes != 0)
		{
			num ^= GameTimes.GetHashCode();
		}
		num ^= HisHighScore.GetHashCode();
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (CurGameInfo_ != null)
		{
			num ^= CurGameInfo.GetHashCode();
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
		UnlockOriginIds_.WriteTo(_1, _repeated_UnlockOriginIds_codec);
		EndingTimes_.WriteTo(_1, _map_EndingTimes_codec);
		if (GameTimes != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GameTimes);
		}
		HisHighScore_.WriteTo(_1, _map_HisHighScore_codec);
		if (EntryId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(EntryId);
		}
		if (CurGameInfo_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(CurGameInfo);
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
		num += UnlockOriginIds_.CalculateSize(_repeated_UnlockOriginIds_codec);
		num += EndingTimes_.CalculateSize(_map_EndingTimes_codec);
		if (GameTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameTimes);
		}
		num += HisHighScore_.CalculateSize(_map_HisHighScore_codec);
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (CurGameInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CurGameInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCelebrityStoryEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		UnlockOriginIds_.Add(_1.UnlockOriginIds_);
		EndingTimes_.Add(_1.EndingTimes_);
		if (_1.GameTimes != 0)
		{
			GameTimes = _1.GameTimes;
		}
		HisHighScore_.Add(_1.HisHighScore_);
		if (_1.EntryId != 0)
		{
			EntryId = _1.EntryId;
		}
		if (_1.CurGameInfo_ != null)
		{
			if (CurGameInfo_ == null)
			{
				CurGameInfo_ = new ProCelebrityStoryGameInfo();
			}
			CurGameInfo.MergeFrom(_1.CurGameInfo);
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
			case 8u:
			case 10u:
				UnlockOriginIds_.AddEntriesFrom(_1, _repeated_UnlockOriginIds_codec);
				break;
			case 18u:
				EndingTimes_.AddEntriesFrom(_1, _map_EndingTimes_codec);
				break;
			case 24u:
				GameTimes = _1.ReadInt32();
				break;
			case 34u:
				HisHighScore_.AddEntriesFrom(_1, _map_HisHighScore_codec);
				break;
			case 40u:
				EntryId = _1.ReadInt32();
				break;
			case 50u:
				if (CurGameInfo_ == null)
				{
					CurGameInfo_ = new ProCelebrityStoryGameInfo();
				}
				_1.ReadMessage(CurGameInfo_);
				break;
			}
		}
	}
}
