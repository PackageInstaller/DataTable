using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FEJAFALBCFB : IMessage<FEJAFALBCFB>, IMessage, IEquatable<FEJAFALBCFB>, IDeepCloneable<FEJAFALBCFB>, IBufferMessage
{
	private static readonly MessageParser<FEJAFALBCFB> MMNJJHHIGGP = new MessageParser<FEJAFALBCFB>(() => new FEJAFALBCFB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MPEMJMLDCMC = 1;

	private static readonly FieldCodec<GGDOJHAJOOC> JFFENANLLHA = FieldCodec.ForMessage(10u, GGDOJHAJOOC.IDHIIDONIOL);

	private readonly RepeatedField<GGDOJHAJOOC> PMCKPLIDMKN = new RepeatedField<GGDOJHAJOOC>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FEJAFALBCFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GLNBLEOKKKC.AJBGJDMNCDO.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GGDOJHAJOOC> BPAMDEBIHLO => PMCKPLIDMKN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PMCKPLIDMKN.CalculateSize(JFFENANLLHA);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PMCKPLIDMKN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FEJAFALBCFB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FEJAFALBCFB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				PMCKPLIDMKN.AddEntriesFrom(ref NJLELAOLJLP, JFFENANLLHA);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FEJAFALBCFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PMCKPLIDMKN.Equals(FAGMGGJEEDO.PMCKPLIDMKN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PMCKPLIDMKN.WriteTo(ref PIDKCNDGKEF, JFFENANLLHA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FEJAFALBCFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PMCKPLIDMKN.Add(FAGMGGJEEDO.PMCKPLIDMKN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FEJAFALBCFB Clone()
	{
		return new FEJAFALBCFB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FEJAFALBCFB(FEJAFALBCFB FAGMGGJEEDO)
		: this()
	{
		PMCKPLIDMKN = FAGMGGJEEDO.PMCKPLIDMKN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
