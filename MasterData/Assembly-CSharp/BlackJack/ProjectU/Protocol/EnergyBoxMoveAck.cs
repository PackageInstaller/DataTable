using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class EnergyBoxMoveAck : IMessage<EnergyBoxMoveAck>, IMessage, IEquatable<EnergyBoxMoveAck>, IDeepCloneable<EnergyBoxMoveAck>
{
	private static readonly MessageParser<EnergyBoxMoveAck> _parser = new MessageParser<EnergyBoxMoveAck>(() => new EnergyBoxMoveAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EnergyFieldNumber = 2;

	private int Energy_;

	[DebuggerNonUserCode]
	public static MessageParser<EnergyBoxMoveAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BasicReflection.Descriptor.MessageTypes.get_Item(5);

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
	public EnergyBoxMoveAck()
	{
	}

	[DebuggerNonUserCode]
	public EnergyBoxMoveAck(EnergyBoxMoveAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Energy_ = p1.Energy_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EnergyBoxMoveAck Clone()
	{
		return new EnergyBoxMoveAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EnergyBoxMoveAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(EnergyBoxMoveAck p1)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(EnergyBoxMoveAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				Energy = p1.ReadInt32();
				break;
			}
		}
	}
}
