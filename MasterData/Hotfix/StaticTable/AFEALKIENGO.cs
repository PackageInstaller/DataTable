using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AFEALKIENGO : FNJFJGIKAEC, IMessage<AFEALKIENGO>, IMessage, IEquatable<AFEALKIENGO>, IDeepCloneable<AFEALKIENGO>
{
	private static readonly MessageParser<AFEALKIENGO> MMNJJHHIGGP = new MessageParser<AFEALKIENGO>(() => new AFEALKIENGO());

	public const int NLPCNGCIADP = 1;

	private static readonly FieldCodec<int> JFKFPPEIAFC = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> HHODDKPHAAF = new RepeatedField<int>();

	public const int PPBCGDIPCOJ = 2;

	private static readonly FieldCodec<int> FEHAGPFLGEL = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> OGPMANHNMGF = new RepeatedField<int>();

	public const int HLEPCMAENND = 3;

	private static readonly FieldCodec<int> FMBPFAGHKIO = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> DDGPMNGFDLN = new RepeatedField<int>();

	public const int OPMGLJJDILN = 4;

	private int OHKGLNOJLBE;

	public const int KDIJKHFGKFG = 5;

	private int EELAHFKOCBN;

	public const int AHPHLEHHHPJ = 6;

	private int AFBNJJLPBKK;

	public const int GFBKILCGMNN = 7;

	private int OAHMDNJLJGH;

	public const int INKIDKDINFH = 8;

	private int AJKJAFGHDEL;

	public const int EPJHPKPAGNK = 9;

	private static readonly FieldCodec<string> HJCCFPNIBMD = FieldCodec.ForString(74u);

	private readonly RepeatedField<string> AENMOKEDGIG = new RepeatedField<string>();

	public const int AENEKCOCDEB = 10;

	private static readonly FieldCodec<string> BDFNBACBFJO = FieldCodec.ForString(82u);

	private readonly RepeatedField<string> BMGLBIPFCJN = new RepeatedField<string>();

	public const int DDGMMMIAIHC = 11;

	private int NKHEOIHHGMB;

	public const int EDENFFDKENG = 12;

	private int DECCPCNCKHN;

	public const int COPCOADIMNF = 13;

	private int NELJIIHEKBN;

	public const int LAPIEAPDKCL = 14;

	private int OKLJIBACOCL;

	public const int KKEANMENKIM = 15;

	private int KNHKEGBCOAB;

	public const int FPIILMOFKAM = 16;

	private static readonly MapField<uint, uint>.Codec EMFBBJJHJDJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 130u);

	private readonly MapField<uint, uint> NNEMGPJILAH = new MapField<uint, uint>();

	public const int CKPDHGPIPNA = 17;

	private static readonly FieldCodec<string> NDGGOOOOHNN = FieldCodec.ForString(138u);

	private readonly RepeatedField<string> PCDPDHIKCAP = new RepeatedField<string>();

	public const int JJEBJEDLAJB = 18;

	private string DHMOKLAMDNP = "";

	[DebuggerNonUserCode]
	public static MessageParser<AFEALKIENGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioQuoteConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<int> PHBLNAOPMGK => HHODDKPHAAF;

	[DebuggerNonUserCode]
	public RepeatedField<int> GDKAEECEFJI => OGPMANHNMGF;

	[DebuggerNonUserCode]
	public RepeatedField<int> CNDIEEOIHCM => DDGPMNGFDLN;

	[DebuggerNonUserCode]
	public int FBHLKPDOAEG
	{
		get
		{
			return OHKGLNOJLBE;
		}
		set
		{
			OHKGLNOJLBE = value;
		}
	}

	[DebuggerNonUserCode]
	public int HBBMLBNBLFA
	{
		get
		{
			return EELAHFKOCBN;
		}
		set
		{
			EELAHFKOCBN = value;
		}
	}

	[DebuggerNonUserCode]
	public int IIFMBBNKOKF
	{
		get
		{
			return AFBNJJLPBKK;
		}
		set
		{
			AFBNJJLPBKK = value;
		}
	}

	[DebuggerNonUserCode]
	public int IJFGGKFPIMF
	{
		get
		{
			return OAHMDNJLJGH;
		}
		set
		{
			OAHMDNJLJGH = value;
		}
	}

	[DebuggerNonUserCode]
	public int GBDCDPELMLB
	{
		get
		{
			return AJKJAFGHDEL;
		}
		set
		{
			AJKJAFGHDEL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> NAAHHCJOBMJ => AENMOKEDGIG;

	[DebuggerNonUserCode]
	public RepeatedField<string> OJOPMAAAECB => BMGLBIPFCJN;

	[DebuggerNonUserCode]
	public int GAIJEMBLNPJ
	{
		get
		{
			return NKHEOIHHGMB;
		}
		set
		{
			NKHEOIHHGMB = value;
		}
	}

	[DebuggerNonUserCode]
	public int DENODEIPFPH
	{
		get
		{
			return DECCPCNCKHN;
		}
		set
		{
			DECCPCNCKHN = value;
		}
	}

	[DebuggerNonUserCode]
	public int KAEMOFIFOCG
	{
		get
		{
			return NELJIIHEKBN;
		}
		set
		{
			NELJIIHEKBN = value;
		}
	}

	[DebuggerNonUserCode]
	public int OJHFGHKPJBG
	{
		get
		{
			return OKLJIBACOCL;
		}
		set
		{
			OKLJIBACOCL = value;
		}
	}

	[DebuggerNonUserCode]
	public int EGFIHFMONOM
	{
		get
		{
			return KNHKEGBCOAB;
		}
		set
		{
			KNHKEGBCOAB = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> OCENEMJNJJB => NNEMGPJILAH;

	[DebuggerNonUserCode]
	public RepeatedField<string> KJPFFIAGAPP => PCDPDHIKCAP;

	[DebuggerNonUserCode]
	public string BOOKJAMNFIJ
	{
		get
		{
			return DHMOKLAMDNP;
		}
		set
		{
			DHMOKLAMDNP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(AFEALKIENGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HHODDKPHAAF.Equals(FAGMGGJEEDO.HHODDKPHAAF))
		{
			return false;
		}
		if (!OGPMANHNMGF.Equals(FAGMGGJEEDO.OGPMANHNMGF))
		{
			return false;
		}
		if (!DDGPMNGFDLN.Equals(FAGMGGJEEDO.DDGPMNGFDLN))
		{
			return false;
		}
		if (FBHLKPDOAEG != FAGMGGJEEDO.FBHLKPDOAEG)
		{
			return false;
		}
		if (HBBMLBNBLFA != FAGMGGJEEDO.HBBMLBNBLFA)
		{
			return false;
		}
		if (IIFMBBNKOKF != FAGMGGJEEDO.IIFMBBNKOKF)
		{
			return false;
		}
		if (IJFGGKFPIMF != FAGMGGJEEDO.IJFGGKFPIMF)
		{
			return false;
		}
		if (GBDCDPELMLB != FAGMGGJEEDO.GBDCDPELMLB)
		{
			return false;
		}
		if (!AENMOKEDGIG.Equals(FAGMGGJEEDO.AENMOKEDGIG))
		{
			return false;
		}
		if (!BMGLBIPFCJN.Equals(FAGMGGJEEDO.BMGLBIPFCJN))
		{
			return false;
		}
		if (GAIJEMBLNPJ != FAGMGGJEEDO.GAIJEMBLNPJ)
		{
			return false;
		}
		if (DENODEIPFPH != FAGMGGJEEDO.DENODEIPFPH)
		{
			return false;
		}
		if (KAEMOFIFOCG != FAGMGGJEEDO.KAEMOFIFOCG)
		{
			return false;
		}
		if (OJHFGHKPJBG != FAGMGGJEEDO.OJHFGHKPJBG)
		{
			return false;
		}
		if (EGFIHFMONOM != FAGMGGJEEDO.EGFIHFMONOM)
		{
			return false;
		}
		if (!OCENEMJNJJB.Equals(FAGMGGJEEDO.OCENEMJNJJB))
		{
			return false;
		}
		if (!PCDPDHIKCAP.Equals(FAGMGGJEEDO.PCDPDHIKCAP))
		{
			return false;
		}
		if (BOOKJAMNFIJ != FAGMGGJEEDO.BOOKJAMNFIJ)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return 0L;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += HHODDKPHAAF.CalculateSize(JFKFPPEIAFC);
		num += OGPMANHNMGF.CalculateSize(FEHAGPFLGEL);
		num += DDGPMNGFDLN.CalculateSize(FMBPFAGHKIO);
		if (FBHLKPDOAEG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FBHLKPDOAEG);
		}
		if (HBBMLBNBLFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HBBMLBNBLFA);
		}
		if (IIFMBBNKOKF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IIFMBBNKOKF);
		}
		if (IJFGGKFPIMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IJFGGKFPIMF);
		}
		if (GBDCDPELMLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GBDCDPELMLB);
		}
		num += AENMOKEDGIG.CalculateSize(HJCCFPNIBMD);
		num += BMGLBIPFCJN.CalculateSize(BDFNBACBFJO);
		if (GAIJEMBLNPJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GAIJEMBLNPJ);
		}
		if (DENODEIPFPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DENODEIPFPH);
		}
		if (KAEMOFIFOCG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KAEMOFIFOCG);
		}
		if (OJHFGHKPJBG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OJHFGHKPJBG);
		}
		if (EGFIHFMONOM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EGFIHFMONOM);
		}
		num += NNEMGPJILAH.CalculateSize(EMFBBJJHJDJ);
		num += PCDPDHIKCAP.CalculateSize(NDGGOOOOHNN);
		if (BOOKJAMNFIJ.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BOOKJAMNFIJ);
		}
		return num;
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
			case 10u:
				HHODDKPHAAF.AddEntriesFrom(NJLELAOLJLP, JFKFPPEIAFC);
				break;
			case 16u:
			case 18u:
				OGPMANHNMGF.AddEntriesFrom(NJLELAOLJLP, FEHAGPFLGEL);
				break;
			case 24u:
			case 26u:
				DDGPMNGFDLN.AddEntriesFrom(NJLELAOLJLP, FMBPFAGHKIO);
				break;
			case 32u:
				FBHLKPDOAEG = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				HBBMLBNBLFA = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				IIFMBBNKOKF = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				IJFGGKFPIMF = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				GBDCDPELMLB = NJLELAOLJLP.ReadInt32();
				break;
			case 74u:
				AENMOKEDGIG.AddEntriesFrom(NJLELAOLJLP, HJCCFPNIBMD);
				break;
			case 82u:
				BMGLBIPFCJN.AddEntriesFrom(NJLELAOLJLP, BDFNBACBFJO);
				break;
			case 88u:
				GAIJEMBLNPJ = NJLELAOLJLP.ReadInt32();
				break;
			case 96u:
				DENODEIPFPH = NJLELAOLJLP.ReadInt32();
				break;
			case 104u:
				KAEMOFIFOCG = NJLELAOLJLP.ReadInt32();
				break;
			case 112u:
				OJHFGHKPJBG = NJLELAOLJLP.ReadInt32();
				break;
			case 120u:
				EGFIHFMONOM = NJLELAOLJLP.ReadInt32();
				break;
			case 130u:
				NNEMGPJILAH.AddEntriesFrom(NJLELAOLJLP, EMFBBJJHJDJ);
				break;
			case 138u:
				PCDPDHIKCAP.AddEntriesFrom(NJLELAOLJLP, NDGGOOOOHNN);
				break;
			case 146u:
				BOOKJAMNFIJ = NJLELAOLJLP.ReadString();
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HHODDKPHAAF.GetHashCode();
		num ^= OGPMANHNMGF.GetHashCode();
		num ^= DDGPMNGFDLN.GetHashCode();
		if (FBHLKPDOAEG != 0)
		{
			num ^= FBHLKPDOAEG.GetHashCode();
		}
		if (HBBMLBNBLFA != 0)
		{
			num ^= HBBMLBNBLFA.GetHashCode();
		}
		if (IIFMBBNKOKF != 0)
		{
			num ^= IIFMBBNKOKF.GetHashCode();
		}
		if (IJFGGKFPIMF != 0)
		{
			num ^= IJFGGKFPIMF.GetHashCode();
		}
		if (GBDCDPELMLB != 0)
		{
			num ^= GBDCDPELMLB.GetHashCode();
		}
		num ^= AENMOKEDGIG.GetHashCode();
		num ^= BMGLBIPFCJN.GetHashCode();
		if (GAIJEMBLNPJ != 0)
		{
			num ^= GAIJEMBLNPJ.GetHashCode();
		}
		if (DENODEIPFPH != 0)
		{
			num ^= DENODEIPFPH.GetHashCode();
		}
		if (KAEMOFIFOCG != 0)
		{
			num ^= KAEMOFIFOCG.GetHashCode();
		}
		if (OJHFGHKPJBG != 0)
		{
			num ^= OJHFGHKPJBG.GetHashCode();
		}
		if (EGFIHFMONOM != 0)
		{
			num ^= EGFIHFMONOM.GetHashCode();
		}
		num ^= OCENEMJNJJB.GetHashCode();
		num ^= PCDPDHIKCAP.GetHashCode();
		if (BOOKJAMNFIJ.Length != 0)
		{
			num ^= BOOKJAMNFIJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AFEALKIENGO(AFEALKIENGO FAGMGGJEEDO)
		: this()
	{
		HHODDKPHAAF = FAGMGGJEEDO.HHODDKPHAAF.Clone();
		OGPMANHNMGF = FAGMGGJEEDO.OGPMANHNMGF.Clone();
		DDGPMNGFDLN = FAGMGGJEEDO.DDGPMNGFDLN.Clone();
		OHKGLNOJLBE = FAGMGGJEEDO.OHKGLNOJLBE;
		EELAHFKOCBN = FAGMGGJEEDO.EELAHFKOCBN;
		AFBNJJLPBKK = FAGMGGJEEDO.AFBNJJLPBKK;
		OAHMDNJLJGH = FAGMGGJEEDO.OAHMDNJLJGH;
		AJKJAFGHDEL = FAGMGGJEEDO.AJKJAFGHDEL;
		AENMOKEDGIG = FAGMGGJEEDO.AENMOKEDGIG.Clone();
		BMGLBIPFCJN = FAGMGGJEEDO.BMGLBIPFCJN.Clone();
		NKHEOIHHGMB = FAGMGGJEEDO.NKHEOIHHGMB;
		DECCPCNCKHN = FAGMGGJEEDO.DECCPCNCKHN;
		NELJIIHEKBN = FAGMGGJEEDO.NELJIIHEKBN;
		OKLJIBACOCL = FAGMGGJEEDO.OKLJIBACOCL;
		KNHKEGBCOAB = FAGMGGJEEDO.KNHKEGBCOAB;
		NNEMGPJILAH = FAGMGGJEEDO.NNEMGPJILAH.Clone();
		PCDPDHIKCAP = FAGMGGJEEDO.PCDPDHIKCAP.Clone();
		DHMOKLAMDNP = FAGMGGJEEDO.DHMOKLAMDNP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AFEALKIENGO);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		HHODDKPHAAF.WriteTo(PIDKCNDGKEF, JFKFPPEIAFC);
		OGPMANHNMGF.WriteTo(PIDKCNDGKEF, FEHAGPFLGEL);
		DDGPMNGFDLN.WriteTo(PIDKCNDGKEF, FMBPFAGHKIO);
		if (FBHLKPDOAEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(FBHLKPDOAEG);
		}
		if (HBBMLBNBLFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(HBBMLBNBLFA);
		}
		if (IIFMBBNKOKF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(IIFMBBNKOKF);
		}
		if (IJFGGKFPIMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(IJFGGKFPIMF);
		}
		if (GBDCDPELMLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(GBDCDPELMLB);
		}
		AENMOKEDGIG.WriteTo(PIDKCNDGKEF, HJCCFPNIBMD);
		BMGLBIPFCJN.WriteTo(PIDKCNDGKEF, BDFNBACBFJO);
		if (GAIJEMBLNPJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(GAIJEMBLNPJ);
		}
		if (DENODEIPFPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt32(DENODEIPFPH);
		}
		if (KAEMOFIFOCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteInt32(KAEMOFIFOCG);
		}
		if (OJHFGHKPJBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteInt32(OJHFGHKPJBG);
		}
		if (EGFIHFMONOM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteInt32(EGFIHFMONOM);
		}
		NNEMGPJILAH.WriteTo(PIDKCNDGKEF, EMFBBJJHJDJ);
		PCDPDHIKCAP.WriteTo(PIDKCNDGKEF, NDGGOOOOHNN);
		if (BOOKJAMNFIJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteString(BOOKJAMNFIJ);
		}
	}

	[DebuggerNonUserCode]
	public AFEALKIENGO Clone()
	{
		return new AFEALKIENGO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AFEALKIENGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HHODDKPHAAF.Add(FAGMGGJEEDO.HHODDKPHAAF);
			OGPMANHNMGF.Add(FAGMGGJEEDO.OGPMANHNMGF);
			DDGPMNGFDLN.Add(FAGMGGJEEDO.DDGPMNGFDLN);
			if (FAGMGGJEEDO.FBHLKPDOAEG != 0)
			{
				FBHLKPDOAEG = FAGMGGJEEDO.FBHLKPDOAEG;
			}
			if (FAGMGGJEEDO.HBBMLBNBLFA != 0)
			{
				HBBMLBNBLFA = FAGMGGJEEDO.HBBMLBNBLFA;
			}
			if (FAGMGGJEEDO.IIFMBBNKOKF != 0)
			{
				IIFMBBNKOKF = FAGMGGJEEDO.IIFMBBNKOKF;
			}
			if (FAGMGGJEEDO.IJFGGKFPIMF != 0)
			{
				IJFGGKFPIMF = FAGMGGJEEDO.IJFGGKFPIMF;
			}
			if (FAGMGGJEEDO.GBDCDPELMLB != 0)
			{
				GBDCDPELMLB = FAGMGGJEEDO.GBDCDPELMLB;
			}
			AENMOKEDGIG.Add(FAGMGGJEEDO.AENMOKEDGIG);
			BMGLBIPFCJN.Add(FAGMGGJEEDO.BMGLBIPFCJN);
			if (FAGMGGJEEDO.GAIJEMBLNPJ != 0)
			{
				GAIJEMBLNPJ = FAGMGGJEEDO.GAIJEMBLNPJ;
			}
			if (FAGMGGJEEDO.DENODEIPFPH != 0)
			{
				DENODEIPFPH = FAGMGGJEEDO.DENODEIPFPH;
			}
			if (FAGMGGJEEDO.KAEMOFIFOCG != 0)
			{
				KAEMOFIFOCG = FAGMGGJEEDO.KAEMOFIFOCG;
			}
			if (FAGMGGJEEDO.OJHFGHKPJBG != 0)
			{
				OJHFGHKPJBG = FAGMGGJEEDO.OJHFGHKPJBG;
			}
			if (FAGMGGJEEDO.EGFIHFMONOM != 0)
			{
				EGFIHFMONOM = FAGMGGJEEDO.EGFIHFMONOM;
			}
			NNEMGPJILAH.Add(FAGMGGJEEDO.NNEMGPJILAH);
			PCDPDHIKCAP.Add(FAGMGGJEEDO.PCDPDHIKCAP);
			if (FAGMGGJEEDO.BOOKJAMNFIJ.Length != 0)
			{
				BOOKJAMNFIJ = FAGMGGJEEDO.BOOKJAMNFIJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public AFEALKIENGO()
	{
	}
}
