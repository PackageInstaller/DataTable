using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OMIONEBGOJB : FNJFJGIKAEC, IMessage<OMIONEBGOJB>, IMessage, IEquatable<OMIONEBGOJB>, IDeepCloneable<OMIONEBGOJB>
{
	private static readonly MessageParser<OMIONEBGOJB> MMNJJHHIGGP = new MessageParser<OMIONEBGOJB>(() => new OMIONEBGOJB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private MKHGICGKFKH GCMIOPOCHGH;

	public const int FPHOAPANIHC = 3;

	private static readonly FieldCodec<int> FLONBKHPOND = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> POPDACDONAC = new RepeatedField<int>();

	public const int OOKFLDGBEJH = 4;

	private static readonly FieldCodec<int> KKLCLKMHIBE = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> BPBEJINANDP = new RepeatedField<int>();

	public const int KGHILKFEHDJ = 5;

	private static readonly FieldCodec<int> AAKJFMKGIDE = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> HHHBIIPCIKI = new RepeatedField<int>();

	public const int ILHHDPPGMBD = 6;

	private static readonly FieldCodec<int> CBEALFAJCNI = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> KLECMPGFKMD = new RepeatedField<int>();

	public const int FBMELGGHDHA = 7;

	private int FLFOEKPLICD;

	public const int PFDBLELNPFN = 8;

	private string OOFBAJAONDG = "";

	[DebuggerNonUserCode]
	public static MessageParser<OMIONEBGOJB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTargetConditionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MKHGICGKFKH NLCEOGLCJCH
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
	public RepeatedField<int> EIJHCFIFEOE => POPDACDONAC;

	[DebuggerNonUserCode]
	public RepeatedField<int> MOMDNMIEKKE => BPBEJINANDP;

	[DebuggerNonUserCode]
	public RepeatedField<int> PNKOHEKIGCP => HHHBIIPCIKI;

	[DebuggerNonUserCode]
	public RepeatedField<int> ICEANNMBOCO => KLECMPGFKMD;

	[DebuggerNonUserCode]
	public int PLOJGEPEHHL
	{
		get
		{
			return FLFOEKPLICD;
		}
		set
		{
			FLFOEKPLICD = value;
		}
	}

	[DebuggerNonUserCode]
	public string PNEHGJGMHPK
	{
		get
		{
			return OOFBAJAONDG;
		}
		set
		{
			OOFBAJAONDG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public MKHGICGKFKH PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<int> BGHNGDJOPPC => EIJHCFIFEOE;

	public RepeatedField<int> MLFAICGELIL => MOMDNMIEKKE;

	public RepeatedField<int> MOJFFFDCIOM => PNKOHEKIGCP;

	public RepeatedField<int> BJLEOIPFPBO => ICEANNMBOCO;

	public int CCFNJIAIHMB => PLOJGEPEHHL;

	public string GDOIMPJOAPF => PNEHGJGMHPK;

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
				GCMIOPOCHGH = (MKHGICGKFKH)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
			case 26u:
				POPDACDONAC.AddEntriesFrom(NJLELAOLJLP, FLONBKHPOND);
				break;
			case 32u:
			case 34u:
				BPBEJINANDP.AddEntriesFrom(NJLELAOLJLP, KKLCLKMHIBE);
				break;
			case 40u:
			case 42u:
				HHHBIIPCIKI.AddEntriesFrom(NJLELAOLJLP, AAKJFMKGIDE);
				break;
			case 48u:
			case 50u:
				KLECMPGFKMD.AddEntriesFrom(NJLELAOLJLP, CBEALFAJCNI);
				break;
			case 56u:
				PLOJGEPEHHL = NJLELAOLJLP.ReadInt32();
				break;
			case 66u:
				PNEHGJGMHPK = NJLELAOLJLP.ReadString();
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != MKHGICGKFKH.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= POPDACDONAC.GetHashCode();
		num ^= BPBEJINANDP.GetHashCode();
		num ^= HHHBIIPCIKI.GetHashCode();
		num ^= KLECMPGFKMD.GetHashCode();
		if (PLOJGEPEHHL != 0)
		{
			num ^= PLOJGEPEHHL.GetHashCode();
		}
		if (PNEHGJGMHPK.Length != 0)
		{
			num ^= PNEHGJGMHPK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OMIONEBGOJB);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OMIONEBGOJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != MKHGICGKFKH.None)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			POPDACDONAC.Add(FAGMGGJEEDO.POPDACDONAC);
			BPBEJINANDP.Add(FAGMGGJEEDO.BPBEJINANDP);
			HHHBIIPCIKI.Add(FAGMGGJEEDO.HHHBIIPCIKI);
			KLECMPGFKMD.Add(FAGMGGJEEDO.KLECMPGFKMD);
			if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
			{
				PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
			}
			if (FAGMGGJEEDO.PNEHGJGMHPK.Length != 0)
			{
				PNEHGJGMHPK = FAGMGGJEEDO.PNEHGJGMHPK;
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
		if (NLCEOGLCJCH != MKHGICGKFKH.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		POPDACDONAC.WriteTo(PIDKCNDGKEF, FLONBKHPOND);
		BPBEJINANDP.WriteTo(PIDKCNDGKEF, KKLCLKMHIBE);
		HHHBIIPCIKI.WriteTo(PIDKCNDGKEF, AAKJFMKGIDE);
		KLECMPGFKMD.WriteTo(PIDKCNDGKEF, CBEALFAJCNI);
		if (PLOJGEPEHHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(PLOJGEPEHHL);
		}
		if (PNEHGJGMHPK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(PNEHGJGMHPK);
		}
	}

	[DebuggerNonUserCode]
	public OMIONEBGOJB Clone()
	{
		return new OMIONEBGOJB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(OMIONEBGOJB FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!POPDACDONAC.Equals(FAGMGGJEEDO.POPDACDONAC))
		{
			return false;
		}
		if (!BPBEJINANDP.Equals(FAGMGGJEEDO.BPBEJINANDP))
		{
			return false;
		}
		if (!HHHBIIPCIKI.Equals(FAGMGGJEEDO.HHHBIIPCIKI))
		{
			return false;
		}
		if (!KLECMPGFKMD.Equals(FAGMGGJEEDO.KLECMPGFKMD))
		{
			return false;
		}
		if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
		{
			return false;
		}
		if (PNEHGJGMHPK != FAGMGGJEEDO.PNEHGJGMHPK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OMIONEBGOJB(OMIONEBGOJB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		POPDACDONAC = FAGMGGJEEDO.POPDACDONAC.Clone();
		BPBEJINANDP = FAGMGGJEEDO.BPBEJINANDP.Clone();
		HHHBIIPCIKI = FAGMGGJEEDO.HHHBIIPCIKI.Clone();
		KLECMPGFKMD = FAGMGGJEEDO.KLECMPGFKMD.Clone();
		FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
		OOFBAJAONDG = FAGMGGJEEDO.OOFBAJAONDG;
	}

	[DebuggerNonUserCode]
	public OMIONEBGOJB()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != MKHGICGKFKH.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		num += POPDACDONAC.CalculateSize(FLONBKHPOND);
		num += BPBEJINANDP.CalculateSize(KKLCLKMHIBE);
		num += HHHBIIPCIKI.CalculateSize(AAKJFMKGIDE);
		num += KLECMPGFKMD.CalculateSize(CBEALFAJCNI);
		if (PLOJGEPEHHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PLOJGEPEHHL);
		}
		if (PNEHGJGMHPK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PNEHGJGMHPK);
		}
		return num;
	}
}
