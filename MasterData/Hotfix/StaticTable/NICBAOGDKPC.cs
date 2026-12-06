using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NICBAOGDKPC : FNJFJGIKAEC, IMessage<NICBAOGDKPC>, IMessage, IEquatable<NICBAOGDKPC>, IDeepCloneable<NICBAOGDKPC>
{
	private static readonly MessageParser<NICBAOGDKPC> MMNJJHHIGGP = new MessageParser<NICBAOGDKPC>(() => new NICBAOGDKPC());

	public const int AJEELKEBKOM = 1;

	private uint HGJDICMMJOP;

	public const int PFEOLANIEIO = 2;

	private static readonly FieldCodec<uint> DFCLDLOKEMK = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> OLIPKAMPHLN = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NICBAOGDKPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2DialogueReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MBKJMJBEAHI
	{
		get
		{
			return HGJDICMMJOP;
		}
		set
		{
			HGJDICMMJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> ACKKEJFBADC => OLIPKAMPHLN;

	[DebuggerNonUserCode]
	public NICBAOGDKPC()
	{
	}

	[DebuggerNonUserCode]
	public NICBAOGDKPC(NICBAOGDKPC FAGMGGJEEDO)
		: this()
	{
		HGJDICMMJOP = FAGMGGJEEDO.HGJDICMMJOP;
		OLIPKAMPHLN = FAGMGGJEEDO.OLIPKAMPHLN.Clone();
	}

	public override long GetID()
	{
		return MBKJMJBEAHI;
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
				MBKJMJBEAHI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				OLIPKAMPHLN.AddEntriesFrom(NJLELAOLJLP, DFCLDLOKEMK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MBKJMJBEAHI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MBKJMJBEAHI);
		}
		OLIPKAMPHLN.WriteTo(PIDKCNDGKEF, DFCLDLOKEMK);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MBKJMJBEAHI != 0)
		{
			num ^= MBKJMJBEAHI.GetHashCode();
		}
		return num ^ OLIPKAMPHLN.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NICBAOGDKPC);
	}

	[DebuggerNonUserCode]
	public bool Equals(NICBAOGDKPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MBKJMJBEAHI != FAGMGGJEEDO.MBKJMJBEAHI)
		{
			return false;
		}
		if (!OLIPKAMPHLN.Equals(FAGMGGJEEDO.OLIPKAMPHLN))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MBKJMJBEAHI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBKJMJBEAHI);
		}
		return num + OLIPKAMPHLN.CalculateSize(DFCLDLOKEMK);
	}

	[DebuggerNonUserCode]
	public NICBAOGDKPC Clone()
	{
		return new NICBAOGDKPC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NICBAOGDKPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MBKJMJBEAHI != 0)
			{
				MBKJMJBEAHI = FAGMGGJEEDO.MBKJMJBEAHI;
			}
			OLIPKAMPHLN.Add(FAGMGGJEEDO.OLIPKAMPHLN);
		}
	}
}
