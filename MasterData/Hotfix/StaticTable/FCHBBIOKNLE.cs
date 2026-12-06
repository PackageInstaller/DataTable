using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FCHBBIOKNLE : FNJFJGIKAEC, IMessage<FCHBBIOKNLE>, IMessage, IEquatable<FCHBBIOKNLE>, IDeepCloneable<FCHBBIOKNLE>
{
	private static readonly MessageParser<FCHBBIOKNLE> MMNJJHHIGGP = new MessageParser<FCHBBIOKNLE>(() => new FCHBBIOKNLE());

	public const int OFKJFHPCGIK = 1;

	private uint FLNBBFMKILD;

	public const int KEPIOODAHCG = 2;

	private uint JHEPIDBNELK;

	public const int LFBBAHBINFI = 3;

	private JPKBLHJDOAI HLHJFFKOJAC;

	public const int GGJPECHFGAG = 4;

	private JPKBLHJDOAI HDIILBFGJLC;

	public const int AOJPPNNEKHD = 5;

	private JPKBLHJDOAI HKKOLCJPCPP;

	public const int KDIINJOCAJH = 6;

	private string MMACPFHBFKE = "";

	public const int ALLFMMKEGPC = 7;

	private uint OLGJPOIBPMM;

	public const int BCCGLCPFOOH = 8;

	private uint MBKFGBKAMCE;

	public const int AMBKOCDCLHC = 9;

	private uint IHHPGDCNFIH;

	public const int OBEMJLFJCAJ = 10;

	private static readonly MapField<uint, uint>.Codec LFLNKJKAFEI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 82u);

	private readonly MapField<uint, uint> GKIDONOMMGM = new MapField<uint, uint>();

	public const int JBNHEGEGKGP = 11;

	private uint DGKHAIJBDPH;

	public const int EJCPDOLMBIB = 12;

	private static readonly FieldCodec<uint> JBAFNJIPAJE = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> KJFADFCEKID = new RepeatedField<uint>();

	public const int EPHOPKLFJLD = 13;

	private static readonly FieldCodec<uint> IKEAMLEIIJM = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> DCJKNLMDLMK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FCHBBIOKNLE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPartySectionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HLONONMPEDJ
	{
		get
		{
			return FLNBBFMKILD;
		}
		set
		{
			FLNBBFMKILD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KFONHAGKEMM
	{
		get
		{
			return JHEPIDBNELK;
		}
		set
		{
			JHEPIDBNELK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CGHGCAFNHGM
	{
		get
		{
			return HLHJFFKOJAC;
		}
		set
		{
			HLHJFFKOJAC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FONDJIHJDND
	{
		get
		{
			return HDIILBFGJLC;
		}
		set
		{
			HDIILBFGJLC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MIMEPJHPIID
	{
		get
		{
			return HKKOLCJPCPP;
		}
		set
		{
			HKKOLCJPCPP = value;
		}
	}

	[DebuggerNonUserCode]
	public string BAKPCECGKGK
	{
		get
		{
			return MMACPFHBFKE;
		}
		set
		{
			MMACPFHBFKE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint INGKKACELNO
	{
		get
		{
			return OLGJPOIBPMM;
		}
		set
		{
			OLGJPOIBPMM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBNBLLBHFNP
	{
		get
		{
			return MBKFGBKAMCE;
		}
		set
		{
			MBKFGBKAMCE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BBANDAPNOLB
	{
		get
		{
			return IHHPGDCNFIH;
		}
		set
		{
			IHHPGDCNFIH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> JIFOIDDMAPH => GKIDONOMMGM;

	[DebuggerNonUserCode]
	public uint KEGLGAPEGLD
	{
		get
		{
			return DGKHAIJBDPH;
		}
		set
		{
			DGKHAIJBDPH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KLPAEJDJBII => KJFADFCEKID;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FDENHCLGBME => DCJKNLMDLMK;

	public uint AGELEMNMBKM => HLONONMPEDJ;

	public uint HBAMABIFEIL => KFONHAGKEMM;

	public JPKBLHJDOAI LBACEJLBDNO => CGHGCAFNHGM;

	public JPKBLHJDOAI IAIJNOLCJLE => FONDJIHJDND;

	public JPKBLHJDOAI BCMOKBGFIMO => MIMEPJHPIID;

	public string KLJOPNGEKIC => BAKPCECGKGK;

	public uint PJGLDKEOBNI => INGKKACELNO;

	public uint EHGJCKPLDLJ => CBNBLLBHFNP;

	public uint BPNFFFEEKIF => BBANDAPNOLB;

	public MapField<uint, uint> JLDPALMGCBE => JIFOIDDMAPH;

	public uint BDNMOJECJNO => KEGLGAPEGLD;

	public RepeatedField<uint> JNBLNFNJDMC => KLPAEJDJBII;

	public RepeatedField<uint> CJMLIGNKCII => FDENHCLGBME;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HLONONMPEDJ != 0)
		{
			num ^= HLONONMPEDJ.GetHashCode();
		}
		if (KFONHAGKEMM != 0)
		{
			num ^= KFONHAGKEMM.GetHashCode();
		}
		if (HLHJFFKOJAC != null)
		{
			num ^= CGHGCAFNHGM.GetHashCode();
		}
		if (HDIILBFGJLC != null)
		{
			num ^= FONDJIHJDND.GetHashCode();
		}
		if (HKKOLCJPCPP != null)
		{
			num ^= MIMEPJHPIID.GetHashCode();
		}
		if (BAKPCECGKGK.Length != 0)
		{
			num ^= BAKPCECGKGK.GetHashCode();
		}
		if (INGKKACELNO != 0)
		{
			num ^= INGKKACELNO.GetHashCode();
		}
		if (CBNBLLBHFNP != 0)
		{
			num ^= CBNBLLBHFNP.GetHashCode();
		}
		if (BBANDAPNOLB != 0)
		{
			num ^= BBANDAPNOLB.GetHashCode();
		}
		num ^= JIFOIDDMAPH.GetHashCode();
		if (KEGLGAPEGLD != 0)
		{
			num ^= KEGLGAPEGLD.GetHashCode();
		}
		num ^= KJFADFCEKID.GetHashCode();
		return num ^ DCJKNLMDLMK.GetHashCode();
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
				HLONONMPEDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KFONHAGKEMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (HLHJFFKOJAC == null)
				{
					HLHJFFKOJAC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HLHJFFKOJAC);
				break;
			case 34u:
				if (HDIILBFGJLC == null)
				{
					HDIILBFGJLC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HDIILBFGJLC);
				break;
			case 42u:
				if (HKKOLCJPCPP == null)
				{
					HKKOLCJPCPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HKKOLCJPCPP);
				break;
			case 50u:
				BAKPCECGKGK = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				INGKKACELNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CBNBLLBHFNP = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				BBANDAPNOLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				GKIDONOMMGM.AddEntriesFrom(NJLELAOLJLP, LFLNKJKAFEI);
				break;
			case 88u:
				KEGLGAPEGLD = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
			case 98u:
				KJFADFCEKID.AddEntriesFrom(NJLELAOLJLP, JBAFNJIPAJE);
				break;
			case 104u:
			case 106u:
				DCJKNLMDLMK.AddEntriesFrom(NJLELAOLJLP, IKEAMLEIIJM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FCHBBIOKNLE);
	}

	[DebuggerNonUserCode]
	public bool Equals(FCHBBIOKNLE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HLONONMPEDJ != FAGMGGJEEDO.HLONONMPEDJ)
		{
			return false;
		}
		if (KFONHAGKEMM != FAGMGGJEEDO.KFONHAGKEMM)
		{
			return false;
		}
		if (!object.Equals(CGHGCAFNHGM, FAGMGGJEEDO.CGHGCAFNHGM))
		{
			return false;
		}
		if (!object.Equals(FONDJIHJDND, FAGMGGJEEDO.FONDJIHJDND))
		{
			return false;
		}
		if (!object.Equals(MIMEPJHPIID, FAGMGGJEEDO.MIMEPJHPIID))
		{
			return false;
		}
		if (BAKPCECGKGK != FAGMGGJEEDO.BAKPCECGKGK)
		{
			return false;
		}
		if (INGKKACELNO != FAGMGGJEEDO.INGKKACELNO)
		{
			return false;
		}
		if (CBNBLLBHFNP != FAGMGGJEEDO.CBNBLLBHFNP)
		{
			return false;
		}
		if (BBANDAPNOLB != FAGMGGJEEDO.BBANDAPNOLB)
		{
			return false;
		}
		if (!JIFOIDDMAPH.Equals(FAGMGGJEEDO.JIFOIDDMAPH))
		{
			return false;
		}
		if (KEGLGAPEGLD != FAGMGGJEEDO.KEGLGAPEGLD)
		{
			return false;
		}
		if (!KJFADFCEKID.Equals(FAGMGGJEEDO.KJFADFCEKID))
		{
			return false;
		}
		if (!DCJKNLMDLMK.Equals(FAGMGGJEEDO.DCJKNLMDLMK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FCHBBIOKNLE Clone()
	{
		return new FCHBBIOKNLE(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HLONONMPEDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLONONMPEDJ);
		}
		if (KFONHAGKEMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KFONHAGKEMM);
		}
		if (HLHJFFKOJAC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CGHGCAFNHGM);
		}
		if (HDIILBFGJLC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FONDJIHJDND);
		}
		if (HKKOLCJPCPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MIMEPJHPIID);
		}
		if (BAKPCECGKGK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BAKPCECGKGK);
		}
		if (INGKKACELNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(INGKKACELNO);
		}
		if (CBNBLLBHFNP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBNBLLBHFNP);
		}
		if (BBANDAPNOLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBANDAPNOLB);
		}
		num += GKIDONOMMGM.CalculateSize(LFLNKJKAFEI);
		if (KEGLGAPEGLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEGLGAPEGLD);
		}
		num += KJFADFCEKID.CalculateSize(JBAFNJIPAJE);
		return num + DCJKNLMDLMK.CalculateSize(IKEAMLEIIJM);
	}

	[DebuggerNonUserCode]
	public FCHBBIOKNLE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FCHBBIOKNLE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HLONONMPEDJ != 0)
		{
			HLONONMPEDJ = FAGMGGJEEDO.HLONONMPEDJ;
		}
		if (FAGMGGJEEDO.KFONHAGKEMM != 0)
		{
			KFONHAGKEMM = FAGMGGJEEDO.KFONHAGKEMM;
		}
		if (FAGMGGJEEDO.HLHJFFKOJAC != null)
		{
			if (HLHJFFKOJAC == null)
			{
				HLHJFFKOJAC = new JPKBLHJDOAI();
			}
			CGHGCAFNHGM.MergeFrom(FAGMGGJEEDO.CGHGCAFNHGM);
		}
		if (FAGMGGJEEDO.HDIILBFGJLC != null)
		{
			if (HDIILBFGJLC == null)
			{
				HDIILBFGJLC = new JPKBLHJDOAI();
			}
			FONDJIHJDND.MergeFrom(FAGMGGJEEDO.FONDJIHJDND);
		}
		if (FAGMGGJEEDO.HKKOLCJPCPP != null)
		{
			if (HKKOLCJPCPP == null)
			{
				HKKOLCJPCPP = new JPKBLHJDOAI();
			}
			MIMEPJHPIID.MergeFrom(FAGMGGJEEDO.MIMEPJHPIID);
		}
		if (FAGMGGJEEDO.BAKPCECGKGK.Length != 0)
		{
			BAKPCECGKGK = FAGMGGJEEDO.BAKPCECGKGK;
		}
		if (FAGMGGJEEDO.INGKKACELNO != 0)
		{
			INGKKACELNO = FAGMGGJEEDO.INGKKACELNO;
		}
		if (FAGMGGJEEDO.CBNBLLBHFNP != 0)
		{
			CBNBLLBHFNP = FAGMGGJEEDO.CBNBLLBHFNP;
		}
		if (FAGMGGJEEDO.BBANDAPNOLB != 0)
		{
			BBANDAPNOLB = FAGMGGJEEDO.BBANDAPNOLB;
		}
		GKIDONOMMGM.Add(FAGMGGJEEDO.GKIDONOMMGM);
		if (FAGMGGJEEDO.KEGLGAPEGLD != 0)
		{
			KEGLGAPEGLD = FAGMGGJEEDO.KEGLGAPEGLD;
		}
		KJFADFCEKID.Add(FAGMGGJEEDO.KJFADFCEKID);
		DCJKNLMDLMK.Add(FAGMGGJEEDO.DCJKNLMDLMK);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HLONONMPEDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HLONONMPEDJ);
		}
		if (KFONHAGKEMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KFONHAGKEMM);
		}
		if (HLHJFFKOJAC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CGHGCAFNHGM);
		}
		if (HDIILBFGJLC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(FONDJIHJDND);
		}
		if (HKKOLCJPCPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MIMEPJHPIID);
		}
		if (BAKPCECGKGK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(BAKPCECGKGK);
		}
		if (INGKKACELNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(INGKKACELNO);
		}
		if (CBNBLLBHFNP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CBNBLLBHFNP);
		}
		if (BBANDAPNOLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(BBANDAPNOLB);
		}
		GKIDONOMMGM.WriteTo(PIDKCNDGKEF, LFLNKJKAFEI);
		if (KEGLGAPEGLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(KEGLGAPEGLD);
		}
		KJFADFCEKID.WriteTo(PIDKCNDGKEF, JBAFNJIPAJE);
		DCJKNLMDLMK.WriteTo(PIDKCNDGKEF, IKEAMLEIIJM);
	}

	[DebuggerNonUserCode]
	public FCHBBIOKNLE(FCHBBIOKNLE FAGMGGJEEDO)
		: this()
	{
		FLNBBFMKILD = FAGMGGJEEDO.FLNBBFMKILD;
		JHEPIDBNELK = FAGMGGJEEDO.JHEPIDBNELK;
		CGHGCAFNHGM = ((FAGMGGJEEDO.HLHJFFKOJAC != null) ? FAGMGGJEEDO.CGHGCAFNHGM.Clone() : null);
		FONDJIHJDND = ((FAGMGGJEEDO.HDIILBFGJLC != null) ? FAGMGGJEEDO.FONDJIHJDND.Clone() : null);
		MIMEPJHPIID = ((FAGMGGJEEDO.HKKOLCJPCPP != null) ? FAGMGGJEEDO.MIMEPJHPIID.Clone() : null);
		MMACPFHBFKE = FAGMGGJEEDO.MMACPFHBFKE;
		OLGJPOIBPMM = FAGMGGJEEDO.OLGJPOIBPMM;
		MBKFGBKAMCE = FAGMGGJEEDO.MBKFGBKAMCE;
		IHHPGDCNFIH = FAGMGGJEEDO.IHHPGDCNFIH;
		GKIDONOMMGM = FAGMGGJEEDO.GKIDONOMMGM.Clone();
		DGKHAIJBDPH = FAGMGGJEEDO.DGKHAIJBDPH;
		KJFADFCEKID = FAGMGGJEEDO.KJFADFCEKID.Clone();
		DCJKNLMDLMK = FAGMGGJEEDO.DCJKNLMDLMK.Clone();
	}

	public override long GetID()
	{
		return HLONONMPEDJ;
	}
}
