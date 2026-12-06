using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ILINCGEDCCO : FNJFJGIKAEC, IMessage<ILINCGEDCCO>, IMessage, IEquatable<ILINCGEDCCO>, IDeepCloneable<ILINCGEDCCO>
{
	private static readonly MessageParser<ILINCGEDCCO> MMNJJHHIGGP = new MessageParser<ILINCGEDCCO>(() => new ILINCGEDCCO());

	public const int BAAJGPILNCH = 1;

	private uint MJDJLFIDMBP;

	public const int HLGAGHIPPCL = 2;

	private uint OCBBKIHMJFH;

	public const int BOMOMDNPKJA = 3;

	private uint FIMIDEKKMHP;

	public const int EPJIHFJAAKF = 4;

	private string BOEFCHLDKPG = "";

	public const int PCPHKAAOKBL = 5;

	private string FKPJNALMLOG = "";

	public const int NOLDOIKHFID = 6;

	private uint KEKFOLJGBCJ;

	public const int BNCHOMGHMLI = 7;

	private string MHMFDALAAFK = "";

	public const int PHBDFAANLBD = 8;

	private uint EDKMLBFBONG;

	public const int AHPBMPHMDJL = 9;

	private uint NPDDLOCJCMO;

	public const int KAABHHPOINM = 10;

	private uint ELBNMLEOHDD;

	public const int CAIKLIHBDCJ = 11;

	private uint ICONIBGNEBN;

	public const int ACJLAKJBBOP = 12;

	private static readonly MapField<uint, uint>.Codec OHONFGCMENA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 98u);

	private readonly MapField<uint, uint> BOJFPCNAACE = new MapField<uint, uint>();

	public const int FPKPFDJHMEM = 13;

	private uint INOGCNOFAJP;

	public const int EPCMLPEEIDF = 14;

	private uint ELHILEALPAE;

	public const int ONJIIGNFBHK = 15;

	private uint EPLAEKEDKHA;

	[DebuggerNonUserCode]
	public static MessageParser<ILINCGEDCCO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2ParamReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FNLOAIOBFKJ
	{
		get
		{
			return MJDJLFIDMBP;
		}
		set
		{
			MJDJLFIDMBP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NEOOJHBPGCN
	{
		get
		{
			return OCBBKIHMJFH;
		}
		set
		{
			OCBBKIHMJFH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HEAHIMPLKFB
	{
		get
		{
			return FIMIDEKKMHP;
		}
		set
		{
			FIMIDEKKMHP = value;
		}
	}

	[DebuggerNonUserCode]
	public string DFFNLNLKALD
	{
		get
		{
			return BOEFCHLDKPG;
		}
		set
		{
			BOEFCHLDKPG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HGCCHMLNCMO
	{
		get
		{
			return FKPJNALMLOG;
		}
		set
		{
			FKPJNALMLOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EDALPOLGGAE
	{
		get
		{
			return KEKFOLJGBCJ;
		}
		set
		{
			KEKFOLJGBCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string JDKPDAMNLLG
	{
		get
		{
			return MHMFDALAAFK;
		}
		set
		{
			MHMFDALAAFK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KGEPCACAAFB
	{
		get
		{
			return EDKMLBFBONG;
		}
		set
		{
			EDKMLBFBONG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EKMLBGPKBFK
	{
		get
		{
			return NPDDLOCJCMO;
		}
		set
		{
			NPDDLOCJCMO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AAKGPFLNOLE
	{
		get
		{
			return ELBNMLEOHDD;
		}
		set
		{
			ELBNMLEOHDD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AEMJIOGCEJM
	{
		get
		{
			return ICONIBGNEBN;
		}
		set
		{
			ICONIBGNEBN = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> GEDELEIGCHC => BOJFPCNAACE;

	[DebuggerNonUserCode]
	public uint FIMLOOAKJCK
	{
		get
		{
			return INOGCNOFAJP;
		}
		set
		{
			INOGCNOFAJP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NDCDONMJJKL
	{
		get
		{
			return ELHILEALPAE;
		}
		set
		{
			ELHILEALPAE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ELANGBPKAEN
	{
		get
		{
			return EPLAEKEDKHA;
		}
		set
		{
			EPLAEKEDKHA = value;
		}
	}

	public override long GetID()
	{
		return 0L;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FNLOAIOBFKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FNLOAIOBFKJ);
		}
		if (NEOOJHBPGCN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NEOOJHBPGCN);
		}
		if (HEAHIMPLKFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HEAHIMPLKFB);
		}
		if (DFFNLNLKALD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(DFFNLNLKALD);
		}
		if (HGCCHMLNCMO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(HGCCHMLNCMO);
		}
		if (EDALPOLGGAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(EDALPOLGGAE);
		}
		if (JDKPDAMNLLG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(JDKPDAMNLLG);
		}
		if (KGEPCACAAFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KGEPCACAAFB);
		}
		if (EKMLBGPKBFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(EKMLBGPKBFK);
		}
		if (AAKGPFLNOLE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(AAKGPFLNOLE);
		}
		if (AEMJIOGCEJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(AEMJIOGCEJM);
		}
		BOJFPCNAACE.WriteTo(PIDKCNDGKEF, OHONFGCMENA);
		if (FIMLOOAKJCK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(FIMLOOAKJCK);
		}
		if (NDCDONMJJKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(NDCDONMJJKL);
		}
		if (ELANGBPKAEN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(ELANGBPKAEN);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ILINCGEDCCO(ILINCGEDCCO FAGMGGJEEDO)
		: this()
	{
		MJDJLFIDMBP = FAGMGGJEEDO.MJDJLFIDMBP;
		OCBBKIHMJFH = FAGMGGJEEDO.OCBBKIHMJFH;
		FIMIDEKKMHP = FAGMGGJEEDO.FIMIDEKKMHP;
		BOEFCHLDKPG = FAGMGGJEEDO.BOEFCHLDKPG;
		FKPJNALMLOG = FAGMGGJEEDO.FKPJNALMLOG;
		KEKFOLJGBCJ = FAGMGGJEEDO.KEKFOLJGBCJ;
		MHMFDALAAFK = FAGMGGJEEDO.MHMFDALAAFK;
		EDKMLBFBONG = FAGMGGJEEDO.EDKMLBFBONG;
		NPDDLOCJCMO = FAGMGGJEEDO.NPDDLOCJCMO;
		ELBNMLEOHDD = FAGMGGJEEDO.ELBNMLEOHDD;
		ICONIBGNEBN = FAGMGGJEEDO.ICONIBGNEBN;
		BOJFPCNAACE = FAGMGGJEEDO.BOJFPCNAACE.Clone();
		INOGCNOFAJP = FAGMGGJEEDO.INOGCNOFAJP;
		ELHILEALPAE = FAGMGGJEEDO.ELHILEALPAE;
		EPLAEKEDKHA = FAGMGGJEEDO.EPLAEKEDKHA;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILINCGEDCCO);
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
				FNLOAIOBFKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NEOOJHBPGCN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HEAHIMPLKFB = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				DFFNLNLKALD = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				HGCCHMLNCMO = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				EDALPOLGGAE = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				JDKPDAMNLLG = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				KGEPCACAAFB = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				EKMLBGPKBFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				AAKGPFLNOLE = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				AEMJIOGCEJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				BOJFPCNAACE.AddEntriesFrom(NJLELAOLJLP, OHONFGCMENA);
				break;
			case 104u:
				FIMLOOAKJCK = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				NDCDONMJJKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				ELANGBPKAEN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ILINCGEDCCO Clone()
	{
		return new ILINCGEDCCO(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FNLOAIOBFKJ != 0)
		{
			num ^= FNLOAIOBFKJ.GetHashCode();
		}
		if (NEOOJHBPGCN != 0)
		{
			num ^= NEOOJHBPGCN.GetHashCode();
		}
		if (HEAHIMPLKFB != 0)
		{
			num ^= HEAHIMPLKFB.GetHashCode();
		}
		if (DFFNLNLKALD.Length != 0)
		{
			num ^= DFFNLNLKALD.GetHashCode();
		}
		if (HGCCHMLNCMO.Length != 0)
		{
			num ^= HGCCHMLNCMO.GetHashCode();
		}
		if (EDALPOLGGAE != 0)
		{
			num ^= EDALPOLGGAE.GetHashCode();
		}
		if (JDKPDAMNLLG.Length != 0)
		{
			num ^= JDKPDAMNLLG.GetHashCode();
		}
		if (KGEPCACAAFB != 0)
		{
			num ^= KGEPCACAAFB.GetHashCode();
		}
		if (EKMLBGPKBFK != 0)
		{
			num ^= EKMLBGPKBFK.GetHashCode();
		}
		if (AAKGPFLNOLE != 0)
		{
			num ^= AAKGPFLNOLE.GetHashCode();
		}
		if (AEMJIOGCEJM != 0)
		{
			num ^= AEMJIOGCEJM.GetHashCode();
		}
		num ^= GEDELEIGCHC.GetHashCode();
		if (FIMLOOAKJCK != 0)
		{
			num ^= FIMLOOAKJCK.GetHashCode();
		}
		if (NDCDONMJJKL != 0)
		{
			num ^= NDCDONMJJKL.GetHashCode();
		}
		if (ELANGBPKAEN != 0)
		{
			num ^= ELANGBPKAEN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ILINCGEDCCO()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ILINCGEDCCO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FNLOAIOBFKJ != 0)
			{
				FNLOAIOBFKJ = FAGMGGJEEDO.FNLOAIOBFKJ;
			}
			if (FAGMGGJEEDO.NEOOJHBPGCN != 0)
			{
				NEOOJHBPGCN = FAGMGGJEEDO.NEOOJHBPGCN;
			}
			if (FAGMGGJEEDO.HEAHIMPLKFB != 0)
			{
				HEAHIMPLKFB = FAGMGGJEEDO.HEAHIMPLKFB;
			}
			if (FAGMGGJEEDO.DFFNLNLKALD.Length != 0)
			{
				DFFNLNLKALD = FAGMGGJEEDO.DFFNLNLKALD;
			}
			if (FAGMGGJEEDO.HGCCHMLNCMO.Length != 0)
			{
				HGCCHMLNCMO = FAGMGGJEEDO.HGCCHMLNCMO;
			}
			if (FAGMGGJEEDO.EDALPOLGGAE != 0)
			{
				EDALPOLGGAE = FAGMGGJEEDO.EDALPOLGGAE;
			}
			if (FAGMGGJEEDO.JDKPDAMNLLG.Length != 0)
			{
				JDKPDAMNLLG = FAGMGGJEEDO.JDKPDAMNLLG;
			}
			if (FAGMGGJEEDO.KGEPCACAAFB != 0)
			{
				KGEPCACAAFB = FAGMGGJEEDO.KGEPCACAAFB;
			}
			if (FAGMGGJEEDO.EKMLBGPKBFK != 0)
			{
				EKMLBGPKBFK = FAGMGGJEEDO.EKMLBGPKBFK;
			}
			if (FAGMGGJEEDO.AAKGPFLNOLE != 0)
			{
				AAKGPFLNOLE = FAGMGGJEEDO.AAKGPFLNOLE;
			}
			if (FAGMGGJEEDO.AEMJIOGCEJM != 0)
			{
				AEMJIOGCEJM = FAGMGGJEEDO.AEMJIOGCEJM;
			}
			BOJFPCNAACE.Add(FAGMGGJEEDO.BOJFPCNAACE);
			if (FAGMGGJEEDO.FIMLOOAKJCK != 0)
			{
				FIMLOOAKJCK = FAGMGGJEEDO.FIMLOOAKJCK;
			}
			if (FAGMGGJEEDO.NDCDONMJJKL != 0)
			{
				NDCDONMJJKL = FAGMGGJEEDO.NDCDONMJJKL;
			}
			if (FAGMGGJEEDO.ELANGBPKAEN != 0)
			{
				ELANGBPKAEN = FAGMGGJEEDO.ELANGBPKAEN;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ILINCGEDCCO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FNLOAIOBFKJ != FAGMGGJEEDO.FNLOAIOBFKJ)
		{
			return false;
		}
		if (NEOOJHBPGCN != FAGMGGJEEDO.NEOOJHBPGCN)
		{
			return false;
		}
		if (HEAHIMPLKFB != FAGMGGJEEDO.HEAHIMPLKFB)
		{
			return false;
		}
		if (DFFNLNLKALD != FAGMGGJEEDO.DFFNLNLKALD)
		{
			return false;
		}
		if (HGCCHMLNCMO != FAGMGGJEEDO.HGCCHMLNCMO)
		{
			return false;
		}
		if (EDALPOLGGAE != FAGMGGJEEDO.EDALPOLGGAE)
		{
			return false;
		}
		if (JDKPDAMNLLG != FAGMGGJEEDO.JDKPDAMNLLG)
		{
			return false;
		}
		if (KGEPCACAAFB != FAGMGGJEEDO.KGEPCACAAFB)
		{
			return false;
		}
		if (EKMLBGPKBFK != FAGMGGJEEDO.EKMLBGPKBFK)
		{
			return false;
		}
		if (AAKGPFLNOLE != FAGMGGJEEDO.AAKGPFLNOLE)
		{
			return false;
		}
		if (AEMJIOGCEJM != FAGMGGJEEDO.AEMJIOGCEJM)
		{
			return false;
		}
		if (!GEDELEIGCHC.Equals(FAGMGGJEEDO.GEDELEIGCHC))
		{
			return false;
		}
		if (FIMLOOAKJCK != FAGMGGJEEDO.FIMLOOAKJCK)
		{
			return false;
		}
		if (NDCDONMJJKL != FAGMGGJEEDO.NDCDONMJJKL)
		{
			return false;
		}
		if (ELANGBPKAEN != FAGMGGJEEDO.ELANGBPKAEN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FNLOAIOBFKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNLOAIOBFKJ);
		}
		if (NEOOJHBPGCN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEOOJHBPGCN);
		}
		if (HEAHIMPLKFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HEAHIMPLKFB);
		}
		if (DFFNLNLKALD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DFFNLNLKALD);
		}
		if (HGCCHMLNCMO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HGCCHMLNCMO);
		}
		if (EDALPOLGGAE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDALPOLGGAE);
		}
		if (JDKPDAMNLLG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JDKPDAMNLLG);
		}
		if (KGEPCACAAFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KGEPCACAAFB);
		}
		if (EKMLBGPKBFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKMLBGPKBFK);
		}
		if (AAKGPFLNOLE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AAKGPFLNOLE);
		}
		if (AEMJIOGCEJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEMJIOGCEJM);
		}
		num += BOJFPCNAACE.CalculateSize(OHONFGCMENA);
		if (FIMLOOAKJCK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FIMLOOAKJCK);
		}
		if (NDCDONMJJKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NDCDONMJJKL);
		}
		if (ELANGBPKAEN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ELANGBPKAEN);
		}
		return num;
	}
}
