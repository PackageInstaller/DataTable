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
	public HomeMusicSongCompletedAck(HomeMusicSongCompletedAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SongPlayResult_ = ((p1.SongPlayResult_ != null) ? p1.SongPlayResult_.Clone() : null);
		BagItems_ = p1.BagItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeMusicSongCompletedAck Clone()
	{
		return new HomeMusicSongCompletedAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HomeMusicSongCompletedAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeMusicSongCompletedAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!object.Equals(SongPlayResult, p1.SongPlayResult))
		{
			return false;
		}
		if (!BagItems_.Equals(p1.BagItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (SongPlayResult_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(SongPlayResult);
		}
		BagItems_.WriteTo(p1, _repeated_BagItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(HomeMusicSongCompletedAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.SongPlayResult_ != null)
		{
			if (SongPlayResult_ == null)
			{
				SongPlayResult_ = new ProMusicGameSongPlayResult();
			}
			SongPlayResult.MergeFrom(p1.SongPlayResult);
		}
		BagItems_.Add(p1.BagItems_);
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
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 18u:
				if (SongPlayResult_ == null)
				{
					SongPlayResult_ = new ProMusicGameSongPlayResult();
				}
				p1.ReadMessage(SongPlayResult_);
				break;
			case 26u:
				BagItems_.AddEntriesFrom(p1, _repeated_BagItems_codec);
				break;
			}
		}
	}
}
