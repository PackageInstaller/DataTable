using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MBLBNOEKLJI : FNJFJGIKAEC, IMessage<MBLBNOEKLJI>, IMessage, IEquatable<MBLBNOEKLJI>, IDeepCloneable<MBLBNOEKLJI>
{
	private static readonly MessageParser<MBLBNOEKLJI> MMNJJHHIGGP = new MessageParser<MBLBNOEKLJI>(() => new MBLBNOEKLJI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGKFBHKANLA = 2;

	private int ANIGEPFCIAD;

	public const int GOAKGKMLPPE = 3;

	private static readonly FieldCodec<uint> KEEMHPJMHHF = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> BCLFDFOLLNA = new RepeatedField<uint>();

	public const int IBBIHMDJMON = 4;

	private static readonly FieldCodec<uint> AOKJGMGCINI = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> PCFPMIJGFPO = new RepeatedField<uint>();

	public const int BJPCGFDBFOA = 5;

	private static readonly MapField<uint, uint>.Codec NNAPOLKBIJL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> BNAEAELJFHN = new MapField<uint, uint>();

	public const int HFNEDOLDPOE = 6;

	private int JCJCNHJNLHA;

	public const int KJPOHIJDBFF = 7;

	private int JEHGPFCKICG;

	[DebuggerNonUserCode]
	public static MessageParser<MBLBNOEKLJI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSentinelInfluenceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CLJHAJIHAEL => BCLFDFOLLNA;

	[DebuggerNonUserCode]
	public RepeatedField<uint> NJAPFKJDJBP => PCFPMIJGFPO;

	[DebuggerNonUserCode]
	public MapField<uint, uint> DMLLCKODJPJ => BNAEAELJFHN;

	[DebuggerNonUserCode]
	public int BJHCINKIEBB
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
	public int FMAFCJEAAIC
	{
		get
		{
			return JEHGPFCKICG;
		}
		set
		{
			JEHGPFCKICG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int JJDBINEHHEK => CBLHHMLLKCE;

	public RepeatedField<uint> AOGAMIDKDJH => CLJHAJIHAEL;

	public RepeatedField<uint> FOFDDIEMHCJ => NJAPFKJDJBP;

	public MapField<uint, uint> MPFHCBCHIEE => DMLLCKODJPJ;

	public int NLNIODAMACF => BJHCINKIEBB;

	public int CFFCLJAAJAF => FMAFCJEAAIC;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MBLBNOEKLJI);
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
				CBLHHMLLKCE = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
			case 26u:
				BCLFDFOLLNA.AddEntriesFrom(NJLELAOLJLP, KEEMHPJMHHF);
				break;
			case 32u:
			case 34u:
				PCFPMIJGFPO.AddEntriesFrom(NJLELAOLJLP, AOKJGMGCINI);
				break;
			case 42u:
				BNAEAELJFHN.AddEntriesFrom(NJLELAOLJLP, NNAPOLKBIJL);
				break;
			case 48u:
				BJHCINKIEBB = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				FMAFCJEAAIC = NJLELAOLJLP.ReadInt32();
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
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(CBLHHMLLKCE);
		}
		BCLFDFOLLNA.WriteTo(PIDKCNDGKEF, KEEMHPJMHHF);
		PCFPMIJGFPO.WriteTo(PIDKCNDGKEF, AOKJGMGCINI);
		BNAEAELJFHN.WriteTo(PIDKCNDGKEF, NNAPOLKBIJL);
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(BJHCINKIEBB);
		}
		if (FMAFCJEAAIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(FMAFCJEAAIC);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MBLBNOEKLJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			BCLFDFOLLNA.Add(FAGMGGJEEDO.BCLFDFOLLNA);
			PCFPMIJGFPO.Add(FAGMGGJEEDO.PCFPMIJGFPO);
			BNAEAELJFHN.Add(FAGMGGJEEDO.BNAEAELJFHN);
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.FMAFCJEAAIC != 0)
			{
				FMAFCJEAAIC = FAGMGGJEEDO.FMAFCJEAAIC;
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
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CBLHHMLLKCE);
		}
		num += BCLFDFOLLNA.CalculateSize(KEEMHPJMHHF);
		num += PCFPMIJGFPO.CalculateSize(AOKJGMGCINI);
		num += BNAEAELJFHN.CalculateSize(NNAPOLKBIJL);
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHCINKIEBB);
		}
		if (FMAFCJEAAIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FMAFCJEAAIC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		num ^= BCLFDFOLLNA.GetHashCode();
		num ^= PCFPMIJGFPO.GetHashCode();
		num ^= DMLLCKODJPJ.GetHashCode();
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (FMAFCJEAAIC != 0)
		{
			num ^= FMAFCJEAAIC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(MBLBNOEKLJI FAGMGGJEEDO)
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
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (!BCLFDFOLLNA.Equals(FAGMGGJEEDO.BCLFDFOLLNA))
		{
			return false;
		}
		if (!PCFPMIJGFPO.Equals(FAGMGGJEEDO.PCFPMIJGFPO))
		{
			return false;
		}
		if (!DMLLCKODJPJ.Equals(FAGMGGJEEDO.DMLLCKODJPJ))
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (FMAFCJEAAIC != FAGMGGJEEDO.FMAFCJEAAIC)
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
	public MBLBNOEKLJI Clone()
	{
		return new MBLBNOEKLJI(this);
	}

	[DebuggerNonUserCode]
	public MBLBNOEKLJI(MBLBNOEKLJI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		BCLFDFOLLNA = FAGMGGJEEDO.BCLFDFOLLNA.Clone();
		PCFPMIJGFPO = FAGMGGJEEDO.PCFPMIJGFPO.Clone();
		BNAEAELJFHN = FAGMGGJEEDO.BNAEAELJFHN.Clone();
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		JEHGPFCKICG = FAGMGGJEEDO.JEHGPFCKICG;
	}

	[DebuggerNonUserCode]
	public MBLBNOEKLJI()
	{
	}
}
