using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KDGEDELEBBG : FNJFJGIKAEC, IMessage<KDGEDELEBBG>, IMessage, IEquatable<KDGEDELEBBG>, IDeepCloneable<KDGEDELEBBG>
{
	private static readonly MessageParser<KDGEDELEBBG> MMNJJHHIGGP = new MessageParser<KDGEDELEBBG>(() => new KDGEDELEBBG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LFLAEIIDCJM = 2;

	private uint PBBNAKBOMHM;

	public const int MIEIOJGLLAA = 3;

	private uint NDNEPPAJOCG;

	public const int NCMNFMKADIF = 4;

	private string PCFBJKNOHKN = "";

	public const int JNLHIGIBJAB = 5;

	private string CEEFBHBOAPF = "";

	public const int EOHEDGBLBHD = 6;

	private JPKBLHJDOAI EAHJFPAKIOH;

	[DebuggerNonUserCode]
	public static MessageParser<KDGEDELEBBG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovHeroWeightReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint AAONECJLHKO
	{
		get
		{
			return PBBNAKBOMHM;
		}
		set
		{
			PBBNAKBOMHM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMKCFECAECL
	{
		get
		{
			return NDNEPPAJOCG;
		}
		set
		{
			NDNEPPAJOCG = value;
		}
	}

	[DebuggerNonUserCode]
	public string JJIGFHJPALF
	{
		get
		{
			return PCFBJKNOHKN;
		}
		set
		{
			PCFBJKNOHKN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JMINAJFPGHL
	{
		get
		{
			return CEEFBHBOAPF;
		}
		set
		{
			CEEFBHBOAPF = ProtoPreconditions.CheckNotNull(value, "value");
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CPBPFDKKJGN => AAONECJLHKO;

	public uint JHNIEANCIKL => OMKCFECAECL;

	public string GCILOCPPBFK => JJIGFHJPALF;

	public string DEEOIDMIMBD => JMINAJFPGHL;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AAONECJLHKO != 0)
		{
			num ^= AAONECJLHKO.GetHashCode();
		}
		if (OMKCFECAECL != 0)
		{
			num ^= OMKCFECAECL.GetHashCode();
		}
		if (JJIGFHJPALF.Length != 0)
		{
			num ^= JJIGFHJPALF.GetHashCode();
		}
		if (JMINAJFPGHL.Length != 0)
		{
			num ^= JMINAJFPGHL.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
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
		if (AAONECJLHKO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AAONECJLHKO);
		}
		if (OMKCFECAECL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMKCFECAECL);
		}
		if (JJIGFHJPALF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJIGFHJPALF);
		}
		if (JMINAJFPGHL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JMINAJFPGHL);
		}
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KDGEDELEBBG()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KDGEDELEBBG FAGMGGJEEDO)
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
		if (AAONECJLHKO != FAGMGGJEEDO.AAONECJLHKO)
		{
			return false;
		}
		if (OMKCFECAECL != FAGMGGJEEDO.OMKCFECAECL)
		{
			return false;
		}
		if (JJIGFHJPALF != FAGMGGJEEDO.JJIGFHJPALF)
		{
			return false;
		}
		if (JMINAJFPGHL != FAGMGGJEEDO.JMINAJFPGHL)
		{
			return false;
		}
		if (!object.Equals(ODABMLGKIBL, FAGMGGJEEDO.ODABMLGKIBL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDGEDELEBBG);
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
				AAONECJLHKO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OMKCFECAECL = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				JJIGFHJPALF = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				JMINAJFPGHL = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KDGEDELEBBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.AAONECJLHKO != 0)
		{
			AAONECJLHKO = FAGMGGJEEDO.AAONECJLHKO;
		}
		if (FAGMGGJEEDO.OMKCFECAECL != 0)
		{
			OMKCFECAECL = FAGMGGJEEDO.OMKCFECAECL;
		}
		if (FAGMGGJEEDO.JJIGFHJPALF.Length != 0)
		{
			JJIGFHJPALF = FAGMGGJEEDO.JJIGFHJPALF;
		}
		if (FAGMGGJEEDO.JMINAJFPGHL.Length != 0)
		{
			JMINAJFPGHL = FAGMGGJEEDO.JMINAJFPGHL;
		}
		if (FAGMGGJEEDO.EAHJFPAKIOH != null)
		{
			if (EAHJFPAKIOH == null)
			{
				EAHJFPAKIOH = new JPKBLHJDOAI();
			}
			ODABMLGKIBL.MergeFrom(FAGMGGJEEDO.ODABMLGKIBL);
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
		if (AAONECJLHKO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AAONECJLHKO);
		}
		if (OMKCFECAECL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMKCFECAECL);
		}
		if (JJIGFHJPALF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JJIGFHJPALF);
		}
		if (JMINAJFPGHL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(JMINAJFPGHL);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
	}

	[DebuggerNonUserCode]
	public KDGEDELEBBG Clone()
	{
		return new KDGEDELEBBG(this);
	}

	[DebuggerNonUserCode]
	public KDGEDELEBBG(KDGEDELEBBG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PBBNAKBOMHM = FAGMGGJEEDO.PBBNAKBOMHM;
		NDNEPPAJOCG = FAGMGGJEEDO.NDNEPPAJOCG;
		PCFBJKNOHKN = FAGMGGJEEDO.PCFBJKNOHKN;
		CEEFBHBOAPF = FAGMGGJEEDO.CEEFBHBOAPF;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
