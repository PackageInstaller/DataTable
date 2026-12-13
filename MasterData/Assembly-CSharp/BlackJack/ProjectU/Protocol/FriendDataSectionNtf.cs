using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendDataSectionNtf : IMessage<FriendDataSectionNtf>, IMessage, IEquatable<FriendDataSectionNtf>, IDeepCloneable<FriendDataSectionNtf>
{
	private static readonly MessageParser<FriendDataSectionNtf> _parser = new MessageParser<FriendDataSectionNtf>(() => new FriendDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int LikesFieldNumber = 1;

	private uint Likes_;

	public const int GiveRepUsersFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_GiveRepUsers_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> GiveRepUsers_ = new RepeatedField<string>();

	public const int TodayGainRepCountFieldNumber = 3;

	private int TodayGainRepCount_;

	public const int RecvRepUsersFieldNumber = 4;

	private static readonly FieldCodec<string> _repeated_RecvRepUsers_codec = FieldCodec.ForString(34u);

	private readonly RepeatedField<string> RecvRepUsers_ = new RepeatedField<string>();

	public const int TodayReceiveRepCountFieldNumber = 5;

	private int TodayReceiveRepCount_;

	public const int SetInfoFieldNumber = 7;

	private ProBusinessCardInfoSet SetInfo_;

	public const int WordsAuspiciousInfoFieldNumber = 9;

	private ProWordsAuspiciousInfo WordsAuspiciousInfo_;

	public const int VersionFieldNumber = 10;

	private uint Version_;

	public const int FriendAidCharIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_FriendAidCharIds_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> FriendAidCharIds_ = new RepeatedField<int>();

	public const int FriendAidDailyReputationFieldNumber = 12;

	private int FriendAidDailyReputation_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Likes
	{
		get
		{
			return Likes_;
		}
		set
		{
			Likes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> GiveRepUsers => GiveRepUsers_;

	[DebuggerNonUserCode]
	public int TodayGainRepCount
	{
		get
		{
			return TodayGainRepCount_;
		}
		set
		{
			TodayGainRepCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> RecvRepUsers => RecvRepUsers_;

	[DebuggerNonUserCode]
	public int TodayReceiveRepCount
	{
		get
		{
			return TodayReceiveRepCount_;
		}
		set
		{
			TodayReceiveRepCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBusinessCardInfoSet SetInfo
	{
		get
		{
			return SetInfo_;
		}
		set
		{
			SetInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProWordsAuspiciousInfo WordsAuspiciousInfo
	{
		get
		{
			return WordsAuspiciousInfo_;
		}
		set
		{
			WordsAuspiciousInfo_ = value;
		}
	}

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
	public RepeatedField<int> FriendAidCharIds => FriendAidCharIds_;

	[DebuggerNonUserCode]
	public int FriendAidDailyReputation
	{
		get
		{
			return FriendAidDailyReputation_;
		}
		set
		{
			FriendAidDailyReputation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FriendDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public FriendDataSectionNtf(FriendDataSectionNtf _1)
		: this()
	{
		Likes_ = _1.Likes_;
		GiveRepUsers_ = _1.GiveRepUsers_.Clone();
		TodayGainRepCount_ = _1.TodayGainRepCount_;
		RecvRepUsers_ = _1.RecvRepUsers_.Clone();
		TodayReceiveRepCount_ = _1.TodayReceiveRepCount_;
		SetInfo_ = ((_1.SetInfo_ != null) ? _1.SetInfo_.Clone() : null);
		WordsAuspiciousInfo_ = ((_1.WordsAuspiciousInfo_ != null) ? _1.WordsAuspiciousInfo_.Clone() : null);
		Version_ = _1.Version_;
		FriendAidCharIds_ = _1.FriendAidCharIds_.Clone();
		FriendAidDailyReputation_ = _1.FriendAidDailyReputation_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendDataSectionNtf Clone()
	{
		return new FriendDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Likes != _1.Likes)
		{
			return false;
		}
		if (!GiveRepUsers_.Equals(_1.GiveRepUsers_))
		{
			return false;
		}
		if (TodayGainRepCount != _1.TodayGainRepCount)
		{
			return false;
		}
		if (!RecvRepUsers_.Equals(_1.RecvRepUsers_))
		{
			return false;
		}
		if (TodayReceiveRepCount != _1.TodayReceiveRepCount)
		{
			return false;
		}
		if (!object.Equals(SetInfo, _1.SetInfo))
		{
			return false;
		}
		if (!object.Equals(WordsAuspiciousInfo, _1.WordsAuspiciousInfo))
		{
			return false;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!FriendAidCharIds_.Equals(_1.FriendAidCharIds_))
		{
			return false;
		}
		if (FriendAidDailyReputation != _1.FriendAidDailyReputation)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Likes != 0)
		{
			num ^= Likes.GetHashCode();
		}
		num ^= GiveRepUsers_.GetHashCode();
		if (TodayGainRepCount != 0)
		{
			num ^= TodayGainRepCount.GetHashCode();
		}
		num ^= RecvRepUsers_.GetHashCode();
		if (TodayReceiveRepCount != 0)
		{
			num ^= TodayReceiveRepCount.GetHashCode();
		}
		if (SetInfo_ != null)
		{
			num ^= SetInfo.GetHashCode();
		}
		if (WordsAuspiciousInfo_ != null)
		{
			num ^= WordsAuspiciousInfo.GetHashCode();
		}
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= FriendAidCharIds_.GetHashCode();
		if (FriendAidDailyReputation != 0)
		{
			num ^= FriendAidDailyReputation.GetHashCode();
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
		if (Likes != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Likes);
		}
		GiveRepUsers_.WriteTo(_1, _repeated_GiveRepUsers_codec);
		if (TodayGainRepCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(TodayGainRepCount);
		}
		RecvRepUsers_.WriteTo(_1, _repeated_RecvRepUsers_codec);
		if (TodayReceiveRepCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(TodayReceiveRepCount);
		}
		if (SetInfo_ != null)
		{
			_1.WriteRawTag(58);
			_1.WriteMessage(SetInfo);
		}
		if (WordsAuspiciousInfo_ != null)
		{
			_1.WriteRawTag(74);
			_1.WriteMessage(WordsAuspiciousInfo);
		}
		if (Version != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteUInt32(Version);
		}
		FriendAidCharIds_.WriteTo(_1, _repeated_FriendAidCharIds_codec);
		if (FriendAidDailyReputation != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(FriendAidDailyReputation);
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
		if (Likes != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Likes);
		}
		num += GiveRepUsers_.CalculateSize(_repeated_GiveRepUsers_codec);
		if (TodayGainRepCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TodayGainRepCount);
		}
		num += RecvRepUsers_.CalculateSize(_repeated_RecvRepUsers_codec);
		if (TodayReceiveRepCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TodayReceiveRepCount);
		}
		if (SetInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SetInfo);
		}
		if (WordsAuspiciousInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(WordsAuspiciousInfo);
		}
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		num += FriendAidCharIds_.CalculateSize(_repeated_FriendAidCharIds_codec);
		if (FriendAidDailyReputation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FriendAidDailyReputation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Likes != 0)
		{
			Likes = _1.Likes;
		}
		GiveRepUsers_.Add(_1.GiveRepUsers_);
		if (_1.TodayGainRepCount != 0)
		{
			TodayGainRepCount = _1.TodayGainRepCount;
		}
		RecvRepUsers_.Add(_1.RecvRepUsers_);
		if (_1.TodayReceiveRepCount != 0)
		{
			TodayReceiveRepCount = _1.TodayReceiveRepCount;
		}
		if (_1.SetInfo_ != null)
		{
			if (SetInfo_ == null)
			{
				SetInfo_ = new ProBusinessCardInfoSet();
			}
			SetInfo.MergeFrom(_1.SetInfo);
		}
		if (_1.WordsAuspiciousInfo_ != null)
		{
			if (WordsAuspiciousInfo_ == null)
			{
				WordsAuspiciousInfo_ = new ProWordsAuspiciousInfo();
			}
			WordsAuspiciousInfo.MergeFrom(_1.WordsAuspiciousInfo);
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		FriendAidCharIds_.Add(_1.FriendAidCharIds_);
		if (_1.FriendAidDailyReputation != 0)
		{
			FriendAidDailyReputation = _1.FriendAidDailyReputation;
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
				Likes = _1.ReadUInt32();
				break;
			case 18u:
				GiveRepUsers_.AddEntriesFrom(_1, _repeated_GiveRepUsers_codec);
				break;
			case 24u:
				TodayGainRepCount = _1.ReadInt32();
				break;
			case 34u:
				RecvRepUsers_.AddEntriesFrom(_1, _repeated_RecvRepUsers_codec);
				break;
			case 40u:
				TodayReceiveRepCount = _1.ReadInt32();
				break;
			case 58u:
				if (SetInfo_ == null)
				{
					SetInfo_ = new ProBusinessCardInfoSet();
				}
				_1.ReadMessage(SetInfo_);
				break;
			case 74u:
				if (WordsAuspiciousInfo_ == null)
				{
					WordsAuspiciousInfo_ = new ProWordsAuspiciousInfo();
				}
				_1.ReadMessage(WordsAuspiciousInfo_);
				break;
			case 80u:
				Version = _1.ReadUInt32();
				break;
			case 88u:
			case 90u:
				FriendAidCharIds_.AddEntriesFrom(_1, _repeated_FriendAidCharIds_codec);
				break;
			case 96u:
				FriendAidDailyReputation = _1.ReadInt32();
				break;
			}
		}
	}
}
