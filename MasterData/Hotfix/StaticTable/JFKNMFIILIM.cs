using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JFKNMFIILIM : FNJFJGIKAEC, IMessage<JFKNMFIILIM>, IMessage, IEquatable<JFKNMFIILIM>, IDeepCloneable<JFKNMFIILIM>
{
	private static readonly MessageParser<JFKNMFIILIM> MMNJJHHIGGP = new MessageParser<JFKNMFIILIM>(() => new JFKNMFIILIM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BCLCHBPEOCK = 2;

	private JPKBLHJDOAI GLHPLMGLJEL;

	public const int KMCNLJABLDD = 3;

	private int LNGMKIADAFI;

	public const int EOOOKMAPCGN = 4;

	private uint KPNMPGHBHKB;

	public const int JPHJBEMLCJD = 5;

	private string FNFPJOBCCOL = "";

	public const int AGDNIOKNPLO = 6;

	private string GGIMNNKFBOO = "";

	public const int HCMINNDKINK = 7;

	private string GAJBDJKBBPP = "";

	public const int IEJNFHKCHMD = 8;

	private string CJOBJFLBBMK = "";

	[DebuggerNonUserCode]
	public static MessageParser<JFKNMFIILIM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2IngredientReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI DLADOOCHPIB
	{
		get
		{
			return GLHPLMGLJEL;
		}
		set
		{
			GLHPLMGLJEL = value;
		}
	}

	[DebuggerNonUserCode]
	public int PFGBEPCKGDD
	{
		get
		{
			return LNGMKIADAFI;
		}
		set
		{
			LNGMKIADAFI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BLPGNMGGIFG
	{
		get
		{
			return KPNMPGHBHKB;
		}
		set
		{
			KPNMPGHBHKB = value;
		}
	}

	[DebuggerNonUserCode]
	public string GIGFPGOLIPK
	{
		get
		{
			return FNFPJOBCCOL;
		}
		set
		{
			FNFPJOBCCOL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BABBFMCHIIC
	{
		get
		{
			return GGIMNNKFBOO;
		}
		set
		{
			GGIMNNKFBOO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PDBOBGMPNJD
	{
		get
		{
			return GAJBDJKBBPP;
		}
		set
		{
			GAJBDJKBBPP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JBPAFBIEEHI
	{
		get
		{
			return CJOBJFLBBMK;
		}
		set
		{
			CJOBJFLBBMK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI PCLNCKJKHCF => DLADOOCHPIB;

	public int JHBOJCCKHKK => PFGBEPCKGDD;

	public uint FLOOJMPIEDH => BLPGNMGGIFG;

	public string ANOHIOPMODN => GIGFPGOLIPK;

	public string INAIBKPFGDB => BABBFMCHIIC;

	public string FMOLJFPHPLF => PDBOBGMPNJD;

	public string KFGLINDKAPH => JBPAFBIEEHI;

	[DebuggerNonUserCode]
	public JFKNMFIILIM()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GLHPLMGLJEL != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DLADOOCHPIB);
		}
		if (PFGBEPCKGDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(PFGBEPCKGDD);
		}
		if (BLPGNMGGIFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BLPGNMGGIFG);
		}
		if (GIGFPGOLIPK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GIGFPGOLIPK);
		}
		if (BABBFMCHIIC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(BABBFMCHIIC);
		}
		if (PDBOBGMPNJD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(PDBOBGMPNJD);
		}
		if (JBPAFBIEEHI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(JBPAFBIEEHI);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JFKNMFIILIM FAGMGGJEEDO)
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
		if (!object.Equals(DLADOOCHPIB, FAGMGGJEEDO.DLADOOCHPIB))
		{
			return false;
		}
		if (PFGBEPCKGDD != FAGMGGJEEDO.PFGBEPCKGDD)
		{
			return false;
		}
		if (BLPGNMGGIFG != FAGMGGJEEDO.BLPGNMGGIFG)
		{
			return false;
		}
		if (GIGFPGOLIPK != FAGMGGJEEDO.GIGFPGOLIPK)
		{
			return false;
		}
		if (BABBFMCHIIC != FAGMGGJEEDO.BABBFMCHIIC)
		{
			return false;
		}
		if (PDBOBGMPNJD != FAGMGGJEEDO.PDBOBGMPNJD)
		{
			return false;
		}
		if (JBPAFBIEEHI != FAGMGGJEEDO.JBPAFBIEEHI)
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
		if (GLHPLMGLJEL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DLADOOCHPIB);
		}
		if (PFGBEPCKGDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PFGBEPCKGDD);
		}
		if (BLPGNMGGIFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLPGNMGGIFG);
		}
		if (GIGFPGOLIPK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GIGFPGOLIPK);
		}
		if (BABBFMCHIIC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BABBFMCHIIC);
		}
		if (PDBOBGMPNJD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PDBOBGMPNJD);
		}
		if (JBPAFBIEEHI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JBPAFBIEEHI);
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
		if (GLHPLMGLJEL != null)
		{
			num ^= DLADOOCHPIB.GetHashCode();
		}
		if (PFGBEPCKGDD != 0)
		{
			num ^= PFGBEPCKGDD.GetHashCode();
		}
		if (BLPGNMGGIFG != 0)
		{
			num ^= BLPGNMGGIFG.GetHashCode();
		}
		if (GIGFPGOLIPK.Length != 0)
		{
			num ^= GIGFPGOLIPK.GetHashCode();
		}
		if (BABBFMCHIIC.Length != 0)
		{
			num ^= BABBFMCHIIC.GetHashCode();
		}
		if (PDBOBGMPNJD.Length != 0)
		{
			num ^= PDBOBGMPNJD.GetHashCode();
		}
		if (JBPAFBIEEHI.Length != 0)
		{
			num ^= JBPAFBIEEHI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JFKNMFIILIM Clone()
	{
		return new JFKNMFIILIM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JFKNMFIILIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GLHPLMGLJEL != null)
		{
			if (GLHPLMGLJEL == null)
			{
				GLHPLMGLJEL = new JPKBLHJDOAI();
			}
			DLADOOCHPIB.MergeFrom(FAGMGGJEEDO.DLADOOCHPIB);
		}
		if (FAGMGGJEEDO.PFGBEPCKGDD != 0)
		{
			PFGBEPCKGDD = FAGMGGJEEDO.PFGBEPCKGDD;
		}
		if (FAGMGGJEEDO.BLPGNMGGIFG != 0)
		{
			BLPGNMGGIFG = FAGMGGJEEDO.BLPGNMGGIFG;
		}
		if (FAGMGGJEEDO.GIGFPGOLIPK.Length != 0)
		{
			GIGFPGOLIPK = FAGMGGJEEDO.GIGFPGOLIPK;
		}
		if (FAGMGGJEEDO.BABBFMCHIIC.Length != 0)
		{
			BABBFMCHIIC = FAGMGGJEEDO.BABBFMCHIIC;
		}
		if (FAGMGGJEEDO.PDBOBGMPNJD.Length != 0)
		{
			PDBOBGMPNJD = FAGMGGJEEDO.PDBOBGMPNJD;
		}
		if (FAGMGGJEEDO.JBPAFBIEEHI.Length != 0)
		{
			JBPAFBIEEHI = FAGMGGJEEDO.JBPAFBIEEHI;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JFKNMFIILIM);
	}

	[DebuggerNonUserCode]
	public JFKNMFIILIM(JFKNMFIILIM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DLADOOCHPIB = ((FAGMGGJEEDO.GLHPLMGLJEL != null) ? FAGMGGJEEDO.DLADOOCHPIB.Clone() : null);
		LNGMKIADAFI = FAGMGGJEEDO.LNGMKIADAFI;
		KPNMPGHBHKB = FAGMGGJEEDO.KPNMPGHBHKB;
		FNFPJOBCCOL = FAGMGGJEEDO.FNFPJOBCCOL;
		GGIMNNKFBOO = FAGMGGJEEDO.GGIMNNKFBOO;
		GAJBDJKBBPP = FAGMGGJEEDO.GAJBDJKBBPP;
		CJOBJFLBBMK = FAGMGGJEEDO.CJOBJFLBBMK;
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
				if (GLHPLMGLJEL == null)
				{
					GLHPLMGLJEL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GLHPLMGLJEL);
				break;
			case 24u:
				PFGBEPCKGDD = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				BLPGNMGGIFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				GIGFPGOLIPK = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				BABBFMCHIIC = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				PDBOBGMPNJD = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				JBPAFBIEEHI = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
