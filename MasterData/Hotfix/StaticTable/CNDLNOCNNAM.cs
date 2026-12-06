using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CNDLNOCNNAM : FNJFJGIKAEC, IMessage<CNDLNOCNNAM>, IMessage, IEquatable<CNDLNOCNNAM>, IDeepCloneable<CNDLNOCNNAM>
{
	private static readonly MessageParser<CNDLNOCNNAM> MMNJJHHIGGP = new MessageParser<CNDLNOCNNAM>(() => new CNDLNOCNNAM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PLGODPPHKIH = 2;

	private static readonly FieldCodec<int> FPICEBNFBBD = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> EGEBFBIFDLJ = new RepeatedField<int>();

	public const int BHODGNOBLDF = 3;

	private string HNIGLGALIOM = "";

	public const int IOFDBMCJCGP = 4;

	private static readonly MapField<uint, uint>.Codec BDFEEDANNBF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> GJOOKEMLDDO = new MapField<uint, uint>();

	public const int OLAJIHEINNJ = 5;

	private bool KEIFGGIJINM;

	[DebuggerNonUserCode]
	public static MessageParser<CNDLNOCNNAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CollectionDropReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ECJJLKNIFHK => EGEBFBIFDLJ;

	[DebuggerNonUserCode]
	public string EIDDONDBINN
	{
		get
		{
			return HNIGLGALIOM;
		}
		set
		{
			HNIGLGALIOM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> EAPLIJKNBHP => GJOOKEMLDDO;

	[DebuggerNonUserCode]
	public bool BCNKDOCJALH
	{
		get
		{
			return KEIFGGIJINM;
		}
		set
		{
			KEIFGGIJINM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<int> AIBAJAILNNK => ECJJLKNIFHK;

	public string MKJLELJJMIJ => EIDDONDBINN;

	public MapField<uint, uint> MNNFFFJEJJK => EAPLIJKNBHP;

	public bool IJJHCIJLACH => BCNKDOCJALH;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += EGEBFBIFDLJ.CalculateSize(FPICEBNFBBD);
		if (EIDDONDBINN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EIDDONDBINN);
		}
		num += GJOOKEMLDDO.CalculateSize(BDFEEDANNBF);
		if (BCNKDOCJALH)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CNDLNOCNNAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			EGEBFBIFDLJ.Add(FAGMGGJEEDO.EGEBFBIFDLJ);
			if (FAGMGGJEEDO.EIDDONDBINN.Length != 0)
			{
				EIDDONDBINN = FAGMGGJEEDO.EIDDONDBINN;
			}
			GJOOKEMLDDO.Add(FAGMGGJEEDO.GJOOKEMLDDO);
			if (FAGMGGJEEDO.BCNKDOCJALH)
			{
				BCNKDOCJALH = FAGMGGJEEDO.BCNKDOCJALH;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNDLNOCNNAM);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= EGEBFBIFDLJ.GetHashCode();
		if (EIDDONDBINN.Length != 0)
		{
			num ^= EIDDONDBINN.GetHashCode();
		}
		num ^= EAPLIJKNBHP.GetHashCode();
		if (BCNKDOCJALH)
		{
			num ^= BCNKDOCJALH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CNDLNOCNNAM Clone()
	{
		return new CNDLNOCNNAM(this);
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
			case 18u:
				EGEBFBIFDLJ.AddEntriesFrom(NJLELAOLJLP, FPICEBNFBBD);
				break;
			case 26u:
				EIDDONDBINN = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				GJOOKEMLDDO.AddEntriesFrom(NJLELAOLJLP, BDFEEDANNBF);
				break;
			case 40u:
				BCNKDOCJALH = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CNDLNOCNNAM FAGMGGJEEDO)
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
		if (!EGEBFBIFDLJ.Equals(FAGMGGJEEDO.EGEBFBIFDLJ))
		{
			return false;
		}
		if (EIDDONDBINN != FAGMGGJEEDO.EIDDONDBINN)
		{
			return false;
		}
		if (!EAPLIJKNBHP.Equals(FAGMGGJEEDO.EAPLIJKNBHP))
		{
			return false;
		}
		if (BCNKDOCJALH != FAGMGGJEEDO.BCNKDOCJALH)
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
		EGEBFBIFDLJ.WriteTo(PIDKCNDGKEF, FPICEBNFBBD);
		if (EIDDONDBINN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(EIDDONDBINN);
		}
		GJOOKEMLDDO.WriteTo(PIDKCNDGKEF, BDFEEDANNBF);
		if (BCNKDOCJALH)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(BCNKDOCJALH);
		}
	}

	[DebuggerNonUserCode]
	public CNDLNOCNNAM(CNDLNOCNNAM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EGEBFBIFDLJ = FAGMGGJEEDO.EGEBFBIFDLJ.Clone();
		HNIGLGALIOM = FAGMGGJEEDO.HNIGLGALIOM;
		GJOOKEMLDDO = FAGMGGJEEDO.GJOOKEMLDDO.Clone();
		KEIFGGIJINM = FAGMGGJEEDO.KEIFGGIJINM;
	}

	[DebuggerNonUserCode]
	public CNDLNOCNNAM()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
