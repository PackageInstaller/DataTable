using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KMLNCNDBIKC : FNJFJGIKAEC, IMessage<KMLNCNDBIKC>, IMessage, IEquatable<KMLNCNDBIKC>, IDeepCloneable<KMLNCNDBIKC>
{
	private static readonly MessageParser<KMLNCNDBIKC> MMNJJHHIGGP = new MessageParser<KMLNCNDBIKC>(() => new KMLNCNDBIKC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ONMOAAHLCIE = 2;

	private uint HELHBBECKDJ;

	public const int BMDADPCEIDB = 3;

	private uint CICLLMMFCAG;

	public const int LGJGEALGIBK = 4;

	private uint JCGGNJMJEHE;

	[DebuggerNonUserCode]
	public static MessageParser<KMLNCNDBIKC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonScoreReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MIBKEJFONMD
	{
		get
		{
			return HELHBBECKDJ;
		}
		set
		{
			HELHBBECKDJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FKFAJOOPHFD
	{
		get
		{
			return CICLLMMFCAG;
		}
		set
		{
			CICLLMMFCAG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GDCIKGNGGJE => MIBKEJFONMD;

	public uint HJHOCCHLPCK => FKFAJOOPHFD;

	public uint CFPDINLKEEA => OOPCDMFNNIE;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KMLNCNDBIKC()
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
		if (MIBKEJFONMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MIBKEJFONMD);
		}
		if (FKFAJOOPHFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FKFAJOOPHFD);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KMLNCNDBIKC);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KMLNCNDBIKC(KMLNCNDBIKC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HELHBBECKDJ = FAGMGGJEEDO.HELHBBECKDJ;
		CICLLMMFCAG = FAGMGGJEEDO.CICLLMMFCAG;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MIBKEJFONMD != 0)
		{
			num ^= MIBKEJFONMD.GetHashCode();
		}
		if (FKFAJOOPHFD != 0)
		{
			num ^= FKFAJOOPHFD.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KMLNCNDBIKC Clone()
	{
		return new KMLNCNDBIKC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KMLNCNDBIKC FAGMGGJEEDO)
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
		if (MIBKEJFONMD != FAGMGGJEEDO.MIBKEJFONMD)
		{
			return false;
		}
		if (FKFAJOOPHFD != FAGMGGJEEDO.FKFAJOOPHFD)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MIBKEJFONMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIBKEJFONMD);
		}
		if (FKFAJOOPHFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKFAJOOPHFD);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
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
			case 16u:
				MIBKEJFONMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FKFAJOOPHFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KMLNCNDBIKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MIBKEJFONMD != 0)
			{
				MIBKEJFONMD = FAGMGGJEEDO.MIBKEJFONMD;
			}
			if (FAGMGGJEEDO.FKFAJOOPHFD != 0)
			{
				FKFAJOOPHFD = FAGMGGJEEDO.FKFAJOOPHFD;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
		}
	}
}
