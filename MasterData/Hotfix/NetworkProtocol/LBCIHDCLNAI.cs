using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LBCIHDCLNAI : IMessage<LBCIHDCLNAI>, IMessage, IEquatable<LBCIHDCLNAI>, IDeepCloneable<LBCIHDCLNAI>, IBufferMessage
{
	private static readonly MessageParser<LBCIHDCLNAI> MMNJJHHIGGP = new MessageParser<LBCIHDCLNAI>(() => new LBCIHDCLNAI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NAPPBIONLMK = 1;

	private static readonly MapField<uint, HJKODLFMCMM>.Codec NBAEMCJMMAN = new MapField<uint, HJKODLFMCMM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HJKODLFMCMM.IDHIIDONIOL), 10u);

	private readonly MapField<uint, HJKODLFMCMM> GLJJMFIHMHG = new MapField<uint, HJKODLFMCMM>();

	public const int DIFAOCINHAP = 2;

	private static readonly MapField<uint, NKGEDELEBBD>.Codec JONOFCOGFGM = new MapField<uint, NKGEDELEBBD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NKGEDELEBBD.IDHIIDONIOL), 18u);

	private readonly MapField<uint, NKGEDELEBBD> HOJPFOHILMI = new MapField<uint, NKGEDELEBBD>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LBCIHDCLNAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, HJKODLFMCMM> NACDKBMLMCO => GLJJMFIHMHG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, NKGEDELEBBD> LPIKAFGEDFC => HOJPFOHILMI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LBCIHDCLNAI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LBCIHDCLNAI(LBCIHDCLNAI FAGMGGJEEDO)
		: this()
	{
		GLJJMFIHMHG = FAGMGGJEEDO.GLJJMFIHMHG.Clone();
		HOJPFOHILMI = FAGMGGJEEDO.HOJPFOHILMI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LBCIHDCLNAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			GLJJMFIHMHG.Add(FAGMGGJEEDO.GLJJMFIHMHG);
			HOJPFOHILMI.Add(FAGMGGJEEDO.HOJPFOHILMI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += GLJJMFIHMHG.CalculateSize(NBAEMCJMMAN);
		num += HOJPFOHILMI.CalculateSize(JONOFCOGFGM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NACDKBMLMCO.GetHashCode();
		num ^= LPIKAFGEDFC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LBCIHDCLNAI Clone()
	{
		return new LBCIHDCLNAI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		GLJJMFIHMHG.WriteTo(ref PIDKCNDGKEF, NBAEMCJMMAN);
		HOJPFOHILMI.WriteTo(ref PIDKCNDGKEF, JONOFCOGFGM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			case 10u:
				GLJJMFIHMHG.AddEntriesFrom(ref NJLELAOLJLP, NBAEMCJMMAN);
				break;
			case 18u:
				HOJPFOHILMI.AddEntriesFrom(ref NJLELAOLJLP, JONOFCOGFGM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LBCIHDCLNAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NACDKBMLMCO.Equals(FAGMGGJEEDO.NACDKBMLMCO))
		{
			return false;
		}
		if (!LPIKAFGEDFC.Equals(FAGMGGJEEDO.LPIKAFGEDFC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LBCIHDCLNAI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
