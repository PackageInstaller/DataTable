using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NKFOGLFNPOO : IMessage<NKFOGLFNPOO>, IMessage, IEquatable<NKFOGLFNPOO>, IDeepCloneable<NKFOGLFNPOO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NKFOGLFNPOO> MMNJJHHIGGP = new MessageParser<NKFOGLFNPOO>(() => new NKFOGLFNPOO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KDNDIOKOEIB = 1;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int EEKNOFPCPBP = 2;

	private static readonly FieldCodec<OCAEPKKAOLL> KOLFOKMJFLN = FieldCodec.ForMessage(18u, OCAEPKKAOLL.IDHIIDONIOL);

	private readonly RepeatedField<OCAEPKKAOLL> MDILLEJKOKH = new RepeatedField<OCAEPKKAOLL>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NKFOGLFNPOO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(44);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<OCAEPKKAOLL> GICJJDPCHNE => MDILLEJKOKH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NKFOGLFNPOO Clone()
	{
		return new NKFOGLFNPOO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			case 10u:
				CCBJIGCMCBH.AddEntriesFrom(ref NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 18u:
				MDILLEJKOKH.AddEntriesFrom(ref NJLELAOLJLP, KOLFOKMJFLN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		num += MDILLEJKOKH.CalculateSize(KOLFOKMJFLN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CCBJIGCMCBH.WriteTo(ref PIDKCNDGKEF, LEGBHHEPBIF);
		MDILLEJKOKH.WriteTo(ref PIDKCNDGKEF, KOLFOKMJFLN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NKFOGLFNPOO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (!MDILLEJKOKH.Equals(FAGMGGJEEDO.MDILLEJKOKH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKFOGLFNPOO);
	}

	public uint KGGCAEPMFHB()
	{
		return 12539u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKFOGLFNPOO(NKFOGLFNPOO FAGMGGJEEDO)
		: this()
	{
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		MDILLEJKOKH = FAGMGGJEEDO.MDILLEJKOKH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NKFOGLFNPOO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
			MDILLEJKOKH.Add(FAGMGGJEEDO.MDILLEJKOKH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NLDIEBOKMDP.GetHashCode();
		num ^= MDILLEJKOKH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NKFOGLFNPOO()
	{
	}
}
