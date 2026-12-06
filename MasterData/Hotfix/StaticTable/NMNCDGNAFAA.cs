using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NMNCDGNAFAA : FNJFJGIKAEC, IMessage<NMNCDGNAFAA>, IMessage, IEquatable<NMNCDGNAFAA>, IDeepCloneable<NMNCDGNAFAA>
{
	private static readonly MessageParser<NMNCDGNAFAA> MMNJJHHIGGP = new MessageParser<NMNCDGNAFAA>(() => new NMNCDGNAFAA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JJLDBLLGDJB = 2;

	private static readonly FieldCodec<double> ABDLHCGELOB = FieldCodec.ForDouble(18u);

	private readonly RepeatedField<double> GJKNCEJJBAE = new RepeatedField<double>();

	[DebuggerNonUserCode]
	public static MessageParser<NMNCDGNAFAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneCameraFogReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<double> MACJDMDFEMA => GJKNCEJJBAE;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<double> HMPKGECGBGP => MACJDMDFEMA;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMNCDGNAFAA);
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
		return num ^ GJKNCEJJBAE.GetHashCode();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public NMNCDGNAFAA()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + GJKNCEJJBAE.CalculateSize(ABDLHCGELOB);
	}

	[DebuggerNonUserCode]
	public NMNCDGNAFAA Clone()
	{
		return new NMNCDGNAFAA(this);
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
			case 17u:
			case 18u:
				GJKNCEJJBAE.AddEntriesFrom(NJLELAOLJLP, ABDLHCGELOB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public NMNCDGNAFAA(NMNCDGNAFAA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GJKNCEJJBAE = FAGMGGJEEDO.GJKNCEJJBAE.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		GJKNCEJJBAE.WriteTo(PIDKCNDGKEF, ABDLHCGELOB);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NMNCDGNAFAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			GJKNCEJJBAE.Add(FAGMGGJEEDO.GJKNCEJJBAE);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NMNCDGNAFAA FAGMGGJEEDO)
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
		if (!GJKNCEJJBAE.Equals(FAGMGGJEEDO.GJKNCEJJBAE))
		{
			return false;
		}
		return true;
	}
}
