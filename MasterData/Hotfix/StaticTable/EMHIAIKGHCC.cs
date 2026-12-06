using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EMHIAIKGHCC : FNJFJGIKAEC, IMessage<EMHIAIKGHCC>, IMessage, IEquatable<EMHIAIKGHCC>, IDeepCloneable<EMHIAIKGHCC>
{
	private static readonly MessageParser<EMHIAIKGHCC> MMNJJHHIGGP = new MessageParser<EMHIAIKGHCC>(() => new EMHIAIKGHCC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int PKPODCPDBBA = 3;

	private uint JFJDMKKAALC;

	public const int POFPBLKONPN = 4;

	private uint AFDGBPLJCDG;

	[DebuggerNonUserCode]
	public static MessageParser<EMHIAIKGHCC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunSuitTipsSuitReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKGANCLOMCD
	{
		get
		{
			return JFJDMKKAALC;
		}
		set
		{
			JFJDMKKAALC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CILHKKEOMLJ
	{
		get
		{
			return AFDGBPLJCDG;
		}
		set
		{
			AFDGBPLJCDG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint PEFBIDEENCM => KKGANCLOMCD;

	public uint BCDIJIDJAON => CILHKKEOMLJ;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (KKGANCLOMCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KKGANCLOMCD);
		}
		if (CILHKKEOMLJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CILHKKEOMLJ);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EMHIAIKGHCC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EMHIAIKGHCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.KKGANCLOMCD != 0)
			{
				KKGANCLOMCD = FAGMGGJEEDO.KKGANCLOMCD;
			}
			if (FAGMGGJEEDO.CILHKKEOMLJ != 0)
			{
				CILHKKEOMLJ = FAGMGGJEEDO.CILHKKEOMLJ;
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
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (KKGANCLOMCD != 0)
		{
			num ^= KKGANCLOMCD.GetHashCode();
		}
		if (CILHKKEOMLJ != 0)
		{
			num ^= CILHKKEOMLJ.GetHashCode();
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
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (KKGANCLOMCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKGANCLOMCD);
		}
		if (CILHKKEOMLJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CILHKKEOMLJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public EMHIAIKGHCC()
	{
	}

	[DebuggerNonUserCode]
	public EMHIAIKGHCC(EMHIAIKGHCC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		JFJDMKKAALC = FAGMGGJEEDO.JFJDMKKAALC;
		AFDGBPLJCDG = FAGMGGJEEDO.AFDGBPLJCDG;
	}

	[DebuggerNonUserCode]
	public bool Equals(EMHIAIKGHCC FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (KKGANCLOMCD != FAGMGGJEEDO.KKGANCLOMCD)
		{
			return false;
		}
		if (CILHKKEOMLJ != FAGMGGJEEDO.CILHKKEOMLJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EMHIAIKGHCC Clone()
	{
		return new EMHIAIKGHCC(this);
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KKGANCLOMCD = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CILHKKEOMLJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
