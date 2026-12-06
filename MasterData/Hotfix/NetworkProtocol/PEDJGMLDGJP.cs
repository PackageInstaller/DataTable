using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PEDJGMLDGJP : IMessage<PEDJGMLDGJP>, IMessage, IEquatable<PEDJGMLDGJP>, IDeepCloneable<PEDJGMLDGJP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PEDJGMLDGJP> MMNJJHHIGGP = new MessageParser<PEDJGMLDGJP>(() => new PEDJGMLDGJP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKPBJFDBGIJ = 2;

	private static readonly MapField<uint, uint>.Codec LOGPEKHBDLM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> BBNALJPIKLN = new MapField<uint, uint>();

	public const int BGIKCIHCOPD = 4;

	private BKDKHKOMCJC JFIKOFBIAGO;

	public const int HGLGDPIJDJB = 5;

	private static readonly FieldCodec<uint> NGAMCLJIMMO = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> HJFKOOGGDDF = new RepeatedField<uint>();

	public const int HDGEJIKBAFB = 14;

	private uint BOHEOLMNBFB;

	public const int IDMHGACILLN = 6;

	private static readonly MapField<uint, uint>.Codec DPJNMBOEDCP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> JPBHCHCJNFH = new MapField<uint, uint>();

	public const int AGKACFFOMEG = 7;

	private uint INNCKILGHPN;

	public const int PJBGKFFGPPM = 8;

	private CIDGKELKDDP MCOLCDPFIJO;

	public const int DEGNJHCFBMC = 9;

	private bool BNPCGIEIMAC;

	public const int KBDKNBEOBEO = 10;

	private bool LOHNDDEIKIK;

	public const int DIBFGAIGHAJ = 11;

	private ALFOOBAFOFO NJLPKNLLCPM;

	public const int BKPDNPDPKPD = 12;

	private bool AAOOHFKKHCP;

	public const int PJFBHGCOBKJ = 13;

	private uint FINLHHDIEAN;

	public const int BCAGMBNHOFL = 15;

	private static readonly FieldCodec<uint> DIPAMDHNMHF = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> ELBJDDJNDPJ = new RepeatedField<uint>();

	public const int AODBPGGBILB = 16;

	private bool GNLMJOPPNDM;

	public const int FFMHOODLGCK = 17;

	private static readonly MapField<uint, uint>.Codec NAEMIMFJFEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 138u);

	private readonly MapField<uint, uint> HEJHKDFNHCA = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PEDJGMLDGJP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> NNLNCDFHMCM => BBNALJPIKLN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BKDKHKOMCJC PEBACIPDIIG
	{
		get
		{
			return JFIKOFBIAGO;
		}
		set
		{
			JFIKOFBIAGO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> PDABLJBHNEP => HJFKOOGGDDF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MHJJDFIJHEK
	{
		get
		{
			return BOHEOLMNBFB;
		}
		set
		{
			BOHEOLMNBFB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> ADFFFMHNKHN => JPBHCHCJNFH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BOFNDDFNGMD
	{
		get
		{
			return INNCKILGHPN;
		}
		set
		{
			INNCKILGHPN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CIDGKELKDDP JHJIGLKDPPP
	{
		get
		{
			return MCOLCDPFIJO;
		}
		set
		{
			MCOLCDPFIJO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DFNEKHNGGOC
	{
		get
		{
			return BNPCGIEIMAC;
		}
		set
		{
			BNPCGIEIMAC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool ONMJFIKBGHK
	{
		get
		{
			return LOHNDDEIKIK;
		}
		set
		{
			LOHNDDEIKIK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ALFOOBAFOFO NBKEMCLGJPH
	{
		get
		{
			return NJLPKNLLCPM;
		}
		set
		{
			NJLPKNLLCPM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool KEAOHKAEKPO
	{
		get
		{
			return AAOOHFKKHCP;
		}
		set
		{
			AAOOHFKKHCP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GKFKBKOLDIF
	{
		get
		{
			return FINLHHDIEAN;
		}
		set
		{
			FINLHHDIEAN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> HMLOCELPAKD => ELBJDDJNDPJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PBOMHBPGCMH
	{
		get
		{
			return GNLMJOPPNDM;
		}
		set
		{
			GNLMJOPPNDM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> OPFBPBFDNGD => HEJHKDFNHCA;

	public uint KGGCAEPMFHB()
	{
		return 10306u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NNLNCDFHMCM.GetHashCode();
		if (JFIKOFBIAGO != null)
		{
			num ^= PEBACIPDIIG.GetHashCode();
		}
		num ^= HJFKOOGGDDF.GetHashCode();
		if (MHJJDFIJHEK != 0)
		{
			num ^= MHJJDFIJHEK.GetHashCode();
		}
		num ^= ADFFFMHNKHN.GetHashCode();
		if (BOFNDDFNGMD != 0)
		{
			num ^= BOFNDDFNGMD.GetHashCode();
		}
		if (MCOLCDPFIJO != null)
		{
			num ^= JHJIGLKDPPP.GetHashCode();
		}
		if (DFNEKHNGGOC)
		{
			num ^= DFNEKHNGGOC.GetHashCode();
		}
		if (ONMJFIKBGHK)
		{
			num ^= ONMJFIKBGHK.GetHashCode();
		}
		if (NJLPKNLLCPM != null)
		{
			num ^= NBKEMCLGJPH.GetHashCode();
		}
		if (KEAOHKAEKPO)
		{
			num ^= KEAOHKAEKPO.GetHashCode();
		}
		if (GKFKBKOLDIF != 0)
		{
			num ^= GKFKBKOLDIF.GetHashCode();
		}
		num ^= ELBJDDJNDPJ.GetHashCode();
		if (PBOMHBPGCMH)
		{
			num ^= PBOMHBPGCMH.GetHashCode();
		}
		num ^= OPFBPBFDNGD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
			case 18u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, LOGPEKHBDLM);
				break;
			case 34u:
				if (JFIKOFBIAGO == null)
				{
					PEBACIPDIIG = new BKDKHKOMCJC();
				}
				NJLELAOLJLP.ReadMessage(PEBACIPDIIG);
				break;
			case 40u:
			case 42u:
				HJFKOOGGDDF.AddEntriesFrom(ref NJLELAOLJLP, NGAMCLJIMMO);
				break;
			case 50u:
				JPBHCHCJNFH.AddEntriesFrom(ref NJLELAOLJLP, DPJNMBOEDCP);
				break;
			case 56u:
				BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (MCOLCDPFIJO == null)
				{
					JHJIGLKDPPP = new CIDGKELKDDP();
				}
				NJLELAOLJLP.ReadMessage(JHJIGLKDPPP);
				break;
			case 72u:
				DFNEKHNGGOC = NJLELAOLJLP.ReadBool();
				break;
			case 80u:
				ONMJFIKBGHK = NJLELAOLJLP.ReadBool();
				break;
			case 90u:
				if (NJLPKNLLCPM == null)
				{
					NBKEMCLGJPH = new ALFOOBAFOFO();
				}
				NJLELAOLJLP.ReadMessage(NBKEMCLGJPH);
				break;
			case 96u:
				KEAOHKAEKPO = NJLELAOLJLP.ReadBool();
				break;
			case 104u:
				GKFKBKOLDIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				MHJJDFIJHEK = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
			case 122u:
				ELBJDDJNDPJ.AddEntriesFrom(ref NJLELAOLJLP, DIPAMDHNMHF);
				break;
			case 128u:
				PBOMHBPGCMH = NJLELAOLJLP.ReadBool();
				break;
			case 138u:
				HEJHKDFNHCA.AddEntriesFrom(ref NJLELAOLJLP, NAEMIMFJFEL);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PEDJGMLDGJP(PEDJGMLDGJP FAGMGGJEEDO)
		: this()
	{
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		JFIKOFBIAGO = ((FAGMGGJEEDO.JFIKOFBIAGO != null) ? FAGMGGJEEDO.JFIKOFBIAGO.Clone() : null);
		HJFKOOGGDDF = FAGMGGJEEDO.HJFKOOGGDDF.Clone();
		BOHEOLMNBFB = FAGMGGJEEDO.BOHEOLMNBFB;
		JPBHCHCJNFH = FAGMGGJEEDO.JPBHCHCJNFH.Clone();
		INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
		MCOLCDPFIJO = ((FAGMGGJEEDO.MCOLCDPFIJO != null) ? FAGMGGJEEDO.MCOLCDPFIJO.Clone() : null);
		BNPCGIEIMAC = FAGMGGJEEDO.BNPCGIEIMAC;
		LOHNDDEIKIK = FAGMGGJEEDO.LOHNDDEIKIK;
		NJLPKNLLCPM = ((FAGMGGJEEDO.NJLPKNLLCPM != null) ? FAGMGGJEEDO.NJLPKNLLCPM.Clone() : null);
		AAOOHFKKHCP = FAGMGGJEEDO.AAOOHFKKHCP;
		FINLHHDIEAN = FAGMGGJEEDO.FINLHHDIEAN;
		ELBJDDJNDPJ = FAGMGGJEEDO.ELBJDDJNDPJ.Clone();
		GNLMJOPPNDM = FAGMGGJEEDO.GNLMJOPPNDM;
		HEJHKDFNHCA = FAGMGGJEEDO.HEJHKDFNHCA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PEDJGMLDGJP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEDJGMLDGJP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += BBNALJPIKLN.CalculateSize(LOGPEKHBDLM);
		if (JFIKOFBIAGO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PEBACIPDIIG);
		}
		num += HJFKOOGGDDF.CalculateSize(NGAMCLJIMMO);
		if (MHJJDFIJHEK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHJJDFIJHEK);
		}
		num += JPBHCHCJNFH.CalculateSize(DPJNMBOEDCP);
		if (BOFNDDFNGMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
		}
		if (MCOLCDPFIJO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JHJIGLKDPPP);
		}
		if (DFNEKHNGGOC)
		{
			num += 2;
		}
		if (ONMJFIKBGHK)
		{
			num += 2;
		}
		if (NJLPKNLLCPM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NBKEMCLGJPH);
		}
		if (KEAOHKAEKPO)
		{
			num += 2;
		}
		if (GKFKBKOLDIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKFKBKOLDIF);
		}
		num += ELBJDDJNDPJ.CalculateSize(DIPAMDHNMHF);
		if (PBOMHBPGCMH)
		{
			num += 3;
		}
		num += HEJHKDFNHCA.CalculateSize(NAEMIMFJFEL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, LOGPEKHBDLM);
		if (JFIKOFBIAGO != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(PEBACIPDIIG);
		}
		HJFKOOGGDDF.WriteTo(ref PIDKCNDGKEF, NGAMCLJIMMO);
		JPBHCHCJNFH.WriteTo(ref PIDKCNDGKEF, DPJNMBOEDCP);
		if (BOFNDDFNGMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
		}
		if (MCOLCDPFIJO != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(JHJIGLKDPPP);
		}
		if (DFNEKHNGGOC)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(DFNEKHNGGOC);
		}
		if (ONMJFIKBGHK)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(ONMJFIKBGHK);
		}
		if (NJLPKNLLCPM != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(NBKEMCLGJPH);
		}
		if (KEAOHKAEKPO)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(KEAOHKAEKPO);
		}
		if (GKFKBKOLDIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(GKFKBKOLDIF);
		}
		if (MHJJDFIJHEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(MHJJDFIJHEK);
		}
		ELBJDDJNDPJ.WriteTo(ref PIDKCNDGKEF, DIPAMDHNMHF);
		if (PBOMHBPGCMH)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteBool(PBOMHBPGCMH);
		}
		HEJHKDFNHCA.WriteTo(ref PIDKCNDGKEF, NAEMIMFJFEL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PEDJGMLDGJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NNLNCDFHMCM.Equals(FAGMGGJEEDO.NNLNCDFHMCM))
		{
			return false;
		}
		if (!object.Equals(PEBACIPDIIG, FAGMGGJEEDO.PEBACIPDIIG))
		{
			return false;
		}
		if (!HJFKOOGGDDF.Equals(FAGMGGJEEDO.HJFKOOGGDDF))
		{
			return false;
		}
		if (MHJJDFIJHEK != FAGMGGJEEDO.MHJJDFIJHEK)
		{
			return false;
		}
		if (!ADFFFMHNKHN.Equals(FAGMGGJEEDO.ADFFFMHNKHN))
		{
			return false;
		}
		if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
		{
			return false;
		}
		if (!object.Equals(JHJIGLKDPPP, FAGMGGJEEDO.JHJIGLKDPPP))
		{
			return false;
		}
		if (DFNEKHNGGOC != FAGMGGJEEDO.DFNEKHNGGOC)
		{
			return false;
		}
		if (ONMJFIKBGHK != FAGMGGJEEDO.ONMJFIKBGHK)
		{
			return false;
		}
		if (!object.Equals(NBKEMCLGJPH, FAGMGGJEEDO.NBKEMCLGJPH))
		{
			return false;
		}
		if (KEAOHKAEKPO != FAGMGGJEEDO.KEAOHKAEKPO)
		{
			return false;
		}
		if (GKFKBKOLDIF != FAGMGGJEEDO.GKFKBKOLDIF)
		{
			return false;
		}
		if (!ELBJDDJNDPJ.Equals(FAGMGGJEEDO.ELBJDDJNDPJ))
		{
			return false;
		}
		if (PBOMHBPGCMH != FAGMGGJEEDO.PBOMHBPGCMH)
		{
			return false;
		}
		if (!OPFBPBFDNGD.Equals(FAGMGGJEEDO.OPFBPBFDNGD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PEDJGMLDGJP Clone()
	{
		return new PEDJGMLDGJP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PEDJGMLDGJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
		if (FAGMGGJEEDO.JFIKOFBIAGO != null)
		{
			if (JFIKOFBIAGO == null)
			{
				PEBACIPDIIG = new BKDKHKOMCJC();
			}
			PEBACIPDIIG.MergeFrom(FAGMGGJEEDO.PEBACIPDIIG);
		}
		HJFKOOGGDDF.Add(FAGMGGJEEDO.HJFKOOGGDDF);
		if (FAGMGGJEEDO.MHJJDFIJHEK != 0)
		{
			MHJJDFIJHEK = FAGMGGJEEDO.MHJJDFIJHEK;
		}
		JPBHCHCJNFH.Add(FAGMGGJEEDO.JPBHCHCJNFH);
		if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
		{
			BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
		}
		if (FAGMGGJEEDO.MCOLCDPFIJO != null)
		{
			if (MCOLCDPFIJO == null)
			{
				JHJIGLKDPPP = new CIDGKELKDDP();
			}
			JHJIGLKDPPP.MergeFrom(FAGMGGJEEDO.JHJIGLKDPPP);
		}
		if (FAGMGGJEEDO.DFNEKHNGGOC)
		{
			DFNEKHNGGOC = FAGMGGJEEDO.DFNEKHNGGOC;
		}
		if (FAGMGGJEEDO.ONMJFIKBGHK)
		{
			ONMJFIKBGHK = FAGMGGJEEDO.ONMJFIKBGHK;
		}
		if (FAGMGGJEEDO.NJLPKNLLCPM != null)
		{
			if (NJLPKNLLCPM == null)
			{
				NBKEMCLGJPH = new ALFOOBAFOFO();
			}
			NBKEMCLGJPH.MergeFrom(FAGMGGJEEDO.NBKEMCLGJPH);
		}
		if (FAGMGGJEEDO.KEAOHKAEKPO)
		{
			KEAOHKAEKPO = FAGMGGJEEDO.KEAOHKAEKPO;
		}
		if (FAGMGGJEEDO.GKFKBKOLDIF != 0)
		{
			GKFKBKOLDIF = FAGMGGJEEDO.GKFKBKOLDIF;
		}
		ELBJDDJNDPJ.Add(FAGMGGJEEDO.ELBJDDJNDPJ);
		if (FAGMGGJEEDO.PBOMHBPGCMH)
		{
			PBOMHBPGCMH = FAGMGGJEEDO.PBOMHBPGCMH;
		}
		HEJHKDFNHCA.Add(FAGMGGJEEDO.HEJHKDFNHCA);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
