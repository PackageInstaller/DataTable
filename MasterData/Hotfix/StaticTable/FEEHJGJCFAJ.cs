using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FEEHJGJCFAJ : FNJFJGIKAEC, IMessage<FEEHJGJCFAJ>, IMessage, IEquatable<FEEHJGJCFAJ>, IDeepCloneable<FEEHJGJCFAJ>
{
	private static readonly MessageParser<FEEHJGJCFAJ> MMNJJHHIGGP = new MessageParser<FEEHJGJCFAJ>(() => new FEEHJGJCFAJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int EIONJNBJOPE = 3;

	private static readonly FieldCodec<int> IAEGPIDHNLB = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> GNIGENOMHCK = new RepeatedField<int>();

	public const int ACMMMNJBNIB = 4;

	private JHCFGJPMEPJ BCFIDNALCJN;

	public const int HLMKAGLOGFA = 5;

	private bool NMILFHCHJLA;

	[DebuggerNonUserCode]
	public static MessageParser<FEEHJGJCFAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovGunDurReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JHCFGJPMEPJ KNDCNDBDGCM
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

	public JHCFGJPMEPJ FJGECCEGDEG => KNDCNDBDGCM;

	public bool JBLCAKDKPIC => MOHIDHEEGKH;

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
		if (BCFIDNALCJN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KNDCNDBDGCM);
		}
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
		if (BCFIDNALCJN != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(KNDCNDBDGCM);
		}
		if (MOHIDHEEGKH)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(MOHIDHEEGKH);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FEEHJGJCFAJ FAGMGGJEEDO)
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
		if (!object.Equals(KNDCNDBDGCM, FAGMGGJEEDO.KNDCNDBDGCM))
		{
			return false;
		}
		if (MOHIDHEEGKH != FAGMGGJEEDO.MOHIDHEEGKH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FEEHJGJCFAJ()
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				GNIGENOMHCK.AddEntriesFrom(NJLELAOLJLP, IAEGPIDHNLB);
				break;
			case 34u:
				if (BCFIDNALCJN == null)
				{
					BCFIDNALCJN = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(BCFIDNALCJN);
				break;
			case 40u:
				MOHIDHEEGKH = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FEEHJGJCFAJ(FEEHJGJCFAJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		GNIGENOMHCK = FAGMGGJEEDO.GNIGENOMHCK.Clone();
		KNDCNDBDGCM = ((FAGMGGJEEDO.BCFIDNALCJN != null) ? FAGMGGJEEDO.KNDCNDBDGCM.Clone() : null);
		NMILFHCHJLA = FAGMGGJEEDO.NMILFHCHJLA;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FEEHJGJCFAJ FAGMGGJEEDO)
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
		GNIGENOMHCK.Add(FAGMGGJEEDO.GNIGENOMHCK);
		if (FAGMGGJEEDO.BCFIDNALCJN != null)
		{
			if (BCFIDNALCJN == null)
			{
				BCFIDNALCJN = new JHCFGJPMEPJ();
			}
			KNDCNDBDGCM.MergeFrom(FAGMGGJEEDO.KNDCNDBDGCM);
		}
		if (FAGMGGJEEDO.MOHIDHEEGKH)
		{
			MOHIDHEEGKH = FAGMGGJEEDO.MOHIDHEEGKH;
		}
	}

	[DebuggerNonUserCode]
	public FEEHJGJCFAJ Clone()
	{
		return new FEEHJGJCFAJ(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FEEHJGJCFAJ);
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
		if (BCFIDNALCJN != null)
		{
			num ^= KNDCNDBDGCM.GetHashCode();
		}
		if (MOHIDHEEGKH)
		{
			num ^= MOHIDHEEGKH.GetHashCode();
		}
		return num;
	}
}
