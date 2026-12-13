using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DunHuangMuralShareAck : IMessage<DunHuangMuralShareAck>, IMessage, IEquatable<DunHuangMuralShareAck>, IDeepCloneable<DunHuangMuralShareAck>
{
	private static readonly MessageParser<DunHuangMuralShareAck> _parser = new MessageParser<DunHuangMuralShareAck>(() => new DunHuangMuralShareAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int MuralIdFieldNumber = 2;

	private int MuralId_;

	[DebuggerNonUserCode]
	public static MessageParser<DunHuangMuralShareAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DunHuangMuralReflection.Descriptor.MessageTypes.get_Item(6);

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
	public int MuralId
	{
		get
		{
			return MuralId_;
		}
		set
		{
			MuralId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DunHuangMuralShareAck()
	{
	}

	[DebuggerNonUserCode]
	public DunHuangMuralShareAck(DunHuangMuralShareAck _1)
		: this()
	{
		Result_ = _1.Result_;
		MuralId_ = _1.MuralId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DunHuangMuralShareAck Clone()
	{
		return new DunHuangMuralShareAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as DunHuangMuralShareAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(DunHuangMuralShareAck _1)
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
		if (MuralId != _1.MuralId)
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
		if (MuralId != 0)
		{
			num ^= MuralId.GetHashCode();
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
		if (MuralId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MuralId);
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
		if (MuralId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MuralId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DunHuangMuralShareAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.MuralId != 0)
			{
				MuralId = _1.MuralId;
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
				MuralId = _1.ReadInt32();
				break;
			}
		}
	}
}
