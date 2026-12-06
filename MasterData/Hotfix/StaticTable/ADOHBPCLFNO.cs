using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ADOHBPCLFNO : FNJFJGIKAEC, IMessage<ADOHBPCLFNO>, IMessage, IEquatable<ADOHBPCLFNO>, IDeepCloneable<ADOHBPCLFNO>
{
	private static readonly MessageParser<ADOHBPCLFNO> MMNJJHHIGGP = new MessageParser<ADOHBPCLFNO>(() => new ADOHBPCLFNO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DOCHGJODDMI = 2;

	private int NLFIFIOECCD;

	public const int FAMHFNNDFIP = 3;

	private int JFOIOOKHKJF;

	public const int LPPNKIMBNHB = 4;

	private int NMMHJLFEBGL;

	[DebuggerNonUserCode]
	public static MessageParser<ADOHBPCLFNO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTutorialAnchorReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BDFDDDMNJBL
	{
		get
		{
			return NLFIFIOECCD;
		}
		set
		{
			NLFIFIOECCD = value;
		}
	}

	[DebuggerNonUserCode]
	public int BOMFNOBHNJA
	{
		get
		{
			return JFOIOOKHKJF;
		}
		set
		{
			JFOIOOKHKJF = value;
		}
	}

	[DebuggerNonUserCode]
	public int AOHJHBNOAIM
	{
		get
		{
			return NMMHJLFEBGL;
		}
		set
		{
			NMMHJLFEBGL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int MDLJCPCEJCM => BDFDDDMNJBL;

	public int JNMGEKPDOCF => BOMFNOBHNJA;

	public int DMDHHKAKIGL => AOHJHBNOAIM;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(ADOHBPCLFNO FAGMGGJEEDO)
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
		if (BDFDDDMNJBL != FAGMGGJEEDO.BDFDDDMNJBL)
		{
			return false;
		}
		if (BOMFNOBHNJA != FAGMGGJEEDO.BOMFNOBHNJA)
		{
			return false;
		}
		if (AOHJHBNOAIM != FAGMGGJEEDO.AOHJHBNOAIM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BDFDDDMNJBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BDFDDDMNJBL);
		}
		if (BOMFNOBHNJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BOMFNOBHNJA);
		}
		if (AOHJHBNOAIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AOHJHBNOAIM);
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
				BDFDDDMNJBL = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				BOMFNOBHNJA = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				AOHJHBNOAIM = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ADOHBPCLFNO Clone()
	{
		return new ADOHBPCLFNO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ADOHBPCLFNO);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public ADOHBPCLFNO(ADOHBPCLFNO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NLFIFIOECCD = FAGMGGJEEDO.NLFIFIOECCD;
		JFOIOOKHKJF = FAGMGGJEEDO.JFOIOOKHKJF;
		NMMHJLFEBGL = FAGMGGJEEDO.NMMHJLFEBGL;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ADOHBPCLFNO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BDFDDDMNJBL != 0)
			{
				BDFDDDMNJBL = FAGMGGJEEDO.BDFDDDMNJBL;
			}
			if (FAGMGGJEEDO.BOMFNOBHNJA != 0)
			{
				BOMFNOBHNJA = FAGMGGJEEDO.BOMFNOBHNJA;
			}
			if (FAGMGGJEEDO.AOHJHBNOAIM != 0)
			{
				AOHJHBNOAIM = FAGMGGJEEDO.AOHJHBNOAIM;
			}
		}
	}

	[DebuggerNonUserCode]
	public ADOHBPCLFNO()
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
		if (BDFDDDMNJBL != 0)
		{
			num ^= BDFDDDMNJBL.GetHashCode();
		}
		if (BOMFNOBHNJA != 0)
		{
			num ^= BOMFNOBHNJA.GetHashCode();
		}
		if (AOHJHBNOAIM != 0)
		{
			num ^= AOHJHBNOAIM.GetHashCode();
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
		if (BDFDDDMNJBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(BDFDDDMNJBL);
		}
		if (BOMFNOBHNJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(BOMFNOBHNJA);
		}
		if (AOHJHBNOAIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(AOHJHBNOAIM);
		}
	}
}
