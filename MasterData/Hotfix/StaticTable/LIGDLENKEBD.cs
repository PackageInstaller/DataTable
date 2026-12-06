using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LIGDLENKEBD : FNJFJGIKAEC, IMessage<LIGDLENKEBD>, IMessage, IEquatable<LIGDLENKEBD>, IDeepCloneable<LIGDLENKEBD>
{
	private static readonly MessageParser<LIGDLENKEBD> MMNJJHHIGGP = new MessageParser<LIGDLENKEBD>(() => new LIGDLENKEBD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int DLGLBLBPFNP = 3;

	private uint HLOHLCDGMDN;

	public const int GHLPGLMLKEG = 4;

	private uint AFIEKLAFENK;

	public const int HKKKCBGPEBO = 5;

	private uint FEJJBALAEIF;

	public const int FJPIFIIGGKI = 6;

	private uint EFKCJDBHBFO;

	public const int FNKDDKGPJEL = 7;

	private uint AKBIGCNELEF;

	public const int LKGPCBMECIK = 8;

	private static readonly FieldCodec<uint> MBNEMDBELHC = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> BCFMFJBJENC = new RepeatedField<uint>();

	public const int JCOIJCNEKML = 9;

	private uint AKBFNIFMNEL;

	public const int AILLMDBGAHD = 10;

	private double OAGDDCGIGBH;

	public const int CGFCNOMJDMG = 11;

	private uint BCHFJKBOAFH;

	public const int HNHEAODMNJA = 12;

	private uint DKNAGGJBNCP;

	[DebuggerNonUserCode]
	public static MessageParser<LIGDLENKEBD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTutorialGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint APCHGALNNDA
	{
		get
		{
			return AFIEKLAFENK;
		}
		set
		{
			AFIEKLAFENK = value;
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
	public uint NBIFPAEECFE
	{
		get
		{
			return EFKCJDBHBFO;
		}
		set
		{
			EFKCJDBHBFO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MEMPOFNAOKJ
	{
		get
		{
			return AKBIGCNELEF;
		}
		set
		{
			AKBIGCNELEF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KBOHHHCGPCA => BCFMFJBJENC;

	[DebuggerNonUserCode]
	public uint BJOCDONIKOC
	{
		get
		{
			return AKBFNIFMNEL;
		}
		set
		{
			AKBFNIFMNEL = value;
		}
	}

	[DebuggerNonUserCode]
	public double LBOILJLNEOO
	{
		get
		{
			return OAGDDCGIGBH;
		}
		set
		{
			OAGDDCGIGBH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DPFECJPLKDN
	{
		get
		{
			return BCHFJKBOAFH;
		}
		set
		{
			BCHFJKBOAFH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HPJHGCMDJAB
	{
		get
		{
			return DKNAGGJBNCP;
		}
		set
		{
			DKNAGGJBNCP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint CNIAKPFKFJF => MMDABBJGEAC;

	public uint FOMFAONJJPG => APCHGALNNDA;

	public uint OFEAMDIDEMG => GMMDDKGEFAI;

	public uint KABNCFELFCB => NBIFPAEECFE;

	public uint BENJNNMJKNG => MEMPOFNAOKJ;

	public RepeatedField<uint> FALLDMFEAMH => KBOHHHCGPCA;

	public uint DAIDMHIGMLB => BJOCDONIKOC;

	public double NMEIIOCIPCO => LBOILJLNEOO;

	public uint JELAMIFOKLG => DPFECJPLKDN;

	public uint KAAFGNGLFGL => HPJHGCMDJAB;

	[DebuggerNonUserCode]
	public LIGDLENKEBD(LIGDLENKEBD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		AFIEKLAFENK = FAGMGGJEEDO.AFIEKLAFENK;
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
		EFKCJDBHBFO = FAGMGGJEEDO.EFKCJDBHBFO;
		AKBIGCNELEF = FAGMGGJEEDO.AKBIGCNELEF;
		BCFMFJBJENC = FAGMGGJEEDO.BCFMFJBJENC.Clone();
		AKBFNIFMNEL = FAGMGGJEEDO.AKBFNIFMNEL;
		OAGDDCGIGBH = FAGMGGJEEDO.OAGDDCGIGBH;
		BCHFJKBOAFH = FAGMGGJEEDO.BCHFJKBOAFH;
		DKNAGGJBNCP = FAGMGGJEEDO.DKNAGGJBNCP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LIGDLENKEBD);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMDABBJGEAC);
		}
		if (APCHGALNNDA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APCHGALNNDA);
		}
		if (GMMDDKGEFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMDDKGEFAI);
		}
		if (NBIFPAEECFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NBIFPAEECFE);
		}
		if (MEMPOFNAOKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEMPOFNAOKJ);
		}
		num += BCFMFJBJENC.CalculateSize(MBNEMDBELHC);
		if (BJOCDONIKOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJOCDONIKOC);
		}
		if (LBOILJLNEOO != 0.0)
		{
			num += 9;
		}
		if (DPFECJPLKDN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DPFECJPLKDN);
		}
		if (HPJHGCMDJAB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HPJHGCMDJAB);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MMDABBJGEAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				APCHGALNNDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NBIFPAEECFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				MEMPOFNAOKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				BCFMFJBJENC.AddEntriesFrom(NJLELAOLJLP, MBNEMDBELHC);
				break;
			case 72u:
				BJOCDONIKOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 81u:
				LBOILJLNEOO = NJLELAOLJLP.ReadDouble();
				break;
			case 88u:
				DPFECJPLKDN = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				HPJHGCMDJAB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MMDABBJGEAC);
		}
		if (APCHGALNNDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(APCHGALNNDA);
		}
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GMMDDKGEFAI);
		}
		if (NBIFPAEECFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NBIFPAEECFE);
		}
		if (MEMPOFNAOKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MEMPOFNAOKJ);
		}
		BCFMFJBJENC.WriteTo(PIDKCNDGKEF, MBNEMDBELHC);
		if (BJOCDONIKOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(BJOCDONIKOC);
		}
		if (LBOILJLNEOO != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(81);
			PIDKCNDGKEF.WriteDouble(LBOILJLNEOO);
		}
		if (DPFECJPLKDN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(DPFECJPLKDN);
		}
		if (HPJHGCMDJAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(HPJHGCMDJAB);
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
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		if (APCHGALNNDA != 0)
		{
			num ^= APCHGALNNDA.GetHashCode();
		}
		if (GMMDDKGEFAI != 0)
		{
			num ^= GMMDDKGEFAI.GetHashCode();
		}
		if (NBIFPAEECFE != 0)
		{
			num ^= NBIFPAEECFE.GetHashCode();
		}
		if (MEMPOFNAOKJ != 0)
		{
			num ^= MEMPOFNAOKJ.GetHashCode();
		}
		num ^= BCFMFJBJENC.GetHashCode();
		if (BJOCDONIKOC != 0)
		{
			num ^= BJOCDONIKOC.GetHashCode();
		}
		if (LBOILJLNEOO != 0.0)
		{
			num ^= LBOILJLNEOO.GetHashCode();
		}
		if (DPFECJPLKDN != 0)
		{
			num ^= DPFECJPLKDN.GetHashCode();
		}
		if (HPJHGCMDJAB != 0)
		{
			num ^= HPJHGCMDJAB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(LIGDLENKEBD FAGMGGJEEDO)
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
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (APCHGALNNDA != FAGMGGJEEDO.APCHGALNNDA)
		{
			return false;
		}
		if (GMMDDKGEFAI != FAGMGGJEEDO.GMMDDKGEFAI)
		{
			return false;
		}
		if (NBIFPAEECFE != FAGMGGJEEDO.NBIFPAEECFE)
		{
			return false;
		}
		if (MEMPOFNAOKJ != FAGMGGJEEDO.MEMPOFNAOKJ)
		{
			return false;
		}
		if (!BCFMFJBJENC.Equals(FAGMGGJEEDO.BCFMFJBJENC))
		{
			return false;
		}
		if (BJOCDONIKOC != FAGMGGJEEDO.BJOCDONIKOC)
		{
			return false;
		}
		if (LBOILJLNEOO != FAGMGGJEEDO.LBOILJLNEOO)
		{
			return false;
		}
		if (DPFECJPLKDN != FAGMGGJEEDO.DPFECJPLKDN)
		{
			return false;
		}
		if (HPJHGCMDJAB != FAGMGGJEEDO.HPJHGCMDJAB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LIGDLENKEBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.MMDABBJGEAC != 0)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
			}
			if (FAGMGGJEEDO.APCHGALNNDA != 0)
			{
				APCHGALNNDA = FAGMGGJEEDO.APCHGALNNDA;
			}
			if (FAGMGGJEEDO.GMMDDKGEFAI != 0)
			{
				GMMDDKGEFAI = FAGMGGJEEDO.GMMDDKGEFAI;
			}
			if (FAGMGGJEEDO.NBIFPAEECFE != 0)
			{
				NBIFPAEECFE = FAGMGGJEEDO.NBIFPAEECFE;
			}
			if (FAGMGGJEEDO.MEMPOFNAOKJ != 0)
			{
				MEMPOFNAOKJ = FAGMGGJEEDO.MEMPOFNAOKJ;
			}
			BCFMFJBJENC.Add(FAGMGGJEEDO.BCFMFJBJENC);
			if (FAGMGGJEEDO.BJOCDONIKOC != 0)
			{
				BJOCDONIKOC = FAGMGGJEEDO.BJOCDONIKOC;
			}
			if (FAGMGGJEEDO.LBOILJLNEOO != 0.0)
			{
				LBOILJLNEOO = FAGMGGJEEDO.LBOILJLNEOO;
			}
			if (FAGMGGJEEDO.DPFECJPLKDN != 0)
			{
				DPFECJPLKDN = FAGMGGJEEDO.DPFECJPLKDN;
			}
			if (FAGMGGJEEDO.HPJHGCMDJAB != 0)
			{
				HPJHGCMDJAB = FAGMGGJEEDO.HPJHGCMDJAB;
			}
		}
	}

	[DebuggerNonUserCode]
	public LIGDLENKEBD()
	{
	}

	[DebuggerNonUserCode]
	public LIGDLENKEBD Clone()
	{
		return new LIGDLENKEBD(this);
	}
}
