using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HDPEHEPCJPD : FNJFJGIKAEC, IMessage<HDPEHEPCJPD>, IMessage, IEquatable<HDPEHEPCJPD>, IDeepCloneable<HDPEHEPCJPD>
{
	private static readonly MessageParser<HDPEHEPCJPD> MMNJJHHIGGP = new MessageParser<HDPEHEPCJPD>(() => new HDPEHEPCJPD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HFOEIADPFPG = 4;

	private string DBNFABEGFGN = "";

	public const int OMCECJLKAKA = 5;

	private static readonly FieldCodec<uint> APEPOACOIOE = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> AOJEBELKCGG = new RepeatedField<uint>();

	public const int GALCCCDJPOB = 6;

	private uint DAGAGGPJDOM;

	public const int ODOLINAMFIA = 7;

	private static readonly MapField<uint, uint>.Codec GMCDIEEBPNH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> KLFBOGNEFBM = new MapField<uint, uint>();

	public const int JCNLKOMMJIL = 8;

	private uint PJEKBOPKADI;

	public const int KDNDIOKOEIB = 9;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int AACDNFEHGJL = 10;

	private string ECEKBAEKIHO = "";

	public const int DBOJAKJEEDF = 11;

	private string LHDJKOOHCBO = "";

	public const int LDFBBKBOOGF = 12;

	private static readonly FieldCodec<uint> MFLDBGHAHJK = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> CKADPDCOPKD = new RepeatedField<uint>();

	public const int DABNGEADLLB = 13;

	private static readonly FieldCodec<uint> LLDDJKAILKI = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> PKFCEOCLDLK = new RepeatedField<uint>();

	public const int MGOBGABJPAH = 14;

	private uint ECDFHGINCPC;

	public const int DNHOFNANHPM = 15;

	private static readonly FieldCodec<uint> DLJDCNHEHJA = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> FNHDAMLOLPL = new RepeatedField<uint>();

	public const int OJDLDEEFHIE = 16;

	private uint PPKBLKPBJNB;

	public const int NKDNGMAKMMH = 17;

	private static readonly FieldCodec<double> MJFLFOOOIGJ = FieldCodec.ForDouble(138u);

	private readonly RepeatedField<double> NDOOCHAFNIN = new RepeatedField<double>();

	[DebuggerNonUserCode]
	public static MessageParser<HDPEHEPCJPD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyBedroomUnlockReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OAHHPBPBHIC
	{
		get
		{
			return DBNFABEGFGN;
		}
		set
		{
			DBNFABEGFGN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KLOAHFAOKCP => AOJEBELKCGG;

	[DebuggerNonUserCode]
	public uint OLGAEEDINHG
	{
		get
		{
			return DAGAGGPJDOM;
		}
		set
		{
			DAGAGGPJDOM = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NJOJPMADGME => KLFBOGNEFBM;

	[DebuggerNonUserCode]
	public uint IFMOHDAGFMB
	{
		get
		{
			return PJEKBOPKADI;
		}
		set
		{
			PJEKBOPKADI = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public string JGCIEGOBOBC
	{
		get
		{
			return ECEKBAEKIHO;
		}
		set
		{
			ECEKBAEKIHO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LJEELNECDJI
	{
		get
		{
			return LHDJKOOHCBO;
		}
		set
		{
			LHDJKOOHCBO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LMFECBEIPEO => CKADPDCOPKD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> IEMOEMLELCN => PKFCEOCLDLK;

	[DebuggerNonUserCode]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BPEGCNBKBBP => FNHDAMLOLPL;

	[DebuggerNonUserCode]
	public uint DAMPHEOKIEN
	{
		get
		{
			return PPKBLKPBJNB;
		}
		set
		{
			PPKBLKPBJNB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> CEIAPGOPCMI => NDOOCHAFNIN;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string KOEOHACHIOF => OAHHPBPBHIC;

	public RepeatedField<uint> ALIEKLKFKJL => KLOAHFAOKCP;

	public uint EKPDJGAPIPA => OLGAEEDINHG;

	public MapField<uint, uint> FNCPCBDIIOM => NJOJPMADGME;

	public uint NACIJHEKJAI => IFMOHDAGFMB;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public string JJNMKBFOFNL => JGCIEGOBOBC;

	public string JOABHHBCAIP => LJEELNECDJI;

	public RepeatedField<uint> BFIBADGAMAD => LMFECBEIPEO;

	public RepeatedField<uint> CEFIFEKCNNL => IEMOEMLELCN;

	public uint GOLBJICPKEE => LDGIGHCJCIM;

	public RepeatedField<uint> EHMIMCKGNEO => BPEGCNBKBBP;

	public uint LNCKHOIOCCK => DAMPHEOKIEN;

	public RepeatedField<double> KMPINPBJDKF => CEIAPGOPCMI;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HDPEHEPCJPD Clone()
	{
		return new HDPEHEPCJPD(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HDPEHEPCJPD FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (OAHHPBPBHIC != FAGMGGJEEDO.OAHHPBPBHIC)
		{
			return false;
		}
		if (!AOJEBELKCGG.Equals(FAGMGGJEEDO.AOJEBELKCGG))
		{
			return false;
		}
		if (OLGAEEDINHG != FAGMGGJEEDO.OLGAEEDINHG)
		{
			return false;
		}
		if (!NJOJPMADGME.Equals(FAGMGGJEEDO.NJOJPMADGME))
		{
			return false;
		}
		if (IFMOHDAGFMB != FAGMGGJEEDO.IFMOHDAGFMB)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (JGCIEGOBOBC != FAGMGGJEEDO.JGCIEGOBOBC)
		{
			return false;
		}
		if (LJEELNECDJI != FAGMGGJEEDO.LJEELNECDJI)
		{
			return false;
		}
		if (!CKADPDCOPKD.Equals(FAGMGGJEEDO.CKADPDCOPKD))
		{
			return false;
		}
		if (!PKFCEOCLDLK.Equals(FAGMGGJEEDO.PKFCEOCLDLK))
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (!FNHDAMLOLPL.Equals(FAGMGGJEEDO.FNHDAMLOLPL))
		{
			return false;
		}
		if (DAMPHEOKIEN != FAGMGGJEEDO.DAMPHEOKIEN)
		{
			return false;
		}
		if (!NDOOCHAFNIN.Equals(FAGMGGJEEDO.NDOOCHAFNIN))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HDPEHEPCJPD);
	}

	[DebuggerNonUserCode]
	public HDPEHEPCJPD(HDPEHEPCJPD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		DBNFABEGFGN = FAGMGGJEEDO.DBNFABEGFGN;
		AOJEBELKCGG = FAGMGGJEEDO.AOJEBELKCGG.Clone();
		DAGAGGPJDOM = FAGMGGJEEDO.DAGAGGPJDOM;
		KLFBOGNEFBM = FAGMGGJEEDO.KLFBOGNEFBM.Clone();
		PJEKBOPKADI = FAGMGGJEEDO.PJEKBOPKADI;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		ECEKBAEKIHO = FAGMGGJEEDO.ECEKBAEKIHO;
		LHDJKOOHCBO = FAGMGGJEEDO.LHDJKOOHCBO;
		CKADPDCOPKD = FAGMGGJEEDO.CKADPDCOPKD.Clone();
		PKFCEOCLDLK = FAGMGGJEEDO.PKFCEOCLDLK.Clone();
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		FNHDAMLOLPL = FAGMGGJEEDO.FNHDAMLOLPL.Clone();
		PPKBLKPBJNB = FAGMGGJEEDO.PPKBLKPBJNB;
		NDOOCHAFNIN = FAGMGGJEEDO.NDOOCHAFNIN.Clone();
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OAHHPBPBHIC);
		}
		num += AOJEBELKCGG.CalculateSize(APEPOACOIOE);
		if (OLGAEEDINHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OLGAEEDINHG);
		}
		num += KLFBOGNEFBM.CalculateSize(GMCDIEEBPNH);
		if (IFMOHDAGFMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IFMOHDAGFMB);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (JGCIEGOBOBC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JGCIEGOBOBC);
		}
		if (LJEELNECDJI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LJEELNECDJI);
		}
		num += CKADPDCOPKD.CalculateSize(MFLDBGHAHJK);
		num += PKFCEOCLDLK.CalculateSize(LLDDJKAILKI);
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		num += FNHDAMLOLPL.CalculateSize(DLJDCNHEHJA);
		if (DAMPHEOKIEN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DAMPHEOKIEN);
		}
		return num + NDOOCHAFNIN.CalculateSize(MJFLFOOOIGJ);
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
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 34u:
				OAHHPBPBHIC = NJLELAOLJLP.ReadString();
				break;
			case 40u:
			case 42u:
				AOJEBELKCGG.AddEntriesFrom(NJLELAOLJLP, APEPOACOIOE);
				break;
			case 48u:
				OLGAEEDINHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				KLFBOGNEFBM.AddEntriesFrom(NJLELAOLJLP, GMCDIEEBPNH);
				break;
			case 64u:
				IFMOHDAGFMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 82u:
				JGCIEGOBOBC = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				LJEELNECDJI = NJLELAOLJLP.ReadString();
				break;
			case 96u:
			case 98u:
				CKADPDCOPKD.AddEntriesFrom(NJLELAOLJLP, MFLDBGHAHJK);
				break;
			case 104u:
			case 106u:
				PKFCEOCLDLK.AddEntriesFrom(NJLELAOLJLP, LLDDJKAILKI);
				break;
			case 112u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
			case 122u:
				FNHDAMLOLPL.AddEntriesFrom(NJLELAOLJLP, DLJDCNHEHJA);
				break;
			case 128u:
				DAMPHEOKIEN = NJLELAOLJLP.ReadUInt32();
				break;
			case 137u:
			case 138u:
				NDOOCHAFNIN.AddEntriesFrom(NJLELAOLJLP, MJFLFOOOIGJ);
				break;
			}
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			num ^= OAHHPBPBHIC.GetHashCode();
		}
		num ^= AOJEBELKCGG.GetHashCode();
		if (OLGAEEDINHG != 0)
		{
			num ^= OLGAEEDINHG.GetHashCode();
		}
		num ^= NJOJPMADGME.GetHashCode();
		if (IFMOHDAGFMB != 0)
		{
			num ^= IFMOHDAGFMB.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (JGCIEGOBOBC.Length != 0)
		{
			num ^= JGCIEGOBOBC.GetHashCode();
		}
		if (LJEELNECDJI.Length != 0)
		{
			num ^= LJEELNECDJI.GetHashCode();
		}
		num ^= CKADPDCOPKD.GetHashCode();
		num ^= PKFCEOCLDLK.GetHashCode();
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		num ^= FNHDAMLOLPL.GetHashCode();
		if (DAMPHEOKIEN != 0)
		{
			num ^= DAMPHEOKIEN.GetHashCode();
		}
		return num ^ NDOOCHAFNIN.GetHashCode();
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
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(OAHHPBPBHIC);
		}
		AOJEBELKCGG.WriteTo(PIDKCNDGKEF, APEPOACOIOE);
		if (OLGAEEDINHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OLGAEEDINHG);
		}
		KLFBOGNEFBM.WriteTo(PIDKCNDGKEF, GMCDIEEBPNH);
		if (IFMOHDAGFMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IFMOHDAGFMB);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (JGCIEGOBOBC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(JGCIEGOBOBC);
		}
		if (LJEELNECDJI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(LJEELNECDJI);
		}
		CKADPDCOPKD.WriteTo(PIDKCNDGKEF, MFLDBGHAHJK);
		PKFCEOCLDLK.WriteTo(PIDKCNDGKEF, LLDDJKAILKI);
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		FNHDAMLOLPL.WriteTo(PIDKCNDGKEF, DLJDCNHEHJA);
		if (DAMPHEOKIEN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(DAMPHEOKIEN);
		}
		NDOOCHAFNIN.WriteTo(PIDKCNDGKEF, MJFLFOOOIGJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HDPEHEPCJPD FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.OAHHPBPBHIC.Length != 0)
		{
			OAHHPBPBHIC = FAGMGGJEEDO.OAHHPBPBHIC;
		}
		AOJEBELKCGG.Add(FAGMGGJEEDO.AOJEBELKCGG);
		if (FAGMGGJEEDO.OLGAEEDINHG != 0)
		{
			OLGAEEDINHG = FAGMGGJEEDO.OLGAEEDINHG;
		}
		KLFBOGNEFBM.Add(FAGMGGJEEDO.KLFBOGNEFBM);
		if (FAGMGGJEEDO.IFMOHDAGFMB != 0)
		{
			IFMOHDAGFMB = FAGMGGJEEDO.IFMOHDAGFMB;
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		if (FAGMGGJEEDO.JGCIEGOBOBC.Length != 0)
		{
			JGCIEGOBOBC = FAGMGGJEEDO.JGCIEGOBOBC;
		}
		if (FAGMGGJEEDO.LJEELNECDJI.Length != 0)
		{
			LJEELNECDJI = FAGMGGJEEDO.LJEELNECDJI;
		}
		CKADPDCOPKD.Add(FAGMGGJEEDO.CKADPDCOPKD);
		PKFCEOCLDLK.Add(FAGMGGJEEDO.PKFCEOCLDLK);
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		FNHDAMLOLPL.Add(FAGMGGJEEDO.FNHDAMLOLPL);
		if (FAGMGGJEEDO.DAMPHEOKIEN != 0)
		{
			DAMPHEOKIEN = FAGMGGJEEDO.DAMPHEOKIEN;
		}
		NDOOCHAFNIN.Add(FAGMGGJEEDO.NDOOCHAFNIN);
	}

	[DebuggerNonUserCode]
	public HDPEHEPCJPD()
	{
	}
}
