using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ICIMDDJDFBO : IMessage<ICIMDDJDFBO>, IMessage, IEquatable<ICIMDDJDFBO>, IDeepCloneable<ICIMDDJDFBO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ICIMDDJDFBO> MMNJJHHIGGP = new MessageParser<ICIMDDJDFBO>(() => new ICIMDDJDFBO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DGMBMEGHOJN = 1;

	private static readonly FieldCodec<uint> LMAEHDMPNLA = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> CDKIAAKFBPD = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ICIMDDJDFBO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AfkReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CNOGGPFOGFB => CDKIAAKFBPD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ICIMDDJDFBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CDKIAAKFBPD.Add(FAGMGGJEEDO.CDKIAAKFBPD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				CDKIAAKFBPD.AddEntriesFrom(ref NJLELAOLJLP, LMAEHDMPNLA);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICIMDDJDFBO Clone()
	{
		return new ICIMDDJDFBO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CDKIAAKFBPD.WriteTo(ref PIDKCNDGKEF, LMAEHDMPNLA);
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
		num ^= CDKIAAKFBPD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICIMDDJDFBO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ICIMDDJDFBO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CDKIAAKFBPD.CalculateSize(LMAEHDMPNLA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ICIMDDJDFBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CDKIAAKFBPD.Equals(FAGMGGJEEDO.CDKIAAKFBPD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29249u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ICIMDDJDFBO(ICIMDDJDFBO FAGMGGJEEDO)
		: this()
	{
		CDKIAAKFBPD = FAGMGGJEEDO.CDKIAAKFBPD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
