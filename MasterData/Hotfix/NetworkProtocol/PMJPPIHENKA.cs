using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class PMJPPIHENKA : IMessage<PMJPPIHENKA>, IMessage, IEquatable<PMJPPIHENKA>, IDeepCloneable<PMJPPIHENKA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PMJPPIHENKA> MMNJJHHIGGP = new MessageParser<PMJPPIHENKA>(() => new PMJPPIHENKA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BIEOJOFPEEH = 1;

	private static readonly FieldCodec<uint> MHMDCOCEGBC = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> MJOHDLJGANJ = new RepeatedField<uint>();

	public const int CHAHPAIDOAG = 2;

	private LAIGLNOJPMP LPPDNEFBFHA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PMJPPIHENKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(49);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DIKIAIPKKEG => MJOHDLJGANJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LAIGLNOJPMP BFPDEPBEOAK
	{
		get
		{
			return LPPDNEFBFHA;
		}
		set
		{
			LPPDNEFBFHA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PMJPPIHENKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MJOHDLJGANJ.Add(FAGMGGJEEDO.MJOHDLJGANJ);
			if (FAGMGGJEEDO.BFPDEPBEOAK != LAIGLNOJPMP.Simple)
			{
				BFPDEPBEOAK = FAGMGGJEEDO.BFPDEPBEOAK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
			case 10u:
				MJOHDLJGANJ.AddEntriesFrom(ref NJLELAOLJLP, MHMDCOCEGBC);
				break;
			case 16u:
				BFPDEPBEOAK = (LAIGLNOJPMP)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MJOHDLJGANJ.WriteTo(ref PIDKCNDGKEF, MHMDCOCEGBC);
		if (BFPDEPBEOAK != LAIGLNOJPMP.Simple)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)BFPDEPBEOAK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MJOHDLJGANJ.GetHashCode();
		if (BFPDEPBEOAK != LAIGLNOJPMP.Simple)
		{
			num ^= BFPDEPBEOAK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PMJPPIHENKA Clone()
	{
		return new PMJPPIHENKA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PMJPPIHENKA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PMJPPIHENKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MJOHDLJGANJ.Equals(FAGMGGJEEDO.MJOHDLJGANJ))
		{
			return false;
		}
		if (BFPDEPBEOAK != FAGMGGJEEDO.BFPDEPBEOAK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PMJPPIHENKA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MJOHDLJGANJ.CalculateSize(MHMDCOCEGBC);
		if (BFPDEPBEOAK != LAIGLNOJPMP.Simple)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BFPDEPBEOAK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PMJPPIHENKA(PMJPPIHENKA FAGMGGJEEDO)
		: this()
	{
		MJOHDLJGANJ = FAGMGGJEEDO.MJOHDLJGANJ.Clone();
		LPPDNEFBFHA = FAGMGGJEEDO.LPPDNEFBFHA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 11857u;
	}
}
