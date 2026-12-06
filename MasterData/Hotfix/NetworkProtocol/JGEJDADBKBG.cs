using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JGEJDADBKBG : IMessage<JGEJDADBKBG>, IMessage, IEquatable<JGEJDADBKBG>, IDeepCloneable<JGEJDADBKBG>, IBufferMessage
{
	private static readonly MessageParser<JGEJDADBKBG> MMNJJHHIGGP = new MessageParser<JGEJDADBKBG>(() => new JGEJDADBKBG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KHIJEEHIBHF = 1;

	private static readonly MapField<string, GEBPEOOLBLN>.Codec NHAFLDHLMHN = new MapField<string, GEBPEOOLBLN>.Codec(FieldCodec.ForString(10u, ""), FieldCodec.ForMessage(18u, GEBPEOOLBLN.IDHIIDONIOL), 10u);

	private readonly MapField<string, GEBPEOOLBLN> PNCNFDCKECO = new MapField<string, GEBPEOOLBLN>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JGEJDADBKBG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<string, GEBPEOOLBLN> HLEAGADJPOB => PNCNFDCKECO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PNCNFDCKECO.WriteTo(ref PIDKCNDGKEF, NHAFLDHLMHN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGEJDADBKBG Clone()
	{
		return new JGEJDADBKBG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PNCNFDCKECO.CalculateSize(NHAFLDHLMHN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				PNCNFDCKECO.AddEntriesFrom(ref NJLELAOLJLP, NHAFLDHLMHN);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JGEJDADBKBG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGEJDADBKBG(JGEJDADBKBG FAGMGGJEEDO)
		: this()
	{
		PNCNFDCKECO = FAGMGGJEEDO.PNCNFDCKECO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JGEJDADBKBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PNCNFDCKECO.Add(FAGMGGJEEDO.PNCNFDCKECO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JGEJDADBKBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HLEAGADJPOB.Equals(FAGMGGJEEDO.HLEAGADJPOB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HLEAGADJPOB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGEJDADBKBG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
