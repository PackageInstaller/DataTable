using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BNKDCBLCCDK : FNJFJGIKAEC, IMessage<BNKDCBLCCDK>, IMessage, IEquatable<BNKDCBLCCDK>, IDeepCloneable<BNKDCBLCCDK>
{
	private static readonly MessageParser<BNKDCBLCCDK> MMNJJHHIGGP = new MessageParser<BNKDCBLCCDK>(() => new BNKDCBLCCDK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int MHMKHLLBLAG = 3;

	private uint BBFMEGMPIEK;

	public const int DLIDOPPJGDH = 4;

	private static readonly FieldCodec<int> OLDJNFCDIOE = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> HCBJODBMHIK = new RepeatedField<int>();

	public const int IOHGBIPMEKE = 5;

	private uint ADGEOJFGIIE;

	public const int HFOEIADPFPG = 6;

	private string DBNFABEGFGN = "";

	public const int HGDPAEDOMCG = 7;

	private uint NPLJLMHKGDE;

	public const int PMELOIBCIBB = 8;

	private string IBIDIJIADJI = "";

	public const int GIOJJBMODJF = 9;

	private string PIHCLPMHEIA = "";

	public const int ECPDOINNMHA = 10;

	private string OCMJAKIEKPG = "";

	public const int AHHMKHEDDBB = 11;

	private JPKBLHJDOAI MKHJOKPMOGM;

	public const int GOJFFCDLNFD = 12;

	private string IBNJABGEMHM = "";

	public const int MDOLPDPPFEO = 13;

	private string KMMNEOIDNEL = "";

	public const int EKCOKLAEJGP = 14;

	private string KECGNKDPHJE = "";

	public const int OCIGOELIEGE = 15;

	private string MFPHHOOKBBH = "";

	[DebuggerNonUserCode]
	public static MessageParser<BNKDCBLCCDK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootBuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKGEHCPMFDC
	{
		get
		{
			return BBFMEGMPIEK;
		}
		set
		{
			BBFMEGMPIEK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DDFILLABJKL => HCBJODBMHIK;

	[DebuggerNonUserCode]
	public uint NLDMDBNOAMN
	{
		get
		{
			return ADGEOJFGIIE;
		}
		set
		{
			ADGEOJFGIIE = value;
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
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	[DebuggerNonUserCode]
	public string HCIIKMGFMON
	{
		get
		{
			return IBIDIJIADJI;
		}
		set
		{
			IBIDIJIADJI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NKCMIKBKJDD
	{
		get
		{
			return PIHCLPMHEIA;
		}
		set
		{
			PIHCLPMHEIA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CIIIJPDCEIG
	{
		get
		{
			return OCMJAKIEKPG;
		}
		set
		{
			OCMJAKIEKPG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OCOOAOBGNGM
	{
		get
		{
			return MKHJOKPMOGM;
		}
		set
		{
			MKHJOKPMOGM = value;
		}
	}

	[DebuggerNonUserCode]
	public string IGPFHNLFAPE
	{
		get
		{
			return IBNJABGEMHM;
		}
		set
		{
			IBNJABGEMHM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LBFFHLHDPHF
	{
		get
		{
			return KMMNEOIDNEL;
		}
		set
		{
			KMMNEOIDNEL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DFJDBCDINJM
	{
		get
		{
			return KECGNKDPHJE;
		}
		set
		{
			KECGNKDPHJE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NAOOALFNBBD
	{
		get
		{
			return MFPHHOOKBBH;
		}
		set
		{
			MFPHHOOKBBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint IEELGIJIDAL => KKGEHCPMFDC;

	public RepeatedField<int> BLBAOLKJKLI => DDFILLABJKL;

	public uint NMKLMIDEPGB => NLDMDBNOAMN;

	public string KOEOHACHIOF => OAHHPBPBHIC;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public string PJNFGDILOBP => HCIIKMGFMON;

	public string HIKCPDNGBCC => NKCMIKBKJDD;

	public string HFHEIJMELJI => CIIIJPDCEIG;

	public JPKBLHJDOAI NMINKOKIIGE => OCOOAOBGNGM;

	public string BLLIHLPKDIG => IGPFHNLFAPE;

	public string KAFHEPNCPKM => LBFFHLHDPHF;

	public string NNHFAFCJOHA => DFJDBCDINJM;

	public string FCFGBGMLMBO => NAOOALFNBBD;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public BNKDCBLCCDK(BNKDCBLCCDK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		BBFMEGMPIEK = FAGMGGJEEDO.BBFMEGMPIEK;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK.Clone();
		ADGEOJFGIIE = FAGMGGJEEDO.ADGEOJFGIIE;
		DBNFABEGFGN = FAGMGGJEEDO.DBNFABEGFGN;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		IBIDIJIADJI = FAGMGGJEEDO.IBIDIJIADJI;
		PIHCLPMHEIA = FAGMGGJEEDO.PIHCLPMHEIA;
		OCMJAKIEKPG = FAGMGGJEEDO.OCMJAKIEKPG;
		OCOOAOBGNGM = ((FAGMGGJEEDO.MKHJOKPMOGM != null) ? FAGMGGJEEDO.OCOOAOBGNGM.Clone() : null);
		IBNJABGEMHM = FAGMGGJEEDO.IBNJABGEMHM;
		KMMNEOIDNEL = FAGMGGJEEDO.KMMNEOIDNEL;
		KECGNKDPHJE = FAGMGGJEEDO.KECGNKDPHJE;
		MFPHHOOKBBH = FAGMGGJEEDO.MFPHHOOKBBH;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BNKDCBLCCDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.KKGEHCPMFDC != 0)
		{
			KKGEHCPMFDC = FAGMGGJEEDO.KKGEHCPMFDC;
		}
		HCBJODBMHIK.Add(FAGMGGJEEDO.HCBJODBMHIK);
		if (FAGMGGJEEDO.NLDMDBNOAMN != 0)
		{
			NLDMDBNOAMN = FAGMGGJEEDO.NLDMDBNOAMN;
		}
		if (FAGMGGJEEDO.OAHHPBPBHIC.Length != 0)
		{
			OAHHPBPBHIC = FAGMGGJEEDO.OAHHPBPBHIC;
		}
		if (FAGMGGJEEDO.OIHOGHDOJED != 0)
		{
			OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
		}
		if (FAGMGGJEEDO.HCIIKMGFMON.Length != 0)
		{
			HCIIKMGFMON = FAGMGGJEEDO.HCIIKMGFMON;
		}
		if (FAGMGGJEEDO.NKCMIKBKJDD.Length != 0)
		{
			NKCMIKBKJDD = FAGMGGJEEDO.NKCMIKBKJDD;
		}
		if (FAGMGGJEEDO.CIIIJPDCEIG.Length != 0)
		{
			CIIIJPDCEIG = FAGMGGJEEDO.CIIIJPDCEIG;
		}
		if (FAGMGGJEEDO.MKHJOKPMOGM != null)
		{
			if (MKHJOKPMOGM == null)
			{
				MKHJOKPMOGM = new JPKBLHJDOAI();
			}
			OCOOAOBGNGM.MergeFrom(FAGMGGJEEDO.OCOOAOBGNGM);
		}
		if (FAGMGGJEEDO.IGPFHNLFAPE.Length != 0)
		{
			IGPFHNLFAPE = FAGMGGJEEDO.IGPFHNLFAPE;
		}
		if (FAGMGGJEEDO.LBFFHLHDPHF.Length != 0)
		{
			LBFFHLHDPHF = FAGMGGJEEDO.LBFFHLHDPHF;
		}
		if (FAGMGGJEEDO.DFJDBCDINJM.Length != 0)
		{
			DFJDBCDINJM = FAGMGGJEEDO.DFJDBCDINJM;
		}
		if (FAGMGGJEEDO.NAOOALFNBBD.Length != 0)
		{
			NAOOALFNBBD = FAGMGGJEEDO.NAOOALFNBBD;
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (KKGEHCPMFDC != 0)
		{
			num ^= KKGEHCPMFDC.GetHashCode();
		}
		num ^= HCBJODBMHIK.GetHashCode();
		if (NLDMDBNOAMN != 0)
		{
			num ^= NLDMDBNOAMN.GetHashCode();
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			num ^= OAHHPBPBHIC.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (HCIIKMGFMON.Length != 0)
		{
			num ^= HCIIKMGFMON.GetHashCode();
		}
		if (NKCMIKBKJDD.Length != 0)
		{
			num ^= NKCMIKBKJDD.GetHashCode();
		}
		if (CIIIJPDCEIG.Length != 0)
		{
			num ^= CIIIJPDCEIG.GetHashCode();
		}
		if (MKHJOKPMOGM != null)
		{
			num ^= OCOOAOBGNGM.GetHashCode();
		}
		if (IGPFHNLFAPE.Length != 0)
		{
			num ^= IGPFHNLFAPE.GetHashCode();
		}
		if (LBFFHLHDPHF.Length != 0)
		{
			num ^= LBFFHLHDPHF.GetHashCode();
		}
		if (DFJDBCDINJM.Length != 0)
		{
			num ^= DFJDBCDINJM.GetHashCode();
		}
		if (NAOOALFNBBD.Length != 0)
		{
			num ^= NAOOALFNBBD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (KKGEHCPMFDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKGEHCPMFDC);
		}
		num += HCBJODBMHIK.CalculateSize(OLDJNFCDIOE);
		if (NLDMDBNOAMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLDMDBNOAMN);
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OAHHPBPBHIC);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (HCIIKMGFMON.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HCIIKMGFMON);
		}
		if (NKCMIKBKJDD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NKCMIKBKJDD);
		}
		if (CIIIJPDCEIG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CIIIJPDCEIG);
		}
		if (MKHJOKPMOGM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OCOOAOBGNGM);
		}
		if (IGPFHNLFAPE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IGPFHNLFAPE);
		}
		if (LBFFHLHDPHF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LBFFHLHDPHF);
		}
		if (DFJDBCDINJM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DFJDBCDINJM);
		}
		if (NAOOALFNBBD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NAOOALFNBBD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (KKGEHCPMFDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KKGEHCPMFDC);
		}
		HCBJODBMHIK.WriteTo(PIDKCNDGKEF, OLDJNFCDIOE);
		if (NLDMDBNOAMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NLDMDBNOAMN);
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(OAHHPBPBHIC);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (HCIIKMGFMON.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(HCIIKMGFMON);
		}
		if (NKCMIKBKJDD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(NKCMIKBKJDD);
		}
		if (CIIIJPDCEIG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(CIIIJPDCEIG);
		}
		if (MKHJOKPMOGM != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(OCOOAOBGNGM);
		}
		if (IGPFHNLFAPE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(IGPFHNLFAPE);
		}
		if (LBFFHLHDPHF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(LBFFHLHDPHF);
		}
		if (DFJDBCDINJM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(DFJDBCDINJM);
		}
		if (NAOOALFNBBD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(NAOOALFNBBD);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BNKDCBLCCDK);
	}

	[DebuggerNonUserCode]
	public BNKDCBLCCDK Clone()
	{
		return new BNKDCBLCCDK(this);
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KKGEHCPMFDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				HCBJODBMHIK.AddEntriesFrom(NJLELAOLJLP, OLDJNFCDIOE);
				break;
			case 40u:
				NLDMDBNOAMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				OAHHPBPBHIC = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				HCIIKMGFMON = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				NKCMIKBKJDD = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				CIIIJPDCEIG = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				if (MKHJOKPMOGM == null)
				{
					MKHJOKPMOGM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MKHJOKPMOGM);
				break;
			case 98u:
				IGPFHNLFAPE = NJLELAOLJLP.ReadString();
				break;
			case 106u:
				LBFFHLHDPHF = NJLELAOLJLP.ReadString();
				break;
			case 114u:
				DFJDBCDINJM = NJLELAOLJLP.ReadString();
				break;
			case 122u:
				NAOOALFNBBD = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BNKDCBLCCDK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(BNKDCBLCCDK FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (KKGEHCPMFDC != FAGMGGJEEDO.KKGEHCPMFDC)
		{
			return false;
		}
		if (!HCBJODBMHIK.Equals(FAGMGGJEEDO.HCBJODBMHIK))
		{
			return false;
		}
		if (NLDMDBNOAMN != FAGMGGJEEDO.NLDMDBNOAMN)
		{
			return false;
		}
		if (OAHHPBPBHIC != FAGMGGJEEDO.OAHHPBPBHIC)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (HCIIKMGFMON != FAGMGGJEEDO.HCIIKMGFMON)
		{
			return false;
		}
		if (NKCMIKBKJDD != FAGMGGJEEDO.NKCMIKBKJDD)
		{
			return false;
		}
		if (CIIIJPDCEIG != FAGMGGJEEDO.CIIIJPDCEIG)
		{
			return false;
		}
		if (!object.Equals(OCOOAOBGNGM, FAGMGGJEEDO.OCOOAOBGNGM))
		{
			return false;
		}
		if (IGPFHNLFAPE != FAGMGGJEEDO.IGPFHNLFAPE)
		{
			return false;
		}
		if (LBFFHLHDPHF != FAGMGGJEEDO.LBFFHLHDPHF)
		{
			return false;
		}
		if (DFJDBCDINJM != FAGMGGJEEDO.DFJDBCDINJM)
		{
			return false;
		}
		if (NAOOALFNBBD != FAGMGGJEEDO.NAOOALFNBBD)
		{
			return false;
		}
		return true;
	}
}
