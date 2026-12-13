using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PlayCampStageReq : IMessage<PlayCampStageReq>, IMessage, IEquatable<PlayCampStageReq>, IDeepCloneable<PlayCampStageReq>
{
	private static readonly MessageParser<PlayCampStageReq> _parser = new MessageParser<PlayCampStageReq>(() => new PlayCampStageReq());

	private UnknownFieldSet _unknownFields;

	public const int CampStageIdFieldNumber = 1;

	private int CampStageId_;

	[DebuggerNonUserCode]
	public static MessageParser<PlayCampStageReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CampsiteReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CampStageId
	{
		get
		{
			return CampStageId_;
		}
		set
		{
			CampStageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PlayCampStageReq()
	{
	}

	[DebuggerNonUserCode]
	public PlayCampStageReq(PlayCampStageReq _1)
		: this()
	{
		CampStageId_ = _1.CampStageId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PlayCampStageReq Clone()
	{
		return new PlayCampStageReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PlayCampStageReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PlayCampStageReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CampStageId != _1.CampStageId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CampStageId != 0)
		{
			num ^= CampStageId.GetHashCode();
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
		if (CampStageId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CampStageId);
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
		if (CampStageId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CampStageId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PlayCampStageReq _1)
	{
		if (_1 != null)
		{
			if (_1.CampStageId != 0)
			{
				CampStageId = _1.CampStageId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				CampStageId = _1.ReadInt32();
			}
		}
	}
}
