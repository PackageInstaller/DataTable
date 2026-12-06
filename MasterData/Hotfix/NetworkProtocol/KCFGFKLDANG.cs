using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KCFGFKLDANG : IMessage<KCFGFKLDANG>, IMessage, IEquatable<KCFGFKLDANG>, IDeepCloneable<KCFGFKLDANG>, IBufferMessage
{
	private static readonly MessageParser<KCFGFKLDANG> MMNJJHHIGGP = new MessageParser<KCFGFKLDANG>(() => new KCFGFKLDANG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GFEFIMOAFCA = 1;

	private static readonly FieldCodec<ALEPDIOCFKG> MMNIFMBPIFK = FieldCodec.ForMessage(10u, ALEPDIOCFKG.IDHIIDONIOL);

	private readonly RepeatedField<ALEPDIOCFKG> IIOGILBHCJB = new RepeatedField<ALEPDIOCFKG>();

	public const int PLCBPHDMKBO = 2;

	private static readonly FieldCodec<BKNEBEBFAHF> AKFBPKBFIHK = FieldCodec.ForMessage(18u, BKNEBEBFAHF.IDHIIDONIOL);

	private readonly RepeatedField<BKNEBEBFAHF> NDBPJBIJCEF = new RepeatedField<BKNEBEBFAHF>();

	public const int MDCFHBOKGLL = 3;

	private static readonly FieldCodec<HJBCGDAGHNB> LEECKAFCACH = FieldCodec.ForMessage(26u, HJBCGDAGHNB.IDHIIDONIOL);

	private readonly RepeatedField<HJBCGDAGHNB> JCIEBMGCKKG = new RepeatedField<HJBCGDAGHNB>();

	public const int HCJGJNKOAKO = 4;

	private static readonly FieldCodec<DNNLBLCPKNM> BPBPNDEJNDE = FieldCodec.ForMessage(34u, DNNLBLCPKNM.IDHIIDONIOL);

	private readonly RepeatedField<DNNLBLCPKNM> IFOKHPMMLCJ = new RepeatedField<DNNLBLCPKNM>();

	public const int GGHCOAFCBBG = 5;

	private static readonly FieldCodec<EEFHMLADKFK> FMNIHIANIIM = FieldCodec.ForMessage(42u, EEFHMLADKFK.IDHIIDONIOL);

	private readonly RepeatedField<EEFHMLADKFK> ABBEDOAGNKK = new RepeatedField<EEFHMLADKFK>();

	public const int LOFNLFLFPKB = 6;

	private static readonly FieldCodec<LEDNDKLNCPA> KPJIAPNGKKJ = FieldCodec.ForMessage(50u, LEDNDKLNCPA.IDHIIDONIOL);

	private readonly RepeatedField<LEDNDKLNCPA> JCADPPLJOGH = new RepeatedField<LEDNDKLNCPA>();

	public const int GFECEEPBHOD = 7;

	private static readonly FieldCodec<DMMGEODLLON> ECOANBNPKPK = FieldCodec.ForMessage(58u, DMMGEODLLON.IDHIIDONIOL);

	private readonly RepeatedField<DMMGEODLLON> ENPBBMLHAMC = new RepeatedField<DMMGEODLLON>();

	public const int JCCFICLPCID = 8;

	private bool ELJOGKFPNBL;

	public const int HLAMLBNJANF = 9;

	private static readonly FieldCodec<uint> ANOMJGHHKKC = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> NNHIJMNFOJK = new RepeatedField<uint>();

	public const int OCMBDNLAHKA = 10;

	private static readonly FieldCodec<PKJECEPEIKC> GHMDADJJEEP = FieldCodec.ForMessage(82u, PKJECEPEIKC.IDHIIDONIOL);

	private readonly RepeatedField<PKJECEPEIKC> HMEKMAKCBOG = new RepeatedField<PKJECEPEIKC>();

	public const int OKGGEMHNBBB = 11;

	private static readonly FieldCodec<uint> OGPNBKABMCN = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> KCPNCKNAELD = new RepeatedField<uint>();

	public const int DPOLDDMIMOD = 12;

	private static readonly MapField<uint, PCEKCLJBHDM>.Codec IMDPBHBNEMC = new MapField<uint, PCEKCLJBHDM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PCEKCLJBHDM.IDHIIDONIOL), 98u);

	private readonly MapField<uint, PCEKCLJBHDM> LMMNIOKIEEG = new MapField<uint, PCEKCLJBHDM>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KCFGFKLDANG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ALEPDIOCFKG> AFAIMIINNAE => IIOGILBHCJB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<BKNEBEBFAHF> GIKJOGBIHOC => NDBPJBIJCEF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<HJBCGDAGHNB> KDBMDEKPCEF => JCIEBMGCKKG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<DNNLBLCPKNM> ALCANHHMILH => IFOKHPMMLCJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EEFHMLADKFK> JMEPELCAFGL => ABBEDOAGNKK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<LEDNDKLNCPA> FDBOMKNKBBL => JCADPPLJOGH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<DMMGEODLLON> LGIJGJHKALF => ENPBBMLHAMC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool GFPJPBIDHMH
	{
		get
		{
			return ELJOGKFPNBL;
		}
		set
		{
			ELJOGKFPNBL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> ILEMBCNCPNE => NNHIJMNFOJK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<PKJECEPEIKC> JIHHOFBPGPC => HMEKMAKCBOG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> ENJJHGOCPOL => KCPNCKNAELD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, PCEKCLJBHDM> LEABFFPELGB => LMMNIOKIEEG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KCFGFKLDANG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IIOGILBHCJB.Equals(FAGMGGJEEDO.IIOGILBHCJB))
		{
			return false;
		}
		if (!NDBPJBIJCEF.Equals(FAGMGGJEEDO.NDBPJBIJCEF))
		{
			return false;
		}
		if (!JCIEBMGCKKG.Equals(FAGMGGJEEDO.JCIEBMGCKKG))
		{
			return false;
		}
		if (!IFOKHPMMLCJ.Equals(FAGMGGJEEDO.IFOKHPMMLCJ))
		{
			return false;
		}
		if (!ABBEDOAGNKK.Equals(FAGMGGJEEDO.ABBEDOAGNKK))
		{
			return false;
		}
		if (!JCADPPLJOGH.Equals(FAGMGGJEEDO.JCADPPLJOGH))
		{
			return false;
		}
		if (!ENPBBMLHAMC.Equals(FAGMGGJEEDO.ENPBBMLHAMC))
		{
			return false;
		}
		if (GFPJPBIDHMH != FAGMGGJEEDO.GFPJPBIDHMH)
		{
			return false;
		}
		if (!NNHIJMNFOJK.Equals(FAGMGGJEEDO.NNHIJMNFOJK))
		{
			return false;
		}
		if (!HMEKMAKCBOG.Equals(FAGMGGJEEDO.HMEKMAKCBOG))
		{
			return false;
		}
		if (!KCPNCKNAELD.Equals(FAGMGGJEEDO.KCPNCKNAELD))
		{
			return false;
		}
		if (!LEABFFPELGB.Equals(FAGMGGJEEDO.LEABFFPELGB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KCFGFKLDANG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IIOGILBHCJB.GetHashCode();
		num ^= NDBPJBIJCEF.GetHashCode();
		num ^= JCIEBMGCKKG.GetHashCode();
		num ^= IFOKHPMMLCJ.GetHashCode();
		num ^= ABBEDOAGNKK.GetHashCode();
		num ^= JCADPPLJOGH.GetHashCode();
		num ^= ENPBBMLHAMC.GetHashCode();
		if (GFPJPBIDHMH)
		{
			num ^= GFPJPBIDHMH.GetHashCode();
		}
		num ^= NNHIJMNFOJK.GetHashCode();
		num ^= HMEKMAKCBOG.GetHashCode();
		num ^= KCPNCKNAELD.GetHashCode();
		num ^= LEABFFPELGB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public KCFGFKLDANG Clone()
	{
		return new KCFGFKLDANG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KCFGFKLDANG(KCFGFKLDANG FAGMGGJEEDO)
		: this()
	{
		IIOGILBHCJB = FAGMGGJEEDO.IIOGILBHCJB.Clone();
		NDBPJBIJCEF = FAGMGGJEEDO.NDBPJBIJCEF.Clone();
		JCIEBMGCKKG = FAGMGGJEEDO.JCIEBMGCKKG.Clone();
		IFOKHPMMLCJ = FAGMGGJEEDO.IFOKHPMMLCJ.Clone();
		ABBEDOAGNKK = FAGMGGJEEDO.ABBEDOAGNKK.Clone();
		JCADPPLJOGH = FAGMGGJEEDO.JCADPPLJOGH.Clone();
		ENPBBMLHAMC = FAGMGGJEEDO.ENPBBMLHAMC.Clone();
		ELJOGKFPNBL = FAGMGGJEEDO.ELJOGKFPNBL;
		NNHIJMNFOJK = FAGMGGJEEDO.NNHIJMNFOJK.Clone();
		HMEKMAKCBOG = FAGMGGJEEDO.HMEKMAKCBOG.Clone();
		KCPNCKNAELD = FAGMGGJEEDO.KCPNCKNAELD.Clone();
		LMMNIOKIEEG = FAGMGGJEEDO.LMMNIOKIEEG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += IIOGILBHCJB.CalculateSize(MMNIFMBPIFK);
		num += NDBPJBIJCEF.CalculateSize(AKFBPKBFIHK);
		num += JCIEBMGCKKG.CalculateSize(LEECKAFCACH);
		num += IFOKHPMMLCJ.CalculateSize(BPBPNDEJNDE);
		num += ABBEDOAGNKK.CalculateSize(FMNIHIANIIM);
		num += JCADPPLJOGH.CalculateSize(KPJIAPNGKKJ);
		num += ENPBBMLHAMC.CalculateSize(ECOANBNPKPK);
		if (GFPJPBIDHMH)
		{
			num += 2;
		}
		num += NNHIJMNFOJK.CalculateSize(ANOMJGHHKKC);
		num += HMEKMAKCBOG.CalculateSize(GHMDADJJEEP);
		num += KCPNCKNAELD.CalculateSize(OGPNBKABMCN);
		num += LMMNIOKIEEG.CalculateSize(IMDPBHBNEMC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KCFGFKLDANG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IIOGILBHCJB.Add(FAGMGGJEEDO.IIOGILBHCJB);
			NDBPJBIJCEF.Add(FAGMGGJEEDO.NDBPJBIJCEF);
			JCIEBMGCKKG.Add(FAGMGGJEEDO.JCIEBMGCKKG);
			IFOKHPMMLCJ.Add(FAGMGGJEEDO.IFOKHPMMLCJ);
			ABBEDOAGNKK.Add(FAGMGGJEEDO.ABBEDOAGNKK);
			JCADPPLJOGH.Add(FAGMGGJEEDO.JCADPPLJOGH);
			ENPBBMLHAMC.Add(FAGMGGJEEDO.ENPBBMLHAMC);
			if (FAGMGGJEEDO.GFPJPBIDHMH)
			{
				GFPJPBIDHMH = FAGMGGJEEDO.GFPJPBIDHMH;
			}
			NNHIJMNFOJK.Add(FAGMGGJEEDO.NNHIJMNFOJK);
			HMEKMAKCBOG.Add(FAGMGGJEEDO.HMEKMAKCBOG);
			KCPNCKNAELD.Add(FAGMGGJEEDO.KCPNCKNAELD);
			LMMNIOKIEEG.Add(FAGMGGJEEDO.LMMNIOKIEEG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				IIOGILBHCJB.AddEntriesFrom(ref NJLELAOLJLP, MMNIFMBPIFK);
				break;
			case 18u:
				NDBPJBIJCEF.AddEntriesFrom(ref NJLELAOLJLP, AKFBPKBFIHK);
				break;
			case 26u:
				JCIEBMGCKKG.AddEntriesFrom(ref NJLELAOLJLP, LEECKAFCACH);
				break;
			case 34u:
				IFOKHPMMLCJ.AddEntriesFrom(ref NJLELAOLJLP, BPBPNDEJNDE);
				break;
			case 42u:
				ABBEDOAGNKK.AddEntriesFrom(ref NJLELAOLJLP, FMNIHIANIIM);
				break;
			case 50u:
				JCADPPLJOGH.AddEntriesFrom(ref NJLELAOLJLP, KPJIAPNGKKJ);
				break;
			case 58u:
				ENPBBMLHAMC.AddEntriesFrom(ref NJLELAOLJLP, ECOANBNPKPK);
				break;
			case 64u:
				GFPJPBIDHMH = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
			case 74u:
				NNHIJMNFOJK.AddEntriesFrom(ref NJLELAOLJLP, ANOMJGHHKKC);
				break;
			case 82u:
				HMEKMAKCBOG.AddEntriesFrom(ref NJLELAOLJLP, GHMDADJJEEP);
				break;
			case 88u:
			case 90u:
				KCPNCKNAELD.AddEntriesFrom(ref NJLELAOLJLP, OGPNBKABMCN);
				break;
			case 98u:
				LMMNIOKIEEG.AddEntriesFrom(ref NJLELAOLJLP, IMDPBHBNEMC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IIOGILBHCJB.WriteTo(ref PIDKCNDGKEF, MMNIFMBPIFK);
		NDBPJBIJCEF.WriteTo(ref PIDKCNDGKEF, AKFBPKBFIHK);
		JCIEBMGCKKG.WriteTo(ref PIDKCNDGKEF, LEECKAFCACH);
		IFOKHPMMLCJ.WriteTo(ref PIDKCNDGKEF, BPBPNDEJNDE);
		ABBEDOAGNKK.WriteTo(ref PIDKCNDGKEF, FMNIHIANIIM);
		JCADPPLJOGH.WriteTo(ref PIDKCNDGKEF, KPJIAPNGKKJ);
		ENPBBMLHAMC.WriteTo(ref PIDKCNDGKEF, ECOANBNPKPK);
		if (GFPJPBIDHMH)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(GFPJPBIDHMH);
		}
		NNHIJMNFOJK.WriteTo(ref PIDKCNDGKEF, ANOMJGHHKKC);
		HMEKMAKCBOG.WriteTo(ref PIDKCNDGKEF, GHMDADJJEEP);
		KCPNCKNAELD.WriteTo(ref PIDKCNDGKEF, OGPNBKABMCN);
		LMMNIOKIEEG.WriteTo(ref PIDKCNDGKEF, IMDPBHBNEMC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KCFGFKLDANG);
	}
}
