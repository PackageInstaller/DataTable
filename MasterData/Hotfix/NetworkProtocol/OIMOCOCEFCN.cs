using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OIMOCOCEFCN : IMessage<OIMOCOCEFCN>, IMessage, IEquatable<OIMOCOCEFCN>, IDeepCloneable<OIMOCOCEFCN>, IBufferMessage
{
	private static readonly MessageParser<OIMOCOCEFCN> MMNJJHHIGGP = new MessageParser<OIMOCOCEFCN>(() => new OIMOCOCEFCN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MONDHPCNJKI = 1;

	private static readonly MapField<ulong, CAEGLBFAMDG>.Codec DELJOCMHHPO = new MapField<ulong, CAEGLBFAMDG>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, CAEGLBFAMDG.IDHIIDONIOL), 10u);

	private readonly MapField<ulong, CAEGLBFAMDG> CEKLNLFLDNM = new MapField<ulong, CAEGLBFAMDG>();

	public const int CKCKJGBPDNJ = 2;

	private static readonly MapField<ulong, int>.Codec NOBBCBFCBBP = new MapField<ulong, int>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForInt32(16u, 0), 18u);

	private readonly MapField<ulong, int> NIFGGBAIHNC = new MapField<ulong, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OIMOCOCEFCN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ManagerReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, CAEGLBFAMDG> ELNACDAMPEL => CEKLNLFLDNM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, int> MLDMFBCHADE => NIFGGBAIHNC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OIMOCOCEFCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CEKLNLFLDNM.Add(FAGMGGJEEDO.CEKLNLFLDNM);
			NIFGGBAIHNC.Add(FAGMGGJEEDO.NIFGGBAIHNC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OIMOCOCEFCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!ELNACDAMPEL.Equals(FAGMGGJEEDO.ELNACDAMPEL))
		{
			return false;
		}
		if (!MLDMFBCHADE.Equals(FAGMGGJEEDO.MLDMFBCHADE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIMOCOCEFCN(OIMOCOCEFCN FAGMGGJEEDO)
		: this()
	{
		CEKLNLFLDNM = FAGMGGJEEDO.CEKLNLFLDNM.Clone();
		NIFGGBAIHNC = FAGMGGJEEDO.NIFGGBAIHNC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIMOCOCEFCN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CEKLNLFLDNM.WriteTo(ref PIDKCNDGKEF, DELJOCMHHPO);
		NIFGGBAIHNC.WriteTo(ref PIDKCNDGKEF, NOBBCBFCBBP);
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
		num ^= ELNACDAMPEL.GetHashCode();
		num ^= MLDMFBCHADE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CEKLNLFLDNM.CalculateSize(DELJOCMHHPO);
		num += NIFGGBAIHNC.CalculateSize(NOBBCBFCBBP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 10u:
				CEKLNLFLDNM.AddEntriesFrom(ref NJLELAOLJLP, DELJOCMHHPO);
				break;
			case 18u:
				NIFGGBAIHNC.AddEntriesFrom(ref NJLELAOLJLP, NOBBCBFCBBP);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OIMOCOCEFCN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIMOCOCEFCN Clone()
	{
		return new OIMOCOCEFCN(this);
	}
}
