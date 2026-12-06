using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KLGENLBKBAP : IMessage<KLGENLBKBAP>, IMessage, IEquatable<KLGENLBKBAP>, IDeepCloneable<KLGENLBKBAP>, IBufferMessage
{
	private static readonly MessageParser<KLGENLBKBAP> MMNJJHHIGGP = new MessageParser<KLGENLBKBAP>(() => new KLGENLBKBAP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int NPLDAGIPMHO = 2;

	private ulong LOGJHFKHMBL;

	public const int HHMDLCKLMOH = 3;

	private uint FNMJGOEAPIO;

	public const int MOOPIJBACLH = 4;

	private uint NMDMGKFMFLB;

	public const int EOEDNLPKEPN = 5;

	private LEFKCAAOKEO GDIMJDDPNKK;

	public const int NOICCNHCFEG = 6;

	private string CIGOKJHKAHH = "";

	public const int FFAEHGEJHJM = 7;

	private uint IDOFOJMMLIL;

	public const int AAKOKMMKLCP = 8;

	private uint KLMHNIJFMHF;

	public const int JPPCFFJFFJA = 9;

	private static readonly FieldCodec<uint> FCAPLBLKHHK = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> CKLNKOGHOCK = new RepeatedField<uint>();

	public const int MMINNDPPFGG = 10;

	private string LDJOKCBAEAA = "";

	public const int KJPECNFMOLN = 11;

	private string FKOMFIHKJHA = "";

	public const int FOALLEGGFGO = 12;

	private uint PADACKPBDFB;

	public const int JNHPNDEAFNC = 13;

	private ulong DMIONPPDIHL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KLGENLBKBAP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssCenterReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong JKGLMHDDPKA
	{
		get
		{
			return LOGJHFKHMBL;
		}
		set
		{
			LOGJHFKHMBL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KNFMAEBENDB
	{
		get
		{
			return FNMJGOEAPIO;
		}
		set
		{
			FNMJGOEAPIO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LKADEPFNLPH
	{
		get
		{
			return NMDMGKFMFLB;
		}
		set
		{
			NMDMGKFMFLB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LEFKCAAOKEO OBCNKHDDCMM
	{
		get
		{
			return GDIMJDDPNKK;
		}
		set
		{
			GDIMJDDPNKK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string JPMBHGDKABF
	{
		get
		{
			return CIGOKJHKAHH;
		}
		set
		{
			CIGOKJHKAHH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NHEBJBOMAIO
	{
		get
		{
			return IDOFOJMMLIL;
		}
		set
		{
			IDOFOJMMLIL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EJFGMDBABJG
	{
		get
		{
			return KLMHNIJFMHF;
		}
		set
		{
			KLMHNIJFMHF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> LLCBONPBDON => CKLNKOGHOCK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string KNEIPFIPLOH
	{
		get
		{
			return LDJOKCBAEAA;
		}
		set
		{
			LDJOKCBAEAA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string FCEEFOEMIHK
	{
		get
		{
			return FKOMFIHKJHA;
		}
		set
		{
			FKOMFIHKJHA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FJKFAPMMAGE
	{
		get
		{
			return PADACKPBDFB;
		}
		set
		{
			PADACKPBDFB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong FLPLEMBPGCE
	{
		get
		{
			return DMIONPPDIHL;
		}
		set
		{
			DMIONPPDIHL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KLGENLBKBAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (JKGLMHDDPKA != FAGMGGJEEDO.JKGLMHDDPKA)
		{
			return false;
		}
		if (KNFMAEBENDB != FAGMGGJEEDO.KNFMAEBENDB)
		{
			return false;
		}
		if (LKADEPFNLPH != FAGMGGJEEDO.LKADEPFNLPH)
		{
			return false;
		}
		if (OBCNKHDDCMM != FAGMGGJEEDO.OBCNKHDDCMM)
		{
			return false;
		}
		if (JPMBHGDKABF != FAGMGGJEEDO.JPMBHGDKABF)
		{
			return false;
		}
		if (NHEBJBOMAIO != FAGMGGJEEDO.NHEBJBOMAIO)
		{
			return false;
		}
		if (EJFGMDBABJG != FAGMGGJEEDO.EJFGMDBABJG)
		{
			return false;
		}
		if (!CKLNKOGHOCK.Equals(FAGMGGJEEDO.CKLNKOGHOCK))
		{
			return false;
		}
		if (KNEIPFIPLOH != FAGMGGJEEDO.KNEIPFIPLOH)
		{
			return false;
		}
		if (FCEEFOEMIHK != FAGMGGJEEDO.FCEEFOEMIHK)
		{
			return false;
		}
		if (FJKFAPMMAGE != FAGMGGJEEDO.FJKFAPMMAGE)
		{
			return false;
		}
		if (FLPLEMBPGCE != FAGMGGJEEDO.FLPLEMBPGCE)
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
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (JKGLMHDDPKA != 0L)
		{
			num ^= JKGLMHDDPKA.GetHashCode();
		}
		if (KNFMAEBENDB != 0)
		{
			num ^= KNFMAEBENDB.GetHashCode();
		}
		if (LKADEPFNLPH != 0)
		{
			num ^= LKADEPFNLPH.GetHashCode();
		}
		if (OBCNKHDDCMM != LEFKCAAOKEO.GuildOperateNone)
		{
			num ^= OBCNKHDDCMM.GetHashCode();
		}
		if (JPMBHGDKABF.Length != 0)
		{
			num ^= JPMBHGDKABF.GetHashCode();
		}
		if (NHEBJBOMAIO != 0)
		{
			num ^= NHEBJBOMAIO.GetHashCode();
		}
		if (EJFGMDBABJG != 0)
		{
			num ^= EJFGMDBABJG.GetHashCode();
		}
		num ^= CKLNKOGHOCK.GetHashCode();
		if (KNEIPFIPLOH.Length != 0)
		{
			num ^= KNEIPFIPLOH.GetHashCode();
		}
		if (FCEEFOEMIHK.Length != 0)
		{
			num ^= FCEEFOEMIHK.GetHashCode();
		}
		if (FJKFAPMMAGE != 0)
		{
			num ^= FJKFAPMMAGE.GetHashCode();
		}
		if (FLPLEMBPGCE != 0L)
		{
			num ^= FLPLEMBPGCE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLGENLBKBAP(KLGENLBKBAP FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		LOGJHFKHMBL = FAGMGGJEEDO.LOGJHFKHMBL;
		FNMJGOEAPIO = FAGMGGJEEDO.FNMJGOEAPIO;
		NMDMGKFMFLB = FAGMGGJEEDO.NMDMGKFMFLB;
		GDIMJDDPNKK = FAGMGGJEEDO.GDIMJDDPNKK;
		CIGOKJHKAHH = FAGMGGJEEDO.CIGOKJHKAHH;
		IDOFOJMMLIL = FAGMGGJEEDO.IDOFOJMMLIL;
		KLMHNIJFMHF = FAGMGGJEEDO.KLMHNIJFMHF;
		CKLNKOGHOCK = FAGMGGJEEDO.CKLNKOGHOCK.Clone();
		LDJOKCBAEAA = FAGMGGJEEDO.LDJOKCBAEAA;
		FKOMFIHKJHA = FAGMGGJEEDO.FKOMFIHKJHA;
		PADACKPBDFB = FAGMGGJEEDO.PADACKPBDFB;
		DMIONPPDIHL = FAGMGGJEEDO.DMIONPPDIHL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KLGENLBKBAP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KLGENLBKBAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.JKGLMHDDPKA != 0L)
			{
				JKGLMHDDPKA = FAGMGGJEEDO.JKGLMHDDPKA;
			}
			if (FAGMGGJEEDO.KNFMAEBENDB != 0)
			{
				KNFMAEBENDB = FAGMGGJEEDO.KNFMAEBENDB;
			}
			if (FAGMGGJEEDO.LKADEPFNLPH != 0)
			{
				LKADEPFNLPH = FAGMGGJEEDO.LKADEPFNLPH;
			}
			if (FAGMGGJEEDO.OBCNKHDDCMM != LEFKCAAOKEO.GuildOperateNone)
			{
				OBCNKHDDCMM = FAGMGGJEEDO.OBCNKHDDCMM;
			}
			if (FAGMGGJEEDO.JPMBHGDKABF.Length != 0)
			{
				JPMBHGDKABF = FAGMGGJEEDO.JPMBHGDKABF;
			}
			if (FAGMGGJEEDO.NHEBJBOMAIO != 0)
			{
				NHEBJBOMAIO = FAGMGGJEEDO.NHEBJBOMAIO;
			}
			if (FAGMGGJEEDO.EJFGMDBABJG != 0)
			{
				EJFGMDBABJG = FAGMGGJEEDO.EJFGMDBABJG;
			}
			CKLNKOGHOCK.Add(FAGMGGJEEDO.CKLNKOGHOCK);
			if (FAGMGGJEEDO.KNEIPFIPLOH.Length != 0)
			{
				KNEIPFIPLOH = FAGMGGJEEDO.KNEIPFIPLOH;
			}
			if (FAGMGGJEEDO.FCEEFOEMIHK.Length != 0)
			{
				FCEEFOEMIHK = FAGMGGJEEDO.FCEEFOEMIHK;
			}
			if (FAGMGGJEEDO.FJKFAPMMAGE != 0)
			{
				FJKFAPMMAGE = FAGMGGJEEDO.FJKFAPMMAGE;
			}
			if (FAGMGGJEEDO.FLPLEMBPGCE != 0L)
			{
				FLPLEMBPGCE = FAGMGGJEEDO.FLPLEMBPGCE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLGENLBKBAP Clone()
	{
		return new KLGENLBKBAP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (JKGLMHDDPKA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(JKGLMHDDPKA);
		}
		if (KNFMAEBENDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KNFMAEBENDB);
		}
		if (LKADEPFNLPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LKADEPFNLPH);
		}
		if (OBCNKHDDCMM != LEFKCAAOKEO.GuildOperateNone)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)OBCNKHDDCMM);
		}
		if (JPMBHGDKABF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(JPMBHGDKABF);
		}
		if (NHEBJBOMAIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NHEBJBOMAIO);
		}
		if (EJFGMDBABJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(EJFGMDBABJG);
		}
		CKLNKOGHOCK.WriteTo(ref PIDKCNDGKEF, FCAPLBLKHHK);
		if (KNEIPFIPLOH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(KNEIPFIPLOH);
		}
		if (FCEEFOEMIHK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(FCEEFOEMIHK);
		}
		if (FJKFAPMMAGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(FJKFAPMMAGE);
		}
		if (FLPLEMBPGCE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt64(FLPLEMBPGCE);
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
		return Equals(FAGMGGJEEDO as KLGENLBKBAP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				JKGLMHDDPKA = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				KNFMAEBENDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LKADEPFNLPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OBCNKHDDCMM = (LEFKCAAOKEO)NJLELAOLJLP.ReadEnum();
				break;
			case 50u:
				JPMBHGDKABF = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				NHEBJBOMAIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				EJFGMDBABJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
			case 74u:
				CKLNKOGHOCK.AddEntriesFrom(ref NJLELAOLJLP, FCAPLBLKHHK);
				break;
			case 82u:
				KNEIPFIPLOH = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				FCEEFOEMIHK = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				FJKFAPMMAGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				FLPLEMBPGCE = NJLELAOLJLP.ReadUInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (JKGLMHDDPKA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JKGLMHDDPKA);
		}
		if (KNFMAEBENDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNFMAEBENDB);
		}
		if (LKADEPFNLPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKADEPFNLPH);
		}
		if (OBCNKHDDCMM != LEFKCAAOKEO.GuildOperateNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OBCNKHDDCMM);
		}
		if (JPMBHGDKABF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JPMBHGDKABF);
		}
		if (NHEBJBOMAIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHEBJBOMAIO);
		}
		if (EJFGMDBABJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJFGMDBABJG);
		}
		num += CKLNKOGHOCK.CalculateSize(FCAPLBLKHHK);
		if (KNEIPFIPLOH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KNEIPFIPLOH);
		}
		if (FCEEFOEMIHK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FCEEFOEMIHK);
		}
		if (FJKFAPMMAGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJKFAPMMAGE);
		}
		if (FLPLEMBPGCE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(FLPLEMBPGCE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
