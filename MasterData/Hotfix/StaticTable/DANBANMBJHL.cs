using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DANBANMBJHL : FNJFJGIKAEC, IMessage<DANBANMBJHL>, IMessage, IEquatable<DANBANMBJHL>, IDeepCloneable<DANBANMBJHL>
{
	private static readonly MessageParser<DANBANMBJHL> MMNJJHHIGGP = new MessageParser<DANBANMBJHL>(() => new DANBANMBJHL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int NKJLCLAFJMB = 3;

	private JPKBLHJDOAI IKECKNMOMCF;

	public const int BIDHOFEDPLE = 4;

	private JPKBLHJDOAI OFONOPCFBCJ;

	public const int DLGLBLBPFNP = 5;

	private static readonly FieldCodec<uint> OLPLLCAIEHN = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> HLOHLCDGMDN = new RepeatedField<uint>();

	public const int PMCIFHEDHON = 6;

	private static readonly FieldCodec<uint> MLNEELALPCJ = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> JAJIGJJGAIM = new RepeatedField<uint>();

	public const int JEKPGKJDKIE = 7;

	private int LFEPFAKFHON;

	public const int BELDFMHFILG = 8;

	private JPKBLHJDOAI MKAHCMDLPJF;

	public const int PFEDNPDDONI = 9;

	private int BEJAKKGHFCO;

	public const int ANKNAHIACMH = 10;

	private double IELMBGCLMJK;

	public const int OLPPEBKGNOB = 11;

	private int LCHBIDNJBKP;

	public const int CCBNAFCODNB = 12;

	private int EAGHOAJIIFB;

	public const int AGNPGPHKLIE = 13;

	private static readonly FieldCodec<uint> KOHFONKEJBK = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> IMBJECEMFPI = new RepeatedField<uint>();

	public const int COAPJGJGHFL = 14;

	private static readonly FieldCodec<uint> LHICKGLOACH = FieldCodec.ForUInt32(114u);

	private readonly RepeatedField<uint> GJJPDCNFGJO = new RepeatedField<uint>();

	public const int LGJGEALGIBK = 15;

	private int JCGGNJMJEHE;

	[DebuggerNonUserCode]
	public static MessageParser<DANBANMBJHL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI KHMILGGGDLF
	{
		get
		{
			return IKECKNMOMCF;
		}
		set
		{
			IKECKNMOMCF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OMGEIDFHJIO
	{
		get
		{
			return OFONOPCFBCJ;
		}
		set
		{
			OFONOPCFBCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MMDABBJGEAC => HLOHLCDGMDN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> GBLNDGCCJJJ => JAJIGJJGAIM;

	[DebuggerNonUserCode]
	public int PEPIMFCFBBO
	{
		get
		{
			return LFEPFAKFHON;
		}
		set
		{
			LFEPFAKFHON = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HIMJPDMDOHB
	{
		get
		{
			return MKAHCMDLPJF;
		}
		set
		{
			MKAHCMDLPJF = value;
		}
	}

	[DebuggerNonUserCode]
	public int IMHAGAPJHCN
	{
		get
		{
			return BEJAKKGHFCO;
		}
		set
		{
			BEJAKKGHFCO = value;
		}
	}

	[DebuggerNonUserCode]
	public double BKIMBEIOEEO
	{
		get
		{
			return IELMBGCLMJK;
		}
		set
		{
			IELMBGCLMJK = value;
		}
	}

	[DebuggerNonUserCode]
	public int LHNKFCFEPCO
	{
		get
		{
			return LCHBIDNJBKP;
		}
		set
		{
			LCHBIDNJBKP = value;
		}
	}

	[DebuggerNonUserCode]
	public int ACHCCCDNPPM
	{
		get
		{
			return EAGHOAJIIFB;
		}
		set
		{
			EAGHOAJIIFB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OLDCFFCHHMK => IMBJECEMFPI;

	[DebuggerNonUserCode]
	public RepeatedField<uint> NCMIPFAMKIA => GJJPDCNFGJO;

	[DebuggerNonUserCode]
	public int OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI KHPIPKEKHGN => KHMILGGGDLF;

	public JPKBLHJDOAI JCCADHNHNNC => OMGEIDFHJIO;

	public RepeatedField<uint> CNIAKPFKFJF => MMDABBJGEAC;

	public RepeatedField<uint> BIPGMNKDJMN => GBLNDGCCJJJ;

	public int GPLOEILDHGN => PEPIMFCFBBO;

	public JPKBLHJDOAI FELJPHNAOOA => HIMJPDMDOHB;

	public int BEIJKPEBNON => IMHAGAPJHCN;

	public double CPLLNANJDFN => BKIMBEIOEEO;

	public int CCLOIPPAACA => LHNKFCFEPCO;

	public int OLJNLKIMMFB => ACHCCCDNPPM;

	public RepeatedField<uint> FJCKKPPFOEF => OLDCFFCHHMK;

	public RepeatedField<uint> EIMNFMHDIOD => NCMIPFAMKIA;

	public int CFPDINLKEEA => OOPCDMFNNIE;

	[DebuggerNonUserCode]
	public bool Equals(DANBANMBJHL FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(KHMILGGGDLF, FAGMGGJEEDO.KHMILGGGDLF))
		{
			return false;
		}
		if (!object.Equals(OMGEIDFHJIO, FAGMGGJEEDO.OMGEIDFHJIO))
		{
			return false;
		}
		if (!HLOHLCDGMDN.Equals(FAGMGGJEEDO.HLOHLCDGMDN))
		{
			return false;
		}
		if (!JAJIGJJGAIM.Equals(FAGMGGJEEDO.JAJIGJJGAIM))
		{
			return false;
		}
		if (PEPIMFCFBBO != FAGMGGJEEDO.PEPIMFCFBBO)
		{
			return false;
		}
		if (!object.Equals(HIMJPDMDOHB, FAGMGGJEEDO.HIMJPDMDOHB))
		{
			return false;
		}
		if (IMHAGAPJHCN != FAGMGGJEEDO.IMHAGAPJHCN)
		{
			return false;
		}
		if (BKIMBEIOEEO != FAGMGGJEEDO.BKIMBEIOEEO)
		{
			return false;
		}
		if (LHNKFCFEPCO != FAGMGGJEEDO.LHNKFCFEPCO)
		{
			return false;
		}
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (!IMBJECEMFPI.Equals(FAGMGGJEEDO.IMBJECEMFPI))
		{
			return false;
		}
		if (!GJJPDCNFGJO.Equals(FAGMGGJEEDO.GJJPDCNFGJO))
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DANBANMBJHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.IKECKNMOMCF != null)
		{
			if (IKECKNMOMCF == null)
			{
				IKECKNMOMCF = new JPKBLHJDOAI();
			}
			KHMILGGGDLF.MergeFrom(FAGMGGJEEDO.KHMILGGGDLF);
		}
		if (FAGMGGJEEDO.OFONOPCFBCJ != null)
		{
			if (OFONOPCFBCJ == null)
			{
				OFONOPCFBCJ = new JPKBLHJDOAI();
			}
			OMGEIDFHJIO.MergeFrom(FAGMGGJEEDO.OMGEIDFHJIO);
		}
		HLOHLCDGMDN.Add(FAGMGGJEEDO.HLOHLCDGMDN);
		JAJIGJJGAIM.Add(FAGMGGJEEDO.JAJIGJJGAIM);
		if (FAGMGGJEEDO.PEPIMFCFBBO != 0)
		{
			PEPIMFCFBBO = FAGMGGJEEDO.PEPIMFCFBBO;
		}
		if (FAGMGGJEEDO.MKAHCMDLPJF != null)
		{
			if (MKAHCMDLPJF == null)
			{
				MKAHCMDLPJF = new JPKBLHJDOAI();
			}
			HIMJPDMDOHB.MergeFrom(FAGMGGJEEDO.HIMJPDMDOHB);
		}
		if (FAGMGGJEEDO.IMHAGAPJHCN != 0)
		{
			IMHAGAPJHCN = FAGMGGJEEDO.IMHAGAPJHCN;
		}
		if (FAGMGGJEEDO.BKIMBEIOEEO != 0.0)
		{
			BKIMBEIOEEO = FAGMGGJEEDO.BKIMBEIOEEO;
		}
		if (FAGMGGJEEDO.LHNKFCFEPCO != 0)
		{
			LHNKFCFEPCO = FAGMGGJEEDO.LHNKFCFEPCO;
		}
		if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
		{
			ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
		}
		IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
		GJJPDCNFGJO.Add(FAGMGGJEEDO.GJJPDCNFGJO);
		if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
		{
			OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
		}
	}

	[DebuggerNonUserCode]
	public DANBANMBJHL Clone()
	{
		return new DANBANMBJHL(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (IKECKNMOMCF != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(KHMILGGGDLF);
		}
		if (OFONOPCFBCJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(OMGEIDFHJIO);
		}
		HLOHLCDGMDN.WriteTo(PIDKCNDGKEF, OLPLLCAIEHN);
		JAJIGJJGAIM.WriteTo(PIDKCNDGKEF, MLNEELALPCJ);
		if (PEPIMFCFBBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(PEPIMFCFBBO);
		}
		if (MKAHCMDLPJF != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(HIMJPDMDOHB);
		}
		if (IMHAGAPJHCN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(IMHAGAPJHCN);
		}
		if (BKIMBEIOEEO != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(81);
			PIDKCNDGKEF.WriteDouble(BKIMBEIOEEO);
		}
		if (LHNKFCFEPCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(LHNKFCFEPCO);
		}
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt32(ACHCCCDNPPM);
		}
		IMBJECEMFPI.WriteTo(PIDKCNDGKEF, KOHFONKEJBK);
		GJJPDCNFGJO.WriteTo(PIDKCNDGKEF, LHICKGLOACH);
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteInt32(OOPCDMFNNIE);
		}
	}

	[DebuggerNonUserCode]
	public DANBANMBJHL(DANBANMBJHL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		KHMILGGGDLF = ((FAGMGGJEEDO.IKECKNMOMCF != null) ? FAGMGGJEEDO.KHMILGGGDLF.Clone() : null);
		OMGEIDFHJIO = ((FAGMGGJEEDO.OFONOPCFBCJ != null) ? FAGMGGJEEDO.OMGEIDFHJIO.Clone() : null);
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN.Clone();
		JAJIGJJGAIM = FAGMGGJEEDO.JAJIGJJGAIM.Clone();
		LFEPFAKFHON = FAGMGGJEEDO.LFEPFAKFHON;
		HIMJPDMDOHB = ((FAGMGGJEEDO.MKAHCMDLPJF != null) ? FAGMGGJEEDO.HIMJPDMDOHB.Clone() : null);
		BEJAKKGHFCO = FAGMGGJEEDO.BEJAKKGHFCO;
		IELMBGCLMJK = FAGMGGJEEDO.IELMBGCLMJK;
		LCHBIDNJBKP = FAGMGGJEEDO.LCHBIDNJBKP;
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
		GJJPDCNFGJO = FAGMGGJEEDO.GJJPDCNFGJO.Clone();
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (IKECKNMOMCF != null)
		{
			num ^= KHMILGGGDLF.GetHashCode();
		}
		if (OFONOPCFBCJ != null)
		{
			num ^= OMGEIDFHJIO.GetHashCode();
		}
		num ^= HLOHLCDGMDN.GetHashCode();
		num ^= JAJIGJJGAIM.GetHashCode();
		if (PEPIMFCFBBO != 0)
		{
			num ^= PEPIMFCFBBO.GetHashCode();
		}
		if (MKAHCMDLPJF != null)
		{
			num ^= HIMJPDMDOHB.GetHashCode();
		}
		if (IMHAGAPJHCN != 0)
		{
			num ^= IMHAGAPJHCN.GetHashCode();
		}
		if (BKIMBEIOEEO != 0.0)
		{
			num ^= BKIMBEIOEEO.GetHashCode();
		}
		if (LHNKFCFEPCO != 0)
		{
			num ^= LHNKFCFEPCO.GetHashCode();
		}
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		num ^= IMBJECEMFPI.GetHashCode();
		num ^= GJJPDCNFGJO.GetHashCode();
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (IKECKNMOMCF == null)
				{
					IKECKNMOMCF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IKECKNMOMCF);
				break;
			case 34u:
				if (OFONOPCFBCJ == null)
				{
					OFONOPCFBCJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OFONOPCFBCJ);
				break;
			case 40u:
			case 42u:
				HLOHLCDGMDN.AddEntriesFrom(NJLELAOLJLP, OLPLLCAIEHN);
				break;
			case 48u:
			case 50u:
				JAJIGJJGAIM.AddEntriesFrom(NJLELAOLJLP, MLNEELALPCJ);
				break;
			case 56u:
				PEPIMFCFBBO = NJLELAOLJLP.ReadInt32();
				break;
			case 66u:
				if (MKAHCMDLPJF == null)
				{
					MKAHCMDLPJF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MKAHCMDLPJF);
				break;
			case 72u:
				IMHAGAPJHCN = NJLELAOLJLP.ReadInt32();
				break;
			case 81u:
				BKIMBEIOEEO = NJLELAOLJLP.ReadDouble();
				break;
			case 88u:
				LHNKFCFEPCO = NJLELAOLJLP.ReadInt32();
				break;
			case 96u:
				ACHCCCDNPPM = NJLELAOLJLP.ReadInt32();
				break;
			case 104u:
			case 106u:
				IMBJECEMFPI.AddEntriesFrom(NJLELAOLJLP, KOHFONKEJBK);
				break;
			case 112u:
			case 114u:
				GJJPDCNFGJO.AddEntriesFrom(NJLELAOLJLP, LHICKGLOACH);
				break;
			case 120u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (IKECKNMOMCF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KHMILGGGDLF);
		}
		if (OFONOPCFBCJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMGEIDFHJIO);
		}
		num += HLOHLCDGMDN.CalculateSize(OLPLLCAIEHN);
		num += JAJIGJJGAIM.CalculateSize(MLNEELALPCJ);
		if (PEPIMFCFBBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PEPIMFCFBBO);
		}
		if (MKAHCMDLPJF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HIMJPDMDOHB);
		}
		if (IMHAGAPJHCN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IMHAGAPJHCN);
		}
		if (BKIMBEIOEEO != 0.0)
		{
			num += 9;
		}
		if (LHNKFCFEPCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LHNKFCFEPCO);
		}
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ACHCCCDNPPM);
		}
		num += IMBJECEMFPI.CalculateSize(KOHFONKEJBK);
		num += GJJPDCNFGJO.CalculateSize(LHICKGLOACH);
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OOPCDMFNNIE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DANBANMBJHL);
	}

	[DebuggerNonUserCode]
	public DANBANMBJHL()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
