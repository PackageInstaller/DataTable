using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HAEAMGPOLGF : FNJFJGIKAEC, IMessage<HAEAMGPOLGF>, IMessage, IEquatable<HAEAMGPOLGF>, IDeepCloneable<HAEAMGPOLGF>
{
	private static readonly MessageParser<HAEAMGPOLGF> MMNJJHHIGGP = new MessageParser<HAEAMGPOLGF>(() => new HAEAMGPOLGF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PLPHHLANONE = 2;

	private string HHGPMCPFEOL = "";

	public const int FGHKABMHMFK = 3;

	private uint BMCKBLKOEDM;

	public const int MMMBHNECBAH = 4;

	private uint HPBIAOABCLJ;

	[DebuggerNonUserCode]
	public static MessageParser<HAEAMGPOLGF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMNgameDoodlejumpBuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NFFKJPBFJEF
	{
		get
		{
			return HHGPMCPFEOL;
		}
		set
		{
			HHGPMCPFEOL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EEMIJBMHGML
	{
		get
		{
			return BMCKBLKOEDM;
		}
		set
		{
			BMCKBLKOEDM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JAGBPCAJLPM
	{
		get
		{
			return HPBIAOABCLJ;
		}
		set
		{
			HPBIAOABCLJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string NPHIFIMDPEA => NFFKJPBFJEF;

	public uint BGJPEPIHOAO => EEMIJBMHGML;

	public uint LLIOGNBOHNG => JAGBPCAJLPM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HAEAMGPOLGF);
	}

	[DebuggerNonUserCode]
	public HAEAMGPOLGF()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(HAEAMGPOLGF FAGMGGJEEDO)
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
		if (NFFKJPBFJEF != FAGMGGJEEDO.NFFKJPBFJEF)
		{
			return false;
		}
		if (EEMIJBMHGML != FAGMGGJEEDO.EEMIJBMHGML)
		{
			return false;
		}
		if (JAGBPCAJLPM != FAGMGGJEEDO.JAGBPCAJLPM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NFFKJPBFJEF.Length != 0)
		{
			num ^= NFFKJPBFJEF.GetHashCode();
		}
		if (EEMIJBMHGML != 0)
		{
			num ^= EEMIJBMHGML.GetHashCode();
		}
		if (JAGBPCAJLPM != 0)
		{
			num ^= JAGBPCAJLPM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HAEAMGPOLGF Clone()
	{
		return new HAEAMGPOLGF(this);
	}

	[DebuggerNonUserCode]
	public HAEAMGPOLGF(HAEAMGPOLGF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HHGPMCPFEOL = FAGMGGJEEDO.HHGPMCPFEOL;
		BMCKBLKOEDM = FAGMGGJEEDO.BMCKBLKOEDM;
		HPBIAOABCLJ = FAGMGGJEEDO.HPBIAOABCLJ;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HAEAMGPOLGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NFFKJPBFJEF.Length != 0)
			{
				NFFKJPBFJEF = FAGMGGJEEDO.NFFKJPBFJEF;
			}
			if (FAGMGGJEEDO.EEMIJBMHGML != 0)
			{
				EEMIJBMHGML = FAGMGGJEEDO.EEMIJBMHGML;
			}
			if (FAGMGGJEEDO.JAGBPCAJLPM != 0)
			{
				JAGBPCAJLPM = FAGMGGJEEDO.JAGBPCAJLPM;
			}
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
		if (NFFKJPBFJEF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NFFKJPBFJEF);
		}
		if (EEMIJBMHGML != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEMIJBMHGML);
		}
		if (JAGBPCAJLPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JAGBPCAJLPM);
		}
		return num;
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
				NFFKJPBFJEF = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				EEMIJBMHGML = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JAGBPCAJLPM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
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
		if (NFFKJPBFJEF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(NFFKJPBFJEF);
		}
		if (EEMIJBMHGML != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EEMIJBMHGML);
		}
		if (JAGBPCAJLPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JAGBPCAJLPM);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
