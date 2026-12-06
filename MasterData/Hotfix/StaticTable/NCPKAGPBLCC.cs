using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NCPKAGPBLCC : FNJFJGIKAEC, IMessage<NCPKAGPBLCC>, IMessage, IEquatable<NCPKAGPBLCC>, IDeepCloneable<NCPKAGPBLCC>
{
	private static readonly MessageParser<NCPKAGPBLCC> MMNJJHHIGGP = new MessageParser<NCPKAGPBLCC>(() => new NCPKAGPBLCC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LIIHPFKAMJH = 2;

	private uint PBLIDFHEBFM;

	public const int OBDIPCJGLJA = 3;

	private uint PBBLJHPHCPP;

	public const int EHMGDBJBADD = 4;

	private long LEGHPOFNCCE;

	public const int HFHNEBICPML = 5;

	private long ILNECKEJFMM;

	[DebuggerNonUserCode]
	public static MessageParser<NCPKAGPBLCC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyStorePushReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MJFOKKLDAHN
	{
		get
		{
			return PBLIDFHEBFM;
		}
		set
		{
			PBLIDFHEBFM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EEONJILHNMF
	{
		get
		{
			return PBBLJHPHCPP;
		}
		set
		{
			PBBLJHPHCPP = value;
		}
	}

	[DebuggerNonUserCode]
	public long MACDBCOMCLN
	{
		get
		{
			return LEGHPOFNCCE;
		}
		set
		{
			LEGHPOFNCCE = value;
		}
	}

	[DebuggerNonUserCode]
	public long LKHOJFPFBAF
	{
		get
		{
			return ILNECKEJFMM;
		}
		set
		{
			ILNECKEJFMM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PODMOKGJGJN => MJFOKKLDAHN;

	public uint NDAEOMFGCGE => EEONJILHNMF;

	public long MOJBCELMCFH => MACDBCOMCLN;

	public long FAGLEFNDPLG => LKHOJFPFBAF;

	[DebuggerNonUserCode]
	public NCPKAGPBLCC Clone()
	{
		return new NCPKAGPBLCC(this);
	}

	[DebuggerNonUserCode]
	public NCPKAGPBLCC(NCPKAGPBLCC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PBLIDFHEBFM = FAGMGGJEEDO.PBLIDFHEBFM;
		PBBLJHPHCPP = FAGMGGJEEDO.PBBLJHPHCPP;
		LEGHPOFNCCE = FAGMGGJEEDO.LEGHPOFNCCE;
		ILNECKEJFMM = FAGMGGJEEDO.ILNECKEJFMM;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MJFOKKLDAHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJFOKKLDAHN);
		}
		if (EEONJILHNMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEONJILHNMF);
		}
		if (MACDBCOMCLN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MACDBCOMCLN);
		}
		if (LKHOJFPFBAF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LKHOJFPFBAF);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MJFOKKLDAHN != 0)
		{
			num ^= MJFOKKLDAHN.GetHashCode();
		}
		if (EEONJILHNMF != 0)
		{
			num ^= EEONJILHNMF.GetHashCode();
		}
		if (MACDBCOMCLN != 0L)
		{
			num ^= MACDBCOMCLN.GetHashCode();
		}
		if (LKHOJFPFBAF != 0L)
		{
			num ^= LKHOJFPFBAF.GetHashCode();
		}
		return num;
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
		if (MJFOKKLDAHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MJFOKKLDAHN);
		}
		if (EEONJILHNMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EEONJILHNMF);
		}
		if (MACDBCOMCLN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(MACDBCOMCLN);
		}
		if (LKHOJFPFBAF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(LKHOJFPFBAF);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCPKAGPBLCC);
	}

	[DebuggerNonUserCode]
	public NCPKAGPBLCC()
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
				MJFOKKLDAHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EEONJILHNMF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MACDBCOMCLN = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				LKHOJFPFBAF = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NCPKAGPBLCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MJFOKKLDAHN != 0)
			{
				MJFOKKLDAHN = FAGMGGJEEDO.MJFOKKLDAHN;
			}
			if (FAGMGGJEEDO.EEONJILHNMF != 0)
			{
				EEONJILHNMF = FAGMGGJEEDO.EEONJILHNMF;
			}
			if (FAGMGGJEEDO.MACDBCOMCLN != 0L)
			{
				MACDBCOMCLN = FAGMGGJEEDO.MACDBCOMCLN;
			}
			if (FAGMGGJEEDO.LKHOJFPFBAF != 0L)
			{
				LKHOJFPFBAF = FAGMGGJEEDO.LKHOJFPFBAF;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NCPKAGPBLCC FAGMGGJEEDO)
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
		if (MJFOKKLDAHN != FAGMGGJEEDO.MJFOKKLDAHN)
		{
			return false;
		}
		if (EEONJILHNMF != FAGMGGJEEDO.EEONJILHNMF)
		{
			return false;
		}
		if (MACDBCOMCLN != FAGMGGJEEDO.MACDBCOMCLN)
		{
			return false;
		}
		if (LKHOJFPFBAF != FAGMGGJEEDO.LKHOJFPFBAF)
		{
			return false;
		}
		return true;
	}
}
