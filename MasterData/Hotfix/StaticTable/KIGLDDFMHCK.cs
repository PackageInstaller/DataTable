using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KIGLDDFMHCK : FNJFJGIKAEC, IMessage<KIGLDDFMHCK>, IMessage, IEquatable<KIGLDDFMHCK>, IDeepCloneable<KIGLDDFMHCK>
{
	private static readonly MessageParser<KIGLDDFMHCK> MMNJJHHIGGP = new MessageParser<KIGLDDFMHCK>(() => new KIGLDDFMHCK());

	public const int DILCGKACHBH = 1;

	private uint BJIBPLMMNJN;

	public const int DCMNMKEPDHA = 2;

	private uint FBJBPKMOPCJ;

	public const int GHGOMHCNCFH = 3;

	private uint MNFDJHBHHKN;

	public const int APIHJHGDHDH = 4;

	private uint OPMPIKAENHI;

	public const int FOPCOIICHEK = 5;

	private uint PPGFHGLIKOG;

	public const int HPHMNPFBOIO = 6;

	private uint NKNEABDIMFH;

	public const int NLMHINBOMDH = 7;

	private uint MPAJCLECOJG;

	public const int AMOPOHIBPPL = 8;

	private static readonly MapField<uint, uint>.Codec MFHEHDMGBDN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 66u);

	private readonly MapField<uint, uint> BNONJJOLGMC = new MapField<uint, uint>();

	public const int KMBJHIEKJJO = 9;

	private uint ENFMADIOCAK;

	public const int KKBMPNNNAEG = 10;

	private uint PANDDGMBGOB;

	public const int KJIGEIEDHPK = 11;

	private uint AIDLLFENHFK;

	public const int DMGMLILLNHI = 12;

	private uint FELOACDEBAJ;

	public const int MHNMPFHJAAD = 13;

	private uint EAFJGEMJKOD;

	public const int LNOPOIFPCOI = 14;

	private string NOOHDCAHJKF = "";

	public const int LADOJKBDPCJ = 15;

	private static readonly MapField<uint, uint>.Codec KMFEJHBJMDK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 122u);

	private readonly MapField<uint, uint> MNPJENGOIDJ = new MapField<uint, uint>();

	public const int NKCIFPMAPDA = 16;

	private uint JHACDGDIAKH;

	[DebuggerNonUserCode]
	public static MessageParser<KIGLDDFMHCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPlantingConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NBELKLGAAKI
	{
		get
		{
			return BJIBPLMMNJN;
		}
		set
		{
			BJIBPLMMNJN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DALMMAMLDCE
	{
		get
		{
			return FBJBPKMOPCJ;
		}
		set
		{
			FBJBPKMOPCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DIIGEGJKMMD
	{
		get
		{
			return MNFDJHBHHKN;
		}
		set
		{
			MNFDJHBHHKN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KGAGJBEKINM
	{
		get
		{
			return OPMPIKAENHI;
		}
		set
		{
			OPMPIKAENHI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AEFPKEOHABK
	{
		get
		{
			return PPGFHGLIKOG;
		}
		set
		{
			PPGFHGLIKOG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HOMMKGDJJHJ
	{
		get
		{
			return NKNEABDIMFH;
		}
		set
		{
			NKNEABDIMFH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HCPMKMIFFOC
	{
		get
		{
			return MPAJCLECOJG;
		}
		set
		{
			MPAJCLECOJG = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> MAFNLLCHILM => BNONJJOLGMC;

	[DebuggerNonUserCode]
	public uint LOOPJBFBEEC
	{
		get
		{
			return ENFMADIOCAK;
		}
		set
		{
			ENFMADIOCAK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ACPDFBBIGCC
	{
		get
		{
			return PANDDGMBGOB;
		}
		set
		{
			PANDDGMBGOB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NIKNOIOPIFK
	{
		get
		{
			return AIDLLFENHFK;
		}
		set
		{
			AIDLLFENHFK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KICNOAFPDDO
	{
		get
		{
			return FELOACDEBAJ;
		}
		set
		{
			FELOACDEBAJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HNGIOCOGMBJ
	{
		get
		{
			return EAFJGEMJKOD;
		}
		set
		{
			EAFJGEMJKOD = value;
		}
	}

	[DebuggerNonUserCode]
	public string IJFNMDDKJLC
	{
		get
		{
			return NOOHDCAHJKF;
		}
		set
		{
			NOOHDCAHJKF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> FPFLOIBFAJN => MNPJENGOIDJ;

	[DebuggerNonUserCode]
	public uint HGAOPOAPOPB
	{
		get
		{
			return JHACDGDIAKH;
		}
		set
		{
			JHACDGDIAKH = value;
		}
	}

	public override long GetID()
	{
		return 0L;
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
				NBELKLGAAKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DALMMAMLDCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DIIGEGJKMMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KGAGJBEKINM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				AEFPKEOHABK = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HOMMKGDJJHJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				HCPMKMIFFOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				BNONJJOLGMC.AddEntriesFrom(NJLELAOLJLP, MFHEHDMGBDN);
				break;
			case 72u:
				LOOPJBFBEEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				ACPDFBBIGCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				NIKNOIOPIFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				KICNOAFPDDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				HNGIOCOGMBJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
				IJFNMDDKJLC = NJLELAOLJLP.ReadString();
				break;
			case 122u:
				MNPJENGOIDJ.AddEntriesFrom(NJLELAOLJLP, KMFEJHBJMDK);
				break;
			case 128u:
				HGAOPOAPOPB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KIGLDDFMHCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NBELKLGAAKI != FAGMGGJEEDO.NBELKLGAAKI)
		{
			return false;
		}
		if (DALMMAMLDCE != FAGMGGJEEDO.DALMMAMLDCE)
		{
			return false;
		}
		if (DIIGEGJKMMD != FAGMGGJEEDO.DIIGEGJKMMD)
		{
			return false;
		}
		if (KGAGJBEKINM != FAGMGGJEEDO.KGAGJBEKINM)
		{
			return false;
		}
		if (AEFPKEOHABK != FAGMGGJEEDO.AEFPKEOHABK)
		{
			return false;
		}
		if (HOMMKGDJJHJ != FAGMGGJEEDO.HOMMKGDJJHJ)
		{
			return false;
		}
		if (HCPMKMIFFOC != FAGMGGJEEDO.HCPMKMIFFOC)
		{
			return false;
		}
		if (!MAFNLLCHILM.Equals(FAGMGGJEEDO.MAFNLLCHILM))
		{
			return false;
		}
		if (LOOPJBFBEEC != FAGMGGJEEDO.LOOPJBFBEEC)
		{
			return false;
		}
		if (ACPDFBBIGCC != FAGMGGJEEDO.ACPDFBBIGCC)
		{
			return false;
		}
		if (NIKNOIOPIFK != FAGMGGJEEDO.NIKNOIOPIFK)
		{
			return false;
		}
		if (KICNOAFPDDO != FAGMGGJEEDO.KICNOAFPDDO)
		{
			return false;
		}
		if (HNGIOCOGMBJ != FAGMGGJEEDO.HNGIOCOGMBJ)
		{
			return false;
		}
		if (IJFNMDDKJLC != FAGMGGJEEDO.IJFNMDDKJLC)
		{
			return false;
		}
		if (!FPFLOIBFAJN.Equals(FAGMGGJEEDO.FPFLOIBFAJN))
		{
			return false;
		}
		if (HGAOPOAPOPB != FAGMGGJEEDO.HGAOPOAPOPB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KIGLDDFMHCK Clone()
	{
		return new KIGLDDFMHCK(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NBELKLGAAKI != 0)
		{
			num ^= NBELKLGAAKI.GetHashCode();
		}
		if (DALMMAMLDCE != 0)
		{
			num ^= DALMMAMLDCE.GetHashCode();
		}
		if (DIIGEGJKMMD != 0)
		{
			num ^= DIIGEGJKMMD.GetHashCode();
		}
		if (KGAGJBEKINM != 0)
		{
			num ^= KGAGJBEKINM.GetHashCode();
		}
		if (AEFPKEOHABK != 0)
		{
			num ^= AEFPKEOHABK.GetHashCode();
		}
		if (HOMMKGDJJHJ != 0)
		{
			num ^= HOMMKGDJJHJ.GetHashCode();
		}
		if (HCPMKMIFFOC != 0)
		{
			num ^= HCPMKMIFFOC.GetHashCode();
		}
		num ^= MAFNLLCHILM.GetHashCode();
		if (LOOPJBFBEEC != 0)
		{
			num ^= LOOPJBFBEEC.GetHashCode();
		}
		if (ACPDFBBIGCC != 0)
		{
			num ^= ACPDFBBIGCC.GetHashCode();
		}
		if (NIKNOIOPIFK != 0)
		{
			num ^= NIKNOIOPIFK.GetHashCode();
		}
		if (KICNOAFPDDO != 0)
		{
			num ^= KICNOAFPDDO.GetHashCode();
		}
		if (HNGIOCOGMBJ != 0)
		{
			num ^= HNGIOCOGMBJ.GetHashCode();
		}
		if (IJFNMDDKJLC.Length != 0)
		{
			num ^= IJFNMDDKJLC.GetHashCode();
		}
		num ^= FPFLOIBFAJN.GetHashCode();
		if (HGAOPOAPOPB != 0)
		{
			num ^= HGAOPOAPOPB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NBELKLGAAKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NBELKLGAAKI);
		}
		if (DALMMAMLDCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DALMMAMLDCE);
		}
		if (DIIGEGJKMMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIIGEGJKMMD);
		}
		if (KGAGJBEKINM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KGAGJBEKINM);
		}
		if (AEFPKEOHABK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEFPKEOHABK);
		}
		if (HOMMKGDJJHJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOMMKGDJJHJ);
		}
		if (HCPMKMIFFOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HCPMKMIFFOC);
		}
		num += BNONJJOLGMC.CalculateSize(MFHEHDMGBDN);
		if (LOOPJBFBEEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LOOPJBFBEEC);
		}
		if (ACPDFBBIGCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACPDFBBIGCC);
		}
		if (NIKNOIOPIFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIKNOIOPIFK);
		}
		if (KICNOAFPDDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KICNOAFPDDO);
		}
		if (HNGIOCOGMBJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HNGIOCOGMBJ);
		}
		if (IJFNMDDKJLC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IJFNMDDKJLC);
		}
		num += MNPJENGOIDJ.CalculateSize(KMFEJHBJMDK);
		if (HGAOPOAPOPB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HGAOPOAPOPB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KIGLDDFMHCK(KIGLDDFMHCK FAGMGGJEEDO)
		: this()
	{
		BJIBPLMMNJN = FAGMGGJEEDO.BJIBPLMMNJN;
		FBJBPKMOPCJ = FAGMGGJEEDO.FBJBPKMOPCJ;
		MNFDJHBHHKN = FAGMGGJEEDO.MNFDJHBHHKN;
		OPMPIKAENHI = FAGMGGJEEDO.OPMPIKAENHI;
		PPGFHGLIKOG = FAGMGGJEEDO.PPGFHGLIKOG;
		NKNEABDIMFH = FAGMGGJEEDO.NKNEABDIMFH;
		MPAJCLECOJG = FAGMGGJEEDO.MPAJCLECOJG;
		BNONJJOLGMC = FAGMGGJEEDO.BNONJJOLGMC.Clone();
		ENFMADIOCAK = FAGMGGJEEDO.ENFMADIOCAK;
		PANDDGMBGOB = FAGMGGJEEDO.PANDDGMBGOB;
		AIDLLFENHFK = FAGMGGJEEDO.AIDLLFENHFK;
		FELOACDEBAJ = FAGMGGJEEDO.FELOACDEBAJ;
		EAFJGEMJKOD = FAGMGGJEEDO.EAFJGEMJKOD;
		NOOHDCAHJKF = FAGMGGJEEDO.NOOHDCAHJKF;
		MNPJENGOIDJ = FAGMGGJEEDO.MNPJENGOIDJ.Clone();
		JHACDGDIAKH = FAGMGGJEEDO.JHACDGDIAKH;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KIGLDDFMHCK);
	}

	[DebuggerNonUserCode]
	public KIGLDDFMHCK()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NBELKLGAAKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NBELKLGAAKI);
		}
		if (DALMMAMLDCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DALMMAMLDCE);
		}
		if (DIIGEGJKMMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DIIGEGJKMMD);
		}
		if (KGAGJBEKINM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KGAGJBEKINM);
		}
		if (AEFPKEOHABK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(AEFPKEOHABK);
		}
		if (HOMMKGDJJHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HOMMKGDJJHJ);
		}
		if (HCPMKMIFFOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HCPMKMIFFOC);
		}
		BNONJJOLGMC.WriteTo(PIDKCNDGKEF, MFHEHDMGBDN);
		if (LOOPJBFBEEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(LOOPJBFBEEC);
		}
		if (ACPDFBBIGCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(ACPDFBBIGCC);
		}
		if (NIKNOIOPIFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(NIKNOIOPIFK);
		}
		if (KICNOAFPDDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(KICNOAFPDDO);
		}
		if (HNGIOCOGMBJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(HNGIOCOGMBJ);
		}
		if (IJFNMDDKJLC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(IJFNMDDKJLC);
		}
		MNPJENGOIDJ.WriteTo(PIDKCNDGKEF, KMFEJHBJMDK);
		if (HGAOPOAPOPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(HGAOPOAPOPB);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KIGLDDFMHCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NBELKLGAAKI != 0)
			{
				NBELKLGAAKI = FAGMGGJEEDO.NBELKLGAAKI;
			}
			if (FAGMGGJEEDO.DALMMAMLDCE != 0)
			{
				DALMMAMLDCE = FAGMGGJEEDO.DALMMAMLDCE;
			}
			if (FAGMGGJEEDO.DIIGEGJKMMD != 0)
			{
				DIIGEGJKMMD = FAGMGGJEEDO.DIIGEGJKMMD;
			}
			if (FAGMGGJEEDO.KGAGJBEKINM != 0)
			{
				KGAGJBEKINM = FAGMGGJEEDO.KGAGJBEKINM;
			}
			if (FAGMGGJEEDO.AEFPKEOHABK != 0)
			{
				AEFPKEOHABK = FAGMGGJEEDO.AEFPKEOHABK;
			}
			if (FAGMGGJEEDO.HOMMKGDJJHJ != 0)
			{
				HOMMKGDJJHJ = FAGMGGJEEDO.HOMMKGDJJHJ;
			}
			if (FAGMGGJEEDO.HCPMKMIFFOC != 0)
			{
				HCPMKMIFFOC = FAGMGGJEEDO.HCPMKMIFFOC;
			}
			BNONJJOLGMC.Add(FAGMGGJEEDO.BNONJJOLGMC);
			if (FAGMGGJEEDO.LOOPJBFBEEC != 0)
			{
				LOOPJBFBEEC = FAGMGGJEEDO.LOOPJBFBEEC;
			}
			if (FAGMGGJEEDO.ACPDFBBIGCC != 0)
			{
				ACPDFBBIGCC = FAGMGGJEEDO.ACPDFBBIGCC;
			}
			if (FAGMGGJEEDO.NIKNOIOPIFK != 0)
			{
				NIKNOIOPIFK = FAGMGGJEEDO.NIKNOIOPIFK;
			}
			if (FAGMGGJEEDO.KICNOAFPDDO != 0)
			{
				KICNOAFPDDO = FAGMGGJEEDO.KICNOAFPDDO;
			}
			if (FAGMGGJEEDO.HNGIOCOGMBJ != 0)
			{
				HNGIOCOGMBJ = FAGMGGJEEDO.HNGIOCOGMBJ;
			}
			if (FAGMGGJEEDO.IJFNMDDKJLC.Length != 0)
			{
				IJFNMDDKJLC = FAGMGGJEEDO.IJFNMDDKJLC;
			}
			MNPJENGOIDJ.Add(FAGMGGJEEDO.MNPJENGOIDJ);
			if (FAGMGGJEEDO.HGAOPOAPOPB != 0)
			{
				HGAOPOAPOPB = FAGMGGJEEDO.HGAOPOAPOPB;
			}
		}
	}
}
