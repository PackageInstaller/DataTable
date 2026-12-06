using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GCFGAIMOOPD : FNJFJGIKAEC, IMessage<GCFGAIMOOPD>, IMessage, IEquatable<GCFGAIMOOPD>, IDeepCloneable<GCFGAIMOOPD>
{
	private static readonly MessageParser<GCFGAIMOOPD> MMNJJHHIGGP = new MessageParser<GCFGAIMOOPD>(() => new GCFGAIMOOPD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JJPCGMOCPEN = 2;

	private string HHBILMIFPBH = "";

	public const int LCCGDIABJLK = 3;

	private string ECADOAKDLEJ = "";

	public const int NCINFPFKICI = 4;

	private string JIOBJNKOKNA = "";

	public const int HKOIAGPEKLO = 5;

	private string ACHOHCIEOCB = "";

	[DebuggerNonUserCode]
	public static MessageParser<GCFGAIMOOPD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneMapStructureV2Reflection.Descriptor.MessageTypes.get_Item(0);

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
	public string PPGDKONNEKJ
	{
		get
		{
			return HHBILMIFPBH;
		}
		set
		{
			HHBILMIFPBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HJOOGFPJGEP
	{
		get
		{
			return ECADOAKDLEJ;
		}
		set
		{
			ECADOAKDLEJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BMPKMJAHGJB
	{
		get
		{
			return JIOBJNKOKNA;
		}
		set
		{
			JIOBJNKOKNA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DAOOGBEPHKA
	{
		get
		{
			return ACHOHCIEOCB;
		}
		set
		{
			ACHOHCIEOCB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string NKLOIHCAJOG => PPGDKONNEKJ;

	public string KILFPECINGN => HJOOGFPJGEP;

	public string OPADFCOKLIM => BMPKMJAHGJB;

	public string ACDPBMHPNIM => DAOOGBEPHKA;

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
				PPGDKONNEKJ = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				HJOOGFPJGEP = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				BMPKMJAHGJB = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				DAOOGBEPHKA = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCFGAIMOOPD);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(PPGDKONNEKJ);
		}
		if (HJOOGFPJGEP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(HJOOGFPJGEP);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BMPKMJAHGJB);
		}
		if (DAOOGBEPHKA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(DAOOGBEPHKA);
		}
	}

	[DebuggerNonUserCode]
	public GCFGAIMOOPD()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(GCFGAIMOOPD FAGMGGJEEDO)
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
		if (PPGDKONNEKJ != FAGMGGJEEDO.PPGDKONNEKJ)
		{
			return false;
		}
		if (HJOOGFPJGEP != FAGMGGJEEDO.HJOOGFPJGEP)
		{
			return false;
		}
		if (BMPKMJAHGJB != FAGMGGJEEDO.BMPKMJAHGJB)
		{
			return false;
		}
		if (DAOOGBEPHKA != FAGMGGJEEDO.DAOOGBEPHKA)
		{
			return false;
		}
		return true;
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
		if (PPGDKONNEKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PPGDKONNEKJ);
		}
		if (HJOOGFPJGEP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HJOOGFPJGEP);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BMPKMJAHGJB);
		}
		if (DAOOGBEPHKA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DAOOGBEPHKA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GCFGAIMOOPD(GCFGAIMOOPD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HHBILMIFPBH = FAGMGGJEEDO.HHBILMIFPBH;
		ECADOAKDLEJ = FAGMGGJEEDO.ECADOAKDLEJ;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA;
		ACHOHCIEOCB = FAGMGGJEEDO.ACHOHCIEOCB;
	}

	[DebuggerNonUserCode]
	public GCFGAIMOOPD Clone()
	{
		return new GCFGAIMOOPD(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			num ^= PPGDKONNEKJ.GetHashCode();
		}
		if (HJOOGFPJGEP.Length != 0)
		{
			num ^= HJOOGFPJGEP.GetHashCode();
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (DAOOGBEPHKA.Length != 0)
		{
			num ^= DAOOGBEPHKA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GCFGAIMOOPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PPGDKONNEKJ.Length != 0)
			{
				PPGDKONNEKJ = FAGMGGJEEDO.PPGDKONNEKJ;
			}
			if (FAGMGGJEEDO.HJOOGFPJGEP.Length != 0)
			{
				HJOOGFPJGEP = FAGMGGJEEDO.HJOOGFPJGEP;
			}
			if (FAGMGGJEEDO.BMPKMJAHGJB.Length != 0)
			{
				BMPKMJAHGJB = FAGMGGJEEDO.BMPKMJAHGJB;
			}
			if (FAGMGGJEEDO.DAOOGBEPHKA.Length != 0)
			{
				DAOOGBEPHKA = FAGMGGJEEDO.DAOOGBEPHKA;
			}
		}
	}
}
