using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ENGFPOPDPIL : FNJFJGIKAEC, IMessage<ENGFPOPDPIL>, IMessage, IEquatable<ENGFPOPDPIL>, IDeepCloneable<ENGFPOPDPIL>
{
	private static readonly MessageParser<ENGFPOPDPIL> MMNJJHHIGGP = new MessageParser<ENGFPOPDPIL>(() => new ENGFPOPDPIL());

	public const int FMGNKAJDPBA = 1;

	private int OCIPLJODEJI;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<int> KDIKPJJACML = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> NAJBBPEDLOM = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ENGFPOPDPIL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspBuffReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int DIODKDCNOPM
	{
		get
		{
			return OCIPLJODEJI;
		}
		set
		{
			OCIPLJODEJI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public ENGFPOPDPIL(ENGFPOPDPIL FAGMGGJEEDO)
		: this()
	{
		OCIPLJODEJI = FAGMGGJEEDO.OCIPLJODEJI;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public ENGFPOPDPIL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(ENGFPOPDPIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DIODKDCNOPM != FAGMGGJEEDO.DIODKDCNOPM)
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
				DIODKDCNOPM = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ENGFPOPDPIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DIODKDCNOPM != 0)
			{
				DIODKDCNOPM = FAGMGGJEEDO.DIODKDCNOPM;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (DIODKDCNOPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(DIODKDCNOPM);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	public override long GetID()
	{
		return DIODKDCNOPM;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENGFPOPDPIL);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DIODKDCNOPM != 0)
		{
			num ^= DIODKDCNOPM.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DIODKDCNOPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DIODKDCNOPM);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public ENGFPOPDPIL Clone()
	{
		return new ENGFPOPDPIL(this);
	}
}
