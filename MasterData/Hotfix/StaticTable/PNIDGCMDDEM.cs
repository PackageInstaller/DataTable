using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PNIDGCMDDEM : FNJFJGIKAEC, IMessage<PNIDGCMDDEM>, IMessage, IEquatable<PNIDGCMDDEM>, IDeepCloneable<PNIDGCMDDEM>
{
	private static readonly MessageParser<PNIDGCMDDEM> MMNJJHHIGGP = new MessageParser<PNIDGCMDDEM>(() => new PNIDGCMDDEM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JHHLJMFFFIM = 2;

	private string GLGPENIFCGD = "";

	public const int DGNCEJCCBPB = 3;

	private string JNLFNBFJGOC = "";

	[DebuggerNonUserCode]
	public static MessageParser<PNIDGCMDDEM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RegionLangSelectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string DJJPFKOHMEH
	{
		get
		{
			return GLGPENIFCGD;
		}
		set
		{
			GLGPENIFCGD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PPNABNOHFMF
	{
		get
		{
			return JNLFNBFJGOC;
		}
		set
		{
			JNLFNBFJGOC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string CMGBAOEMMLA => DJJPFKOHMEH;

	public string CPGHPEMEHHF => PPNABNOHFMF;

	[DebuggerNonUserCode]
	public bool Equals(PNIDGCMDDEM FAGMGGJEEDO)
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
		if (DJJPFKOHMEH != FAGMGGJEEDO.DJJPFKOHMEH)
		{
			return false;
		}
		if (PPNABNOHFMF != FAGMGGJEEDO.PPNABNOHFMF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PNIDGCMDDEM()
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
		if (DJJPFKOHMEH.Length != 0)
		{
			num ^= DJJPFKOHMEH.GetHashCode();
		}
		if (PPNABNOHFMF.Length != 0)
		{
			num ^= PPNABNOHFMF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DJJPFKOHMEH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DJJPFKOHMEH);
		}
		if (PPNABNOHFMF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PPNABNOHFMF);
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
		if (DJJPFKOHMEH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(DJJPFKOHMEH);
		}
		if (PPNABNOHFMF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(PPNABNOHFMF);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PNIDGCMDDEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DJJPFKOHMEH.Length != 0)
			{
				DJJPFKOHMEH = FAGMGGJEEDO.DJJPFKOHMEH;
			}
			if (FAGMGGJEEDO.PPNABNOHFMF.Length != 0)
			{
				PPNABNOHFMF = FAGMGGJEEDO.PPNABNOHFMF;
			}
		}
	}

	[DebuggerNonUserCode]
	public PNIDGCMDDEM Clone()
	{
		return new PNIDGCMDDEM(this);
	}

	[DebuggerNonUserCode]
	public PNIDGCMDDEM(PNIDGCMDDEM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GLGPENIFCGD = FAGMGGJEEDO.GLGPENIFCGD;
		JNLFNBFJGOC = FAGMGGJEEDO.JNLFNBFJGOC;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PNIDGCMDDEM);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				DJJPFKOHMEH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				PPNABNOHFMF = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
