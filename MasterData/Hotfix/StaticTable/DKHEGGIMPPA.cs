using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DKHEGGIMPPA : FNJFJGIKAEC, IMessage<DKHEGGIMPPA>, IMessage, IEquatable<DKHEGGIMPPA>, IDeepCloneable<DKHEGGIMPPA>
{
	private static readonly MessageParser<DKHEGGIMPPA> MMNJJHHIGGP = new MessageParser<DKHEGGIMPPA>(() => new DKHEGGIMPPA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AKFOFPLFNGK = 2;

	private uint JLHBDOIDILC;

	public const int MGOBGABJPAH = 3;

	private uint ECDFHGINCPC;

	public const int BJFCOHODOKL = 4;

	private static readonly FieldCodec<uint> BGJGBPJGHDE = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> HKKBNFFAOLK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DKHEGGIMPPA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPlantGunReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KDLGOFFHGDH
	{
		get
		{
			return JLHBDOIDILC;
		}
		set
		{
			JLHBDOIDILC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PFGHFLAOLOB => HKKBNFFAOLK;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GCAFOENGOKM => KDLGOFFHGDH;

	public uint GOLBJICPKEE => LDGIGHCJCIM;

	public RepeatedField<uint> OBBENMOKKDI => PFGHFLAOLOB;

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
		if (KDLGOFFHGDH != 0)
		{
			num ^= KDLGOFFHGDH.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		return num ^ HKKBNFFAOLK.GetHashCode();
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
				KDLGOFFHGDH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				HKKBNFFAOLK.AddEntriesFrom(NJLELAOLJLP, BGJGBPJGHDE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DKHEGGIMPPA FAGMGGJEEDO)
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
		if (KDLGOFFHGDH != FAGMGGJEEDO.KDLGOFFHGDH)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (!HKKBNFFAOLK.Equals(FAGMGGJEEDO.HKKBNFFAOLK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DKHEGGIMPPA()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KDLGOFFHGDH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KDLGOFFHGDH);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		HKKBNFFAOLK.WriteTo(PIDKCNDGKEF, BGJGBPJGHDE);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KDLGOFFHGDH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KDLGOFFHGDH);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		return num + HKKBNFFAOLK.CalculateSize(BGJGBPJGHDE);
	}

	[DebuggerNonUserCode]
	public DKHEGGIMPPA(DKHEGGIMPPA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JLHBDOIDILC = FAGMGGJEEDO.JLHBDOIDILC;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		HKKBNFFAOLK = FAGMGGJEEDO.HKKBNFFAOLK.Clone();
	}

	[DebuggerNonUserCode]
	public DKHEGGIMPPA Clone()
	{
		return new DKHEGGIMPPA(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DKHEGGIMPPA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DKHEGGIMPPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KDLGOFFHGDH != 0)
			{
				KDLGOFFHGDH = FAGMGGJEEDO.KDLGOFFHGDH;
			}
			if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
			{
				LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
			}
			HKKBNFFAOLK.Add(FAGMGGJEEDO.HKKBNFFAOLK);
		}
	}
}
