using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GHFEFGAOKDF : FNJFJGIKAEC, IMessage<GHFEFGAOKDF>, IMessage, IEquatable<GHFEFGAOKDF>, IDeepCloneable<GHFEFGAOKDF>
{
	private static readonly MessageParser<GHFEFGAOKDF> MMNJJHHIGGP = new MessageParser<GHFEFGAOKDF>(() => new GHFEFGAOKDF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int KBHEEMIDNPM = 3;

	private string JDFPCIMGDKN = "";

	public const int LKMFBFFEDAK = 4;

	private uint JIBLHLBHOCC;

	public const int EOHEDGBLBHD = 5;

	private string EAHJFPAKIOH = "";

	public const int EMOIJKNKBDJ = 6;

	private bool ELOOJIBOGJO;

	[DebuggerNonUserCode]
	public static MessageParser<GHFEFGAOKDF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChapterCgCsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string AJCPDFKMMIH
	{
		get
		{
			return JDFPCIMGDKN;
		}
		set
		{
			JDFPCIMGDKN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public string ODABMLGKIBL
	{
		get
		{
			return EAHJFPAKIOH;
		}
		set
		{
			EAHJFPAKIOH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool CLPGOAKMEDD
	{
		get
		{
			return ELOOJIBOGJO;
		}
		set
		{
			ELOOJIBOGJO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string PAAGKCEAOCH => AJCPDFKMMIH;

	public uint PAPNJOHELJJ => GICFPAGICGE;

	public string EFAOABPGIJN => ODABMLGKIBL;

	public bool CEFNODENJHB => CLPGOAKMEDD;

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
		if (AJCPDFKMMIH.Length != 0)
		{
			num ^= AJCPDFKMMIH.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (ODABMLGKIBL.Length != 0)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (CLPGOAKMEDD)
		{
			num ^= CLPGOAKMEDD.GetHashCode();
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
		if (AJCPDFKMMIH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(AJCPDFKMMIH);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (ODABMLGKIBL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(ODABMLGKIBL);
		}
		if (CLPGOAKMEDD)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(CLPGOAKMEDD);
		}
	}

	[DebuggerNonUserCode]
	public GHFEFGAOKDF Clone()
	{
		return new GHFEFGAOKDF(this);
	}

	[DebuggerNonUserCode]
	public GHFEFGAOKDF()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(GHFEFGAOKDF FAGMGGJEEDO)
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
		if (AJCPDFKMMIH != FAGMGGJEEDO.AJCPDFKMMIH)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (ODABMLGKIBL != FAGMGGJEEDO.ODABMLGKIBL)
		{
			return false;
		}
		if (CLPGOAKMEDD != FAGMGGJEEDO.CLPGOAKMEDD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (AJCPDFKMMIH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AJCPDFKMMIH);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (ODABMLGKIBL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ODABMLGKIBL);
		}
		if (CLPGOAKMEDD)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GHFEFGAOKDF(GHFEFGAOKDF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		JDFPCIMGDKN = FAGMGGJEEDO.JDFPCIMGDKN;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		EAHJFPAKIOH = FAGMGGJEEDO.EAHJFPAKIOH;
		ELOOJIBOGJO = FAGMGGJEEDO.ELOOJIBOGJO;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHFEFGAOKDF);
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
				AJCPDFKMMIH = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				ODABMLGKIBL = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				CLPGOAKMEDD = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GHFEFGAOKDF FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.AJCPDFKMMIH.Length != 0)
		{
			AJCPDFKMMIH = FAGMGGJEEDO.AJCPDFKMMIH;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.ODABMLGKIBL.Length != 0)
		{
			ODABMLGKIBL = FAGMGGJEEDO.ODABMLGKIBL;
		}
		if (FAGMGGJEEDO.CLPGOAKMEDD)
		{
			CLPGOAKMEDD = FAGMGGJEEDO.CLPGOAKMEDD;
		}
	}
}
