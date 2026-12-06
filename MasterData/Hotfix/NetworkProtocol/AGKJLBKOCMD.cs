using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AGKJLBKOCMD : IMessage<AGKJLBKOCMD>, IMessage, IEquatable<AGKJLBKOCMD>, IDeepCloneable<AGKJLBKOCMD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AGKJLBKOCMD> MMNJJHHIGGP = new MessageParser<AGKJLBKOCMD>(() => new AGKJLBKOCMD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAJGCMCEKCJ = 1;

	private static readonly MapField<uint, LCMOEJCJLPJ>.Codec BIMIOEHDPLN = new MapField<uint, LCMOEJCJLPJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LCMOEJCJLPJ.IDHIIDONIOL), 10u);

	private readonly MapField<uint, LCMOEJCJLPJ> AAGOEOIKBHF = new MapField<uint, LCMOEJCJLPJ>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AGKJLBKOCMD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => CommandRoomReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, LCMOEJCJLPJ> OACLEKMCLAH => AAGOEOIKBHF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGKJLBKOCMD(AGKJLBKOCMD FAGMGGJEEDO)
		: this()
	{
		AAGOEOIKBHF = FAGMGGJEEDO.AAGOEOIKBHF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AAGOEOIKBHF.WriteTo(ref PIDKCNDGKEF, BIMIOEHDPLN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AGKJLBKOCMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AAGOEOIKBHF.Add(FAGMGGJEEDO.AAGOEOIKBHF);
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				AAGOEOIKBHF.AddEntriesFrom(ref NJLELAOLJLP, BIMIOEHDPLN);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OACLEKMCLAH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGKJLBKOCMD()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 10912u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AGKJLBKOCMD Clone()
	{
		return new AGKJLBKOCMD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AGKJLBKOCMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OACLEKMCLAH.Equals(FAGMGGJEEDO.OACLEKMCLAH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += AAGOEOIKBHF.CalculateSize(BIMIOEHDPLN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AGKJLBKOCMD);
	}
}
