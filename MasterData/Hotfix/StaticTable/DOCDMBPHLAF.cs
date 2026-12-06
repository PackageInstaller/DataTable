using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DOCDMBPHLAF : FNJFJGIKAEC, IMessage<DOCDMBPHLAF>, IMessage, IEquatable<DOCDMBPHLAF>, IDeepCloneable<DOCDMBPHLAF>
{
	private static readonly MessageParser<DOCDMBPHLAF> MMNJJHHIGGP = new MessageParser<DOCDMBPHLAF>(() => new DOCDMBPHLAF());

	public const int OMECNDNCMKH = 1;

	private uint OBGKAFIDPIH;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DOCDMBPHLAF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitPileReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint AKKJJBIMBAF
	{
		get
		{
			return OBGKAFIDPIH;
		}
		set
		{
			OBGKAFIDPIH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public DOCDMBPHLAF Clone()
	{
		return new DOCDMBPHLAF(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AKKJJBIMBAF != 0)
		{
			num ^= AKKJJBIMBAF.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public DOCDMBPHLAF()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DOCDMBPHLAF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AKKJJBIMBAF != FAGMGGJEEDO.AKKJJBIMBAF)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return AKKJJBIMBAF;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DOCDMBPHLAF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.AKKJJBIMBAF != 0)
			{
				AKKJJBIMBAF = FAGMGGJEEDO.AKKJJBIMBAF;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DOCDMBPHLAF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (AKKJJBIMBAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(AKKJJBIMBAF);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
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
				AKKJJBIMBAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DOCDMBPHLAF(DOCDMBPHLAF FAGMGGJEEDO)
		: this()
	{
		OBGKAFIDPIH = FAGMGGJEEDO.OBGKAFIDPIH;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AKKJJBIMBAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AKKJJBIMBAF);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}
}
