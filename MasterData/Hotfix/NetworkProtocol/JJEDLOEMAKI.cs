using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JJEDLOEMAKI : IMessage<JJEDLOEMAKI>, IMessage, IEquatable<JJEDLOEMAKI>, IDeepCloneable<JJEDLOEMAKI>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class ODHDOKDEDHE
	{
		public enum GIINHIBKIDA
		{
			[OriginalName("Normal")]
			Normal,
			[OriginalName("PriceAgain")]
			PriceAgain,
			[OriginalName("LimitAgain")]
			LimitAgain,
			[OriginalName("OptionalError")]
			OptionalError,
			[OriginalName("CostError")]
			CostError,
			[OriginalName("Locked")]
			Locked,
			[OriginalName("Tourists")]
			Tourists,
			[OriginalName("ChildrenLimit")]
			ChildrenLimit,
			[OriginalName("ItemLimit")]
			ItemLimit
		}
	}

	private static readonly MessageParser<JJEDLOEMAKI> MMNJJHHIGGP = new MessageParser<JJEDLOEMAKI>(() => new JJEDLOEMAKI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FNODPMBBJFL = 1;

	private static readonly MapField<uint, MFBEAGHDPJH>.Codec NPABFELEANE = new MapField<uint, MFBEAGHDPJH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, MFBEAGHDPJH.IDHIIDONIOL), 10u);

	private readonly MapField<uint, MFBEAGHDPJH> CJIANMPGLNO = new MapField<uint, MFBEAGHDPJH>();

	public const int IEONNGOEKJH = 2;

	private CEMEIDDNKAK BILDLHBIMOP;

	public const int DDICBKOPGOO = 3;

	private long JIFBIBKGCEJ;

	public const int ONLHHDMDDPL = 4;

	private static readonly MapField<uint, BGGGDFAODBO>.Codec NPEHNLEKIHK = new MapField<uint, BGGGDFAODBO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, BGGGDFAODBO.IDHIIDONIOL), 34u);

	private readonly MapField<uint, BGGGDFAODBO> AFMBMPONJAA = new MapField<uint, BGGGDFAODBO>();

	public const int BBICPNCOGBJ = 5;

	private static readonly MapField<uint, uint>.Codec BJPMKKMLMDN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> OKPDGAFFNMG = new MapField<uint, uint>();

	public const int FHOFFECDPAF = 7;

	private static readonly MapField<string, uint>.Codec NKMEPMJGOEE = new MapField<string, uint>.Codec(FieldCodec.ForString(10u, ""), FieldCodec.ForUInt32(16u, 0u), 58u);

	private readonly MapField<string, uint> EOPPMJNFAML = new MapField<string, uint>();

	public const int OOMEKHDBDNA = 11;

	private static readonly MapField<uint, long>.Codec CFDFAEBIAEB = new MapField<uint, long>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt64(16u, 0L), 90u);

	private readonly MapField<uint, long> DBAALGBEJAG = new MapField<uint, long>();

	public const int AOFJAJIIAPO = 10;

	private NFKHOCMCHMN KBLJCFIMKPJ;

	public const int LEAPLMCKPHL = 12;

	private static readonly MapField<uint, uint>.Codec OCEMCDBPPKG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 98u);

	private readonly MapField<uint, uint> KBLFJPOBDIG = new MapField<uint, uint>();

	public const int KDDONMGKCHB = 13;

	private static readonly MapField<uint, uint>.Codec EMBIBGHFNFM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 106u);

	private readonly MapField<uint, uint> CMKKHMBHOLN = new MapField<uint, uint>();

	public const int DDDHOEEIHAJ = 14;

	private static readonly MapField<uint, bool>.Codec GODEHAOINFM = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 114u);

	private readonly MapField<uint, bool> DAPPGFAPJKM = new MapField<uint, bool>();

	public const int GHMBDBGNLOA = 15;

	private uint JOLAFAKAHNO;

	public const int LNFHFLNCKMB = 16;

	private static readonly MapField<uint, bool>.Codec CNHKOIFJAMH = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 130u);

	private readonly MapField<uint, bool> NEELECPOJGD = new MapField<uint, bool>();

	public const int NLOLDDOJNCH = 17;

	private static readonly MapField<long, uint>.Codec NEMBFAMFECB = new MapField<long, uint>.Codec(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForUInt32(16u, 0u), 138u);

	private readonly MapField<long, uint> JDBLCFHLABI = new MapField<long, uint>();

	public const int FFMLGHOFPDO = 18;

	private OBGFPLJOCJP EOFCEDMCLOJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JJEDLOEMAKI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, MFBEAGHDPJH> KKCNHFMMJPK => CJIANMPGLNO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CEMEIDDNKAK LGMGHANPOHD
	{
		get
		{
			return BILDLHBIMOP;
		}
		set
		{
			BILDLHBIMOP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long PJOAANGBOKH
	{
		get
		{
			return JIFBIBKGCEJ;
		}
		set
		{
			JIFBIBKGCEJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, BGGGDFAODBO> PFKHHCLLGDN => AFMBMPONJAA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> GPEFCCCFACL => OKPDGAFFNMG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<string, uint> MHNMEHBPLOD => EOPPMJNFAML;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, long> OILALMFPLOI => DBAALGBEJAG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NFKHOCMCHMN KOPEFMIMJMK
	{
		get
		{
			return KBLJCFIMKPJ;
		}
		set
		{
			KBLJCFIMKPJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> AGFOJEEDBMD => KBLFJPOBDIG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> CPJHOOBMBAA => CMKKHMBHOLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> EACJMOIPEIH => DAPPGFAPJKM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KLKHBPLJENG
	{
		get
		{
			return JOLAFAKAHNO;
		}
		set
		{
			JOLAFAKAHNO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> LCGGILNCANG => NEELECPOJGD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<long, uint> GKMDDMGNBFN => JDBLCFHLABI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OBGFPLJOCJP GKFFGJMJAFL
	{
		get
		{
			return EOFCEDMCLOJ;
		}
		set
		{
			EOFCEDMCLOJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JJEDLOEMAKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		CJIANMPGLNO.Add(FAGMGGJEEDO.CJIANMPGLNO);
		if (FAGMGGJEEDO.BILDLHBIMOP != null)
		{
			if (BILDLHBIMOP == null)
			{
				LGMGHANPOHD = new CEMEIDDNKAK();
			}
			LGMGHANPOHD.MergeFrom(FAGMGGJEEDO.LGMGHANPOHD);
		}
		if (FAGMGGJEEDO.PJOAANGBOKH != 0L)
		{
			PJOAANGBOKH = FAGMGGJEEDO.PJOAANGBOKH;
		}
		AFMBMPONJAA.Add(FAGMGGJEEDO.AFMBMPONJAA);
		OKPDGAFFNMG.Add(FAGMGGJEEDO.OKPDGAFFNMG);
		EOPPMJNFAML.Add(FAGMGGJEEDO.EOPPMJNFAML);
		DBAALGBEJAG.Add(FAGMGGJEEDO.DBAALGBEJAG);
		if (FAGMGGJEEDO.KBLJCFIMKPJ != null)
		{
			if (KBLJCFIMKPJ == null)
			{
				KOPEFMIMJMK = new NFKHOCMCHMN();
			}
			KOPEFMIMJMK.MergeFrom(FAGMGGJEEDO.KOPEFMIMJMK);
		}
		KBLFJPOBDIG.Add(FAGMGGJEEDO.KBLFJPOBDIG);
		CMKKHMBHOLN.Add(FAGMGGJEEDO.CMKKHMBHOLN);
		DAPPGFAPJKM.Add(FAGMGGJEEDO.DAPPGFAPJKM);
		if (FAGMGGJEEDO.KLKHBPLJENG != 0)
		{
			KLKHBPLJENG = FAGMGGJEEDO.KLKHBPLJENG;
		}
		NEELECPOJGD.Add(FAGMGGJEEDO.NEELECPOJGD);
		JDBLCFHLABI.Add(FAGMGGJEEDO.JDBLCFHLABI);
		if (FAGMGGJEEDO.EOFCEDMCLOJ != null)
		{
			if (EOFCEDMCLOJ == null)
			{
				GKFFGJMJAFL = new OBGFPLJOCJP();
			}
			GKFFGJMJAFL.MergeFrom(FAGMGGJEEDO.GKFFGJMJAFL);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CJIANMPGLNO.WriteTo(ref PIDKCNDGKEF, NPABFELEANE);
		if (BILDLHBIMOP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LGMGHANPOHD);
		}
		if (PJOAANGBOKH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(PJOAANGBOKH);
		}
		AFMBMPONJAA.WriteTo(ref PIDKCNDGKEF, NPEHNLEKIHK);
		OKPDGAFFNMG.WriteTo(ref PIDKCNDGKEF, BJPMKKMLMDN);
		EOPPMJNFAML.WriteTo(ref PIDKCNDGKEF, NKMEPMJGOEE);
		if (KBLJCFIMKPJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(KOPEFMIMJMK);
		}
		DBAALGBEJAG.WriteTo(ref PIDKCNDGKEF, CFDFAEBIAEB);
		KBLFJPOBDIG.WriteTo(ref PIDKCNDGKEF, OCEMCDBPPKG);
		CMKKHMBHOLN.WriteTo(ref PIDKCNDGKEF, EMBIBGHFNFM);
		DAPPGFAPJKM.WriteTo(ref PIDKCNDGKEF, GODEHAOINFM);
		if (KLKHBPLJENG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(KLKHBPLJENG);
		}
		NEELECPOJGD.WriteTo(ref PIDKCNDGKEF, CNHKOIFJAMH);
		JDBLCFHLABI.WriteTo(ref PIDKCNDGKEF, NEMBFAMFECB);
		if (EOFCEDMCLOJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteMessage(GKFFGJMJAFL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JJEDLOEMAKI Clone()
	{
		return new JJEDLOEMAKI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CJIANMPGLNO.CalculateSize(NPABFELEANE);
		if (BILDLHBIMOP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LGMGHANPOHD);
		}
		if (PJOAANGBOKH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PJOAANGBOKH);
		}
		num += AFMBMPONJAA.CalculateSize(NPEHNLEKIHK);
		num += OKPDGAFFNMG.CalculateSize(BJPMKKMLMDN);
		num += EOPPMJNFAML.CalculateSize(NKMEPMJGOEE);
		num += DBAALGBEJAG.CalculateSize(CFDFAEBIAEB);
		if (KBLJCFIMKPJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KOPEFMIMJMK);
		}
		num += KBLFJPOBDIG.CalculateSize(OCEMCDBPPKG);
		num += CMKKHMBHOLN.CalculateSize(EMBIBGHFNFM);
		num += DAPPGFAPJKM.CalculateSize(GODEHAOINFM);
		if (KLKHBPLJENG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLKHBPLJENG);
		}
		num += NEELECPOJGD.CalculateSize(CNHKOIFJAMH);
		num += JDBLCFHLABI.CalculateSize(NEMBFAMFECB);
		if (EOFCEDMCLOJ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GKFFGJMJAFL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JJEDLOEMAKI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JJEDLOEMAKI(JJEDLOEMAKI FAGMGGJEEDO)
		: this()
	{
		CJIANMPGLNO = FAGMGGJEEDO.CJIANMPGLNO.Clone();
		BILDLHBIMOP = ((FAGMGGJEEDO.BILDLHBIMOP != null) ? FAGMGGJEEDO.BILDLHBIMOP.Clone() : null);
		JIFBIBKGCEJ = FAGMGGJEEDO.JIFBIBKGCEJ;
		AFMBMPONJAA = FAGMGGJEEDO.AFMBMPONJAA.Clone();
		OKPDGAFFNMG = FAGMGGJEEDO.OKPDGAFFNMG.Clone();
		EOPPMJNFAML = FAGMGGJEEDO.EOPPMJNFAML.Clone();
		DBAALGBEJAG = FAGMGGJEEDO.DBAALGBEJAG.Clone();
		KBLJCFIMKPJ = ((FAGMGGJEEDO.KBLJCFIMKPJ != null) ? FAGMGGJEEDO.KBLJCFIMKPJ.Clone() : null);
		KBLFJPOBDIG = FAGMGGJEEDO.KBLFJPOBDIG.Clone();
		CMKKHMBHOLN = FAGMGGJEEDO.CMKKHMBHOLN.Clone();
		DAPPGFAPJKM = FAGMGGJEEDO.DAPPGFAPJKM.Clone();
		JOLAFAKAHNO = FAGMGGJEEDO.JOLAFAKAHNO;
		NEELECPOJGD = FAGMGGJEEDO.NEELECPOJGD.Clone();
		JDBLCFHLABI = FAGMGGJEEDO.JDBLCFHLABI.Clone();
		EOFCEDMCLOJ = ((FAGMGGJEEDO.EOFCEDMCLOJ != null) ? FAGMGGJEEDO.EOFCEDMCLOJ.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KKCNHFMMJPK.GetHashCode();
		if (BILDLHBIMOP != null)
		{
			num ^= LGMGHANPOHD.GetHashCode();
		}
		if (PJOAANGBOKH != 0L)
		{
			num ^= PJOAANGBOKH.GetHashCode();
		}
		num ^= PFKHHCLLGDN.GetHashCode();
		num ^= GPEFCCCFACL.GetHashCode();
		num ^= MHNMEHBPLOD.GetHashCode();
		num ^= OILALMFPLOI.GetHashCode();
		if (KBLJCFIMKPJ != null)
		{
			num ^= KOPEFMIMJMK.GetHashCode();
		}
		num ^= AGFOJEEDBMD.GetHashCode();
		num ^= CPJHOOBMBAA.GetHashCode();
		num ^= EACJMOIPEIH.GetHashCode();
		if (KLKHBPLJENG != 0)
		{
			num ^= KLKHBPLJENG.GetHashCode();
		}
		num ^= LCGGILNCANG.GetHashCode();
		num ^= GKMDDMGNBFN.GetHashCode();
		if (EOFCEDMCLOJ != null)
		{
			num ^= GKFFGJMJAFL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJEDLOEMAKI);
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
			case 10u:
				CJIANMPGLNO.AddEntriesFrom(ref NJLELAOLJLP, NPABFELEANE);
				break;
			case 18u:
				if (BILDLHBIMOP == null)
				{
					LGMGHANPOHD = new CEMEIDDNKAK();
				}
				NJLELAOLJLP.ReadMessage(LGMGHANPOHD);
				break;
			case 24u:
				PJOAANGBOKH = NJLELAOLJLP.ReadInt64();
				break;
			case 34u:
				AFMBMPONJAA.AddEntriesFrom(ref NJLELAOLJLP, NPEHNLEKIHK);
				break;
			case 42u:
				OKPDGAFFNMG.AddEntriesFrom(ref NJLELAOLJLP, BJPMKKMLMDN);
				break;
			case 58u:
				EOPPMJNFAML.AddEntriesFrom(ref NJLELAOLJLP, NKMEPMJGOEE);
				break;
			case 82u:
				if (KBLJCFIMKPJ == null)
				{
					KOPEFMIMJMK = new NFKHOCMCHMN();
				}
				NJLELAOLJLP.ReadMessage(KOPEFMIMJMK);
				break;
			case 90u:
				DBAALGBEJAG.AddEntriesFrom(ref NJLELAOLJLP, CFDFAEBIAEB);
				break;
			case 98u:
				KBLFJPOBDIG.AddEntriesFrom(ref NJLELAOLJLP, OCEMCDBPPKG);
				break;
			case 106u:
				CMKKHMBHOLN.AddEntriesFrom(ref NJLELAOLJLP, EMBIBGHFNFM);
				break;
			case 114u:
				DAPPGFAPJKM.AddEntriesFrom(ref NJLELAOLJLP, GODEHAOINFM);
				break;
			case 120u:
				KLKHBPLJENG = NJLELAOLJLP.ReadUInt32();
				break;
			case 130u:
				NEELECPOJGD.AddEntriesFrom(ref NJLELAOLJLP, CNHKOIFJAMH);
				break;
			case 138u:
				JDBLCFHLABI.AddEntriesFrom(ref NJLELAOLJLP, NEMBFAMFECB);
				break;
			case 146u:
				if (EOFCEDMCLOJ == null)
				{
					GKFFGJMJAFL = new OBGFPLJOCJP();
				}
				NJLELAOLJLP.ReadMessage(GKFFGJMJAFL);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JJEDLOEMAKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!KKCNHFMMJPK.Equals(FAGMGGJEEDO.KKCNHFMMJPK))
		{
			return false;
		}
		if (!object.Equals(LGMGHANPOHD, FAGMGGJEEDO.LGMGHANPOHD))
		{
			return false;
		}
		if (PJOAANGBOKH != FAGMGGJEEDO.PJOAANGBOKH)
		{
			return false;
		}
		if (!PFKHHCLLGDN.Equals(FAGMGGJEEDO.PFKHHCLLGDN))
		{
			return false;
		}
		if (!GPEFCCCFACL.Equals(FAGMGGJEEDO.GPEFCCCFACL))
		{
			return false;
		}
		if (!MHNMEHBPLOD.Equals(FAGMGGJEEDO.MHNMEHBPLOD))
		{
			return false;
		}
		if (!OILALMFPLOI.Equals(FAGMGGJEEDO.OILALMFPLOI))
		{
			return false;
		}
		if (!object.Equals(KOPEFMIMJMK, FAGMGGJEEDO.KOPEFMIMJMK))
		{
			return false;
		}
		if (!AGFOJEEDBMD.Equals(FAGMGGJEEDO.AGFOJEEDBMD))
		{
			return false;
		}
		if (!CPJHOOBMBAA.Equals(FAGMGGJEEDO.CPJHOOBMBAA))
		{
			return false;
		}
		if (!EACJMOIPEIH.Equals(FAGMGGJEEDO.EACJMOIPEIH))
		{
			return false;
		}
		if (KLKHBPLJENG != FAGMGGJEEDO.KLKHBPLJENG)
		{
			return false;
		}
		if (!LCGGILNCANG.Equals(FAGMGGJEEDO.LCGGILNCANG))
		{
			return false;
		}
		if (!GKMDDMGNBFN.Equals(FAGMGGJEEDO.GKMDDMGNBFN))
		{
			return false;
		}
		if (!object.Equals(GKFFGJMJAFL, FAGMGGJEEDO.GKFFGJMJAFL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
