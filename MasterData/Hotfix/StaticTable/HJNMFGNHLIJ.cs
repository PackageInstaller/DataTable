using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HJNMFGNHLIJ : FNJFJGIKAEC, IMessage<HJNMFGNHLIJ>, IMessage, IEquatable<HJNMFGNHLIJ>, IDeepCloneable<HJNMFGNHLIJ>
{
	private static readonly MessageParser<HJNMFGNHLIJ> MMNJJHHIGGP = new MessageParser<HJNMFGNHLIJ>(() => new HJNMFGNHLIJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int NOGFMEJMBOD = 3;

	private uint HLBFEGKKBDD;

	public const int KKEKCOCMHKA = 4;

	private uint NOOPPAFMPOK;

	[DebuggerNonUserCode]
	public static MessageParser<HJNMFGNHLIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootMapPositionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IJDOCFBBHPN
	{
		get
		{
			return HLBFEGKKBDD;
		}
		set
		{
			HLBFEGKKBDD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIPMFNHDMJE
	{
		get
		{
			return NOOPPAFMPOK;
		}
		set
		{
			NOOPPAFMPOK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint HKMKBDNAGEA => IJDOCFBBHPN;

	public uint LHENGHIJKFF => CIPMFNHDMJE;

	[DebuggerNonUserCode]
	public bool Equals(HJNMFGNHLIJ FAGMGGJEEDO)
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
		if (IJDOCFBBHPN != FAGMGGJEEDO.IJDOCFBBHPN)
		{
			return false;
		}
		if (CIPMFNHDMJE != FAGMGGJEEDO.CIPMFNHDMJE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HJNMFGNHLIJ);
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
		if (IJDOCFBBHPN != 0)
		{
			num ^= IJDOCFBBHPN.GetHashCode();
		}
		if (CIPMFNHDMJE != 0)
		{
			num ^= CIPMFNHDMJE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HJNMFGNHLIJ(HJNMFGNHLIJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		HLBFEGKKBDD = FAGMGGJEEDO.HLBFEGKKBDD;
		NOOPPAFMPOK = FAGMGGJEEDO.NOOPPAFMPOK;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HJNMFGNHLIJ FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.IJDOCFBBHPN != 0)
			{
				IJDOCFBBHPN = FAGMGGJEEDO.IJDOCFBBHPN;
			}
			if (FAGMGGJEEDO.CIPMFNHDMJE != 0)
			{
				CIPMFNHDMJE = FAGMGGJEEDO.CIPMFNHDMJE;
			}
		}
	}

	[DebuggerNonUserCode]
	public HJNMFGNHLIJ Clone()
	{
		return new HJNMFGNHLIJ(this);
	}

	[DebuggerNonUserCode]
	public HJNMFGNHLIJ()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (IJDOCFBBHPN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IJDOCFBBHPN);
		}
		if (CIPMFNHDMJE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIPMFNHDMJE);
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
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (IJDOCFBBHPN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IJDOCFBBHPN);
		}
		if (CIPMFNHDMJE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CIPMFNHDMJE);
		}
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
				IJDOCFBBHPN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CIPMFNHDMJE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
