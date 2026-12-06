using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AMDIFMNMGLJ : FNJFJGIKAEC, IMessage<AMDIFMNMGLJ>, IMessage, IEquatable<AMDIFMNMGLJ>, IDeepCloneable<AMDIFMNMGLJ>
{
	private static readonly MessageParser<AMDIFMNMGLJ> MMNJJHHIGGP = new MessageParser<AMDIFMNMGLJ>(() => new AMDIFMNMGLJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int GHHCIKCGCJB = 3;

	private uint PHPOFBPMLGO;

	public const int IPHMPACHDBB = 4;

	private uint GGLFIIHNJCJ;

	public const int CDBBNJGOBCE = 5;

	private uint DKAADELHCAJ;

	public const int HFOEIADPFPG = 6;

	private string DBNFABEGFGN = "";

	[DebuggerNonUserCode]
	public static MessageParser<AMDIFMNMGLJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CandycatchItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NEKLOPIEFPE
	{
		get
		{
			return PHPOFBPMLGO;
		}
		set
		{
			PHPOFBPMLGO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KFOHOPEJIHI
	{
		get
		{
			return GGLFIIHNJCJ;
		}
		set
		{
			GGLFIIHNJCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EKKBMMPEMOE
	{
		get
		{
			return DKAADELHCAJ;
		}
		set
		{
			DKAADELHCAJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string OAHHPBPBHIC
	{
		get
		{
			return DBNFABEGFGN;
		}
		set
		{
			DBNFABEGFGN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint EFLIKCJBHDH => NEKLOPIEFPE;

	public uint NLDNAJENIIB => KFOHOPEJIHI;

	public uint LHGALDHMEGM => EKKBMMPEMOE;

	public string KOEOHACHIOF => OAHHPBPBHIC;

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
	public AMDIFMNMGLJ(AMDIFMNMGLJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		PHPOFBPMLGO = FAGMGGJEEDO.PHPOFBPMLGO;
		GGLFIIHNJCJ = FAGMGGJEEDO.GGLFIIHNJCJ;
		DKAADELHCAJ = FAGMGGJEEDO.DKAADELHCAJ;
		DBNFABEGFGN = FAGMGGJEEDO.DBNFABEGFGN;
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
				NEKLOPIEFPE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KFOHOPEJIHI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				EKKBMMPEMOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				OAHHPBPBHIC = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(AMDIFMNMGLJ FAGMGGJEEDO)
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
		if (NEKLOPIEFPE != FAGMGGJEEDO.NEKLOPIEFPE)
		{
			return false;
		}
		if (KFOHOPEJIHI != FAGMGGJEEDO.KFOHOPEJIHI)
		{
			return false;
		}
		if (EKKBMMPEMOE != FAGMGGJEEDO.EKKBMMPEMOE)
		{
			return false;
		}
		if (OAHHPBPBHIC != FAGMGGJEEDO.OAHHPBPBHIC)
		{
			return false;
		}
		return true;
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
		if (NEKLOPIEFPE != 0)
		{
			num ^= NEKLOPIEFPE.GetHashCode();
		}
		if (KFOHOPEJIHI != 0)
		{
			num ^= KFOHOPEJIHI.GetHashCode();
		}
		if (EKKBMMPEMOE != 0)
		{
			num ^= EKKBMMPEMOE.GetHashCode();
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			num ^= OAHHPBPBHIC.GetHashCode();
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (NEKLOPIEFPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEKLOPIEFPE);
		}
		if (KFOHOPEJIHI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KFOHOPEJIHI);
		}
		if (EKKBMMPEMOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKKBMMPEMOE);
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OAHHPBPBHIC);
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (NEKLOPIEFPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NEKLOPIEFPE);
		}
		if (KFOHOPEJIHI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KFOHOPEJIHI);
		}
		if (EKKBMMPEMOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(EKKBMMPEMOE);
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(OAHHPBPBHIC);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AMDIFMNMGLJ FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.NEKLOPIEFPE != 0)
			{
				NEKLOPIEFPE = FAGMGGJEEDO.NEKLOPIEFPE;
			}
			if (FAGMGGJEEDO.KFOHOPEJIHI != 0)
			{
				KFOHOPEJIHI = FAGMGGJEEDO.KFOHOPEJIHI;
			}
			if (FAGMGGJEEDO.EKKBMMPEMOE != 0)
			{
				EKKBMMPEMOE = FAGMGGJEEDO.EKKBMMPEMOE;
			}
			if (FAGMGGJEEDO.OAHHPBPBHIC.Length != 0)
			{
				OAHHPBPBHIC = FAGMGGJEEDO.OAHHPBPBHIC;
			}
		}
	}

	[DebuggerNonUserCode]
	public AMDIFMNMGLJ Clone()
	{
		return new AMDIFMNMGLJ(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AMDIFMNMGLJ);
	}

	[DebuggerNonUserCode]
	public AMDIFMNMGLJ()
	{
	}
}
