using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BAKKLAHOEOB : FNJFJGIKAEC, IMessage<BAKKLAHOEOB>, IMessage, IEquatable<BAKKLAHOEOB>, IDeepCloneable<BAKKLAHOEOB>
{
	private static readonly MessageParser<BAKKLAHOEOB> MMNJJHHIGGP = new MessageParser<BAKKLAHOEOB>(() => new BAKKLAHOEOB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JFECDJHPAAM = 2;

	private uint ELKLKKFJKNA;

	public const int BEDAGEEJOPE = 3;

	private uint KNIAGEDKNBC;

	public const int OPJJADLJMJJ = 4;

	private uint FAJEOGBANBN;

	[DebuggerNonUserCode]
	public static MessageParser<BAKKLAHOEOB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2SupportReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BGJPLDCEIJO
	{
		get
		{
			return ELKLKKFJKNA;
		}
		set
		{
			ELKLKKFJKNA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BNACGPNCDNP
	{
		get
		{
			return KNIAGEDKNBC;
		}
		set
		{
			KNIAGEDKNBC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JINJBBBIDGO
	{
		get
		{
			return FAJEOGBANBN;
		}
		set
		{
			FAJEOGBANBN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BEFOOJGGIOL => BGJPLDCEIJO;

	public uint DCBEIJOKPGM => BNACGPNCDNP;

	public uint MAEFHGDGFMJ => JINJBBBIDGO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BAKKLAHOEOB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BGJPLDCEIJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BGJPLDCEIJO);
		}
		if (BNACGPNCDNP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BNACGPNCDNP);
		}
		if (JINJBBBIDGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JINJBBBIDGO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BAKKLAHOEOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BGJPLDCEIJO != 0)
			{
				BGJPLDCEIJO = FAGMGGJEEDO.BGJPLDCEIJO;
			}
			if (FAGMGGJEEDO.BNACGPNCDNP != 0)
			{
				BNACGPNCDNP = FAGMGGJEEDO.BNACGPNCDNP;
			}
			if (FAGMGGJEEDO.JINJBBBIDGO != 0)
			{
				JINJBBBIDGO = FAGMGGJEEDO.JINJBBBIDGO;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BAKKLAHOEOB Clone()
	{
		return new BAKKLAHOEOB(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public BAKKLAHOEOB()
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
				BGJPLDCEIJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BNACGPNCDNP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JINJBBBIDGO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BAKKLAHOEOB FAGMGGJEEDO)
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
		if (BGJPLDCEIJO != FAGMGGJEEDO.BGJPLDCEIJO)
		{
			return false;
		}
		if (BNACGPNCDNP != FAGMGGJEEDO.BNACGPNCDNP)
		{
			return false;
		}
		if (JINJBBBIDGO != FAGMGGJEEDO.JINJBBBIDGO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BGJPLDCEIJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BGJPLDCEIJO);
		}
		if (BNACGPNCDNP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BNACGPNCDNP);
		}
		if (JINJBBBIDGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JINJBBBIDGO);
		}
	}

	[DebuggerNonUserCode]
	public BAKKLAHOEOB(BAKKLAHOEOB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ELKLKKFJKNA = FAGMGGJEEDO.ELKLKKFJKNA;
		KNIAGEDKNBC = FAGMGGJEEDO.KNIAGEDKNBC;
		FAJEOGBANBN = FAGMGGJEEDO.FAJEOGBANBN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BGJPLDCEIJO != 0)
		{
			num ^= BGJPLDCEIJO.GetHashCode();
		}
		if (BNACGPNCDNP != 0)
		{
			num ^= BNACGPNCDNP.GetHashCode();
		}
		if (JINJBBBIDGO != 0)
		{
			num ^= JINJBBBIDGO.GetHashCode();
		}
		return num;
	}
}
