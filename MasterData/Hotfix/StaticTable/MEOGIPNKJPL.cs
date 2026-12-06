using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MEOGIPNKJPL : FNJFJGIKAEC, IMessage<MEOGIPNKJPL>, IMessage, IEquatable<MEOGIPNKJPL>, IDeepCloneable<MEOGIPNKJPL>
{
	private static readonly MessageParser<MEOGIPNKJPL> MMNJJHHIGGP = new MessageParser<MEOGIPNKJPL>(() => new MEOGIPNKJPL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AKIKOIJLKDM = 2;

	private uint HKPNHKPDALJ;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int GBICMMOKGKL = 4;

	private static readonly MapField<string, string>.Codec IEJNNPHGJOE = new MapField<string, string>.Codec(FieldCodec.ForString(10u), FieldCodec.ForString(18u), 34u);

	private readonly MapField<string, string> NOIKBMKNGPH = new MapField<string, string>();

	public const int PFDBLELNPFN = 5;

	private static readonly FieldCodec<uint> PAHDBKJOPMG = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> OOFBAJAONDG = new RepeatedField<uint>();

	public const int NOHDEBFPAHF = 6;

	private static readonly FieldCodec<uint> FPKINHICECA = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> KEELEFHIMFO = new RepeatedField<uint>();

	public const int PCOHKLDAGIG = 7;

	private uint MNJKIFFDCGF;

	public const int CAFEGBAGEFN = 8;

	private uint LOAENAGFBHH;

	public const int MBLKNPHKEEJ = 9;

	private string DFPAOACJJKP = "";

	[DebuggerNonUserCode]
	public static MessageParser<MEOGIPNKJPL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityPlatformTriggerReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MAGGIFBPLNC
	{
		get
		{
			return HKPNHKPDALJ;
		}
		set
		{
			HKPNHKPDALJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<string, string> NEMCFNGIKKB => NOIKBMKNGPH;

	[DebuggerNonUserCode]
	public RepeatedField<uint> PNEHGJGMHPK => OOFBAJAONDG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> PGKHFAIIAJA => KEELEFHIMFO;

	[DebuggerNonUserCode]
	public uint IAFJDOGNNLM
	{
		get
		{
			return MNJKIFFDCGF;
		}
		set
		{
			MNJKIFFDCGF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JILLNHKEAKG
	{
		get
		{
			return LOAENAGFBHH;
		}
		set
		{
			LOAENAGFBHH = value;
		}
	}

	[DebuggerNonUserCode]
	public string GEPGONNMGBP
	{
		get
		{
			return DFPAOACJJKP;
		}
		set
		{
			DFPAOACJJKP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LPMIOKGKPDM => MAGGIFBPLNC;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public MapField<string, string> KADMGCKFHND => NEMCFNGIKKB;

	public RepeatedField<uint> GDOIMPJOAPF => PNEHGJGMHPK;

	public RepeatedField<uint> KKFIKCIJABG => PGKHFAIIAJA;

	public uint CIKJEHLNBCI => IAFJDOGNNLM;

	public uint BCOFIECKBCB => JILLNHKEAKG;

	public string OEGJLBAHNMI => GEPGONNMGBP;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MAGGIFBPLNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MAGGIFBPLNC);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		NOIKBMKNGPH.WriteTo(PIDKCNDGKEF, IEJNNPHGJOE);
		OOFBAJAONDG.WriteTo(PIDKCNDGKEF, PAHDBKJOPMG);
		KEELEFHIMFO.WriteTo(PIDKCNDGKEF, FPKINHICECA);
		if (IAFJDOGNNLM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IAFJDOGNNLM);
		}
		if (JILLNHKEAKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JILLNHKEAKG);
		}
		if (GEPGONNMGBP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(GEPGONNMGBP);
		}
	}

	[DebuggerNonUserCode]
	public MEOGIPNKJPL Clone()
	{
		return new MEOGIPNKJPL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(MEOGIPNKJPL FAGMGGJEEDO)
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
		if (MAGGIFBPLNC != FAGMGGJEEDO.MAGGIFBPLNC)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!NEMCFNGIKKB.Equals(FAGMGGJEEDO.NEMCFNGIKKB))
		{
			return false;
		}
		if (!OOFBAJAONDG.Equals(FAGMGGJEEDO.OOFBAJAONDG))
		{
			return false;
		}
		if (!KEELEFHIMFO.Equals(FAGMGGJEEDO.KEELEFHIMFO))
		{
			return false;
		}
		if (IAFJDOGNNLM != FAGMGGJEEDO.IAFJDOGNNLM)
		{
			return false;
		}
		if (JILLNHKEAKG != FAGMGGJEEDO.JILLNHKEAKG)
		{
			return false;
		}
		if (GEPGONNMGBP != FAGMGGJEEDO.GEPGONNMGBP)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public MEOGIPNKJPL(MEOGIPNKJPL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HKPNHKPDALJ = FAGMGGJEEDO.HKPNHKPDALJ;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		NOIKBMKNGPH = FAGMGGJEEDO.NOIKBMKNGPH.Clone();
		OOFBAJAONDG = FAGMGGJEEDO.OOFBAJAONDG.Clone();
		KEELEFHIMFO = FAGMGGJEEDO.KEELEFHIMFO.Clone();
		MNJKIFFDCGF = FAGMGGJEEDO.MNJKIFFDCGF;
		LOAENAGFBHH = FAGMGGJEEDO.LOAENAGFBHH;
		DFPAOACJJKP = FAGMGGJEEDO.DFPAOACJJKP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MAGGIFBPLNC != 0)
		{
			num ^= MAGGIFBPLNC.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= NEMCFNGIKKB.GetHashCode();
		num ^= OOFBAJAONDG.GetHashCode();
		num ^= KEELEFHIMFO.GetHashCode();
		if (IAFJDOGNNLM != 0)
		{
			num ^= IAFJDOGNNLM.GetHashCode();
		}
		if (JILLNHKEAKG != 0)
		{
			num ^= JILLNHKEAKG.GetHashCode();
		}
		if (GEPGONNMGBP.Length != 0)
		{
			num ^= GEPGONNMGBP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MEOGIPNKJPL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MAGGIFBPLNC != 0)
			{
				MAGGIFBPLNC = FAGMGGJEEDO.MAGGIFBPLNC;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			NOIKBMKNGPH.Add(FAGMGGJEEDO.NOIKBMKNGPH);
			OOFBAJAONDG.Add(FAGMGGJEEDO.OOFBAJAONDG);
			KEELEFHIMFO.Add(FAGMGGJEEDO.KEELEFHIMFO);
			if (FAGMGGJEEDO.IAFJDOGNNLM != 0)
			{
				IAFJDOGNNLM = FAGMGGJEEDO.IAFJDOGNNLM;
			}
			if (FAGMGGJEEDO.JILLNHKEAKG != 0)
			{
				JILLNHKEAKG = FAGMGGJEEDO.JILLNHKEAKG;
			}
			if (FAGMGGJEEDO.GEPGONNMGBP.Length != 0)
			{
				GEPGONNMGBP = FAGMGGJEEDO.GEPGONNMGBP;
			}
		}
	}

	[DebuggerNonUserCode]
	public MEOGIPNKJPL()
	{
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
				MAGGIFBPLNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				NOIKBMKNGPH.AddEntriesFrom(NJLELAOLJLP, IEJNNPHGJOE);
				break;
			case 40u:
			case 42u:
				OOFBAJAONDG.AddEntriesFrom(NJLELAOLJLP, PAHDBKJOPMG);
				break;
			case 48u:
			case 50u:
				KEELEFHIMFO.AddEntriesFrom(NJLELAOLJLP, FPKINHICECA);
				break;
			case 56u:
				IAFJDOGNNLM = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JILLNHKEAKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				GEPGONNMGBP = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MAGGIFBPLNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAGGIFBPLNC);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += NOIKBMKNGPH.CalculateSize(IEJNNPHGJOE);
		num += OOFBAJAONDG.CalculateSize(PAHDBKJOPMG);
		num += KEELEFHIMFO.CalculateSize(FPKINHICECA);
		if (IAFJDOGNNLM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAFJDOGNNLM);
		}
		if (JILLNHKEAKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JILLNHKEAKG);
		}
		if (GEPGONNMGBP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GEPGONNMGBP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MEOGIPNKJPL);
	}
}
