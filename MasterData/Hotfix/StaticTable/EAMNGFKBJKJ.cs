using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EAMNGFKBJKJ : FNJFJGIKAEC, IMessage<EAMNGFKBJKJ>, IMessage, IEquatable<EAMNGFKBJKJ>, IDeepCloneable<EAMNGFKBJKJ>
{
	private static readonly MessageParser<EAMNGFKBJKJ> MMNJJHHIGGP = new MessageParser<EAMNGFKBJKJ>(() => new EAMNGFKBJKJ());

	public const int MINENHPEAEA = 1;

	private uint CBJCEKMGAIJ;

	public const int JDNOFOONMDK = 2;

	private static readonly FieldCodec<uint> PCDDPPNFBFO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> HBIFOIEEMPK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EAMNGFKBJKJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FitnessgameWitnessReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FOCADKENHOP => HBIFOIEEMPK;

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
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				HBIFOIEEMPK.AddEntriesFrom(NJLELAOLJLP, PCDDPPNFBFO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EAMNGFKBJKJ(EAMNGFKBJKJ FAGMGGJEEDO)
		: this()
	{
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		HBIFOIEEMPK = FAGMGGJEEDO.HBIFOIEEMPK.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(EAMNGFKBJKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (!HBIFOIEEMPK.Equals(FAGMGGJEEDO.HBIFOIEEMPK))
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
	public EAMNGFKBJKJ()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		HBIFOIEEMPK.WriteTo(PIDKCNDGKEF, PCDDPPNFBFO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EAMNGFKBJKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HADLJHNHFNC != 0)
			{
				HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
			}
			HBIFOIEEMPK.Add(FAGMGGJEEDO.HBIFOIEEMPK);
		}
	}

	[DebuggerNonUserCode]
	public EAMNGFKBJKJ Clone()
	{
		return new EAMNGFKBJKJ(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		return num + HBIFOIEEMPK.CalculateSize(PCDDPPNFBFO);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EAMNGFKBJKJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		return num ^ HBIFOIEEMPK.GetHashCode();
	}

	public override long GetID()
	{
		return HADLJHNHFNC;
	}
}
