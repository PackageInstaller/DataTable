using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CIIAEPABMND : FNJFJGIKAEC, IMessage<CIIAEPABMND>, IMessage, IEquatable<CIIAEPABMND>, IDeepCloneable<CIIAEPABMND>
{
	private static readonly MessageParser<CIIAEPABMND> MMNJJHHIGGP = new MessageParser<CIIAEPABMND>(() => new CIIAEPABMND());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int CMDGDFABKAM = 3;

	private uint BKPFJCPBJMM;

	public const int IFKFMGADNBN = 4;

	private uint DHPDIHMJBGB;

	[DebuggerNonUserCode]
	public static MessageParser<CIIAEPABMND> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoryLevelChangeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LAGFNJMCMNG
	{
		get
		{
			return BKPFJCPBJMM;
		}
		set
		{
			BKPFJCPBJMM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HLGMGCJMJKI
	{
		get
		{
			return DHPDIHMJBGB;
		}
		set
		{
			DHPDIHMJBGB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint GAKNJLEKKNA => LAGFNJMCMNG;

	public uint HKCNNCKBHPM => HLGMGCJMJKI;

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
		if (LAGFNJMCMNG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LAGFNJMCMNG);
		}
		if (HLGMGCJMJKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLGMGCJMJKI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CIIAEPABMND(CIIAEPABMND FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		BKPFJCPBJMM = FAGMGGJEEDO.BKPFJCPBJMM;
		DHPDIHMJBGB = FAGMGGJEEDO.DHPDIHMJBGB;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public CIIAEPABMND()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CIIAEPABMND FAGMGGJEEDO)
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
		if (LAGFNJMCMNG != FAGMGGJEEDO.LAGFNJMCMNG)
		{
			return false;
		}
		if (HLGMGCJMJKI != FAGMGGJEEDO.HLGMGCJMJKI)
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (LAGFNJMCMNG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LAGFNJMCMNG);
		}
		if (HLGMGCJMJKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HLGMGCJMJKI);
		}
	}

	[DebuggerNonUserCode]
	public CIIAEPABMND Clone()
	{
		return new CIIAEPABMND(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CIIAEPABMND);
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
			case 24u:
				LAGFNJMCMNG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HLGMGCJMJKI = NJLELAOLJLP.ReadUInt32();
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
		if (LAGFNJMCMNG != 0)
		{
			num ^= LAGFNJMCMNG.GetHashCode();
		}
		if (HLGMGCJMJKI != 0)
		{
			num ^= HLGMGCJMJKI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CIIAEPABMND FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.LAGFNJMCMNG != 0)
			{
				LAGFNJMCMNG = FAGMGGJEEDO.LAGFNJMCMNG;
			}
			if (FAGMGGJEEDO.HLGMGCJMJKI != 0)
			{
				HLGMGCJMJKI = FAGMGGJEEDO.HLGMGCJMJKI;
			}
		}
	}
}
