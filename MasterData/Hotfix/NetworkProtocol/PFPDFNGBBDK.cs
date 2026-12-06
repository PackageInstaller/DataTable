using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PFPDFNGBBDK : IMessage<PFPDFNGBBDK>, IMessage, IEquatable<PFPDFNGBBDK>, IDeepCloneable<PFPDFNGBBDK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PFPDFNGBBDK> MMNJJHHIGGP = new MessageParser<PFPDFNGBBDK>(() => new PFPDFNGBBDK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PMCJCDGEONL = 1;

	private static readonly FieldCodec<uint> CPLALKHAAHB = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> KMPIAKPNIMF = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PFPDFNGBBDK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(24);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> MHGAHHKJAFJ => KMPIAKPNIMF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFPDFNGBBDK(PFPDFNGBBDK FAGMGGJEEDO)
		: this()
	{
		KMPIAKPNIMF = FAGMGGJEEDO.KMPIAKPNIMF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12499u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PFPDFNGBBDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!KMPIAKPNIMF.Equals(FAGMGGJEEDO.KMPIAKPNIMF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				KMPIAKPNIMF.AddEntriesFrom(ref NJLELAOLJLP, CPLALKHAAHB);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PFPDFNGBBDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KMPIAKPNIMF.Add(FAGMGGJEEDO.KMPIAKPNIMF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += KMPIAKPNIMF.CalculateSize(CPLALKHAAHB);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFPDFNGBBDK Clone()
	{
		return new PFPDFNGBBDK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PFPDFNGBBDK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFPDFNGBBDK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KMPIAKPNIMF.GetHashCode();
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
		KMPIAKPNIMF.WriteTo(ref PIDKCNDGKEF, CPLALKHAAHB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
