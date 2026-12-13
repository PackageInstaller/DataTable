using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SetHomeBgmSongAck : IMessage<SetHomeBgmSongAck>, IMessage, IEquatable<SetHomeBgmSongAck>, IDeepCloneable<SetHomeBgmSongAck>
{
	private static readonly MessageParser<SetHomeBgmSongAck> _parser = new MessageParser<SetHomeBgmSongAck>(() => new SetHomeBgmSongAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SongIdFieldNumber = 2;

	private int SongId_;

	[DebuggerNonUserCode]
	public static MessageParser<SetHomeBgmSongAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(39);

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
	public SetHomeBgmSongAck()
	{
	}

	[DebuggerNonUserCode]
	public SetHomeBgmSongAck(SetHomeBgmSongAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SongId_ = _1.SongId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SetHomeBgmSongAck Clone()
	{
		return new SetHomeBgmSongAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SetHomeBgmSongAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SetHomeBgmSongAck _1)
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
		if (SongId != _1.SongId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (SongId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SongId);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(SetHomeBgmSongAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.SongId != 0)
			{
				SongId = _1.SongId;
			}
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				SongId = _1.ReadInt32();
				break;
			}
		}
	}
}
