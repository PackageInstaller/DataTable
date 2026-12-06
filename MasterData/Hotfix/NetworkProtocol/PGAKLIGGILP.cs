using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PGAKLIGGILP : IMessage<PGAKLIGGILP>, IMessage, IEquatable<PGAKLIGGILP>, IDeepCloneable<PGAKLIGGILP>, IBufferMessage
{
	private static readonly MessageParser<PGAKLIGGILP> MMNJJHHIGGP = new MessageParser<PGAKLIGGILP>(() => new PGAKLIGGILP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MEAEGCJFFKM = 1;

	private uint EGMIANOLCND;

	public const int KNPLGCJIAMO = 2;

	private ulong FNBDIEJNGMI;

	public const int LGGHMEGCALN = 3;

	private uint MJLALMLBKDN;

	public const int OGLAIJFCCMC = 4;

	private uint DKPKAHOMFFC;

	public const int IACFADAFLIG = 5;

	private NODFEJPDEFA AKPNOFKMICD;

	public const int FDKHLMIMDFN = 6;

	private uint KNMOEHPGIFE;

	public const int ECFFEMDDMEJ = 7;

	private ulong CAOKNMNNNPI;

	public const int AJGHLHBEOFP = 41;

	private FABGEBHBMIO OIHCPBDFLFM;

	public const int KKCLMABKAMD = 42;

	private DEDEIGCPGFJ NKDJPADLFOA;

	public const int AEDCMMPMLMI = 43;

	private int IBECAPDNPNA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PGAKLIGGILP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(37);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ECLFLBFACLB
	{
		get
		{
			return EGMIANOLCND;
		}
		set
		{
			EGMIANOLCND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BJJDGJBHGNC
	{
		get
		{
			return DKPKAHOMFFC;
		}
		set
		{
			DKPKAHOMFFC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NODFEJPDEFA OJAABOLCFIE
	{
		get
		{
			return AKPNOFKMICD;
		}
		set
		{
			AKPNOFKMICD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong KLKBBKIKGDM
	{
		get
		{
			return CAOKNMNNNPI;
		}
		set
		{
			CAOKNMNNNPI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FABGEBHBMIO DJILACNPKEM
	{
		get
		{
			return OIHCPBDFLFM;
		}
		set
		{
			OIHCPBDFLFM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DEDEIGCPGFJ FMJOKIGDJPB
	{
		get
		{
			return NKDJPADLFOA;
		}
		set
		{
			NKDJPADLFOA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HAHOLOBGKDK
	{
		get
		{
			return IBECAPDNPNA;
		}
		set
		{
			IBECAPDNPNA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGAKLIGGILP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ECLFLBFACLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ECLFLBFACLB);
		}
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(IDCDOBMGOKG);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)OJAABOLCFIE);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (KLKBBKIKGDM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt64(KLKBBKIKGDM);
		}
		if (OIHCPBDFLFM != null)
		{
			PIDKCNDGKEF.WriteRawTag(202, 2);
			PIDKCNDGKEF.WriteMessage(DJILACNPKEM);
		}
		if (NKDJPADLFOA != null)
		{
			PIDKCNDGKEF.WriteRawTag(210, 2);
			PIDKCNDGKEF.WriteMessage(FMJOKIGDJPB);
		}
		if (HAHOLOBGKDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 2);
			PIDKCNDGKEF.WriteInt32(HAHOLOBGKDK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				ECLFLBFACLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OJAABOLCFIE = (NODFEJPDEFA)NJLELAOLJLP.ReadEnum();
				break;
			case 48u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KLKBBKIKGDM = NJLELAOLJLP.ReadUInt64();
				break;
			case 330u:
				if (OIHCPBDFLFM == null)
				{
					DJILACNPKEM = new FABGEBHBMIO();
				}
				NJLELAOLJLP.ReadMessage(DJILACNPKEM);
				break;
			case 338u:
				if (NKDJPADLFOA == null)
				{
					FMJOKIGDJPB = new DEDEIGCPGFJ();
				}
				NJLELAOLJLP.ReadMessage(FMJOKIGDJPB);
				break;
			case 344u:
				HAHOLOBGKDK = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (ECLFLBFACLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ECLFLBFACLB);
		}
		if (IDCDOBMGOKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IDCDOBMGOKG);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (BJJDGJBHGNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OJAABOLCFIE);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (KLKBBKIKGDM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(KLKBBKIKGDM);
		}
		if (OIHCPBDFLFM != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DJILACNPKEM);
		}
		if (NKDJPADLFOA != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FMJOKIGDJPB);
		}
		if (HAHOLOBGKDK != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(HAHOLOBGKDK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PGAKLIGGILP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ECLFLBFACLB != FAGMGGJEEDO.ECLFLBFACLB)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		if (OJAABOLCFIE != FAGMGGJEEDO.OJAABOLCFIE)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (KLKBBKIKGDM != FAGMGGJEEDO.KLKBBKIKGDM)
		{
			return false;
		}
		if (!object.Equals(DJILACNPKEM, FAGMGGJEEDO.DJILACNPKEM))
		{
			return false;
		}
		if (!object.Equals(FMJOKIGDJPB, FAGMGGJEEDO.FMJOKIGDJPB))
		{
			return false;
		}
		if (HAHOLOBGKDK != FAGMGGJEEDO.HAHOLOBGKDK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PGAKLIGGILP(PGAKLIGGILP FAGMGGJEEDO)
		: this()
	{
		EGMIANOLCND = FAGMGGJEEDO.EGMIANOLCND;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		AKPNOFKMICD = FAGMGGJEEDO.AKPNOFKMICD;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		CAOKNMNNNPI = FAGMGGJEEDO.CAOKNMNNNPI;
		OIHCPBDFLFM = ((FAGMGGJEEDO.OIHCPBDFLFM != null) ? FAGMGGJEEDO.OIHCPBDFLFM.Clone() : null);
		NKDJPADLFOA = ((FAGMGGJEEDO.NKDJPADLFOA != null) ? FAGMGGJEEDO.NKDJPADLFOA.Clone() : null);
		IBECAPDNPNA = FAGMGGJEEDO.IBECAPDNPNA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ECLFLBFACLB != 0)
		{
			num ^= ECLFLBFACLB.GetHashCode();
		}
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			num ^= OJAABOLCFIE.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (KLKBBKIKGDM != 0L)
		{
			num ^= KLKBBKIKGDM.GetHashCode();
		}
		if (OIHCPBDFLFM != null)
		{
			num ^= DJILACNPKEM.GetHashCode();
		}
		if (NKDJPADLFOA != null)
		{
			num ^= FMJOKIGDJPB.GetHashCode();
		}
		if (HAHOLOBGKDK != 0)
		{
			num ^= HAHOLOBGKDK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PGAKLIGGILP()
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
	public void MergeFrom(PGAKLIGGILP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ECLFLBFACLB != 0)
		{
			ECLFLBFACLB = FAGMGGJEEDO.ECLFLBFACLB;
		}
		if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
		{
			IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
		}
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
		{
			BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
		}
		if (FAGMGGJEEDO.OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			OJAABOLCFIE = FAGMGGJEEDO.OJAABOLCFIE;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.KLKBBKIKGDM != 0L)
		{
			KLKBBKIKGDM = FAGMGGJEEDO.KLKBBKIKGDM;
		}
		if (FAGMGGJEEDO.OIHCPBDFLFM != null)
		{
			if (OIHCPBDFLFM == null)
			{
				DJILACNPKEM = new FABGEBHBMIO();
			}
			DJILACNPKEM.MergeFrom(FAGMGGJEEDO.DJILACNPKEM);
		}
		if (FAGMGGJEEDO.NKDJPADLFOA != null)
		{
			if (NKDJPADLFOA == null)
			{
				FMJOKIGDJPB = new DEDEIGCPGFJ();
			}
			FMJOKIGDJPB.MergeFrom(FAGMGGJEEDO.FMJOKIGDJPB);
		}
		if (FAGMGGJEEDO.HAHOLOBGKDK != 0)
		{
			HAHOLOBGKDK = FAGMGGJEEDO.HAHOLOBGKDK;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PGAKLIGGILP Clone()
	{
		return new PGAKLIGGILP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
