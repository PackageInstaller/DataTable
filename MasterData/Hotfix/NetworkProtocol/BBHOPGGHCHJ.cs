using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BBHOPGGHCHJ : IMessage<BBHOPGGHCHJ>, IMessage, IEquatable<BBHOPGGHCHJ>, IDeepCloneable<BBHOPGGHCHJ>, IBufferMessage
{
	private static readonly MessageParser<BBHOPGGHCHJ> MMNJJHHIGGP = new MessageParser<BBHOPGGHCHJ>(() => new BBHOPGGHCHJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ELIMGHIGKFG = 1;

	private static readonly MapField<uint, KAKMHENGFKM>.Codec KHKIJKIJMPP = new MapField<uint, KAKMHENGFKM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KAKMHENGFKM.IDHIIDONIOL), 10u);

	private readonly MapField<uint, KAKMHENGFKM> OJHPFKGFAHF = new MapField<uint, KAKMHENGFKM>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BBHOPGGHCHJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MailReflection.Descriptor.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, KAKMHENGFKM> IGBKNBBLFLE => OJHPFKGFAHF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		OJHPFKGFAHF.WriteTo(ref PIDKCNDGKEF, KHKIJKIJMPP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += OJHPFKGFAHF.CalculateSize(KHKIJKIJMPP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BBHOPGGHCHJ Clone()
	{
		return new BBHOPGGHCHJ(this);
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
		num ^= IGBKNBBLFLE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BBHOPGGHCHJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			OJHPFKGFAHF.Add(FAGMGGJEEDO.OJHPFKGFAHF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BBHOPGGHCHJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BBHOPGGHCHJ(BBHOPGGHCHJ FAGMGGJEEDO)
		: this()
	{
		OJHPFKGFAHF = FAGMGGJEEDO.OJHPFKGFAHF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BBHOPGGHCHJ);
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
				OJHPFKGFAHF.AddEntriesFrom(ref NJLELAOLJLP, KHKIJKIJMPP);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BBHOPGGHCHJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IGBKNBBLFLE.Equals(FAGMGGJEEDO.IGBKNBBLFLE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
