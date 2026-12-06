using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HNPDBOFHFHA : FNJFJGIKAEC, IMessage<HNPDBOFHFHA>, IMessage, IEquatable<HNPDBOFHFHA>, IDeepCloneable<HNPDBOFHFHA>
{
	private static readonly MessageParser<HNPDBOFHFHA> MMNJJHHIGGP = new MessageParser<HNPDBOFHFHA>(() => new HNPDBOFHFHA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LEHIHKKJPMF = 2;

	private uint NGAHBFFKFFN;

	public const int FDKHLMIMDFN = 3;

	private uint KNMOEHPGIFE;

	public const int IOMNJEMHHCL = 4;

	private uint OHIOGICMEBD;

	public const int OKKDLCDMPNH = 5;

	private uint NGNAHNBJGNG;

	public const int PBPHLOKBNAK = 6;

	private static readonly FieldCodec<uint> NDMCNJMOAIG = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> LIKDOEKGPCA = new RepeatedField<uint>();

	public const int KDNDIOKOEIB = 7;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int NIEKAADMDDK = 8;

	private uint JPIFFBEIPIB;

	public const int AFNICOJLGEH = 9;

	private uint LKNDGNBKFLE;

	public const int DHAEHFAPPHO = 10;

	private uint GICDGECMBGL;

	[DebuggerNonUserCode]
	public static MessageParser<HNPDBOFHFHA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTutorialPageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BNIAEOOOMCP
	{
		get
		{
			return NGAHBFFKFFN;
		}
		set
		{
			NGAHBFFKFFN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PGCPEMEDFHF
	{
		get
		{
			return OHIOGICMEBD;
		}
		set
		{
			OHIOGICMEBD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PLICOCCGIGE
	{
		get
		{
			return NGNAHNBJGNG;
		}
		set
		{
			NGNAHNBJGNG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CBNKKFCMJAI => LIKDOEKGPCA;

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public uint MHNLELMDLHI
	{
		get
		{
			return JPIFFBEIPIB;
		}
		set
		{
			JPIFFBEIPIB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MAFCOOCCNNC
	{
		get
		{
			return LKNDGNBKFLE;
		}
		set
		{
			LKNDGNBKFLE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JAGOHCPKPJK
	{
		get
		{
			return GICDGECMBGL;
		}
		set
		{
			GICDGECMBGL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAILNEKCDKO => BNIAEOOOMCP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint NHGHFOOABHC => PGCPEMEDFHF;

	public uint NEFLNFPCDFO => PLICOCCGIGE;

	public RepeatedField<uint> AEFGIBDDDPM => CBNKKFCMJAI;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public uint LDFDKFBCNIF => MHNLELMDLHI;

	public uint JEILHDJCGGP => MAFCOOCCNNC;

	public uint OPKEALJIEOI => JAGOHCPKPJK;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BNIAEOOOMCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BNIAEOOOMCP);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (PGCPEMEDFHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PGCPEMEDFHF);
		}
		if (PLICOCCGIGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PLICOCCGIGE);
		}
		LIKDOEKGPCA.WriteTo(PIDKCNDGKEF, NDMCNJMOAIG);
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (MHNLELMDLHI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(MHNLELMDLHI);
		}
		if (MAFCOOCCNNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MAFCOOCCNNC);
		}
		if (JAGOHCPKPJK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(JAGOHCPKPJK);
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
				BNIAEOOOMCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PGCPEMEDFHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PLICOCCGIGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				LIKDOEKGPCA.AddEntriesFrom(NJLELAOLJLP, NDMCNJMOAIG);
				break;
			case 58u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 64u:
				MHNLELMDLHI = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				MAFCOOCCNNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				JAGOHCPKPJK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HNPDBOFHFHA()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HNPDBOFHFHA);
	}

	[DebuggerNonUserCode]
	public HNPDBOFHFHA(HNPDBOFHFHA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NGAHBFFKFFN = FAGMGGJEEDO.NGAHBFFKFFN;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		OHIOGICMEBD = FAGMGGJEEDO.OHIOGICMEBD;
		NGNAHNBJGNG = FAGMGGJEEDO.NGNAHNBJGNG;
		LIKDOEKGPCA = FAGMGGJEEDO.LIKDOEKGPCA.Clone();
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		JPIFFBEIPIB = FAGMGGJEEDO.JPIFFBEIPIB;
		LKNDGNBKFLE = FAGMGGJEEDO.LKNDGNBKFLE;
		GICDGECMBGL = FAGMGGJEEDO.GICDGECMBGL;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HNPDBOFHFHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BNIAEOOOMCP != 0)
			{
				BNIAEOOOMCP = FAGMGGJEEDO.BNIAEOOOMCP;
			}
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.PGCPEMEDFHF != 0)
			{
				PGCPEMEDFHF = FAGMGGJEEDO.PGCPEMEDFHF;
			}
			if (FAGMGGJEEDO.PLICOCCGIGE != 0)
			{
				PLICOCCGIGE = FAGMGGJEEDO.PLICOCCGIGE;
			}
			LIKDOEKGPCA.Add(FAGMGGJEEDO.LIKDOEKGPCA);
			CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
			if (FAGMGGJEEDO.MHNLELMDLHI != 0)
			{
				MHNLELMDLHI = FAGMGGJEEDO.MHNLELMDLHI;
			}
			if (FAGMGGJEEDO.MAFCOOCCNNC != 0)
			{
				MAFCOOCCNNC = FAGMGGJEEDO.MAFCOOCCNNC;
			}
			if (FAGMGGJEEDO.JAGOHCPKPJK != 0)
			{
				JAGOHCPKPJK = FAGMGGJEEDO.JAGOHCPKPJK;
			}
		}
	}

	[DebuggerNonUserCode]
	public HNPDBOFHFHA Clone()
	{
		return new HNPDBOFHFHA(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HNPDBOFHFHA FAGMGGJEEDO)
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
		if (BNIAEOOOMCP != FAGMGGJEEDO.BNIAEOOOMCP)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (PGCPEMEDFHF != FAGMGGJEEDO.PGCPEMEDFHF)
		{
			return false;
		}
		if (PLICOCCGIGE != FAGMGGJEEDO.PLICOCCGIGE)
		{
			return false;
		}
		if (!LIKDOEKGPCA.Equals(FAGMGGJEEDO.LIKDOEKGPCA))
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (MHNLELMDLHI != FAGMGGJEEDO.MHNLELMDLHI)
		{
			return false;
		}
		if (MAFCOOCCNNC != FAGMGGJEEDO.MAFCOOCCNNC)
		{
			return false;
		}
		if (JAGOHCPKPJK != FAGMGGJEEDO.JAGOHCPKPJK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BNIAEOOOMCP != 0)
		{
			num ^= BNIAEOOOMCP.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (PGCPEMEDFHF != 0)
		{
			num ^= PGCPEMEDFHF.GetHashCode();
		}
		if (PLICOCCGIGE != 0)
		{
			num ^= PLICOCCGIGE.GetHashCode();
		}
		num ^= LIKDOEKGPCA.GetHashCode();
		num ^= NLDIEBOKMDP.GetHashCode();
		if (MHNLELMDLHI != 0)
		{
			num ^= MHNLELMDLHI.GetHashCode();
		}
		if (MAFCOOCCNNC != 0)
		{
			num ^= MAFCOOCCNNC.GetHashCode();
		}
		if (JAGOHCPKPJK != 0)
		{
			num ^= JAGOHCPKPJK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BNIAEOOOMCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BNIAEOOOMCP);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (PGCPEMEDFHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGCPEMEDFHF);
		}
		if (PLICOCCGIGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLICOCCGIGE);
		}
		num += LIKDOEKGPCA.CalculateSize(NDMCNJMOAIG);
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (MHNLELMDLHI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHNLELMDLHI);
		}
		if (MAFCOOCCNNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAFCOOCCNNC);
		}
		if (JAGOHCPKPJK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JAGOHCPKPJK);
		}
		return num;
	}
}
