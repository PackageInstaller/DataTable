using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NFBPGEOLJGP : FNJFJGIKAEC, IMessage<NFBPGEOLJGP>, IMessage, IEquatable<NFBPGEOLJGP>, IDeepCloneable<NFBPGEOLJGP>
{
	private static readonly MessageParser<NFBPGEOLJGP> MMNJJHHIGGP = new MessageParser<NFBPGEOLJGP>(() => new NFBPGEOLJGP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LAJALFJENKH = 2;

	private uint PIHDDFKBLJN;

	public const int EEJIAIANDCM = 3;

	private uint OFIIOLANOMP;

	public const int GGKFBHKANLA = 4;

	private uint ANIGEPFCIAD;

	public const int MGOBGABJPAH = 5;

	private uint ECDFHGINCPC;

	public const int KEHNNDGNLKD = 6;

	private uint IKCMGCGCONA;

	public const int KKGCBAOMEIK = 7;

	private uint EKEGNCOACKI;

	[DebuggerNonUserCode]
	public static MessageParser<NFBPGEOLJGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModExpReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CBLHHMLLKCE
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
	public uint CELLNPEMIJD
	{
		get
		{
			return IKCMGCGCONA;
		}
		set
		{
			IKCMGCGCONA = value;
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

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public uint MFMILBNKCPM => IGMMJGIAPCA;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint GOLBJICPKEE => LDGIGHCJCIM;

	public uint ONBLICFNFEA => CELLNPEMIJD;

	public uint CDMOOCHMMLE => HABIMNAJDCG;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (IGMMJGIAPCA != 0)
		{
			num ^= IGMMJGIAPCA.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (CELLNPEMIJD != 0)
		{
			num ^= CELLNPEMIJD.GetHashCode();
		}
		if (HABIMNAJDCG != 0)
		{
			num ^= HABIMNAJDCG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NFBPGEOLJGP Clone()
	{
		return new NFBPGEOLJGP(this);
	}

	[DebuggerNonUserCode]
	public NFBPGEOLJGP(NFBPGEOLJGP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		OFIIOLANOMP = FAGMGGJEEDO.OFIIOLANOMP;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		IKCMGCGCONA = FAGMGGJEEDO.IKCMGCGCONA;
		EKEGNCOACKI = FAGMGGJEEDO.EKEGNCOACKI;
	}

	[DebuggerNonUserCode]
	public NFBPGEOLJGP()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (IGMMJGIAPCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IGMMJGIAPCA);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (CELLNPEMIJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CELLNPEMIJD);
		}
		if (HABIMNAJDCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HABIMNAJDCG);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NFBPGEOLJGP);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NFBPGEOLJGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IILPPJKCLIO != 0)
			{
				IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
			}
			if (FAGMGGJEEDO.IGMMJGIAPCA != 0)
			{
				IGMMJGIAPCA = FAGMGGJEEDO.IGMMJGIAPCA;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
			{
				LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
			}
			if (FAGMGGJEEDO.CELLNPEMIJD != 0)
			{
				CELLNPEMIJD = FAGMGGJEEDO.CELLNPEMIJD;
			}
			if (FAGMGGJEEDO.HABIMNAJDCG != 0)
			{
				HABIMNAJDCG = FAGMGGJEEDO.HABIMNAJDCG;
			}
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
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IGMMJGIAPCA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				CELLNPEMIJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				HABIMNAJDCG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NFBPGEOLJGP FAGMGGJEEDO)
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
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (IGMMJGIAPCA != FAGMGGJEEDO.IGMMJGIAPCA)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (CELLNPEMIJD != FAGMGGJEEDO.CELLNPEMIJD)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (IGMMJGIAPCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGMMJGIAPCA);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (CELLNPEMIJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CELLNPEMIJD);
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
}
