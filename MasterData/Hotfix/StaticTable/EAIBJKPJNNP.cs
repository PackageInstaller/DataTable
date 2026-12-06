using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EAIBJKPJNNP : FNJFJGIKAEC, IMessage<EAIBJKPJNNP>, IMessage, IEquatable<EAIBJKPJNNP>, IDeepCloneable<EAIBJKPJNNP>
{
	private static readonly MessageParser<EAIBJKPJNNP> MMNJJHHIGGP = new MessageParser<EAIBJKPJNNP>(() => new EAIBJKPJNNP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LDNAKPKPGPA = 2;

	private string PPPFOFMDECM = "";

	public const int JPIDPGIBABC = 3;

	private bool FKMMNAOPGKG;

	public const int IODJNCMBJNJ = 4;

	private bool OEHONEJICBD;

	[DebuggerNonUserCode]
	public static MessageParser<EAIBJKPJNNP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneCampReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string ENGBACMJNLC
	{
		get
		{
			return PPPFOFMDECM;
		}
		set
		{
			PPPFOFMDECM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool FOKGEPIFHDH
	{
		get
		{
			return FKMMNAOPGKG;
		}
		set
		{
			FKMMNAOPGKG = value;
		}
	}

	[DebuggerNonUserCode]
	public bool LNCCBPFHGLK
	{
		get
		{
			return OEHONEJICBD;
		}
		set
		{
			OEHONEJICBD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string GAMIKPNGDGN => ENGBACMJNLC;

	public bool KHDGGMBLJEP => FOKGEPIFHDH;

	public bool HKIOEIAJIDN => LNCCBPFHGLK;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ENGBACMJNLC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ENGBACMJNLC);
		}
		if (FOKGEPIFHDH)
		{
			num += 2;
		}
		if (LNCCBPFHGLK)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public EAIBJKPJNNP(EAIBJKPJNNP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPPFOFMDECM = FAGMGGJEEDO.PPPFOFMDECM;
		FKMMNAOPGKG = FAGMGGJEEDO.FKMMNAOPGKG;
		OEHONEJICBD = FAGMGGJEEDO.OEHONEJICBD;
	}

	[DebuggerNonUserCode]
	public EAIBJKPJNNP Clone()
	{
		return new EAIBJKPJNNP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EAIBJKPJNNP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ENGBACMJNLC.Length != 0)
			{
				ENGBACMJNLC = FAGMGGJEEDO.ENGBACMJNLC;
			}
			if (FAGMGGJEEDO.FOKGEPIFHDH)
			{
				FOKGEPIFHDH = FAGMGGJEEDO.FOKGEPIFHDH;
			}
			if (FAGMGGJEEDO.LNCCBPFHGLK)
			{
				LNCCBPFHGLK = FAGMGGJEEDO.LNCCBPFHGLK;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ENGBACMJNLC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(ENGBACMJNLC);
		}
		if (FOKGEPIFHDH)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(FOKGEPIFHDH);
		}
		if (LNCCBPFHGLK)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(LNCCBPFHGLK);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EAIBJKPJNNP);
	}

	[DebuggerNonUserCode]
	public EAIBJKPJNNP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(EAIBJKPJNNP FAGMGGJEEDO)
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
		if (ENGBACMJNLC != FAGMGGJEEDO.ENGBACMJNLC)
		{
			return false;
		}
		if (FOKGEPIFHDH != FAGMGGJEEDO.FOKGEPIFHDH)
		{
			return false;
		}
		if (LNCCBPFHGLK != FAGMGGJEEDO.LNCCBPFHGLK)
		{
			return false;
		}
		return true;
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
			case 18u:
				ENGBACMJNLC = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				FOKGEPIFHDH = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				LNCCBPFHGLK = NJLELAOLJLP.ReadBool();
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
		if (ENGBACMJNLC.Length != 0)
		{
			num ^= ENGBACMJNLC.GetHashCode();
		}
		if (FOKGEPIFHDH)
		{
			num ^= FOKGEPIFHDH.GetHashCode();
		}
		if (LNCCBPFHGLK)
		{
			num ^= LNCCBPFHGLK.GetHashCode();
		}
		return num;
	}
}
