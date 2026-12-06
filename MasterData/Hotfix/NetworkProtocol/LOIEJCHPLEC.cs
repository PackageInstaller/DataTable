using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LOIEJCHPLEC : IMessage<LOIEJCHPLEC>, IMessage, IEquatable<LOIEJCHPLEC>, IDeepCloneable<LOIEJCHPLEC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LOIEJCHPLEC> MMNJJHHIGGP = new MessageParser<LOIEJCHPLEC>(() => new LOIEJCHPLEC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FOKGOEDIPEL = 9;

	private static readonly MapField<uint, JJNLKHHCPKL>.Codec IGJNNBEPIPP = new MapField<uint, JJNLKHHCPKL>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JJNLKHHCPKL.IDHIIDONIOL), 74u);

	private readonly MapField<uint, JJNLKHHCPKL> JAJMAADJCNM = new MapField<uint, JJNLKHHCPKL>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LOIEJCHPLEC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, JJNLKHHCPKL> OMKDHIICPAA => JAJMAADJCNM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LOIEJCHPLEC(LOIEJCHPLEC FAGMGGJEEDO)
		: this()
	{
		JAJMAADJCNM = FAGMGGJEEDO.JAJMAADJCNM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 11896u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			if (num != 74)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				JAJMAADJCNM.AddEntriesFrom(ref NJLELAOLJLP, IGJNNBEPIPP);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += JAJMAADJCNM.CalculateSize(IGJNNBEPIPP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LOIEJCHPLEC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LOIEJCHPLEC Clone()
	{
		return new LOIEJCHPLEC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JAJMAADJCNM.WriteTo(ref PIDKCNDGKEF, IGJNNBEPIPP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LOIEJCHPLEC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JAJMAADJCNM.Add(FAGMGGJEEDO.JAJMAADJCNM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LOIEJCHPLEC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OMKDHIICPAA.Equals(FAGMGGJEEDO.OMKDHIICPAA))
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
		num ^= OMKDHIICPAA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LOIEJCHPLEC()
	{
	}
}
