using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IHPLEAGEJKA : FNJFJGIKAEC, IMessage<IHPLEAGEJKA>, IMessage, IEquatable<IHPLEAGEJKA>, IDeepCloneable<IHPLEAGEJKA>
{
	private static readonly MessageParser<IHPLEAGEJKA> MMNJJHHIGGP = new MessageParser<IHPLEAGEJKA>(() => new IHPLEAGEJKA());

	public const int MINENHPEAEA = 1;

	private uint CBJCEKMGAIJ;

	public const int IKMAALEJAJO = 2;

	private static readonly FieldCodec<uint> LAEGAEBALGE = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FHNHHMKHFDL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IHPLEAGEJKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FitnessgameTaskReflection.Descriptor.MessageTypes.get_Item(2);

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
	public RepeatedField<uint> NCJEBBJBGDG => FHNHHMKHFDL;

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
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				FHNHHMKHFDL.AddEntriesFrom(NJLELAOLJLP, LAEGAEBALGE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		return num + FHNHHMKHFDL.CalculateSize(LAEGAEBALGE);
	}

	[DebuggerNonUserCode]
	public IHPLEAGEJKA Clone()
	{
		return new IHPLEAGEJKA(this);
	}

	[DebuggerNonUserCode]
	public IHPLEAGEJKA(IHPLEAGEJKA FAGMGGJEEDO)
		: this()
	{
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		FHNHHMKHFDL = FAGMGGJEEDO.FHNHHMKHFDL.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IHPLEAGEJKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HADLJHNHFNC != 0)
			{
				HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
			}
			FHNHHMKHFDL.Add(FAGMGGJEEDO.FHNHHMKHFDL);
		}
	}

	[DebuggerNonUserCode]
	public IHPLEAGEJKA()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		return num ^ FHNHHMKHFDL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IHPLEAGEJKA);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		FHNHHMKHFDL.WriteTo(PIDKCNDGKEF, LAEGAEBALGE);
	}

	public override long GetID()
	{
		return HADLJHNHFNC;
	}

	[DebuggerNonUserCode]
	public bool Equals(IHPLEAGEJKA FAGMGGJEEDO)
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
		if (!FHNHHMKHFDL.Equals(FAGMGGJEEDO.FHNHHMKHFDL))
		{
			return false;
		}
		return true;
	}
}
