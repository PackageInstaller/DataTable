using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ALAAELICBID : FNJFJGIKAEC, IMessage<ALAAELICBID>, IMessage, IEquatable<ALAAELICBID>, IDeepCloneable<ALAAELICBID>
{
	private static readonly MessageParser<ALAAELICBID> MMNJJHHIGGP = new MessageParser<ALAAELICBID>(() => new ALAAELICBID());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int LKMFBFFEDAK = 3;

	private uint JIBLHLBHOCC;

	public const int IIKELDLOOFM = 4;

	private int IHHBEMMENOH;

	public const int HGNFHOOFGMD = 5;

	private uint MHGLGBAJKOK;

	public const int CILIMEJFIJD = 6;

	private string GLIELKLMPMO = "";

	[DebuggerNonUserCode]
	public static MessageParser<ALAAELICBID> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatRunesReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public int IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GHNANCLMLEJ
	{
		get
		{
			return MHGLGBAJKOK;
		}
		set
		{
			MHGLGBAJKOK = value;
		}
	}

	[DebuggerNonUserCode]
	public string EJINJNLEOFD
	{
		get
		{
			return GLIELKLMPMO;
		}
		set
		{
			GLIELKLMPMO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public int AKJFLNJEBCF => IDHNKHMOEHN;

	public uint BNALPFJKOHN => GHNANCLMLEJ;

	public string CKGCAOMHEGM => EJINJNLEOFD;

	[DebuggerNonUserCode]
	public void MergeFrom(ALAAELICBID FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
			{
				IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
			}
			if (FAGMGGJEEDO.GHNANCLMLEJ != 0)
			{
				GHNANCLMLEJ = FAGMGGJEEDO.GHNANCLMLEJ;
			}
			if (FAGMGGJEEDO.EJINJNLEOFD.Length != 0)
			{
				EJINJNLEOFD = FAGMGGJEEDO.EJINJNLEOFD;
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IDHNKHMOEHN);
		}
		if (GHNANCLMLEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GHNANCLMLEJ);
		}
		if (EJINJNLEOFD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EJINJNLEOFD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALAAELICBID);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(IDHNKHMOEHN);
		}
		if (GHNANCLMLEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GHNANCLMLEJ);
		}
		if (EJINJNLEOFD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(EJINJNLEOFD);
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
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (GHNANCLMLEJ != 0)
		{
			num ^= GHNANCLMLEJ.GetHashCode();
		}
		if (EJINJNLEOFD.Length != 0)
		{
			num ^= EJINJNLEOFD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ALAAELICBID Clone()
	{
		return new ALAAELICBID(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public ALAAELICBID(ALAAELICBID FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		MHGLGBAJKOK = FAGMGGJEEDO.MHGLGBAJKOK;
		GLIELKLMPMO = FAGMGGJEEDO.GLIELKLMPMO;
	}

	[DebuggerNonUserCode]
	public ALAAELICBID()
	{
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				GHNANCLMLEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				EJINJNLEOFD = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ALAAELICBID FAGMGGJEEDO)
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
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (GHNANCLMLEJ != FAGMGGJEEDO.GHNANCLMLEJ)
		{
			return false;
		}
		if (EJINJNLEOFD != FAGMGGJEEDO.EJINJNLEOFD)
		{
			return false;
		}
		return true;
	}
}
