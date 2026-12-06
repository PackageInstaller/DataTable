using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FBAMBFDDILG : IMessage<FBAMBFDDILG>, IMessage, IEquatable<FBAMBFDDILG>, IDeepCloneable<FBAMBFDDILG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FBAMBFDDILG> MMNJJHHIGGP = new MessageParser<FBAMBFDDILG>(() => new FBAMBFDDILG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BGDJNHAIAIF = 1;

	private static readonly FieldCodec<DPBKGPPDIGP> LKLHKNEFIIJ = FieldCodec.ForMessage(10u, DPBKGPPDIGP.IDHIIDONIOL);

	private readonly RepeatedField<DPBKGPPDIGP> JDFNJLNCPPH = new RepeatedField<DPBKGPPDIGP>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FBAMBFDDILG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ChatRoomReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DPBKGPPDIGP> MAIGBCOPHLC => JDFNJLNCPPH;

	public uint KGGCAEPMFHB()
	{
		return 11709u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FBAMBFDDILG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JDFNJLNCPPH.Add(FAGMGGJEEDO.JDFNJLNCPPH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBAMBFDDILG(FBAMBFDDILG FAGMGGJEEDO)
		: this()
	{
		JDFNJLNCPPH = FAGMGGJEEDO.JDFNJLNCPPH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FBAMBFDDILG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JDFNJLNCPPH.Equals(FAGMGGJEEDO.JDFNJLNCPPH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JDFNJLNCPPH.WriteTo(ref PIDKCNDGKEF, LKLHKNEFIIJ);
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				JDFNJLNCPPH.AddEntriesFrom(ref NJLELAOLJLP, LKLHKNEFIIJ);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBAMBFDDILG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JDFNJLNCPPH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBAMBFDDILG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBAMBFDDILG Clone()
	{
		return new FBAMBFDDILG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += JDFNJLNCPPH.CalculateSize(LKLHKNEFIIJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
