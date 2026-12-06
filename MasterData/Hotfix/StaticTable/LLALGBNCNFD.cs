using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LLALGBNCNFD : FNJFJGIKAEC, IMessage<LLALGBNCNFD>, IMessage, IEquatable<LLALGBNCNFD>, IDeepCloneable<LLALGBNCNFD>
{
	private static readonly MessageParser<LLALGBNCNFD> MMNJJHHIGGP = new MessageParser<LLALGBNCNFD>(() => new LLALGBNCNFD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int OGAPKMBIPOM = 3;

	private uint CKAJPHFPLLA;

	public const int CLIIDJJAKMP = 4;

	private uint JKFIGMDPLAC;

	[DebuggerNonUserCode]
	public static MessageParser<LLALGBNCNFD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LeaderBoardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DNGKFEIIPPF
	{
		get
		{
			return CKAJPHFPLLA;
		}
		set
		{
			CKAJPHFPLLA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KMGIDJIJBOL
	{
		get
		{
			return JKFIGMDPLAC;
		}
		set
		{
			JKFIGMDPLAC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint CLJAGNNBCDP => DNGKFEIIPPF;

	public uint LJNINEJPMPH => KMGIDJIJBOL;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLALGBNCNFD);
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
		if (DNGKFEIIPPF != 0)
		{
			num ^= DNGKFEIIPPF.GetHashCode();
		}
		if (KMGIDJIJBOL != 0)
		{
			num ^= KMGIDJIJBOL.GetHashCode();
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
		if (DNGKFEIIPPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DNGKFEIIPPF);
		}
		if (KMGIDJIJBOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KMGIDJIJBOL);
		}
	}

	[DebuggerNonUserCode]
	public LLALGBNCNFD Clone()
	{
		return new LLALGBNCNFD(this);
	}

	[DebuggerNonUserCode]
	public LLALGBNCNFD(LLALGBNCNFD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		CKAJPHFPLLA = FAGMGGJEEDO.CKAJPHFPLLA;
		JKFIGMDPLAC = FAGMGGJEEDO.JKFIGMDPLAC;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LLALGBNCNFD FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.DNGKFEIIPPF != 0)
			{
				DNGKFEIIPPF = FAGMGGJEEDO.DNGKFEIIPPF;
			}
			if (FAGMGGJEEDO.KMGIDJIJBOL != 0)
			{
				KMGIDJIJBOL = FAGMGGJEEDO.KMGIDJIJBOL;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LLALGBNCNFD FAGMGGJEEDO)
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
		if (DNGKFEIIPPF != FAGMGGJEEDO.DNGKFEIIPPF)
		{
			return false;
		}
		if (KMGIDJIJBOL != FAGMGGJEEDO.KMGIDJIJBOL)
		{
			return false;
		}
		return true;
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DNGKFEIIPPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KMGIDJIJBOL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LLALGBNCNFD()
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (DNGKFEIIPPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNGKFEIIPPF);
		}
		if (KMGIDJIJBOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMGIDJIJBOL);
		}
		return num;
	}
}
