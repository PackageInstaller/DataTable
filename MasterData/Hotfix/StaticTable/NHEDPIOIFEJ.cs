using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NHEDPIOIFEJ : FNJFJGIKAEC, IMessage<NHEDPIOIFEJ>, IMessage, IEquatable<NHEDPIOIFEJ>, IDeepCloneable<NHEDPIOIFEJ>
{
	private static readonly MessageParser<NHEDPIOIFEJ> MMNJJHHIGGP = new MessageParser<NHEDPIOIFEJ>(() => new NHEDPIOIFEJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DPHPDACKKIH = 2;

	private static readonly FieldCodec<uint> GPHMKKJCKIK = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FCDKPFHPLFB = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NHEDPIOIFEJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEndgameEffectRequireReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MGJAMDDAFCM => FCDKPFHPLFB;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> JAAMHKCHIEB => MGJAMDDAFCM;

	[DebuggerNonUserCode]
	public bool Equals(NHEDPIOIFEJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!FCDKPFHPLFB.Equals(FAGMGGJEEDO.FCDKPFHPLFB))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				FCDKPFHPLFB.AddEntriesFrom(NJLELAOLJLP, GPHMKKJCKIK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + FCDKPFHPLFB.CalculateSize(GPHMKKJCKIK);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ FCDKPFHPLFB.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NHEDPIOIFEJ);
	}

	[DebuggerNonUserCode]
	public NHEDPIOIFEJ(NHEDPIOIFEJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FCDKPFHPLFB = FAGMGGJEEDO.FCDKPFHPLFB.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NHEDPIOIFEJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			FCDKPFHPLFB.Add(FAGMGGJEEDO.FCDKPFHPLFB);
		}
	}

	[DebuggerNonUserCode]
	public NHEDPIOIFEJ()
	{
	}

	[DebuggerNonUserCode]
	public NHEDPIOIFEJ Clone()
	{
		return new NHEDPIOIFEJ(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		FCDKPFHPLFB.WriteTo(PIDKCNDGKEF, GPHMKKJCKIK);
	}
}
