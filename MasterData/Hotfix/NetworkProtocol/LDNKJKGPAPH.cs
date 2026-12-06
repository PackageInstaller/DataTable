using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LDNKJKGPAPH : IMessage<LDNKJKGPAPH>, IMessage, IEquatable<LDNKJKGPAPH>, IDeepCloneable<LDNKJKGPAPH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LDNKJKGPAPH> MMNJJHHIGGP = new MessageParser<LDNKJKGPAPH>(() => new LDNKJKGPAPH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AHKNDIPPLFA = 1;

	private static readonly FieldCodec<KNPAOLFBAAF> CJFMDJKPLKO = FieldCodec.ForMessage(10u, KNPAOLFBAAF.IDHIIDONIOL);

	private readonly RepeatedField<KNPAOLFBAAF> OKDEENAOLBP = new RepeatedField<KNPAOLFBAAF>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LDNKJKGPAPH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KNPAOLFBAAF> NJHLBGIDIPP => OKDEENAOLBP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LDNKJKGPAPH FAGMGGJEEDO)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LDNKJKGPAPH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LDNKJKGPAPH Clone()
	{
		return new LDNKJKGPAPH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		OKDEENAOLBP.WriteTo(ref PIDKCNDGKEF, CJFMDJKPLKO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LDNKJKGPAPH()
	{
	}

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
		return 11531u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LDNKJKGPAPH(LDNKJKGPAPH FAGMGGJEEDO)
		: this()
	{
		OKDEENAOLBP = FAGMGGJEEDO.OKDEENAOLBP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LDNKJKGPAPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			OKDEENAOLBP.Add(FAGMGGJEEDO.OKDEENAOLBP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
