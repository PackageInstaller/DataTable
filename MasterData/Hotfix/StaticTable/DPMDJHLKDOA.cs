using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DPMDJHLKDOA : FNJFJGIKAEC, IMessage<DPMDJHLKDOA>, IMessage, IEquatable<DPMDJHLKDOA>, IDeepCloneable<DPMDJHLKDOA>
{
	private static readonly MessageParser<DPMDJHLKDOA> MMNJJHHIGGP = new MessageParser<DPMDJHLKDOA>(() => new DPMDJHLKDOA());

	public const int KFDMBOGKPAG = 1;

	private uint FLBKMPHKMMK;

	public const int PJLMAJGEINJ = 2;

	private uint PBIALDGMPLL;

	public const int PBMMOKANJHG = 3;

	private uint GFCAJMMGKMN;

	public const int EPDOIEHAKFP = 4;

	private uint OEKPOPHDAHC;

	public const int CKFMGBNKHMA = 5;

	private static readonly FieldCodec<uint> MEJECLDCCKD = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> CNCPBPFBHBF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DPMDJHLKDOA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimNpcGroupReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OCIDOHDCKOC
	{
		get
		{
			return FLBKMPHKMMK;
		}
		set
		{
			FLBKMPHKMMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMCOCAGDKGL
	{
		get
		{
			return PBIALDGMPLL;
		}
		set
		{
			PBIALDGMPLL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PEENLNEJJGE
	{
		get
		{
			return GFCAJMMGKMN;
		}
		set
		{
			GFCAJMMGKMN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OGIEFFNPMDI
	{
		get
		{
			return OEKPOPHDAHC;
		}
		set
		{
			OEKPOPHDAHC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MMNEKIJAIEB => CNCPBPFBHBF;

	public uint HBAJGBJBAAD => OCIDOHDCKOC;

	public uint LLKNGBGOFJB => OMCOCAGDKGL;

	public uint OGHHMAGPIJG => PEENLNEJJGE;

	public uint BKKGBPLCLMI => OGIEFFNPMDI;

	public RepeatedField<uint> JDFPHJGPKGM => MMNEKIJAIEB;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OCIDOHDCKOC != 0)
		{
			num ^= OCIDOHDCKOC.GetHashCode();
		}
		if (OMCOCAGDKGL != 0)
		{
			num ^= OMCOCAGDKGL.GetHashCode();
		}
		if (PEENLNEJJGE != 0)
		{
			num ^= PEENLNEJJGE.GetHashCode();
		}
		if (OGIEFFNPMDI != 0)
		{
			num ^= OGIEFFNPMDI.GetHashCode();
		}
		return num ^ CNCPBPFBHBF.GetHashCode();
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
				OCIDOHDCKOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OMCOCAGDKGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PEENLNEJJGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OGIEFFNPMDI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				CNCPBPFBHBF.AddEntriesFrom(NJLELAOLJLP, MEJECLDCCKD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DPMDJHLKDOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OCIDOHDCKOC != 0)
			{
				OCIDOHDCKOC = FAGMGGJEEDO.OCIDOHDCKOC;
			}
			if (FAGMGGJEEDO.OMCOCAGDKGL != 0)
			{
				OMCOCAGDKGL = FAGMGGJEEDO.OMCOCAGDKGL;
			}
			if (FAGMGGJEEDO.PEENLNEJJGE != 0)
			{
				PEENLNEJJGE = FAGMGGJEEDO.PEENLNEJJGE;
			}
			if (FAGMGGJEEDO.OGIEFFNPMDI != 0)
			{
				OGIEFFNPMDI = FAGMGGJEEDO.OGIEFFNPMDI;
			}
			CNCPBPFBHBF.Add(FAGMGGJEEDO.CNCPBPFBHBF);
		}
	}

	[DebuggerNonUserCode]
	public DPMDJHLKDOA Clone()
	{
		return new DPMDJHLKDOA(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OCIDOHDCKOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCIDOHDCKOC);
		}
		if (OMCOCAGDKGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMCOCAGDKGL);
		}
		if (PEENLNEJJGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PEENLNEJJGE);
		}
		if (OGIEFFNPMDI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGIEFFNPMDI);
		}
		return num + CNCPBPFBHBF.CalculateSize(MEJECLDCCKD);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DPMDJHLKDOA);
	}

	public override long GetID()
	{
		return OCIDOHDCKOC;
	}

	[DebuggerNonUserCode]
	public DPMDJHLKDOA(DPMDJHLKDOA FAGMGGJEEDO)
		: this()
	{
		FLBKMPHKMMK = FAGMGGJEEDO.FLBKMPHKMMK;
		PBIALDGMPLL = FAGMGGJEEDO.PBIALDGMPLL;
		GFCAJMMGKMN = FAGMGGJEEDO.GFCAJMMGKMN;
		OEKPOPHDAHC = FAGMGGJEEDO.OEKPOPHDAHC;
		CNCPBPFBHBF = FAGMGGJEEDO.CNCPBPFBHBF.Clone();
	}

	[DebuggerNonUserCode]
	public DPMDJHLKDOA()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OCIDOHDCKOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OCIDOHDCKOC);
		}
		if (OMCOCAGDKGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMCOCAGDKGL);
		}
		if (PEENLNEJJGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PEENLNEJJGE);
		}
		if (OGIEFFNPMDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OGIEFFNPMDI);
		}
		CNCPBPFBHBF.WriteTo(PIDKCNDGKEF, MEJECLDCCKD);
	}

	[DebuggerNonUserCode]
	public bool Equals(DPMDJHLKDOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OCIDOHDCKOC != FAGMGGJEEDO.OCIDOHDCKOC)
		{
			return false;
		}
		if (OMCOCAGDKGL != FAGMGGJEEDO.OMCOCAGDKGL)
		{
			return false;
		}
		if (PEENLNEJJGE != FAGMGGJEEDO.PEENLNEJJGE)
		{
			return false;
		}
		if (OGIEFFNPMDI != FAGMGGJEEDO.OGIEFFNPMDI)
		{
			return false;
		}
		if (!CNCPBPFBHBF.Equals(FAGMGGJEEDO.CNCPBPFBHBF))
		{
			return false;
		}
		return true;
	}
}
