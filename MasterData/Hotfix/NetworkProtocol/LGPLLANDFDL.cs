using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LGPLLANDFDL : IMessage<LGPLLANDFDL>, IMessage, IEquatable<LGPLLANDFDL>, IDeepCloneable<LGPLLANDFDL>, IBufferMessage
{
	private static readonly MessageParser<LGPLLANDFDL> MMNJJHHIGGP = new MessageParser<LGPLLANDFDL>(() => new LGPLLANDFDL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HDIFBBIMPID = 1;

	private HICCBMLOGAL CAPOAECLENC;

	public const int EEJOBLJGMBJ = 2;

	private EKHEIDDEGML IKEBPBODCCO;

	public const int PFAGIKPDOPJ = 4;

	private static readonly MapField<uint, int>.Codec KELNMGPGAPE = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 34u);

	private readonly MapField<uint, int> OHGLDGGJENA = new MapField<uint, int>();

	public const int IDLIAIKILLO = 5;

	private uint FNIBPHFKLGI;

	public const int MLOEHMNJGPK = 6;

	private static readonly FieldCodec<EPABIIHHFGF> HGBCIINANKJ = FieldCodec.ForMessage(50u, EPABIIHHFGF.IDHIIDONIOL);

	private readonly RepeatedField<EPABIIHHFGF> ABKFCKBMMLO = new RepeatedField<EPABIIHHFGF>();

	public const int BFGCDAJGCPC = 7;

	private CBJEGDLDCPL NBELMGEMJFL;

	public const int LGJGELNAHAO = 8;

	private uint AEMNBBHHDLO;

	public const int EFGKJHGECAF = 9;

	private uint GNBCMJJPKAC;

	public const int MDBGLLLBJNA = 10;

	private static readonly MapField<uint, uint>.Codec IAABIPCFPPK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 82u);

	private readonly MapField<uint, uint> BOGOOKJACHD = new MapField<uint, uint>();

	public const int ANJGGCCDPIF = 11;

	private uint CFGECGPOJLL;

	public const int IDKCNBGPJEF = 12;

	private uint OPFDCABPOEI;

	public const int GNKBFDBKOBP = 13;

	private static readonly MapField<uint, bool>.Codec CKKIOEEPHAG = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 106u);

	private readonly MapField<uint, bool> GGEHBHAODEP = new MapField<uint, bool>();

	public const int JACEIHCAKCJ = 14;

	private bool MGCFLNHPHEB;

	public const int JDAIOHIDDPA = 15;

	private uint KCFGNELDEJI;

	public const int ILPJGILALLH = 16;

	private static readonly MapField<uint, uint>.Codec EPLKNDBCOAE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 130u);

	private readonly MapField<uint, uint> EODCDKADKIE = new MapField<uint, uint>();

	public const int DEECFEGHMEA = 17;

	private static readonly MapField<uint, uint>.Codec MGNJMCDJEAB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 138u);

	private readonly MapField<uint, uint> FDLJHFHDCFM = new MapField<uint, uint>();

	public const int HEEEDKHECDI = 18;

	private static readonly MapField<uint, DJKPNILDNGD>.Codec ICIIHOKGODM = new MapField<uint, DJKPNILDNGD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DJKPNILDNGD.IDHIIDONIOL), 146u);

	private readonly MapField<uint, DJKPNILDNGD> JOJNABCFFCM = new MapField<uint, DJKPNILDNGD>();

	public const int FENNECNKHPM = 19;

	private uint LEGHADPMAAN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LGPLLANDFDL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HICCBMLOGAL OIOILIFLDIO
	{
		get
		{
			return CAPOAECLENC;
		}
		set
		{
			CAPOAECLENC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKHEIDDEGML GKOCPPCFGLO
	{
		get
		{
			return IKEBPBODCCO;
		}
		set
		{
			IKEBPBODCCO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, int> ECLIPAKGIDO => OHGLDGGJENA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DHPMIIBLMME
	{
		get
		{
			return FNIBPHFKLGI;
		}
		set
		{
			FNIBPHFKLGI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EPABIIHHFGF> OJJPOBAHFOB => ABKFCKBMMLO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CBJEGDLDCPL ELGBPKEAACL
	{
		get
		{
			return NBELMGEMJFL;
		}
		set
		{
			NBELMGEMJFL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MGADBHKEPNK
	{
		get
		{
			return AEMNBBHHDLO;
		}
		set
		{
			AEMNBBHHDLO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DKDDJJLCECK
	{
		get
		{
			return GNBCMJJPKAC;
		}
		set
		{
			GNBCMJJPKAC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> JGGNNBMGFIO => BOGOOKJACHD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MOEGIPBGMNK
	{
		get
		{
			return CFGECGPOJLL;
		}
		set
		{
			CFGECGPOJLL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EDDHDADNLGG
	{
		get
		{
			return OPFDCABPOEI;
		}
		set
		{
			OPFDCABPOEI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> OPEILMDEOON => GGEHBHAODEP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HIBCMPLMEDA
	{
		get
		{
			return MGCFLNHPHEB;
		}
		set
		{
			MGCFLNHPHEB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NFAAMFLBCBL
	{
		get
		{
			return KCFGNELDEJI;
		}
		set
		{
			KCFGNELDEJI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> NGHHJJJGKPC => EODCDKADKIE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> AGGLMHPAHHP => FDLJHFHDCFM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, DJKPNILDNGD> CNJBNOGGPGO => JOJNABCFFCM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CLFBPNPIHAK
	{
		get
		{
			return LEGHADPMAAN;
		}
		set
		{
			LEGHADPMAAN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CAPOAECLENC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OIOILIFLDIO);
		}
		if (IKEBPBODCCO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GKOCPPCFGLO);
		}
		num += OHGLDGGJENA.CalculateSize(KELNMGPGAPE);
		if (DHPMIIBLMME != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHPMIIBLMME);
		}
		num += ABKFCKBMMLO.CalculateSize(HGBCIINANKJ);
		if (NBELMGEMJFL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ELGBPKEAACL);
		}
		if (MGADBHKEPNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGADBHKEPNK);
		}
		if (DKDDJJLCECK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DKDDJJLCECK);
		}
		num += BOGOOKJACHD.CalculateSize(IAABIPCFPPK);
		if (MOEGIPBGMNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOEGIPBGMNK);
		}
		if (EDDHDADNLGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDDHDADNLGG);
		}
		num += GGEHBHAODEP.CalculateSize(CKKIOEEPHAG);
		if (HIBCMPLMEDA)
		{
			num += 2;
		}
		if (NFAAMFLBCBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFAAMFLBCBL);
		}
		num += EODCDKADKIE.CalculateSize(EPLKNDBCOAE);
		num += FDLJHFHDCFM.CalculateSize(MGNJMCDJEAB);
		num += JOJNABCFFCM.CalculateSize(ICIIHOKGODM);
		if (CLFBPNPIHAK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CLFBPNPIHAK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				if (CAPOAECLENC == null)
				{
					OIOILIFLDIO = new HICCBMLOGAL();
				}
				NJLELAOLJLP.ReadMessage(OIOILIFLDIO);
				break;
			case 18u:
				if (IKEBPBODCCO == null)
				{
					GKOCPPCFGLO = new EKHEIDDEGML();
				}
				NJLELAOLJLP.ReadMessage(GKOCPPCFGLO);
				break;
			case 34u:
				OHGLDGGJENA.AddEntriesFrom(ref NJLELAOLJLP, KELNMGPGAPE);
				break;
			case 40u:
				DHPMIIBLMME = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				ABKFCKBMMLO.AddEntriesFrom(ref NJLELAOLJLP, HGBCIINANKJ);
				break;
			case 58u:
				if (NBELMGEMJFL == null)
				{
					ELGBPKEAACL = new CBJEGDLDCPL();
				}
				NJLELAOLJLP.ReadMessage(ELGBPKEAACL);
				break;
			case 64u:
				MGADBHKEPNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				DKDDJJLCECK = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				BOGOOKJACHD.AddEntriesFrom(ref NJLELAOLJLP, IAABIPCFPPK);
				break;
			case 88u:
				MOEGIPBGMNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				EDDHDADNLGG = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				GGEHBHAODEP.AddEntriesFrom(ref NJLELAOLJLP, CKKIOEEPHAG);
				break;
			case 112u:
				HIBCMPLMEDA = NJLELAOLJLP.ReadBool();
				break;
			case 120u:
				NFAAMFLBCBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 130u:
				EODCDKADKIE.AddEntriesFrom(ref NJLELAOLJLP, EPLKNDBCOAE);
				break;
			case 138u:
				FDLJHFHDCFM.AddEntriesFrom(ref NJLELAOLJLP, MGNJMCDJEAB);
				break;
			case 146u:
				JOJNABCFFCM.AddEntriesFrom(ref NJLELAOLJLP, ICIIHOKGODM);
				break;
			case 152u:
				CLFBPNPIHAK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LGPLLANDFDL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CAPOAECLENC != null)
		{
			num ^= OIOILIFLDIO.GetHashCode();
		}
		if (IKEBPBODCCO != null)
		{
			num ^= GKOCPPCFGLO.GetHashCode();
		}
		num ^= ECLIPAKGIDO.GetHashCode();
		if (DHPMIIBLMME != 0)
		{
			num ^= DHPMIIBLMME.GetHashCode();
		}
		num ^= ABKFCKBMMLO.GetHashCode();
		if (NBELMGEMJFL != null)
		{
			num ^= ELGBPKEAACL.GetHashCode();
		}
		if (MGADBHKEPNK != 0)
		{
			num ^= MGADBHKEPNK.GetHashCode();
		}
		if (DKDDJJLCECK != 0)
		{
			num ^= DKDDJJLCECK.GetHashCode();
		}
		num ^= JGGNNBMGFIO.GetHashCode();
		if (MOEGIPBGMNK != 0)
		{
			num ^= MOEGIPBGMNK.GetHashCode();
		}
		if (EDDHDADNLGG != 0)
		{
			num ^= EDDHDADNLGG.GetHashCode();
		}
		num ^= OPEILMDEOON.GetHashCode();
		if (HIBCMPLMEDA)
		{
			num ^= HIBCMPLMEDA.GetHashCode();
		}
		if (NFAAMFLBCBL != 0)
		{
			num ^= NFAAMFLBCBL.GetHashCode();
		}
		num ^= NGHHJJJGKPC.GetHashCode();
		num ^= AGGLMHPAHHP.GetHashCode();
		num ^= CNJBNOGGPGO.GetHashCode();
		if (CLFBPNPIHAK != 0)
		{
			num ^= CLFBPNPIHAK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LGPLLANDFDL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LGPLLANDFDL Clone()
	{
		return new LGPLLANDFDL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LGPLLANDFDL(LGPLLANDFDL FAGMGGJEEDO)
		: this()
	{
		CAPOAECLENC = ((FAGMGGJEEDO.CAPOAECLENC != null) ? FAGMGGJEEDO.CAPOAECLENC.Clone() : null);
		IKEBPBODCCO = ((FAGMGGJEEDO.IKEBPBODCCO != null) ? FAGMGGJEEDO.IKEBPBODCCO.Clone() : null);
		OHGLDGGJENA = FAGMGGJEEDO.OHGLDGGJENA.Clone();
		FNIBPHFKLGI = FAGMGGJEEDO.FNIBPHFKLGI;
		ABKFCKBMMLO = FAGMGGJEEDO.ABKFCKBMMLO.Clone();
		NBELMGEMJFL = ((FAGMGGJEEDO.NBELMGEMJFL != null) ? FAGMGGJEEDO.NBELMGEMJFL.Clone() : null);
		AEMNBBHHDLO = FAGMGGJEEDO.AEMNBBHHDLO;
		GNBCMJJPKAC = FAGMGGJEEDO.GNBCMJJPKAC;
		BOGOOKJACHD = FAGMGGJEEDO.BOGOOKJACHD.Clone();
		CFGECGPOJLL = FAGMGGJEEDO.CFGECGPOJLL;
		OPFDCABPOEI = FAGMGGJEEDO.OPFDCABPOEI;
		GGEHBHAODEP = FAGMGGJEEDO.GGEHBHAODEP.Clone();
		MGCFLNHPHEB = FAGMGGJEEDO.MGCFLNHPHEB;
		KCFGNELDEJI = FAGMGGJEEDO.KCFGNELDEJI;
		EODCDKADKIE = FAGMGGJEEDO.EODCDKADKIE.Clone();
		FDLJHFHDCFM = FAGMGGJEEDO.FDLJHFHDCFM.Clone();
		JOJNABCFFCM = FAGMGGJEEDO.JOJNABCFFCM.Clone();
		LEGHADPMAAN = FAGMGGJEEDO.LEGHADPMAAN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LGPLLANDFDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CAPOAECLENC != null)
		{
			if (CAPOAECLENC == null)
			{
				OIOILIFLDIO = new HICCBMLOGAL();
			}
			OIOILIFLDIO.MergeFrom(FAGMGGJEEDO.OIOILIFLDIO);
		}
		if (FAGMGGJEEDO.IKEBPBODCCO != null)
		{
			if (IKEBPBODCCO == null)
			{
				GKOCPPCFGLO = new EKHEIDDEGML();
			}
			GKOCPPCFGLO.MergeFrom(FAGMGGJEEDO.GKOCPPCFGLO);
		}
		OHGLDGGJENA.Add(FAGMGGJEEDO.OHGLDGGJENA);
		if (FAGMGGJEEDO.DHPMIIBLMME != 0)
		{
			DHPMIIBLMME = FAGMGGJEEDO.DHPMIIBLMME;
		}
		ABKFCKBMMLO.Add(FAGMGGJEEDO.ABKFCKBMMLO);
		if (FAGMGGJEEDO.NBELMGEMJFL != null)
		{
			if (NBELMGEMJFL == null)
			{
				ELGBPKEAACL = new CBJEGDLDCPL();
			}
			ELGBPKEAACL.MergeFrom(FAGMGGJEEDO.ELGBPKEAACL);
		}
		if (FAGMGGJEEDO.MGADBHKEPNK != 0)
		{
			MGADBHKEPNK = FAGMGGJEEDO.MGADBHKEPNK;
		}
		if (FAGMGGJEEDO.DKDDJJLCECK != 0)
		{
			DKDDJJLCECK = FAGMGGJEEDO.DKDDJJLCECK;
		}
		BOGOOKJACHD.Add(FAGMGGJEEDO.BOGOOKJACHD);
		if (FAGMGGJEEDO.MOEGIPBGMNK != 0)
		{
			MOEGIPBGMNK = FAGMGGJEEDO.MOEGIPBGMNK;
		}
		if (FAGMGGJEEDO.EDDHDADNLGG != 0)
		{
			EDDHDADNLGG = FAGMGGJEEDO.EDDHDADNLGG;
		}
		GGEHBHAODEP.Add(FAGMGGJEEDO.GGEHBHAODEP);
		if (FAGMGGJEEDO.HIBCMPLMEDA)
		{
			HIBCMPLMEDA = FAGMGGJEEDO.HIBCMPLMEDA;
		}
		if (FAGMGGJEEDO.NFAAMFLBCBL != 0)
		{
			NFAAMFLBCBL = FAGMGGJEEDO.NFAAMFLBCBL;
		}
		EODCDKADKIE.Add(FAGMGGJEEDO.EODCDKADKIE);
		FDLJHFHDCFM.Add(FAGMGGJEEDO.FDLJHFHDCFM);
		JOJNABCFFCM.Add(FAGMGGJEEDO.JOJNABCFFCM);
		if (FAGMGGJEEDO.CLFBPNPIHAK != 0)
		{
			CLFBPNPIHAK = FAGMGGJEEDO.CLFBPNPIHAK;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LGPLLANDFDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(OIOILIFLDIO, FAGMGGJEEDO.OIOILIFLDIO))
		{
			return false;
		}
		if (!object.Equals(GKOCPPCFGLO, FAGMGGJEEDO.GKOCPPCFGLO))
		{
			return false;
		}
		if (!ECLIPAKGIDO.Equals(FAGMGGJEEDO.ECLIPAKGIDO))
		{
			return false;
		}
		if (DHPMIIBLMME != FAGMGGJEEDO.DHPMIIBLMME)
		{
			return false;
		}
		if (!ABKFCKBMMLO.Equals(FAGMGGJEEDO.ABKFCKBMMLO))
		{
			return false;
		}
		if (!object.Equals(ELGBPKEAACL, FAGMGGJEEDO.ELGBPKEAACL))
		{
			return false;
		}
		if (MGADBHKEPNK != FAGMGGJEEDO.MGADBHKEPNK)
		{
			return false;
		}
		if (DKDDJJLCECK != FAGMGGJEEDO.DKDDJJLCECK)
		{
			return false;
		}
		if (!JGGNNBMGFIO.Equals(FAGMGGJEEDO.JGGNNBMGFIO))
		{
			return false;
		}
		if (MOEGIPBGMNK != FAGMGGJEEDO.MOEGIPBGMNK)
		{
			return false;
		}
		if (EDDHDADNLGG != FAGMGGJEEDO.EDDHDADNLGG)
		{
			return false;
		}
		if (!OPEILMDEOON.Equals(FAGMGGJEEDO.OPEILMDEOON))
		{
			return false;
		}
		if (HIBCMPLMEDA != FAGMGGJEEDO.HIBCMPLMEDA)
		{
			return false;
		}
		if (NFAAMFLBCBL != FAGMGGJEEDO.NFAAMFLBCBL)
		{
			return false;
		}
		if (!NGHHJJJGKPC.Equals(FAGMGGJEEDO.NGHHJJJGKPC))
		{
			return false;
		}
		if (!AGGLMHPAHHP.Equals(FAGMGGJEEDO.AGGLMHPAHHP))
		{
			return false;
		}
		if (!CNJBNOGGPGO.Equals(FAGMGGJEEDO.CNJBNOGGPGO))
		{
			return false;
		}
		if (CLFBPNPIHAK != FAGMGGJEEDO.CLFBPNPIHAK)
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CAPOAECLENC != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(OIOILIFLDIO);
		}
		if (IKEBPBODCCO != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GKOCPPCFGLO);
		}
		OHGLDGGJENA.WriteTo(ref PIDKCNDGKEF, KELNMGPGAPE);
		if (DHPMIIBLMME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DHPMIIBLMME);
		}
		ABKFCKBMMLO.WriteTo(ref PIDKCNDGKEF, HGBCIINANKJ);
		if (NBELMGEMJFL != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(ELGBPKEAACL);
		}
		if (MGADBHKEPNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(MGADBHKEPNK);
		}
		if (DKDDJJLCECK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DKDDJJLCECK);
		}
		BOGOOKJACHD.WriteTo(ref PIDKCNDGKEF, IAABIPCFPPK);
		if (MOEGIPBGMNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(MOEGIPBGMNK);
		}
		if (EDDHDADNLGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(EDDHDADNLGG);
		}
		GGEHBHAODEP.WriteTo(ref PIDKCNDGKEF, CKKIOEEPHAG);
		if (HIBCMPLMEDA)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteBool(HIBCMPLMEDA);
		}
		if (NFAAMFLBCBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(NFAAMFLBCBL);
		}
		EODCDKADKIE.WriteTo(ref PIDKCNDGKEF, EPLKNDBCOAE);
		FDLJHFHDCFM.WriteTo(ref PIDKCNDGKEF, MGNJMCDJEAB);
		JOJNABCFFCM.WriteTo(ref PIDKCNDGKEF, ICIIHOKGODM);
		if (CLFBPNPIHAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(CLFBPNPIHAK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
