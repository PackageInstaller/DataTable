using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AIDKCKHFICG : FNJFJGIKAEC, IMessage<AIDKCKHFICG>, IMessage, IEquatable<AIDKCKHFICG>, IDeepCloneable<AIDKCKHFICG>
{
	private static readonly MessageParser<AIDKCKHFICG> MMNJJHHIGGP = new MessageParser<AIDKCKHFICG>(() => new AIDKCKHFICG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PKPPOMKNFFF = 2;

	private uint OPLGOHKIHLO;

	public const int NLIILLKDFIN = 3;

	private uint DOCKOGMADCI;

	public const int HOMEFHENGDO = 4;

	private uint PEDFEGBHNAP;

	public const int NICDHGDHEMB = 5;

	private static readonly FieldCodec<uint> CLKGMENKNHH = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> DKNCILNIILM = new RepeatedField<uint>();

	public const int PMMEHNFNKFM = 6;

	private uint BFFCAJPHALA;

	public const int CFLDEFECDNE = 7;

	private uint CGMGGKHNBND;

	public const int OGJFHLDBBHI = 8;

	private uint NPBNFFMBCLN;

	public const int MJBPDGNDJGN = 9;

	private uint HEGLOHLJPIK;

	[DebuggerNonUserCode]
	public static MessageParser<AIDKCKHFICG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootEnemyWaveReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint EJPFKIGEEMB
	{
		get
		{
			return OPLGOHKIHLO;
		}
		set
		{
			OPLGOHKIHLO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OGFJJJNPFAM
	{
		get
		{
			return DOCKOGMADCI;
		}
		set
		{
			DOCKOGMADCI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IMDAFIHCABG
	{
		get
		{
			return PEDFEGBHNAP;
		}
		set
		{
			PEDFEGBHNAP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IAGACIPGBOG => DKNCILNIILM;

	[DebuggerNonUserCode]
	public uint HDEKOGOEOCI
	{
		get
		{
			return BFFCAJPHALA;
		}
		set
		{
			BFFCAJPHALA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ABEHCPCHJPL
	{
		get
		{
			return CGMGGKHNBND;
		}
		set
		{
			CGMGGKHNBND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CEAJJODLBHJ
	{
		get
		{
			return NPBNFFMBCLN;
		}
		set
		{
			NPBNFFMBCLN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CEHCLFNIAGB
	{
		get
		{
			return HEGLOHLJPIK;
		}
		set
		{
			HEGLOHLJPIK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NKNBAJFDPFG => EJPFKIGEEMB;

	public uint FFBGDDEKOBN => OGFJJJNPFAM;

	public uint KJBEAKADLPP => IMDAFIHCABG;

	public RepeatedField<uint> HHMNMMHHNJI => IAGACIPGBOG;

	public uint DCLBCEMNHKI => HDEKOGOEOCI;

	public uint OPDKCLAGBJJ => ABEHCPCHJPL;

	public uint KJCNPPKAHFO => CEAJJODLBHJ;

	public uint DJDIEELCCBG => CEHCLFNIAGB;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(AIDKCKHFICG FAGMGGJEEDO)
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
		if (EJPFKIGEEMB != FAGMGGJEEDO.EJPFKIGEEMB)
		{
			return false;
		}
		if (OGFJJJNPFAM != FAGMGGJEEDO.OGFJJJNPFAM)
		{
			return false;
		}
		if (IMDAFIHCABG != FAGMGGJEEDO.IMDAFIHCABG)
		{
			return false;
		}
		if (!DKNCILNIILM.Equals(FAGMGGJEEDO.DKNCILNIILM))
		{
			return false;
		}
		if (HDEKOGOEOCI != FAGMGGJEEDO.HDEKOGOEOCI)
		{
			return false;
		}
		if (ABEHCPCHJPL != FAGMGGJEEDO.ABEHCPCHJPL)
		{
			return false;
		}
		if (CEAJJODLBHJ != FAGMGGJEEDO.CEAJJODLBHJ)
		{
			return false;
		}
		if (CEHCLFNIAGB != FAGMGGJEEDO.CEHCLFNIAGB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public AIDKCKHFICG(AIDKCKHFICG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OPLGOHKIHLO = FAGMGGJEEDO.OPLGOHKIHLO;
		DOCKOGMADCI = FAGMGGJEEDO.DOCKOGMADCI;
		PEDFEGBHNAP = FAGMGGJEEDO.PEDFEGBHNAP;
		DKNCILNIILM = FAGMGGJEEDO.DKNCILNIILM.Clone();
		BFFCAJPHALA = FAGMGGJEEDO.BFFCAJPHALA;
		CGMGGKHNBND = FAGMGGJEEDO.CGMGGKHNBND;
		NPBNFFMBCLN = FAGMGGJEEDO.NPBNFFMBCLN;
		HEGLOHLJPIK = FAGMGGJEEDO.HEGLOHLJPIK;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AIDKCKHFICG);
	}

	[DebuggerNonUserCode]
	public AIDKCKHFICG Clone()
	{
		return new AIDKCKHFICG(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (EJPFKIGEEMB != 0)
		{
			num ^= EJPFKIGEEMB.GetHashCode();
		}
		if (OGFJJJNPFAM != 0)
		{
			num ^= OGFJJJNPFAM.GetHashCode();
		}
		if (IMDAFIHCABG != 0)
		{
			num ^= IMDAFIHCABG.GetHashCode();
		}
		num ^= DKNCILNIILM.GetHashCode();
		if (HDEKOGOEOCI != 0)
		{
			num ^= HDEKOGOEOCI.GetHashCode();
		}
		if (ABEHCPCHJPL != 0)
		{
			num ^= ABEHCPCHJPL.GetHashCode();
		}
		if (CEAJJODLBHJ != 0)
		{
			num ^= CEAJJODLBHJ.GetHashCode();
		}
		if (CEHCLFNIAGB != 0)
		{
			num ^= CEHCLFNIAGB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EJPFKIGEEMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EJPFKIGEEMB);
		}
		if (OGFJJJNPFAM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OGFJJJNPFAM);
		}
		if (IMDAFIHCABG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IMDAFIHCABG);
		}
		DKNCILNIILM.WriteTo(PIDKCNDGKEF, CLKGMENKNHH);
		if (HDEKOGOEOCI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HDEKOGOEOCI);
		}
		if (ABEHCPCHJPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(ABEHCPCHJPL);
		}
		if (CEAJJODLBHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CEAJJODLBHJ);
		}
		if (CEHCLFNIAGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(CEHCLFNIAGB);
		}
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
				EJPFKIGEEMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OGFJJJNPFAM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IMDAFIHCABG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				DKNCILNIILM.AddEntriesFrom(NJLELAOLJLP, CLKGMENKNHH);
				break;
			case 48u:
				HDEKOGOEOCI = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				ABEHCPCHJPL = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CEAJJODLBHJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				CEHCLFNIAGB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AIDKCKHFICG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.EJPFKIGEEMB != 0)
			{
				EJPFKIGEEMB = FAGMGGJEEDO.EJPFKIGEEMB;
			}
			if (FAGMGGJEEDO.OGFJJJNPFAM != 0)
			{
				OGFJJJNPFAM = FAGMGGJEEDO.OGFJJJNPFAM;
			}
			if (FAGMGGJEEDO.IMDAFIHCABG != 0)
			{
				IMDAFIHCABG = FAGMGGJEEDO.IMDAFIHCABG;
			}
			DKNCILNIILM.Add(FAGMGGJEEDO.DKNCILNIILM);
			if (FAGMGGJEEDO.HDEKOGOEOCI != 0)
			{
				HDEKOGOEOCI = FAGMGGJEEDO.HDEKOGOEOCI;
			}
			if (FAGMGGJEEDO.ABEHCPCHJPL != 0)
			{
				ABEHCPCHJPL = FAGMGGJEEDO.ABEHCPCHJPL;
			}
			if (FAGMGGJEEDO.CEAJJODLBHJ != 0)
			{
				CEAJJODLBHJ = FAGMGGJEEDO.CEAJJODLBHJ;
			}
			if (FAGMGGJEEDO.CEHCLFNIAGB != 0)
			{
				CEHCLFNIAGB = FAGMGGJEEDO.CEHCLFNIAGB;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AIDKCKHFICG()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EJPFKIGEEMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJPFKIGEEMB);
		}
		if (OGFJJJNPFAM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGFJJJNPFAM);
		}
		if (IMDAFIHCABG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IMDAFIHCABG);
		}
		num += DKNCILNIILM.CalculateSize(CLKGMENKNHH);
		if (HDEKOGOEOCI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDEKOGOEOCI);
		}
		if (ABEHCPCHJPL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABEHCPCHJPL);
		}
		if (CEAJJODLBHJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CEAJJODLBHJ);
		}
		if (CEHCLFNIAGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CEHCLFNIAGB);
		}
		return num;
	}
}
