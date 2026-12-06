using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IIKNGIJCJPD : FNJFJGIKAEC, IMessage<IIKNGIJCJPD>, IMessage, IEquatable<IIKNGIJCJPD>, IDeepCloneable<IIKNGIJCJPD>
{
	private static readonly MessageParser<IIKNGIJCJPD> MMNJJHHIGGP = new MessageParser<IIKNGIJCJPD>(() => new IIKNGIJCJPD());

	public const int EIPGGCODFGE = 1;

	private uint KONEMGMDFBB;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IIKNGIJCJPD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LotteryV2PhaseBelongReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint DNDKEOHFOGL
	{
		get
		{
			return KONEMGMDFBB;
		}
		set
		{
			KONEMGMDFBB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (DNDKEOHFOGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DNDKEOHFOGL);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DNDKEOHFOGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNDKEOHFOGL);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public IIKNGIJCJPD(IIKNGIJCJPD FAGMGGJEEDO)
		: this()
	{
		KONEMGMDFBB = FAGMGGJEEDO.KONEMGMDFBB;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IIKNGIJCJPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DNDKEOHFOGL != 0)
			{
				DNDKEOHFOGL = FAGMGGJEEDO.DNDKEOHFOGL;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DNDKEOHFOGL != 0)
		{
			num ^= DNDKEOHFOGL.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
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
				DNDKEOHFOGL = NJLELAOLJLP.ReadUInt32();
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
		return Equals(FAGMGGJEEDO as IIKNGIJCJPD);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(IIKNGIJCJPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DNDKEOHFOGL != FAGMGGJEEDO.DNDKEOHFOGL)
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
	public IIKNGIJCJPD Clone()
	{
		return new IIKNGIJCJPD(this);
	}

	[DebuggerNonUserCode]
	public IIKNGIJCJPD()
	{
	}

	public override long GetID()
	{
		return DNDKEOHFOGL;
	}
}
