using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AOHIOLJFJNL : FNJFJGIKAEC, IMessage<AOHIOLJFJNL>, IMessage, IEquatable<AOHIOLJFJNL>, IDeepCloneable<AOHIOLJFJNL>
{
	private static readonly MessageParser<AOHIOLJFJNL> MMNJJHHIGGP = new MessageParser<AOHIOLJFJNL>(() => new AOHIOLJFJNL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int EIONJNBJOPE = 3;

	private static readonly FieldCodec<int> IAEGPIDHNLB = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> GNIGENOMHCK = new RepeatedField<int>();

	public const int ACMMMNJBNIB = 4;

	private uint BCFIDNALCJN;

	public const int CKPKEOFLENI = 5;

	private static readonly MapField<uint, uint>.Codec AGAIAMOLJMI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> LMGAKBCPDIK = new MapField<uint, uint>();

	public const int HLMKAGLOGFA = 6;

	private bool NMILFHCHJLA;

	[DebuggerNonUserCode]
	public static MessageParser<AOHIOLJFJNL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponModDurReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> OBPDJBNFOKI => GNIGENOMHCK;

	[DebuggerNonUserCode]
	public uint KNDCNDBDGCM
	{
		get
		{
			return BCFIDNALCJN;
		}
		set
		{
			BCFIDNALCJN = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> AAEODOHDBLA => LMGAKBCPDIK;

	[DebuggerNonUserCode]
	public bool MOHIDHEEGKH
	{
		get
		{
			return NMILFHCHJLA;
		}
		set
		{
			NMILFHCHJLA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public RepeatedField<int> NPJDNDKOGMG => OBPDJBNFOKI;

	public uint FJGECCEGDEG => KNDCNDBDGCM;

	public MapField<uint, uint> DMNJGLGNAII => AAEODOHDBLA;

	public bool JBLCAKDKPIC => MOHIDHEEGKH;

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
			case 26u:
				GNIGENOMHCK.AddEntriesFrom(NJLELAOLJLP, IAEGPIDHNLB);
				break;
			case 32u:
				KNDCNDBDGCM = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				LMGAKBCPDIK.AddEntriesFrom(NJLELAOLJLP, AGAIAMOLJMI);
				break;
			case 48u:
				MOHIDHEEGKH = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AOHIOLJFJNL Clone()
	{
		return new AOHIOLJFJNL(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AOHIOLJFJNL);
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
		num += GNIGENOMHCK.CalculateSize(IAEGPIDHNLB);
		if (KNDCNDBDGCM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNDCNDBDGCM);
		}
		num += LMGAKBCPDIK.CalculateSize(AGAIAMOLJMI);
		if (MOHIDHEEGKH)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AOHIOLJFJNL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			GNIGENOMHCK.Add(FAGMGGJEEDO.GNIGENOMHCK);
			if (FAGMGGJEEDO.KNDCNDBDGCM != 0)
			{
				KNDCNDBDGCM = FAGMGGJEEDO.KNDCNDBDGCM;
			}
			LMGAKBCPDIK.Add(FAGMGGJEEDO.LMGAKBCPDIK);
			if (FAGMGGJEEDO.MOHIDHEEGKH)
			{
				MOHIDHEEGKH = FAGMGGJEEDO.MOHIDHEEGKH;
			}
		}
	}

	[DebuggerNonUserCode]
	public AOHIOLJFJNL()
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
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		num ^= GNIGENOMHCK.GetHashCode();
		if (KNDCNDBDGCM != 0)
		{
			num ^= KNDCNDBDGCM.GetHashCode();
		}
		num ^= AAEODOHDBLA.GetHashCode();
		if (MOHIDHEEGKH)
		{
			num ^= MOHIDHEEGKH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AOHIOLJFJNL(AOHIOLJFJNL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		GNIGENOMHCK = FAGMGGJEEDO.GNIGENOMHCK.Clone();
		BCFIDNALCJN = FAGMGGJEEDO.BCFIDNALCJN;
		LMGAKBCPDIK = FAGMGGJEEDO.LMGAKBCPDIK.Clone();
		NMILFHCHJLA = FAGMGGJEEDO.NMILFHCHJLA;
	}

	[DebuggerNonUserCode]
	public bool Equals(AOHIOLJFJNL FAGMGGJEEDO)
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
		if (!GNIGENOMHCK.Equals(FAGMGGJEEDO.GNIGENOMHCK))
		{
			return false;
		}
		if (KNDCNDBDGCM != FAGMGGJEEDO.KNDCNDBDGCM)
		{
			return false;
		}
		if (!AAEODOHDBLA.Equals(FAGMGGJEEDO.AAEODOHDBLA))
		{
			return false;
		}
		if (MOHIDHEEGKH != FAGMGGJEEDO.MOHIDHEEGKH)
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
		GNIGENOMHCK.WriteTo(PIDKCNDGKEF, IAEGPIDHNLB);
		if (KNDCNDBDGCM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KNDCNDBDGCM);
		}
		LMGAKBCPDIK.WriteTo(PIDKCNDGKEF, AGAIAMOLJMI);
		if (MOHIDHEEGKH)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(MOHIDHEEGKH);
		}
	}
}
