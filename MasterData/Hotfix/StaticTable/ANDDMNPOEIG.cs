using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ANDDMNPOEIG : FNJFJGIKAEC, IMessage<ANDDMNPOEIG>, IMessage, IEquatable<ANDDMNPOEIG>, IDeepCloneable<ANDDMNPOEIG>
{
	private static readonly MessageParser<ANDDMNPOEIG> MMNJJHHIGGP = new MessageParser<ANDDMNPOEIG>(() => new ANDDMNPOEIG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int FPHOAPANIHC = 3;

	private string POPDACDONAC = "";

	public const int HECFLANLGNJ = 4;

	private double MKFGILOIPIM;

	public const int ONDBDMNBJLM = 5;

	private uint KJNLHPJOIAL;

	[DebuggerNonUserCode]
	public static MessageParser<ANDDMNPOEIG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsEnemyResultReflection.Descriptor.MessageTypes.get_Item(0);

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
	public double HKGMKIIJJAE
	{
		get
		{
			return MKFGILOIPIM;
		}
		set
		{
			MKFGILOIPIM = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public string BGHNGDJOPPC => EIJHCFIFEOE;

	public double FNFLKLCEFGA => HKGMKIIJJAE;

	public uint AOILIMPLLND => GIJACPNFDLI;

	[DebuggerNonUserCode]
	public ANDDMNPOEIG(ANDDMNPOEIG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		POPDACDONAC = FAGMGGJEEDO.POPDACDONAC;
		MKFGILOIPIM = FAGMGGJEEDO.MKFGILOIPIM;
		KJNLHPJOIAL = FAGMGGJEEDO.KJNLHPJOIAL;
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
			case 26u:
				EIJHCFIFEOE = NJLELAOLJLP.ReadString();
				break;
			case 33u:
				HKGMKIIJJAE = NJLELAOLJLP.ReadDouble();
				break;
			case 40u:
				GIJACPNFDLI = NJLELAOLJLP.ReadUInt32();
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
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (EIJHCFIFEOE.Length != 0)
		{
			num ^= EIJHCFIFEOE.GetHashCode();
		}
		if (HKGMKIIJJAE != 0.0)
		{
			num ^= HKGMKIIJJAE.GetHashCode();
		}
		if (GIJACPNFDLI != 0)
		{
			num ^= GIJACPNFDLI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANDDMNPOEIG);
	}

	[DebuggerNonUserCode]
	public ANDDMNPOEIG Clone()
	{
		return new ANDDMNPOEIG(this);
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
		if (EIJHCFIFEOE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EIJHCFIFEOE);
		}
		if (HKGMKIIJJAE != 0.0)
		{
			num += 9;
		}
		if (GIJACPNFDLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GIJACPNFDLI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ANDDMNPOEIG()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(ANDDMNPOEIG FAGMGGJEEDO)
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
		if (HKGMKIIJJAE != FAGMGGJEEDO.HKGMKIIJJAE)
		{
			return false;
		}
		if (GIJACPNFDLI != FAGMGGJEEDO.GIJACPNFDLI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ANDDMNPOEIG FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.EIJHCFIFEOE.Length != 0)
			{
				EIJHCFIFEOE = FAGMGGJEEDO.EIJHCFIFEOE;
			}
			if (FAGMGGJEEDO.HKGMKIIJJAE != 0.0)
			{
				HKGMKIIJJAE = FAGMGGJEEDO.HKGMKIIJJAE;
			}
			if (FAGMGGJEEDO.GIJACPNFDLI != 0)
			{
				GIJACPNFDLI = FAGMGGJEEDO.GIJACPNFDLI;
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
		if (EIJHCFIFEOE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(EIJHCFIFEOE);
		}
		if (HKGMKIIJJAE != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(HKGMKIIJJAE);
		}
		if (GIJACPNFDLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GIJACPNFDLI);
		}
	}
}
