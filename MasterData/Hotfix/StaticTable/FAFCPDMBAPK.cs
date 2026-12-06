using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FAFCPDMBAPK : FNJFJGIKAEC, IMessage<FAFCPDMBAPK>, IMessage, IEquatable<FAFCPDMBAPK>, IDeepCloneable<FAFCPDMBAPK>
{
	private static readonly MessageParser<FAFCPDMBAPK> MMNJJHHIGGP = new MessageParser<FAFCPDMBAPK>(() => new FAFCPDMBAPK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OJEMNGAKOBO = 2;

	private string KGEBFLAGKFI = "";

	public const int OIDACEBECFM = 3;

	private string DFOIKCBJAHO = "";

	public const int MDEBBNPGAJJ = 4;

	private uint KLOAJHMENFF;

	[DebuggerNonUserCode]
	public static MessageParser<FAFCPDMBAPK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => JumpBehaviorReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NKKCCBDHBKB
	{
		get
		{
			return KGEBFLAGKFI;
		}
		set
		{
			KGEBFLAGKFI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GLMEDAKFFPC
	{
		get
		{
			return DFOIKCBJAHO;
		}
		set
		{
			DFOIKCBJAHO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint MIGCHIKPBIL
	{
		get
		{
			return KLOAJHMENFF;
		}
		set
		{
			KLOAJHMENFF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string FKBEOPNHDPD => NKKCCBDHBKB;

	public string OBHOMLEBHMD => GLMEDAKFFPC;

	public uint IDFIBFNELBG => MIGCHIKPBIL;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NKKCCBDHBKB.Length != 0)
		{
			num ^= NKKCCBDHBKB.GetHashCode();
		}
		if (GLMEDAKFFPC.Length != 0)
		{
			num ^= GLMEDAKFFPC.GetHashCode();
		}
		if (MIGCHIKPBIL != 0)
		{
			num ^= MIGCHIKPBIL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(FAFCPDMBAPK FAGMGGJEEDO)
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
		if (NKKCCBDHBKB != FAGMGGJEEDO.NKKCCBDHBKB)
		{
			return false;
		}
		if (GLMEDAKFFPC != FAGMGGJEEDO.GLMEDAKFFPC)
		{
			return false;
		}
		if (MIGCHIKPBIL != FAGMGGJEEDO.MIGCHIKPBIL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FAFCPDMBAPK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NKKCCBDHBKB.Length != 0)
			{
				NKKCCBDHBKB = FAGMGGJEEDO.NKKCCBDHBKB;
			}
			if (FAGMGGJEEDO.GLMEDAKFFPC.Length != 0)
			{
				GLMEDAKFFPC = FAGMGGJEEDO.GLMEDAKFFPC;
			}
			if (FAGMGGJEEDO.MIGCHIKPBIL != 0)
			{
				MIGCHIKPBIL = FAGMGGJEEDO.MIGCHIKPBIL;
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
		if (NKKCCBDHBKB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(NKKCCBDHBKB);
		}
		if (GLMEDAKFFPC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GLMEDAKFFPC);
		}
		if (MIGCHIKPBIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MIGCHIKPBIL);
		}
	}

	[DebuggerNonUserCode]
	public FAFCPDMBAPK(FAFCPDMBAPK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KGEBFLAGKFI = FAGMGGJEEDO.KGEBFLAGKFI;
		DFOIKCBJAHO = FAGMGGJEEDO.DFOIKCBJAHO;
		KLOAJHMENFF = FAGMGGJEEDO.KLOAJHMENFF;
	}

	[DebuggerNonUserCode]
	public FAFCPDMBAPK Clone()
	{
		return new FAFCPDMBAPK(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NKKCCBDHBKB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NKKCCBDHBKB);
		}
		if (GLMEDAKFFPC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GLMEDAKFFPC);
		}
		if (MIGCHIKPBIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIGCHIKPBIL);
		}
		return num;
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
			case 18u:
				NKKCCBDHBKB = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				GLMEDAKFFPC = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				MIGCHIKPBIL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FAFCPDMBAPK()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FAFCPDMBAPK);
	}
}
