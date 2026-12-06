using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DPMDPKJJOIC : FNJFJGIKAEC, IMessage<DPMDPKJJOIC>, IMessage, IEquatable<DPMDPKJJOIC>, IDeepCloneable<DPMDPKJJOIC>
{
	private static readonly MessageParser<DPMDPKJJOIC> MMNJJHHIGGP = new MessageParser<DPMDPKJJOIC>(() => new DPMDPKJJOIC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int OBIJNEEFBCA = 3;

	private uint JOOMKMPGJND;

	public const int HENJAFOHCIP = 4;

	private uint ONFJNAEINCD;

	public const int LPDMKABEHLJ = 5;

	private uint PPEKMLDDNND;

	public const int INBAFFLJPBL = 6;

	private JPKBLHJDOAI INOBOGDHJGP;

	public const int JKCCHOMCBGG = 7;

	private JPKBLHJDOAI NFFJKNKNJFO;

	public const int CGNKHMFIMBK = 8;

	private JPKBLHJDOAI KDHPLEGAJOF;

	public const int FCCLBIFDEAD = 9;

	private JPKBLHJDOAI IINDJFLAJKA;

	public const int KDNDIOKOEIB = 10;

	private JHCFGJPMEPJ CCBJIGCMCBH;

	public const int AMBKOCDCLHC = 11;

	private uint IHHPGDCNFIH;

	[DebuggerNonUserCode]
	public static MessageParser<DPMDPKJJOIC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AmoActivitySubclass3DReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FAKLGFMHKMI
	{
		get
		{
			return ONFJNAEINCD;
		}
		set
		{
			ONFJNAEINCD = value;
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
	public JPKBLHJDOAI JPLNIBLBCOI
	{
		get
		{
			return INOBOGDHJGP;
		}
		set
		{
			INOBOGDHJGP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IALEONHLMBI
	{
		get
		{
			return NFFJKNKNJFO;
		}
		set
		{
			NFFJKNKNJFO = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI AFCIHDJEGDC
	{
		get
		{
			return KDHPLEGAJOF;
		}
		set
		{
			KDHPLEGAJOF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JBCBCEFCIMI
	{
		get
		{
			return IINDJFLAJKA;
		}
		set
		{
			IINDJFLAJKA = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ NLDIEBOKMDP
	{
		get
		{
			return CCBJIGCMCBH;
		}
		set
		{
			CCBJIGCMCBH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BBANDAPNOLB
	{
		get
		{
			return IHHPGDCNFIH;
		}
		set
		{
			IHHPGDCNFIH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint AONOBFFFPFK => EAFGFACGJOP;

	public uint FHGHOBHELNK => FAKLGFMHKMI;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public JPKBLHJDOAI PJBHCOIIBAN => JPLNIBLBCOI;

	public JPKBLHJDOAI IGAGFKDJOHD => IALEONHLMBI;

	public JPKBLHJDOAI JPNFBCHHAEP => AFCIHDJEGDC;

	public JPKBLHJDOAI COHDKHLEJFA => JBCBCEFCIMI;

	public JHCFGJPMEPJ AGIAEBKPEIM => NLDIEBOKMDP;

	public uint BPNFFFEEKIF => BBANDAPNOLB;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public DPMDPKJJOIC Clone()
	{
		return new DPMDPKJJOIC(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DPMDPKJJOIC FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.EAFGFACGJOP != 0)
		{
			EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
		}
		if (FAGMGGJEEDO.FAKLGFMHKMI != 0)
		{
			FAKLGFMHKMI = FAGMGGJEEDO.FAKLGFMHKMI;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.INOBOGDHJGP != null)
		{
			if (INOBOGDHJGP == null)
			{
				INOBOGDHJGP = new JPKBLHJDOAI();
			}
			JPLNIBLBCOI.MergeFrom(FAGMGGJEEDO.JPLNIBLBCOI);
		}
		if (FAGMGGJEEDO.NFFJKNKNJFO != null)
		{
			if (NFFJKNKNJFO == null)
			{
				NFFJKNKNJFO = new JPKBLHJDOAI();
			}
			IALEONHLMBI.MergeFrom(FAGMGGJEEDO.IALEONHLMBI);
		}
		if (FAGMGGJEEDO.KDHPLEGAJOF != null)
		{
			if (KDHPLEGAJOF == null)
			{
				KDHPLEGAJOF = new JPKBLHJDOAI();
			}
			AFCIHDJEGDC.MergeFrom(FAGMGGJEEDO.AFCIHDJEGDC);
		}
		if (FAGMGGJEEDO.IINDJFLAJKA != null)
		{
			if (IINDJFLAJKA == null)
			{
				IINDJFLAJKA = new JPKBLHJDOAI();
			}
			JBCBCEFCIMI.MergeFrom(FAGMGGJEEDO.JBCBCEFCIMI);
		}
		if (FAGMGGJEEDO.CCBJIGCMCBH != null)
		{
			if (CCBJIGCMCBH == null)
			{
				CCBJIGCMCBH = new JHCFGJPMEPJ();
			}
			NLDIEBOKMDP.MergeFrom(FAGMGGJEEDO.NLDIEBOKMDP);
		}
		if (FAGMGGJEEDO.BBANDAPNOLB != 0)
		{
			BBANDAPNOLB = FAGMGGJEEDO.BBANDAPNOLB;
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (EAFGFACGJOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAFGFACGJOP);
		}
		if (FAKLGFMHKMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FAKLGFMHKMI);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (INOBOGDHJGP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JPLNIBLBCOI);
		}
		if (NFFJKNKNJFO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IALEONHLMBI);
		}
		if (KDHPLEGAJOF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AFCIHDJEGDC);
		}
		if (IINDJFLAJKA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JBCBCEFCIMI);
		}
		if (CCBJIGCMCBH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLDIEBOKMDP);
		}
		if (BBANDAPNOLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBANDAPNOLB);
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
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (EAFGFACGJOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EAFGFACGJOP);
		}
		if (FAKLGFMHKMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FAKLGFMHKMI);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (INOBOGDHJGP != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(JPLNIBLBCOI);
		}
		if (NFFJKNKNJFO != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(IALEONHLMBI);
		}
		if (KDHPLEGAJOF != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(AFCIHDJEGDC);
		}
		if (IINDJFLAJKA != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(JBCBCEFCIMI);
		}
		if (CCBJIGCMCBH != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(NLDIEBOKMDP);
		}
		if (BBANDAPNOLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(BBANDAPNOLB);
		}
	}

	[DebuggerNonUserCode]
	public DPMDPKJJOIC(DPMDPKJJOIC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
		ONFJNAEINCD = FAGMGGJEEDO.ONFJNAEINCD;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		JPLNIBLBCOI = ((FAGMGGJEEDO.INOBOGDHJGP != null) ? FAGMGGJEEDO.JPLNIBLBCOI.Clone() : null);
		IALEONHLMBI = ((FAGMGGJEEDO.NFFJKNKNJFO != null) ? FAGMGGJEEDO.IALEONHLMBI.Clone() : null);
		AFCIHDJEGDC = ((FAGMGGJEEDO.KDHPLEGAJOF != null) ? FAGMGGJEEDO.AFCIHDJEGDC.Clone() : null);
		JBCBCEFCIMI = ((FAGMGGJEEDO.IINDJFLAJKA != null) ? FAGMGGJEEDO.JBCBCEFCIMI.Clone() : null);
		NLDIEBOKMDP = ((FAGMGGJEEDO.CCBJIGCMCBH != null) ? FAGMGGJEEDO.NLDIEBOKMDP.Clone() : null);
		IHHPGDCNFIH = FAGMGGJEEDO.IHHPGDCNFIH;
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
		if (EAFGFACGJOP != 0)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		if (FAKLGFMHKMI != 0)
		{
			num ^= FAKLGFMHKMI.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (INOBOGDHJGP != null)
		{
			num ^= JPLNIBLBCOI.GetHashCode();
		}
		if (NFFJKNKNJFO != null)
		{
			num ^= IALEONHLMBI.GetHashCode();
		}
		if (KDHPLEGAJOF != null)
		{
			num ^= AFCIHDJEGDC.GetHashCode();
		}
		if (IINDJFLAJKA != null)
		{
			num ^= JBCBCEFCIMI.GetHashCode();
		}
		if (CCBJIGCMCBH != null)
		{
			num ^= NLDIEBOKMDP.GetHashCode();
		}
		if (BBANDAPNOLB != 0)
		{
			num ^= BBANDAPNOLB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(DPMDPKJJOIC FAGMGGJEEDO)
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
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		if (FAKLGFMHKMI != FAGMGGJEEDO.FAKLGFMHKMI)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (!object.Equals(JPLNIBLBCOI, FAGMGGJEEDO.JPLNIBLBCOI))
		{
			return false;
		}
		if (!object.Equals(IALEONHLMBI, FAGMGGJEEDO.IALEONHLMBI))
		{
			return false;
		}
		if (!object.Equals(AFCIHDJEGDC, FAGMGGJEEDO.AFCIHDJEGDC))
		{
			return false;
		}
		if (!object.Equals(JBCBCEFCIMI, FAGMGGJEEDO.JBCBCEFCIMI))
		{
			return false;
		}
		if (!object.Equals(NLDIEBOKMDP, FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (BBANDAPNOLB != FAGMGGJEEDO.BBANDAPNOLB)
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
			case 24u:
				EAFGFACGJOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FAKLGFMHKMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (INOBOGDHJGP == null)
				{
					INOBOGDHJGP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(INOBOGDHJGP);
				break;
			case 58u:
				if (NFFJKNKNJFO == null)
				{
					NFFJKNKNJFO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NFFJKNKNJFO);
				break;
			case 66u:
				if (KDHPLEGAJOF == null)
				{
					KDHPLEGAJOF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KDHPLEGAJOF);
				break;
			case 74u:
				if (IINDJFLAJKA == null)
				{
					IINDJFLAJKA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IINDJFLAJKA);
				break;
			case 82u:
				if (CCBJIGCMCBH == null)
				{
					CCBJIGCMCBH = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(CCBJIGCMCBH);
				break;
			case 88u:
				BBANDAPNOLB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DPMDPKJJOIC);
	}

	[DebuggerNonUserCode]
	public DPMDPKJJOIC()
	{
	}
}
