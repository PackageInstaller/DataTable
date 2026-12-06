using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OLNHKKBPACK : FNJFJGIKAEC, IMessage<OLNHKKBPACK>, IMessage, IEquatable<OLNHKKBPACK>, IDeepCloneable<OLNHKKBPACK>
{
	private static readonly MessageParser<OLNHKKBPACK> MMNJJHHIGGP = new MessageParser<OLNHKKBPACK>(() => new OLNHKKBPACK());

	public const int NBOOAHDCEKD = 1;

	private uint EHCKIMFKAOK;

	public const int MLIJALMOODK = 2;

	private static readonly FieldCodec<uint> LGHHLNCPAGN = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> OOPFIGDPJFP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<OLNHKKBPACK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMagnetObjectReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HBLLANIANHO
	{
		get
		{
			return EHCKIMFKAOK;
		}
		set
		{
			EHCKIMFKAOK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BHKLIAFGFBL => OOPFIGDPJFP;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HBLLANIANHO != 0)
		{
			num ^= HBLLANIANHO.GetHashCode();
		}
		return num ^ OOPFIGDPJFP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public OLNHKKBPACK Clone()
	{
		return new OLNHKKBPACK(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OLNHKKBPACK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HBLLANIANHO != 0)
			{
				HBLLANIANHO = FAGMGGJEEDO.HBLLANIANHO;
			}
			OOPFIGDPJFP.Add(FAGMGGJEEDO.OOPFIGDPJFP);
		}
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
				HBLLANIANHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				OOPFIGDPJFP.AddEntriesFrom(NJLELAOLJLP, LGHHLNCPAGN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HBLLANIANHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBLLANIANHO);
		}
		return num + OOPFIGDPJFP.CalculateSize(LGHHLNCPAGN);
	}

	[DebuggerNonUserCode]
	public bool Equals(OLNHKKBPACK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HBLLANIANHO != FAGMGGJEEDO.HBLLANIANHO)
		{
			return false;
		}
		if (!OOPFIGDPJFP.Equals(FAGMGGJEEDO.OOPFIGDPJFP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OLNHKKBPACK);
	}

	public override long GetID()
	{
		return HBLLANIANHO;
	}

	[DebuggerNonUserCode]
	public OLNHKKBPACK()
	{
	}

	[DebuggerNonUserCode]
	public OLNHKKBPACK(OLNHKKBPACK FAGMGGJEEDO)
		: this()
	{
		EHCKIMFKAOK = FAGMGGJEEDO.EHCKIMFKAOK;
		OOPFIGDPJFP = FAGMGGJEEDO.OOPFIGDPJFP.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HBLLANIANHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HBLLANIANHO);
		}
		OOPFIGDPJFP.WriteTo(PIDKCNDGKEF, LGHHLNCPAGN);
	}
}
