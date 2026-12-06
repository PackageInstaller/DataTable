using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KOMHPPEADLF : FNJFJGIKAEC, IMessage<KOMHPPEADLF>, IMessage, IEquatable<KOMHPPEADLF>, IDeepCloneable<KOMHPPEADLF>
{
	private static readonly MessageParser<KOMHPPEADLF> MMNJJHHIGGP = new MessageParser<KOMHPPEADLF>(() => new KOMHPPEADLF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GNBKDNJMDMG = 2;

	private static readonly FieldCodec<uint> KHCBPLGHICJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> IJGJCIJFIOH = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KOMHPPEADLF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTutorialMainReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> GCJPPKFIMNA => IJGJCIJFIOH;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> KHFGLHBFLCD => GCJPPKFIMNA;

	[DebuggerNonUserCode]
	public void MergeFrom(KOMHPPEADLF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			IJGJCIJFIOH.Add(FAGMGGJEEDO.IJGJCIJFIOH);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KOMHPPEADLF FAGMGGJEEDO)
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
		if (!IJGJCIJFIOH.Equals(FAGMGGJEEDO.IJGJCIJFIOH))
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
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + IJGJCIJFIOH.CalculateSize(KHCBPLGHICJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		IJGJCIJFIOH.WriteTo(PIDKCNDGKEF, KHCBPLGHICJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KOMHPPEADLF);
	}

	[DebuggerNonUserCode]
	public KOMHPPEADLF()
	{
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
			case 18u:
				IJGJCIJFIOH.AddEntriesFrom(NJLELAOLJLP, KHCBPLGHICJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KOMHPPEADLF(KOMHPPEADLF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IJGJCIJFIOH = FAGMGGJEEDO.IJGJCIJFIOH.Clone();
	}

	[DebuggerNonUserCode]
	public KOMHPPEADLF Clone()
	{
		return new KOMHPPEADLF(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ IJGJCIJFIOH.GetHashCode();
	}
}
