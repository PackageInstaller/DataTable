using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LDMJBONLMJO : FNJFJGIKAEC, IMessage<LDMJBONLMJO>, IMessage, IEquatable<LDMJBONLMJO>, IDeepCloneable<LDMJBONLMJO>
{
	private static readonly MessageParser<LDMJBONLMJO> MMNJJHHIGGP = new MessageParser<LDMJBONLMJO>(() => new LDMJBONLMJO());

	public const int MBJLBOIMBOD = 1;

	private uint DHGCKBCCPDD;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LDMJBONLMJO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityListReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KHIJMKPBOGI
	{
		get
		{
			return DHGCKBCCPDD;
		}
		set
		{
			DHGCKBCCPDD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KHIJMKPBOGI != 0)
		{
			num ^= KHIJMKPBOGI.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public LDMJBONLMJO(LDMJBONLMJO FAGMGGJEEDO)
		: this()
	{
		DHGCKBCCPDD = FAGMGGJEEDO.DHGCKBCCPDD;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LDMJBONLMJO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KHIJMKPBOGI != 0)
			{
				KHIJMKPBOGI = FAGMGGJEEDO.KHIJMKPBOGI;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LDMJBONLMJO);
	}

	[DebuggerNonUserCode]
	public bool Equals(LDMJBONLMJO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KHIJMKPBOGI != FAGMGGJEEDO.KHIJMKPBOGI)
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
	public LDMJBONLMJO()
	{
	}

	[DebuggerNonUserCode]
	public LDMJBONLMJO Clone()
	{
		return new LDMJBONLMJO(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return KHIJMKPBOGI;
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
				KHIJMKPBOGI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KHIJMKPBOGI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KHIJMKPBOGI);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KHIJMKPBOGI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KHIJMKPBOGI);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}
}
