using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeMusicSongCompletedReq : IMessage<HomeMusicSongCompletedReq>, IMessage, IEquatable<HomeMusicSongCompletedReq>, IDeepCloneable<HomeMusicSongCompletedReq>
{
	private static readonly MessageParser<HomeMusicSongCompletedReq> _parser = new MessageParser<HomeMusicSongCompletedReq>(() => new HomeMusicSongCompletedReq());

	private UnknownFieldSet _unknownFields;

	public const int SongPlayResultFieldNumber = 1;

	private ProMusicGameSongPlayResult SongPlayResult_;

	[DebuggerNonUserCode]
	public static MessageParser<HomeMusicSongCompletedReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public HomeMusicSongCompletedReq()
	{
	}

	[DebuggerNonUserCode]
	public HomeMusicSongCompletedReq(HomeMusicSongCompletedReq p1)
		: this()
	{
		SongPlayResult_ = ((p1.SongPlayResult_ != null) ? p1.SongPlayResult_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeMusicSongCompletedReq Clone()
	{
		return new HomeMusicSongCompletedReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HomeMusicSongCompletedReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeMusicSongCompletedReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(SongPlayResult, p1.SongPlayResult))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SongPlayResult_ != null)
		{
			num ^= SongPlayResult.GetHashCode();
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
		if (SongPlayResult_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(SongPlayResult);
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
		if (SongPlayResult_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SongPlayResult);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeMusicSongCompletedReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.SongPlayResult_ != null)
		{
			if (SongPlayResult_ == null)
			{
				SongPlayResult_ = new ProMusicGameSongPlayResult();
			}
			SongPlayResult.MergeFrom(p1.SongPlayResult);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				continue;
			}
			if (SongPlayResult_ == null)
			{
				SongPlayResult_ = new ProMusicGameSongPlayResult();
			}
			p1.ReadMessage(SongPlayResult_);
		}
	}
}
