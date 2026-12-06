using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DGNBLJCCFNF : FNJFJGIKAEC, IMessage<DGNBLJCCFNF>, IMessage, IEquatable<DGNBLJCCFNF>, IDeepCloneable<DGNBLJCCFNF>
{
	private static readonly MessageParser<DGNBLJCCFNF> MMNJJHHIGGP = new MessageParser<DGNBLJCCFNF>(() => new DGNBLJCCFNF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JMKPAOEGOJK = 2;

	private JPKBLHJDOAI ILIACPKIDDG;

	public const int IODOHNLLMJJ = 3;

	private uint CKDLMJBJKHC;

	public const int EDLPGDIECBI = 4;

	private uint HKHODPKPEOE;

	public const int HEHHGHKAEPK = 5;

	private string OJGFPFANFPH = "";

	public const int ALNJINONAGJ = 6;

	private uint ANGJGGGMNAC;

	public const int HBNMKLJONCP = 7;

	private uint PFDEOJFLLIA;

	public const int AABMPAKMDKH = 8;

	private uint KONFKAAOBLN;

	[DebuggerNonUserCode]
	public static MessageParser<DGNBLJCCFNF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackActivityNavigationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI AIICCLJIELP
	{
		get
		{
			return ILIACPKIDDG;
		}
		set
		{
			ILIACPKIDDG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GAGKJCMBJHJ
	{
		get
		{
			return CKDLMJBJKHC;
		}
		set
		{
			CKDLMJBJKHC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MINNJNDHFCP
	{
		get
		{
			return HKHODPKPEOE;
		}
		set
		{
			HKHODPKPEOE = value;
		}
	}

	[DebuggerNonUserCode]
	public string NMDLEJMAGLF
	{
		get
		{
			return OJGFPFANFPH;
		}
		set
		{
			OJGFPFANFPH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint MNEECAKLJIA
	{
		get
		{
			return ANGJGGGMNAC;
		}
		set
		{
			ANGJGGGMNAC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KMAKCOELHIJ
	{
		get
		{
			return PFDEOJFLLIA;
		}
		set
		{
			PFDEOJFLLIA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MEBMPKPLPLA
	{
		get
		{
			return KONFKAAOBLN;
		}
		set
		{
			KONFKAAOBLN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI IGHOOGIMNNI => AIICCLJIELP;

	public uint MMPBBFEFAJN => GAGKJCMBJHJ;

	public uint OFFAGGDDJAM => MINNJNDHFCP;

	public string LJKHBFDMHLB => NMDLEJMAGLF;

	public uint AGDOCOMJNKD => MNEECAKLJIA;

	public uint KLFKNHMEEEN => KMAKCOELHIJ;

	public uint DOFJMKNPKEI => MEBMPKPLPLA;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DGNBLJCCFNF);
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
				if (ILIACPKIDDG == null)
				{
					ILIACPKIDDG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ILIACPKIDDG);
				break;
			case 24u:
				GAGKJCMBJHJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MINNJNDHFCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				NMDLEJMAGLF = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				MNEECAKLJIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KMAKCOELHIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				MEBMPKPLPLA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DGNBLJCCFNF FAGMGGJEEDO)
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
		if (!object.Equals(AIICCLJIELP, FAGMGGJEEDO.AIICCLJIELP))
		{
			return false;
		}
		if (GAGKJCMBJHJ != FAGMGGJEEDO.GAGKJCMBJHJ)
		{
			return false;
		}
		if (MINNJNDHFCP != FAGMGGJEEDO.MINNJNDHFCP)
		{
			return false;
		}
		if (NMDLEJMAGLF != FAGMGGJEEDO.NMDLEJMAGLF)
		{
			return false;
		}
		if (MNEECAKLJIA != FAGMGGJEEDO.MNEECAKLJIA)
		{
			return false;
		}
		if (KMAKCOELHIJ != FAGMGGJEEDO.KMAKCOELHIJ)
		{
			return false;
		}
		if (MEBMPKPLPLA != FAGMGGJEEDO.MEBMPKPLPLA)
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
		if (ILIACPKIDDG != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(AIICCLJIELP);
		}
		if (GAGKJCMBJHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GAGKJCMBJHJ);
		}
		if (MINNJNDHFCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MINNJNDHFCP);
		}
		if (NMDLEJMAGLF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(NMDLEJMAGLF);
		}
		if (MNEECAKLJIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MNEECAKLJIA);
		}
		if (KMAKCOELHIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KMAKCOELHIJ);
		}
		if (MEBMPKPLPLA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(MEBMPKPLPLA);
		}
	}

	[DebuggerNonUserCode]
	public DGNBLJCCFNF Clone()
	{
		return new DGNBLJCCFNF(this);
	}

	[DebuggerNonUserCode]
	public DGNBLJCCFNF(DGNBLJCCFNF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AIICCLJIELP = ((FAGMGGJEEDO.ILIACPKIDDG != null) ? FAGMGGJEEDO.AIICCLJIELP.Clone() : null);
		CKDLMJBJKHC = FAGMGGJEEDO.CKDLMJBJKHC;
		HKHODPKPEOE = FAGMGGJEEDO.HKHODPKPEOE;
		OJGFPFANFPH = FAGMGGJEEDO.OJGFPFANFPH;
		ANGJGGGMNAC = FAGMGGJEEDO.ANGJGGGMNAC;
		PFDEOJFLLIA = FAGMGGJEEDO.PFDEOJFLLIA;
		KONFKAAOBLN = FAGMGGJEEDO.KONFKAAOBLN;
	}

	[DebuggerNonUserCode]
	public DGNBLJCCFNF()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (ILIACPKIDDG != null)
		{
			num ^= AIICCLJIELP.GetHashCode();
		}
		if (GAGKJCMBJHJ != 0)
		{
			num ^= GAGKJCMBJHJ.GetHashCode();
		}
		if (MINNJNDHFCP != 0)
		{
			num ^= MINNJNDHFCP.GetHashCode();
		}
		if (NMDLEJMAGLF.Length != 0)
		{
			num ^= NMDLEJMAGLF.GetHashCode();
		}
		if (MNEECAKLJIA != 0)
		{
			num ^= MNEECAKLJIA.GetHashCode();
		}
		if (KMAKCOELHIJ != 0)
		{
			num ^= KMAKCOELHIJ.GetHashCode();
		}
		if (MEBMPKPLPLA != 0)
		{
			num ^= MEBMPKPLPLA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DGNBLJCCFNF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.ILIACPKIDDG != null)
		{
			if (ILIACPKIDDG == null)
			{
				ILIACPKIDDG = new JPKBLHJDOAI();
			}
			AIICCLJIELP.MergeFrom(FAGMGGJEEDO.AIICCLJIELP);
		}
		if (FAGMGGJEEDO.GAGKJCMBJHJ != 0)
		{
			GAGKJCMBJHJ = FAGMGGJEEDO.GAGKJCMBJHJ;
		}
		if (FAGMGGJEEDO.MINNJNDHFCP != 0)
		{
			MINNJNDHFCP = FAGMGGJEEDO.MINNJNDHFCP;
		}
		if (FAGMGGJEEDO.NMDLEJMAGLF.Length != 0)
		{
			NMDLEJMAGLF = FAGMGGJEEDO.NMDLEJMAGLF;
		}
		if (FAGMGGJEEDO.MNEECAKLJIA != 0)
		{
			MNEECAKLJIA = FAGMGGJEEDO.MNEECAKLJIA;
		}
		if (FAGMGGJEEDO.KMAKCOELHIJ != 0)
		{
			KMAKCOELHIJ = FAGMGGJEEDO.KMAKCOELHIJ;
		}
		if (FAGMGGJEEDO.MEBMPKPLPLA != 0)
		{
			MEBMPKPLPLA = FAGMGGJEEDO.MEBMPKPLPLA;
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
		if (ILIACPKIDDG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AIICCLJIELP);
		}
		if (GAGKJCMBJHJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GAGKJCMBJHJ);
		}
		if (MINNJNDHFCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MINNJNDHFCP);
		}
		if (NMDLEJMAGLF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NMDLEJMAGLF);
		}
		if (MNEECAKLJIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MNEECAKLJIA);
		}
		if (KMAKCOELHIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMAKCOELHIJ);
		}
		if (MEBMPKPLPLA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEBMPKPLPLA);
		}
		return num;
	}
}
