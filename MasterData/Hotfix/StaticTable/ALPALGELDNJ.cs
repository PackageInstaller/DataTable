using System;
using System.Collections.Generic;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ALPALGELDNJ : FNJFJGIKAEC, IMessage<ALPALGELDNJ>, IMessage, IEquatable<ALPALGELDNJ>, IDeepCloneable<ALPALGELDNJ>, OCKHJIPBLAO
{
	private static readonly MessageParser<ALPALGELDNJ> MMNJJHHIGGP = new MessageParser<ALPALGELDNJ>(() => new ALPALGELDNJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int AEDGEELHJJG = 3;

	private uint BBDKKLKJHPJ;

	public const int OHNDKJLAFDJ = 4;

	private string CMKBFAMGDBM = "";

	public const int HEJDNPFJAJD = 5;

	private static readonly MapField<uint, uint>.Codec EKMDINMFCGK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> OMGJGEFHFGD = new MapField<uint, uint>();

	public const int AJGCKGOHBEE = 6;

	private uint BJDDKFMOECF;

	public const int MDCFIHIILLO = 7;

	private string LJKNFLPAMMN = "";

	public const int GGOECJMOCLC = 8;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DCNILFMJKJN = 9;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int BBDJJICJJPA = 10;

	private uint NEMJJPOCKBM;

	public const int KLMBHFGGBGL = 11;

	private uint ILMJGEDPJPN;

	public const int EPBDAEEPCFI = 12;

	private uint BIOILIGIILM;

	public const int KFEHIMLDCOB = 13;

	private uint AKBMDLNEGAB;

	public const int HKKKCBGPEBO = 14;

	private uint FEJJBALAEIF;

	public const int GFGDJLAGCIA = 15;

	private uint CIGLEBJGHMH;

	public const int LCFDKAFBAJJ = 16;

	private JHCFGJPMEPJ AMCGBHHOHCN;

	public const int KOOBLGAJPKF = 17;

	private uint JIBGBFBLJEB;

	public List<MPCAEBJJGFD> KGGHFKLHGOH;

	private int IDECCCBGOHF = -1;

	private object[] ADIBODEOOGN;

	[DebuggerNonUserCode]
	public static MessageParser<ALPALGELDNJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DailyQuestReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NOHGNJGLCOI
	{
		get
		{
			return BBDKKLKJHPJ;
		}
		set
		{
			BBDKKLKJHPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ILDMKHGEDIP
	{
		get
		{
			return CMKBFAMGDBM;
		}
		set
		{
			CMKBFAMGDBM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> BAAFFGEDLBK => OMGJGEFHFGD;

	[DebuggerNonUserCode]
	public uint HIDNOBNMJKH
	{
		get
		{
			return BJDDKFMOECF;
		}
		set
		{
			BJDDKFMOECF = value;
		}
	}

	[DebuggerNonUserCode]
	public string CGLOBFDDGLJ
	{
		get
		{
			return LJKNFLPAMMN;
		}
		set
		{
			LJKNFLPAMMN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIBOJMJBJNJ
	{
		get
		{
			return NEMJJPOCKBM;
		}
		set
		{
			NEMJJPOCKBM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JANBCAGKDBA
	{
		get
		{
			return ILMJGEDPJPN;
		}
		set
		{
			ILMJGEDPJPN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EIDEBDPIJAA
	{
		get
		{
			return BIOILIGIILM;
		}
		set
		{
			BIOILIGIILM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KJNCKKDGAIF
	{
		get
		{
			return AKBMDLNEGAB;
		}
		set
		{
			AKBMDLNEGAB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GMMDDKGEFAI
	{
		get
		{
			return FEJJBALAEIF;
		}
		set
		{
			FEJJBALAEIF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ELJDKKKMBPP
	{
		get
		{
			return CIGLEBJGHMH;
		}
		set
		{
			CIGLEBJGHMH = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ OMBPLMEOGJG
	{
		get
		{
			return AMCGBHHOHCN;
		}
		set
		{
			AMCGBHHOHCN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BNGIJKJJHPO
	{
		get
		{
			return JIBGBFBLJEB;
		}
		set
		{
			JIBGBFBLJEB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint HLILGMNCMIO => NOHGNJGLCOI;

	public string AMMBHBAMEGN => ILDMKHGEDIP;

	public MapField<uint, uint> EMPMEEGDDMO => BAAFFGEDLBK;

	public uint ALDHODIFIEJ => HIDNOBNMJKH;

	public string HDJGHIGNODI => CGLOBFDDGLJ;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public uint BLPCEFEAONF => EIDEBDPIJAA;

	public uint DECHMIMLPAC => KJNCKKDGAIF;

	public uint OFEAMDIDEMG => GMMDDKGEFAI;

	public uint DPCLMIMNLFF => ELJDKKKMBPP;

	public JHCFGJPMEPJ CNJDKOHINPO => OMBPLMEOGJG;

	public uint JAADMLMLIAB => BNGIJKJJHPO;

	public int IDHOGFBIDJM
	{
		get
		{
			if (IDECCCBGOHF == -1 && HDJGHIGNODI != "")
			{
				IDECCCBGOHF = int.Parse(HDJGHIGNODI.Split(FOLNGIKNDAM.DLOCGCPIOLD)[0]);
			}
			return IDECCCBGOHF;
		}
	}

	public object[] FCOOFBKCKOH
	{
		get
		{
			if (ADIBODEOOGN == null && HDJGHIGNODI != "")
			{
				string[] array = HDJGHIGNODI.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				ADIBODEOOGN = new object[10];
				if (array.Length > 1)
				{
					for (int i = 1; i < array.Length; i++)
					{
						ADIBODEOOGN[i - 1] = array[i];
					}
				}
				else
				{
					ADIBODEOOGN = null;
				}
			}
			else if (HDJGHIGNODI == "")
			{
				ADIBODEOOGN = null;
			}
			return ADIBODEOOGN;
		}
	}

	public void Init()
	{
		KGGHFKLHGOH = LKPKEOCIFAI.EBEEOBOHJBG(EMPMEEGDDMO);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (NOHGNJGLCOI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NOHGNJGLCOI);
		}
		if (ILDMKHGEDIP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(ILDMKHGEDIP);
		}
		OMGJGEFHFGD.WriteTo(PIDKCNDGKEF, EKMDINMFCGK);
		if (HIDNOBNMJKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HIDNOBNMJKH);
		}
		if (CGLOBFDDGLJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(CGLOBFDDGLJ);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LBMHDAOMMEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(CBKAMNBKFLA);
		}
		if (CIBOJMJBJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		if (EIDEBDPIJAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(EIDEBDPIJAA);
		}
		if (KJNCKKDGAIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(KJNCKKDGAIF);
		}
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(GMMDDKGEFAI);
		}
		if (ELJDKKKMBPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(ELJDKKKMBPP);
		}
		if (AMCGBHHOHCN != null)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteMessage(OMBPLMEOGJG);
		}
		if (BNGIJKJJHPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(BNGIJKJJHPO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public ALPALGELDNJ(ALPALGELDNJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		BBDKKLKJHPJ = FAGMGGJEEDO.BBDKKLKJHPJ;
		CMKBFAMGDBM = FAGMGGJEEDO.CMKBFAMGDBM;
		OMGJGEFHFGD = FAGMGGJEEDO.OMGJGEFHFGD.Clone();
		BJDDKFMOECF = FAGMGGJEEDO.BJDDKFMOECF;
		LJKNFLPAMMN = FAGMGGJEEDO.LJKNFLPAMMN;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		BIOILIGIILM = FAGMGGJEEDO.BIOILIGIILM;
		AKBMDLNEGAB = FAGMGGJEEDO.AKBMDLNEGAB;
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
		CIGLEBJGHMH = FAGMGGJEEDO.CIGLEBJGHMH;
		OMBPLMEOGJG = ((FAGMGGJEEDO.AMCGBHHOHCN != null) ? FAGMGGJEEDO.OMBPLMEOGJG.Clone() : null);
		JIBGBFBLJEB = FAGMGGJEEDO.JIBGBFBLJEB;
	}

	[DebuggerNonUserCode]
	public bool Equals(ALPALGELDNJ FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (NOHGNJGLCOI != FAGMGGJEEDO.NOHGNJGLCOI)
		{
			return false;
		}
		if (ILDMKHGEDIP != FAGMGGJEEDO.ILDMKHGEDIP)
		{
			return false;
		}
		if (!BAAFFGEDLBK.Equals(FAGMGGJEEDO.BAAFFGEDLBK))
		{
			return false;
		}
		if (HIDNOBNMJKH != FAGMGGJEEDO.HIDNOBNMJKH)
		{
			return false;
		}
		if (CGLOBFDDGLJ != FAGMGGJEEDO.CGLOBFDDGLJ)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(CBKAMNBKFLA, FAGMGGJEEDO.CBKAMNBKFLA))
		{
			return false;
		}
		if (CIBOJMJBJNJ != FAGMGGJEEDO.CIBOJMJBJNJ)
		{
			return false;
		}
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
		{
			return false;
		}
		if (EIDEBDPIJAA != FAGMGGJEEDO.EIDEBDPIJAA)
		{
			return false;
		}
		if (KJNCKKDGAIF != FAGMGGJEEDO.KJNCKKDGAIF)
		{
			return false;
		}
		if (GMMDDKGEFAI != FAGMGGJEEDO.GMMDDKGEFAI)
		{
			return false;
		}
		if (ELJDKKKMBPP != FAGMGGJEEDO.ELJDKKKMBPP)
		{
			return false;
		}
		if (!object.Equals(OMBPLMEOGJG, FAGMGGJEEDO.OMBPLMEOGJG))
		{
			return false;
		}
		if (BNGIJKJJHPO != FAGMGGJEEDO.BNGIJKJJHPO)
		{
			return false;
		}
		return true;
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NOHGNJGLCOI = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				ILDMKHGEDIP = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				OMGJGEFHFGD.AddEntriesFrom(NJLELAOLJLP, EKMDINMFCGK);
				break;
			case 48u:
				HIDNOBNMJKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				CGLOBFDDGLJ = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 74u:
				if (LBMHDAOMMEB == null)
				{
					LBMHDAOMMEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBMHDAOMMEB);
				break;
			case 80u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				EIDEBDPIJAA = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				KJNCKKDGAIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				ELJDKKKMBPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 130u:
				if (AMCGBHHOHCN == null)
				{
					AMCGBHHOHCN = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(AMCGBHHOHCN);
				break;
			case 136u:
				BNGIJKJJHPO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ALPALGELDNJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALPALGELDNJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (NOHGNJGLCOI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NOHGNJGLCOI);
		}
		if (ILDMKHGEDIP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ILDMKHGEDIP);
		}
		num += OMGJGEFHFGD.CalculateSize(EKMDINMFCGK);
		if (HIDNOBNMJKH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HIDNOBNMJKH);
		}
		if (CGLOBFDDGLJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGLOBFDDGLJ);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LBMHDAOMMEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBKAMNBKFLA);
		}
		if (CIBOJMJBJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		if (EIDEBDPIJAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIDEBDPIJAA);
		}
		if (KJNCKKDGAIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJNCKKDGAIF);
		}
		if (GMMDDKGEFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMDDKGEFAI);
		}
		if (ELJDKKKMBPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ELJDKKKMBPP);
		}
		if (AMCGBHHOHCN != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OMBPLMEOGJG);
		}
		if (BNGIJKJJHPO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BNGIJKJJHPO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ALPALGELDNJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.NOHGNJGLCOI != 0)
		{
			NOHGNJGLCOI = FAGMGGJEEDO.NOHGNJGLCOI;
		}
		if (FAGMGGJEEDO.ILDMKHGEDIP.Length != 0)
		{
			ILDMKHGEDIP = FAGMGGJEEDO.ILDMKHGEDIP;
		}
		OMGJGEFHFGD.Add(FAGMGGJEEDO.OMGJGEFHFGD);
		if (FAGMGGJEEDO.HIDNOBNMJKH != 0)
		{
			HIDNOBNMJKH = FAGMGGJEEDO.HIDNOBNMJKH;
		}
		if (FAGMGGJEEDO.CGLOBFDDGLJ.Length != 0)
		{
			CGLOBFDDGLJ = FAGMGGJEEDO.CGLOBFDDGLJ;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.LBMHDAOMMEB != null)
		{
			if (LBMHDAOMMEB == null)
			{
				LBMHDAOMMEB = new JPKBLHJDOAI();
			}
			CBKAMNBKFLA.MergeFrom(FAGMGGJEEDO.CBKAMNBKFLA);
		}
		if (FAGMGGJEEDO.CIBOJMJBJNJ != 0)
		{
			CIBOJMJBJNJ = FAGMGGJEEDO.CIBOJMJBJNJ;
		}
		if (FAGMGGJEEDO.JANBCAGKDBA != 0)
		{
			JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
		}
		if (FAGMGGJEEDO.EIDEBDPIJAA != 0)
		{
			EIDEBDPIJAA = FAGMGGJEEDO.EIDEBDPIJAA;
		}
		if (FAGMGGJEEDO.KJNCKKDGAIF != 0)
		{
			KJNCKKDGAIF = FAGMGGJEEDO.KJNCKKDGAIF;
		}
		if (FAGMGGJEEDO.GMMDDKGEFAI != 0)
		{
			GMMDDKGEFAI = FAGMGGJEEDO.GMMDDKGEFAI;
		}
		if (FAGMGGJEEDO.ELJDKKKMBPP != 0)
		{
			ELJDKKKMBPP = FAGMGGJEEDO.ELJDKKKMBPP;
		}
		if (FAGMGGJEEDO.AMCGBHHOHCN != null)
		{
			if (AMCGBHHOHCN == null)
			{
				AMCGBHHOHCN = new JHCFGJPMEPJ();
			}
			OMBPLMEOGJG.MergeFrom(FAGMGGJEEDO.OMBPLMEOGJG);
		}
		if (FAGMGGJEEDO.BNGIJKJJHPO != 0)
		{
			BNGIJKJJHPO = FAGMGGJEEDO.BNGIJKJJHPO;
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (NOHGNJGLCOI != 0)
		{
			num ^= NOHGNJGLCOI.GetHashCode();
		}
		if (ILDMKHGEDIP.Length != 0)
		{
			num ^= ILDMKHGEDIP.GetHashCode();
		}
		num ^= BAAFFGEDLBK.GetHashCode();
		if (HIDNOBNMJKH != 0)
		{
			num ^= HIDNOBNMJKH.GetHashCode();
		}
		if (CGLOBFDDGLJ.Length != 0)
		{
			num ^= CGLOBFDDGLJ.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LBMHDAOMMEB != null)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (CIBOJMJBJNJ != 0)
		{
			num ^= CIBOJMJBJNJ.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		if (EIDEBDPIJAA != 0)
		{
			num ^= EIDEBDPIJAA.GetHashCode();
		}
		if (KJNCKKDGAIF != 0)
		{
			num ^= KJNCKKDGAIF.GetHashCode();
		}
		if (GMMDDKGEFAI != 0)
		{
			num ^= GMMDDKGEFAI.GetHashCode();
		}
		if (ELJDKKKMBPP != 0)
		{
			num ^= ELJDKKKMBPP.GetHashCode();
		}
		if (AMCGBHHOHCN != null)
		{
			num ^= OMBPLMEOGJG.GetHashCode();
		}
		if (BNGIJKJJHPO != 0)
		{
			num ^= BNGIJKJJHPO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ALPALGELDNJ Clone()
	{
		return new ALPALGELDNJ(this);
	}
}
