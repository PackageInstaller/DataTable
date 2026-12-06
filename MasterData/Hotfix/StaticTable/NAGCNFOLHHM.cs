using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NAGCNFOLHHM : FNJFJGIKAEC, IMessage<NAGCNFOLHHM>, IMessage, IEquatable<NAGCNFOLHHM>, IDeepCloneable<NAGCNFOLHHM>
{
	private static readonly MessageParser<NAGCNFOLHHM> MMNJJHHIGGP = new MessageParser<NAGCNFOLHHM>(() => new NAGCNFOLHHM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BPGHPFIOLFJ = 2;

	private uint BLGFJPIEIEI;

	public const int KNPLGCJIAMO = 3;

	private uint FNBDIEJNGMI;

	[DebuggerNonUserCode]
	public static MessageParser<NAGCNFOLHHM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTutorialCommanderReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IEFEGJGGKMH
	{
		get
		{
			return BLGFJPIEIEI;
		}
		set
		{
			BLGFJPIEIEI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ENJFAHGNLKK => IEFEGJGGKMH;

	public uint DFIEAENAOEP => IDCDOBMGOKG;

	[DebuggerNonUserCode]
	public NAGCNFOLHHM Clone()
	{
		return new NAGCNFOLHHM(this);
	}

	[DebuggerNonUserCode]
	public NAGCNFOLHHM()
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
		if (IEFEGJGGKMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IEFEGJGGKMH);
		}
		if (IDCDOBMGOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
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
				IEFEGJGGKMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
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
		if (IEFEGJGGKMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEFEGJGGKMH);
		}
		if (IDCDOBMGOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IEFEGJGGKMH != 0)
		{
			num ^= IEFEGJGGKMH.GetHashCode();
		}
		if (IDCDOBMGOKG != 0)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NAGCNFOLHHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IEFEGJGGKMH != 0)
			{
				IEFEGJGGKMH = FAGMGGJEEDO.IEFEGJGGKMH;
			}
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NAGCNFOLHHM);
	}

	[DebuggerNonUserCode]
	public bool Equals(NAGCNFOLHHM FAGMGGJEEDO)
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
		if (IEFEGJGGKMH != FAGMGGJEEDO.IEFEGJGGKMH)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NAGCNFOLHHM(NAGCNFOLHHM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BLGFJPIEIEI = FAGMGGJEEDO.BLGFJPIEIEI;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
	}
}
