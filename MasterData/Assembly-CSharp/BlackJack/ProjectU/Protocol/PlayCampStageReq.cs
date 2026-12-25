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
	public PlayCampStageReq(PlayCampStageReq p1)
		: this()
	{
		CampStageId_ = p1.CampStageId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PlayCampStageReq Clone()
	{
		return new PlayCampStageReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PlayCampStageReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PlayCampStageReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CampStageId != p1.CampStageId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CampStageId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CampStageId);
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
	public void MergeFrom(PlayCampStageReq p1)
	{
		if (p1 != null)
		{
			if (p1.CampStageId != 0)
			{
				CampStageId = p1.CampStageId;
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
				CampStageId = p1.ReadInt32();
			}
		}
	}
}
