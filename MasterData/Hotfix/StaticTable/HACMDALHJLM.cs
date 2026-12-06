using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HACMDALHJLM : FNJFJGIKAEC, IMessage<HACMDALHJLM>, IMessage, IEquatable<HACMDALHJLM>, IDeepCloneable<HACMDALHJLM>
{
	private static readonly MessageParser<HACMDALHJLM> MMNJJHHIGGP = new MessageParser<HACMDALHJLM>(() => new HACMDALHJLM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NLIMCGOGFHH = 2;

	private static readonly FieldCodec<int> ADFGABAEHLB = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> PPFEPNHNFMI = new RepeatedField<int>();

	public const int FIDJINCMPLC = 3;

	private static readonly FieldCodec<int> CFDPADJLEPP = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> GBDLHCAPMKL = new RepeatedField<int>();

	public const int DNOFFIMNANN = 4;

	private static readonly FieldCodec<int> IBJMIDOJLKD = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> LDDAJOANOFE = new RepeatedField<int>();

	public const int DJIKKEJLEOJ = 5;

	private uint PMJNACHCLPD;

	[DebuggerNonUserCode]
	public static MessageParser<HACMDALHJLM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzIobjCostReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> IMIELNBDNDD => PPFEPNHNFMI;

	[DebuggerNonUserCode]
	public RepeatedField<int> MEPCOOMMAAK => GBDLHCAPMKL;

	[DebuggerNonUserCode]
	public RepeatedField<int> ANDJIDGGKCO => LDDAJOANOFE;

	[DebuggerNonUserCode]
	public uint EMPDGEHGJHE
	{
		get
		{
			return PMJNACHCLPD;
		}
		set
		{
			PMJNACHCLPD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<int> BNPJMIMLHEH => IMIELNBDNDD;

	public RepeatedField<int> IIGPMGCOMDM => MEPCOOMMAAK;

	public RepeatedField<int> BPIMMMILAEC => ANDJIDGGKCO;

	public uint FFHEKCLLDBA => EMPDGEHGJHE;

	[DebuggerNonUserCode]
	public HACMDALHJLM(HACMDALHJLM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPFEPNHNFMI = FAGMGGJEEDO.PPFEPNHNFMI.Clone();
		GBDLHCAPMKL = FAGMGGJEEDO.GBDLHCAPMKL.Clone();
		LDDAJOANOFE = FAGMGGJEEDO.LDDAJOANOFE.Clone();
		PMJNACHCLPD = FAGMGGJEEDO.PMJNACHCLPD;
	}

	[DebuggerNonUserCode]
	public bool Equals(HACMDALHJLM FAGMGGJEEDO)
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
		if (!PPFEPNHNFMI.Equals(FAGMGGJEEDO.PPFEPNHNFMI))
		{
			return false;
		}
		if (!GBDLHCAPMKL.Equals(FAGMGGJEEDO.GBDLHCAPMKL))
		{
			return false;
		}
		if (!LDDAJOANOFE.Equals(FAGMGGJEEDO.LDDAJOANOFE))
		{
			return false;
		}
		if (EMPDGEHGJHE != FAGMGGJEEDO.EMPDGEHGJHE)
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

	[DebuggerNonUserCode]
	public void MergeFrom(HACMDALHJLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			PPFEPNHNFMI.Add(FAGMGGJEEDO.PPFEPNHNFMI);
			GBDLHCAPMKL.Add(FAGMGGJEEDO.GBDLHCAPMKL);
			LDDAJOANOFE.Add(FAGMGGJEEDO.LDDAJOANOFE);
			if (FAGMGGJEEDO.EMPDGEHGJHE != 0)
			{
				EMPDGEHGJHE = FAGMGGJEEDO.EMPDGEHGJHE;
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
		num += PPFEPNHNFMI.CalculateSize(ADFGABAEHLB);
		num += GBDLHCAPMKL.CalculateSize(CFDPADJLEPP);
		num += LDDAJOANOFE.CalculateSize(IBJMIDOJLKD);
		if (EMPDGEHGJHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMPDGEHGJHE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HACMDALHJLM Clone()
	{
		return new HACMDALHJLM(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HACMDALHJLM);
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
				PPFEPNHNFMI.AddEntriesFrom(NJLELAOLJLP, ADFGABAEHLB);
				break;
			case 24u:
			case 26u:
				GBDLHCAPMKL.AddEntriesFrom(NJLELAOLJLP, CFDPADJLEPP);
				break;
			case 32u:
			case 34u:
				LDDAJOANOFE.AddEntriesFrom(NJLELAOLJLP, IBJMIDOJLKD);
				break;
			case 40u:
				EMPDGEHGJHE = NJLELAOLJLP.ReadUInt32();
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
		PPFEPNHNFMI.WriteTo(PIDKCNDGKEF, ADFGABAEHLB);
		GBDLHCAPMKL.WriteTo(PIDKCNDGKEF, CFDPADJLEPP);
		LDDAJOANOFE.WriteTo(PIDKCNDGKEF, IBJMIDOJLKD);
		if (EMPDGEHGJHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(EMPDGEHGJHE);
		}
	}

	[DebuggerNonUserCode]
	public HACMDALHJLM()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= PPFEPNHNFMI.GetHashCode();
		num ^= GBDLHCAPMKL.GetHashCode();
		num ^= LDDAJOANOFE.GetHashCode();
		if (EMPDGEHGJHE != 0)
		{
			num ^= EMPDGEHGJHE.GetHashCode();
		}
		return num;
	}
}
