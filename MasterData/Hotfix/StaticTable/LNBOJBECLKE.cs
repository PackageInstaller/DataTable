using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LNBOJBECLKE : FNJFJGIKAEC, IMessage<LNBOJBECLKE>, IMessage, IEquatable<LNBOJBECLKE>, IDeepCloneable<LNBOJBECLKE>
{
	private static readonly MessageParser<LNBOJBECLKE> MMNJJHHIGGP = new MessageParser<LNBOJBECLKE>(() => new LNBOJBECLKE());

	public const int IJOHHPAKNAH = 1;

	private uint CIDOELBLMKE;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LNBOJBECLKE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InfrastructureStaffReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JDENBCGBGMD
	{
		get
		{
			return CIDOELBLMKE;
		}
		set
		{
			CIDOELBLMKE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNBOJBECLKE);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JDENBCGBGMD != 0)
		{
			num ^= JDENBCGBGMD.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public LNBOJBECLKE()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JDENBCGBGMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JDENBCGBGMD);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	public override long GetID()
	{
		return JDENBCGBGMD;
	}

	[DebuggerNonUserCode]
	public LNBOJBECLKE Clone()
	{
		return new LNBOJBECLKE(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LNBOJBECLKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JDENBCGBGMD != 0)
			{
				JDENBCGBGMD = FAGMGGJEEDO.JDENBCGBGMD;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JDENBCGBGMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JDENBCGBGMD);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(LNBOJBECLKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JDENBCGBGMD != FAGMGGJEEDO.JDENBCGBGMD)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LNBOJBECLKE(LNBOJBECLKE FAGMGGJEEDO)
		: this()
	{
		CIDOELBLMKE = FAGMGGJEEDO.CIDOELBLMKE;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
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
				JDENBCGBGMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}
}
