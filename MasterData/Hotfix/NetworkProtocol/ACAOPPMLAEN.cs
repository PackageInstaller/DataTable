using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ACAOPPMLAEN : IMessage<ACAOPPMLAEN>, IMessage, IEquatable<ACAOPPMLAEN>, IDeepCloneable<ACAOPPMLAEN>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class HFCBDDPAEIN
	{
		public enum KDJCAJMOFPP
		{
			[OriginalName("PhaseNone")]
			None,
			[OriginalName("PhaseStart")]
			Start,
			[OriginalName("PhaseClose")]
			Close
		}
	}

	private static readonly MessageParser<ACAOPPMLAEN> MMNJJHHIGGP = new MessageParser<ACAOPPMLAEN>(() => new ACAOPPMLAEN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AILODIODPGN = 1;

	private static readonly MapField<uint, CLNBLDMOEDO>.Codec ACGEBDICLPP = new MapField<uint, CLNBLDMOEDO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CLNBLDMOEDO.IDHIIDONIOL), 10u);

	private readonly MapField<uint, CLNBLDMOEDO> KKHBAPKGNMA = new MapField<uint, CLNBLDMOEDO>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ACAOPPMLAEN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventRewardReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, CLNBLDMOEDO> FJDCNODAKBJ => KKHBAPKGNMA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += KKHBAPKGNMA.CalculateSize(ACGEBDICLPP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				KKHBAPKGNMA.AddEntriesFrom(ref NJLELAOLJLP, ACGEBDICLPP);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ACAOPPMLAEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KKHBAPKGNMA.Add(FAGMGGJEEDO.KKHBAPKGNMA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ACAOPPMLAEN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ACAOPPMLAEN Clone()
	{
		return new ACAOPPMLAEN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ACAOPPMLAEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FJDCNODAKBJ.Equals(FAGMGGJEEDO.FJDCNODAKBJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ACAOPPMLAEN(ACAOPPMLAEN FAGMGGJEEDO)
		: this()
	{
		KKHBAPKGNMA = FAGMGGJEEDO.KKHBAPKGNMA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ACAOPPMLAEN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KKHBAPKGNMA.WriteTo(ref PIDKCNDGKEF, ACGEBDICLPP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FJDCNODAKBJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
