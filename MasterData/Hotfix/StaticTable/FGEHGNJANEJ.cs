using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FGEHGNJANEJ : FNJFJGIKAEC, IMessage<FGEHGNJANEJ>, IMessage, IEquatable<FGEHGNJANEJ>, IDeepCloneable<FGEHGNJANEJ>
{
	private static readonly MessageParser<FGEHGNJANEJ> MMNJJHHIGGP = new MessageParser<FGEHGNJANEJ>(() => new FGEHGNJANEJ());

	public const int FJPIFIIGGKI = 1;

	private uint EFKCJDBHBFO;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FGEHGNJANEJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemTutorialGroupReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NBIFPAEECFE
	{
		get
		{
			return EFKCJDBHBFO;
		}
		set
		{
			EFKCJDBHBFO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NBIFPAEECFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NBIFPAEECFE);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NBIFPAEECFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NBIFPAEECFE);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FGEHGNJANEJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FGEHGNJANEJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NBIFPAEECFE != 0)
			{
				NBIFPAEECFE = FAGMGGJEEDO.NBIFPAEECFE;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FGEHGNJANEJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NBIFPAEECFE != FAGMGGJEEDO.NBIFPAEECFE)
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
	public FGEHGNJANEJ Clone()
	{
		return new FGEHGNJANEJ(this);
	}

	[DebuggerNonUserCode]
	public FGEHGNJANEJ()
	{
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
				NBIFPAEECFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	public override long GetID()
	{
		return NBIFPAEECFE;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NBIFPAEECFE != 0)
		{
			num ^= NBIFPAEECFE.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public FGEHGNJANEJ(FGEHGNJANEJ FAGMGGJEEDO)
		: this()
	{
		EFKCJDBHBFO = FAGMGGJEEDO.EFKCJDBHBFO;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}
}
