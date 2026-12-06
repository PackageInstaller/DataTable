using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BMDHOEJOFJO : FNJFJGIKAEC, IMessage<BMDHOEJOFJO>, IMessage, IEquatable<BMDHOEJOFJO>, IDeepCloneable<BMDHOEJOFJO>
{
	private static readonly MessageParser<BMDHOEJOFJO> MMNJJHHIGGP = new MessageParser<BMDHOEJOFJO>(() => new BMDHOEJOFJO());

	public const int AMBKOCDCLHC = 1;

	private uint IHHPGDCNFIH;

	public const int EHNAKONEFOC = 2;

	private static readonly FieldCodec<uint> JPEMAMFALNL = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> OKPBJOFNPLG = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BMDHOEJOFJO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyNormalNodeReflection.Descriptor.MessageTypes.get_Item(2);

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
	public BMDHOEJOFJO Clone()
	{
		return new BMDHOEJOFJO(this);
	}

	public override long GetID()
	{
		return BBANDAPNOLB;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BMDHOEJOFJO FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public BMDHOEJOFJO()
	{
	}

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BMDHOEJOFJO);
	}

	[DebuggerNonUserCode]
	public BMDHOEJOFJO(BMDHOEJOFJO FAGMGGJEEDO)
		: this()
	{
		IHHPGDCNFIH = FAGMGGJEEDO.IHHPGDCNFIH;
		OKPBJOFNPLG = FAGMGGJEEDO.OKPBJOFNPLG.Clone();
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(BMDHOEJOFJO FAGMGGJEEDO)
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
}
