using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OBNDPEFMLBD : FNJFJGIKAEC, IMessage<OBNDPEFMLBD>, IMessage, IEquatable<OBNDPEFMLBD>, IDeepCloneable<OBNDPEFMLBD>
{
	private static readonly MessageParser<OBNDPEFMLBD> MMNJJHHIGGP = new MessageParser<OBNDPEFMLBD>(() => new OBNDPEFMLBD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CIKOAENOIOH = 2;

	private uint LPHKOCBGCGP;

	public const int HGNFHOOFGMD = 3;

	private uint MHGLGBAJKOK;

	public const int GNELLPLPLBM = 4;

	private string DKELCPKDLGN = "";

	public const int BKPHLGDFPCH = 5;

	private uint MJJOHABAGBH;

	public const int GGOECJMOCLC = 6;

	private string BIEBIKNGKIC = "";

	public const int GKNCAOPKFJO = 7;

	private static readonly FieldCodec<uint> IAGFDLKGNPB = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> IJNNICBNLPD = new RepeatedField<uint>();

	public const int OOFDCHIFOCD = 8;

	private static readonly FieldCodec<uint> NJCLMDBFFMP = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> GKDMEOHIINE = new RepeatedField<uint>();

	public const int LMFPDKPFDDH = 9;

	private uint AFBGGGBJHFI;

	public const int DAJLKPONPGN = 10;

	private JPKBLHJDOAI AMNGCHKIANK;

	public const int AGDCLAEKOIO = 11;

	private static readonly MapField<uint, string>.Codec NMDNFKFHILJ = new MapField<uint, string>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForString(18u), 90u);

	private readonly MapField<uint, string> MNHCOBJMGEG = new MapField<uint, string>();

	[DebuggerNonUserCode]
	public static MessageParser<OBNDPEFMLBD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatResourceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CHBAMDHCILF
	{
		get
		{
			return LPHKOCBGCGP;
		}
		set
		{
			LPHKOCBGCGP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GHNANCLMLEJ
	{
		get
		{
			return MHGLGBAJKOK;
		}
		set
		{
			MHGLGBAJKOK = value;
		}
	}

	[DebuggerNonUserCode]
	public string HMOIJPPIBKP
	{
		get
		{
			return DKELCPKDLGN;
		}
		set
		{
			DKELCPKDLGN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint LBMALCOBPLO
	{
		get
		{
			return MJJOHABAGBH;
		}
		set
		{
			MJJOHABAGBH = value;
		}
	}

	[DebuggerNonUserCode]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PGNLJDNCPHC => IJNNICBNLPD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> HJLBMMGNPEK => GKDMEOHIINE;

	[DebuggerNonUserCode]
	public uint EPPPNGBJNCB
	{
		get
		{
			return AFBGGGBJHFI;
		}
		set
		{
			AFBGGGBJHFI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI EGKLGCFOBFP
	{
		get
		{
			return AMNGCHKIANK;
		}
		set
		{
			AMNGCHKIANK = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, string> FNJIPKNEBOI => MNHCOBJMGEG;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ADJBNPIFEKD => CHBAMDHCILF;

	public uint BNALPFJKOHN => GHNANCLMLEJ;

	public string JILCDOAIGOG => HMOIJPPIBKP;

	public uint DOOMPPCCIDO => LBMALCOBPLO;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<uint> JBHBOPPCCAK => PGNLJDNCPHC;

	public RepeatedField<uint> FEPOHKFJMDL => HJLBMMGNPEK;

	public uint AEJEPEGJHDM => EPPPNGBJNCB;

	public JPKBLHJDOAI CIMGLNJOAAB => EGKLGCFOBFP;

	public MapField<uint, string> IBDBEHLEHAC => FNJIPKNEBOI;

	[DebuggerNonUserCode]
	public bool Equals(OBNDPEFMLBD FAGMGGJEEDO)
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
		if (CHBAMDHCILF != FAGMGGJEEDO.CHBAMDHCILF)
		{
			return false;
		}
		if (GHNANCLMLEJ != FAGMGGJEEDO.GHNANCLMLEJ)
		{
			return false;
		}
		if (HMOIJPPIBKP != FAGMGGJEEDO.HMOIJPPIBKP)
		{
			return false;
		}
		if (LBMALCOBPLO != FAGMGGJEEDO.LBMALCOBPLO)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (!IJNNICBNLPD.Equals(FAGMGGJEEDO.IJNNICBNLPD))
		{
			return false;
		}
		if (!GKDMEOHIINE.Equals(FAGMGGJEEDO.GKDMEOHIINE))
		{
			return false;
		}
		if (EPPPNGBJNCB != FAGMGGJEEDO.EPPPNGBJNCB)
		{
			return false;
		}
		if (!object.Equals(EGKLGCFOBFP, FAGMGGJEEDO.EGKLGCFOBFP))
		{
			return false;
		}
		if (!FNJIPKNEBOI.Equals(FAGMGGJEEDO.FNJIPKNEBOI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OBNDPEFMLBD()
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
		if (CHBAMDHCILF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CHBAMDHCILF);
		}
		if (GHNANCLMLEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GHNANCLMLEJ);
		}
		if (HMOIJPPIBKP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HMOIJPPIBKP);
		}
		if (LBMALCOBPLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBMALCOBPLO);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		num += IJNNICBNLPD.CalculateSize(IAGFDLKGNPB);
		num += GKDMEOHIINE.CalculateSize(NJCLMDBFFMP);
		if (EPPPNGBJNCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EPPPNGBJNCB);
		}
		if (AMNGCHKIANK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EGKLGCFOBFP);
		}
		return num + MNHCOBJMGEG.CalculateSize(NMDNFKFHILJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CHBAMDHCILF != 0)
		{
			num ^= CHBAMDHCILF.GetHashCode();
		}
		if (GHNANCLMLEJ != 0)
		{
			num ^= GHNANCLMLEJ.GetHashCode();
		}
		if (HMOIJPPIBKP.Length != 0)
		{
			num ^= HMOIJPPIBKP.GetHashCode();
		}
		if (LBMALCOBPLO != 0)
		{
			num ^= LBMALCOBPLO.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= IJNNICBNLPD.GetHashCode();
		num ^= GKDMEOHIINE.GetHashCode();
		if (EPPPNGBJNCB != 0)
		{
			num ^= EPPPNGBJNCB.GetHashCode();
		}
		if (AMNGCHKIANK != null)
		{
			num ^= EGKLGCFOBFP.GetHashCode();
		}
		return num ^ FNJIPKNEBOI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OBNDPEFMLBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CHBAMDHCILF != 0)
		{
			CHBAMDHCILF = FAGMGGJEEDO.CHBAMDHCILF;
		}
		if (FAGMGGJEEDO.GHNANCLMLEJ != 0)
		{
			GHNANCLMLEJ = FAGMGGJEEDO.GHNANCLMLEJ;
		}
		if (FAGMGGJEEDO.HMOIJPPIBKP.Length != 0)
		{
			HMOIJPPIBKP = FAGMGGJEEDO.HMOIJPPIBKP;
		}
		if (FAGMGGJEEDO.LBMALCOBPLO != 0)
		{
			LBMALCOBPLO = FAGMGGJEEDO.LBMALCOBPLO;
		}
		if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
		{
			MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
		}
		IJNNICBNLPD.Add(FAGMGGJEEDO.IJNNICBNLPD);
		GKDMEOHIINE.Add(FAGMGGJEEDO.GKDMEOHIINE);
		if (FAGMGGJEEDO.EPPPNGBJNCB != 0)
		{
			EPPPNGBJNCB = FAGMGGJEEDO.EPPPNGBJNCB;
		}
		if (FAGMGGJEEDO.AMNGCHKIANK != null)
		{
			if (AMNGCHKIANK == null)
			{
				AMNGCHKIANK = new JPKBLHJDOAI();
			}
			EGKLGCFOBFP.MergeFrom(FAGMGGJEEDO.EGKLGCFOBFP);
		}
		MNHCOBJMGEG.Add(FAGMGGJEEDO.MNHCOBJMGEG);
	}

	[DebuggerNonUserCode]
	public OBNDPEFMLBD Clone()
	{
		return new OBNDPEFMLBD(this);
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
				CHBAMDHCILF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GHNANCLMLEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				HMOIJPPIBKP = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				LBMALCOBPLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 56u:
			case 58u:
				IJNNICBNLPD.AddEntriesFrom(NJLELAOLJLP, IAGFDLKGNPB);
				break;
			case 64u:
			case 66u:
				GKDMEOHIINE.AddEntriesFrom(NJLELAOLJLP, NJCLMDBFFMP);
				break;
			case 72u:
				EPPPNGBJNCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				if (AMNGCHKIANK == null)
				{
					AMNGCHKIANK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AMNGCHKIANK);
				break;
			case 90u:
				MNHCOBJMGEG.AddEntriesFrom(NJLELAOLJLP, NMDNFKFHILJ);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBNDPEFMLBD);
	}

	[DebuggerNonUserCode]
	public OBNDPEFMLBD(OBNDPEFMLBD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LPHKOCBGCGP = FAGMGGJEEDO.LPHKOCBGCGP;
		MHGLGBAJKOK = FAGMGGJEEDO.MHGLGBAJKOK;
		DKELCPKDLGN = FAGMGGJEEDO.DKELCPKDLGN;
		MJJOHABAGBH = FAGMGGJEEDO.MJJOHABAGBH;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		IJNNICBNLPD = FAGMGGJEEDO.IJNNICBNLPD.Clone();
		GKDMEOHIINE = FAGMGGJEEDO.GKDMEOHIINE.Clone();
		AFBGGGBJHFI = FAGMGGJEEDO.AFBGGGBJHFI;
		EGKLGCFOBFP = ((FAGMGGJEEDO.AMNGCHKIANK != null) ? FAGMGGJEEDO.EGKLGCFOBFP.Clone() : null);
		MNHCOBJMGEG = FAGMGGJEEDO.MNHCOBJMGEG.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CHBAMDHCILF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CHBAMDHCILF);
		}
		if (GHNANCLMLEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GHNANCLMLEJ);
		}
		if (HMOIJPPIBKP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(HMOIJPPIBKP);
		}
		if (LBMALCOBPLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LBMALCOBPLO);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		IJNNICBNLPD.WriteTo(PIDKCNDGKEF, IAGFDLKGNPB);
		GKDMEOHIINE.WriteTo(PIDKCNDGKEF, NJCLMDBFFMP);
		if (EPPPNGBJNCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(EPPPNGBJNCB);
		}
		if (AMNGCHKIANK != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(EGKLGCFOBFP);
		}
		MNHCOBJMGEG.WriteTo(PIDKCNDGKEF, NMDNFKFHILJ);
	}
}
