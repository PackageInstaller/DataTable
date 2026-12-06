using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GCGANKFMJAM : FNJFJGIKAEC, IMessage<GCGANKFMJAM>, IMessage, IEquatable<GCGANKFMJAM>, IDeepCloneable<GCGANKFMJAM>
{
	private static readonly MessageParser<GCGANKFMJAM> MMNJJHHIGGP = new MessageParser<GCGANKFMJAM>(() => new GCGANKFMJAM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CMPDMAOMHLE = 2;

	private static readonly FieldCodec<uint> JLNBMCELAHI = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JLFDHCGGAPO = new RepeatedField<uint>();

	public const int BJDNKBADHDC = 3;

	private uint IBNJFHKNDHG;

	public const int OAGDAPAFHGH = 4;

	private static readonly FieldCodec<uint> COKGKCABEGB = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> ELFHNGOIDJF = new RepeatedField<uint>();

	public const int PNNOAOLCODH = 5;

	private uint NNGGLJCEEAB;

	public const int KIKFNFNMGKB = 6;

	private string JMFOEKLGFCI = "";

	public const int NPODHDAMNOI = 7;

	private uint HMIBAMICFIK;

	public const int HJAOMBKHNMB = 8;

	private string INMOACEACJM = "";

	public const int BLPCLJOMIFF = 9;

	private string GOANGODKIFA = "";

	public const int FPIDAAGGFEN = 10;

	private uint HMGJAPLOENC;

	[DebuggerNonUserCode]
	public static MessageParser<GCGANKFMJAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlotDormSentenceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> DICICPAMGPP => JLFDHCGGAPO;

	[DebuggerNonUserCode]
	public uint EDFFHNKLMBH
	{
		get
		{
			return IBNJFHKNDHG;
		}
		set
		{
			IBNJFHKNDHG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JGGJKJLLKIA => ELFHNGOIDJF;

	[DebuggerNonUserCode]
	public uint LLHBMHNNBMP
	{
		get
		{
			return NNGGLJCEEAB;
		}
		set
		{
			NNGGLJCEEAB = value;
		}
	}

	[DebuggerNonUserCode]
	public string DFIBHFFIEDF
	{
		get
		{
			return JMFOEKLGFCI;
		}
		set
		{
			JMFOEKLGFCI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KMOADEHGHGO
	{
		get
		{
			return HMIBAMICFIK;
		}
		set
		{
			HMIBAMICFIK = value;
		}
	}

	[DebuggerNonUserCode]
	public string OLEACPBGPIB
	{
		get
		{
			return INMOACEACJM;
		}
		set
		{
			INMOACEACJM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JODMODJEBCG
	{
		get
		{
			return GOANGODKIFA;
		}
		set
		{
			GOANGODKIFA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint PCCDLJMLPOJ
	{
		get
		{
			return HMGJAPLOENC;
		}
		set
		{
			HMGJAPLOENC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> OKCLHHKMOPA => DICICPAMGPP;

	public uint HCCCBKEPHLL => EDFFHNKLMBH;

	public RepeatedField<uint> GOKHKHBJDNO => JGGJKJLLKIA;

	public uint LDHIDAAEFFM => LLHBMHNNBMP;

	public string HKPFCJPBJHF => DFIBHFFIEDF;

	public uint KNKKOKLLMCC => KMOADEHGHGO;

	public string ODKPJDPIGOE => OLEACPBGPIB;

	public string EJEAFLAIJLG => JODMODJEBCG;

	public uint GFAAHBEGNOG => PCCDLJMLPOJ;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= JLFDHCGGAPO.GetHashCode();
		if (EDFFHNKLMBH != 0)
		{
			num ^= EDFFHNKLMBH.GetHashCode();
		}
		num ^= ELFHNGOIDJF.GetHashCode();
		if (LLHBMHNNBMP != 0)
		{
			num ^= LLHBMHNNBMP.GetHashCode();
		}
		if (DFIBHFFIEDF.Length != 0)
		{
			num ^= DFIBHFFIEDF.GetHashCode();
		}
		if (KMOADEHGHGO != 0)
		{
			num ^= KMOADEHGHGO.GetHashCode();
		}
		if (OLEACPBGPIB.Length != 0)
		{
			num ^= OLEACPBGPIB.GetHashCode();
		}
		if (JODMODJEBCG.Length != 0)
		{
			num ^= JODMODJEBCG.GetHashCode();
		}
		if (PCCDLJMLPOJ != 0)
		{
			num ^= PCCDLJMLPOJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GCGANKFMJAM()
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
			case 18u:
				JLFDHCGGAPO.AddEntriesFrom(NJLELAOLJLP, JLNBMCELAHI);
				break;
			case 24u:
				EDFFHNKLMBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				ELFHNGOIDJF.AddEntriesFrom(NJLELAOLJLP, COKGKCABEGB);
				break;
			case 40u:
				LLHBMHNNBMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				DFIBHFFIEDF = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				KMOADEHGHGO = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				OLEACPBGPIB = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				JODMODJEBCG = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				PCCDLJMLPOJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCGANKFMJAM);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += JLFDHCGGAPO.CalculateSize(JLNBMCELAHI);
		if (EDFFHNKLMBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDFFHNKLMBH);
		}
		num += ELFHNGOIDJF.CalculateSize(COKGKCABEGB);
		if (LLHBMHNNBMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LLHBMHNNBMP);
		}
		if (DFIBHFFIEDF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DFIBHFFIEDF);
		}
		if (KMOADEHGHGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMOADEHGHGO);
		}
		if (OLEACPBGPIB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OLEACPBGPIB);
		}
		if (JODMODJEBCG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JODMODJEBCG);
		}
		if (PCCDLJMLPOJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCCDLJMLPOJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(GCGANKFMJAM FAGMGGJEEDO)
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
		if (!JLFDHCGGAPO.Equals(FAGMGGJEEDO.JLFDHCGGAPO))
		{
			return false;
		}
		if (EDFFHNKLMBH != FAGMGGJEEDO.EDFFHNKLMBH)
		{
			return false;
		}
		if (!ELFHNGOIDJF.Equals(FAGMGGJEEDO.ELFHNGOIDJF))
		{
			return false;
		}
		if (LLHBMHNNBMP != FAGMGGJEEDO.LLHBMHNNBMP)
		{
			return false;
		}
		if (DFIBHFFIEDF != FAGMGGJEEDO.DFIBHFFIEDF)
		{
			return false;
		}
		if (KMOADEHGHGO != FAGMGGJEEDO.KMOADEHGHGO)
		{
			return false;
		}
		if (OLEACPBGPIB != FAGMGGJEEDO.OLEACPBGPIB)
		{
			return false;
		}
		if (JODMODJEBCG != FAGMGGJEEDO.JODMODJEBCG)
		{
			return false;
		}
		if (PCCDLJMLPOJ != FAGMGGJEEDO.PCCDLJMLPOJ)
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

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		JLFDHCGGAPO.WriteTo(PIDKCNDGKEF, JLNBMCELAHI);
		if (EDFFHNKLMBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EDFFHNKLMBH);
		}
		ELFHNGOIDJF.WriteTo(PIDKCNDGKEF, COKGKCABEGB);
		if (LLHBMHNNBMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LLHBMHNNBMP);
		}
		if (DFIBHFFIEDF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(DFIBHFFIEDF);
		}
		if (KMOADEHGHGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KMOADEHGHGO);
		}
		if (OLEACPBGPIB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(OLEACPBGPIB);
		}
		if (JODMODJEBCG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(JODMODJEBCG);
		}
		if (PCCDLJMLPOJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(PCCDLJMLPOJ);
		}
	}

	[DebuggerNonUserCode]
	public GCGANKFMJAM(GCGANKFMJAM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JLFDHCGGAPO = FAGMGGJEEDO.JLFDHCGGAPO.Clone();
		IBNJFHKNDHG = FAGMGGJEEDO.IBNJFHKNDHG;
		ELFHNGOIDJF = FAGMGGJEEDO.ELFHNGOIDJF.Clone();
		NNGGLJCEEAB = FAGMGGJEEDO.NNGGLJCEEAB;
		JMFOEKLGFCI = FAGMGGJEEDO.JMFOEKLGFCI;
		HMIBAMICFIK = FAGMGGJEEDO.HMIBAMICFIK;
		INMOACEACJM = FAGMGGJEEDO.INMOACEACJM;
		GOANGODKIFA = FAGMGGJEEDO.GOANGODKIFA;
		HMGJAPLOENC = FAGMGGJEEDO.HMGJAPLOENC;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GCGANKFMJAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			JLFDHCGGAPO.Add(FAGMGGJEEDO.JLFDHCGGAPO);
			if (FAGMGGJEEDO.EDFFHNKLMBH != 0)
			{
				EDFFHNKLMBH = FAGMGGJEEDO.EDFFHNKLMBH;
			}
			ELFHNGOIDJF.Add(FAGMGGJEEDO.ELFHNGOIDJF);
			if (FAGMGGJEEDO.LLHBMHNNBMP != 0)
			{
				LLHBMHNNBMP = FAGMGGJEEDO.LLHBMHNNBMP;
			}
			if (FAGMGGJEEDO.DFIBHFFIEDF.Length != 0)
			{
				DFIBHFFIEDF = FAGMGGJEEDO.DFIBHFFIEDF;
			}
			if (FAGMGGJEEDO.KMOADEHGHGO != 0)
			{
				KMOADEHGHGO = FAGMGGJEEDO.KMOADEHGHGO;
			}
			if (FAGMGGJEEDO.OLEACPBGPIB.Length != 0)
			{
				OLEACPBGPIB = FAGMGGJEEDO.OLEACPBGPIB;
			}
			if (FAGMGGJEEDO.JODMODJEBCG.Length != 0)
			{
				JODMODJEBCG = FAGMGGJEEDO.JODMODJEBCG;
			}
			if (FAGMGGJEEDO.PCCDLJMLPOJ != 0)
			{
				PCCDLJMLPOJ = FAGMGGJEEDO.PCCDLJMLPOJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public GCGANKFMJAM Clone()
	{
		return new GCGANKFMJAM(this);
	}
}
