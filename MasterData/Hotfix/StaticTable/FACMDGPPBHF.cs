using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FACMDGPPBHF : FNJFJGIKAEC, IMessage<FACMDGPPBHF>, IMessage, IEquatable<FACMDGPPBHF>, IDeepCloneable<FACMDGPPBHF>
{
	private static readonly MessageParser<FACMDGPPBHF> MMNJJHHIGGP = new MessageParser<FACMDGPPBHF>(() => new FACMDGPPBHF());

	public const int PFKCANIBGNM = 1;

	private uint FOFOMGHPCLP;

	public const int IKMAALEJAJO = 2;

	private static readonly FieldCodec<uint> LAEGAEBALGE = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FHNHHMKHFDL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FACMDGPPBHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEndgameTaskReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OPDLOFANENP
	{
		get
		{
			return FOFOMGHPCLP;
		}
		set
		{
			FOFOMGHPCLP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NCJEBBJBGDG => FHNHHMKHFDL;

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
				OPDLOFANENP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				FHNHHMKHFDL.AddEntriesFrom(NJLELAOLJLP, LAEGAEBALGE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FACMDGPPBHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OPDLOFANENP != FAGMGGJEEDO.OPDLOFANENP)
		{
			return false;
		}
		if (!FHNHHMKHFDL.Equals(FAGMGGJEEDO.FHNHHMKHFDL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FACMDGPPBHF(FACMDGPPBHF FAGMGGJEEDO)
		: this()
	{
		FOFOMGHPCLP = FAGMGGJEEDO.FOFOMGHPCLP;
		FHNHHMKHFDL = FAGMGGJEEDO.FHNHHMKHFDL.Clone();
	}

	public override long GetID()
	{
		return OPDLOFANENP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FACMDGPPBHF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FACMDGPPBHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OPDLOFANENP != 0)
			{
				OPDLOFANENP = FAGMGGJEEDO.OPDLOFANENP;
			}
			FHNHHMKHFDL.Add(FAGMGGJEEDO.FHNHHMKHFDL);
		}
	}

	[DebuggerNonUserCode]
	public FACMDGPPBHF()
	{
	}

	[DebuggerNonUserCode]
	public FACMDGPPBHF Clone()
	{
		return new FACMDGPPBHF(this);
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
		if (OPDLOFANENP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPDLOFANENP);
		}
		return num + FHNHHMKHFDL.CalculateSize(LAEGAEBALGE);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OPDLOFANENP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OPDLOFANENP);
		}
		FHNHHMKHFDL.WriteTo(PIDKCNDGKEF, LAEGAEBALGE);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OPDLOFANENP != 0)
		{
			num ^= OPDLOFANENP.GetHashCode();
		}
		return num ^ FHNHHMKHFDL.GetHashCode();
	}
}
