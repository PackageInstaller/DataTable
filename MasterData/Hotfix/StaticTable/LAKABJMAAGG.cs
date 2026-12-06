using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LAKABJMAAGG : FNJFJGIKAEC, IMessage<LAKABJMAAGG>, IMessage, IEquatable<LAKABJMAAGG>, IDeepCloneable<LAKABJMAAGG>
{
	private static readonly MessageParser<LAKABJMAAGG> MMNJJHHIGGP = new MessageParser<LAKABJMAAGG>(() => new LAKABJMAAGG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ANCKBDDLBAH = 2;

	private int HCPDBCCPBPA;

	[DebuggerNonUserCode]
	public static MessageParser<LAKABJMAAGG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PsFunctionsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PGGIPMNNIKI
	{
		get
		{
			return HCPDBCCPBPA;
		}
		set
		{
			HCPDBCCPBPA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int IJGFEIPLPLK => PGGIPMNNIKI;

	[DebuggerNonUserCode]
	public void MergeFrom(LAKABJMAAGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PGGIPMNNIKI != 0)
			{
				PGGIPMNNIKI = FAGMGGJEEDO.PGGIPMNNIKI;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PGGIPMNNIKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(PGGIPMNNIKI);
		}
	}

	[DebuggerNonUserCode]
	public LAKABJMAAGG(LAKABJMAAGG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HCPDBCCPBPA = FAGMGGJEEDO.HCPDBCCPBPA;
	}

	[DebuggerNonUserCode]
	public LAKABJMAAGG()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LAKABJMAAGG);
	}

	[DebuggerNonUserCode]
	public LAKABJMAAGG Clone()
	{
		return new LAKABJMAAGG(this);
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
	public bool Equals(LAKABJMAAGG FAGMGGJEEDO)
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
		if (PGGIPMNNIKI != FAGMGGJEEDO.PGGIPMNNIKI)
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
		if (PGGIPMNNIKI != 0)
		{
			num ^= PGGIPMNNIKI.GetHashCode();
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
				PGGIPMNNIKI = NJLELAOLJLP.ReadInt32();
				break;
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
		if (PGGIPMNNIKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PGGIPMNNIKI);
		}
		return num;
	}
}
