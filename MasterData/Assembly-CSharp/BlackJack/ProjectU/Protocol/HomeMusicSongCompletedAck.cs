using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeMusicSongCompletedAck : IMessage<HomeMusicSongCompletedAck>, IMessage, IEquatable<HomeMusicSongCompletedAck>, IDeepCloneable<HomeMusicSongCompletedAck>
{
	private static readonly MessageParser<HomeMusicSongCompletedAck> _parser = new MessageParser<HomeMusicSongCompletedAck>(() => new HomeMusicSongCompletedAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SongPlayResultFieldNumber = 2;

	private ProMusicGameSongPlayResult SongPlayResult_;

	public const int BagItemsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_BagItems_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> BagItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<HomeMusicSongCompletedAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(37);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProMusicGameSongPlayResult SongPlayResult
	{
		get
		{
			return SongPlayResult_;
		}
		set
		{
			SongPlayResult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> BagItems => BagItems_;

	[DebuggerNonUserCode]
	public HomeMusicSongCompletedAck()
	{
	}

	[DebuggerNonUserCode]
	public HomeMusicSongCompletedAck(HomeMusicSongCompletedAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SongPlayResult_ = ((_1.SongPlayResult_ != null) ? _1.SongPlayResult_.Clone() : null);
		BagItems_ = _1.BagItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeMusicSongCompletedAck Clone()
	{
		return new HomeMusicSongCompletedAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HomeMusicSongCompletedAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeMusicSongCompletedAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!object.Equals(SongPlayResult, _1.SongPlayResult))
		{
			return false;
		}
		if (!BagItems_.Equals(_1.BagItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (SongPlayResult_ != null)
		{
			num ^= SongPlayResult.GetHashCode();
		}
		num ^= BagItems_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (SongPlayResult_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(SongPlayResult);
		}
		BagItems_.WriteTo(_1, _repeated_BagItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (SongPlayResult_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SongPlayResult);
		}
		num += BagItems_.CalculateSize(_repeated_BagItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeMusicSongCompletedAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.SongPlayResult_ != null)
		{
			if (SongPlayResult_ == null)
			{
				SongPlayResult_ = new ProMusicGameSongPlayResult();
			}
			SongPlayResult.MergeFrom(_1.SongPlayResult);
		}
		BagItems_.Add(_1.BagItems_);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				if (SongPlayResult_ == null)
				{
					SongPlayResult_ = new ProMusicGameSongPlayResult();
				}
				_1.ReadMessage(SongPlayResult_);
				break;
			case 26u:
				BagItems_.AddEntriesFrom(_1, _repeated_BagItems_codec);
				break;
			}
		}
	}
}
