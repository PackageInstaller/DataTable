using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EFALLJCKGIH : FNJFJGIKAEC, IMessage<EFALLJCKGIH>, IMessage, IEquatable<EFALLJCKGIH>, IDeepCloneable<EFALLJCKGIH>
{
	private static readonly MessageParser<EFALLJCKGIH> MMNJJHHIGGP = new MessageParser<EFALLJCKGIH>(() => new EFALLJCKGIH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private LNDKIBFEJHL GCMIOPOCHGH;

	public const int AMBODCICNPG = 3;

	private uint MHBHNPBPHFD;

	public const int GFCJGMEDFDL = 4;

	private uint FHPMHHPPCIE;

	[DebuggerNonUserCode]
	public static MessageParser<EFALLJCKGIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MessageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public LNDKIBFEJHL NLCEOGLCJCH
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
	public uint OPOECBEMENE
	{
		get
		{
			return MHBHNPBPHFD;
		}
		set
		{
			MHBHNPBPHFD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OGBILKGJHHM
	{
		get
		{
			return FHPMHHPPCIE;
		}
		set
		{
			FHPMHHPPCIE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public LNDKIBFEJHL PAPJDGEPNMB => NLCEOGLCJCH;

	public uint AAJGDDPNAPM => OPOECBEMENE;

	public uint PGFKLPEPMMC => OGBILKGJHHM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EFALLJCKGIH);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != LNDKIBFEJHL.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (OPOECBEMENE != 0)
		{
			num ^= OPOECBEMENE.GetHashCode();
		}
		if (OGBILKGJHHM != 0)
		{
			num ^= OGBILKGJHHM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				GCMIOPOCHGH = (LNDKIBFEJHL)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				OPOECBEMENE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OGBILKGJHHM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EFALLJCKGIH FAGMGGJEEDO)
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
		if (OPOECBEMENE != FAGMGGJEEDO.OPOECBEMENE)
		{
			return false;
		}
		if (OGBILKGJHHM != FAGMGGJEEDO.OGBILKGJHHM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EFALLJCKGIH(EFALLJCKGIH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		MHBHNPBPHFD = FAGMGGJEEDO.MHBHNPBPHFD;
		FHPMHHPPCIE = FAGMGGJEEDO.FHPMHHPPCIE;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != LNDKIBFEJHL.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (OPOECBEMENE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OPOECBEMENE);
		}
		if (OGBILKGJHHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OGBILKGJHHM);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EFALLJCKGIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != LNDKIBFEJHL.None)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.OPOECBEMENE != 0)
			{
				OPOECBEMENE = FAGMGGJEEDO.OPOECBEMENE;
			}
			if (FAGMGGJEEDO.OGBILKGJHHM != 0)
			{
				OGBILKGJHHM = FAGMGGJEEDO.OGBILKGJHHM;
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
		if (NLCEOGLCJCH != LNDKIBFEJHL.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (OPOECBEMENE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPOECBEMENE);
		}
		if (OGBILKGJHHM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGBILKGJHHM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public EFALLJCKGIH()
	{
	}

	[DebuggerNonUserCode]
	public EFALLJCKGIH Clone()
	{
		return new EFALLJCKGIH(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
