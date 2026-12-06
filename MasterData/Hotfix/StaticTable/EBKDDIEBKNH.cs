using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EBKDDIEBKNH : FNJFJGIKAEC, IMessage<EBKDDIEBKNH>, IMessage, IEquatable<EBKDDIEBKNH>, IDeepCloneable<EBKDDIEBKNH>, OCKHJIPBLAO
{
	private static readonly MessageParser<EBKDDIEBKNH> MMNJJHHIGGP = new MessageParser<EBKDDIEBKNH>(() => new EBKDDIEBKNH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EFMIIMBDKLM = 2;

	private uint FACFNNJHDAG;

	public const int CHLDLHENNJP = 3;

	private uint DLDGGKOPMGP;

	public const int DDDIBKOKHKK = 4;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int ENKEAJJFBOI = 5;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int KPAIGNPFHHE = 6;

	private string BIPPCKDPCMG = "";

	public const int EHFLGMFCLNG = 7;

	private string EOMDCPMGAAC = "";

	public const int HBGOFNHFGNK = 8;

	private string IJLNFFBALJC = "";

	public const int NKNFFIHLHEP = 9;

	private string JCCHPCLKLPK = "";

	public const int AGHMBDJPGJP = 10;

	private string CLIGENIADJL = "";

	public const int NCJLKLBFOPC = 11;

	private static readonly FieldCodec<uint> HJMDLMPPDML = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> KAAPIHBOBHM = new RepeatedField<uint>();

	public const int JJNGDEGPHAP = 12;

	private static readonly FieldCodec<uint> HBKMMCBNGLK = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> ONLLNGPMDIH = new RepeatedField<uint>();

	public const int CANPKENPHBK = 13;

	private static readonly FieldCodec<uint> KNELPHCDFDB = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> CNFMLFOOJBC = new RepeatedField<uint>();

	public const int JPFCDCODDHB = 14;

	private static readonly FieldCodec<uint> NMFCINIFFIG = FieldCodec.ForUInt32(114u);

	private readonly RepeatedField<uint> EFDOBKALHCP = new RepeatedField<uint>();

	public const int IINLHGLGHCH = 15;

	private string PEELBOPNPDK = "";

	public const int JJLDBLLGDJB = 16;

	private string GJKNCEJJBAE = "";

	public const int FLAMOGFHBPI = 17;

	private string BLKJDJKNMLE = "";

	public const int BDIIMNNMNOC = 18;

	private static readonly FieldCodec<uint> MIMHOOJGLCO = FieldCodec.ForUInt32(146u);

	private readonly RepeatedField<uint> MEAPDAGCBLI = new RepeatedField<uint>();

	public const int COIHAMBEPEI = 19;

	private static readonly FieldCodec<uint> CAAKHDJMNON = FieldCodec.ForUInt32(154u);

	private readonly RepeatedField<uint> HAAODOHPOCP = new RepeatedField<uint>();

	public IReadOnlyList<KKLGHHKAGDE> MAPIILMLBEH;

	[DebuggerNonUserCode]
	public static MessageParser<EBKDDIEBKNH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2BuildInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IKKFIHEJIJM
	{
		get
		{
			return FACFNNJHDAG;
		}
		set
		{
			FACFNNJHDAG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DMEEIHHCMHO
	{
		get
		{
			return DLDGGKOPMGP;
		}
		set
		{
			DLDGGKOPMGP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
		}
	}

	[DebuggerNonUserCode]
	public string IMDHJCIADFC
	{
		get
		{
			return BIPPCKDPCMG;
		}
		set
		{
			BIPPCKDPCMG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AFFFIIOFNMF
	{
		get
		{
			return EOMDCPMGAAC;
		}
		set
		{
			EOMDCPMGAAC = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string HJODIAIEPCJ
	{
		get
		{
			return JCCHPCLKLPK;
		}
		set
		{
			JCCHPCLKLPK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NHGADEPPBBJ
	{
		get
		{
			return CLIGENIADJL;
		}
		set
		{
			CLIGENIADJL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GDLFPACHOLN => KAAPIHBOBHM;

	[DebuggerNonUserCode]
	public RepeatedField<uint> LAGIPHBKAFL => ONLLNGPMDIH;

	[DebuggerNonUserCode]
	public RepeatedField<uint> NEGECDFHCLM => CNFMLFOOJBC;

	[DebuggerNonUserCode]
	public RepeatedField<uint> IFBNAPHAPGF => EFDOBKALHCP;

	[DebuggerNonUserCode]
	public string HPNGANOPCLB
	{
		get
		{
			return PEELBOPNPDK;
		}
		set
		{
			PEELBOPNPDK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MACJDMDFEMA
	{
		get
		{
			return GJKNCEJJBAE;
		}
		set
		{
			GJKNCEJJBAE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CEPAEGPDHKG
	{
		get
		{
			return BLKJDJKNMLE;
		}
		set
		{
			BLKJDJKNMLE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BAJLNLJDCJC => MEAPDAGCBLI;

	[DebuggerNonUserCode]
	public RepeatedField<uint> HKAHGMAIPGL => HAAODOHPOCP;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DPKMIKKOAMC => IKKFIHEJIJM;

	public uint CPPLAIDBBMB => DMEEIHHCMHO;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string FDJLJFDKHPI => IMDHJCIADFC;

	public string BCNEOPMIBHF => AFFFIIOFNMF;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string DBCFOPGIJNN => HJODIAIEPCJ;

	public string DFLFMBCLPAC => NHGADEPPBBJ;

	public RepeatedField<uint> CKPFBPADCPB => GDLFPACHOLN;

	public RepeatedField<uint> KAPIAFCKDFL => LAGIPHBKAFL;

	public RepeatedField<uint> GHGEAJOFHCI => NEGECDFHCLM;

	public RepeatedField<uint> HEFCLHIKOAM => IFBNAPHAPGF;

	public string MHOKFANOKPG => HPNGANOPCLB;

	public string HMPKGECGBGP => MACJDMDFEMA;

	public string JKLJOLFCJPF => CEPAEGPDHKG;

	public RepeatedField<uint> MNLCDMJIKKD => BAJLNLJDCJC;

	public RepeatedField<uint> HCCMKLGDANN => HKAHGMAIPGL;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public EBKDDIEBKNH Clone()
	{
		return new EBKDDIEBKNH(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IKKFIHEJIJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IKKFIHEJIJM);
		}
		if (DMEEIHHCMHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DMEEIHHCMHO);
		}
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (IMDHJCIADFC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(IMDHJCIADFC);
		}
		if (AFFFIIOFNMF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(AFFFIIOFNMF);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (HJODIAIEPCJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(HJODIAIEPCJ);
		}
		if (NHGADEPPBBJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(NHGADEPPBBJ);
		}
		KAAPIHBOBHM.WriteTo(PIDKCNDGKEF, HJMDLMPPDML);
		ONLLNGPMDIH.WriteTo(PIDKCNDGKEF, HBKMMCBNGLK);
		CNFMLFOOJBC.WriteTo(PIDKCNDGKEF, KNELPHCDFDB);
		EFDOBKALHCP.WriteTo(PIDKCNDGKEF, NMFCINIFFIG);
		if (HPNGANOPCLB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(HPNGANOPCLB);
		}
		if (MACJDMDFEMA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteString(MACJDMDFEMA);
		}
		if (CEPAEGPDHKG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteString(CEPAEGPDHKG);
		}
		MEAPDAGCBLI.WriteTo(PIDKCNDGKEF, MIMHOOJGLCO);
		HAAODOHPOCP.WriteTo(PIDKCNDGKEF, CAAKHDJMNON);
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
			case 16u:
				IKKFIHEJIJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DMEEIHHCMHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 42u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 50u:
				IMDHJCIADFC = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				AFFFIIOFNMF = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				HJODIAIEPCJ = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				NHGADEPPBBJ = NJLELAOLJLP.ReadString();
				break;
			case 88u:
			case 90u:
				KAAPIHBOBHM.AddEntriesFrom(NJLELAOLJLP, HJMDLMPPDML);
				break;
			case 96u:
			case 98u:
				ONLLNGPMDIH.AddEntriesFrom(NJLELAOLJLP, HBKMMCBNGLK);
				break;
			case 104u:
			case 106u:
				CNFMLFOOJBC.AddEntriesFrom(NJLELAOLJLP, KNELPHCDFDB);
				break;
			case 112u:
			case 114u:
				EFDOBKALHCP.AddEntriesFrom(NJLELAOLJLP, NMFCINIFFIG);
				break;
			case 122u:
				HPNGANOPCLB = NJLELAOLJLP.ReadString();
				break;
			case 130u:
				MACJDMDFEMA = NJLELAOLJLP.ReadString();
				break;
			case 138u:
				CEPAEGPDHKG = NJLELAOLJLP.ReadString();
				break;
			case 144u:
			case 146u:
				MEAPDAGCBLI.AddEntriesFrom(NJLELAOLJLP, MIMHOOJGLCO);
				break;
			case 152u:
			case 154u:
				HAAODOHPOCP.AddEntriesFrom(NJLELAOLJLP, CAAKHDJMNON);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EBKDDIEBKNH(EBKDDIEBKNH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FACFNNJHDAG = FAGMGGJEEDO.FACFNNJHDAG;
		DLDGGKOPMGP = FAGMGGJEEDO.DLDGGKOPMGP;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		BIPPCKDPCMG = FAGMGGJEEDO.BIPPCKDPCMG;
		EOMDCPMGAAC = FAGMGGJEEDO.EOMDCPMGAAC;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		JCCHPCLKLPK = FAGMGGJEEDO.JCCHPCLKLPK;
		CLIGENIADJL = FAGMGGJEEDO.CLIGENIADJL;
		KAAPIHBOBHM = FAGMGGJEEDO.KAAPIHBOBHM.Clone();
		ONLLNGPMDIH = FAGMGGJEEDO.ONLLNGPMDIH.Clone();
		CNFMLFOOJBC = FAGMGGJEEDO.CNFMLFOOJBC.Clone();
		EFDOBKALHCP = FAGMGGJEEDO.EFDOBKALHCP.Clone();
		PEELBOPNPDK = FAGMGGJEEDO.PEELBOPNPDK;
		GJKNCEJJBAE = FAGMGGJEEDO.GJKNCEJJBAE;
		BLKJDJKNMLE = FAGMGGJEEDO.BLKJDJKNMLE;
		MEAPDAGCBLI = FAGMGGJEEDO.MEAPDAGCBLI.Clone();
		HAAODOHPOCP = FAGMGGJEEDO.HAAODOHPOCP.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IKKFIHEJIJM != 0)
		{
			num ^= IKKFIHEJIJM.GetHashCode();
		}
		if (DMEEIHHCMHO != 0)
		{
			num ^= DMEEIHHCMHO.GetHashCode();
		}
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (IMDHJCIADFC.Length != 0)
		{
			num ^= IMDHJCIADFC.GetHashCode();
		}
		if (AFFFIIOFNMF.Length != 0)
		{
			num ^= AFFFIIOFNMF.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (HJODIAIEPCJ.Length != 0)
		{
			num ^= HJODIAIEPCJ.GetHashCode();
		}
		if (NHGADEPPBBJ.Length != 0)
		{
			num ^= NHGADEPPBBJ.GetHashCode();
		}
		num ^= KAAPIHBOBHM.GetHashCode();
		num ^= ONLLNGPMDIH.GetHashCode();
		num ^= CNFMLFOOJBC.GetHashCode();
		num ^= EFDOBKALHCP.GetHashCode();
		if (HPNGANOPCLB.Length != 0)
		{
			num ^= HPNGANOPCLB.GetHashCode();
		}
		if (MACJDMDFEMA.Length != 0)
		{
			num ^= MACJDMDFEMA.GetHashCode();
		}
		if (CEPAEGPDHKG.Length != 0)
		{
			num ^= CEPAEGPDHKG.GetHashCode();
		}
		num ^= MEAPDAGCBLI.GetHashCode();
		return num ^ HAAODOHPOCP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public EBKDDIEBKNH()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IKKFIHEJIJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKKFIHEJIJM);
		}
		if (DMEEIHHCMHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMEEIHHCMHO);
		}
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (IMDHJCIADFC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IMDHJCIADFC);
		}
		if (AFFFIIOFNMF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AFFFIIOFNMF);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (HJODIAIEPCJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HJODIAIEPCJ);
		}
		if (NHGADEPPBBJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NHGADEPPBBJ);
		}
		num += KAAPIHBOBHM.CalculateSize(HJMDLMPPDML);
		num += ONLLNGPMDIH.CalculateSize(HBKMMCBNGLK);
		num += CNFMLFOOJBC.CalculateSize(KNELPHCDFDB);
		num += EFDOBKALHCP.CalculateSize(NMFCINIFFIG);
		if (HPNGANOPCLB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HPNGANOPCLB);
		}
		if (MACJDMDFEMA.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MACJDMDFEMA);
		}
		if (CEPAEGPDHKG.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CEPAEGPDHKG);
		}
		num += MEAPDAGCBLI.CalculateSize(MIMHOOJGLCO);
		return num + HAAODOHPOCP.CalculateSize(CAAKHDJMNON);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EBKDDIEBKNH);
	}

	private void PJEAAGMPPON()
	{
		MAPIILMLBEH = Array.Empty<KKLGHHKAGDE>();
		if (string.IsNullOrEmpty(HPNGANOPCLB))
		{
			return;
		}
		List<KKLGHHKAGDE> list = new List<KKLGHHKAGDE>();
		string[] array = HPNGANOPCLB.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array2.Length < 2)
			{
				NKPCJIMOOLG.HCACLDKOOCC("Rouge2BuildInfoData.CrossActivate字段配置错误");
				continue;
			}
			KKLGHHKAGDE item = default;
			BAGOAHFGBJF(array2[0], out item.GGAMPHNLHEM, out item.ADELMOKECBL);
			BAGOAHFGBJF(array2[1], out item.NBDJOPCFIKG, out item.DOEPCNKAEAO);
			list.Add(item);
		}
		MAPIILMLBEH = list;
	}

	[DebuggerNonUserCode]
	public bool Equals(EBKDDIEBKNH FAGMGGJEEDO)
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
		if (IKKFIHEJIJM != FAGMGGJEEDO.IKKFIHEJIJM)
		{
			return false;
		}
		if (DMEEIHHCMHO != FAGMGGJEEDO.DMEEIHHCMHO)
		{
			return false;
		}
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (IMDHJCIADFC != FAGMGGJEEDO.IMDHJCIADFC)
		{
			return false;
		}
		if (AFFFIIOFNMF != FAGMGGJEEDO.AFFFIIOFNMF)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (HJODIAIEPCJ != FAGMGGJEEDO.HJODIAIEPCJ)
		{
			return false;
		}
		if (NHGADEPPBBJ != FAGMGGJEEDO.NHGADEPPBBJ)
		{
			return false;
		}
		if (!KAAPIHBOBHM.Equals(FAGMGGJEEDO.KAAPIHBOBHM))
		{
			return false;
		}
		if (!ONLLNGPMDIH.Equals(FAGMGGJEEDO.ONLLNGPMDIH))
		{
			return false;
		}
		if (!CNFMLFOOJBC.Equals(FAGMGGJEEDO.CNFMLFOOJBC))
		{
			return false;
		}
		if (!EFDOBKALHCP.Equals(FAGMGGJEEDO.EFDOBKALHCP))
		{
			return false;
		}
		if (HPNGANOPCLB != FAGMGGJEEDO.HPNGANOPCLB)
		{
			return false;
		}
		if (MACJDMDFEMA != FAGMGGJEEDO.MACJDMDFEMA)
		{
			return false;
		}
		if (CEPAEGPDHKG != FAGMGGJEEDO.CEPAEGPDHKG)
		{
			return false;
		}
		if (!MEAPDAGCBLI.Equals(FAGMGGJEEDO.MEAPDAGCBLI))
		{
			return false;
		}
		if (!HAAODOHPOCP.Equals(FAGMGGJEEDO.HAAODOHPOCP))
		{
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	internal static void BAGOAHFGBJF(string EPCMFJADIGC, out int CANCDAMJPBC, out int KELEAHIGGKJ)
	{
		string[] array = EPCMFJADIGC.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		if (array.Length >= 2)
		{
			int.TryParse(array[0], out CANCDAMJPBC);
			int.TryParse(array[1], out KELEAHIGGKJ);
		}
		else
		{
			CANCDAMJPBC = 0;
			KELEAHIGGKJ = 0;
			NKPCJIMOOLG.HCACLDKOOCC("Rouge2BuildInfoData.CrossActivate字段配置错误");
		}
	}

	public void Init()
	{
		PJEAAGMPPON();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EBKDDIEBKNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IKKFIHEJIJM != 0)
		{
			IKKFIHEJIJM = FAGMGGJEEDO.IKKFIHEJIJM;
		}
		if (FAGMGGJEEDO.DMEEIHHCMHO != 0)
		{
			DMEEIHHCMHO = FAGMGGJEEDO.DMEEIHHCMHO;
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.IMDHJCIADFC.Length != 0)
		{
			IMDHJCIADFC = FAGMGGJEEDO.IMDHJCIADFC;
		}
		if (FAGMGGJEEDO.AFFFIIOFNMF.Length != 0)
		{
			AFFFIIOFNMF = FAGMGGJEEDO.AFFFIIOFNMF;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.HJODIAIEPCJ.Length != 0)
		{
			HJODIAIEPCJ = FAGMGGJEEDO.HJODIAIEPCJ;
		}
		if (FAGMGGJEEDO.NHGADEPPBBJ.Length != 0)
		{
			NHGADEPPBBJ = FAGMGGJEEDO.NHGADEPPBBJ;
		}
		KAAPIHBOBHM.Add(FAGMGGJEEDO.KAAPIHBOBHM);
		ONLLNGPMDIH.Add(FAGMGGJEEDO.ONLLNGPMDIH);
		CNFMLFOOJBC.Add(FAGMGGJEEDO.CNFMLFOOJBC);
		EFDOBKALHCP.Add(FAGMGGJEEDO.EFDOBKALHCP);
		if (FAGMGGJEEDO.HPNGANOPCLB.Length != 0)
		{
			HPNGANOPCLB = FAGMGGJEEDO.HPNGANOPCLB;
		}
		if (FAGMGGJEEDO.MACJDMDFEMA.Length != 0)
		{
			MACJDMDFEMA = FAGMGGJEEDO.MACJDMDFEMA;
		}
		if (FAGMGGJEEDO.CEPAEGPDHKG.Length != 0)
		{
			CEPAEGPDHKG = FAGMGGJEEDO.CEPAEGPDHKG;
		}
		MEAPDAGCBLI.Add(FAGMGGJEEDO.MEAPDAGCBLI);
		HAAODOHPOCP.Add(FAGMGGJEEDO.HAAODOHPOCP);
	}
}
