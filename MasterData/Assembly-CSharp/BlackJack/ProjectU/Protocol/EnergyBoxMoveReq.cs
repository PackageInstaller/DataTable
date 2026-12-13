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
	public EnergyBoxMoveReq(EnergyBoxMoveReq _1)
		: this()
	{
		Energy_ = _1.Energy_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EnergyBoxMoveReq Clone()
	{
		return new EnergyBoxMoveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as EnergyBoxMoveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(EnergyBoxMoveReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Energy != _1.Energy)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Energy != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Energy);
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
	public void MergeFrom(EnergyBoxMoveReq _1)
	{
		if (_1 != null)
		{
			if (_1.Energy != 0)
			{
				Energy = _1.Energy;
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
				Energy = _1.ReadInt32();
			}
		}
	}
}
