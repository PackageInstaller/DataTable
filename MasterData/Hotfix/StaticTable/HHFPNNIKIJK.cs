using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HHFPNNIKIJK : FNJFJGIKAEC, IMessage<HHFPNNIKIJK>, IMessage, IEquatable<HHFPNNIKIJK>, IDeepCloneable<HHFPNNIKIJK>
{
	private static readonly MessageParser<HHFPNNIKIJK> MMNJJHHIGGP = new MessageParser<HHFPNNIKIJK>(() => new HHFPNNIKIJK());

	public const int PICGMENPPFO = 1;

	private uint LGFAEIDCOHB;

	public const int PDBJNLLMIEJ = 2;

	private string NBDLEFPNOLO = "";

	[DebuggerNonUserCode]
	public static MessageParser<HHFPNNIKIJK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsBtTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint LHLFAFMGAAP
	{
		get
		{
			return LGFAEIDCOHB;
		}
		set
		{
			LGFAEIDCOHB = value;
		}
	}

	[DebuggerNonUserCode]
	public string BGEBAJOHELK
	{
		get
		{
			return NBDLEFPNOLO;
		}
		set
		{
			NBDLEFPNOLO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint FFDJFELKBCK => LHLFAFMGAAP;

	public string NBPIIGBKJGN => BGEBAJOHELK;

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
				LHLFAFMGAAP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				BGEBAJOHELK = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LHLFAFMGAAP != 0)
		{
			num ^= LHLFAFMGAAP.GetHashCode();
		}
		if (BGEBAJOHELK.Length != 0)
		{
			num ^= BGEBAJOHELK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LHLFAFMGAAP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHLFAFMGAAP);
		}
		if (BGEBAJOHELK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BGEBAJOHELK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HHFPNNIKIJK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LHLFAFMGAAP != 0)
			{
				LHLFAFMGAAP = FAGMGGJEEDO.LHLFAFMGAAP;
			}
			if (FAGMGGJEEDO.BGEBAJOHELK.Length != 0)
			{
				BGEBAJOHELK = FAGMGGJEEDO.BGEBAJOHELK;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(HHFPNNIKIJK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LHLFAFMGAAP != FAGMGGJEEDO.LHLFAFMGAAP)
		{
			return false;
		}
		if (BGEBAJOHELK != FAGMGGJEEDO.BGEBAJOHELK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HHFPNNIKIJK Clone()
	{
		return new HHFPNNIKIJK(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHFPNNIKIJK);
	}

	[DebuggerNonUserCode]
	public HHFPNNIKIJK(HHFPNNIKIJK FAGMGGJEEDO)
		: this()
	{
		LGFAEIDCOHB = FAGMGGJEEDO.LGFAEIDCOHB;
		NBDLEFPNOLO = FAGMGGJEEDO.NBDLEFPNOLO;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LHLFAFMGAAP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LHLFAFMGAAP);
		}
		if (BGEBAJOHELK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BGEBAJOHELK);
		}
	}

	public override long GetID()
	{
		return LHLFAFMGAAP;
	}

	[DebuggerNonUserCode]
	public HHFPNNIKIJK()
	{
	}
}
