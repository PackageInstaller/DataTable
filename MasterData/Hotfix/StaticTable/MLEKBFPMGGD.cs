using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MLEKBFPMGGD : FNJFJGIKAEC, IMessage<MLEKBFPMGGD>, IMessage, IEquatable<MLEKBFPMGGD>, IDeepCloneable<MLEKBFPMGGD>
{
	private static readonly MessageParser<MLEKBFPMGGD> MMNJJHHIGGP = new MessageParser<MLEKBFPMGGD>(() => new MLEKBFPMGGD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BEBFENMNEHO = 2;

	private uint OPHOAJPIMID;

	public const int LHJBCCHLLHB = 3;

	private uint OABFILPBLDD;

	public const int OEGNMCLHMML = 4;

	private uint LAJOIKABMPB;

	[DebuggerNonUserCode]
	public static MessageParser<MLEKBFPMGGD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeAvatarTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NMNNDHHFFIC
	{
		get
		{
			return OPHOAJPIMID;
		}
		set
		{
			OPHOAJPIMID = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KEHBMNINLGN
	{
		get
		{
			return LAJOIKABMPB;
		}
		set
		{
			LAJOIKABMPB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GNIDCNLIIBE => NMNNDHHFFIC;

	public uint DCNCKLOKFJM => BFNMHCFDELN;

	public uint LCHMEGGPHNH => KEHBMNINLGN;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MLEKBFPMGGD);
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
				NMNNDHHFFIC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BFNMHCFDELN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KEHBMNINLGN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public MLEKBFPMGGD(MLEKBFPMGGD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OPHOAJPIMID = FAGMGGJEEDO.OPHOAJPIMID;
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		LAJOIKABMPB = FAGMGGJEEDO.LAJOIKABMPB;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public MLEKBFPMGGD()
	{
	}

	[DebuggerNonUserCode]
	public MLEKBFPMGGD Clone()
	{
		return new MLEKBFPMGGD(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MLEKBFPMGGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NMNNDHHFFIC != 0)
			{
				NMNNDHHFFIC = FAGMGGJEEDO.NMNNDHHFFIC;
			}
			if (FAGMGGJEEDO.BFNMHCFDELN != 0)
			{
				BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
			}
			if (FAGMGGJEEDO.KEHBMNINLGN != 0)
			{
				KEHBMNINLGN = FAGMGGJEEDO.KEHBMNINLGN;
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
		if (NMNNDHHFFIC != 0)
		{
			num ^= NMNNDHHFFIC.GetHashCode();
		}
		if (BFNMHCFDELN != 0)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (KEHBMNINLGN != 0)
		{
			num ^= KEHBMNINLGN.GetHashCode();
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
		if (NMNNDHHFFIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NMNNDHHFFIC);
		}
		if (BFNMHCFDELN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BFNMHCFDELN);
		}
		if (KEHBMNINLGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KEHBMNINLGN);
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
		if (NMNNDHHFFIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NMNNDHHFFIC);
		}
		if (BFNMHCFDELN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BFNMHCFDELN);
		}
		if (KEHBMNINLGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEHBMNINLGN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(MLEKBFPMGGD FAGMGGJEEDO)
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
		if (NMNNDHHFFIC != FAGMGGJEEDO.NMNNDHHFFIC)
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (KEHBMNINLGN != FAGMGGJEEDO.KEHBMNINLGN)
		{
			return false;
		}
		return true;
	}
}
