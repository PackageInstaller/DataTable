using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KKJPMEKCHKH : IMessage<KKJPMEKCHKH>, IMessage, IEquatable<KKJPMEKCHKH>, IDeepCloneable<KKJPMEKCHKH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KKJPMEKCHKH> MMNJJHHIGGP = new MessageParser<KKJPMEKCHKH>(() => new KKJPMEKCHKH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JJNFHIKBOGD = 1;

	private static readonly FieldCodec<EPLKCCAFIED.PECCMABEDCK.ODKJADNLCMC> KBFDCNNABFE = FieldCodec.ForMessage(10u, EPLKCCAFIED.PECCMABEDCK.ODKJADNLCMC.IDHIIDONIOL);

	private readonly RepeatedField<EPLKCCAFIED.PECCMABEDCK.ODKJADNLCMC> PNJJJCCHFHO = new RepeatedField<EPLKCCAFIED.PECCMABEDCK.ODKJADNLCMC>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KKJPMEKCHKH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AsyncPvpReflection.Descriptor.MessageTypes.get_Item(16);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<EPLKCCAFIED.PECCMABEDCK.ODKJADNLCMC> ADPAFOGGBPM => PNJJJCCHFHO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PNJJJCCHFHO.WriteTo(ref PIDKCNDGKEF, KBFDCNNABFE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKJPMEKCHKH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PNJJJCCHFHO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KKJPMEKCHKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PNJJJCCHFHO.Equals(FAGMGGJEEDO.PNJJJCCHFHO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKJPMEKCHKH(KKJPMEKCHKH FAGMGGJEEDO)
		: this()
	{
		PNJJJCCHFHO = FAGMGGJEEDO.PNJJJCCHFHO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKJPMEKCHKH Clone()
	{
		return new KKJPMEKCHKH(this);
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
				PNJJJCCHFHO.AddEntriesFrom(ref NJLELAOLJLP, KBFDCNNABFE);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KKJPMEKCHKH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += PNJJJCCHFHO.CalculateSize(KBFDCNNABFE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 22967u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public void MergeFrom(KKJPMEKCHKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PNJJJCCHFHO.Add(FAGMGGJEEDO.PNJJJCCHFHO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
