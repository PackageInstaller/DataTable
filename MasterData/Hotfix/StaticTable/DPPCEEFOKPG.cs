using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DPPCEEFOKPG : FNJFJGIKAEC, IMessage<DPPCEEFOKPG>, IMessage, IEquatable<DPPCEEFOKPG>, IDeepCloneable<DPPCEEFOKPG>
{
	private static readonly MessageParser<DPPCEEFOKPG> MMNJJHHIGGP = new MessageParser<DPPCEEFOKPG>(() => new DPPCEEFOKPG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GAPDCEGNBHE = 2;

	private string PPJLBJGOFDA = "";

	public const int JHOAGLPPCNE = 3;

	private static readonly FieldCodec<uint> ONHJMCDNJJC = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> MNHIHCCGLBN = new RepeatedField<uint>();

	public const int HKKKCBGPEBO = 4;

	private uint FEJJBALAEIF;

	public const int NECNOFPNLIJ = 5;

	private string LANALCOGJDC = "";

	public const int COAIOEOCEJL = 6;

	private string MKGIPOGHEPC = "";

	[DebuggerNonUserCode]
	public static MessageParser<DPPCEEFOKPG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioBgmReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MBIPJPHPNEC
	{
		get
		{
			return PPJLBJGOFDA;
		}
		set
		{
			PPJLBJGOFDA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BBDOLBLPCNO => MNHIHCCGLBN;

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
	public string NPNNHOABEEE
	{
		get
		{
			return LANALCOGJDC;
		}
		set
		{
			LANALCOGJDC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ANIGDBPNDFE
	{
		get
		{
			return MKGIPOGHEPC;
		}
		set
		{
			MKGIPOGHEPC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string HDNMIECPCJN => MBIPJPHPNEC;

	public RepeatedField<uint> OALBLBHCHJH => BBDOLBLPCNO;

	public uint OFEAMDIDEMG => GMMDDKGEFAI;

	public string JKHGACPNEMP => NPNNHOABEEE;

	public string ELNHEKLHDIE => ANIGDBPNDFE;

	[DebuggerNonUserCode]
	public DPPCEEFOKPG Clone()
	{
		return new DPPCEEFOKPG(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MBIPJPHPNEC.Length != 0)
		{
			num ^= MBIPJPHPNEC.GetHashCode();
		}
		num ^= MNHIHCCGLBN.GetHashCode();
		if (GMMDDKGEFAI != 0)
		{
			num ^= GMMDDKGEFAI.GetHashCode();
		}
		if (NPNNHOABEEE.Length != 0)
		{
			num ^= NPNNHOABEEE.GetHashCode();
		}
		if (ANIGDBPNDFE.Length != 0)
		{
			num ^= ANIGDBPNDFE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DPPCEEFOKPG(DPPCEEFOKPG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPJLBJGOFDA = FAGMGGJEEDO.PPJLBJGOFDA;
		MNHIHCCGLBN = FAGMGGJEEDO.MNHIHCCGLBN.Clone();
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
		LANALCOGJDC = FAGMGGJEEDO.LANALCOGJDC;
		MKGIPOGHEPC = FAGMGGJEEDO.MKGIPOGHEPC;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DPPCEEFOKPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MBIPJPHPNEC.Length != 0)
			{
				MBIPJPHPNEC = FAGMGGJEEDO.MBIPJPHPNEC;
			}
			MNHIHCCGLBN.Add(FAGMGGJEEDO.MNHIHCCGLBN);
			if (FAGMGGJEEDO.GMMDDKGEFAI != 0)
			{
				GMMDDKGEFAI = FAGMGGJEEDO.GMMDDKGEFAI;
			}
			if (FAGMGGJEEDO.NPNNHOABEEE.Length != 0)
			{
				NPNNHOABEEE = FAGMGGJEEDO.NPNNHOABEEE;
			}
			if (FAGMGGJEEDO.ANIGDBPNDFE.Length != 0)
			{
				ANIGDBPNDFE = FAGMGGJEEDO.ANIGDBPNDFE;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DPPCEEFOKPG FAGMGGJEEDO)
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
		if (MBIPJPHPNEC != FAGMGGJEEDO.MBIPJPHPNEC)
		{
			return false;
		}
		if (!MNHIHCCGLBN.Equals(FAGMGGJEEDO.MNHIHCCGLBN))
		{
			return false;
		}
		if (GMMDDKGEFAI != FAGMGGJEEDO.GMMDDKGEFAI)
		{
			return false;
		}
		if (NPNNHOABEEE != FAGMGGJEEDO.NPNNHOABEEE)
		{
			return false;
		}
		if (ANIGDBPNDFE != FAGMGGJEEDO.ANIGDBPNDFE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DPPCEEFOKPG()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				MBIPJPHPNEC = NJLELAOLJLP.ReadString();
				break;
			case 24u:
			case 26u:
				MNHIHCCGLBN.AddEntriesFrom(NJLELAOLJLP, ONHJMCDNJJC);
				break;
			case 32u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				NPNNHOABEEE = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				ANIGDBPNDFE = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DPPCEEFOKPG);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MBIPJPHPNEC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MBIPJPHPNEC);
		}
		num += MNHIHCCGLBN.CalculateSize(ONHJMCDNJJC);
		if (GMMDDKGEFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMDDKGEFAI);
		}
		if (NPNNHOABEEE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NPNNHOABEEE);
		}
		if (ANIGDBPNDFE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ANIGDBPNDFE);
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
		if (MBIPJPHPNEC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MBIPJPHPNEC);
		}
		MNHIHCCGLBN.WriteTo(PIDKCNDGKEF, ONHJMCDNJJC);
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GMMDDKGEFAI);
		}
		if (NPNNHOABEEE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(NPNNHOABEEE);
		}
		if (ANIGDBPNDFE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(ANIGDBPNDFE);
		}
	}
}
