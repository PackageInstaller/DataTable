using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GIIMHGCGMOP : FNJFJGIKAEC, IMessage<GIIMHGCGMOP>, IMessage, IEquatable<GIIMHGCGMOP>, IDeepCloneable<GIIMHGCGMOP>
{
	private static readonly MessageParser<GIIMHGCGMOP> MMNJJHHIGGP = new MessageParser<GIIMHGCGMOP>(() => new GIIMHGCGMOP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int DNOICLOMMAI = 3;

	private uint FDMHLDIMFOO;

	public const int GDEOBMBEIOD = 4;

	private uint CILOGMPCHBA;

	public const int DPMNEDEGBLI = 5;

	private JPKBLHJDOAI GMNEBALFBFE;

	public const int ILAOPHKIGHF = 6;

	private uint BNIKBKNGJNJ;

	public const int OLFAAIOOADK = 7;

	private JPKBLHJDOAI EKJPGBKOFIH;

	public const int OIOIAIJKDPD = 8;

	private static readonly FieldCodec<uint> HEMGOHMMKFO = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> PBIAOLFIJOP = new RepeatedField<uint>();

	public const int LJHFHAHAAMJ = 9;

	private JPKBLHJDOAI EFNBAGNIAIJ;

	public const int PJEOJIBIDNK = 10;

	private JPKBLHJDOAI GCAKNNKDNIC;

	public const int BLHDGGGHHOG = 11;

	private uint JJLJPGPGBCO;

	[DebuggerNonUserCode]
	public static MessageParser<GIIMHGCGMOP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunDevelopTipsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EMCJAECHMIJ
	{
		get
		{
			return FDMHLDIMFOO;
		}
		set
		{
			FDMHLDIMFOO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MJJCEAOLLII
	{
		get
		{
			return CILOGMPCHBA;
		}
		set
		{
			CILOGMPCHBA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DGDKCLBPODD
	{
		get
		{
			return GMNEBALFBFE;
		}
		set
		{
			GMNEBALFBFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PMKJECNDEND
	{
		get
		{
			return BNIKBKNGJNJ;
		}
		set
		{
			BNIKBKNGJNJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MDBODCGKMFL
	{
		get
		{
			return EKJPGBKOFIH;
		}
		set
		{
			EKJPGBKOFIH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HFECNFHCGGM => PBIAOLFIJOP;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BMAFPIAHBGF
	{
		get
		{
			return EFNBAGNIAIJ;
		}
		set
		{
			EFNBAGNIAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI AIKAOOMGFGG
	{
		get
		{
			return GCAKNNKDNIC;
		}
		set
		{
			GCAKNNKDNIC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CJPONMMDNBO
	{
		get
		{
			return JJLJPGPGBCO;
		}
		set
		{
			JJLJPGPGBCO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint NFBJHKFMHCE => EMCJAECHMIJ;

	public uint NCOCHECEGIM => MJJCEAOLLII;

	public JPKBLHJDOAI NNHNLICBGOG => DGDKCLBPODD;

	public uint GJBBNFPBHHD => PMKJECNDEND;

	public JPKBLHJDOAI ILOLAMEKBFE => MDBODCGKMFL;

	public RepeatedField<uint> CICBJAGANKJ => HFECNFHCGGM;

	public JPKBLHJDOAI EFMOKHLDPBF => BMAFPIAHBGF;

	public JPKBLHJDOAI JNJMJKINAEM => AIKAOOMGFGG;

	public uint EHKEIKOCADI => CJPONMMDNBO;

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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EMCJAECHMIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MJJCEAOLLII = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (GMNEBALFBFE == null)
				{
					GMNEBALFBFE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GMNEBALFBFE);
				break;
			case 48u:
				PMKJECNDEND = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (EKJPGBKOFIH == null)
				{
					EKJPGBKOFIH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EKJPGBKOFIH);
				break;
			case 64u:
			case 66u:
				PBIAOLFIJOP.AddEntriesFrom(NJLELAOLJLP, HEMGOHMMKFO);
				break;
			case 74u:
				if (EFNBAGNIAIJ == null)
				{
					EFNBAGNIAIJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EFNBAGNIAIJ);
				break;
			case 82u:
				if (GCAKNNKDNIC == null)
				{
					GCAKNNKDNIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GCAKNNKDNIC);
				break;
			case 88u:
				CJPONMMDNBO = NJLELAOLJLP.ReadUInt32();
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
		return Equals(FAGMGGJEEDO as GIIMHGCGMOP);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (EMCJAECHMIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMCJAECHMIJ);
		}
		if (MJJCEAOLLII != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJJCEAOLLII);
		}
		if (GMNEBALFBFE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DGDKCLBPODD);
		}
		if (PMKJECNDEND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMKJECNDEND);
		}
		if (EKJPGBKOFIH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MDBODCGKMFL);
		}
		num += PBIAOLFIJOP.CalculateSize(HEMGOHMMKFO);
		if (EFNBAGNIAIJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BMAFPIAHBGF);
		}
		if (GCAKNNKDNIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AIKAOOMGFGG);
		}
		if (CJPONMMDNBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CJPONMMDNBO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GIIMHGCGMOP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.EMCJAECHMIJ != 0)
		{
			EMCJAECHMIJ = FAGMGGJEEDO.EMCJAECHMIJ;
		}
		if (FAGMGGJEEDO.MJJCEAOLLII != 0)
		{
			MJJCEAOLLII = FAGMGGJEEDO.MJJCEAOLLII;
		}
		if (FAGMGGJEEDO.GMNEBALFBFE != null)
		{
			if (GMNEBALFBFE == null)
			{
				GMNEBALFBFE = new JPKBLHJDOAI();
			}
			DGDKCLBPODD.MergeFrom(FAGMGGJEEDO.DGDKCLBPODD);
		}
		if (FAGMGGJEEDO.PMKJECNDEND != 0)
		{
			PMKJECNDEND = FAGMGGJEEDO.PMKJECNDEND;
		}
		if (FAGMGGJEEDO.EKJPGBKOFIH != null)
		{
			if (EKJPGBKOFIH == null)
			{
				EKJPGBKOFIH = new JPKBLHJDOAI();
			}
			MDBODCGKMFL.MergeFrom(FAGMGGJEEDO.MDBODCGKMFL);
		}
		PBIAOLFIJOP.Add(FAGMGGJEEDO.PBIAOLFIJOP);
		if (FAGMGGJEEDO.EFNBAGNIAIJ != null)
		{
			if (EFNBAGNIAIJ == null)
			{
				EFNBAGNIAIJ = new JPKBLHJDOAI();
			}
			BMAFPIAHBGF.MergeFrom(FAGMGGJEEDO.BMAFPIAHBGF);
		}
		if (FAGMGGJEEDO.GCAKNNKDNIC != null)
		{
			if (GCAKNNKDNIC == null)
			{
				GCAKNNKDNIC = new JPKBLHJDOAI();
			}
			AIKAOOMGFGG.MergeFrom(FAGMGGJEEDO.AIKAOOMGFGG);
		}
		if (FAGMGGJEEDO.CJPONMMDNBO != 0)
		{
			CJPONMMDNBO = FAGMGGJEEDO.CJPONMMDNBO;
		}
	}

	[DebuggerNonUserCode]
	public GIIMHGCGMOP Clone()
	{
		return new GIIMHGCGMOP(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(GIIMHGCGMOP FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (EMCJAECHMIJ != FAGMGGJEEDO.EMCJAECHMIJ)
		{
			return false;
		}
		if (MJJCEAOLLII != FAGMGGJEEDO.MJJCEAOLLII)
		{
			return false;
		}
		if (!object.Equals(DGDKCLBPODD, FAGMGGJEEDO.DGDKCLBPODD))
		{
			return false;
		}
		if (PMKJECNDEND != FAGMGGJEEDO.PMKJECNDEND)
		{
			return false;
		}
		if (!object.Equals(MDBODCGKMFL, FAGMGGJEEDO.MDBODCGKMFL))
		{
			return false;
		}
		if (!PBIAOLFIJOP.Equals(FAGMGGJEEDO.PBIAOLFIJOP))
		{
			return false;
		}
		if (!object.Equals(BMAFPIAHBGF, FAGMGGJEEDO.BMAFPIAHBGF))
		{
			return false;
		}
		if (!object.Equals(AIKAOOMGFGG, FAGMGGJEEDO.AIKAOOMGFGG))
		{
			return false;
		}
		if (CJPONMMDNBO != FAGMGGJEEDO.CJPONMMDNBO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (EMCJAECHMIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EMCJAECHMIJ);
		}
		if (MJJCEAOLLII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MJJCEAOLLII);
		}
		if (GMNEBALFBFE != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(DGDKCLBPODD);
		}
		if (PMKJECNDEND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PMKJECNDEND);
		}
		if (EKJPGBKOFIH != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(MDBODCGKMFL);
		}
		PBIAOLFIJOP.WriteTo(PIDKCNDGKEF, HEMGOHMMKFO);
		if (EFNBAGNIAIJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(BMAFPIAHBGF);
		}
		if (GCAKNNKDNIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(AIKAOOMGFGG);
		}
		if (CJPONMMDNBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(CJPONMMDNBO);
		}
	}

	[DebuggerNonUserCode]
	public GIIMHGCGMOP()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GIIMHGCGMOP(GIIMHGCGMOP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		FDMHLDIMFOO = FAGMGGJEEDO.FDMHLDIMFOO;
		CILOGMPCHBA = FAGMGGJEEDO.CILOGMPCHBA;
		DGDKCLBPODD = ((FAGMGGJEEDO.GMNEBALFBFE != null) ? FAGMGGJEEDO.DGDKCLBPODD.Clone() : null);
		BNIKBKNGJNJ = FAGMGGJEEDO.BNIKBKNGJNJ;
		MDBODCGKMFL = ((FAGMGGJEEDO.EKJPGBKOFIH != null) ? FAGMGGJEEDO.MDBODCGKMFL.Clone() : null);
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP.Clone();
		BMAFPIAHBGF = ((FAGMGGJEEDO.EFNBAGNIAIJ != null) ? FAGMGGJEEDO.BMAFPIAHBGF.Clone() : null);
		AIKAOOMGFGG = ((FAGMGGJEEDO.GCAKNNKDNIC != null) ? FAGMGGJEEDO.AIKAOOMGFGG.Clone() : null);
		JJLJPGPGBCO = FAGMGGJEEDO.JJLJPGPGBCO;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (EMCJAECHMIJ != 0)
		{
			num ^= EMCJAECHMIJ.GetHashCode();
		}
		if (MJJCEAOLLII != 0)
		{
			num ^= MJJCEAOLLII.GetHashCode();
		}
		if (GMNEBALFBFE != null)
		{
			num ^= DGDKCLBPODD.GetHashCode();
		}
		if (PMKJECNDEND != 0)
		{
			num ^= PMKJECNDEND.GetHashCode();
		}
		if (EKJPGBKOFIH != null)
		{
			num ^= MDBODCGKMFL.GetHashCode();
		}
		num ^= PBIAOLFIJOP.GetHashCode();
		if (EFNBAGNIAIJ != null)
		{
			num ^= BMAFPIAHBGF.GetHashCode();
		}
		if (GCAKNNKDNIC != null)
		{
			num ^= AIKAOOMGFGG.GetHashCode();
		}
		if (CJPONMMDNBO != 0)
		{
			num ^= CJPONMMDNBO.GetHashCode();
		}
		return num;
	}
}
