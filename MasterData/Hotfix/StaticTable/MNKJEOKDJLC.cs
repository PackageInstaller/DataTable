using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MNKJEOKDJLC : FNJFJGIKAEC, IMessage<MNKJEOKDJLC>, IMessage, IEquatable<MNKJEOKDJLC>, IDeepCloneable<MNKJEOKDJLC>
{
	private static readonly MessageParser<MNKJEOKDJLC> MMNJJHHIGGP = new MessageParser<MNKJEOKDJLC>(() => new MNKJEOKDJLC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 3;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int KDHNMEAAAAD = 4;

	private string LMAJIOFDFPE = "";

	public const int OKBOLKDDAOI = 5;

	private static readonly FieldCodec<uint> PEIIGKOFBCD = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> LPLDJGGCAIL = new RepeatedField<uint>();

	public const int NJJDBFPIFBL = 6;

	private uint DJKFPDDHKHO;

	public const int PJEJDBMCNHN = 7;

	private uint NAFKJDAKFHM;

	public const int NNFFPMECAAJ = 8;

	private uint JBCBEMIDNAF;

	public const int ONHMFLKGNMM = 9;

	private uint ELOKIJJLLEM;

	public const int FPAEGHCEAEJ = 10;

	private uint LEACBFFICDK;

	public const int LOPHMFAKEMP = 11;

	private uint HCHGGJECPGO;

	public const int MLECFIKKAPI = 12;

	private uint NDMFPCFFMCO;

	public const int NCJEPMJHFAL = 13;

	private uint EAPKLPNGMLF;

	public const int FMLNFNGEMLH = 14;

	private uint MDCBEIPAPAC;

	[DebuggerNonUserCode]
	public static MessageParser<MNKJEOKDJLC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovMeleeConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
		}
	}

	[DebuggerNonUserCode]
	public string BJPHPFFLPPA
	{
		get
		{
			return LMAJIOFDFPE;
		}
		set
		{
			LMAJIOFDFPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MALIHKOPBOF => LPLDJGGCAIL;

	[DebuggerNonUserCode]
	public uint PINCLEFNGPK
	{
		get
		{
			return DJKFPDDHKHO;
		}
		set
		{
			DJKFPDDHKHO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BALBOPDPDHC
	{
		get
		{
			return NAFKJDAKFHM;
		}
		set
		{
			NAFKJDAKFHM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IAKEKJLHMOB
	{
		get
		{
			return JBCBEMIDNAF;
		}
		set
		{
			JBCBEMIDNAF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EDOBDHNJIIK
	{
		get
		{
			return ELOKIJJLLEM;
		}
		set
		{
			ELOKIJJLLEM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDBEEIJCCBL
	{
		get
		{
			return LEACBFFICDK;
		}
		set
		{
			LEACBFFICDK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EPKBPNOLNIB
	{
		get
		{
			return HCHGGJECPGO;
		}
		set
		{
			HCHGGJECPGO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DOIKNOJGGDL
	{
		get
		{
			return NDMFPCFFMCO;
		}
		set
		{
			NDMFPCFFMCO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AADGPANIIBG
	{
		get
		{
			return EAPKLPNGMLF;
		}
		set
		{
			EAPKLPNGMLF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IFAIKLNACDF
	{
		get
		{
			return MDCBEIPAPAC;
		}
		set
		{
			MDCBEIPAPAC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string JOKHGFMKLHL => BJPHPFFLPPA;

	public RepeatedField<uint> PHLNGHDLJMJ => MALIHKOPBOF;

	public uint ONDJDOGDKCK => PINCLEFNGPK;

	public uint IDBGLKDNNLK => BALBOPDPDHC;

	public uint HKFBKEOIDIA => IAKEKJLHMOB;

	public uint MPIIDAFOAAK => EDOBDHNJIIK;

	public uint EICJMIIBGGM => IDBEEIJCCBL;

	public uint GILIPJENKOB => EPKBPNOLNIB;

	public uint LOKMLJIFKIO => DOIKNOJGGDL;

	public uint MEMECENMHCJ => AADGPANIIBG;

	public uint DMJGBDMFFGG => IFAIKLNACDF;

	[DebuggerNonUserCode]
	public bool Equals(MNKJEOKDJLC FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (BJPHPFFLPPA != FAGMGGJEEDO.BJPHPFFLPPA)
		{
			return false;
		}
		if (!LPLDJGGCAIL.Equals(FAGMGGJEEDO.LPLDJGGCAIL))
		{
			return false;
		}
		if (PINCLEFNGPK != FAGMGGJEEDO.PINCLEFNGPK)
		{
			return false;
		}
		if (BALBOPDPDHC != FAGMGGJEEDO.BALBOPDPDHC)
		{
			return false;
		}
		if (IAKEKJLHMOB != FAGMGGJEEDO.IAKEKJLHMOB)
		{
			return false;
		}
		if (EDOBDHNJIIK != FAGMGGJEEDO.EDOBDHNJIIK)
		{
			return false;
		}
		if (IDBEEIJCCBL != FAGMGGJEEDO.IDBEEIJCCBL)
		{
			return false;
		}
		if (EPKBPNOLNIB != FAGMGGJEEDO.EPKBPNOLNIB)
		{
			return false;
		}
		if (DOIKNOJGGDL != FAGMGGJEEDO.DOIKNOJGGDL)
		{
			return false;
		}
		if (AADGPANIIBG != FAGMGGJEEDO.AADGPANIIBG)
		{
			return false;
		}
		if (IFAIKLNACDF != FAGMGGJEEDO.IFAIKLNACDF)
		{
			return false;
		}
		return true;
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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 34u:
				BJPHPFFLPPA = NJLELAOLJLP.ReadString();
				break;
			case 40u:
			case 42u:
				LPLDJGGCAIL.AddEntriesFrom(NJLELAOLJLP, PEIIGKOFBCD);
				break;
			case 48u:
				PINCLEFNGPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				BALBOPDPDHC = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				IAKEKJLHMOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				EDOBDHNJIIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				IDBEEIJCCBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				EPKBPNOLNIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				DOIKNOJGGDL = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				AADGPANIIBG = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				IFAIKLNACDF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MNKJEOKDJLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.BJPHPFFLPPA.Length != 0)
		{
			BJPHPFFLPPA = FAGMGGJEEDO.BJPHPFFLPPA;
		}
		LPLDJGGCAIL.Add(FAGMGGJEEDO.LPLDJGGCAIL);
		if (FAGMGGJEEDO.PINCLEFNGPK != 0)
		{
			PINCLEFNGPK = FAGMGGJEEDO.PINCLEFNGPK;
		}
		if (FAGMGGJEEDO.BALBOPDPDHC != 0)
		{
			BALBOPDPDHC = FAGMGGJEEDO.BALBOPDPDHC;
		}
		if (FAGMGGJEEDO.IAKEKJLHMOB != 0)
		{
			IAKEKJLHMOB = FAGMGGJEEDO.IAKEKJLHMOB;
		}
		if (FAGMGGJEEDO.EDOBDHNJIIK != 0)
		{
			EDOBDHNJIIK = FAGMGGJEEDO.EDOBDHNJIIK;
		}
		if (FAGMGGJEEDO.IDBEEIJCCBL != 0)
		{
			IDBEEIJCCBL = FAGMGGJEEDO.IDBEEIJCCBL;
		}
		if (FAGMGGJEEDO.EPKBPNOLNIB != 0)
		{
			EPKBPNOLNIB = FAGMGGJEEDO.EPKBPNOLNIB;
		}
		if (FAGMGGJEEDO.DOIKNOJGGDL != 0)
		{
			DOIKNOJGGDL = FAGMGGJEEDO.DOIKNOJGGDL;
		}
		if (FAGMGGJEEDO.AADGPANIIBG != 0)
		{
			AADGPANIIBG = FAGMGGJEEDO.AADGPANIIBG;
		}
		if (FAGMGGJEEDO.IFAIKLNACDF != 0)
		{
			IFAIKLNACDF = FAGMGGJEEDO.IFAIKLNACDF;
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (BJPHPFFLPPA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BJPHPFFLPPA);
		}
		LPLDJGGCAIL.WriteTo(PIDKCNDGKEF, PEIIGKOFBCD);
		if (PINCLEFNGPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PINCLEFNGPK);
		}
		if (BALBOPDPDHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BALBOPDPDHC);
		}
		if (IAKEKJLHMOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IAKEKJLHMOB);
		}
		if (EDOBDHNJIIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(EDOBDHNJIIK);
		}
		if (IDBEEIJCCBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(IDBEEIJCCBL);
		}
		if (EPKBPNOLNIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(EPKBPNOLNIB);
		}
		if (DOIKNOJGGDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(DOIKNOJGGDL);
		}
		if (AADGPANIIBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(AADGPANIIBG);
		}
		if (IFAIKLNACDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(IFAIKLNACDF);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNKJEOKDJLC);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MNKJEOKDJLC Clone()
	{
		return new MNKJEOKDJLC(this);
	}

	[DebuggerNonUserCode]
	public MNKJEOKDJLC()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (BJPHPFFLPPA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BJPHPFFLPPA);
		}
		num += LPLDJGGCAIL.CalculateSize(PEIIGKOFBCD);
		if (PINCLEFNGPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PINCLEFNGPK);
		}
		if (BALBOPDPDHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BALBOPDPDHC);
		}
		if (IAKEKJLHMOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAKEKJLHMOB);
		}
		if (EDOBDHNJIIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDOBDHNJIIK);
		}
		if (IDBEEIJCCBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDBEEIJCCBL);
		}
		if (EPKBPNOLNIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EPKBPNOLNIB);
		}
		if (DOIKNOJGGDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOIKNOJGGDL);
		}
		if (AADGPANIIBG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AADGPANIIBG);
		}
		if (IFAIKLNACDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IFAIKLNACDF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (BJPHPFFLPPA.Length != 0)
		{
			num ^= BJPHPFFLPPA.GetHashCode();
		}
		num ^= LPLDJGGCAIL.GetHashCode();
		if (PINCLEFNGPK != 0)
		{
			num ^= PINCLEFNGPK.GetHashCode();
		}
		if (BALBOPDPDHC != 0)
		{
			num ^= BALBOPDPDHC.GetHashCode();
		}
		if (IAKEKJLHMOB != 0)
		{
			num ^= IAKEKJLHMOB.GetHashCode();
		}
		if (EDOBDHNJIIK != 0)
		{
			num ^= EDOBDHNJIIK.GetHashCode();
		}
		if (IDBEEIJCCBL != 0)
		{
			num ^= IDBEEIJCCBL.GetHashCode();
		}
		if (EPKBPNOLNIB != 0)
		{
			num ^= EPKBPNOLNIB.GetHashCode();
		}
		if (DOIKNOJGGDL != 0)
		{
			num ^= DOIKNOJGGDL.GetHashCode();
		}
		if (AADGPANIIBG != 0)
		{
			num ^= AADGPANIIBG.GetHashCode();
		}
		if (IFAIKLNACDF != 0)
		{
			num ^= IFAIKLNACDF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MNKJEOKDJLC(MNKJEOKDJLC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		LMAJIOFDFPE = FAGMGGJEEDO.LMAJIOFDFPE;
		LPLDJGGCAIL = FAGMGGJEEDO.LPLDJGGCAIL.Clone();
		DJKFPDDHKHO = FAGMGGJEEDO.DJKFPDDHKHO;
		NAFKJDAKFHM = FAGMGGJEEDO.NAFKJDAKFHM;
		JBCBEMIDNAF = FAGMGGJEEDO.JBCBEMIDNAF;
		ELOKIJJLLEM = FAGMGGJEEDO.ELOKIJJLLEM;
		LEACBFFICDK = FAGMGGJEEDO.LEACBFFICDK;
		HCHGGJECPGO = FAGMGGJEEDO.HCHGGJECPGO;
		NDMFPCFFMCO = FAGMGGJEEDO.NDMFPCFFMCO;
		EAPKLPNGMLF = FAGMGGJEEDO.EAPKLPNGMLF;
		MDCBEIPAPAC = FAGMGGJEEDO.MDCBEIPAPAC;
	}
}
