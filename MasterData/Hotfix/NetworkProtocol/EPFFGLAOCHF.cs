using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;
using ProtoObject;

[Obsolete]
public sealed class EPFFGLAOCHF : IMessage<EPFFGLAOCHF>, IMessage, IEquatable<EPFFGLAOCHF>, IDeepCloneable<EPFFGLAOCHF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EPFFGLAOCHF> MMNJJHHIGGP = new MessageParser<EPFFGLAOCHF>(() => new EPFFGLAOCHF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CHAHPAIDOAG = 1;

	private LAIGLNOJPMP LPPDNEFBFHA;

	public const int LDHHPJDJBHG = 2;

	private static readonly MapField<uint, InheritProperty>.Codec DPCCKLOMOGE = new MapField<uint, InheritProperty>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, InheritProperty.Parser), 18u);

	private readonly MapField<uint, InheritProperty> JCDNMKALBGP = new MapField<uint, InheritProperty>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EPFFGLAOCHF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ProtoCsmsg.SimCombatReflection.Descriptor.MessageTypes.get_Item(59);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, InheritProperty> GKKILNPNIFD => JCDNMKALBGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				BFPDEPBEOAK = (LAIGLNOJPMP)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
				JCDNMKALBGP.AddEntriesFrom(ref NJLELAOLJLP, DPCCKLOMOGE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BFPDEPBEOAK != LAIGLNOJPMP.Simple)
		{
			num ^= BFPDEPBEOAK.GetHashCode();
		}
		num ^= GKKILNPNIFD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EPFFGLAOCHF Clone()
	{
		return new EPFFGLAOCHF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EPFFGLAOCHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BFPDEPBEOAK != LAIGLNOJPMP.Simple)
			{
				BFPDEPBEOAK = FAGMGGJEEDO.BFPDEPBEOAK;
			}
			JCDNMKALBGP.Add(FAGMGGJEEDO.JCDNMKALBGP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BFPDEPBEOAK != LAIGLNOJPMP.Simple)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BFPDEPBEOAK);
		}
		num += JCDNMKALBGP.CalculateSize(DPCCKLOMOGE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPFFGLAOCHF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EPFFGLAOCHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BFPDEPBEOAK != FAGMGGJEEDO.BFPDEPBEOAK)
		{
			return false;
		}
		if (!GKKILNPNIFD.Equals(FAGMGGJEEDO.GKKILNPNIFD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 11864u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EPFFGLAOCHF(EPFFGLAOCHF FAGMGGJEEDO)
		: this()
	{
		LPPDNEFBFHA = FAGMGGJEEDO.LPPDNEFBFHA;
		JCDNMKALBGP = FAGMGGJEEDO.JCDNMKALBGP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EPFFGLAOCHF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BFPDEPBEOAK != LAIGLNOJPMP.Simple)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)BFPDEPBEOAK);
		}
		JCDNMKALBGP.WriteTo(ref PIDKCNDGKEF, DPCCKLOMOGE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
