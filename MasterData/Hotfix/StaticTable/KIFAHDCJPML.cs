using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using UnityEngine;

public sealed class KIFAHDCJPML : FNJFJGIKAEC, IMessage<KIFAHDCJPML>, IMessage, IEquatable<KIFAHDCJPML>, IDeepCloneable<KIFAHDCJPML>
{
	private static readonly MessageParser<KIFAHDCJPML> MMNJJHHIGGP = new MessageParser<KIFAHDCJPML>(() => new KIFAHDCJPML());

	public const int BPGHPFIOLFJ = 1;

	private uint BLGFJPIEIEI;

	public const int DLDNEMIMHJB = 2;

	private uint OGDCACIPNHJ;

	public const int MEJHPGODFNP = 3;

	private string MGHJDJEFNCE = "";

	public const int EKHJLHBAPNG = 4;

	private string KIMOLDNOIDK = "";

	public const int NMNLNJMNOLK = 5;

	private double IPBEIALKCLL;

	public const int MOPKIHIIBOM = 6;

	private double BNBMIHPEFLM;

	public const int NPGILMANAHM = 7;

	private uint HPLHIGNNIPF;

	public const int IGHPDMJIMGE = 8;

	private static readonly FieldCodec<uint> HIKGICNACPK = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> BKHAMEGEKDM = new RepeatedField<uint>();

	public const int DGOOMCBIMKG = 9;

	private static readonly FieldCodec<uint> EFDECPAOLJC = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> JNFMEJGKGBE = new RepeatedField<uint>();

	public const int HNFGDBIAHCL = 10;

	private bool LHOBOGMEEMG;

	public const int HBFBKLIJLDL = 11;

	private static readonly FieldCodec<uint> NCCKHGDJBFF = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> NLIIPMBNOFJ = new RepeatedField<uint>();

	public const int HOGIDLDNGEE = 12;

	private double LMDJHNPMGAE;

	public const int MBIPIEEMAEK = 13;

	private string NHNNLJCHLHL = "";

	public const int BGNDCMLAJKG = 14;

	private uint GOOMFKNPAGK;

	private Vector3 CNLJGEGGMBD;

	private Vector3 IBMIHIDMIMH;

	private bool LPAGHKHPIIB;

	private bool DHPOKCIFFNF;

