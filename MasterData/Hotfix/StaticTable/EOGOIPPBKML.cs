using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EOGOIPPBKML : FNJFJGIKAEC, IMessage<EOGOIPPBKML>, IMessage, IEquatable<EOGOIPPBKML>, IDeepCloneable<EOGOIPPBKML>
{
	private static readonly MessageParser<EOGOIPPBKML> MMNJJHHIGGP = new MessageParser<EOGOIPPBKML>(() => new EOGOIPPBKML());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AABDMBJINAC = 2;

	private uint AHHEHLBBKCC;

	public const int LJLEIFHOOJE = 3;

	private uint ICAEBIGDDCP;

	[DebuggerNonUserCode]
	public static MessageParser<EOGOIPPBKML> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTutorialDoorReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BPOLPJFNNCJ
	{
		get
		{
			return AHHEHLBBKCC;
		}
		set
		{
			AHHEHLBBKCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MBFMPGDLIKN
	{
		get
		{
			return ICAEBIGDDCP;
		}
		set
		{
			ICAEBIGDDCP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LGKKPAIPPBM => BPOLPJFNNCJ;

	public uint JDPLBAMGNAN => MBFMPGDLIKN;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BPOLPJFNNCJ != 0)
		{
			num ^= BPOLPJFNNCJ.GetHashCode();
		}
		if (MBFMPGDLIKN != 0)
		{
			num ^= MBFMPGDLIKN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public EOGOIPPBKML Clone()
	{
		return new EOGOIPPBKML(this);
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
				BPOLPJFNNCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MBFMPGDLIKN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EOGOIPPBKML FAGMGGJEEDO)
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
		if (BPOLPJFNNCJ != FAGMGGJEEDO.BPOLPJFNNCJ)
		{
			return false;
		}
		if (MBFMPGDLIKN != FAGMGGJEEDO.MBFMPGDLIKN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EOGOIPPBKML()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EOGOIPPBKML FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BPOLPJFNNCJ != 0)
			{
				BPOLPJFNNCJ = FAGMGGJEEDO.BPOLPJFNNCJ;
			}
			if (FAGMGGJEEDO.MBFMPGDLIKN != 0)
			{
				MBFMPGDLIKN = FAGMGGJEEDO.MBFMPGDLIKN;
			}
		}
	}

	[DebuggerNonUserCode]
	public EOGOIPPBKML(EOGOIPPBKML FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AHHEHLBBKCC = FAGMGGJEEDO.AHHEHLBBKCC;
		ICAEBIGDDCP = FAGMGGJEEDO.ICAEBIGDDCP;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EOGOIPPBKML);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BPOLPJFNNCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BPOLPJFNNCJ);
		}
		if (MBFMPGDLIKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MBFMPGDLIKN);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BPOLPJFNNCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPOLPJFNNCJ);
		}
		if (MBFMPGDLIKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBFMPGDLIKN);
		}
		return num;
	}
}
