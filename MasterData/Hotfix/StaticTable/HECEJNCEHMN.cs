using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HECEJNCEHMN : FNJFJGIKAEC, IMessage<HECEJNCEHMN>, IMessage, IEquatable<HECEJNCEHMN>, IDeepCloneable<HECEJNCEHMN>
{
	private static readonly MessageParser<HECEJNCEHMN> MMNJJHHIGGP = new MessageParser<HECEJNCEHMN>(() => new HECEJNCEHMN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OCJIHBDJGFN = 2;

	private uint IGJAKOKEEKN;

	public const int COFKAKMLFGO = 3;

	private uint PBJMDGGFMAC;

	public const int GGKFBHKANLA = 4;

	private uint ANIGEPFCIAD;

	public const int GFPNHHCDNKD = 5;

	private JHCFGJPMEPJ GNKEJMDENCH;

	public const int NGOOEPDJLKO = 6;

	private uint HFBEOHDGBLJ;

	public const int COJFFJIKGOL = 7;

	private uint LHEAPLJAMNK;

	public const int CKKJNFPOIEF = 8;

	private string DEMNKNDBLGH = "";

	public const int KPNJFDKHMCP = 9;

	private uint PMCJALLLINC;

	[DebuggerNonUserCode]
	public static MessageParser<HECEJNCEHMN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTechLevelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BLMGEAEGHLC
	{
		get
		{
			return IGJAKOKEEKN;
		}
		set
		{
			IGJAKOKEEKN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PPKCPCNMHNA
	{
		get
		{
			return PBJMDGGFMAC;
		}
		set
		{
			PBJMDGGFMAC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ LGIBKMJCLAD
	{
		get
		{
			return GNKEJMDENCH;
		}
		set
		{
			GNKEJMDENCH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NGEPMPGLMFL
	{
		get
		{
			return HFBEOHDGBLJ;
		}
		set
		{
			HFBEOHDGBLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FGEPELLDAFP
	{
		get
		{
			return LHEAPLJAMNK;
		}
		set
		{
			LHEAPLJAMNK = value;
		}
	}

	[DebuggerNonUserCode]
	public string AMAINBNGKAK
	{
		get
		{
			return DEMNKNDBLGH;
		}
		set
		{
			DEMNKNDBLGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CBNAOOBEJIA
	{
		get
		{
			return PMCJALLLINC;
		}
		set
		{
			PMCJALLLINC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GFGAGCCCFNG => BLMGEAEGHLC;

	public uint JLBPPCKLMMJ => PPKCPCNMHNA;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public JHCFGJPMEPJ HKFMKBEHIHI => LGIBKMJCLAD;

	public uint IKPIJEEMLDI => NGEPMPGLMFL;

	public uint CGACKCDAKAO => FGEPELLDAFP;

	public string FJPEDDJOIPP => AMAINBNGKAK;

	public uint KOLJLNPNGCI => CBNAOOBEJIA;

	[DebuggerNonUserCode]
	public bool Equals(HECEJNCEHMN FAGMGGJEEDO)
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
		if (BLMGEAEGHLC != FAGMGGJEEDO.BLMGEAEGHLC)
		{
			return false;
		}
		if (PPKCPCNMHNA != FAGMGGJEEDO.PPKCPCNMHNA)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (!object.Equals(LGIBKMJCLAD, FAGMGGJEEDO.LGIBKMJCLAD))
		{
			return false;
		}
		if (NGEPMPGLMFL != FAGMGGJEEDO.NGEPMPGLMFL)
		{
			return false;
		}
		if (FGEPELLDAFP != FAGMGGJEEDO.FGEPELLDAFP)
		{
			return false;
		}
		if (AMAINBNGKAK != FAGMGGJEEDO.AMAINBNGKAK)
		{
			return false;
		}
		if (CBNAOOBEJIA != FAGMGGJEEDO.CBNAOOBEJIA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HECEJNCEHMN);
	}

	[DebuggerNonUserCode]
	public HECEJNCEHMN()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HECEJNCEHMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BLMGEAEGHLC != 0)
		{
			BLMGEAEGHLC = FAGMGGJEEDO.BLMGEAEGHLC;
		}
		if (FAGMGGJEEDO.PPKCPCNMHNA != 0)
		{
			PPKCPCNMHNA = FAGMGGJEEDO.PPKCPCNMHNA;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.GNKEJMDENCH != null)
		{
			if (GNKEJMDENCH == null)
			{
				GNKEJMDENCH = new JHCFGJPMEPJ();
			}
			LGIBKMJCLAD.MergeFrom(FAGMGGJEEDO.LGIBKMJCLAD);
		}
		if (FAGMGGJEEDO.NGEPMPGLMFL != 0)
		{
			NGEPMPGLMFL = FAGMGGJEEDO.NGEPMPGLMFL;
		}
		if (FAGMGGJEEDO.FGEPELLDAFP != 0)
		{
			FGEPELLDAFP = FAGMGGJEEDO.FGEPELLDAFP;
		}
		if (FAGMGGJEEDO.AMAINBNGKAK.Length != 0)
		{
			AMAINBNGKAK = FAGMGGJEEDO.AMAINBNGKAK;
		}
		if (FAGMGGJEEDO.CBNAOOBEJIA != 0)
		{
			CBNAOOBEJIA = FAGMGGJEEDO.CBNAOOBEJIA;
		}
	}

	[DebuggerNonUserCode]
	public HECEJNCEHMN(HECEJNCEHMN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IGJAKOKEEKN = FAGMGGJEEDO.IGJAKOKEEKN;
		PBJMDGGFMAC = FAGMGGJEEDO.PBJMDGGFMAC;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		LGIBKMJCLAD = ((FAGMGGJEEDO.GNKEJMDENCH != null) ? FAGMGGJEEDO.LGIBKMJCLAD.Clone() : null);
		HFBEOHDGBLJ = FAGMGGJEEDO.HFBEOHDGBLJ;
		LHEAPLJAMNK = FAGMGGJEEDO.LHEAPLJAMNK;
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH;
		PMCJALLLINC = FAGMGGJEEDO.PMCJALLLINC;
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BLMGEAEGHLC != 0)
		{
			num ^= BLMGEAEGHLC.GetHashCode();
		}
		if (PPKCPCNMHNA != 0)
		{
			num ^= PPKCPCNMHNA.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (GNKEJMDENCH != null)
		{
			num ^= LGIBKMJCLAD.GetHashCode();
		}
		if (NGEPMPGLMFL != 0)
		{
			num ^= NGEPMPGLMFL.GetHashCode();
		}
		if (FGEPELLDAFP != 0)
		{
			num ^= FGEPELLDAFP.GetHashCode();
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num ^= AMAINBNGKAK.GetHashCode();
		}
		if (CBNAOOBEJIA != 0)
		{
			num ^= CBNAOOBEJIA.GetHashCode();
		}
		return num;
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
				BLMGEAEGHLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PPKCPCNMHNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (GNKEJMDENCH == null)
				{
					GNKEJMDENCH = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(GNKEJMDENCH);
				break;
			case 48u:
				NGEPMPGLMFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				FGEPELLDAFP = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				AMAINBNGKAK = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				CBNAOOBEJIA = NJLELAOLJLP.ReadUInt32();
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
		if (BLMGEAEGHLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLMGEAEGHLC);
		}
		if (PPKCPCNMHNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPKCPCNMHNA);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (GNKEJMDENCH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LGIBKMJCLAD);
		}
		if (NGEPMPGLMFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGEPMPGLMFL);
		}
		if (FGEPELLDAFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGEPELLDAFP);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AMAINBNGKAK);
		}
		if (CBNAOOBEJIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBNAOOBEJIA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HECEJNCEHMN Clone()
	{
		return new HECEJNCEHMN(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BLMGEAEGHLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BLMGEAEGHLC);
		}
		if (PPKCPCNMHNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PPKCPCNMHNA);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (GNKEJMDENCH != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(LGIBKMJCLAD);
		}
		if (NGEPMPGLMFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NGEPMPGLMFL);
		}
		if (FGEPELLDAFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FGEPELLDAFP);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(AMAINBNGKAK);
		}
		if (CBNAOOBEJIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(CBNAOOBEJIA);
		}
	}
}
