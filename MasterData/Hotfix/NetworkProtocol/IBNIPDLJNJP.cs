using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IBNIPDLJNJP : IMessage<IBNIPDLJNJP>, IMessage, IEquatable<IBNIPDLJNJP>, IDeepCloneable<IBNIPDLJNJP>, IBufferMessage
{
	private static readonly MessageParser<IBNIPDLJNJP> MMNJJHHIGGP = new MessageParser<IBNIPDLJNJP>(() => new IBNIPDLJNJP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAHOEIPAONE = 1;

	private static readonly FieldCodec<BFAOFMKEIIC> BIDFDCHFHDP = FieldCodec.ForMessage(10u, BFAOFMKEIIC.IDHIIDONIOL);

	private readonly RepeatedField<BFAOFMKEIIC> NHJMHOBNBMB = new RepeatedField<BFAOFMKEIIC>();

	public const int DDBCJFGOAMF = 2;

	private static readonly FieldCodec<HJHEGOOEAEJ> OCGEBCOMPMH = FieldCodec.ForMessage(18u, HJHEGOOEAEJ.IDHIIDONIOL);

	private readonly RepeatedField<HJHEGOOEAEJ> MIMIMICAMGK = new RepeatedField<HJHEGOOEAEJ>();

	public const int OBEANAGNHEO = 3;

	private static readonly FieldCodec<CBKMGCONGGK> KNDMKEJJEAI = FieldCodec.ForMessage(26u, CBKMGCONGGK.IDHIIDONIOL);

	private readonly RepeatedField<CBKMGCONGGK> GDAPFFLAOCK = new RepeatedField<CBKMGCONGGK>();

	public const int EDLGMNOGDFB = 4;

	private static readonly FieldCodec<NIDHBBMKEJN> OHEEJACHDHF = FieldCodec.ForMessage(34u, NIDHBBMKEJN.IDHIIDONIOL);

	private readonly RepeatedField<NIDHBBMKEJN> GFFALPCOPBO = new RepeatedField<NIDHBBMKEJN>();

	public const int OKMPBIPBPDL = 5;

	private MOKFBNBMJCK IGBODCJPKME;

	public const int CEMNMOADIHO = 6;

	private KCFGFKLDANG BIDBGBGBOOD;

	public const int NNBHPLPAOIN = 7;

	private static readonly FieldCodec<OHPFFHIILLB> HLEEDNADCDD = FieldCodec.ForMessage(58u, OHPFFHIILLB.IDHIIDONIOL);

	private readonly RepeatedField<OHPFFHIILLB> BLBJKHPCBDJ = new RepeatedField<OHPFFHIILLB>();

	public const int DPIFHALAGID = 8;

	private MAICNDALIJC JDGKDFCHCNC;

	public const int CLHMHGCNFPM = 9;

	private static readonly FieldCodec<NBMLPMNPIMG> AOEGAIPAJFF = FieldCodec.ForMessage(74u, NBMLPMNPIMG.IDHIIDONIOL);

	private readonly RepeatedField<NBMLPMNPIMG> BFGBNEPGBIA = new RepeatedField<NBMLPMNPIMG>();

	public const int PLFNNOKDHNF = 10;

	private static readonly FieldCodec<HDMOGEFCEMI> LOCAMIPKJKG = FieldCodec.ForMessage(82u, HDMOGEFCEMI.IDHIIDONIOL);

	private readonly RepeatedField<HDMOGEFCEMI> MCDOFEJDOOM = new RepeatedField<HDMOGEFCEMI>();

	public const int EKLONIMNPMH = 11;

	private long DOEHIBLBMEC;

	public const int ADACFKHKIGN = 12;

	private static readonly FieldCodec<ANAMHCHLOJC> BGHBMKJJJCI = FieldCodec.ForMessage(98u, ANAMHCHLOJC.IDHIIDONIOL);

	private readonly RepeatedField<ANAMHCHLOJC> KMLCOLPPILI = new RepeatedField<ANAMHCHLOJC>();

	public const int LNNDGKPHFAP = 13;

	private NDIAHGNDNBE MIBMOEEDFMC;

	public const int NGGHJEBADIG = 14;

	private static readonly FieldCodec<HLBPMHHKNDN> KIFCJCOPPLE = FieldCodec.ForMessage(114u, HLBPMHHKNDN.IDHIIDONIOL);

	private readonly RepeatedField<HLBPMHHKNDN> ACIDKAGMOOL = new RepeatedField<HLBPMHHKNDN>();

	public const int FOABDKGFPAI = 15;

	private static readonly FieldCodec<HNLPGDOLHCK> NLNPAFLBJKK = FieldCodec.ForMessage(122u, HNLPGDOLHCK.IDHIIDONIOL);

	private readonly RepeatedField<HNLPGDOLHCK> JKLLAPJKENE = new RepeatedField<HNLPGDOLHCK>();

	public const int FCILPDFLOIL = 16;

	private static readonly FieldCodec<NMGOLDMJBAM> PLAECKIJNOI = FieldCodec.ForMessage(130u, NMGOLDMJBAM.IDHIIDONIOL);

	private readonly RepeatedField<NMGOLDMJBAM> IJJFPDCFHBC = new RepeatedField<NMGOLDMJBAM>();

	public const int LPIGENGLMLC = 17;

	private static readonly FieldCodec<NFOEMANJCNG> IMFAPCLOAHO = FieldCodec.ForMessage(138u, NFOEMANJCNG.IDHIIDONIOL);

	private readonly RepeatedField<NFOEMANJCNG> EOFPNCOJOCK = new RepeatedField<NFOEMANJCNG>();

	public const int KOOACFCPLDM = 18;

	private static readonly FieldCodec<LBCHAFABGFL> ELLMMKCCEHE = FieldCodec.ForMessage(146u, LBCHAFABGFL.IDHIIDONIOL);

	private readonly RepeatedField<LBCHAFABGFL> ACKOJHCLOMG = new RepeatedField<LBCHAFABGFL>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IBNIPDLJNJP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BFAOFMKEIIC> NBEKOOOAADI => NHJMHOBNBMB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<HJHEGOOEAEJ> GBKNDKOPJND => MIMIMICAMGK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<CBKMGCONGGK> EEEHJLMIHPK => GDAPFFLAOCK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NIDHBBMKEJN> KFNMHJOJCOP => GFFALPCOPBO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MOKFBNBMJCK FGCKOIFMBFB
	{
		get
		{
			return IGBODCJPKME;
		}
		set
		{
			IGBODCJPKME = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KCFGFKLDANG ILLBEDFKJJM
	{
		get
		{
			return BIDBGBGBOOD;
		}
		set
		{
			BIDBGBGBOOD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OHPFFHIILLB> MHBKGNCBDFG => BLBJKHPCBDJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MAICNDALIJC BBIFNDJHIMF
	{
		get
		{
			return JDGKDFCHCNC;
		}
		set
		{
			JDGKDFCHCNC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NBMLPMNPIMG> CKDCNHBMADO => BFGBNEPGBIA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<HDMOGEFCEMI> JMBPCDFFAIA => MCDOFEJDOOM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long KNKCELILFHF
	{
		get
		{
			return DOEHIBLBMEC;
		}
		set
		{
			DOEHIBLBMEC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ANAMHCHLOJC> BJDAOKGEDCI => KMLCOLPPILI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NDIAHGNDNBE DFHIOMJOHDM
	{
		get
		{
			return MIBMOEEDFMC;
		}
		set
		{
			MIBMOEEDFMC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<HLBPMHHKNDN> ADGDJBBCJKF => ACIDKAGMOOL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<HNLPGDOLHCK> BDCPKEKDOPH => JKLLAPJKENE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NMGOLDMJBAM> BPIIHCOOJEN => IJJFPDCFHBC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NFOEMANJCNG> BONNJGHCNBD => EOFPNCOJOCK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LBCHAFABGFL> GKKJGBMHKNO => ACKOJHCLOMG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IBNIPDLJNJP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IBNIPDLJNJP(IBNIPDLJNJP FAGMGGJEEDO)
		: this()
	{
		NHJMHOBNBMB = FAGMGGJEEDO.NHJMHOBNBMB.Clone();
		MIMIMICAMGK = FAGMGGJEEDO.MIMIMICAMGK.Clone();
		GDAPFFLAOCK = FAGMGGJEEDO.GDAPFFLAOCK.Clone();
		GFFALPCOPBO = FAGMGGJEEDO.GFFALPCOPBO.Clone();
		IGBODCJPKME = ((FAGMGGJEEDO.IGBODCJPKME != null) ? FAGMGGJEEDO.IGBODCJPKME.Clone() : null);
		BIDBGBGBOOD = ((FAGMGGJEEDO.BIDBGBGBOOD != null) ? FAGMGGJEEDO.BIDBGBGBOOD.Clone() : null);
		BLBJKHPCBDJ = FAGMGGJEEDO.BLBJKHPCBDJ.Clone();
		JDGKDFCHCNC = ((FAGMGGJEEDO.JDGKDFCHCNC != null) ? FAGMGGJEEDO.JDGKDFCHCNC.Clone() : null);
		BFGBNEPGBIA = FAGMGGJEEDO.BFGBNEPGBIA.Clone();
		MCDOFEJDOOM = FAGMGGJEEDO.MCDOFEJDOOM.Clone();
		DOEHIBLBMEC = FAGMGGJEEDO.DOEHIBLBMEC;
		KMLCOLPPILI = FAGMGGJEEDO.KMLCOLPPILI.Clone();
		MIBMOEEDFMC = ((FAGMGGJEEDO.MIBMOEEDFMC != null) ? FAGMGGJEEDO.MIBMOEEDFMC.Clone() : null);
		ACIDKAGMOOL = FAGMGGJEEDO.ACIDKAGMOOL.Clone();
		JKLLAPJKENE = FAGMGGJEEDO.JKLLAPJKENE.Clone();
		IJJFPDCFHBC = FAGMGGJEEDO.IJJFPDCFHBC.Clone();
		EOFPNCOJOCK = FAGMGGJEEDO.EOFPNCOJOCK.Clone();
		ACKOJHCLOMG = FAGMGGJEEDO.ACKOJHCLOMG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += NHJMHOBNBMB.CalculateSize(BIDFDCHFHDP);
		num += MIMIMICAMGK.CalculateSize(OCGEBCOMPMH);
		num += GDAPFFLAOCK.CalculateSize(KNDMKEJJEAI);
		num += GFFALPCOPBO.CalculateSize(OHEEJACHDHF);
		if (IGBODCJPKME != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FGCKOIFMBFB);
		}
		if (BIDBGBGBOOD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ILLBEDFKJJM);
		}
		num += BLBJKHPCBDJ.CalculateSize(HLEEDNADCDD);
		if (JDGKDFCHCNC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BBIFNDJHIMF);
		}
		num += BFGBNEPGBIA.CalculateSize(AOEGAIPAJFF);
		num += MCDOFEJDOOM.CalculateSize(LOCAMIPKJKG);
		if (KNKCELILFHF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KNKCELILFHF);
		}
		num += KMLCOLPPILI.CalculateSize(BGHBMKJJJCI);
		if (MIBMOEEDFMC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DFHIOMJOHDM);
		}
		num += ACIDKAGMOOL.CalculateSize(KIFCJCOPPLE);
		num += JKLLAPJKENE.CalculateSize(NLNPAFLBJKK);
		num += IJJFPDCFHBC.CalculateSize(PLAECKIJNOI);
		num += EOFPNCOJOCK.CalculateSize(IMFAPCLOAHO);
		num += ACKOJHCLOMG.CalculateSize(ELLMMKCCEHE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NHJMHOBNBMB.WriteTo(ref PIDKCNDGKEF, BIDFDCHFHDP);
		MIMIMICAMGK.WriteTo(ref PIDKCNDGKEF, OCGEBCOMPMH);
		GDAPFFLAOCK.WriteTo(ref PIDKCNDGKEF, KNDMKEJJEAI);
		GFFALPCOPBO.WriteTo(ref PIDKCNDGKEF, OHEEJACHDHF);
		if (IGBODCJPKME != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(FGCKOIFMBFB);
		}
		if (BIDBGBGBOOD != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(ILLBEDFKJJM);
		}
		BLBJKHPCBDJ.WriteTo(ref PIDKCNDGKEF, HLEEDNADCDD);
		if (JDGKDFCHCNC != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(BBIFNDJHIMF);
		}
		BFGBNEPGBIA.WriteTo(ref PIDKCNDGKEF, AOEGAIPAJFF);
		MCDOFEJDOOM.WriteTo(ref PIDKCNDGKEF, LOCAMIPKJKG);
		if (KNKCELILFHF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt64(KNKCELILFHF);
		}
		KMLCOLPPILI.WriteTo(ref PIDKCNDGKEF, BGHBMKJJJCI);
		if (MIBMOEEDFMC != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(DFHIOMJOHDM);
		}
		ACIDKAGMOOL.WriteTo(ref PIDKCNDGKEF, KIFCJCOPPLE);
		JKLLAPJKENE.WriteTo(ref PIDKCNDGKEF, NLNPAFLBJKK);
		IJJFPDCFHBC.WriteTo(ref PIDKCNDGKEF, PLAECKIJNOI);
		EOFPNCOJOCK.WriteTo(ref PIDKCNDGKEF, IMFAPCLOAHO);
		ACKOJHCLOMG.WriteTo(ref PIDKCNDGKEF, ELLMMKCCEHE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IBNIPDLJNJP Clone()
	{
		return new IBNIPDLJNJP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IBNIPDLJNJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NHJMHOBNBMB.Equals(FAGMGGJEEDO.NHJMHOBNBMB))
		{
			return false;
		}
		if (!MIMIMICAMGK.Equals(FAGMGGJEEDO.MIMIMICAMGK))
		{
			return false;
		}
		if (!GDAPFFLAOCK.Equals(FAGMGGJEEDO.GDAPFFLAOCK))
		{
			return false;
		}
		if (!GFFALPCOPBO.Equals(FAGMGGJEEDO.GFFALPCOPBO))
		{
			return false;
		}
		if (!object.Equals(FGCKOIFMBFB, FAGMGGJEEDO.FGCKOIFMBFB))
		{
			return false;
		}
		if (!object.Equals(ILLBEDFKJJM, FAGMGGJEEDO.ILLBEDFKJJM))
		{
			return false;
		}
		if (!BLBJKHPCBDJ.Equals(FAGMGGJEEDO.BLBJKHPCBDJ))
		{
			return false;
		}
		if (!object.Equals(BBIFNDJHIMF, FAGMGGJEEDO.BBIFNDJHIMF))
		{
			return false;
		}
		if (!BFGBNEPGBIA.Equals(FAGMGGJEEDO.BFGBNEPGBIA))
		{
			return false;
		}
		if (!MCDOFEJDOOM.Equals(FAGMGGJEEDO.MCDOFEJDOOM))
		{
			return false;
		}
		if (KNKCELILFHF != FAGMGGJEEDO.KNKCELILFHF)
		{
			return false;
		}
		if (!KMLCOLPPILI.Equals(FAGMGGJEEDO.KMLCOLPPILI))
		{
			return false;
		}
		if (!object.Equals(DFHIOMJOHDM, FAGMGGJEEDO.DFHIOMJOHDM))
		{
			return false;
		}
		if (!ACIDKAGMOOL.Equals(FAGMGGJEEDO.ACIDKAGMOOL))
		{
			return false;
		}
		if (!JKLLAPJKENE.Equals(FAGMGGJEEDO.JKLLAPJKENE))
		{
			return false;
		}
		if (!IJJFPDCFHBC.Equals(FAGMGGJEEDO.IJJFPDCFHBC))
		{
			return false;
		}
		if (!EOFPNCOJOCK.Equals(FAGMGGJEEDO.EOFPNCOJOCK))
		{
			return false;
		}
		if (!ACKOJHCLOMG.Equals(FAGMGGJEEDO.ACKOJHCLOMG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IBNIPDLJNJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		NHJMHOBNBMB.Add(FAGMGGJEEDO.NHJMHOBNBMB);
		MIMIMICAMGK.Add(FAGMGGJEEDO.MIMIMICAMGK);
		GDAPFFLAOCK.Add(FAGMGGJEEDO.GDAPFFLAOCK);
		GFFALPCOPBO.Add(FAGMGGJEEDO.GFFALPCOPBO);
		if (FAGMGGJEEDO.IGBODCJPKME != null)
		{
			if (IGBODCJPKME == null)
			{
				FGCKOIFMBFB = new MOKFBNBMJCK();
			}
			FGCKOIFMBFB.MergeFrom(FAGMGGJEEDO.FGCKOIFMBFB);
		}
		if (FAGMGGJEEDO.BIDBGBGBOOD != null)
		{
			if (BIDBGBGBOOD == null)
			{
				ILLBEDFKJJM = new KCFGFKLDANG();
			}
			ILLBEDFKJJM.MergeFrom(FAGMGGJEEDO.ILLBEDFKJJM);
		}
		BLBJKHPCBDJ.Add(FAGMGGJEEDO.BLBJKHPCBDJ);
		if (FAGMGGJEEDO.JDGKDFCHCNC != null)
		{
			if (JDGKDFCHCNC == null)
			{
				BBIFNDJHIMF = new MAICNDALIJC();
			}
			BBIFNDJHIMF.MergeFrom(FAGMGGJEEDO.BBIFNDJHIMF);
		}
		BFGBNEPGBIA.Add(FAGMGGJEEDO.BFGBNEPGBIA);
		MCDOFEJDOOM.Add(FAGMGGJEEDO.MCDOFEJDOOM);
		if (FAGMGGJEEDO.KNKCELILFHF != 0L)
		{
			KNKCELILFHF = FAGMGGJEEDO.KNKCELILFHF;
		}
		KMLCOLPPILI.Add(FAGMGGJEEDO.KMLCOLPPILI);
		if (FAGMGGJEEDO.MIBMOEEDFMC != null)
		{
			if (MIBMOEEDFMC == null)
			{
				DFHIOMJOHDM = new NDIAHGNDNBE();
			}
			DFHIOMJOHDM.MergeFrom(FAGMGGJEEDO.DFHIOMJOHDM);
		}
		ACIDKAGMOOL.Add(FAGMGGJEEDO.ACIDKAGMOOL);
		JKLLAPJKENE.Add(FAGMGGJEEDO.JKLLAPJKENE);
		IJJFPDCFHBC.Add(FAGMGGJEEDO.IJJFPDCFHBC);
		EOFPNCOJOCK.Add(FAGMGGJEEDO.EOFPNCOJOCK);
		ACKOJHCLOMG.Add(FAGMGGJEEDO.ACKOJHCLOMG);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NHJMHOBNBMB.GetHashCode();
		num ^= MIMIMICAMGK.GetHashCode();
		num ^= GDAPFFLAOCK.GetHashCode();
		num ^= GFFALPCOPBO.GetHashCode();
		if (IGBODCJPKME != null)
		{
			num ^= FGCKOIFMBFB.GetHashCode();
		}
		if (BIDBGBGBOOD != null)
		{
			num ^= ILLBEDFKJJM.GetHashCode();
		}
		num ^= BLBJKHPCBDJ.GetHashCode();
		if (JDGKDFCHCNC != null)
		{
			num ^= BBIFNDJHIMF.GetHashCode();
		}
		num ^= BFGBNEPGBIA.GetHashCode();
		num ^= MCDOFEJDOOM.GetHashCode();
		if (KNKCELILFHF != 0L)
		{
			num ^= KNKCELILFHF.GetHashCode();
		}
		num ^= KMLCOLPPILI.GetHashCode();
		if (MIBMOEEDFMC != null)
		{
			num ^= DFHIOMJOHDM.GetHashCode();
		}
		num ^= ACIDKAGMOOL.GetHashCode();
		num ^= JKLLAPJKENE.GetHashCode();
		num ^= IJJFPDCFHBC.GetHashCode();
		num ^= EOFPNCOJOCK.GetHashCode();
		num ^= ACKOJHCLOMG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBNIPDLJNJP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
			case 10u:
				NHJMHOBNBMB.AddEntriesFrom(ref NJLELAOLJLP, BIDFDCHFHDP);
				break;
			case 18u:
				MIMIMICAMGK.AddEntriesFrom(ref NJLELAOLJLP, OCGEBCOMPMH);
				break;
			case 26u:
				GDAPFFLAOCK.AddEntriesFrom(ref NJLELAOLJLP, KNDMKEJJEAI);
				break;
			case 34u:
				GFFALPCOPBO.AddEntriesFrom(ref NJLELAOLJLP, OHEEJACHDHF);
				break;
			case 42u:
				if (IGBODCJPKME == null)
				{
					FGCKOIFMBFB = new MOKFBNBMJCK();
				}
				NJLELAOLJLP.ReadMessage(FGCKOIFMBFB);
				break;
			case 50u:
				if (BIDBGBGBOOD == null)
				{
					ILLBEDFKJJM = new KCFGFKLDANG();
				}
				NJLELAOLJLP.ReadMessage(ILLBEDFKJJM);
				break;
			case 58u:
				BLBJKHPCBDJ.AddEntriesFrom(ref NJLELAOLJLP, HLEEDNADCDD);
				break;
			case 66u:
				if (JDGKDFCHCNC == null)
				{
					BBIFNDJHIMF = new MAICNDALIJC();
				}
				NJLELAOLJLP.ReadMessage(BBIFNDJHIMF);
				break;
			case 74u:
				BFGBNEPGBIA.AddEntriesFrom(ref NJLELAOLJLP, AOEGAIPAJFF);
				break;
			case 82u:
				MCDOFEJDOOM.AddEntriesFrom(ref NJLELAOLJLP, LOCAMIPKJKG);
				break;
			case 88u:
				KNKCELILFHF = NJLELAOLJLP.ReadInt64();
				break;
			case 98u:
				KMLCOLPPILI.AddEntriesFrom(ref NJLELAOLJLP, BGHBMKJJJCI);
				break;
			case 106u:
				if (MIBMOEEDFMC == null)
				{
					DFHIOMJOHDM = new NDIAHGNDNBE();
				}
				NJLELAOLJLP.ReadMessage(DFHIOMJOHDM);
				break;
			case 114u:
				ACIDKAGMOOL.AddEntriesFrom(ref NJLELAOLJLP, KIFCJCOPPLE);
				break;
			case 122u:
				JKLLAPJKENE.AddEntriesFrom(ref NJLELAOLJLP, NLNPAFLBJKK);
				break;
			case 130u:
				IJJFPDCFHBC.AddEntriesFrom(ref NJLELAOLJLP, PLAECKIJNOI);
				break;
			case 138u:
				EOFPNCOJOCK.AddEntriesFrom(ref NJLELAOLJLP, IMFAPCLOAHO);
				break;
			case 146u:
				ACKOJHCLOMG.AddEntriesFrom(ref NJLELAOLJLP, ELLMMKCCEHE);
				break;
			}
		}
	}
}
