using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RecoverEnergyNtf : IMessage<RecoverEnergyNtf>, IMessage, IEquatable<RecoverEnergyNtf>, IDeepCloneable<RecoverEnergyNtf>
{
	private static readonly MessageParser<RecoverEnergyNtf> _parser = new MessageParser<RecoverEnergyNtf>(() => new RecoverEnergyNtf());

	private UnknownFieldSet _unknownFields;

	public const int EnergyFieldNumber = 1;

	private int Energy_;

	public const int BoxEnergyFieldNumber = 2;

	private int BoxEnergy_;

	public const int FlushTimeFieldNumber = 3;

	private long FlushTime_;

	public const int BoxFlushFieldNumber = 4;

	private bool BoxFlush_;

	[DebuggerNonUserCode]
	public static MessageParser<RecoverEnergyNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BasicReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BoxEnergy
	{
		get
		{
			return BoxEnergy_;
		}
		set
		{
			BoxEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long FlushTime
	{
		get
		{
			return FlushTime_;
		}
		set
		{
			FlushTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool BoxFlush
	{
		get
		{
			return BoxFlush_;
		}
		set
		{
			BoxFlush_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RecoverEnergyNtf()
	{
	}

	[DebuggerNonUserCode]
	public RecoverEnergyNtf(RecoverEnergyNtf p1)
		: this()
	{
		Energy_ = p1.Energy_;
		BoxEnergy_ = p1.BoxEnergy_;
		FlushTime_ = p1.FlushTime_;
		BoxFlush_ = p1.BoxFlush_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RecoverEnergyNtf Clone()
	{
		return new RecoverEnergyNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RecoverEnergyNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(RecoverEnergyNtf p1)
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
		if (BoxEnergy != p1.BoxEnergy)
		{
			return false;
		}
		if (FlushTime != p1.FlushTime)
		{
			return false;
		}
		if (BoxFlush != p1.BoxFlush)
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
		if (BoxEnergy != 0)
		{
			num ^= BoxEnergy.GetHashCode();
		}
		if (FlushTime != 0L)
		{
			num ^= FlushTime.GetHashCode();
		}
		if (BoxFlush)
		{
			num ^= BoxFlush.GetHashCode();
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
			p1.WriteRawTag(8);
			p1.WriteInt32(Energy);
		}
		if (BoxEnergy != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BoxEnergy);
		}
		if (FlushTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(FlushTime);
		}
		if (BoxFlush)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(BoxFlush);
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
		if (BoxEnergy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BoxEnergy);
		}
		if (FlushTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FlushTime);
		}
		if (BoxFlush)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RecoverEnergyNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Energy != 0)
			{
				Energy = p1.Energy;
			}
			if (p1.BoxEnergy != 0)
			{
				BoxEnergy = p1.BoxEnergy;
			}
			if (p1.FlushTime != 0L)
			{
				FlushTime = p1.FlushTime;
			}
			if (p1.BoxFlush)
			{
				BoxFlush = p1.BoxFlush;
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
				Energy = p1.ReadInt32();
				break;
			case 16u:
				BoxEnergy = p1.ReadInt32();
				break;
			case 24u:
				FlushTime = p1.ReadInt64();
				break;
			case 32u:
				BoxFlush = p1.ReadBool();
				break;
			}
		}
	}
}
