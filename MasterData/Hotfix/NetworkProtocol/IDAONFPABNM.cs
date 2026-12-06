using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IDAONFPABNM : IMessage<IDAONFPABNM>, IMessage, IEquatable<IDAONFPABNM>, IDeepCloneable<IDAONFPABNM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IDAONFPABNM> MMNJJHHIGGP = new MessageParser<IDAONFPABNM>(() => new IDAONFPABNM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LOLLOGLHPOK = 1;

	private static readonly MapField<uint, BPIHNALDMLA>.Codec OAMKAPDBPBB = new MapField<uint, BPIHNALDMLA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, BPIHNALDMLA.IDHIIDONIOL), 10u);

	private readonly MapField<uint, BPIHNALDMLA> POEAKMFBIOD = new MapField<uint, BPIHNALDMLA>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IDAONFPABNM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(100);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, BPIHNALDMLA> OJNPFOJLCJL => POEAKMFBIOD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IDAONFPABNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			POEAKMFBIOD.Add(FAGMGGJEEDO.POEAKMFBIOD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IDAONFPABNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OJNPFOJLCJL.Equals(FAGMGGJEEDO.OJNPFOJLCJL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OJNPFOJLCJL.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IDAONFPABNM(IDAONFPABNM FAGMGGJEEDO)
		: this()
	{
		POEAKMFBIOD = FAGMGGJEEDO.POEAKMFBIOD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IDAONFPABNM Clone()
	{
		return new IDAONFPABNM(this);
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
				POEAKMFBIOD.AddEntriesFrom(ref NJLELAOLJLP, OAMKAPDBPBB);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDAONFPABNM()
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
	public int CalculateSize()
	{
		int num = 0;
		num += POEAKMFBIOD.CalculateSize(OAMKAPDBPBB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		POEAKMFBIOD.WriteTo(ref PIDKCNDGKEF, OAMKAPDBPBB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 10842u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDAONFPABNM);
	}
}
