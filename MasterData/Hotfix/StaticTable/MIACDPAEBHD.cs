using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MIACDPAEBHD : FNJFJGIKAEC, IMessage<MIACDPAEBHD>, IMessage, IEquatable<MIACDPAEBHD>, IDeepCloneable<MIACDPAEBHD>
{
	private static readonly MessageParser<MIACDPAEBHD> MMNJJHHIGGP = new MessageParser<MIACDPAEBHD>(() => new MIACDPAEBHD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FBFMJHACDDL = 2;

	private JPKBLHJDOAI BEIKFNOFONJ;

	public const int LAJALFJENKH = 3;

	private static readonly FieldCodec<uint> IJOIGJFPNOO = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> PIHDDFKBLJN = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MIACDPAEBHD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2CatlevelReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DPFKLJOGLIF
	{
		get
		{
			return BEIKFNOFONJ;
		}
		set
		{
			BEIKFNOFONJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IILPPJKCLIO => PIHDDFKBLJN;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LAOALHEMACB => DPFKLJOGLIF;

	public RepeatedField<uint> LLHOLOLDGHL => IILPPJKCLIO;

	[DebuggerNonUserCode]
	public MIACDPAEBHD Clone()
	{
		return new MIACDPAEBHD(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MIACDPAEBHD);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BEIKFNOFONJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DPFKLJOGLIF);
		}
		return num + PIHDDFKBLJN.CalculateSize(IJOIGJFPNOO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MIACDPAEBHD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BEIKFNOFONJ != null)
		{
			if (BEIKFNOFONJ == null)
			{
				BEIKFNOFONJ = new JPKBLHJDOAI();
			}
			DPFKLJOGLIF.MergeFrom(FAGMGGJEEDO.DPFKLJOGLIF);
		}
		PIHDDFKBLJN.Add(FAGMGGJEEDO.PIHDDFKBLJN);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (BEIKFNOFONJ == null)
				{
					BEIKFNOFONJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BEIKFNOFONJ);
				break;
			case 24u:
			case 26u:
				PIHDDFKBLJN.AddEntriesFrom(NJLELAOLJLP, IJOIGJFPNOO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BEIKFNOFONJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DPFKLJOGLIF);
		}
		PIHDDFKBLJN.WriteTo(PIDKCNDGKEF, IJOIGJFPNOO);
	}

	[DebuggerNonUserCode]
	public MIACDPAEBHD(MIACDPAEBHD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DPFKLJOGLIF = ((FAGMGGJEEDO.BEIKFNOFONJ != null) ? FAGMGGJEEDO.DPFKLJOGLIF.Clone() : null);
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN.Clone();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(MIACDPAEBHD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!object.Equals(DPFKLJOGLIF, FAGMGGJEEDO.DPFKLJOGLIF))
		{
			return false;
		}
		if (!PIHDDFKBLJN.Equals(FAGMGGJEEDO.PIHDDFKBLJN))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BEIKFNOFONJ != null)
		{
			num ^= DPFKLJOGLIF.GetHashCode();
		}
		return num ^ PIHDDFKBLJN.GetHashCode();
	}

	[DebuggerNonUserCode]
	public MIACDPAEBHD()
	{
	}
}