	[DebuggerNonUserCode]
	public static MessageParser<KIFAHDCJPML> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbySpotReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IEFEGJGGKMH
	{
		get
		{
			return BLGFJPIEIEI;
		}
		set
		{
			BLGFJPIEIEI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ELMFPICBGKN
	{
		get
		{
			return OGDCACIPNHJ;
		}
		set
		{
			OGDCACIPNHJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HLNJFOONABA
	{
		get
		{
			return MGHJDJEFNCE;
		}
		set
		{
			MGHJDJEFNCE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HALJEEBHEHK
	{
		get
		{
			return KIMOLDNOIDK;
		}
		set
		{
			KIMOLDNOIDK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double EFPAAOKHFNE
	{
		get
		{
			return IPBEIALKCLL;
		}
		set
		{
			IPBEIALKCLL = value;
		}
	}

	[DebuggerNonUserCode]
	public double APAOMODIFMA
	{
		get
		{
			return BNBMIHPEFLM;
		}
		set
		{
			BNBMIHPEFLM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ILHDBJCPNND
	{
		get
		{
			return HPLHIGNNIPF;
		}
		set
		{
			HPLHIGNNIPF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LPKHEECLCMA => BKHAMEGEKDM;

	[DebuggerNonUserCode]
	public RepeatedField<uint> CCDBPPIJCDF => JNFMEJGKGBE;

	[DebuggerNonUserCode]
	public bool JLGGICIKHNL
	{
		get
		{
			return LHOBOGMEEMG;
		}
		set
		{
			LHOBOGMEEMG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FEPEGPBNILB => NLIIPMBNOFJ;

	[DebuggerNonUserCode]
	public double DCGBIBFJHCD
	{
		get
		{
			return LMDJHNPMGAE;
		}
		set
		{
			LMDJHNPMGAE = value;
		}
	}

	[DebuggerNonUserCode]
	public string OMKJGIGGBIF
	{
		get
		{
			return NHNNLJCHLHL;
		}
		set
		{
			NHNNLJCHLHL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KNKCLHLNLGG
	{
		get
		{
			return GOOMFKNPAGK;
		}
		set
		{
			GOOMFKNPAGK = value;
		}
	}

	public uint ENJFAHGNLKK => IEFEGJGGKMH;

	public uint PMCABJDFNDH => ELMFPICBGKN;

	public string PAPLMJCIAEJ => HLNJFOONABA;

	public string KEGHJBDHOCF => HALJEEBHEHK;

	public double KPJPAJKPJBK => EFPAAOKHFNE;

	public double CDLGKICCMHO => APAOMODIFMA;

	public uint NEFOGMJNOGK => ILHDBJCPNND;

	public RepeatedField<uint> FIPEMHKGJEO => LPKHEECLCMA;

	public RepeatedField<uint> ELICMKOKKFL => CCDBPPIJCDF;

	public bool PDANJCBAIDD => JLGGICIKHNL;

	public RepeatedField<uint> NBJNBJNOGBN => FEPEGPBNILB;

	public double NBFHGIEOHAO => DCGBIBFJHCD;

	public string NMFJNMDMBAH => OMKJGIGGBIF;

	public uint DIGGGGNCLMD => KNKCLHLNLGG;

	public Vector3 KHIIAHDOGJN
	{
		get
		{
			if (!LPAGHKHPIIB)
			{
				CNLJGEGGMBD = ODOJILNEDEL(PAPLMJCIAEJ);
				LPAGHKHPIIB = true;
			}
			return CNLJGEGGMBD;
		}
	}

	public Vector3 CAEKEIIOBAJ
	{
		get
		{
			if (!DHPOKCIFFNF)
			{
				IBMIHIDMIMH = ODOJILNEDEL(KEGHJBDHOCF);
				DHPOKCIFFNF = true;
			}
			return IBMIHIDMIMH;
		}
	}

	[DebuggerNonUserCode]
	public KIFAHDCJPML(KIFAHDCJPML FAGMGGJEEDO)
		: this()
	{
		BLGFJPIEIEI = FAGMGGJEEDO.BLGFJPIEIEI;
		OGDCACIPNHJ = FAGMGGJEEDO.OGDCACIPNHJ;
		MGHJDJEFNCE = FAGMGGJEEDO.MGHJDJEFNCE;
		KIMOLDNOIDK = FAGMGGJEEDO.KIMOLDNOIDK;
		IPBEIALKCLL = FAGMGGJEEDO.IPBEIALKCLL;
		BNBMIHPEFLM = FAGMGGJEEDO.BNBMIHPEFLM;
		HPLHIGNNIPF = FAGMGGJEEDO.HPLHIGNNIPF;
		BKHAMEGEKDM = FAGMGGJEEDO.BKHAMEGEKDM.Clone();
		JNFMEJGKGBE = FAGMGGJEEDO.JNFMEJGKGBE.Clone();
		LHOBOGMEEMG = FAGMGGJEEDO.LHOBOGMEEMG;
		NLIIPMBNOFJ = FAGMGGJEEDO.NLIIPMBNOFJ.Clone();
		LMDJHNPMGAE = FAGMGGJEEDO.LMDJHNPMGAE;
		NHNNLJCHLHL = FAGMGGJEEDO.NHNNLJCHLHL;
		GOOMFKNPAGK = FAGMGGJEEDO.GOOMFKNPAGK;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IEFEGJGGKMH != 0)
		{
			num ^= IEFEGJGGKMH.GetHashCode();
		}
		if (ELMFPICBGKN != 0)
		{
			num ^= ELMFPICBGKN.GetHashCode();
		}
		if (HLNJFOONABA.Length != 0)
		{
			num ^= HLNJFOONABA.GetHashCode();
		}
		if (HALJEEBHEHK.Length != 0)
		{
			num ^= HALJEEBHEHK.GetHashCode();
		}
		if (EFPAAOKHFNE != 0.0)
		{
			num ^= EFPAAOKHFNE.GetHashCode();
		}
		if (APAOMODIFMA != 0.0)
		{
			num ^= APAOMODIFMA.GetHashCode();
		}
		if (ILHDBJCPNND != 0)
		{
			num ^= ILHDBJCPNND.GetHashCode();
		}
		num ^= BKHAMEGEKDM.GetHashCode();
		num ^= JNFMEJGKGBE.GetHashCode();
		if (JLGGICIKHNL)
		{
			num ^= JLGGICIKHNL.GetHashCode();
		}
		num ^= NLIIPMBNOFJ.GetHashCode();
		if (DCGBIBFJHCD != 0.0)
		{
			num ^= DCGBIBFJHCD.GetHashCode();
		}
		if (OMKJGIGGBIF.Length != 0)
		{
			num ^= OMKJGIGGBIF.GetHashCode();
		}
		if (KNKCLHLNLGG != 0)
		{
			num ^= KNKCLHLNLGG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IEFEGJGGKMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IEFEGJGGKMH);
		}
		if (ELMFPICBGKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ELMFPICBGKN);
		}
		if (HLNJFOONABA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(HLNJFOONABA);
		}
		if (HALJEEBHEHK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(HALJEEBHEHK);
		}
		if (EFPAAOKHFNE != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(41);
			PIDKCNDGKEF.WriteDouble(EFPAAOKHFNE);
		}
		if (APAOMODIFMA != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(49);
			PIDKCNDGKEF.WriteDouble(APAOMODIFMA);
		}
		if (ILHDBJCPNND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(ILHDBJCPNND);
		}
		BKHAMEGEKDM.WriteTo(PIDKCNDGKEF, HIKGICNACPK);
		JNFMEJGKGBE.WriteTo(PIDKCNDGKEF, EFDECPAOLJC);
		if (JLGGICIKHNL)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(JLGGICIKHNL);
		}
		NLIIPMBNOFJ.WriteTo(PIDKCNDGKEF, NCCKHGDJBFF);
		if (DCGBIBFJHCD != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(97);
			PIDKCNDGKEF.WriteDouble(DCGBIBFJHCD);
		}
		if (OMKJGIGGBIF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(OMKJGIGGBIF);
		}
		if (KNKCLHLNLGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(KNKCLHLNLGG);
		}
	}

	[DebuggerNonUserCode]
	public KIFAHDCJPML Clone()
	{
		return new KIFAHDCJPML(this);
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
				IEFEGJGGKMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ELMFPICBGKN = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				HLNJFOONABA = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				HALJEEBHEHK = NJLELAOLJLP.ReadString();
				break;
			case 41u:
				EFPAAOKHFNE = NJLELAOLJLP.ReadDouble();
				break;
			case 49u:
				APAOMODIFMA = NJLELAOLJLP.ReadDouble();
				break;
			case 56u:
				ILHDBJCPNND = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				BKHAMEGEKDM.AddEntriesFrom(NJLELAOLJLP, HIKGICNACPK);
				break;
			case 72u:
			case 74u:
				JNFMEJGKGBE.AddEntriesFrom(NJLELAOLJLP, EFDECPAOLJC);
				break;
			case 80u:
				JLGGICIKHNL = NJLELAOLJLP.ReadBool();
				break;
			case 88u:
			case 90u:
				NLIIPMBNOFJ.AddEntriesFrom(NJLELAOLJLP, NCCKHGDJBFF);
				break;
			case 97u:
				DCGBIBFJHCD = NJLELAOLJLP.ReadDouble();
				break;
			case 106u:
				OMKJGIGGBIF = NJLELAOLJLP.ReadString();
				break;
			case 112u:
				KNKCLHLNLGG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IEFEGJGGKMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEFEGJGGKMH);
		}
		if (ELMFPICBGKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ELMFPICBGKN);
		}
		if (HLNJFOONABA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HLNJFOONABA);
		}
		if (HALJEEBHEHK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HALJEEBHEHK);
		}
		if (EFPAAOKHFNE != 0.0)
		{
			num += 9;
		}
		if (APAOMODIFMA != 0.0)
		{
			num += 9;
		}
		if (ILHDBJCPNND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ILHDBJCPNND);
		}
		num += BKHAMEGEKDM.CalculateSize(HIKGICNACPK);
		num += JNFMEJGKGBE.CalculateSize(EFDECPAOLJC);
		if (JLGGICIKHNL)
		{
			num += 2;
		}
		num += NLIIPMBNOFJ.CalculateSize(NCCKHGDJBFF);
		if (DCGBIBFJHCD != 0.0)
		{
			num += 9;
		}
		if (OMKJGIGGBIF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OMKJGIGGBIF);
		}
		if (KNKCLHLNLGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNKCLHLNLGG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KIFAHDCJPML);
	}

	public override long GetID()
	{
		return IEFEGJGGKMH;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	private Vector3 ODOJILNEDEL(string EFBNCCHMFCE)
	{
		string[] array = EFBNCCHMFCE.Split(',');
		if (array.Length != 3)
		{
			return Vector3.zero;
		}
		return new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
	}

	[DebuggerNonUserCode]
	public bool Equals(KIFAHDCJPML FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IEFEGJGGKMH != FAGMGGJEEDO.IEFEGJGGKMH)
		{
			return false;
		}
		if (ELMFPICBGKN != FAGMGGJEEDO.ELMFPICBGKN)
		{
			return false;
		}
		if (HLNJFOONABA != FAGMGGJEEDO.HLNJFOONABA)
		{
			return false;
		}
		if (HALJEEBHEHK != FAGMGGJEEDO.HALJEEBHEHK)
		{
			return false;
		}
		if (EFPAAOKHFNE != FAGMGGJEEDO.EFPAAOKHFNE)
		{
			return false;
		}
		if (APAOMODIFMA != FAGMGGJEEDO.APAOMODIFMA)
		{
			return false;
		}
		if (ILHDBJCPNND != FAGMGGJEEDO.ILHDBJCPNND)
		{
			return false;
		}
		if (!BKHAMEGEKDM.Equals(FAGMGGJEEDO.BKHAMEGEKDM))
		{
			return false;
		}
		if (!JNFMEJGKGBE.Equals(FAGMGGJEEDO.JNFMEJGKGBE))
		{
			return false;
		}
		if (JLGGICIKHNL != FAGMGGJEEDO.JLGGICIKHNL)
		{
			return false;
		}
		if (!NLIIPMBNOFJ.Equals(FAGMGGJEEDO.NLIIPMBNOFJ))
		{
			return false;
		}
		if (DCGBIBFJHCD != FAGMGGJEEDO.DCGBIBFJHCD)
		{
			return false;
		}
		if (OMKJGIGGBIF != FAGMGGJEEDO.OMKJGIGGBIF)
		{
			return false;
		}
		if (KNKCLHLNLGG != FAGMGGJEEDO.KNKCLHLNLGG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KIFAHDCJPML()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KIFAHDCJPML FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IEFEGJGGKMH != 0)
			{
				IEFEGJGGKMH = FAGMGGJEEDO.IEFEGJGGKMH;
			}
			if (FAGMGGJEEDO.ELMFPICBGKN != 0)
			{
				ELMFPICBGKN = FAGMGGJEEDO.ELMFPICBGKN;
			}
			if (FAGMGGJEEDO.HLNJFOONABA.Length != 0)
			{
				HLNJFOONABA = FAGMGGJEEDO.HLNJFOONABA;
			}
			if (FAGMGGJEEDO.HALJEEBHEHK.Length != 0)
			{
				HALJEEBHEHK = FAGMGGJEEDO.HALJEEBHEHK;
			}
			if (FAGMGGJEEDO.EFPAAOKHFNE != 0.0)
			{
				EFPAAOKHFNE = FAGMGGJEEDO.EFPAAOKHFNE;
			}
			if (FAGMGGJEEDO.APAOMODIFMA != 0.0)
			{
				APAOMODIFMA = FAGMGGJEEDO.APAOMODIFMA;
			}
			if (FAGMGGJEEDO.ILHDBJCPNND != 0)
			{
				ILHDBJCPNND = FAGMGGJEEDO.ILHDBJCPNND;
			}
			BKHAMEGEKDM.Add(FAGMGGJEEDO.BKHAMEGEKDM);
			JNFMEJGKGBE.Add(FAGMGGJEEDO.JNFMEJGKGBE);
			if (FAGMGGJEEDO.JLGGICIKHNL)
			{
				JLGGICIKHNL = FAGMGGJEEDO.JLGGICIKHNL;
			}
			NLIIPMBNOFJ.Add(FAGMGGJEEDO.NLIIPMBNOFJ);
			if (FAGMGGJEEDO.DCGBIBFJHCD != 0.0)
			{
				DCGBIBFJHCD = FAGMGGJEEDO.DCGBIBFJHCD;
			}
			if (FAGMGGJEEDO.OMKJGIGGBIF.Length != 0)
			{
				OMKJGIGGBIF = FAGMGGJEEDO.OMKJGIGGBIF;
			}
			if (FAGMGGJEEDO.KNKCLHLNLGG != 0)
			{
				KNKCLHLNLGG = FAGMGGJEEDO.KNKCLHLNLGG;
			}
		}
	}
}
