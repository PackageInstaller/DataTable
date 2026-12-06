using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CPKPJHPBCGO : IMessage<CPKPJHPBCGO>, IMessage, IEquatable<CPKPJHPBCGO>, IDeepCloneable<CPKPJHPBCGO>, IBufferMessage
{
	private static readonly MessageParser<CPKPJHPBCGO> MMNJJHHIGGP = new MessageParser<CPKPJHPBCGO>(() => new CPKPJHPBCGO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DCPNIIOJOCH = 1;

	private uint APNMEOPBCKI;

	public const int LDEDPMCNDGJ = 2;

	private BNDOBNBJFBP CKOGDKBLCGM;

	public const int CDIKEFLMNFE = 3;

	private static readonly FieldCodec<EMFDJNIMGAF> HICHHOMLFNL = FieldCodec.ForMessage(26u, EMFDJNIMGAF.IDHIIDONIOL);

	private readonly RepeatedField<EMFDJNIMGAF> OLCLAMHHMHK = new RepeatedField<EMFDJNIMGAF>();

	public const int ODIEHIADGMA = 4;

	private uint EAKBONDPAIC;

	public const int FDKHLMIMDFN = 5;

	private uint KNMOEHPGIFE;

	public const int BJLAFDNCFGI = 6;

	private uint EHGHHLGFBLJ;

	public const int APNCDDLHAGN = 7;

	private uint NEPEOCCLFNL;

	public const int CJKNAADOOHC = 8;

	private uint MEOKILPIJBK;

	public const int GFEPDLLMBIK = 9;

	private MEJIDMNBFLE IKJABADJMGB;

	public const int IBGJJMMHFFN = 10;

	private uint ADAJOGNCINF;

	public const int EDGIIHGEAJM = 11;

	private uint GOIPBNAANLL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CPKPJHPBCGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(37);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public BNDOBNBJFBP BEGGJMADLDC
	{
		get
		{
			return CKOGDKBLCGM;
		}
		set
		{
			CKOGDKBLCGM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<EMFDJNIMGAF> MHHLPMPBCDJ => OLCLAMHHMHK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CAPFJNDIMAF
	{
		get
		{
			return EAKBONDPAIC;
		}
		set
		{
			EAKBONDPAIC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NCGOIDLJLCP
	{
		get
		{
			return EHGHHLGFBLJ;
		}
		set
		{
			EHGHHLGFBLJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IGFIDLFBLAA
	{
		get
		{
			return NEPEOCCLFNL;
		}
		set
		{
			NEPEOCCLFNL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ACIBPBNJPFD
	{
		get
		{
			return MEOKILPIJBK;
		}
		set
		{
			MEOKILPIJBK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MEJIDMNBFLE EKKCDMOBMPC
	{
		get
		{
			return IKJABADJMGB;
		}
		set
		{
			IKJABADJMGB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ACLIJCJEOAG
	{
		get
		{
			return ADAJOGNCINF;
		}
		set
		{
			ADAJOGNCINF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JOFKNGNECLE
	{
		get
		{
			return GOIPBNAANLL;
		}
		set
		{
			GOIPBNAANLL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CPKPJHPBCGO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CPKPJHPBCGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
		{
			MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
		}
		if (FAGMGGJEEDO.CKOGDKBLCGM != null)
		{
			if (CKOGDKBLCGM == null)
			{
				BEGGJMADLDC = new BNDOBNBJFBP();
			}
			BEGGJMADLDC.MergeFrom(FAGMGGJEEDO.BEGGJMADLDC);
		}
		OLCLAMHHMHK.Add(FAGMGGJEEDO.OLCLAMHHMHK);
		if (FAGMGGJEEDO.CAPFJNDIMAF != 0)
		{
			CAPFJNDIMAF = FAGMGGJEEDO.CAPFJNDIMAF;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.NCGOIDLJLCP != 0)
		{
			NCGOIDLJLCP = FAGMGGJEEDO.NCGOIDLJLCP;
		}
		if (FAGMGGJEEDO.IGFIDLFBLAA != 0)
		{
			IGFIDLFBLAA = FAGMGGJEEDO.IGFIDLFBLAA;
		}
		if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
		{
			ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
		}
		if (FAGMGGJEEDO.IKJABADJMGB != null)
		{
			if (IKJABADJMGB == null)
			{
				EKKCDMOBMPC = new MEJIDMNBFLE();
			}
			EKKCDMOBMPC.MergeFrom(FAGMGGJEEDO.EKKCDMOBMPC);
		}
		if (FAGMGGJEEDO.ACLIJCJEOAG != 0)
		{
			ACLIJCJEOAG = FAGMGGJEEDO.ACLIJCJEOAG;
		}
		if (FAGMGGJEEDO.JOFKNGNECLE != 0)
		{
			JOFKNGNECLE = FAGMGGJEEDO.JOFKNGNECLE;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CPKPJHPBCGO Clone()
	{
		return new CPKPJHPBCGO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MCGAGLHLLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
		}
		if (CKOGDKBLCGM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BEGGJMADLDC);
		}
		num += OLCLAMHHMHK.CalculateSize(HICHHOMLFNL);
		if (CAPFJNDIMAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CAPFJNDIMAF);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (NCGOIDLJLCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCGOIDLJLCP);
		}
		if (IGFIDLFBLAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGFIDLFBLAA);
		}
		if (ACIBPBNJPFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
		}
		if (IKJABADJMGB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EKKCDMOBMPC);
		}
		if (ACLIJCJEOAG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACLIJCJEOAG);
		}
		if (JOFKNGNECLE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOFKNGNECLE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CPKPJHPBCGO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CPKPJHPBCGO(CPKPJHPBCGO FAGMGGJEEDO)
		: this()
	{
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		CKOGDKBLCGM = ((FAGMGGJEEDO.CKOGDKBLCGM != null) ? FAGMGGJEEDO.CKOGDKBLCGM.Clone() : null);
		OLCLAMHHMHK = FAGMGGJEEDO.OLCLAMHHMHK.Clone();
		EAKBONDPAIC = FAGMGGJEEDO.EAKBONDPAIC;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		EHGHHLGFBLJ = FAGMGGJEEDO.EHGHHLGFBLJ;
		NEPEOCCLFNL = FAGMGGJEEDO.NEPEOCCLFNL;
		MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
		IKJABADJMGB = ((FAGMGGJEEDO.IKJABADJMGB != null) ? FAGMGGJEEDO.IKJABADJMGB.Clone() : null);
		ADAJOGNCINF = FAGMGGJEEDO.ADAJOGNCINF;
		GOIPBNAANLL = FAGMGGJEEDO.GOIPBNAANLL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MCGAGLHLLPG != 0)
		{
			num ^= MCGAGLHLLPG.GetHashCode();
		}
		if (CKOGDKBLCGM != null)
		{
			num ^= BEGGJMADLDC.GetHashCode();
		}
		num ^= OLCLAMHHMHK.GetHashCode();
		if (CAPFJNDIMAF != 0)
		{
			num ^= CAPFJNDIMAF.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (NCGOIDLJLCP != 0)
		{
			num ^= NCGOIDLJLCP.GetHashCode();
		}
		if (IGFIDLFBLAA != 0)
		{
			num ^= IGFIDLFBLAA.GetHashCode();
		}
		if (ACIBPBNJPFD != 0)
		{
			num ^= ACIBPBNJPFD.GetHashCode();
		}
		if (IKJABADJMGB != null)
		{
			num ^= EKKCDMOBMPC.GetHashCode();
		}
		if (ACLIJCJEOAG != 0)
		{
			num ^= ACLIJCJEOAG.GetHashCode();
		}
		if (JOFKNGNECLE != 0)
		{
			num ^= JOFKNGNECLE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
		}
		if (CKOGDKBLCGM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BEGGJMADLDC);
		}
		OLCLAMHHMHK.WriteTo(ref PIDKCNDGKEF, HICHHOMLFNL);
		if (CAPFJNDIMAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CAPFJNDIMAF);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (NCGOIDLJLCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NCGOIDLJLCP);
		}
		if (IGFIDLFBLAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IGFIDLFBLAA);
		}
		if (ACIBPBNJPFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
		}
		if (IKJABADJMGB != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(EKKCDMOBMPC);
		}
		if (ACLIJCJEOAG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(ACLIJCJEOAG);
		}
		if (JOFKNGNECLE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(JOFKNGNECLE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CPKPJHPBCGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
		{
			return false;
		}
		if (!object.Equals(BEGGJMADLDC, FAGMGGJEEDO.BEGGJMADLDC))
		{
			return false;
		}
		if (!OLCLAMHHMHK.Equals(FAGMGGJEEDO.OLCLAMHHMHK))
		{
			return false;
		}
		if (CAPFJNDIMAF != FAGMGGJEEDO.CAPFJNDIMAF)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (NCGOIDLJLCP != FAGMGGJEEDO.NCGOIDLJLCP)
		{
			return false;
		}
		if (IGFIDLFBLAA != FAGMGGJEEDO.IGFIDLFBLAA)
		{
			return false;
		}
		if (ACIBPBNJPFD != FAGMGGJEEDO.ACIBPBNJPFD)
		{
			return false;
		}
		if (!object.Equals(EKKCDMOBMPC, FAGMGGJEEDO.EKKCDMOBMPC))
		{
			return false;
		}
		if (ACLIJCJEOAG != FAGMGGJEEDO.ACLIJCJEOAG)
		{
			return false;
		}
		if (JOFKNGNECLE != FAGMGGJEEDO.JOFKNGNECLE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (CKOGDKBLCGM == null)
				{
					BEGGJMADLDC = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(BEGGJMADLDC);
				break;
			case 26u:
				OLCLAMHHMHK.AddEntriesFrom(ref NJLELAOLJLP, HICHHOMLFNL);
				break;
			case 32u:
				CAPFJNDIMAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NCGOIDLJLCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				IGFIDLFBLAA = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				if (IKJABADJMGB == null)
				{
					EKKCDMOBMPC = new MEJIDMNBFLE();
				}
				NJLELAOLJLP.ReadMessage(EKKCDMOBMPC);
				break;
			case 80u:
				ACLIJCJEOAG = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				JOFKNGNECLE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
