using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MBODMMLLPAP : FNJFJGIKAEC, IMessage<MBODMMLLPAP>, IMessage, IEquatable<MBODMMLLPAP>, IDeepCloneable<MBODMMLLPAP>
{
	private static readonly MessageParser<MBODMMLLPAP> MMNJJHHIGGP = new MessageParser<MBODMMLLPAP>(() => new MBODMMLLPAP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DOBONPOHPKE = 2;

	private long OLGEKMIJDJJ;

	public const int LJBIJJGOFLL = 3;

	private long OMAJABJDNOB;

	public const int EHHBFMLPCHO = 4;

	private long OAAJMHFAGLJ;

	public const int GOMINLBOKCH = 5;

	private uint OMDANLCDPAP;

	public const int IKPKFEHEOOO = 6;

	private uint MHEIHOAJCJJ;

	public const int BMGJGOLIKLC = 7;

	private uint AHEOJPFFKGC;

	public const int NOIGFKNAFPO = 8;

	private uint DACIIBLJPFL;

	public const int GILLINDGABL = 9;

	private uint BIAKKGJMHII;

	public const int BFFOLNKJGEC = 10;

	private uint KMPOIDHOPDG;

	public const int KNHNMGBKBDE = 11;

	private uint LELBJHDLGOO;

	public const int ENKEAJJFBOI = 12;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int ILODPIGIPJP = 13;

	private JPKBLHJDOAI APMJGIGHIMF;

	public const int IPLJNFDHPBN = 14;

	private static readonly FieldCodec<uint> AKLKPHGEKIA = FieldCodec.ForUInt32(114u);

	private readonly RepeatedField<uint> EGMBMNPGPHC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MBODMMLLPAP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildBattleBaseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public long OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public long OLHCEDOOEKK
	{
		get
		{
			return OMAJABJDNOB;
		}
		set
		{
			OMAJABJDNOB = value;
		}
	}

	[DebuggerNonUserCode]
	public long MHCFGCNKIPD
	{
		get
		{
			return OAAJMHFAGLJ;
		}
		set
		{
			OAAJMHFAGLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CPDJOLKJDGL
	{
		get
		{
			return OMDANLCDPAP;
		}
		set
		{
			OMDANLCDPAP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AHKECFPCJMB
	{
		get
		{
			return MHEIHOAJCJJ;
		}
		set
		{
			MHEIHOAJCJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ECBLNDALGCL
	{
		get
		{
			return AHEOJPFFKGC;
		}
		set
		{
			AHEOJPFFKGC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIHGJDLCCFL
	{
		get
		{
			return DACIIBLJPFL;
		}
		set
		{
			DACIIBLJPFL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DMMAAIJAICA
	{
		get
		{
			return BIAKKGJMHII;
		}
		set
		{
			BIAKKGJMHII = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NFCDDCGBLKM
	{
		get
		{
			return KMPOIDHOPDG;
		}
		set
		{
			KMPOIDHOPDG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HMOLKMKFDOI
	{
		get
		{
			return LELBJHDLGOO;
		}
		set
		{
			LELBJHDLGOO = value;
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
	public JPKBLHJDOAI JKHLOJHBMDD
	{
		get
		{
			return APMJGIGHIMF;
		}
		set
		{
			APMJGIGHIMF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MDHLAHJEJEC => EGMBMNPGPHC;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public long ACFFDNHHDGH => OLFFCCHBKAN;

	public long GINCOJIAGKC => OLHCEDOOEKK;

	public long NOIBBCMHFHL => MHCFGCNKIPD;

	public uint HHOBOAGDALE => CPDJOLKJDGL;

	public uint IAOAKKLGJMC => AHKECFPCJMB;

	public uint CEHJLNBAEFP => ECBLNDALGCL;

	public uint PFECBEIBKOD => CIHGJDLCCFL;

	public uint FHPHPBBKKFA => DMMAAIJAICA;

	public uint LHJLODAMOLM => NFCDDCGBLKM;

	public uint LOPHMPBOHFD => HMOLKMKFDOI;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public JPKBLHJDOAI MFDGJNDEAPN => JKHLOJHBMDD;

	public RepeatedField<uint> HNFPIKGOGBC => MDHLAHJEJEC;

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				OLHCEDOOEKK = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				MHCFGCNKIPD = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				CPDJOLKJDGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				AHKECFPCJMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				ECBLNDALGCL = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CIHGJDLCCFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				DMMAAIJAICA = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				NFCDDCGBLKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				HMOLKMKFDOI = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 106u:
				if (APMJGIGHIMF == null)
				{
					APMJGIGHIMF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(APMJGIGHIMF);
				break;
			case 112u:
			case 114u:
				EGMBMNPGPHC.AddEntriesFrom(NJLELAOLJLP, AKLKPHGEKIA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MBODMMLLPAP FAGMGGJEEDO)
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
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (OLHCEDOOEKK != FAGMGGJEEDO.OLHCEDOOEKK)
		{
			return false;
		}
		if (MHCFGCNKIPD != FAGMGGJEEDO.MHCFGCNKIPD)
		{
			return false;
		}
		if (CPDJOLKJDGL != FAGMGGJEEDO.CPDJOLKJDGL)
		{
			return false;
		}
		if (AHKECFPCJMB != FAGMGGJEEDO.AHKECFPCJMB)
		{
			return false;
		}
		if (ECBLNDALGCL != FAGMGGJEEDO.ECBLNDALGCL)
		{
			return false;
		}
		if (CIHGJDLCCFL != FAGMGGJEEDO.CIHGJDLCCFL)
		{
			return false;
		}
		if (DMMAAIJAICA != FAGMGGJEEDO.DMMAAIJAICA)
		{
			return false;
		}
		if (NFCDDCGBLKM != FAGMGGJEEDO.NFCDDCGBLKM)
		{
			return false;
		}
		if (HMOLKMKFDOI != FAGMGGJEEDO.HMOLKMKFDOI)
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (!object.Equals(JKHLOJHBMDD, FAGMGGJEEDO.JKHLOJHBMDD))
		{
			return false;
		}
		if (!EGMBMNPGPHC.Equals(FAGMGGJEEDO.EGMBMNPGPHC))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLHCEDOOEKK);
		}
		if (MHCFGCNKIPD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MHCFGCNKIPD);
		}
		if (CPDJOLKJDGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPDJOLKJDGL);
		}
		if (AHKECFPCJMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHKECFPCJMB);
		}
		if (ECBLNDALGCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ECBLNDALGCL);
		}
		if (CIHGJDLCCFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIHGJDLCCFL);
		}
		if (DMMAAIJAICA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMMAAIJAICA);
		}
		if (NFCDDCGBLKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFCDDCGBLKM);
		}
		if (HMOLKMKFDOI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMOLKMKFDOI);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (APMJGIGHIMF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JKHLOJHBMDD);
		}
		return num + EGMBMNPGPHC.CalculateSize(AKLKPHGEKIA);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (OLHCEDOOEKK != 0L)
		{
			num ^= OLHCEDOOEKK.GetHashCode();
		}
		if (MHCFGCNKIPD != 0L)
		{
			num ^= MHCFGCNKIPD.GetHashCode();
		}
		if (CPDJOLKJDGL != 0)
		{
			num ^= CPDJOLKJDGL.GetHashCode();
		}
		if (AHKECFPCJMB != 0)
		{
			num ^= AHKECFPCJMB.GetHashCode();
		}
		if (ECBLNDALGCL != 0)
		{
			num ^= ECBLNDALGCL.GetHashCode();
		}
		if (CIHGJDLCCFL != 0)
		{
			num ^= CIHGJDLCCFL.GetHashCode();
		}
		if (DMMAAIJAICA != 0)
		{
			num ^= DMMAAIJAICA.GetHashCode();
		}
		if (NFCDDCGBLKM != 0)
		{
			num ^= NFCDDCGBLKM.GetHashCode();
		}
		if (HMOLKMKFDOI != 0)
		{
			num ^= HMOLKMKFDOI.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (APMJGIGHIMF != null)
		{
			num ^= JKHLOJHBMDD.GetHashCode();
		}
		return num ^ EGMBMNPGPHC.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MBODMMLLPAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
		{
			OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
		}
		if (FAGMGGJEEDO.OLHCEDOOEKK != 0L)
		{
			OLHCEDOOEKK = FAGMGGJEEDO.OLHCEDOOEKK;
		}
		if (FAGMGGJEEDO.MHCFGCNKIPD != 0L)
		{
			MHCFGCNKIPD = FAGMGGJEEDO.MHCFGCNKIPD;
		}
		if (FAGMGGJEEDO.CPDJOLKJDGL != 0)
		{
			CPDJOLKJDGL = FAGMGGJEEDO.CPDJOLKJDGL;
		}
		if (FAGMGGJEEDO.AHKECFPCJMB != 0)
		{
			AHKECFPCJMB = FAGMGGJEEDO.AHKECFPCJMB;
		}
		if (FAGMGGJEEDO.ECBLNDALGCL != 0)
		{
			ECBLNDALGCL = FAGMGGJEEDO.ECBLNDALGCL;
		}
		if (FAGMGGJEEDO.CIHGJDLCCFL != 0)
		{
			CIHGJDLCCFL = FAGMGGJEEDO.CIHGJDLCCFL;
		}
		if (FAGMGGJEEDO.DMMAAIJAICA != 0)
		{
			DMMAAIJAICA = FAGMGGJEEDO.DMMAAIJAICA;
		}
		if (FAGMGGJEEDO.NFCDDCGBLKM != 0)
		{
			NFCDDCGBLKM = FAGMGGJEEDO.NFCDDCGBLKM;
		}
		if (FAGMGGJEEDO.HMOLKMKFDOI != 0)
		{
			HMOLKMKFDOI = FAGMGGJEEDO.HMOLKMKFDOI;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.APMJGIGHIMF != null)
		{
			if (APMJGIGHIMF == null)
			{
				APMJGIGHIMF = new JPKBLHJDOAI();
			}
			JKHLOJHBMDD.MergeFrom(FAGMGGJEEDO.JKHLOJHBMDD);
		}
		EGMBMNPGPHC.Add(FAGMGGJEEDO.EGMBMNPGPHC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(OLHCEDOOEKK);
		}
		if (MHCFGCNKIPD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(MHCFGCNKIPD);
		}
		if (CPDJOLKJDGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CPDJOLKJDGL);
		}
		if (AHKECFPCJMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AHKECFPCJMB);
		}
		if (ECBLNDALGCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(ECBLNDALGCL);
		}
		if (CIHGJDLCCFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CIHGJDLCCFL);
		}
		if (DMMAAIJAICA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DMMAAIJAICA);
		}
		if (NFCDDCGBLKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(NFCDDCGBLKM);
		}
		if (HMOLKMKFDOI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(HMOLKMKFDOI);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (APMJGIGHIMF != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(JKHLOJHBMDD);
		}
		EGMBMNPGPHC.WriteTo(PIDKCNDGKEF, AKLKPHGEKIA);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MBODMMLLPAP);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MBODMMLLPAP Clone()
	{
		return new MBODMMLLPAP(this);
	}

	[DebuggerNonUserCode]
	public MBODMMLLPAP(MBODMMLLPAP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		OMAJABJDNOB = FAGMGGJEEDO.OMAJABJDNOB;
		OAAJMHFAGLJ = FAGMGGJEEDO.OAAJMHFAGLJ;
		OMDANLCDPAP = FAGMGGJEEDO.OMDANLCDPAP;
		MHEIHOAJCJJ = FAGMGGJEEDO.MHEIHOAJCJJ;
		AHEOJPFFKGC = FAGMGGJEEDO.AHEOJPFFKGC;
		DACIIBLJPFL = FAGMGGJEEDO.DACIIBLJPFL;
		BIAKKGJMHII = FAGMGGJEEDO.BIAKKGJMHII;
		KMPOIDHOPDG = FAGMGGJEEDO.KMPOIDHOPDG;
		LELBJHDLGOO = FAGMGGJEEDO.LELBJHDLGOO;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		JKHLOJHBMDD = ((FAGMGGJEEDO.APMJGIGHIMF != null) ? FAGMGGJEEDO.JKHLOJHBMDD.Clone() : null);
		EGMBMNPGPHC = FAGMGGJEEDO.EGMBMNPGPHC.Clone();
	}

	[DebuggerNonUserCode]
	public MBODMMLLPAP()
	{
	}
}
