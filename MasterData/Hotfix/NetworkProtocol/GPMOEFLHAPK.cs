using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GPMOEFLHAPK : IMessage<GPMOEFLHAPK>, IMessage, IEquatable<GPMOEFLHAPK>, IDeepCloneable<GPMOEFLHAPK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GPMOEFLHAPK> MMNJJHHIGGP = new MessageParser<GPMOEFLHAPK>(() => new GPMOEFLHAPK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EFFAEGKJKHA = 2;

	private static readonly MapField<uint, int>.Codec JONCJFONNNN = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 18u);

	private readonly MapField<uint, int> DAKPAFGIJNL = new MapField<uint, int>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GPMOEFLHAPK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StorageReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, int> AKPCEBHNNKF => DAKPAFGIJNL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GPMOEFLHAPK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += DAKPAFGIJNL.CalculateSize(JONCJFONNNN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 18)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				DAKPAFGIJNL.AddEntriesFrom(ref NJLELAOLJLP, JONCJFONNNN);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GPMOEFLHAPK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AKPCEBHNNKF.Equals(FAGMGGJEEDO.AKPCEBHNNKF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 11202u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GPMOEFLHAPK(GPMOEFLHAPK FAGMGGJEEDO)
		: this()
	{
		DAKPAFGIJNL = FAGMGGJEEDO.DAKPAFGIJNL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GPMOEFLHAPK Clone()
	{
		return new GPMOEFLHAPK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GPMOEFLHAPK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AKPCEBHNNKF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		DAKPAFGIJNL.WriteTo(ref PIDKCNDGKEF, JONCJFONNNN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GPMOEFLHAPK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			DAKPAFGIJNL.Add(FAGMGGJEEDO.DAKPAFGIJNL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
