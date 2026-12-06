using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JMPHNEHBHJA : FNJFJGIKAEC, IMessage<JMPHNEHBHJA>, IMessage, IEquatable<JMPHNEHBHJA>, IDeepCloneable<JMPHNEHBHJA>
{
	private static readonly MessageParser<JMPHNEHBHJA> MMNJJHHIGGP = new MessageParser<JMPHNEHBHJA>(() => new JMPHNEHBHJA());

	public const int AGGOEAKDMHO = 1;

	private uint DHHNBFIEKMD;

	public const int IDOMFJAEKEJ = 2;

	private uint FLGIAJCMGGK;

	public const int GLILDFPHKFB = 3;

	private JPKBLHJDOAI JOFANFCDEMJ;

	public const int NPMNFJMBFOK = 4;

	private uint IMAAIDCGDOI;

	public const int KICDFENHOAP = 5;

	private static readonly FieldCodec<uint> IMICOPDLJCM = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> PEDHLAFDCDH = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JMPHNEHBHJA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InfrastructurePositionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint LHFNJANHFHF
	{
		get
		{
			return DHHNBFIEKMD;
		}
		set
		{
			DHHNBFIEKMD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ICBLDAHKEAP
	{
		get
		{
			return FLGIAJCMGGK;
		}
		set
		{
			FLGIAJCMGGK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI AKFHKCHIBMI
	{
		get
		{
			return JOFANFCDEMJ;
		}
		set
		{
			JOFANFCDEMJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GCAIPKMMGDP
	{
		get
		{
			return IMAAIDCGDOI;
		}
		set
		{
			IMAAIDCGDOI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> ODBKLJDBKKO => PEDHLAFDCDH;

	public uint OALMJIINAGN => LHFNJANHFHF;

	public uint IJCIFKFGFHD => ICBLDAHKEAP;

	public JPKBLHJDOAI COGHLHBKPLH => AKFHKCHIBMI;

	public uint OIJHKKGJNJN => GCAIPKMMGDP;

	public RepeatedField<uint> OHDELCJNAKE => ODBKLJDBKKO;

	[DebuggerNonUserCode]
	public bool Equals(JMPHNEHBHJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LHFNJANHFHF != FAGMGGJEEDO.LHFNJANHFHF)
		{
			return false;
		}
		if (ICBLDAHKEAP != FAGMGGJEEDO.ICBLDAHKEAP)
		{
			return false;
		}
		if (!object.Equals(AKFHKCHIBMI, FAGMGGJEEDO.AKFHKCHIBMI))
		{
			return false;
		}
		if (GCAIPKMMGDP != FAGMGGJEEDO.GCAIPKMMGDP)
		{
			return false;
		}
		if (!PEDHLAFDCDH.Equals(FAGMGGJEEDO.PEDHLAFDCDH))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return LHFNJANHFHF;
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
				LHFNJANHFHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ICBLDAHKEAP = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (JOFANFCDEMJ == null)
				{
					JOFANFCDEMJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JOFANFCDEMJ);
				break;
			case 32u:
				GCAIPKMMGDP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				PEDHLAFDCDH.AddEntriesFrom(NJLELAOLJLP, IMICOPDLJCM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JMPHNEHBHJA(JMPHNEHBHJA FAGMGGJEEDO)
		: this()
	{
		DHHNBFIEKMD = FAGMGGJEEDO.DHHNBFIEKMD;
		FLGIAJCMGGK = FAGMGGJEEDO.FLGIAJCMGGK;
		AKFHKCHIBMI = ((FAGMGGJEEDO.JOFANFCDEMJ != null) ? FAGMGGJEEDO.AKFHKCHIBMI.Clone() : null);
		IMAAIDCGDOI = FAGMGGJEEDO.IMAAIDCGDOI;
		PEDHLAFDCDH = FAGMGGJEEDO.PEDHLAFDCDH.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JMPHNEHBHJA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JMPHNEHBHJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LHFNJANHFHF != 0)
		{
			LHFNJANHFHF = FAGMGGJEEDO.LHFNJANHFHF;
		}
		if (FAGMGGJEEDO.ICBLDAHKEAP != 0)
		{
			ICBLDAHKEAP = FAGMGGJEEDO.ICBLDAHKEAP;
		}
		if (FAGMGGJEEDO.JOFANFCDEMJ != null)
		{
			if (JOFANFCDEMJ == null)
			{
				JOFANFCDEMJ = new JPKBLHJDOAI();
			}
			AKFHKCHIBMI.MergeFrom(FAGMGGJEEDO.AKFHKCHIBMI);
		}
		if (FAGMGGJEEDO.GCAIPKMMGDP != 0)
		{
			GCAIPKMMGDP = FAGMGGJEEDO.GCAIPKMMGDP;
		}
		PEDHLAFDCDH.Add(FAGMGGJEEDO.PEDHLAFDCDH);
	}

	[DebuggerNonUserCode]
	public JMPHNEHBHJA Clone()
	{
		return new JMPHNEHBHJA(this);
	}

	[DebuggerNonUserCode]
	public JMPHNEHBHJA()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LHFNJANHFHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LHFNJANHFHF);
		}
		if (ICBLDAHKEAP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ICBLDAHKEAP);
		}
		if (JOFANFCDEMJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(AKFHKCHIBMI);
		}
		if (GCAIPKMMGDP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GCAIPKMMGDP);
		}
		PEDHLAFDCDH.WriteTo(PIDKCNDGKEF, IMICOPDLJCM);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LHFNJANHFHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHFNJANHFHF);
		}
		if (ICBLDAHKEAP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICBLDAHKEAP);
		}
		if (JOFANFCDEMJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AKFHKCHIBMI);
		}
		if (GCAIPKMMGDP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCAIPKMMGDP);
		}
		return num + PEDHLAFDCDH.CalculateSize(IMICOPDLJCM);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LHFNJANHFHF != 0)
		{
			num ^= LHFNJANHFHF.GetHashCode();
		}
		if (ICBLDAHKEAP != 0)
		{
			num ^= ICBLDAHKEAP.GetHashCode();
		}
		if (JOFANFCDEMJ != null)
		{
			num ^= AKFHKCHIBMI.GetHashCode();
		}
		if (GCAIPKMMGDP != 0)
		{
			num ^= GCAIPKMMGDP.GetHashCode();
		}
		return num ^ PEDHLAFDCDH.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
