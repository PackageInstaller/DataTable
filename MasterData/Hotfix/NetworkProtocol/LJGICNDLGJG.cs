using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LJGICNDLGJG : IMessage<LJGICNDLGJG>, IMessage, IEquatable<LJGICNDLGJG>, IDeepCloneable<LJGICNDLGJG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LJGICNDLGJG> MMNJJHHIGGP = new MessageParser<LJGICNDLGJG>(() => new LJGICNDLGJG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AHKNDIPPLFA = 1;

	private static readonly FieldCodec<KNPAOLFBAAF> CJFMDJKPLKO = FieldCodec.ForMessage(10u, KNPAOLFBAAF.IDHIIDONIOL);

	private readonly RepeatedField<KNPAOLFBAAF> OKDEENAOLBP = new RepeatedField<KNPAOLFBAAF>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LJGICNDLGJG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(28);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<KNPAOLFBAAF> NJHLBGIDIPP => OKDEENAOLBP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += OKDEENAOLBP.CalculateSize(CJFMDJKPLKO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 11530u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		OKDEENAOLBP.WriteTo(ref PIDKCNDGKEF, CJFMDJKPLKO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LJGICNDLGJG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LJGICNDLGJG(LJGICNDLGJG FAGMGGJEEDO)
		: this()
	{
		OKDEENAOLBP = FAGMGGJEEDO.OKDEENAOLBP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJGICNDLGJG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OKDEENAOLBP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJGICNDLGJG Clone()
	{
		return new LJGICNDLGJG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LJGICNDLGJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OKDEENAOLBP.Equals(FAGMGGJEEDO.OKDEENAOLBP))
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LJGICNDLGJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			OKDEENAOLBP.Add(FAGMGGJEEDO.OKDEENAOLBP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				OKDEENAOLBP.AddEntriesFrom(ref NJLELAOLJLP, CJFMDJKPLKO);
			}
		}
	}
}
