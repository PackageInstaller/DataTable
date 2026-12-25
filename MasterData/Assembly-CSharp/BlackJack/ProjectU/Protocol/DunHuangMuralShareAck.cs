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
	public DunHuangMuralShareAck(DunHuangMuralShareAck p1)
		: this()
	{
		Result_ = p1.Result_;
		MuralId_ = p1.MuralId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DunHuangMuralShareAck Clone()
	{
		return new DunHuangMuralShareAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DunHuangMuralShareAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(DunHuangMuralShareAck p1)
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
		if (MuralId != p1.MuralId)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (MuralId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MuralId);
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
	public void MergeFrom(DunHuangMuralShareAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.MuralId != 0)
			{
				MuralId = p1.MuralId;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				MuralId = p1.ReadInt32();
				break;
			}
		}
	}
}
