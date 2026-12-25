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
	public DunHuangMuralShareReq(DunHuangMuralShareReq p1)
		: this()
	{
		MuralId_ = p1.MuralId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DunHuangMuralShareReq Clone()
	{
		return new DunHuangMuralShareReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DunHuangMuralShareReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(DunHuangMuralShareReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (MuralId != 0)
		{
			p1.WriteRawTag(8);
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
	public void MergeFrom(DunHuangMuralShareReq p1)
	{
		if (p1 != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				MuralId = p1.ReadInt32();
			}
		}
	}
}
