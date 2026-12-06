using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FDOMPLOHNPE : FNJFJGIKAEC, IMessage<FDOMPLOHNPE>, IMessage, IEquatable<FDOMPLOHNPE>, IDeepCloneable<FDOMPLOHNPE>
{
	private static readonly MessageParser<FDOMPLOHNPE> MMNJJHHIGGP = new MessageParser<FDOMPLOHNPE>(() => new FDOMPLOHNPE());

	public const int EJDACNAFABO = 1;

	private uint MGGKFKDFBPP;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FDOMPLOHNPE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossGunListReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HMAGFIPFNOH
	{
		get
		{
			return MGGKFKDFBPP;
		}
		set
		{
			MGGKFKDFBPP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	public override long GetID()
	{
		return HMAGFIPFNOH;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FDOMPLOHNPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HMAGFIPFNOH != 0)
			{
				HMAGFIPFNOH = FAGMGGJEEDO.HMAGFIPFNOH;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public FDOMPLOHNPE(FDOMPLOHNPE FAGMGGJEEDO)
		: this()
	{
		MGGKFKDFBPP = FAGMGGJEEDO.MGGKFKDFBPP;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HMAGFIPFNOH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMAGFIPFNOH);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public FDOMPLOHNPE()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HMAGFIPFNOH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HMAGFIPFNOH);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FDOMPLOHNPE);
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
				HMAGFIPFNOH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FDOMPLOHNPE Clone()
	{
		return new FDOMPLOHNPE(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FDOMPLOHNPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HMAGFIPFNOH != FAGMGGJEEDO.HMAGFIPFNOH)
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
	public override int GetHashCode()
	{
		int num = 1;
		if (HMAGFIPFNOH != 0)
		{
			num ^= HMAGFIPFNOH.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}
}
