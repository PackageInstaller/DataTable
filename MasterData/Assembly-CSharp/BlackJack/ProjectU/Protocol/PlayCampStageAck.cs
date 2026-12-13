using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PlayCampStageAck : IMessage<PlayCampStageAck>, IMessage, IEquatable<PlayCampStageAck>, IDeepCloneable<PlayCampStageAck>
{
	private static readonly MessageParser<PlayCampStageAck> _parser = new MessageParser<PlayCampStageAck>(() => new PlayCampStageAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CampStageIdFieldNumber = 2;

	private int CampStageId_;

	[DebuggerNonUserCode]
	public static MessageParser<PlayCampStageAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CampsiteReflection.Descriptor.MessageTypes.get_Item(5);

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
	public PlayCampStageAck()
	{
	}

	[DebuggerNonUserCode]
	public PlayCampStageAck(PlayCampStageAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CampStageId_ = _1.CampStageId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PlayCampStageAck Clone()
	{
		return new PlayCampStageAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PlayCampStageAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PlayCampStageAck _1)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (CampStageId != 0)
		{
			_1.WriteRawTag(16);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(PlayCampStageAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				CampStageId = _1.ReadInt32();
				break;
			}
		}
	}
}
