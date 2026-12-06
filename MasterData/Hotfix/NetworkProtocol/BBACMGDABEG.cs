using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BBACMGDABEG : IMessage<BBACMGDABEG>, IMessage, IEquatable<BBACMGDABEG>, IDeepCloneable<BBACMGDABEG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BBACMGDABEG> MMNJJHHIGGP = new MessageParser<BBACMGDABEG>(() => new BBACMGDABEG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ILDBGLFLKIM = 1;

	private static readonly MapField<uint, CKKCAGBKPMC>.Codec OCIMLOAAKOG = new MapField<uint, CKKCAGBKPMC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CKKCAGBKPMC.IDHIIDONIOL), 10u);

	private readonly MapField<uint, CKKCAGBKPMC> LPMDNMHEPKK = new MapField<uint, CKKCAGBKPMC>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BBACMGDABEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(58);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, CKKCAGBKPMC> LPHKJPGBKDK => LPMDNMHEPKK;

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
				LPMDNMHEPKK.AddEntriesFrom(ref NJLELAOLJLP, OCIMLOAAKOG);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LPMDNMHEPKK.WriteTo(ref PIDKCNDGKEF, OCIMLOAAKOG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BBACMGDABEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LPHKJPGBKDK.Equals(FAGMGGJEEDO.LPHKJPGBKDK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BBACMGDABEG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BBACMGDABEG(BBACMGDABEG FAGMGGJEEDO)
		: this()
	{
		LPMDNMHEPKK = FAGMGGJEEDO.LPMDNMHEPKK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BBACMGDABEG);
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
		num += LPMDNMHEPKK.CalculateSize(OCIMLOAAKOG);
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
		num ^= LPHKJPGBKDK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 12553u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BBACMGDABEG Clone()
	{
		return new BBACMGDABEG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BBACMGDABEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LPMDNMHEPKK.Add(FAGMGGJEEDO.LPMDNMHEPKK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
