using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GAMOHNPMNCD : FNJFJGIKAEC, IMessage<GAMOHNPMNCD>, IMessage, IEquatable<GAMOHNPMNCD>, IDeepCloneable<GAMOHNPMNCD>
{
	private static readonly MessageParser<GAMOHNPMNCD> MMNJJHHIGGP = new MessageParser<GAMOHNPMNCD>(() => new GAMOHNPMNCD());

	public const int OCOGDPOFJIB = 1;

	private uint OOJLOAJKAPJ;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<GAMOHNPMNCD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DifficultyStoryReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KOIMMNKCGEE
	{
		get
		{
			return OOJLOAJKAPJ;
		}
		set
		{
			OOJLOAJKAPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KOIMMNKCGEE != 0)
		{
			num ^= KOIMMNKCGEE.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GAMOHNPMNCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KOIMMNKCGEE != 0)
			{
				KOIMMNKCGEE = FAGMGGJEEDO.KOIMMNKCGEE;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public GAMOHNPMNCD Clone()
	{
		return new GAMOHNPMNCD(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KOIMMNKCGEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KOIMMNKCGEE);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GAMOHNPMNCD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GAMOHNPMNCD);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KOIMMNKCGEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KOIMMNKCGEE);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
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
				KOIMMNKCGEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GAMOHNPMNCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KOIMMNKCGEE != FAGMGGJEEDO.KOIMMNKCGEE)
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
	public GAMOHNPMNCD(GAMOHNPMNCD FAGMGGJEEDO)
		: this()
	{
		OOJLOAJKAPJ = FAGMGGJEEDO.OOJLOAJKAPJ;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	public override long GetID()
	{
		return KOIMMNKCGEE;
	}
}
