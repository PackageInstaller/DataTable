using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LLGKPLBBDFP : FNJFJGIKAEC, IMessage<LLGKPLBBDFP>, IMessage, IEquatable<LLGKPLBBDFP>, IDeepCloneable<LLGKPLBBDFP>
{
	private static readonly MessageParser<LLGKPLBBDFP> MMNJJHHIGGP = new MessageParser<LLGKPLBBDFP>(() => new LLGKPLBBDFP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EHEPEMKAIPN = 2;

	private string CODDLBFALKK = "";

	public const int JHNFLJGMLJN = 3;

	private uint OCCELBOOKHD;

	[DebuggerNonUserCode]
	public static MessageParser<LLGKPLBBDFP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTutorialCommanderMessageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string CCHAANKLBOK
	{
		get
		{
			return CODDLBFALKK;
		}
		set
		{
			CODDLBFALKK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string BGFCELOFEOI => CCHAANKLBOK;

	public uint MKLGCENPBKL => FHGFCABIMMN;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LLGKPLBBDFP(LLGKPLBBDFP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CODDLBFALKK = FAGMGGJEEDO.CODDLBFALKK;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLGKPLBBDFP);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CCHAANKLBOK.Length != 0)
		{
			num ^= CCHAANKLBOK.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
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
				CCHAANKLBOK = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(LLGKPLBBDFP FAGMGGJEEDO)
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
		if (CCHAANKLBOK != FAGMGGJEEDO.CCHAANKLBOK)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LLGKPLBBDFP Clone()
	{
		return new LLGKPLBBDFP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LLGKPLBBDFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CCHAANKLBOK.Length != 0)
			{
				CCHAANKLBOK = FAGMGGJEEDO.CCHAANKLBOK;
			}
			if (FAGMGGJEEDO.FHGFCABIMMN != 0)
			{
				FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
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
		if (CCHAANKLBOK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(CCHAANKLBOK);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
	}

	[DebuggerNonUserCode]
	public LLGKPLBBDFP()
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
		if (CCHAANKLBOK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CCHAANKLBOK);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		return num;
	}
}
