using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JEFMLGKFABP : FNJFJGIKAEC, IMessage<JEFMLGKFABP>, IMessage, IEquatable<JEFMLGKFABP>, IDeepCloneable<JEFMLGKFABP>
{
	private static readonly MessageParser<JEFMLGKFABP> MMNJJHHIGGP = new MessageParser<JEFMLGKFABP>(() => new JEFMLGKFABP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HHMCFFBNFAL = 2;

	private string FGNEJBFGDCC = "";

	public const int HPODNONKAOF = 3;

	private bool JNFGJGFCKCM;

	[DebuggerNonUserCode]
	public static MessageParser<JEFMLGKFABP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModelAnimPathReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string FKEOEKIOIKN
	{
		get
		{
			return FGNEJBFGDCC;
		}
		set
		{
			FGNEJBFGDCC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool DINGOBAFBJJ
	{
		get
		{
			return JNFGJGFCKCM;
		}
		set
		{
			JNFGJGFCKCM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string EDMLKCMJGCP => FKEOEKIOIKN;

	public bool NHINFNIMJPI => DINGOBAFBJJ;

	[DebuggerNonUserCode]
	public bool Equals(JEFMLGKFABP FAGMGGJEEDO)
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
		if (FKEOEKIOIKN != FAGMGGJEEDO.FKEOEKIOIKN)
		{
			return false;
		}
		if (DINGOBAFBJJ != FAGMGGJEEDO.DINGOBAFBJJ)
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
		if (FKEOEKIOIKN.Length != 0)
		{
			num ^= FKEOEKIOIKN.GetHashCode();
		}
		if (DINGOBAFBJJ)
		{
			num ^= DINGOBAFBJJ.GetHashCode();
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
			case 18u:
				FKEOEKIOIKN = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				DINGOBAFBJJ = NJLELAOLJLP.ReadBool();
				break;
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
		if (FKEOEKIOIKN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(FKEOEKIOIKN);
		}
		if (DINGOBAFBJJ)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(DINGOBAFBJJ);
		}
	}

	[DebuggerNonUserCode]
	public JEFMLGKFABP()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JEFMLGKFABP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FKEOEKIOIKN.Length != 0)
			{
				FKEOEKIOIKN = FAGMGGJEEDO.FKEOEKIOIKN;
			}
			if (FAGMGGJEEDO.DINGOBAFBJJ)
			{
				DINGOBAFBJJ = FAGMGGJEEDO.DINGOBAFBJJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public JEFMLGKFABP(JEFMLGKFABP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FGNEJBFGDCC = FAGMGGJEEDO.FGNEJBFGDCC;
		JNFGJGFCKCM = FAGMGGJEEDO.JNFGJGFCKCM;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FKEOEKIOIKN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FKEOEKIOIKN);
		}
		if (DINGOBAFBJJ)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JEFMLGKFABP Clone()
	{
		return new JEFMLGKFABP(this);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JEFMLGKFABP);
	}
}
