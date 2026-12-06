using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PPEELGIAONO : FNJFJGIKAEC, IMessage<PPEELGIAONO>, IMessage, IEquatable<PPEELGIAONO>, IDeepCloneable<PPEELGIAONO>
{
	private static readonly MessageParser<PPEELGIAONO> MMNJJHHIGGP = new MessageParser<PPEELGIAONO>(() => new PPEELGIAONO());

	public const int HGLAGKLLMPH = 1;

	private uint IGAFCKJHAPN;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PPEELGIAONO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookPropertyReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OJFHDCIPLDE
	{
		get
		{
			return IGAFCKJHAPN;
		}
		set
		{
			IGAFCKJHAPN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OJFHDCIPLDE != 0)
		{
			num ^= OJFHDCIPLDE.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PPEELGIAONO(PPEELGIAONO FAGMGGJEEDO)
		: this()
	{
		IGAFCKJHAPN = FAGMGGJEEDO.IGAFCKJHAPN;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OJFHDCIPLDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJFHDCIPLDE);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PPEELGIAONO);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PPEELGIAONO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OJFHDCIPLDE != 0)
			{
				OJFHDCIPLDE = FAGMGGJEEDO.OJFHDCIPLDE;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public PPEELGIAONO Clone()
	{
		return new PPEELGIAONO(this);
	}

	public override long GetID()
	{
		return OJFHDCIPLDE;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OJFHDCIPLDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OJFHDCIPLDE);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public PPEELGIAONO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(PPEELGIAONO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OJFHDCIPLDE != FAGMGGJEEDO.OJFHDCIPLDE)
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
				OJFHDCIPLDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}
}
