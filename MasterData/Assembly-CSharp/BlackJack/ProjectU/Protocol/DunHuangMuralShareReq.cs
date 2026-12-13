using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DunHuangMuralShareReq : IMessage<DunHuangMuralShareReq>, IMessage, IEquatable<DunHuangMuralShareReq>, IDeepCloneable<DunHuangMuralShareReq>
{
	private static readonly MessageParser<DunHuangMuralShareReq> _parser = new MessageParser<DunHuangMuralShareReq>(() => new DunHuangMuralShareReq());

	private UnknownFieldSet _unknownFields;

	public const int MuralIdFieldNumber = 1;

	private int MuralId_;

	[DebuggerNonUserCode]
	public static MessageParser<DunHuangMuralShareReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DunHuangMuralReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public DunHuangMuralShareReq()
	{
	}

	[DebuggerNonUserCode]
	public DunHuangMuralShareReq(DunHuangMuralShareReq _1)
		: this()
	{
		MuralId_ = _1.MuralId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DunHuangMuralShareReq Clone()
	{
		return new DunHuangMuralShareReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as DunHuangMuralShareReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(DunHuangMuralShareReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (MuralId != 0)
		{
			_1.WriteRawTag(8);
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
	public void MergeFrom(DunHuangMuralShareReq _1)
	{
		if (_1 != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				MuralId = _1.ReadInt32();
			}
		}
	}
}
