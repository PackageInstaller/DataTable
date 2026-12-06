using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BJOFPJBKKAA : FNJFJGIKAEC, IMessage<BJOFPJBKKAA>, IMessage, IEquatable<BJOFPJBKKAA>, IDeepCloneable<BJOFPJBKKAA>
{
	private static readonly MessageParser<BJOFPJBKKAA> MMNJJHHIGGP = new MessageParser<BJOFPJBKKAA>(() => new BJOFPJBKKAA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GCDPNIAGFDI = 2;

	private string OFPHJABODPE = "";

	public const int ADPNKPMOJBA = 3;

	private uint NCMPPBGHBLJ;

	public const int CHILMOAGKHB = 4;

	private string LLLCGIMNIJL = "";

	public const int LGGBCHEAOIK = 5;

	private uint PMJFDKJKPGC;

	[DebuggerNonUserCode]
	public static MessageParser<BJOFPJBKKAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventGoodspushReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BCOCAKLHABK
	{
		get
		{
			return OFPHJABODPE;
		}
		set
		{
			OFPHJABODPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KEAADGMADJC
	{
		get
		{
			return NCMPPBGHBLJ;
		}
		set
		{
			NCMPPBGHBLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string FDJBBFIDIFC
	{
		get
		{
			return LLLCGIMNIJL;
		}
		set
		{
			LLLCGIMNIJL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GPCKOBHFIEK
	{
		get
		{
			return PMJFDKJKPGC;
		}
		set
		{
			PMJFDKJKPGC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string DHFDLIIJLKP => BCOCAKLHABK;

	public uint LEEOJJADBJO => KEAADGMADJC;

	public string EILNLHFLFDP => FDJBBFIDIFC;

	public uint FCBMJCOKBFG => GPCKOBHFIEK;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCOCAKLHABK);
		}
		if (KEAADGMADJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEAADGMADJC);
		}
		if (FDJBBFIDIFC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FDJBBFIDIFC);
		}
		if (GPCKOBHFIEK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPCKOBHFIEK);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(BJOFPJBKKAA FAGMGGJEEDO)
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
		if (BCOCAKLHABK != FAGMGGJEEDO.BCOCAKLHABK)
		{
			return false;
		}
		if (KEAADGMADJC != FAGMGGJEEDO.KEAADGMADJC)
		{
			return false;
		}
		if (FDJBBFIDIFC != FAGMGGJEEDO.FDJBBFIDIFC)
		{
			return false;
		}
		if (GPCKOBHFIEK != FAGMGGJEEDO.GPCKOBHFIEK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BJOFPJBKKAA(BJOFPJBKKAA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE;
		NCMPPBGHBLJ = FAGMGGJEEDO.NCMPPBGHBLJ;
		LLLCGIMNIJL = FAGMGGJEEDO.LLLCGIMNIJL;
		PMJFDKJKPGC = FAGMGGJEEDO.PMJFDKJKPGC;
	}

	[DebuggerNonUserCode]
	public BJOFPJBKKAA()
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
		if (BCOCAKLHABK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BCOCAKLHABK);
		}
		if (KEAADGMADJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KEAADGMADJC);
		}
		if (FDJBBFIDIFC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FDJBBFIDIFC);
		}
		if (GPCKOBHFIEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GPCKOBHFIEK);
		}
	}

	[DebuggerNonUserCode]
	public BJOFPJBKKAA Clone()
	{
		return new BJOFPJBKKAA(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BJOFPJBKKAA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BJOFPJBKKAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BCOCAKLHABK.Length != 0)
			{
				BCOCAKLHABK = FAGMGGJEEDO.BCOCAKLHABK;
			}
			if (FAGMGGJEEDO.KEAADGMADJC != 0)
			{
				KEAADGMADJC = FAGMGGJEEDO.KEAADGMADJC;
			}
			if (FAGMGGJEEDO.FDJBBFIDIFC.Length != 0)
			{
				FDJBBFIDIFC = FAGMGGJEEDO.FDJBBFIDIFC;
			}
			if (FAGMGGJEEDO.GPCKOBHFIEK != 0)
			{
				GPCKOBHFIEK = FAGMGGJEEDO.GPCKOBHFIEK;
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
			case 18u:
				BCOCAKLHABK = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				KEAADGMADJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				FDJBBFIDIFC = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				GPCKOBHFIEK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num ^= BCOCAKLHABK.GetHashCode();
		}
		if (KEAADGMADJC != 0)
		{
			num ^= KEAADGMADJC.GetHashCode();
		}
		if (FDJBBFIDIFC.Length != 0)
		{
			num ^= FDJBBFIDIFC.GetHashCode();
		}
		if (GPCKOBHFIEK != 0)
		{
			num ^= GPCKOBHFIEK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
