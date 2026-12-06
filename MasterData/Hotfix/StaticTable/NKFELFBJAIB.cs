using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NKFELFBJAIB : FNJFJGIKAEC, IMessage<NKFELFBJAIB>, IMessage, IEquatable<NKFELFBJAIB>, IDeepCloneable<NKFELFBJAIB>
{
	private static readonly MessageParser<NKFELFBJAIB> MMNJJHHIGGP = new MessageParser<NKFELFBJAIB>(() => new NKFELFBJAIB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GANJKIFJGNL = 2;

	private string HMDNPLIMFDN = "";

	[DebuggerNonUserCode]
	public static MessageParser<NKFELFBJAIB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GroundGridReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BMIIGAFHLBN
	{
		get
		{
			return HMDNPLIMFDN;
		}
		set
		{
			HMDNPLIMFDN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string OGCDMPENHOI => BMIIGAFHLBN;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BMIIGAFHLBN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BMIIGAFHLBN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NKFELFBJAIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BMIIGAFHLBN.Length != 0)
			{
				BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(NKFELFBJAIB FAGMGGJEEDO)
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
		if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BMIIGAFHLBN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BMIIGAFHLBN);
		}
	}

	[DebuggerNonUserCode]
	public NKFELFBJAIB Clone()
	{
		return new NKFELFBJAIB(this);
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
				BMIIGAFHLBN = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKFELFBJAIB);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public NKFELFBJAIB(NKFELFBJAIB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
	}

	[DebuggerNonUserCode]
	public NKFELFBJAIB()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BMIIGAFHLBN.Length != 0)
		{
			num ^= BMIIGAFHLBN.GetHashCode();
		}
		return num;
	}
}
