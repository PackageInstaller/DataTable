using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OJDEJMLFBJN : FNJFJGIKAEC, IMessage<OJDEJMLFBJN>, IMessage, IEquatable<OJDEJMLFBJN>, IDeepCloneable<OJDEJMLFBJN>
{
	private static readonly MessageParser<OJDEJMLFBJN> MMNJJHHIGGP = new MessageParser<OJDEJMLFBJN>(() => new OJDEJMLFBJN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AKODECCKBJA = 2;

	private static readonly FieldCodec<uint> IAPGJDOGHEF = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> GEDDMFNACBK = new RepeatedField<uint>();

	public const int NDEELFEOJPH = 3;

	private JPKBLHJDOAI DJJPLAAJILA;

	public const int IACJBJNCFBG = 4;

	private JPKBLHJDOAI LMNEODGEEKM;

	public const int CBGOFNJPDCN = 5;

	private JPKBLHJDOAI OMJGNMCFOME;

	public const int JBKNHBJJOFI = 6;

	private JPKBLHJDOAI HJBLMCLHMIC;

	public const int DDMGOGEGBBF = 7;

	private string PMMHMNNEOOG = "";

	public const int DINJBOEMMLN = 8;

	private string BDKELBCIJLG = "";

	public const int ADMNKBOAGKG = 9;

	private string DNDMMFGAMLL = "";

	[DebuggerNonUserCode]
	public static MessageParser<OJDEJMLFBJN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Avg3DContinuousPlayReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> HDDDFMNPHDD => GEDDMFNACBK;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HACGLEBJOAL
	{
		get
		{
			return DJJPLAAJILA;
		}
		set
		{
			DJJPLAAJILA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NLJEEHNANGG
	{
		get
		{
			return LMNEODGEEKM;
		}
		set
		{
			LMNEODGEEKM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI COCNGDAPMIE
	{
		get
		{
			return OMJGNMCFOME;
		}
		set
		{
			OMJGNMCFOME = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MPBFONEHHAM
	{
		get
		{
			return HJBLMCLHMIC;
		}
		set
		{
			HJBLMCLHMIC = value;
		}
	}

	[DebuggerNonUserCode]
	public string ECNLFDHHFPE
	{
		get
		{
			return PMMHMNNEOOG;
		}
		set
		{
			PMMHMNNEOOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LKPALHIIGDK
	{
		get
		{
			return BDKELBCIJLG;
		}
		set
		{
			BDKELBCIJLG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HKHMAIDDLFL
	{
		get
		{
			return DNDMMFGAMLL;
		}
		set
		{
			DNDMMFGAMLL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> NBDEMEMMCEN => HDDDFMNPHDD;

	public JPKBLHJDOAI KCMOFNBPBLH => HACGLEBJOAL;

	public JPKBLHJDOAI HKPNEIEPGOF => NLJEEHNANGG;

	public JPKBLHJDOAI EODNFGEALAM => COCNGDAPMIE;

	public JPKBLHJDOAI ENCPOGELHHH => MPBFONEHHAM;

	public string ABMLBCGGJEH => ECNLFDHHFPE;

	public string EEJLBAIBKED => LKPALHIIGDK;

	public string ACBCOBMCLGE => HKHMAIDDLFL;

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
				GEDDMFNACBK.AddEntriesFrom(NJLELAOLJLP, IAPGJDOGHEF);
				break;
			case 26u:
				if (DJJPLAAJILA == null)
				{
					DJJPLAAJILA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DJJPLAAJILA);
				break;
			case 34u:
				if (LMNEODGEEKM == null)
				{
					LMNEODGEEKM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMNEODGEEKM);
				break;
			case 42u:
				if (OMJGNMCFOME == null)
				{
					OMJGNMCFOME = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OMJGNMCFOME);
				break;
			case 50u:
				if (HJBLMCLHMIC == null)
				{
					HJBLMCLHMIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HJBLMCLHMIC);
				break;
			case 58u:
				ECNLFDHHFPE = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				LKPALHIIGDK = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				HKHMAIDDLFL = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public OJDEJMLFBJN()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OJDEJMLFBJN);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OJDEJMLFBJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		GEDDMFNACBK.Add(FAGMGGJEEDO.GEDDMFNACBK);
		if (FAGMGGJEEDO.DJJPLAAJILA != null)
		{
			if (DJJPLAAJILA == null)
			{
				DJJPLAAJILA = new JPKBLHJDOAI();
			}
			HACGLEBJOAL.MergeFrom(FAGMGGJEEDO.HACGLEBJOAL);
		}
		if (FAGMGGJEEDO.LMNEODGEEKM != null)
		{
			if (LMNEODGEEKM == null)
			{
				LMNEODGEEKM = new JPKBLHJDOAI();
			}
			NLJEEHNANGG.MergeFrom(FAGMGGJEEDO.NLJEEHNANGG);
		}
		if (FAGMGGJEEDO.OMJGNMCFOME != null)
		{
			if (OMJGNMCFOME == null)
			{
				OMJGNMCFOME = new JPKBLHJDOAI();
			}
			COCNGDAPMIE.MergeFrom(FAGMGGJEEDO.COCNGDAPMIE);
		}
		if (FAGMGGJEEDO.HJBLMCLHMIC != null)
		{
			if (HJBLMCLHMIC == null)
			{
				HJBLMCLHMIC = new JPKBLHJDOAI();
			}
			MPBFONEHHAM.MergeFrom(FAGMGGJEEDO.MPBFONEHHAM);
		}
		if (FAGMGGJEEDO.ECNLFDHHFPE.Length != 0)
		{
			ECNLFDHHFPE = FAGMGGJEEDO.ECNLFDHHFPE;
		}
		if (FAGMGGJEEDO.LKPALHIIGDK.Length != 0)
		{
			LKPALHIIGDK = FAGMGGJEEDO.LKPALHIIGDK;
		}
		if (FAGMGGJEEDO.HKHMAIDDLFL.Length != 0)
		{
			HKHMAIDDLFL = FAGMGGJEEDO.HKHMAIDDLFL;
		}
	}

	[DebuggerNonUserCode]
	public OJDEJMLFBJN(OJDEJMLFBJN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GEDDMFNACBK = FAGMGGJEEDO.GEDDMFNACBK.Clone();
		HACGLEBJOAL = ((FAGMGGJEEDO.DJJPLAAJILA != null) ? FAGMGGJEEDO.HACGLEBJOAL.Clone() : null);
		NLJEEHNANGG = ((FAGMGGJEEDO.LMNEODGEEKM != null) ? FAGMGGJEEDO.NLJEEHNANGG.Clone() : null);
		COCNGDAPMIE = ((FAGMGGJEEDO.OMJGNMCFOME != null) ? FAGMGGJEEDO.COCNGDAPMIE.Clone() : null);
		MPBFONEHHAM = ((FAGMGGJEEDO.HJBLMCLHMIC != null) ? FAGMGGJEEDO.MPBFONEHHAM.Clone() : null);
		PMMHMNNEOOG = FAGMGGJEEDO.PMMHMNNEOOG;
		BDKELBCIJLG = FAGMGGJEEDO.BDKELBCIJLG;
		DNDMMFGAMLL = FAGMGGJEEDO.DNDMMFGAMLL;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		GEDDMFNACBK.WriteTo(PIDKCNDGKEF, IAPGJDOGHEF);
		if (DJJPLAAJILA != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(HACGLEBJOAL);
		}
		if (LMNEODGEEKM != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(NLJEEHNANGG);
		}
		if (OMJGNMCFOME != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(COCNGDAPMIE);
		}
		if (HJBLMCLHMIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(MPBFONEHHAM);
		}
		if (ECNLFDHHFPE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(ECNLFDHHFPE);
		}
		if (LKPALHIIGDK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(LKPALHIIGDK);
		}
		if (HKHMAIDDLFL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(HKHMAIDDLFL);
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
		num ^= GEDDMFNACBK.GetHashCode();
		if (DJJPLAAJILA != null)
		{
			num ^= HACGLEBJOAL.GetHashCode();
		}
		if (LMNEODGEEKM != null)
		{
			num ^= NLJEEHNANGG.GetHashCode();
		}
		if (OMJGNMCFOME != null)
		{
			num ^= COCNGDAPMIE.GetHashCode();
		}
		if (HJBLMCLHMIC != null)
		{
			num ^= MPBFONEHHAM.GetHashCode();
		}
		if (ECNLFDHHFPE.Length != 0)
		{
			num ^= ECNLFDHHFPE.GetHashCode();
		}
		if (LKPALHIIGDK.Length != 0)
		{
			num ^= LKPALHIIGDK.GetHashCode();
		}
		if (HKHMAIDDLFL.Length != 0)
		{
			num ^= HKHMAIDDLFL.GetHashCode();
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
		num += GEDDMFNACBK.CalculateSize(IAPGJDOGHEF);
		if (DJJPLAAJILA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HACGLEBJOAL);
		}
		if (LMNEODGEEKM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLJEEHNANGG);
		}
		if (OMJGNMCFOME != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(COCNGDAPMIE);
		}
		if (HJBLMCLHMIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MPBFONEHHAM);
		}
		if (ECNLFDHHFPE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ECNLFDHHFPE);
		}
		if (LKPALHIIGDK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LKPALHIIGDK);
		}
		if (HKHMAIDDLFL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HKHMAIDDLFL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(OJDEJMLFBJN FAGMGGJEEDO)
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
		if (!GEDDMFNACBK.Equals(FAGMGGJEEDO.GEDDMFNACBK))
		{
			return false;
		}
		if (!object.Equals(HACGLEBJOAL, FAGMGGJEEDO.HACGLEBJOAL))
		{
			return false;
		}
		if (!object.Equals(NLJEEHNANGG, FAGMGGJEEDO.NLJEEHNANGG))
		{
			return false;
		}
		if (!object.Equals(COCNGDAPMIE, FAGMGGJEEDO.COCNGDAPMIE))
		{
			return false;
		}
		if (!object.Equals(MPBFONEHHAM, FAGMGGJEEDO.MPBFONEHHAM))
		{
			return false;
		}
		if (ECNLFDHHFPE != FAGMGGJEEDO.ECNLFDHHFPE)
		{
			return false;
		}
		if (LKPALHIIGDK != FAGMGGJEEDO.LKPALHIIGDK)
		{
			return false;
		}
		if (HKHMAIDDLFL != FAGMGGJEEDO.HKHMAIDDLFL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OJDEJMLFBJN Clone()
	{
		return new OJDEJMLFBJN(this);
	}
}
