using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class EnergyBoxMoveReq : IMessage<EnergyBoxMoveReq>, IMessage, IEquatable<EnergyBoxMoveReq>, IDeepCloneable<EnergyBoxMoveReq>
{
	private static readonly MessageParser<EnergyBoxMoveReq> _parser = new MessageParser<EnergyBoxMoveReq>(() => new EnergyBoxMoveReq());

	private UnknownFieldSet _unknownFields;

	public const int EnergyFieldNumber = 2;

	private int Energy_;

	[DebuggerNonUserCode]
	public static MessageParser<EnergyBoxMoveReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BasicReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Energy
	{
		get
		{
			return Energy_;
		}
		set
		{
			Energy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public EnergyBoxMoveReq()
	{
	}

	[DebuggerNonUserCode]
	public EnergyBoxMoveReq(EnergyBoxMoveReq p1)
		: this()
	{
		Energy_ = p1.Energy_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EnergyBoxMoveReq Clone()
	{
		return new EnergyBoxMoveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EnergyBoxMoveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(EnergyBoxMoveReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Energy != p1.Energy)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Energy != 0)
		{
			num ^= Energy.GetHashCode();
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
		if (Energy != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Energy);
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
		if (Energy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Energy);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EnergyBoxMoveReq p1)
	{
		if (p1 != null)
		{
			if (p1.Energy != 0)
			{
				Energy = p1.Energy;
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
			if (num != 16)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Energy = p1.ReadInt32();
			}
		}
	}
}
