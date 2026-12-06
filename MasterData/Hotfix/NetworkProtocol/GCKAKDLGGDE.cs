using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class GCKAKDLGGDE : IMessage<GCKAKDLGGDE>, IMessage, IEquatable<GCKAKDLGGDE>, IDeepCloneable<GCKAKDLGGDE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GCKAKDLGGDE> MMNJJHHIGGP = new MessageParser<GCKAKDLGGDE>(() => new GCKAKDLGGDE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EAEMOKMCNJM = 2;

	private static readonly FieldCodec<HCNCGEJCLEK> GGJNPFEGLMD = FieldCodec.ForMessage(18u, HCNCGEJCLEK.IDHIIDONIOL);

	private readonly RepeatedField<HCNCGEJCLEK> LBDFDLMDAPD = new RepeatedField<HCNCGEJCLEK>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GCKAKDLGGDE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(29);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HCNCGEJCLEK> AHHBLLFMIKG => LBDFDLMDAPD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GCKAKDLGGDE Clone()
	{
		return new GCKAKDLGGDE(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12421u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GCKAKDLGGDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LBDFDLMDAPD.Add(FAGMGGJEEDO.LBDFDLMDAPD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += LBDFDLMDAPD.CalculateSize(GGJNPFEGLMD);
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
			if (num != 18)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				LBDFDLMDAPD.AddEntriesFrom(ref NJLELAOLJLP, GGJNPFEGLMD);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GCKAKDLGGDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LBDFDLMDAPD.Equals(FAGMGGJEEDO.LBDFDLMDAPD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LBDFDLMDAPD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GCKAKDLGGDE(GCKAKDLGGDE FAGMGGJEEDO)
		: this()
	{
		LBDFDLMDAPD = FAGMGGJEEDO.LBDFDLMDAPD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GCKAKDLGGDE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCKAKDLGGDE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LBDFDLMDAPD.WriteTo(ref PIDKCNDGKEF, GGJNPFEGLMD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
