using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AFGHFJBCMNJ : FNJFJGIKAEC, IMessage<AFGHFJBCMNJ>, IMessage, IEquatable<AFGHFJBCMNJ>, IDeepCloneable<AFGHFJBCMNJ>
{
	private static readonly MessageParser<AFGHFJBCMNJ> MMNJJHHIGGP = new MessageParser<AFGHFJBCMNJ>(() => new AFGHFJBCMNJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int EIONJNBJOPE = 3;

	private static readonly FieldCodec<int> IAEGPIDHNLB = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> GNIGENOMHCK = new RepeatedField<int>();

	public const int ACMMMNJBNIB = 4;

	private JHCFGJPMEPJ BCFIDNALCJN;

	public const int HFMBNFIPEOJ = 5;

	private uint PBEPHCECAKO;

	public const int LHGPHGCBADB = 6;

	private uint JOOJFPNGENP;

	public const int HLMKAGLOGFA = 7;

	private bool NMILFHCHJLA;

	public const int JDEIJHEGNBA = 8;

	private uint DDKMJOKNCNM;

	[DebuggerNonUserCode]
	public static MessageParser<AFGHFJBCMNJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEquipDurReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PGOPFNGEIFF
	{
		get
		{
			return PBEPHCECAKO;
		}
		set
		{
			PBEPHCECAKO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LHDBHFGNLEJ
	{
		get
		{
			return JOOJFPNGENP;
		}
		set
		{
			JOOJFPNGENP = value;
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

	[DebuggerNonUserCode]
	public uint FNHHHNDCIGK
	{
		get
		{
			return DDKMJOKNCNM;
		}
		set
		{
			DDKMJOKNCNM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public RepeatedField<int> NPJDNDKOGMG => OBPDJBNFOKI;

	public JHCFGJPMEPJ FJGECCEGDEG => KNDCNDBDGCM;

	public uint OENDJPILCKP => PGOPFNGEIFF;

	public uint PEHPKKFOKGN => LHDBHFGNLEJ;

	public bool JBLCAKDKPIC => MOHIDHEEGKH;

	public uint GJKHENHIJBG => FNHHHNDCIGK;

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
		if (PGOPFNGEIFF != 0)
		{
			num ^= PGOPFNGEIFF.GetHashCode();
		}
		if (LHDBHFGNLEJ != 0)
		{
			num ^= LHDBHFGNLEJ.GetHashCode();
		}
		if (MOHIDHEEGKH)
		{
			num ^= MOHIDHEEGKH.GetHashCode();
		}
		if (FNHHHNDCIGK != 0)
		{
			num ^= FNHHHNDCIGK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AFGHFJBCMNJ()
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
				PGOPFNGEIFF = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				LHDBHFGNLEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				MOHIDHEEGKH = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				FNHHHNDCIGK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(AFGHFJBCMNJ FAGMGGJEEDO)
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
		if (PGOPFNGEIFF != FAGMGGJEEDO.PGOPFNGEIFF)
		{
			return false;
		}
		if (LHDBHFGNLEJ != FAGMGGJEEDO.LHDBHFGNLEJ)
		{
			return false;
		}
		if (MOHIDHEEGKH != FAGMGGJEEDO.MOHIDHEEGKH)
		{
			return false;
		}
		if (FNHHHNDCIGK != FAGMGGJEEDO.FNHHHNDCIGK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public AFGHFJBCMNJ(AFGHFJBCMNJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		GNIGENOMHCK = FAGMGGJEEDO.GNIGENOMHCK.Clone();
		KNDCNDBDGCM = ((FAGMGGJEEDO.BCFIDNALCJN != null) ? FAGMGGJEEDO.KNDCNDBDGCM.Clone() : null);
		PBEPHCECAKO = FAGMGGJEEDO.PBEPHCECAKO;
		JOOJFPNGENP = FAGMGGJEEDO.JOOJFPNGENP;
		NMILFHCHJLA = FAGMGGJEEDO.NMILFHCHJLA;
		DDKMJOKNCNM = FAGMGGJEEDO.DDKMJOKNCNM;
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
		if (PGOPFNGEIFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PGOPFNGEIFF);
		}
		if (LHDBHFGNLEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LHDBHFGNLEJ);
		}
		if (MOHIDHEEGKH)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(MOHIDHEEGKH);
		}
		if (FNHHHNDCIGK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(FNHHHNDCIGK);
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
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		num += GNIGENOMHCK.CalculateSize(IAEGPIDHNLB);
		if (BCFIDNALCJN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KNDCNDBDGCM);
		}
		if (PGOPFNGEIFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGOPFNGEIFF);
		}
		if (LHDBHFGNLEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHDBHFGNLEJ);
		}
		if (MOHIDHEEGKH)
		{
			num += 2;
		}
		if (FNHHHNDCIGK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNHHHNDCIGK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AFGHFJBCMNJ Clone()
	{
		return new AFGHFJBCMNJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AFGHFJBCMNJ FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.PGOPFNGEIFF != 0)
		{
			PGOPFNGEIFF = FAGMGGJEEDO.PGOPFNGEIFF;
		}
		if (FAGMGGJEEDO.LHDBHFGNLEJ != 0)
		{
			LHDBHFGNLEJ = FAGMGGJEEDO.LHDBHFGNLEJ;
		}
		if (FAGMGGJEEDO.MOHIDHEEGKH)
		{
			MOHIDHEEGKH = FAGMGGJEEDO.MOHIDHEEGKH;
		}
		if (FAGMGGJEEDO.FNHHHNDCIGK != 0)
		{
			FNHHHNDCIGK = FAGMGGJEEDO.FNHHHNDCIGK;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AFGHFJBCMNJ);
	}
}
