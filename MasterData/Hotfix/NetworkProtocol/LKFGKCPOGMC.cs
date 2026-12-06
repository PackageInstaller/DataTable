using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LKFGKCPOGMC : IMessage<LKFGKCPOGMC>, IMessage, IEquatable<LKFGKCPOGMC>, IDeepCloneable<LKFGKCPOGMC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LKFGKCPOGMC> MMNJJHHIGGP = new MessageParser<LKFGKCPOGMC>(() => new LKFGKCPOGMC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FNODPMBBJFL = 1;

	private static readonly MapField<uint, MFBEAGHDPJH>.Codec NPABFELEANE = new MapField<uint, MFBEAGHDPJH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, MFBEAGHDPJH.IDHIIDONIOL), 10u);

	private readonly MapField<uint, MFBEAGHDPJH> CJIANMPGLNO = new MapField<uint, MFBEAGHDPJH>();

	public const int IEONNGOEKJH = 2;

	private CEMEIDDNKAK BILDLHBIMOP;

	public const int NCFLOIOHDDG = 3;

	private OEFBGCEJLCC NAJKCCCHLJN;

	public const int ONLHHDMDDPL = 4;

	private static readonly MapField<uint, BGGGDFAODBO>.Codec NPEHNLEKIHK = new MapField<uint, BGGGDFAODBO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, BGGGDFAODBO.IDHIIDONIOL), 34u);

	private readonly MapField<uint, BGGGDFAODBO> AFMBMPONJAA = new MapField<uint, BGGGDFAODBO>();

	public const int BBICPNCOGBJ = 5;

	private static readonly MapField<uint, uint>.Codec BJPMKKMLMDN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> OKPDGAFFNMG = new MapField<uint, uint>();

	public const int AOFJAJIIAPO = 10;

	private NFKHOCMCHMN KBLJCFIMKPJ;

	public const int OOMEKHDBDNA = 6;

	private static readonly MapField<uint, long>.Codec CFDFAEBIAEB = new MapField<uint, long>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt64(16u, 0L), 50u);

	private readonly MapField<uint, long> DBAALGBEJAG = new MapField<uint, long>();

	public const int KDDONMGKCHB = 7;

	private static readonly MapField<uint, uint>.Codec EMBIBGHFNFM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 58u);

	private readonly MapField<uint, uint> CMKKHMBHOLN = new MapField<uint, uint>();

	public const int DDDHOEEIHAJ = 11;

	private static readonly MapField<uint, bool>.Codec GODEHAOINFM = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 90u);

	private readonly MapField<uint, bool> DAPPGFAPJKM = new MapField<uint, bool>();

	public const int GHMBDBGNLOA = 12;

	private uint JOLAFAKAHNO;

	public const int LNFHFLNCKMB = 13;

	private static readonly MapField<uint, bool>.Codec CNHKOIFJAMH = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 106u);

	private readonly MapField<uint, bool> NEELECPOJGD = new MapField<uint, bool>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LKFGKCPOGMC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, MFBEAGHDPJH> KKCNHFMMJPK => CJIANMPGLNO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OEFBGCEJLCC OOBMAFNFHCM
	{
		get
		{
			return NAJKCCCHLJN;
		}
		set
		{
			NAJKCCCHLJN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, BGGGDFAODBO> PFKHHCLLGDN => AFMBMPONJAA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> GPEFCCCFACL => OKPDGAFFNMG;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, long> OILALMFPLOI => DBAALGBEJAG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> LCGGILNCANG => NEELECPOJGD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LKFGKCPOGMC Clone()
	{
		return new LKFGKCPOGMC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LKFGKCPOGMC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LKFGKCPOGMC FAGMGGJEEDO)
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
		if (!object.Equals(OOBMAFNFHCM, FAGMGGJEEDO.OOBMAFNFHCM))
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
		if (!object.Equals(KOPEFMIMJMK, FAGMGGJEEDO.KOPEFMIMJMK))
		{
			return false;
		}
		if (!OILALMFPLOI.Equals(FAGMGGJEEDO.OILALMFPLOI))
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
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		return Equals(FAGMGGJEEDO as LKFGKCPOGMC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LKFGKCPOGMC FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.NAJKCCCHLJN != null)
		{
			if (NAJKCCCHLJN == null)
			{
				OOBMAFNFHCM = new OEFBGCEJLCC();
			}
			OOBMAFNFHCM.MergeFrom(FAGMGGJEEDO.OOBMAFNFHCM);
		}
		AFMBMPONJAA.Add(FAGMGGJEEDO.AFMBMPONJAA);
		OKPDGAFFNMG.Add(FAGMGGJEEDO.OKPDGAFFNMG);
		if (FAGMGGJEEDO.KBLJCFIMKPJ != null)
		{
			if (KBLJCFIMKPJ == null)
			{
				KOPEFMIMJMK = new NFKHOCMCHMN();
			}
			KOPEFMIMJMK.MergeFrom(FAGMGGJEEDO.KOPEFMIMJMK);
		}
		DBAALGBEJAG.Add(FAGMGGJEEDO.DBAALGBEJAG);
		CMKKHMBHOLN.Add(FAGMGGJEEDO.CMKKHMBHOLN);
		DAPPGFAPJKM.Add(FAGMGGJEEDO.DAPPGFAPJKM);
		if (FAGMGGJEEDO.KLKHBPLJENG != 0)
		{
			KLKHBPLJENG = FAGMGGJEEDO.KLKHBPLJENG;
		}
		NEELECPOJGD.Add(FAGMGGJEEDO.NEELECPOJGD);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += CJIANMPGLNO.CalculateSize(NPABFELEANE);
		if (BILDLHBIMOP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LGMGHANPOHD);
		}
		if (NAJKCCCHLJN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OOBMAFNFHCM);
		}
		num += AFMBMPONJAA.CalculateSize(NPEHNLEKIHK);
		num += OKPDGAFFNMG.CalculateSize(BJPMKKMLMDN);
		if (KBLJCFIMKPJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KOPEFMIMJMK);
		}
		num += DBAALGBEJAG.CalculateSize(CFDFAEBIAEB);
		num += CMKKHMBHOLN.CalculateSize(EMBIBGHFNFM);
		num += DAPPGFAPJKM.CalculateSize(GODEHAOINFM);
		if (KLKHBPLJENG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLKHBPLJENG);
		}
		num += NEELECPOJGD.CalculateSize(CNHKOIFJAMH);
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
		CJIANMPGLNO.WriteTo(ref PIDKCNDGKEF, NPABFELEANE);
		if (BILDLHBIMOP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LGMGHANPOHD);
		}
		if (NAJKCCCHLJN != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OOBMAFNFHCM);
		}
		AFMBMPONJAA.WriteTo(ref PIDKCNDGKEF, NPEHNLEKIHK);
		OKPDGAFFNMG.WriteTo(ref PIDKCNDGKEF, BJPMKKMLMDN);
		DBAALGBEJAG.WriteTo(ref PIDKCNDGKEF, CFDFAEBIAEB);
		CMKKHMBHOLN.WriteTo(ref PIDKCNDGKEF, EMBIBGHFNFM);
		if (KBLJCFIMKPJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(KOPEFMIMJMK);
		}
		DAPPGFAPJKM.WriteTo(ref PIDKCNDGKEF, GODEHAOINFM);
		if (KLKHBPLJENG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(KLKHBPLJENG);
		}
		NEELECPOJGD.WriteTo(ref PIDKCNDGKEF, CNHKOIFJAMH);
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
			case 26u:
				if (NAJKCCCHLJN == null)
				{
					OOBMAFNFHCM = new OEFBGCEJLCC();
				}
				NJLELAOLJLP.ReadMessage(OOBMAFNFHCM);
				break;
			case 34u:
				AFMBMPONJAA.AddEntriesFrom(ref NJLELAOLJLP, NPEHNLEKIHK);
				break;
			case 42u:
				OKPDGAFFNMG.AddEntriesFrom(ref NJLELAOLJLP, BJPMKKMLMDN);
				break;
			case 50u:
				DBAALGBEJAG.AddEntriesFrom(ref NJLELAOLJLP, CFDFAEBIAEB);
				break;
			case 58u:
				CMKKHMBHOLN.AddEntriesFrom(ref NJLELAOLJLP, EMBIBGHFNFM);
				break;
			case 82u:
				if (KBLJCFIMKPJ == null)
				{
					KOPEFMIMJMK = new NFKHOCMCHMN();
				}
				NJLELAOLJLP.ReadMessage(KOPEFMIMJMK);
				break;
			case 90u:
				DAPPGFAPJKM.AddEntriesFrom(ref NJLELAOLJLP, GODEHAOINFM);
				break;
			case 96u:
				KLKHBPLJENG = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				NEELECPOJGD.AddEntriesFrom(ref NJLELAOLJLP, CNHKOIFJAMH);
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
	public LKFGKCPOGMC(LKFGKCPOGMC FAGMGGJEEDO)
		: this()
	{
		CJIANMPGLNO = FAGMGGJEEDO.CJIANMPGLNO.Clone();
		BILDLHBIMOP = ((FAGMGGJEEDO.BILDLHBIMOP != null) ? FAGMGGJEEDO.BILDLHBIMOP.Clone() : null);
		NAJKCCCHLJN = ((FAGMGGJEEDO.NAJKCCCHLJN != null) ? FAGMGGJEEDO.NAJKCCCHLJN.Clone() : null);
		AFMBMPONJAA = FAGMGGJEEDO.AFMBMPONJAA.Clone();
		OKPDGAFFNMG = FAGMGGJEEDO.OKPDGAFFNMG.Clone();
		KBLJCFIMKPJ = ((FAGMGGJEEDO.KBLJCFIMKPJ != null) ? FAGMGGJEEDO.KBLJCFIMKPJ.Clone() : null);
		DBAALGBEJAG = FAGMGGJEEDO.DBAALGBEJAG.Clone();
		CMKKHMBHOLN = FAGMGGJEEDO.CMKKHMBHOLN.Clone();
		DAPPGFAPJKM = FAGMGGJEEDO.DAPPGFAPJKM.Clone();
		JOLAFAKAHNO = FAGMGGJEEDO.JOLAFAKAHNO;
		NEELECPOJGD = FAGMGGJEEDO.NEELECPOJGD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 10501u;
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
		if (NAJKCCCHLJN != null)
		{
			num ^= OOBMAFNFHCM.GetHashCode();
		}
		num ^= PFKHHCLLGDN.GetHashCode();
		num ^= GPEFCCCFACL.GetHashCode();
		if (KBLJCFIMKPJ != null)
		{
			num ^= KOPEFMIMJMK.GetHashCode();
		}
		num ^= OILALMFPLOI.GetHashCode();
		num ^= CPJHOOBMBAA.GetHashCode();
		num ^= EACJMOIPEIH.GetHashCode();
		if (KLKHBPLJENG != 0)
		{
			num ^= KLKHBPLJENG.GetHashCode();
		}
		num ^= LCGGILNCANG.GetHashCode();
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
}
