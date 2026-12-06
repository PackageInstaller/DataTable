using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class POMENHEFJAN : FNJFJGIKAEC, IMessage<POMENHEFJAN>, IMessage, IEquatable<POMENHEFJAN>, IDeepCloneable<POMENHEFJAN>
{
	private static readonly MessageParser<POMENHEFJAN> MMNJJHHIGGP = new MessageParser<POMENHEFJAN>(() => new POMENHEFJAN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ONJGMMEEGML = 2;

	private uint AGBNJAKBEIP;

	public const int LEAOCBCNCAM = 3;

	private uint FNLCAAKKCLP;

	public const int IAHMOPNDHGG = 4;

	private uint DCDIJLDOKIF;

	public const int FHJHAOCGCGK = 5;

	private uint NIKHMKKNHML;

	public const int PFOPNGNEJKE = 6;

	private uint GNPEHJEBGJH;

	public const int EHMCEOPDNON = 7;

	private uint AEDFIGIKDGN;

	public const int MGIIHPFJMON = 8;

	private uint NJNBELPBDDN;

	public const int PCEOMEMGBFI = 9;

	private static readonly MapField<uint, uint>.Codec NHLJEFLDGFA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> EDBICNOCBMC = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<POMENHEFJAN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimSynthesisOrderReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MKBNKOMKGBK
	{
		get
		{
			return AGBNJAKBEIP;
		}
		set
		{
			AGBNJAKBEIP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JPLJCGADNKO
	{
		get
		{
			return FNLCAAKKCLP;
		}
		set
		{
			FNLCAAKKCLP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OGIMJEELNCK
	{
		get
		{
			return DCDIJLDOKIF;
		}
		set
		{
			DCDIJLDOKIF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JKFPJNDPOJN
	{
		get
		{
			return NIKHMKKNHML;
		}
		set
		{
			NIKHMKKNHML = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ICLDGKPEDPI
	{
		get
		{
			return GNPEHJEBGJH;
		}
		set
		{
			GNPEHJEBGJH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GGOHFKIKMIH
	{
		get
		{
			return AEDFIGIKDGN;
		}
		set
		{
			AEDFIGIKDGN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BCPDMODKFJL
	{
		get
		{
			return NJNBELPBDDN;
		}
		set
		{
			NJNBELPBDDN = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> DHFGHBJBBDI => EDBICNOCBMC;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint EHCDALGHFBB => MKBNKOMKGBK;

	public uint DIOCCGNIOAF => JPLJCGADNKO;

	public uint IFIALDOAHHK => OGIMJEELNCK;

	public uint JCEEBDHIOIG => JKFPJNDPOJN;

	public uint JENAJPOLPIB => ICLDGKPEDPI;

	public uint LIAFGAGKBOE => GGOHFKIKMIH;

	public uint HLDCEKGDPNC => BCPDMODKFJL;

	public MapField<uint, uint> LPJGALKPCOI => DHFGHBJBBDI;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public POMENHEFJAN()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(POMENHEFJAN FAGMGGJEEDO)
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
		if (MKBNKOMKGBK != FAGMGGJEEDO.MKBNKOMKGBK)
		{
			return false;
		}
		if (JPLJCGADNKO != FAGMGGJEEDO.JPLJCGADNKO)
		{
			return false;
		}
		if (OGIMJEELNCK != FAGMGGJEEDO.OGIMJEELNCK)
		{
			return false;
		}
		if (JKFPJNDPOJN != FAGMGGJEEDO.JKFPJNDPOJN)
		{
			return false;
		}
		if (ICLDGKPEDPI != FAGMGGJEEDO.ICLDGKPEDPI)
		{
			return false;
		}
		if (GGOHFKIKMIH != FAGMGGJEEDO.GGOHFKIKMIH)
		{
			return false;
		}
		if (BCPDMODKFJL != FAGMGGJEEDO.BCPDMODKFJL)
		{
			return false;
		}
		if (!DHFGHBJBBDI.Equals(FAGMGGJEEDO.DHFGHBJBBDI))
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
		if (MKBNKOMKGBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKBNKOMKGBK);
		}
		if (JPLJCGADNKO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPLJCGADNKO);
		}
		if (OGIMJEELNCK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGIMJEELNCK);
		}
		if (JKFPJNDPOJN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JKFPJNDPOJN);
		}
		if (ICLDGKPEDPI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICLDGKPEDPI);
		}
		if (GGOHFKIKMIH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GGOHFKIKMIH);
		}
		if (BCPDMODKFJL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCPDMODKFJL);
		}
		return num + EDBICNOCBMC.CalculateSize(NHLJEFLDGFA);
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
				MKBNKOMKGBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JPLJCGADNKO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OGIMJEELNCK = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JKFPJNDPOJN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				ICLDGKPEDPI = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				GGOHFKIKMIH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				BCPDMODKFJL = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				EDBICNOCBMC.AddEntriesFrom(NJLELAOLJLP, NHLJEFLDGFA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(POMENHEFJAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MKBNKOMKGBK != 0)
			{
				MKBNKOMKGBK = FAGMGGJEEDO.MKBNKOMKGBK;
			}
			if (FAGMGGJEEDO.JPLJCGADNKO != 0)
			{
				JPLJCGADNKO = FAGMGGJEEDO.JPLJCGADNKO;
			}
			if (FAGMGGJEEDO.OGIMJEELNCK != 0)
			{
				OGIMJEELNCK = FAGMGGJEEDO.OGIMJEELNCK;
			}
			if (FAGMGGJEEDO.JKFPJNDPOJN != 0)
			{
				JKFPJNDPOJN = FAGMGGJEEDO.JKFPJNDPOJN;
			}
			if (FAGMGGJEEDO.ICLDGKPEDPI != 0)
			{
				ICLDGKPEDPI = FAGMGGJEEDO.ICLDGKPEDPI;
			}
			if (FAGMGGJEEDO.GGOHFKIKMIH != 0)
			{
				GGOHFKIKMIH = FAGMGGJEEDO.GGOHFKIKMIH;
			}
			if (FAGMGGJEEDO.BCPDMODKFJL != 0)
			{
				BCPDMODKFJL = FAGMGGJEEDO.BCPDMODKFJL;
			}
			EDBICNOCBMC.Add(FAGMGGJEEDO.EDBICNOCBMC);
		}
	}

	[DebuggerNonUserCode]
	public POMENHEFJAN(POMENHEFJAN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AGBNJAKBEIP = FAGMGGJEEDO.AGBNJAKBEIP;
		FNLCAAKKCLP = FAGMGGJEEDO.FNLCAAKKCLP;
		DCDIJLDOKIF = FAGMGGJEEDO.DCDIJLDOKIF;
		NIKHMKKNHML = FAGMGGJEEDO.NIKHMKKNHML;
		GNPEHJEBGJH = FAGMGGJEEDO.GNPEHJEBGJH;
		AEDFIGIKDGN = FAGMGGJEEDO.AEDFIGIKDGN;
		NJNBELPBDDN = FAGMGGJEEDO.NJNBELPBDDN;
		EDBICNOCBMC = FAGMGGJEEDO.EDBICNOCBMC.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as POMENHEFJAN);
	}

	[DebuggerNonUserCode]
	public POMENHEFJAN Clone()
	{
		return new POMENHEFJAN(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MKBNKOMKGBK != 0)
		{
			num ^= MKBNKOMKGBK.GetHashCode();
		}
		if (JPLJCGADNKO != 0)
		{
			num ^= JPLJCGADNKO.GetHashCode();
		}
		if (OGIMJEELNCK != 0)
		{
			num ^= OGIMJEELNCK.GetHashCode();
		}
		if (JKFPJNDPOJN != 0)
		{
			num ^= JKFPJNDPOJN.GetHashCode();
		}
		if (ICLDGKPEDPI != 0)
		{
			num ^= ICLDGKPEDPI.GetHashCode();
		}
		if (GGOHFKIKMIH != 0)
		{
			num ^= GGOHFKIKMIH.GetHashCode();
		}
		if (BCPDMODKFJL != 0)
		{
			num ^= BCPDMODKFJL.GetHashCode();
		}
		return num ^ DHFGHBJBBDI.GetHashCode();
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
		if (MKBNKOMKGBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MKBNKOMKGBK);
		}
		if (JPLJCGADNKO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JPLJCGADNKO);
		}
		if (OGIMJEELNCK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OGIMJEELNCK);
		}
		if (JKFPJNDPOJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JKFPJNDPOJN);
		}
		if (ICLDGKPEDPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(ICLDGKPEDPI);
		}
		if (GGOHFKIKMIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GGOHFKIKMIH);
		}
		if (BCPDMODKFJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BCPDMODKFJL);
		}
		EDBICNOCBMC.WriteTo(PIDKCNDGKEF, NHLJEFLDGFA);
	}
}
