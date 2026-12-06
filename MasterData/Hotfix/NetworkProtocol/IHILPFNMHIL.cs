using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IHILPFNMHIL : IMessage<IHILPFNMHIL>, IMessage, IEquatable<IHILPFNMHIL>, IDeepCloneable<IHILPFNMHIL>, IBufferMessage
{
	private static readonly MessageParser<IHILPFNMHIL> MMNJJHHIGGP = new MessageParser<IHILPFNMHIL>(() => new IHILPFNMHIL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BFKPDHDLCPC = 1;

	private ulong JJNKFICBPNA;

	public const int ECFFEMDDMEJ = 2;

	private ulong CAOKNMNNNPI;

	public const int LGGHMEGCALN = 3;

	private uint MJLALMLBKDN;

	public const int FDKHLMIMDFN = 4;

	private uint KNMOEHPGIFE;

	public const int OGLAIJFCCMC = 5;

	private uint DKPKAHOMFFC;

	public const int FJJGEOOCOMK = 6;

	private static readonly FieldCodec<ulong> OCBCNFGJJNF = FieldCodec.ForUInt64(50u);

	private readonly RepeatedField<ulong> ACDBKHFBJDD = new RepeatedField<ulong>();

	public const int OOHHPNGMAJH = 7;

	private EKHCLENGFCL EKCPKCLHPOP;

	public const int AHEIEIKPOHC = 8;

	private NCMNHIBNDBE OBOOLBDOJNI;

	public const int MBHJJCGPOFB = 9;

	private uint JAPHACNPCJI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IHILPFNMHIL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(63);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong MMIKODCGDIE
	{
		get
		{
			return JJNKFICBPNA;
		}
		set
		{
			JJNKFICBPNA = value;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public RepeatedField<ulong> CMMDNEGNCAL => ACDBKHFBJDD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKHCLENGFCL OCNCJAOJOKJ
	{
		get
		{
			return EKCPKCLHPOP;
		}
		set
		{
			EKCPKCLHPOP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NCMNHIBNDBE DPBBKPMHHCE
	{
		get
		{
			return OBOOLBDOJNI;
		}
		set
		{
			OBOOLBDOJNI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MEDONGGBAPI
	{
		get
		{
			return JAPHACNPCJI;
		}
		set
		{
			JAPHACNPCJI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IHILPFNMHIL(IHILPFNMHIL FAGMGGJEEDO)
		: this()
	{
		JJNKFICBPNA = FAGMGGJEEDO.JJNKFICBPNA;
		CAOKNMNNNPI = FAGMGGJEEDO.CAOKNMNNNPI;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		ACDBKHFBJDD = FAGMGGJEEDO.ACDBKHFBJDD.Clone();
		EKCPKCLHPOP = ((FAGMGGJEEDO.EKCPKCLHPOP != null) ? FAGMGGJEEDO.EKCPKCLHPOP.Clone() : null);
		OBOOLBDOJNI = ((FAGMGGJEEDO.OBOOLBDOJNI != null) ? FAGMGGJEEDO.OBOOLBDOJNI.Clone() : null);
		JAPHACNPCJI = FAGMGGJEEDO.JAPHACNPCJI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MMIKODCGDIE != 0L)
		{
			num ^= MMIKODCGDIE.GetHashCode();
		}
		if (KLKBBKIKGDM != 0L)
		{
			num ^= KLKBBKIKGDM.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		num ^= ACDBKHFBJDD.GetHashCode();
		if (EKCPKCLHPOP != null)
		{
			num ^= OCNCJAOJOKJ.GetHashCode();
		}
		if (OBOOLBDOJNI != null)
		{
			num ^= DPBBKPMHHCE.GetHashCode();
		}
		if (MEDONGGBAPI != 0)
		{
			num ^= MEDONGGBAPI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MMIKODCGDIE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(MMIKODCGDIE);
		}
		if (KLKBBKIKGDM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(KLKBBKIKGDM);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		ACDBKHFBJDD.WriteTo(ref PIDKCNDGKEF, OCBCNFGJJNF);
		if (EKCPKCLHPOP != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(OCNCJAOJOKJ);
		}
		if (OBOOLBDOJNI != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(DPBBKPMHHCE);
		}
		if (MEDONGGBAPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MEDONGGBAPI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MMIKODCGDIE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MMIKODCGDIE);
		}
		if (KLKBBKIKGDM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(KLKBBKIKGDM);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (BJJDGJBHGNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		num += ACDBKHFBJDD.CalculateSize(OCBCNFGJJNF);
		if (EKCPKCLHPOP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OCNCJAOJOKJ);
		}
		if (OBOOLBDOJNI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DPBBKPMHHCE);
		}
		if (MEDONGGBAPI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEDONGGBAPI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				MMIKODCGDIE = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				KLKBBKIKGDM = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				ACDBKHFBJDD.AddEntriesFrom(ref NJLELAOLJLP, OCBCNFGJJNF);
				break;
			case 58u:
				if (EKCPKCLHPOP == null)
				{
					OCNCJAOJOKJ = new EKHCLENGFCL();
				}
				NJLELAOLJLP.ReadMessage(OCNCJAOJOKJ);
				break;
			case 66u:
				if (OBOOLBDOJNI == null)
				{
					DPBBKPMHHCE = new NCMNHIBNDBE();
				}
				NJLELAOLJLP.ReadMessage(DPBBKPMHHCE);
				break;
			case 72u:
				MEDONGGBAPI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IHILPFNMHIL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IHILPFNMHIL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IHILPFNMHIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MMIKODCGDIE != FAGMGGJEEDO.MMIKODCGDIE)
		{
			return false;
		}
		if (KLKBBKIKGDM != FAGMGGJEEDO.KLKBBKIKGDM)
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		if (!ACDBKHFBJDD.Equals(FAGMGGJEEDO.ACDBKHFBJDD))
		{
			return false;
		}
		if (!object.Equals(OCNCJAOJOKJ, FAGMGGJEEDO.OCNCJAOJOKJ))
		{
			return false;
		}
		if (!object.Equals(DPBBKPMHHCE, FAGMGGJEEDO.DPBBKPMHHCE))
		{
			return false;
		}
		if (MEDONGGBAPI != FAGMGGJEEDO.MEDONGGBAPI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IHILPFNMHIL Clone()
	{
		return new IHILPFNMHIL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IHILPFNMHIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MMIKODCGDIE != 0L)
		{
			MMIKODCGDIE = FAGMGGJEEDO.MMIKODCGDIE;
		}
		if (FAGMGGJEEDO.KLKBBKIKGDM != 0L)
		{
			KLKBBKIKGDM = FAGMGGJEEDO.KLKBBKIKGDM;
		}
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
		{
			BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
		}
		ACDBKHFBJDD.Add(FAGMGGJEEDO.ACDBKHFBJDD);
		if (FAGMGGJEEDO.EKCPKCLHPOP != null)
		{
			if (EKCPKCLHPOP == null)
			{
				OCNCJAOJOKJ = new EKHCLENGFCL();
			}
			OCNCJAOJOKJ.MergeFrom(FAGMGGJEEDO.OCNCJAOJOKJ);
		}
		if (FAGMGGJEEDO.OBOOLBDOJNI != null)
		{
			if (OBOOLBDOJNI == null)
			{
				DPBBKPMHHCE = new NCMNHIBNDBE();
			}
			DPBBKPMHHCE.MergeFrom(FAGMGGJEEDO.DPBBKPMHHCE);
		}
		if (FAGMGGJEEDO.MEDONGGBAPI != 0)
		{
			MEDONGGBAPI = FAGMGGJEEDO.MEDONGGBAPI;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
