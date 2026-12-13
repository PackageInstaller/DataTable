using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CampMusicSelectReq : IMessage<CampMusicSelectReq>, IMessage, IEquatable<CampMusicSelectReq>, IDeepCloneable<CampMusicSelectReq>
{
	private static readonly MessageParser<CampMusicSelectReq> _parser = new MessageParser<CampMusicSelectReq>(() => new CampMusicSelectReq());

	private UnknownFieldSet _unknownFields;

	public const int MusicIdFieldNumber = 2;

	private int MusicId_;

	[DebuggerNonUserCode]
	public static MessageParser<CampMusicSelectReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CampsiteReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MusicId
	{
		get
		{
			return MusicId_;
		}
		set
		{
			MusicId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CampMusicSelectReq()
	{
	}

	[DebuggerNonUserCode]
	public CampMusicSelectReq(CampMusicSelectReq _1)
		: this()
	{
		MusicId_ = _1.MusicId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CampMusicSelectReq Clone()
	{
		return new CampMusicSelectReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CampMusicSelectReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CampMusicSelectReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MusicId != _1.MusicId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MusicId != 0)
		{
			num ^= MusicId.GetHashCode();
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
		if (MusicId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MusicId);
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
		if (MusicId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MusicId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CampMusicSelectReq _1)
	{
		if (_1 != null)
		{
			if (_1.MusicId != 0)
			{
				MusicId = _1.MusicId;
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
			if (num != 16)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				MusicId = _1.ReadInt32();
			}
		}
	}
}
