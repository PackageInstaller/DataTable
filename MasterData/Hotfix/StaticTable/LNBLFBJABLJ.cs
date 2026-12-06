using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LNBLFBJABLJ : FNJFJGIKAEC, IMessage<LNBLFBJABLJ>, IMessage, IEquatable<LNBLFBJABLJ>, IDeepCloneable<LNBLFBJABLJ>
{
	private static readonly MessageParser<LNBLFBJABLJ> MMNJJHHIGGP = new MessageParser<LNBLFBJABLJ>(() => new LNBLFBJABLJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IPJALCGCCNN = 2;

	private uint MGFLFBDHIIC;

	public const int ODMLCPHIJOB = 3;

	private static readonly MapField<uint, uint>.Codec KJJNMEKFJDO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> GBKLACOMLBN = new MapField<uint, uint>();

	public const int BHDAKMNKCEE = 4;

	private uint AAMCLIFMOCB;

	public const int BAIHGDELKIH = 5;

	private uint HGMFGLBIMGJ;

	public const int NODAJMDELAK = 6;

	private static readonly FieldCodec<string> MFLLJNFOMFK = FieldCodec.ForString(50u);

	private readonly RepeatedField<string> FPEFCCINHJM = new RepeatedField<string>();

	public const int IIDCLPPJDDA = 7;

	private JPKBLHJDOAI JGGMJAIAPOL;

	public const int OGNNIMMIBKA = 8;

	private JPKBLHJDOAI GJLHBNBDAAM;

	public const int PPOJAAIGJIF = 9;

	private static readonly MapField<uint, uint>.Codec CDGJOPFHJCH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> FMNDONKDHIH = new MapField<uint, uint>();

	public const int FDJHOLMEOKM = 10;

	private uint GOEHEIMLDKF;

	public const int OFBJPNLLDHP = 11;

	private uint AKOMHHLPDNB;

	[DebuggerNonUserCode]
	public static MessageParser<LNBLFBJABLJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovItemLotteryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OHFFKFNEOPP
	{
		get
		{
			return MGFLFBDHIIC;
		}
		set
		{
			MGFLFBDHIIC = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> GBJCGLDIBON => GBKLACOMLBN;

	[DebuggerNonUserCode]
	public uint HJJLMOKNKDF
	{
		get
		{
			return AAMCLIFMOCB;
		}
		set
		{
			AAMCLIFMOCB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JFCJICDIBIK
	{
		get
		{
			return HGMFGLBIMGJ;
		}
		set
		{
			HGMFGLBIMGJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> NPKIJPGGOKE => FPEFCCINHJM;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OCBPBHCHEMN
	{
		get
		{
			return JGGMJAIAPOL;
		}
		set
		{
			JGGMJAIAPOL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ODALAMKAFMD
	{
		get
		{
			return GJLHBNBDAAM;
		}
		set
		{
			GJLHBNBDAAM = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> CBCIIOBDHCN => FMNDONKDHIH;

	[DebuggerNonUserCode]
	public uint LMHPJDLHDDO
	{
		get
		{
			return GOEHEIMLDKF;
		}
		set
		{
			GOEHEIMLDKF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OCIPEFDNGOB
	{
		get
		{
			return AKOMHHLPDNB;
		}
		set
		{
			AKOMHHLPDNB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BNILCAFJPPH => OHFFKFNEOPP;

	public MapField<uint, uint> NNOIDBNBAEH => GBJCGLDIBON;

	public uint NAOIPMOPGKO => HJJLMOKNKDF;

	public uint ABEPOMDLFGA => JFCJICDIBIK;

	public RepeatedField<string> AGBBBHHNNEC => NPKIJPGGOKE;

	public JPKBLHJDOAI IIMAFFNKDJH => OCBPBHCHEMN;

	public JPKBLHJDOAI KNNNKBGDPEH => ODALAMKAFMD;

	public MapField<uint, uint> CHKEHNEJAJE => CBCIIOBDHCN;

	public uint JOANNCCKMFO => LMHPJDLHDDO;

	public uint MICLJJNHJEA => OCIPEFDNGOB;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LNBLFBJABLJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OHFFKFNEOPP != 0)
		{
			OHFFKFNEOPP = FAGMGGJEEDO.OHFFKFNEOPP;
		}
		GBKLACOMLBN.Add(FAGMGGJEEDO.GBKLACOMLBN);
		if (FAGMGGJEEDO.HJJLMOKNKDF != 0)
		{
			HJJLMOKNKDF = FAGMGGJEEDO.HJJLMOKNKDF;
		}
		if (FAGMGGJEEDO.JFCJICDIBIK != 0)
		{
			JFCJICDIBIK = FAGMGGJEEDO.JFCJICDIBIK;
		}
		FPEFCCINHJM.Add(FAGMGGJEEDO.FPEFCCINHJM);
		if (FAGMGGJEEDO.JGGMJAIAPOL != null)
		{
			if (JGGMJAIAPOL == null)
			{
				JGGMJAIAPOL = new JPKBLHJDOAI();
			}
			OCBPBHCHEMN.MergeFrom(FAGMGGJEEDO.OCBPBHCHEMN);
		}
		if (FAGMGGJEEDO.GJLHBNBDAAM != null)
		{
			if (GJLHBNBDAAM == null)
			{
				GJLHBNBDAAM = new JPKBLHJDOAI();
			}
			ODALAMKAFMD.MergeFrom(FAGMGGJEEDO.ODALAMKAFMD);
		}
		FMNDONKDHIH.Add(FAGMGGJEEDO.FMNDONKDHIH);
		if (FAGMGGJEEDO.LMHPJDLHDDO != 0)
		{
			LMHPJDLHDDO = FAGMGGJEEDO.LMHPJDLHDDO;
		}
		if (FAGMGGJEEDO.OCIPEFDNGOB != 0)
		{
			OCIPEFDNGOB = FAGMGGJEEDO.OCIPEFDNGOB;
		}
	}

	[DebuggerNonUserCode]
	public LNBLFBJABLJ(LNBLFBJABLJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MGFLFBDHIIC = FAGMGGJEEDO.MGFLFBDHIIC;
		GBKLACOMLBN = FAGMGGJEEDO.GBKLACOMLBN.Clone();
		AAMCLIFMOCB = FAGMGGJEEDO.AAMCLIFMOCB;
		HGMFGLBIMGJ = FAGMGGJEEDO.HGMFGLBIMGJ;
		FPEFCCINHJM = FAGMGGJEEDO.FPEFCCINHJM.Clone();
		OCBPBHCHEMN = ((FAGMGGJEEDO.JGGMJAIAPOL != null) ? FAGMGGJEEDO.OCBPBHCHEMN.Clone() : null);
		ODALAMKAFMD = ((FAGMGGJEEDO.GJLHBNBDAAM != null) ? FAGMGGJEEDO.ODALAMKAFMD.Clone() : null);
		FMNDONKDHIH = FAGMGGJEEDO.FMNDONKDHIH.Clone();
		GOEHEIMLDKF = FAGMGGJEEDO.GOEHEIMLDKF;
		AKOMHHLPDNB = FAGMGGJEEDO.AKOMHHLPDNB;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OHFFKFNEOPP != 0)
		{
			num ^= OHFFKFNEOPP.GetHashCode();
		}
		num ^= GBJCGLDIBON.GetHashCode();
		if (HJJLMOKNKDF != 0)
		{
			num ^= HJJLMOKNKDF.GetHashCode();
		}
		if (JFCJICDIBIK != 0)
		{
			num ^= JFCJICDIBIK.GetHashCode();
		}
		num ^= FPEFCCINHJM.GetHashCode();
		if (JGGMJAIAPOL != null)
		{
			num ^= OCBPBHCHEMN.GetHashCode();
		}
		if (GJLHBNBDAAM != null)
		{
			num ^= ODALAMKAFMD.GetHashCode();
		}
		num ^= CBCIIOBDHCN.GetHashCode();
		if (LMHPJDLHDDO != 0)
		{
			num ^= LMHPJDLHDDO.GetHashCode();
		}
		if (OCIPEFDNGOB != 0)
		{
			num ^= OCIPEFDNGOB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LNBLFBJABLJ Clone()
	{
		return new LNBLFBJABLJ(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OHFFKFNEOPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHFFKFNEOPP);
		}
		num += GBKLACOMLBN.CalculateSize(KJJNMEKFJDO);
		if (HJJLMOKNKDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJJLMOKNKDF);
		}
		if (JFCJICDIBIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFCJICDIBIK);
		}
		num += FPEFCCINHJM.CalculateSize(MFLLJNFOMFK);
		if (JGGMJAIAPOL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OCBPBHCHEMN);
		}
		if (GJLHBNBDAAM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODALAMKAFMD);
		}
		num += FMNDONKDHIH.CalculateSize(CDGJOPFHJCH);
		if (LMHPJDLHDDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMHPJDLHDDO);
		}
		if (OCIPEFDNGOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCIPEFDNGOB);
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
			case 16u:
				OHFFKFNEOPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				GBKLACOMLBN.AddEntriesFrom(NJLELAOLJLP, KJJNMEKFJDO);
				break;
			case 32u:
				HJJLMOKNKDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JFCJICDIBIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				FPEFCCINHJM.AddEntriesFrom(NJLELAOLJLP, MFLLJNFOMFK);
				break;
			case 58u:
				if (JGGMJAIAPOL == null)
				{
					JGGMJAIAPOL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JGGMJAIAPOL);
				break;
			case 66u:
				if (GJLHBNBDAAM == null)
				{
					GJLHBNBDAAM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GJLHBNBDAAM);
				break;
			case 74u:
				FMNDONKDHIH.AddEntriesFrom(NJLELAOLJLP, CDGJOPFHJCH);
				break;
			case 80u:
				LMHPJDLHDDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				OCIPEFDNGOB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNBLFBJABLJ);
	}

	[DebuggerNonUserCode]
	public LNBLFBJABLJ()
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
		if (OHFFKFNEOPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OHFFKFNEOPP);
		}
		GBKLACOMLBN.WriteTo(PIDKCNDGKEF, KJJNMEKFJDO);
		if (HJJLMOKNKDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HJJLMOKNKDF);
		}
		if (JFCJICDIBIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JFCJICDIBIK);
		}
		FPEFCCINHJM.WriteTo(PIDKCNDGKEF, MFLLJNFOMFK);
		if (JGGMJAIAPOL != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(OCBPBHCHEMN);
		}
		if (GJLHBNBDAAM != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(ODALAMKAFMD);
		}
		FMNDONKDHIH.WriteTo(PIDKCNDGKEF, CDGJOPFHJCH);
		if (LMHPJDLHDDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(LMHPJDLHDDO);
		}
		if (OCIPEFDNGOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(OCIPEFDNGOB);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LNBLFBJABLJ FAGMGGJEEDO)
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
		if (OHFFKFNEOPP != FAGMGGJEEDO.OHFFKFNEOPP)
		{
			return false;
		}
		if (!GBJCGLDIBON.Equals(FAGMGGJEEDO.GBJCGLDIBON))
		{
			return false;
		}
		if (HJJLMOKNKDF != FAGMGGJEEDO.HJJLMOKNKDF)
		{
			return false;
		}
		if (JFCJICDIBIK != FAGMGGJEEDO.JFCJICDIBIK)
		{
			return false;
		}
		if (!FPEFCCINHJM.Equals(FAGMGGJEEDO.FPEFCCINHJM))
		{
			return false;
		}
		if (!object.Equals(OCBPBHCHEMN, FAGMGGJEEDO.OCBPBHCHEMN))
		{
			return false;
		}
		if (!object.Equals(ODALAMKAFMD, FAGMGGJEEDO.ODALAMKAFMD))
		{
			return false;
		}
		if (!CBCIIOBDHCN.Equals(FAGMGGJEEDO.CBCIIOBDHCN))
		{
			return false;
		}
		if (LMHPJDLHDDO != FAGMGGJEEDO.LMHPJDLHDDO)
		{
			return false;
		}
		if (OCIPEFDNGOB != FAGMGGJEEDO.OCIPEFDNGOB)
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
}
