using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DCHCJCDFFBN : FNJFJGIKAEC, IMessage<DCHCJCDFFBN>, IMessage, IEquatable<DCHCJCDFFBN>, IDeepCloneable<DCHCJCDFFBN>
{
	private static readonly MessageParser<DCHCJCDFFBN> MMNJJHHIGGP = new MessageParser<DCHCJCDFFBN>(() => new DCHCJCDFFBN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private MPFNOAPONOK GCMIOPOCHGH;

	public const int FPHOAPANIHC = 3;

	private string POPDACDONAC = "";

	public const int OOKFLDGBEJH = 4;

	private string BPBEJINANDP = "";

	public const int KGHILKFEHDJ = 5;

	private string HHHBIIPCIKI = "";

	public const int ILHHDPPGMBD = 6;

	private string KLECMPGFKMD = "";

	[DebuggerNonUserCode]
	public static MessageParser<DCHCJCDFFBN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FeatureTargetFilterReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MPFNOAPONOK NLCEOGLCJCH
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
	public string EIJHCFIFEOE
	{
		get
		{
			return POPDACDONAC;
		}
		set
		{
			POPDACDONAC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MOMDNMIEKKE
	{
		get
		{
			return BPBEJINANDP;
		}
		set
		{
			BPBEJINANDP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PNKOHEKIGCP
	{
		get
		{
			return HHHBIIPCIKI;
		}
		set
		{
			HHHBIIPCIKI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ICEANNMBOCO
	{
		get
		{
			return KLECMPGFKMD;
		}
		set
		{
			KLECMPGFKMD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public MPFNOAPONOK PAPJDGEPNMB => NLCEOGLCJCH;

	public string BGHNGDJOPPC => EIJHCFIFEOE;

	public string MLFAICGELIL => MOMDNMIEKKE;

	public string MOJFFFDCIOM => PNKOHEKIGCP;

	public string BJLEOIPFPBO => ICEANNMBOCO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != MPFNOAPONOK.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (EIJHCFIFEOE.Length != 0)
		{
			num ^= EIJHCFIFEOE.GetHashCode();
		}
		if (MOMDNMIEKKE.Length != 0)
		{
			num ^= MOMDNMIEKKE.GetHashCode();
		}
		if (PNKOHEKIGCP.Length != 0)
		{
			num ^= PNKOHEKIGCP.GetHashCode();
		}
		if (ICEANNMBOCO.Length != 0)
		{
			num ^= ICEANNMBOCO.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(DCHCJCDFFBN FAGMGGJEEDO)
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
		if (EIJHCFIFEOE != FAGMGGJEEDO.EIJHCFIFEOE)
		{
			return false;
		}
		if (MOMDNMIEKKE != FAGMGGJEEDO.MOMDNMIEKKE)
		{
			return false;
		}
		if (PNKOHEKIGCP != FAGMGGJEEDO.PNKOHEKIGCP)
		{
			return false;
		}
		if (ICEANNMBOCO != FAGMGGJEEDO.ICEANNMBOCO)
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
	public DCHCJCDFFBN Clone()
	{
		return new DCHCJCDFFBN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DCHCJCDFFBN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != MPFNOAPONOK.None)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.EIJHCFIFEOE.Length != 0)
			{
				EIJHCFIFEOE = FAGMGGJEEDO.EIJHCFIFEOE;
			}
			if (FAGMGGJEEDO.MOMDNMIEKKE.Length != 0)
			{
				MOMDNMIEKKE = FAGMGGJEEDO.MOMDNMIEKKE;
			}
			if (FAGMGGJEEDO.PNKOHEKIGCP.Length != 0)
			{
				PNKOHEKIGCP = FAGMGGJEEDO.PNKOHEKIGCP;
			}
			if (FAGMGGJEEDO.ICEANNMBOCO.Length != 0)
			{
				ICEANNMBOCO = FAGMGGJEEDO.ICEANNMBOCO;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DCHCJCDFFBN);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != MPFNOAPONOK.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (EIJHCFIFEOE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EIJHCFIFEOE);
		}
		if (MOMDNMIEKKE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOMDNMIEKKE);
		}
		if (PNKOHEKIGCP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PNKOHEKIGCP);
		}
		if (ICEANNMBOCO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ICEANNMBOCO);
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
		if (NLCEOGLCJCH != MPFNOAPONOK.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (EIJHCFIFEOE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(EIJHCFIFEOE);
		}
		if (MOMDNMIEKKE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(MOMDNMIEKKE);
		}
		if (PNKOHEKIGCP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(PNKOHEKIGCP);
		}
		if (ICEANNMBOCO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(ICEANNMBOCO);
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
				GCMIOPOCHGH = (MPFNOAPONOK)NJLELAOLJLP.ReadEnum();
				break;
			case 26u:
				EIJHCFIFEOE = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				MOMDNMIEKKE = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				PNKOHEKIGCP = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				ICEANNMBOCO = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DCHCJCDFFBN()
	{
	}

	[DebuggerNonUserCode]
	public DCHCJCDFFBN(DCHCJCDFFBN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		POPDACDONAC = FAGMGGJEEDO.POPDACDONAC;
		BPBEJINANDP = FAGMGGJEEDO.BPBEJINANDP;
		HHHBIIPCIKI = FAGMGGJEEDO.HHHBIIPCIKI;
		KLECMPGFKMD = FAGMGGJEEDO.KLECMPGFKMD;
	}
}
