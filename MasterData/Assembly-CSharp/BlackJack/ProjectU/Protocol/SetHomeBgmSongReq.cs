using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SetHomeBgmSongReq : IMessage<SetHomeBgmSongReq>, IMessage, IEquatable<SetHomeBgmSongReq>, IDeepCloneable<SetHomeBgmSongReq>
{
	private static readonly MessageParser<SetHomeBgmSongReq> _parser = new MessageParser<SetHomeBgmSongReq>(() => new SetHomeBgmSongReq());

	private UnknownFieldSet _unknownFields;

	public const int SongIdFieldNumber = 1;

	private int SongId_;

	[DebuggerNonUserCode]
	public static MessageParser<SetHomeBgmSongReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(38);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SongId
	{
		get
		{
			return SongId_;
		}
		set
		{
			SongId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SetHomeBgmSongReq()
	{
	}

	[DebuggerNonUserCode]
	public SetHomeBgmSongReq(SetHomeBgmSongReq p1)
		: this()
	{
		SongId_ = p1.SongId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SetHomeBgmSongReq Clone()
	{
		return new SetHomeBgmSongReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SetHomeBgmSongReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SetHomeBgmSongReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SongId != p1.SongId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SongId != 0)
		{
			num ^= SongId.GetHashCode();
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
		if (SongId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SongId);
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
		if (SongId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SongId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SetHomeBgmSongReq p1)
	{
		if (p1 != null)
		{
			if (p1.SongId != 0)
			{
				SongId = p1.SongId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				SongId = p1.ReadInt32();
			}
		}
	}
}
