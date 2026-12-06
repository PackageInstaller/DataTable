using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IJJCGHOAMOD : FNJFJGIKAEC, IMessage<IJJCGHOAMOD>, IMessage, IEquatable<IJJCGHOAMOD>, IDeepCloneable<IJJCGHOAMOD>
{
	private static readonly MessageParser<IJJCGHOAMOD> MMNJJHHIGGP = new MessageParser<IJJCGHOAMOD>(() => new IJJCGHOAMOD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int NHIKOJMEAGF = 3;

	private uint HIKPLMJCIKF;

	public const int DMOFHIGOFJH = 4;

	private uint MMONLGFMBEP;

	public const int KCBIFNDAIBE = 5;

	private uint NIBCDLACBOP;

	public const int JJCBGHJNLNN = 6;

	private string PILCFFNIDGB = "";

	[DebuggerNonUserCode]
	public static MessageParser<IJJCGHOAMOD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponModReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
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
	public uint ABPPMKJLBDD
	{
		get
		{
			return HIKPLMJCIKF;
		}
		set
		{
			HIKPLMJCIKF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FKHJJNNIENF
	{
		get
		{
			return MMONLGFMBEP;
		}
		set
		{
			MMONLGFMBEP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DCECEBIHNBH
	{
		get
		{
			return NIBCDLACBOP;
		}
		set
		{
			NIBCDLACBOP = value;
		}
	}

	[DebuggerNonUserCode]
	public string NOIPMNCIALI
	{
		get
		{
			return PILCFFNIDGB;
		}
		set
		{
			PILCFFNIDGB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint CBFPNKJJKLB => ABPPMKJLBDD;

	public uint KCHBNAKPMJI => FKHJJNNIENF;

	public uint HPFPHIKHJDO => DCECEBIHNBH;

	public string LCPIFNMPHAP => NOIPMNCIALI;

	[DebuggerNonUserCode]
	public IJJCGHOAMOD()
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (ABPPMKJLBDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABPPMKJLBDD);
		}
		if (FKHJJNNIENF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKHJJNNIENF);
		}
		if (DCECEBIHNBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCECEBIHNBH);
		}
		if (NOIPMNCIALI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NOIPMNCIALI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IJJCGHOAMOD Clone()
	{
		return new IJJCGHOAMOD(this);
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ABPPMKJLBDD = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FKHJJNNIENF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DCECEBIHNBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				NOIPMNCIALI = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IJJCGHOAMOD FAGMGGJEEDO)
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
		if (ABPPMKJLBDD != FAGMGGJEEDO.ABPPMKJLBDD)
		{
			return false;
		}
		if (FKHJJNNIENF != FAGMGGJEEDO.FKHJJNNIENF)
		{
			return false;
		}
		if (DCECEBIHNBH != FAGMGGJEEDO.DCECEBIHNBH)
		{
			return false;
		}
		if (NOIPMNCIALI != FAGMGGJEEDO.NOIPMNCIALI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IJJCGHOAMOD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.ABPPMKJLBDD != 0)
			{
				ABPPMKJLBDD = FAGMGGJEEDO.ABPPMKJLBDD;
			}
			if (FAGMGGJEEDO.FKHJJNNIENF != 0)
			{
				FKHJJNNIENF = FAGMGGJEEDO.FKHJJNNIENF;
			}
			if (FAGMGGJEEDO.DCECEBIHNBH != 0)
			{
				DCECEBIHNBH = FAGMGGJEEDO.DCECEBIHNBH;
			}
			if (FAGMGGJEEDO.NOIPMNCIALI.Length != 0)
			{
				NOIPMNCIALI = FAGMGGJEEDO.NOIPMNCIALI;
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (ABPPMKJLBDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ABPPMKJLBDD);
		}
		if (FKHJJNNIENF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FKHJJNNIENF);
		}
		if (DCECEBIHNBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DCECEBIHNBH);
		}
		if (NOIPMNCIALI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(NOIPMNCIALI);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IJJCGHOAMOD);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (ABPPMKJLBDD != 0)
		{
			num ^= ABPPMKJLBDD.GetHashCode();
		}
		if (FKHJJNNIENF != 0)
		{
			num ^= FKHJJNNIENF.GetHashCode();
		}
		if (DCECEBIHNBH != 0)
		{
			num ^= DCECEBIHNBH.GetHashCode();
		}
		if (NOIPMNCIALI.Length != 0)
		{
			num ^= NOIPMNCIALI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IJJCGHOAMOD(IJJCGHOAMOD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		HIKPLMJCIKF = FAGMGGJEEDO.HIKPLMJCIKF;
		MMONLGFMBEP = FAGMGGJEEDO.MMONLGFMBEP;
		NIBCDLACBOP = FAGMGGJEEDO.NIBCDLACBOP;
		PILCFFNIDGB = FAGMGGJEEDO.PILCFFNIDGB;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
