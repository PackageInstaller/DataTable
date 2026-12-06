using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DAEMAOGENLG : FNJFJGIKAEC, IMessage<DAEMAOGENLG>, IMessage, IEquatable<DAEMAOGENLG>, IDeepCloneable<DAEMAOGENLG>
{
	private static readonly MessageParser<DAEMAOGENLG> MMNJJHHIGGP = new MessageParser<DAEMAOGENLG>(() => new DAEMAOGENLG());

	public const int AMBKOCDCLHC = 1;

	private uint IHHPGDCNFIH;

	public const int EHNAKONEFOC = 2;

	private static readonly FieldCodec<uint> JPEMAMFALNL = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> OKPBJOFNPLG = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DAEMAOGENLG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyEventNodeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BBANDAPNOLB
	{
		get
		{
			return IHHPGDCNFIH;
		}
		set
		{
			IHHPGDCNFIH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OMLLHNECHED => OKPBJOFNPLG;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BBANDAPNOLB != 0)
		{
			num ^= BBANDAPNOLB.GetHashCode();
		}
		return num ^ OKPBJOFNPLG.GetHashCode();
	}

	[DebuggerNonUserCode]
	public DAEMAOGENLG()
	{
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
		if (BBANDAPNOLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBANDAPNOLB);
		}
		return num + OKPBJOFNPLG.CalculateSize(JPEMAMFALNL);
	}

	public override long GetID()
	{
		return BBANDAPNOLB;
	}

	[DebuggerNonUserCode]
	public bool Equals(DAEMAOGENLG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BBANDAPNOLB != FAGMGGJEEDO.BBANDAPNOLB)
		{
			return false;
		}
		if (!OKPBJOFNPLG.Equals(FAGMGGJEEDO.OKPBJOFNPLG))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BBANDAPNOLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BBANDAPNOLB);
		}
		OKPBJOFNPLG.WriteTo(PIDKCNDGKEF, JPEMAMFALNL);
	}

	[DebuggerNonUserCode]
	public DAEMAOGENLG(DAEMAOGENLG FAGMGGJEEDO)
		: this()
	{
		IHHPGDCNFIH = FAGMGGJEEDO.IHHPGDCNFIH;
		OKPBJOFNPLG = FAGMGGJEEDO.OKPBJOFNPLG.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DAEMAOGENLG);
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
				BBANDAPNOLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				OKPBJOFNPLG.AddEntriesFrom(NJLELAOLJLP, JPEMAMFALNL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DAEMAOGENLG Clone()
	{
		return new DAEMAOGENLG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DAEMAOGENLG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BBANDAPNOLB != 0)
			{
				BBANDAPNOLB = FAGMGGJEEDO.BBANDAPNOLB;
			}
			OKPBJOFNPLG.Add(FAGMGGJEEDO.OKPBJOFNPLG);
		}
	}
}
