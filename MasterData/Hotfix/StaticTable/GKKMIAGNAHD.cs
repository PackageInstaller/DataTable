using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GKKMIAGNAHD : FNJFJGIKAEC, IMessage<GKKMIAGNAHD>, IMessage, IEquatable<GKKMIAGNAHD>, IDeepCloneable<GKKMIAGNAHD>
{
	private static readonly MessageParser<GKKMIAGNAHD> MMNJJHHIGGP = new MessageParser<GKKMIAGNAHD>(() => new GKKMIAGNAHD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int MHMKHLLBLAG = 3;

	private uint BBFMEGMPIEK;

	public const int OKMLHDAHKMB = 4;

	private JHCFGJPMEPJ NGCHFKAFNBN;

	[DebuggerNonUserCode]
	public static MessageParser<GKKMIAGNAHD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaCumulativeCsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKGEHCPMFDC
	{
		get
		{
			return BBFMEGMPIEK;
		}
		set
		{
			BBFMEGMPIEK = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ CDLGLPAMBLK
	{
		get
		{
			return NGCHFKAFNBN;
		}
		set
		{
			NGCHFKAFNBN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint IEELGIJIDAL => KKGEHCPMFDC;

	public JHCFGJPMEPJ MJBEIBBKNIN => CDLGLPAMBLK;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (KKGEHCPMFDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKGEHCPMFDC);
		}
		if (NGCHFKAFNBN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CDLGLPAMBLK);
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KKGEHCPMFDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (NGCHFKAFNBN == null)
				{
					NGCHFKAFNBN = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(NGCHFKAFNBN);
				break;
			}
		}
	}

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
	public GKKMIAGNAHD(GKKMIAGNAHD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		BBFMEGMPIEK = FAGMGGJEEDO.BBFMEGMPIEK;
		CDLGLPAMBLK = ((FAGMGGJEEDO.NGCHFKAFNBN != null) ? FAGMGGJEEDO.CDLGLPAMBLK.Clone() : null);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (KKGEHCPMFDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KKGEHCPMFDC);
		}
		if (NGCHFKAFNBN != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(CDLGLPAMBLK);
		}
	}

	[DebuggerNonUserCode]
	public GKKMIAGNAHD()
	{
	}

	[DebuggerNonUserCode]
	public GKKMIAGNAHD Clone()
	{
		return new GKKMIAGNAHD(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (KKGEHCPMFDC != 0)
		{
			num ^= KKGEHCPMFDC.GetHashCode();
		}
		if (NGCHFKAFNBN != null)
		{
			num ^= CDLGLPAMBLK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(GKKMIAGNAHD FAGMGGJEEDO)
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
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (KKGEHCPMFDC != FAGMGGJEEDO.KKGEHCPMFDC)
		{
			return false;
		}
		if (!object.Equals(CDLGLPAMBLK, FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKKMIAGNAHD);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GKKMIAGNAHD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.KKGEHCPMFDC != 0)
		{
			KKGEHCPMFDC = FAGMGGJEEDO.KKGEHCPMFDC;
		}
		if (FAGMGGJEEDO.NGCHFKAFNBN != null)
		{
			if (NGCHFKAFNBN == null)
			{
				NGCHFKAFNBN = new JHCFGJPMEPJ();
			}
			CDLGLPAMBLK.MergeFrom(FAGMGGJEEDO.CDLGLPAMBLK);
		}
	}
}
