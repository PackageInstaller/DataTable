using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GLAEOGBHDCN : FNJFJGIKAEC, IMessage<GLAEOGBHDCN>, IMessage, IEquatable<GLAEOGBHDCN>, IDeepCloneable<GLAEOGBHDCN>
{
	private static readonly MessageParser<GLAEOGBHDCN> MMNJJHHIGGP = new MessageParser<GLAEOGBHDCN>(() => new GLAEOGBHDCN());

	public const int OAGMJJIGLHF = 1;

	private uint EMPOALIKOMG;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int HIHAFCAMCIC = 3;

	private uint GBDKHFDDDME;

	public const int DLIDOPPJGDH = 4;

	private string HCBJODBMHIK = "";

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	public const int MJFJOFLIGKJ = 6;

	private uint JHPMKAKOMBM;

	public const int JHNFLJGMLJN = 7;

	private uint OCCELBOOKHD;

	public const int JLIACJOPKBM = 8;

	private uint LICNEIMPDFN;

	public const int BKCDBOFMIDJ = 9;

	private uint IEFPILIKGCE;

	public const int PIFOHCLBJGF = 10;

	private uint MHJJIDKKMGD;

	public const int AHHMKHEDDBB = 11;

	private JPKBLHJDOAI MKHJOKPMOGM;

	public const int ILODPIGIPJP = 12;

	private JPKBLHJDOAI APMJGIGHIMF;

	[DebuggerNonUserCode]
	public static MessageParser<GLAEOGBHDCN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2BuffReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PBLKHEAPIMK
	{
		get
		{
			return GBDKHFDDDME;
		}
		set
		{
			GBDKHFDDDME = value;
		}
	}

	[DebuggerNonUserCode]
	public string DDFILLABJKL
	{
		get
		{
			return HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OPODPLINMCK
	{
		get
		{
			return JHPMKAKOMBM;
		}
		set
		{
			JHPMKAKOMBM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HCCLIJBCNGP
	{
		get
		{
			return LICNEIMPDFN;
		}
		set
		{
			LICNEIMPDFN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MPGDGALNHOB
	{
		get
		{
			return IEFPILIKGCE;
		}
		set
		{
			IEFPILIKGCE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AOJLKMGGJCD
	{
		get
		{
			return MHJJIDKKMGD;
		}
		set
		{
			MHJJIDKKMGD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OCOOAOBGNGM
	{
		get
		{
			return MKHJOKPMOGM;
		}
		set
		{
			MKHJOKPMOGM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JKHLOJHBMDD
	{
		get
		{
			return APMJGIGHIMF;
		}
		set
		{
			APMJGIGHIMF = value;
		}
	}

	public uint MOELFJNGPDD => MCECGOJNAPA;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint FIMCJDOFIDL => PBLKHEAPIMK;

	public string BLBAOLKJKLI => DDFILLABJKL;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint DADDFKBKHGG => OPODPLINMCK;

	public uint MKLGCENPBKL => FHGFCABIMMN;

	public uint MIKCGNLKLGL => HCCLIJBCNGP;

	public uint MOOIAKONNFG => MPGDGALNHOB;

	public uint KKPPGNAGBME => AOJLKMGGJCD;

	public JPKBLHJDOAI NMINKOKIIGE => OCOOAOBGNGM;

	public JPKBLHJDOAI MFDGJNDEAPN => JKHLOJHBMDD;

	[DebuggerNonUserCode]
	public GLAEOGBHDCN Clone()
	{
		return new GLAEOGBHDCN(this);
	}

	public override long GetID()
	{
		return MCECGOJNAPA;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GLAEOGBHDCN);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (PBLKHEAPIMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PBLKHEAPIMK);
		}
		if (DDFILLABJKL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(DDFILLABJKL);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (OPODPLINMCK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OPODPLINMCK);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		if (HCCLIJBCNGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HCCLIJBCNGP);
		}
		if (MPGDGALNHOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MPGDGALNHOB);
		}
		if (AOJLKMGGJCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(AOJLKMGGJCD);
		}
		if (MKHJOKPMOGM != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(OCOOAOBGNGM);
		}
		if (APMJGIGHIMF != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(JKHLOJHBMDD);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (PBLKHEAPIMK != 0)
		{
			num ^= PBLKHEAPIMK.GetHashCode();
		}
		if (DDFILLABJKL.Length != 0)
		{
			num ^= DDFILLABJKL.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (OPODPLINMCK != 0)
		{
			num ^= OPODPLINMCK.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (HCCLIJBCNGP != 0)
		{
			num ^= HCCLIJBCNGP.GetHashCode();
		}
		if (MPGDGALNHOB != 0)
		{
			num ^= MPGDGALNHOB.GetHashCode();
		}
		if (AOJLKMGGJCD != 0)
		{
			num ^= AOJLKMGGJCD.GetHashCode();
		}
		if (MKHJOKPMOGM != null)
		{
			num ^= OCOOAOBGNGM.GetHashCode();
		}
		if (APMJGIGHIMF != null)
		{
			num ^= JKHLOJHBMDD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(GLAEOGBHDCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (PBLKHEAPIMK != FAGMGGJEEDO.PBLKHEAPIMK)
		{
			return false;
		}
		if (DDFILLABJKL != FAGMGGJEEDO.DDFILLABJKL)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (OPODPLINMCK != FAGMGGJEEDO.OPODPLINMCK)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (HCCLIJBCNGP != FAGMGGJEEDO.HCCLIJBCNGP)
		{
			return false;
		}
		if (MPGDGALNHOB != FAGMGGJEEDO.MPGDGALNHOB)
		{
			return false;
		}
		if (AOJLKMGGJCD != FAGMGGJEEDO.AOJLKMGGJCD)
		{
			return false;
		}
		if (!object.Equals(OCOOAOBGNGM, FAGMGGJEEDO.OCOOAOBGNGM))
		{
			return false;
		}
		if (!object.Equals(JKHLOJHBMDD, FAGMGGJEEDO.JKHLOJHBMDD))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (PBLKHEAPIMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PBLKHEAPIMK);
		}
		if (DDFILLABJKL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DDFILLABJKL);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (OPODPLINMCK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPODPLINMCK);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		if (HCCLIJBCNGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HCCLIJBCNGP);
		}
		if (MPGDGALNHOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MPGDGALNHOB);
		}
		if (AOJLKMGGJCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AOJLKMGGJCD);
		}
		if (MKHJOKPMOGM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OCOOAOBGNGM);
		}
		if (APMJGIGHIMF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JKHLOJHBMDD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PBLKHEAPIMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				DDFILLABJKL = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				OPODPLINMCK = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				HCCLIJBCNGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				MPGDGALNHOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				AOJLKMGGJCD = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				if (MKHJOKPMOGM == null)
				{
					MKHJOKPMOGM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MKHJOKPMOGM);
				break;
			case 98u:
				if (APMJGIGHIMF == null)
				{
					APMJGIGHIMF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(APMJGIGHIMF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GLAEOGBHDCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MCECGOJNAPA != 0)
		{
			MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.PBLKHEAPIMK != 0)
		{
			PBLKHEAPIMK = FAGMGGJEEDO.PBLKHEAPIMK;
		}
		if (FAGMGGJEEDO.DDFILLABJKL.Length != 0)
		{
			DDFILLABJKL = FAGMGGJEEDO.DDFILLABJKL;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.OPODPLINMCK != 0)
		{
			OPODPLINMCK = FAGMGGJEEDO.OPODPLINMCK;
		}
		if (FAGMGGJEEDO.FHGFCABIMMN != 0)
		{
			FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
		}
		if (FAGMGGJEEDO.HCCLIJBCNGP != 0)
		{
			HCCLIJBCNGP = FAGMGGJEEDO.HCCLIJBCNGP;
		}
		if (FAGMGGJEEDO.MPGDGALNHOB != 0)
		{
			MPGDGALNHOB = FAGMGGJEEDO.MPGDGALNHOB;
		}
		if (FAGMGGJEEDO.AOJLKMGGJCD != 0)
		{
			AOJLKMGGJCD = FAGMGGJEEDO.AOJLKMGGJCD;
		}
		if (FAGMGGJEEDO.MKHJOKPMOGM != null)
		{
			if (MKHJOKPMOGM == null)
			{
				MKHJOKPMOGM = new JPKBLHJDOAI();
			}
			OCOOAOBGNGM.MergeFrom(FAGMGGJEEDO.OCOOAOBGNGM);
		}
		if (FAGMGGJEEDO.APMJGIGHIMF != null)
		{
			if (APMJGIGHIMF == null)
			{
				APMJGIGHIMF = new JPKBLHJDOAI();
			}
			JKHLOJHBMDD.MergeFrom(FAGMGGJEEDO.JKHLOJHBMDD);
		}
	}

	[DebuggerNonUserCode]
	public GLAEOGBHDCN()
	{
	}

	[DebuggerNonUserCode]
	public GLAEOGBHDCN(GLAEOGBHDCN FAGMGGJEEDO)
		: this()
	{
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		GBDKHFDDDME = FAGMGGJEEDO.GBDKHFDDDME;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		JHPMKAKOMBM = FAGMGGJEEDO.JHPMKAKOMBM;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		LICNEIMPDFN = FAGMGGJEEDO.LICNEIMPDFN;
		IEFPILIKGCE = FAGMGGJEEDO.IEFPILIKGCE;
		MHJJIDKKMGD = FAGMGGJEEDO.MHJJIDKKMGD;
		OCOOAOBGNGM = ((FAGMGGJEEDO.MKHJOKPMOGM != null) ? FAGMGGJEEDO.OCOOAOBGNGM.Clone() : null);
		JKHLOJHBMDD = ((FAGMGGJEEDO.APMJGIGHIMF != null) ? FAGMGGJEEDO.JKHLOJHBMDD.Clone() : null);
	}
}
