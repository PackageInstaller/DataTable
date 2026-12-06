using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IONOCPJDOIL : FNJFJGIKAEC, IMessage<IONOCPJDOIL>, IMessage, IEquatable<IONOCPJDOIL>, IDeepCloneable<IONOCPJDOIL>
{
	private static readonly MessageParser<IONOCPJDOIL> MMNJJHHIGGP = new MessageParser<IONOCPJDOIL>(() => new IONOCPJDOIL());

	public const int AKFOFPLFNGK = 1;

	private uint JLHBDOIDILC;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IONOCPJDOIL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPlantGunReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KDLGOFFHGDH
	{
		get
		{
			return JLHBDOIDILC;
		}
		set
		{
			JLHBDOIDILC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public IONOCPJDOIL(IONOCPJDOIL FAGMGGJEEDO)
		: this()
	{
		JLHBDOIDILC = FAGMGGJEEDO.JLHBDOIDILC;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KDLGOFFHGDH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KDLGOFFHGDH);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IONOCPJDOIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KDLGOFFHGDH != 0)
			{
				KDLGOFFHGDH = FAGMGGJEEDO.KDLGOFFHGDH;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return KDLGOFFHGDH;
	}

	[DebuggerNonUserCode]
	public bool Equals(IONOCPJDOIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KDLGOFFHGDH != FAGMGGJEEDO.KDLGOFFHGDH)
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
	public IONOCPJDOIL Clone()
	{
		return new IONOCPJDOIL(this);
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
				KDLGOFFHGDH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IONOCPJDOIL);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KDLGOFFHGDH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KDLGOFFHGDH);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KDLGOFFHGDH != 0)
		{
			num ^= KDLGOFFHGDH.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public IONOCPJDOIL()
	{
	}
}
