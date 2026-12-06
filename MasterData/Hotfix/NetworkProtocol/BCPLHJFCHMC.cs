using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;
using ProtoObject;

public sealed class BCPLHJFCHMC : IMessage<BCPLHJFCHMC>, IMessage, IEquatable<BCPLHJFCHMC>, IDeepCloneable<BCPLHJFCHMC>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class PPNAOPCALHO
	{
		public enum APCGJLFELBL
		{
			[OriginalName("None")]
			None,
			[OriginalName("EventTree")]
			EventTree,
			[OriginalName("Item")]
			Item,
			[OriginalName("Slg")]
			Slg,
			[OriginalName("GlobalWarn")]
			GlobalWarn,
			[OriginalName("Interaction")]
			Interaction
		}

		public enum EOIPFJBGIGC
		{
			[OriginalName("Normal")]
			Normal,
			[OriginalName("Permanent")]
			Permanent
		}
	}

	private static readonly MessageParser<BCPLHJFCHMC> MMNJJHHIGGP = new MessageParser<BCPLHJFCHMC>(() => new BCPLHJFCHMC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DCPNIIOJOCH = 2;

	private uint APNMEOPBCKI;

	public const int ODMNCJHMPPG = 3;

	private Timestamp ONEDJGHJKGK;

	public const int JHNFLJGMLJN = 4;

	private Duration OCCELBOOKHD;

	public const int MMNFANMFJIB = 5;

	private Duration BOLOBAIKBAF;

	public const int GGKFBHKANLA = 6;

	private uint ANIGEPFCIAD;

	public const int NBOOAHDCEKD = 7;

	private uint EHCKIMFKAOK;

	public const int HOACFIIJANL = 8;

	private PPNAOPCALHO.APCGJLFELBL IFDIDKAAOJG;

	public const int PLPHHLANONE = 9;

	private PPNAOPCALHO.EOIPFJBGIGC HHGPMCPFEOL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BCPLHJFCHMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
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
	[GeneratedCode("protoc", null)]
	public uint MCGAGLHLLPG
	{
		get
		{
			return APNMEOPBCKI;
		}
		set
		{
			APNMEOPBCKI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Timestamp EMJLCACDJDI
	{
		get
		{
			return ONEDJGHJKGK;
		}
		set
		{
			ONEDJGHJKGK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Duration FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Duration ILFBFPADBAP
	{
		get
		{
			return BOLOBAIKBAF;
		}
		set
		{
			BOLOBAIKBAF = value;
		}
	}

	[GeneratedCode("protoc", null)]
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
	[GeneratedCode("protoc", null)]
	public uint HBLLANIANHO
	{
		get
		{
			return EHCKIMFKAOK;
		}
		set
		{
			EHCKIMFKAOK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PPNAOPCALHO.APCGJLFELBL MAAHNFPPCKM
	{
		get
		{
			return IFDIDKAAOJG;
		}
		set
		{
			IFDIDKAAOJG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PPNAOPCALHO.EOIPFJBGIGC NFFKJPBFJEF
	{
		get
		{
			return HHGPMCPFEOL;
		}
		set
		{
			HHGPMCPFEOL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BCPLHJFCHMC(BCPLHJFCHMC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		ONEDJGHJKGK = ((FAGMGGJEEDO.ONEDJGHJKGK != null) ? FAGMGGJEEDO.ONEDJGHJKGK.Clone() : null);
		OCCELBOOKHD = ((FAGMGGJEEDO.OCCELBOOKHD != null) ? FAGMGGJEEDO.OCCELBOOKHD.Clone() : null);
		BOLOBAIKBAF = ((FAGMGGJEEDO.BOLOBAIKBAF != null) ? FAGMGGJEEDO.BOLOBAIKBAF.Clone() : null);
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		EHCKIMFKAOK = FAGMGGJEEDO.EHCKIMFKAOK;
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		HHGPMCPFEOL = FAGMGGJEEDO.HHGPMCPFEOL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BCPLHJFCHMC FAGMGGJEEDO)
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
		if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
		{
			return false;
		}
		if (!object.Equals(EMJLCACDJDI, FAGMGGJEEDO.EMJLCACDJDI))
		{
			return false;
		}
		if (!object.Equals(FHGFCABIMMN, FAGMGGJEEDO.FHGFCABIMMN))
		{
			return false;
		}
		if (!object.Equals(ILFBFPADBAP, FAGMGGJEEDO.ILFBFPADBAP))
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (HBLLANIANHO != FAGMGGJEEDO.HBLLANIANHO)
		{
			return false;
		}
		if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
		{
			return false;
		}
		if (NFFKJPBFJEF != FAGMGGJEEDO.NFFKJPBFJEF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MCGAGLHLLPG != 0)
		{
			num ^= MCGAGLHLLPG.GetHashCode();
		}
		if (ONEDJGHJKGK != null)
		{
			num ^= EMJLCACDJDI.GetHashCode();
		}
		if (OCCELBOOKHD != null)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (BOLOBAIKBAF != null)
		{
			num ^= ILFBFPADBAP.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (HBLLANIANHO != 0)
		{
			num ^= HBLLANIANHO.GetHashCode();
		}
		if (MAAHNFPPCKM != PPNAOPCALHO.APCGJLFELBL.None)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		if (NFFKJPBFJEF != PPNAOPCALHO.EOIPFJBGIGC.Normal)
		{
			num ^= NFFKJPBFJEF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
		}
		if (ONEDJGHJKGK != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(EMJLCACDJDI);
		}
		if (OCCELBOOKHD != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(FHGFCABIMMN);
		}
		if (BOLOBAIKBAF != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(ILFBFPADBAP);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (HBLLANIANHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HBLLANIANHO);
		}
		if (MAAHNFPPCKM != PPNAOPCALHO.APCGJLFELBL.None)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteEnum((int)MAAHNFPPCKM);
		}
		if (NFFKJPBFJEF != PPNAOPCALHO.EOIPFJBGIGC.Normal)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteEnum((int)NFFKJPBFJEF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BCPLHJFCHMC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BCPLHJFCHMC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BCPLHJFCHMC Clone()
	{
		return new BCPLHJFCHMC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MCGAGLHLLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
		}
		if (ONEDJGHJKGK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EMJLCACDJDI);
		}
		if (OCCELBOOKHD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FHGFCABIMMN);
		}
		if (BOLOBAIKBAF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ILFBFPADBAP);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (HBLLANIANHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBLLANIANHO);
		}
		if (MAAHNFPPCKM != PPNAOPCALHO.APCGJLFELBL.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MAAHNFPPCKM);
		}
		if (NFFKJPBFJEF != PPNAOPCALHO.EOIPFJBGIGC.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NFFKJPBFJEF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BCPLHJFCHMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
		{
			MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
		}
		if (FAGMGGJEEDO.ONEDJGHJKGK != null)
		{
			if (ONEDJGHJKGK == null)
			{
				EMJLCACDJDI = new Timestamp();
			}
			EMJLCACDJDI.MergeFrom(FAGMGGJEEDO.EMJLCACDJDI);
		}
		if (FAGMGGJEEDO.OCCELBOOKHD != null)
		{
			if (OCCELBOOKHD == null)
			{
				FHGFCABIMMN = new Duration();
			}
			FHGFCABIMMN.MergeFrom(FAGMGGJEEDO.FHGFCABIMMN);
		}
		if (FAGMGGJEEDO.BOLOBAIKBAF != null)
		{
			if (BOLOBAIKBAF == null)
			{
				ILFBFPADBAP = new Duration();
			}
			ILFBFPADBAP.MergeFrom(FAGMGGJEEDO.ILFBFPADBAP);
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.HBLLANIANHO != 0)
		{
			HBLLANIANHO = FAGMGGJEEDO.HBLLANIANHO;
		}
		if (FAGMGGJEEDO.MAAHNFPPCKM != PPNAOPCALHO.APCGJLFELBL.None)
		{
			MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
		}
		if (FAGMGGJEEDO.NFFKJPBFJEF != PPNAOPCALHO.EOIPFJBGIGC.Normal)
		{
			NFFKJPBFJEF = FAGMGGJEEDO.NFFKJPBFJEF;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (ONEDJGHJKGK == null)
				{
					EMJLCACDJDI = new Timestamp();
				}
				NJLELAOLJLP.ReadMessage(EMJLCACDJDI);
				break;
			case 34u:
				if (OCCELBOOKHD == null)
				{
					FHGFCABIMMN = new Duration();
				}
				NJLELAOLJLP.ReadMessage(FHGFCABIMMN);
				break;
			case 42u:
				if (BOLOBAIKBAF == null)
				{
					ILFBFPADBAP = new Duration();
				}
				NJLELAOLJLP.ReadMessage(ILFBFPADBAP);
				break;
			case 48u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				HBLLANIANHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				MAAHNFPPCKM = (PPNAOPCALHO.APCGJLFELBL)NJLELAOLJLP.ReadEnum();
				break;
			case 72u:
				NFFKJPBFJEF = (PPNAOPCALHO.EOIPFJBGIGC)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}
}
