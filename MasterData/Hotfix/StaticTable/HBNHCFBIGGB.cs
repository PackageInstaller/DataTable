using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HBNHCFBIGGB : FNJFJGIKAEC, IMessage<HBNHCFBIGGB>, IMessage, IEquatable<HBNHCFBIGGB>, IDeepCloneable<HBNHCFBIGGB>
{
	private static readonly MessageParser<HBNHCFBIGGB> MMNJJHHIGGP = new MessageParser<HBNHCFBIGGB>(() => new HBNHCFBIGGB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OHDLDDKACKN = 2;

	private static readonly FieldCodec<uint> ABKHCAMOHPO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> OHEKKFEFIIN = new RepeatedField<uint>();

	public const int HLBIMKPNKKC = 3;

	private static readonly FieldCodec<uint> HDOEEIOLGLB = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> CAKEIKJKAPE = new RepeatedField<uint>();

	public const int BJDGGEFLBFF = 4;

	private static readonly FieldCodec<uint> HKFDPDACMEJ = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> AMNPIGBKFCJ = new RepeatedField<uint>();

	public const int KODPJJEPFAD = 5;

	private static readonly FieldCodec<uint> CGNIKCJOJBD = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> HKCOBFLGPMC = new RepeatedField<uint>();

	public const int FADJDIFLCJK = 6;

	private static readonly FieldCodec<uint> DFCLNEIILIM = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> AAPKJHPCGEI = new RepeatedField<uint>();

	public const int NGLHNGDCEHF = 7;

	private static readonly FieldCodec<uint> DNFLOIEPBKE = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> MHNKDGHFLEC = new RepeatedField<uint>();

	public const int MGBOCPHHGMN = 8;

	private static readonly FieldCodec<uint> NCMLLIHGABG = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> CDLFMJGAMNC = new RepeatedField<uint>();

	public const int CDHAHFHMKMJ = 9;

	private static readonly FieldCodec<uint> HKHIAOLEEPA = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> KAEDFKPDEKH = new RepeatedField<uint>();

	public const int JFPHNDEMIEK = 10;

	private static readonly FieldCodec<uint> JMFAFKKDCAK = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> KLGHJGADNKC = new RepeatedField<uint>();

	public const int AOMGABEIENG = 11;

	private uint AENMMAABKAP;

	public const int KGEKDDOMFPC = 12;

	private uint FKDLIDDMBIG;

	public const int DEMDHPALBIM = 13;

	private static readonly FieldCodec<uint> EBAPMALEHOA = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> BGHLCJEHLBD = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HBNHCFBIGGB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovSkillTimelineConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> KMJFHKHIHJC => OHEKKFEFIIN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> HEPGMMDJNHA => CAKEIKJKAPE;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BHHDFGNPJGE => AMNPIGBKFCJ;

	[DebuggerNonUserCode]
	public RepeatedField<uint> IGANCIMPHNK => HKCOBFLGPMC;

	[DebuggerNonUserCode]
	public RepeatedField<uint> GDNPKMOPONL => AAPKJHPCGEI;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BBKMMEEINHE => MHNKDGHFLEC;

	[DebuggerNonUserCode]
	public RepeatedField<uint> MBCCGBJCCKM => CDLFMJGAMNC;

	[DebuggerNonUserCode]
	public RepeatedField<uint> OJBADDCFKGM => KAEDFKPDEKH;

	[DebuggerNonUserCode]
	public RepeatedField<uint> PFMGBJIDGNE => KLGHJGADNKC;

	[DebuggerNonUserCode]
	public uint CNINDKBJHPK
	{
		get
		{
			return AENMMAABKAP;
		}
		set
		{
			AENMMAABKAP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint INADFAEMJIC
	{
		get
		{
			return FKDLIDDMBIG;
		}
		set
		{
			FKDLIDDMBIG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JDBICMFCDPD => BGHLCJEHLBD;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> PLDNADKNAIA => KMJFHKHIHJC;

	public RepeatedField<uint> EBKKKBACFOI => HEPGMMDJNHA;

	public RepeatedField<uint> JCMPGFFGENB => BHHDFGNPJGE;

	public RepeatedField<uint> FHPEIBHNCNJ => IGANCIMPHNK;

	public RepeatedField<uint> OFDHPFNLBEB => GDNPKMOPONL;

	public RepeatedField<uint> CJEJGALPPKL => BBKMMEEINHE;

	public RepeatedField<uint> NGGAGLCLPCC => MBCCGBJCCKM;

	public RepeatedField<uint> OEHBJHOIKDN => OJBADDCFKGM;

	public RepeatedField<uint> GAOLLCBEAPP => PFMGBJIDGNE;

	public uint JGOKJJCEKEH => CNINDKBJHPK;

	public uint JCEJLEPAEPM => INADFAEMJIC;

	public RepeatedField<uint> BOAGOHBBDAA => JDBICMFCDPD;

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
			case 18u:
				OHEKKFEFIIN.AddEntriesFrom(NJLELAOLJLP, ABKHCAMOHPO);
				break;
			case 24u:
			case 26u:
				CAKEIKJKAPE.AddEntriesFrom(NJLELAOLJLP, HDOEEIOLGLB);
				break;
			case 32u:
			case 34u:
				AMNPIGBKFCJ.AddEntriesFrom(NJLELAOLJLP, HKFDPDACMEJ);
				break;
			case 40u:
			case 42u:
				HKCOBFLGPMC.AddEntriesFrom(NJLELAOLJLP, CGNIKCJOJBD);
				break;
			case 48u:
			case 50u:
				AAPKJHPCGEI.AddEntriesFrom(NJLELAOLJLP, DFCLNEIILIM);
				break;
			case 56u:
			case 58u:
				MHNKDGHFLEC.AddEntriesFrom(NJLELAOLJLP, DNFLOIEPBKE);
				break;
			case 64u:
			case 66u:
				CDLFMJGAMNC.AddEntriesFrom(NJLELAOLJLP, NCMLLIHGABG);
				break;
			case 72u:
			case 74u:
				KAEDFKPDEKH.AddEntriesFrom(NJLELAOLJLP, HKHIAOLEEPA);
				break;
			case 80u:
			case 82u:
				KLGHJGADNKC.AddEntriesFrom(NJLELAOLJLP, JMFAFKKDCAK);
				break;
			case 88u:
				CNINDKBJHPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				INADFAEMJIC = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
			case 106u:
				BGHLCJEHLBD.AddEntriesFrom(NJLELAOLJLP, EBAPMALEHOA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HBNHCFBIGGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			OHEKKFEFIIN.Add(FAGMGGJEEDO.OHEKKFEFIIN);
			CAKEIKJKAPE.Add(FAGMGGJEEDO.CAKEIKJKAPE);
			AMNPIGBKFCJ.Add(FAGMGGJEEDO.AMNPIGBKFCJ);
			HKCOBFLGPMC.Add(FAGMGGJEEDO.HKCOBFLGPMC);
			AAPKJHPCGEI.Add(FAGMGGJEEDO.AAPKJHPCGEI);
			MHNKDGHFLEC.Add(FAGMGGJEEDO.MHNKDGHFLEC);
			CDLFMJGAMNC.Add(FAGMGGJEEDO.CDLFMJGAMNC);
			KAEDFKPDEKH.Add(FAGMGGJEEDO.KAEDFKPDEKH);
			KLGHJGADNKC.Add(FAGMGGJEEDO.KLGHJGADNKC);
			if (FAGMGGJEEDO.CNINDKBJHPK != 0)
			{
				CNINDKBJHPK = FAGMGGJEEDO.CNINDKBJHPK;
			}
			if (FAGMGGJEEDO.INADFAEMJIC != 0)
			{
				INADFAEMJIC = FAGMGGJEEDO.INADFAEMJIC;
			}
			BGHLCJEHLBD.Add(FAGMGGJEEDO.BGHLCJEHLBD);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBNHCFBIGGB);
	}

	[DebuggerNonUserCode]
	public HBNHCFBIGGB Clone()
	{
		return new HBNHCFBIGGB(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= OHEKKFEFIIN.GetHashCode();
		num ^= CAKEIKJKAPE.GetHashCode();
		num ^= AMNPIGBKFCJ.GetHashCode();
		num ^= HKCOBFLGPMC.GetHashCode();
		num ^= AAPKJHPCGEI.GetHashCode();
		num ^= MHNKDGHFLEC.GetHashCode();
		num ^= CDLFMJGAMNC.GetHashCode();
		num ^= KAEDFKPDEKH.GetHashCode();
		num ^= KLGHJGADNKC.GetHashCode();
		if (CNINDKBJHPK != 0)
		{
			num ^= CNINDKBJHPK.GetHashCode();
		}
		if (INADFAEMJIC != 0)
		{
			num ^= INADFAEMJIC.GetHashCode();
		}
		return num ^ BGHLCJEHLBD.GetHashCode();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HBNHCFBIGGB()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HBNHCFBIGGB(HBNHCFBIGGB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN.Clone();
		CAKEIKJKAPE = FAGMGGJEEDO.CAKEIKJKAPE.Clone();
		AMNPIGBKFCJ = FAGMGGJEEDO.AMNPIGBKFCJ.Clone();
		HKCOBFLGPMC = FAGMGGJEEDO.HKCOBFLGPMC.Clone();
		AAPKJHPCGEI = FAGMGGJEEDO.AAPKJHPCGEI.Clone();
		MHNKDGHFLEC = FAGMGGJEEDO.MHNKDGHFLEC.Clone();
		CDLFMJGAMNC = FAGMGGJEEDO.CDLFMJGAMNC.Clone();
		KAEDFKPDEKH = FAGMGGJEEDO.KAEDFKPDEKH.Clone();
		KLGHJGADNKC = FAGMGGJEEDO.KLGHJGADNKC.Clone();
		AENMMAABKAP = FAGMGGJEEDO.AENMMAABKAP;
		FKDLIDDMBIG = FAGMGGJEEDO.FKDLIDDMBIG;
		BGHLCJEHLBD = FAGMGGJEEDO.BGHLCJEHLBD.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(HBNHCFBIGGB FAGMGGJEEDO)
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
		if (!OHEKKFEFIIN.Equals(FAGMGGJEEDO.OHEKKFEFIIN))
		{
			return false;
		}
		if (!CAKEIKJKAPE.Equals(FAGMGGJEEDO.CAKEIKJKAPE))
		{
			return false;
		}
		if (!AMNPIGBKFCJ.Equals(FAGMGGJEEDO.AMNPIGBKFCJ))
		{
			return false;
		}
		if (!HKCOBFLGPMC.Equals(FAGMGGJEEDO.HKCOBFLGPMC))
		{
			return false;
		}
		if (!AAPKJHPCGEI.Equals(FAGMGGJEEDO.AAPKJHPCGEI))
		{
			return false;
		}
		if (!MHNKDGHFLEC.Equals(FAGMGGJEEDO.MHNKDGHFLEC))
		{
			return false;
		}
		if (!CDLFMJGAMNC.Equals(FAGMGGJEEDO.CDLFMJGAMNC))
		{
			return false;
		}
		if (!KAEDFKPDEKH.Equals(FAGMGGJEEDO.KAEDFKPDEKH))
		{
			return false;
		}
		if (!KLGHJGADNKC.Equals(FAGMGGJEEDO.KLGHJGADNKC))
		{
			return false;
		}
		if (CNINDKBJHPK != FAGMGGJEEDO.CNINDKBJHPK)
		{
			return false;
		}
		if (INADFAEMJIC != FAGMGGJEEDO.INADFAEMJIC)
		{
			return false;
		}
		if (!BGHLCJEHLBD.Equals(FAGMGGJEEDO.BGHLCJEHLBD))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		OHEKKFEFIIN.WriteTo(PIDKCNDGKEF, ABKHCAMOHPO);
		CAKEIKJKAPE.WriteTo(PIDKCNDGKEF, HDOEEIOLGLB);
		AMNPIGBKFCJ.WriteTo(PIDKCNDGKEF, HKFDPDACMEJ);
		HKCOBFLGPMC.WriteTo(PIDKCNDGKEF, CGNIKCJOJBD);
		AAPKJHPCGEI.WriteTo(PIDKCNDGKEF, DFCLNEIILIM);
		MHNKDGHFLEC.WriteTo(PIDKCNDGKEF, DNFLOIEPBKE);
		CDLFMJGAMNC.WriteTo(PIDKCNDGKEF, NCMLLIHGABG);
		KAEDFKPDEKH.WriteTo(PIDKCNDGKEF, HKHIAOLEEPA);
		KLGHJGADNKC.WriteTo(PIDKCNDGKEF, JMFAFKKDCAK);
		if (CNINDKBJHPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(CNINDKBJHPK);
		}
		if (INADFAEMJIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(INADFAEMJIC);
		}
		BGHLCJEHLBD.WriteTo(PIDKCNDGKEF, EBAPMALEHOA);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += OHEKKFEFIIN.CalculateSize(ABKHCAMOHPO);
		num += CAKEIKJKAPE.CalculateSize(HDOEEIOLGLB);
		num += AMNPIGBKFCJ.CalculateSize(HKFDPDACMEJ);
		num += HKCOBFLGPMC.CalculateSize(CGNIKCJOJBD);
		num += AAPKJHPCGEI.CalculateSize(DFCLNEIILIM);
		num += MHNKDGHFLEC.CalculateSize(DNFLOIEPBKE);
		num += CDLFMJGAMNC.CalculateSize(NCMLLIHGABG);
		num += KAEDFKPDEKH.CalculateSize(HKHIAOLEEPA);
		num += KLGHJGADNKC.CalculateSize(JMFAFKKDCAK);
		if (CNINDKBJHPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNINDKBJHPK);
		}
		if (INADFAEMJIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(INADFAEMJIC);
		}
		return num + BGHLCJEHLBD.CalculateSize(EBAPMALEHOA);
	}
}
