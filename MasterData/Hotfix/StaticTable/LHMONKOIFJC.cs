using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LHMONKOIFJC : FNJFJGIKAEC, IMessage<LHMONKOIFJC>, IMessage, IEquatable<LHMONKOIFJC>, IDeepCloneable<LHMONKOIFJC>
{
	private static readonly MessageParser<LHMONKOIFJC> MMNJJHHIGGP = new MessageParser<LHMONKOIFJC>(() => new LHMONKOIFJC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ONDBDMNBJLM = 2;

	private uint KJNLHPJOIAL;

	public const int LAJALFJENKH = 3;

	private uint PIHDDFKBLJN;

	public const int EEJIAIANDCM = 4;

	private uint OFIIOLANOMP;

	public const int MGOBGABJPAH = 5;

	private uint ECDFHGINCPC;

	public const int KKGCBAOMEIK = 6;

	private uint EKEGNCOACKI;

	[DebuggerNonUserCode]
	public static MessageParser<LHMONKOIFJC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PolarityExpReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GIJACPNFDLI
	{
		get
		{
			return KJNLHPJOIAL;
		}
		set
		{
			KJNLHPJOIAL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IGMMJGIAPCA
	{
		get
		{
			return OFIIOLANOMP;
		}
		set
		{
			OFIIOLANOMP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HABIMNAJDCG
	{
		get
		{
			return EKEGNCOACKI;
		}
		set
		{
			EKEGNCOACKI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AOILIMPLLND => GIJACPNFDLI;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public uint MFMILBNKCPM => IGMMJGIAPCA;

	public uint GOLBJICPKEE => LDGIGHCJCIM;

	public uint CDMOOCHMMLE => HABIMNAJDCG;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LHMONKOIFJC);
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
				GIJACPNFDLI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IGMMJGIAPCA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HABIMNAJDCG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LHMONKOIFJC Clone()
	{
		return new LHMONKOIFJC(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GIJACPNFDLI != 0)
		{
			num ^= GIJACPNFDLI.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (IGMMJGIAPCA != 0)
		{
			num ^= IGMMJGIAPCA.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (HABIMNAJDCG != 0)
		{
			num ^= HABIMNAJDCG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(LHMONKOIFJC FAGMGGJEEDO)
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
		if (GIJACPNFDLI != FAGMGGJEEDO.GIJACPNFDLI)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (IGMMJGIAPCA != FAGMGGJEEDO.IGMMJGIAPCA)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (HABIMNAJDCG != FAGMGGJEEDO.HABIMNAJDCG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LHMONKOIFJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GIJACPNFDLI != 0)
			{
				GIJACPNFDLI = FAGMGGJEEDO.GIJACPNFDLI;
			}
			if (FAGMGGJEEDO.IILPPJKCLIO != 0)
			{
				IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
			}
			if (FAGMGGJEEDO.IGMMJGIAPCA != 0)
			{
				IGMMJGIAPCA = FAGMGGJEEDO.IGMMJGIAPCA;
			}
			if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
			{
				LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
			}
			if (FAGMGGJEEDO.HABIMNAJDCG != 0)
			{
				HABIMNAJDCG = FAGMGGJEEDO.HABIMNAJDCG;
			}
		}
	}

	[DebuggerNonUserCode]
	public LHMONKOIFJC(LHMONKOIFJC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KJNLHPJOIAL = FAGMGGJEEDO.KJNLHPJOIAL;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		OFIIOLANOMP = FAGMGGJEEDO.OFIIOLANOMP;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		EKEGNCOACKI = FAGMGGJEEDO.EKEGNCOACKI;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GIJACPNFDLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GIJACPNFDLI);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (IGMMJGIAPCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGMMJGIAPCA);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (HABIMNAJDCG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HABIMNAJDCG);
		}
		return num;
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
		if (GIJACPNFDLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GIJACPNFDLI);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (IGMMJGIAPCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IGMMJGIAPCA);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (HABIMNAJDCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HABIMNAJDCG);
		}
	}

	[DebuggerNonUserCode]
	public LHMONKOIFJC()
	{
	}
}
