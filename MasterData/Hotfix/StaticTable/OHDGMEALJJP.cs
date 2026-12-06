using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OHDGMEALJJP : FNJFJGIKAEC, IMessage<OHDGMEALJJP>, IMessage, IEquatable<OHDGMEALJJP>, IDeepCloneable<OHDGMEALJJP>
{
	private static readonly MessageParser<OHDGMEALJJP> MMNJJHHIGGP = new MessageParser<OHDGMEALJJP>(() => new OHDGMEALJJP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JNNJHENKAKJ = 2;

	private JPKBLHJDOAI MONPFHLLKBJ;

	public const int HFEKBALCLFO = 3;

	private string NCOLJMDEHFB = "";

	public const int DDDKLDINLMM = 4;

	private string DPGJNKNBPIH = "";

	public const int NHPLFKAOOEJ = 5;

	private string APJBMCKACAJ = "";

	public const int NLAKBECNFOM = 6;

	private string MAEAOECDNED = "";

	public const int FFLJGJEGHHH = 7;

	private string BMLOHDADIIO = "";

	public const int PDEONANLNIG = 8;

	private string MECBFBKAGNA = "";

	public const int OMNOAKPNEEE = 9;

	private string BLAEOLHDILN = "";

	public const int CHHBPAPJHPC = 10;

	private JPKBLHJDOAI GNNANBDJBKH;

	public const int NMLGFLMJDBA = 11;

	private JPKBLHJDOAI KEOIHEPBPDB;

	public const int NLEJEBMECPI = 12;

	private uint DGFDJNGDHAN;

	public const int ILDIDDLBAMA = 13;

	private int FPMAPEDJPCM;

	[DebuggerNonUserCode]
	public static MessageParser<OHDGMEALJJP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MerchantBaseReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MHFFICAIPMM
	{
		get
		{
			return MONPFHLLKBJ;
		}
		set
		{
			MONPFHLLKBJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string FCCOCFFGDHC
	{
		get
		{
			return NCOLJMDEHFB;
		}
		set
		{
			NCOLJMDEHFB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PLFEELGFBCN
	{
		get
		{
			return DPGJNKNBPIH;
		}
		set
		{
			DPGJNKNBPIH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KEPKDIBGBGO
	{
		get
		{
			return APJBMCKACAJ;
		}
		set
		{
			APJBMCKACAJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ADGOPHBIBKP
	{
		get
		{
			return MAEAOECDNED;
		}
		set
		{
			MAEAOECDNED = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LBCMJPBBNMO
	{
		get
		{
			return BMLOHDADIIO;
		}
		set
		{
			BMLOHDADIIO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AINFEGAHHLE
	{
		get
		{
			return MECBFBKAGNA;
		}
		set
		{
			MECBFBKAGNA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OBOAAAHJOKL
	{
		get
		{
			return BLAEOLHDILN;
		}
		set
		{
			BLAEOLHDILN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ECIEFBAGOLB
	{
		get
		{
			return GNNANBDJBKH;
		}
		set
		{
			GNNANBDJBKH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ILHCMPAKMAO
	{
		get
		{
			return KEOIHEPBPDB;
		}
		set
		{
			KEOIHEPBPDB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CEKACDFBBCH
	{
		get
		{
			return DGFDJNGDHAN;
		}
		set
		{
			DGFDJNGDHAN = value;
		}
	}

	[DebuggerNonUserCode]
	public int NOHEDIFDJGO
	{
		get
		{
			return FPMAPEDJPCM;
		}
		set
		{
			FPMAPEDJPCM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI FKJKNOAMEEP => MHFFICAIPMM;

	public string IJHCENMKJLA => FCCOCFFGDHC;

	public string BLEHPONKHCB => PLFEELGFBCN;

	public string AEFBKOCAKNB => KEPKDIBGBGO;

	public string HDCMBEOFPNM => ADGOPHBIBKP;

	public string IHHNGKMPGFF => LBCMJPBBNMO;

	public string EJLPLJDPHFK => AINFEGAHHLE;

	public string IJNCDLEJMGG => OBOAAAHJOKL;

	public JPKBLHJDOAI GLBKIFCANBC => ECIEFBAGOLB;

	public JPKBLHJDOAI MNEHPNNCKOD => ILHCMPAKMAO;

	public uint NKAFFGHCIPG => CEKACDFBBCH;

	public int FIEIIJMPKJK => NOHEDIFDJGO;

	[DebuggerNonUserCode]
	public void MergeFrom(OHDGMEALJJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MONPFHLLKBJ != null)
		{
			if (MONPFHLLKBJ == null)
			{
				MONPFHLLKBJ = new JPKBLHJDOAI();
			}
			MHFFICAIPMM.MergeFrom(FAGMGGJEEDO.MHFFICAIPMM);
		}
		if (FAGMGGJEEDO.FCCOCFFGDHC.Length != 0)
		{
			FCCOCFFGDHC = FAGMGGJEEDO.FCCOCFFGDHC;
		}
		if (FAGMGGJEEDO.PLFEELGFBCN.Length != 0)
		{
			PLFEELGFBCN = FAGMGGJEEDO.PLFEELGFBCN;
		}
		if (FAGMGGJEEDO.KEPKDIBGBGO.Length != 0)
		{
			KEPKDIBGBGO = FAGMGGJEEDO.KEPKDIBGBGO;
		}
		if (FAGMGGJEEDO.ADGOPHBIBKP.Length != 0)
		{
			ADGOPHBIBKP = FAGMGGJEEDO.ADGOPHBIBKP;
		}
		if (FAGMGGJEEDO.LBCMJPBBNMO.Length != 0)
		{
			LBCMJPBBNMO = FAGMGGJEEDO.LBCMJPBBNMO;
		}
		if (FAGMGGJEEDO.AINFEGAHHLE.Length != 0)
		{
			AINFEGAHHLE = FAGMGGJEEDO.AINFEGAHHLE;
		}
		if (FAGMGGJEEDO.OBOAAAHJOKL.Length != 0)
		{
			OBOAAAHJOKL = FAGMGGJEEDO.OBOAAAHJOKL;
		}
		if (FAGMGGJEEDO.GNNANBDJBKH != null)
		{
			if (GNNANBDJBKH == null)
			{
				GNNANBDJBKH = new JPKBLHJDOAI();
			}
			ECIEFBAGOLB.MergeFrom(FAGMGGJEEDO.ECIEFBAGOLB);
		}
		if (FAGMGGJEEDO.KEOIHEPBPDB != null)
		{
			if (KEOIHEPBPDB == null)
			{
				KEOIHEPBPDB = new JPKBLHJDOAI();
			}
			ILHCMPAKMAO.MergeFrom(FAGMGGJEEDO.ILHCMPAKMAO);
		}
		if (FAGMGGJEEDO.CEKACDFBBCH != 0)
		{
			CEKACDFBBCH = FAGMGGJEEDO.CEKACDFBBCH;
		}
		if (FAGMGGJEEDO.NOHEDIFDJGO != 0)
		{
			NOHEDIFDJGO = FAGMGGJEEDO.NOHEDIFDJGO;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHDGMEALJJP);
	}

	[DebuggerNonUserCode]
	public OHDGMEALJJP()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MONPFHLLKBJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MHFFICAIPMM);
		}
		if (FCCOCFFGDHC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(FCCOCFFGDHC);
		}
		if (PLFEELGFBCN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(PLFEELGFBCN);
		}
		if (KEPKDIBGBGO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(KEPKDIBGBGO);
		}
		if (ADGOPHBIBKP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(ADGOPHBIBKP);
		}
		if (LBCMJPBBNMO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(LBCMJPBBNMO);
		}
		if (AINFEGAHHLE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(AINFEGAHHLE);
		}
		if (OBOAAAHJOKL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(OBOAAAHJOKL);
		}
		if (GNNANBDJBKH != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(ECIEFBAGOLB);
		}
		if (KEOIHEPBPDB != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(ILHCMPAKMAO);
		}
		if (CEKACDFBBCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(CEKACDFBBCH);
		}
		if (NOHEDIFDJGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteInt32(NOHEDIFDJGO);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(OHDGMEALJJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!object.Equals(MHFFICAIPMM, FAGMGGJEEDO.MHFFICAIPMM))
		{
			return false;
		}
		if (FCCOCFFGDHC != FAGMGGJEEDO.FCCOCFFGDHC)
		{
			return false;
		}
		if (PLFEELGFBCN != FAGMGGJEEDO.PLFEELGFBCN)
		{
			return false;
		}
		if (KEPKDIBGBGO != FAGMGGJEEDO.KEPKDIBGBGO)
		{
			return false;
		}
		if (ADGOPHBIBKP != FAGMGGJEEDO.ADGOPHBIBKP)
		{
			return false;
		}
		if (LBCMJPBBNMO != FAGMGGJEEDO.LBCMJPBBNMO)
		{
			return false;
		}
		if (AINFEGAHHLE != FAGMGGJEEDO.AINFEGAHHLE)
		{
			return false;
		}
		if (OBOAAAHJOKL != FAGMGGJEEDO.OBOAAAHJOKL)
		{
			return false;
		}
		if (!object.Equals(ECIEFBAGOLB, FAGMGGJEEDO.ECIEFBAGOLB))
		{
			return false;
		}
		if (!object.Equals(ILHCMPAKMAO, FAGMGGJEEDO.ILHCMPAKMAO))
		{
			return false;
		}
		if (CEKACDFBBCH != FAGMGGJEEDO.CEKACDFBBCH)
		{
			return false;
		}
		if (NOHEDIFDJGO != FAGMGGJEEDO.NOHEDIFDJGO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MONPFHLLKBJ != null)
		{
			num ^= MHFFICAIPMM.GetHashCode();
		}
		if (FCCOCFFGDHC.Length != 0)
		{
			num ^= FCCOCFFGDHC.GetHashCode();
		}
		if (PLFEELGFBCN.Length != 0)
		{
			num ^= PLFEELGFBCN.GetHashCode();
		}
		if (KEPKDIBGBGO.Length != 0)
		{
			num ^= KEPKDIBGBGO.GetHashCode();
		}
		if (ADGOPHBIBKP.Length != 0)
		{
			num ^= ADGOPHBIBKP.GetHashCode();
		}
		if (LBCMJPBBNMO.Length != 0)
		{
			num ^= LBCMJPBBNMO.GetHashCode();
		}
		if (AINFEGAHHLE.Length != 0)
		{
			num ^= AINFEGAHHLE.GetHashCode();
		}
		if (OBOAAAHJOKL.Length != 0)
		{
			num ^= OBOAAAHJOKL.GetHashCode();
		}
		if (GNNANBDJBKH != null)
		{
			num ^= ECIEFBAGOLB.GetHashCode();
		}
		if (KEOIHEPBPDB != null)
		{
			num ^= ILHCMPAKMAO.GetHashCode();
		}
		if (CEKACDFBBCH != 0)
		{
			num ^= CEKACDFBBCH.GetHashCode();
		}
		if (NOHEDIFDJGO != 0)
		{
			num ^= NOHEDIFDJGO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MONPFHLLKBJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MHFFICAIPMM);
		}
		if (FCCOCFFGDHC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FCCOCFFGDHC);
		}
		if (PLFEELGFBCN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PLFEELGFBCN);
		}
		if (KEPKDIBGBGO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KEPKDIBGBGO);
		}
		if (ADGOPHBIBKP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ADGOPHBIBKP);
		}
		if (LBCMJPBBNMO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LBCMJPBBNMO);
		}
		if (AINFEGAHHLE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AINFEGAHHLE);
		}
		if (OBOAAAHJOKL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OBOAAAHJOKL);
		}
		if (GNNANBDJBKH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ECIEFBAGOLB);
		}
		if (KEOIHEPBPDB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ILHCMPAKMAO);
		}
		if (CEKACDFBBCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CEKACDFBBCH);
		}
		if (NOHEDIFDJGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NOHEDIFDJGO);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (MONPFHLLKBJ == null)
				{
					MONPFHLLKBJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MONPFHLLKBJ);
				break;
			case 26u:
				FCCOCFFGDHC = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				PLFEELGFBCN = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				KEPKDIBGBGO = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				ADGOPHBIBKP = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				LBCMJPBBNMO = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				AINFEGAHHLE = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				OBOAAAHJOKL = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				if (GNNANBDJBKH == null)
				{
					GNNANBDJBKH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GNNANBDJBKH);
				break;
			case 90u:
				if (KEOIHEPBPDB == null)
				{
					KEOIHEPBPDB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KEOIHEPBPDB);
				break;
			case 96u:
				CEKACDFBBCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				NOHEDIFDJGO = NJLELAOLJLP.ReadInt32();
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
	public OHDGMEALJJP Clone()
	{
		return new OHDGMEALJJP(this);
	}

	[DebuggerNonUserCode]
	public OHDGMEALJJP(OHDGMEALJJP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MHFFICAIPMM = ((FAGMGGJEEDO.MONPFHLLKBJ != null) ? FAGMGGJEEDO.MHFFICAIPMM.Clone() : null);
		NCOLJMDEHFB = FAGMGGJEEDO.NCOLJMDEHFB;
		DPGJNKNBPIH = FAGMGGJEEDO.DPGJNKNBPIH;
		APJBMCKACAJ = FAGMGGJEEDO.APJBMCKACAJ;
		MAEAOECDNED = FAGMGGJEEDO.MAEAOECDNED;
		BMLOHDADIIO = FAGMGGJEEDO.BMLOHDADIIO;
		MECBFBKAGNA = FAGMGGJEEDO.MECBFBKAGNA;
		BLAEOLHDILN = FAGMGGJEEDO.BLAEOLHDILN;
		ECIEFBAGOLB = ((FAGMGGJEEDO.GNNANBDJBKH != null) ? FAGMGGJEEDO.ECIEFBAGOLB.Clone() : null);
		ILHCMPAKMAO = ((FAGMGGJEEDO.KEOIHEPBPDB != null) ? FAGMGGJEEDO.ILHCMPAKMAO.Clone() : null);
		DGFDJNGDHAN = FAGMGGJEEDO.DGFDJNGDHAN;
		FPMAPEDJPCM = FAGMGGJEEDO.FPMAPEDJPCM;
	}
}
