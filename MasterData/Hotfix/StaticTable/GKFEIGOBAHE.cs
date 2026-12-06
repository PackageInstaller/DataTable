using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GKFEIGOBAHE : FNJFJGIKAEC, IMessage<GKFEIGOBAHE>, IMessage, IEquatable<GKFEIGOBAHE>, IDeepCloneable<GKFEIGOBAHE>
{
	private static readonly MessageParser<GKFEIGOBAHE> MMNJJHHIGGP = new MessageParser<GKFEIGOBAHE>(() => new GKFEIGOBAHE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JJLFECHOELI = 2;

	private uint IHPBIFOFOHL;

	public const int AHPCCAMPION = 3;

	private static readonly FieldCodec<uint> JCJEFEPJDDF = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> FGKHLDKKLJL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<GKFEIGOBAHE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageStrongholdReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HOOEOAJACDC
	{
		get
		{
			return IHPBIFOFOHL;
		}
		set
		{
			IHPBIFOFOHL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IJKEAFKNBND => FGKHLDKKLJL;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint COJAEMGBMNG => HOOEOAJACDC;

	public RepeatedField<uint> MGGAMAAKFEI => IJKEAFKNBND;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HOOEOAJACDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HOOEOAJACDC);
		}
		FGKHLDKKLJL.WriteTo(PIDKCNDGKEF, JCJEFEPJDDF);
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
				HOOEOAJACDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				FGKHLDKKLJL.AddEntriesFrom(NJLELAOLJLP, JCJEFEPJDDF);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HOOEOAJACDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOOEOAJACDC);
		}
		return num + FGKHLDKKLJL.CalculateSize(JCJEFEPJDDF);
	}

	[DebuggerNonUserCode]
	public GKFEIGOBAHE Clone()
	{
		return new GKFEIGOBAHE(this);
	}

	[DebuggerNonUserCode]
	public GKFEIGOBAHE(GKFEIGOBAHE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IHPBIFOFOHL = FAGMGGJEEDO.IHPBIFOFOHL;
		FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GKFEIGOBAHE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HOOEOAJACDC != 0)
			{
				HOOEOAJACDC = FAGMGGJEEDO.HOOEOAJACDC;
			}
			FGKHLDKKLJL.Add(FAGMGGJEEDO.FGKHLDKKLJL);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKFEIGOBAHE);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HOOEOAJACDC != 0)
		{
			num ^= HOOEOAJACDC.GetHashCode();
		}
		return num ^ FGKHLDKKLJL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public GKFEIGOBAHE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(GKFEIGOBAHE FAGMGGJEEDO)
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
		if (HOOEOAJACDC != FAGMGGJEEDO.HOOEOAJACDC)
		{
			return false;
		}
		if (!FGKHLDKKLJL.Equals(FAGMGGJEEDO.FGKHLDKKLJL))
		{
			return false;
		}
		return true;
	}
}
