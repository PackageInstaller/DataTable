using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GLAALLKNIED : IMessage<GLAALLKNIED>, IMessage, IEquatable<GLAALLKNIED>, IDeepCloneable<GLAALLKNIED>, IBufferMessage
{
	private static readonly MessageParser<GLAALLKNIED> MMNJJHHIGGP = new MessageParser<GLAALLKNIED>(() => new GLAALLKNIED());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NHODKBLNIAB = 1;

	private static readonly MapField<ulong, ulong>.Codec OCGNPPNKOHN = new MapField<ulong, ulong>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt64(16u, 0uL), 10u);

	private readonly MapField<ulong, ulong> BKIOPCGACNA = new MapField<ulong, ulong>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GLAALLKNIED> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommonStatReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, ulong> CFAGEAGKLIM => BKIOPCGACNA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GLAALLKNIED()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GLAALLKNIED);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GLAALLKNIED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BKIOPCGACNA.Add(FAGMGGJEEDO.BKIOPCGACNA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += BKIOPCGACNA.CalculateSize(OCGNPPNKOHN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BKIOPCGACNA.WriteTo(ref PIDKCNDGKEF, OCGNPPNKOHN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				BKIOPCGACNA.AddEntriesFrom(ref NJLELAOLJLP, OCGNPPNKOHN);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GLAALLKNIED Clone()
	{
		return new GLAALLKNIED(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CFAGEAGKLIM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GLAALLKNIED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CFAGEAGKLIM.Equals(FAGMGGJEEDO.CFAGEAGKLIM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GLAALLKNIED(GLAALLKNIED FAGMGGJEEDO)
		: this()
	{
		BKIOPCGACNA = FAGMGGJEEDO.BKIOPCGACNA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
