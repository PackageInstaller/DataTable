using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HEPMABAJBJN : FNJFJGIKAEC, IMessage<HEPMABAJBJN>, IMessage, IEquatable<HEPMABAJBJN>, IDeepCloneable<HEPMABAJBJN>
{
	private static readonly MessageParser<HEPMABAJBJN> MMNJJHHIGGP = new MessageParser<HEPMABAJBJN>(() => new HEPMABAJBJN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MCCANMHPFKO = 2;

	private uint AIMBCENHGIM;

	public const int BJDHLIFFNCO = 3;

	private bool JNIAODDCFCI;

	public const int PDIACCOECLD = 4;

	private string EKGCKLMOPGM = "";

	public const int HAMPKKNEJJN = 5;

	private string NBKKGNIBEBF = "";

	public const int GGOECJMOCLC = 6;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int JCBJNPOBPMP = 7;

	private string FPDOHAAEACJ = "";

	public const int EOHEDGBLBHD = 8;

	private JPKBLHJDOAI EAHJFPAKIOH;

	public const int JFPHNDEMIEK = 9;

	private uint KLGHJGADNKC;

	public const int JFADBGMLFME = 10;

	private uint LHCPLNOFPBO;

	[DebuggerNonUserCode]
	public static MessageParser<HEPMABAJBJN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PuzzleDialogueReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint EINMCPJCGFG
	{
		get
		{
			return AIMBCENHGIM;
		}
		set
		{
			AIMBCENHGIM = value;
		}
	}

	[DebuggerNonUserCode]
	public bool DGFNHEKFACP
	{
		get
		{
			return JNIAODDCFCI;
		}
		set
		{
			JNIAODDCFCI = value;
		}
	}

	[DebuggerNonUserCode]
	public string FJFJHNBDGDA
	{
		get
		{
			return EKGCKLMOPGM;
		}
		set
		{
			EKGCKLMOPGM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FOBAMNDJMAL
	{
		get
		{
			return NBKKGNIBEBF;
		}
		set
		{
			NBKKGNIBEBF = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string JINKPGKGOIF
	{
		get
		{
			return FPDOHAAEACJ;
		}
		set
		{
			FPDOHAAEACJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ODABMLGKIBL
	{
		get
		{
			return EAHJFPAKIOH;
		}
		set
		{
			EAHJFPAKIOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PFMGBJIDGNE
	{
		get
		{
			return KLGHJGADNKC;
		}
		set
		{
			KLGHJGADNKC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LMOCGFBLKKG
	{
		get
		{
			return LHCPLNOFPBO;
		}
		set
		{
			LHCPLNOFPBO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IPPKNICKMLE => EINMCPJCGFG;

	public bool DJDDBFKLBIN => DGFNHEKFACP;

	public string AFMGAJCPLGL => FJFJHNBDGDA;

	public string BFLKPIDPGFC => FOBAMNDJMAL;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string DPPLNGGEECB => JINKPGKGOIF;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	public uint GAOLLCBEAPP => PFMGBJIDGNE;

	public uint LOFFJPONELO => LMOCGFBLKKG;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(HEPMABAJBJN FAGMGGJEEDO)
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
		if (EINMCPJCGFG != FAGMGGJEEDO.EINMCPJCGFG)
		{
			return false;
		}
		if (DGFNHEKFACP != FAGMGGJEEDO.DGFNHEKFACP)
		{
			return false;
		}
		if (FJFJHNBDGDA != FAGMGGJEEDO.FJFJHNBDGDA)
		{
			return false;
		}
		if (FOBAMNDJMAL != FAGMGGJEEDO.FOBAMNDJMAL)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (JINKPGKGOIF != FAGMGGJEEDO.JINKPGKGOIF)
		{
			return false;
		}
		if (!object.Equals(ODABMLGKIBL, FAGMGGJEEDO.ODABMLGKIBL))
		{
			return false;
		}
		if (PFMGBJIDGNE != FAGMGGJEEDO.PFMGBJIDGNE)
		{
			return false;
		}
		if (LMOCGFBLKKG != FAGMGGJEEDO.LMOCGFBLKKG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HEPMABAJBJN);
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
				EINMCPJCGFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DGFNHEKFACP = NJLELAOLJLP.ReadBool();
				break;
			case 34u:
				FJFJHNBDGDA = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				FOBAMNDJMAL = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 58u:
				JINKPGKGOIF = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			case 72u:
				PFMGBJIDGNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				LMOCGFBLKKG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HEPMABAJBJN()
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
		if (EINMCPJCGFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EINMCPJCGFG);
		}
		if (DGFNHEKFACP)
		{
			num += 2;
		}
		if (FJFJHNBDGDA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FJFJHNBDGDA);
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FOBAMNDJMAL);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (JINKPGKGOIF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JINKPGKGOIF);
		}
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		if (PFMGBJIDGNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFMGBJIDGNE);
		}
		if (LMOCGFBLKKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMOCGFBLKKG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HEPMABAJBJN(HEPMABAJBJN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AIMBCENHGIM = FAGMGGJEEDO.AIMBCENHGIM;
		JNIAODDCFCI = FAGMGGJEEDO.JNIAODDCFCI;
		EKGCKLMOPGM = FAGMGGJEEDO.EKGCKLMOPGM;
		NBKKGNIBEBF = FAGMGGJEEDO.NBKKGNIBEBF;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		FPDOHAAEACJ = FAGMGGJEEDO.FPDOHAAEACJ;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
		KLGHJGADNKC = FAGMGGJEEDO.KLGHJGADNKC;
		LHCPLNOFPBO = FAGMGGJEEDO.LHCPLNOFPBO;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (EINMCPJCGFG != 0)
		{
			num ^= EINMCPJCGFG.GetHashCode();
		}
		if (DGFNHEKFACP)
		{
			num ^= DGFNHEKFACP.GetHashCode();
		}
		if (FJFJHNBDGDA.Length != 0)
		{
			num ^= FJFJHNBDGDA.GetHashCode();
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			num ^= FOBAMNDJMAL.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (JINKPGKGOIF.Length != 0)
		{
			num ^= JINKPGKGOIF.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (PFMGBJIDGNE != 0)
		{
			num ^= PFMGBJIDGNE.GetHashCode();
		}
		if (LMOCGFBLKKG != 0)
		{
			num ^= LMOCGFBLKKG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HEPMABAJBJN Clone()
	{
		return new HEPMABAJBJN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HEPMABAJBJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.EINMCPJCGFG != 0)
		{
			EINMCPJCGFG = FAGMGGJEEDO.EINMCPJCGFG;
		}
		if (FAGMGGJEEDO.DGFNHEKFACP)
		{
			DGFNHEKFACP = FAGMGGJEEDO.DGFNHEKFACP;
		}
		if (FAGMGGJEEDO.FJFJHNBDGDA.Length != 0)
		{
			FJFJHNBDGDA = FAGMGGJEEDO.FJFJHNBDGDA;
		}
		if (FAGMGGJEEDO.FOBAMNDJMAL.Length != 0)
		{
			FOBAMNDJMAL = FAGMGGJEEDO.FOBAMNDJMAL;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.JINKPGKGOIF.Length != 0)
		{
			JINKPGKGOIF = FAGMGGJEEDO.JINKPGKGOIF;
		}
		if (FAGMGGJEEDO.EAHJFPAKIOH != null)
		{
			if (EAHJFPAKIOH == null)
			{
				EAHJFPAKIOH = new JPKBLHJDOAI();
			}
			ODABMLGKIBL.MergeFrom(FAGMGGJEEDO.ODABMLGKIBL);
		}
		if (FAGMGGJEEDO.PFMGBJIDGNE != 0)
		{
			PFMGBJIDGNE = FAGMGGJEEDO.PFMGBJIDGNE;
		}
		if (FAGMGGJEEDO.LMOCGFBLKKG != 0)
		{
			LMOCGFBLKKG = FAGMGGJEEDO.LMOCGFBLKKG;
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
		if (EINMCPJCGFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EINMCPJCGFG);
		}
		if (DGFNHEKFACP)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(DGFNHEKFACP);
		}
		if (FJFJHNBDGDA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FJFJHNBDGDA);
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FOBAMNDJMAL);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (JINKPGKGOIF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(JINKPGKGOIF);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
		if (PFMGBJIDGNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(PFMGBJIDGNE);
		}
		if (LMOCGFBLKKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(LMOCGFBLKKG);
		}
	}
}
