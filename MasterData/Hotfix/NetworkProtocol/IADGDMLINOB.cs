using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IADGDMLINOB : IMessage<IADGDMLINOB>, IMessage, IEquatable<IADGDMLINOB>, IDeepCloneable<IADGDMLINOB>, IBufferMessage
{
	private static readonly MessageParser<IADGDMLINOB> MMNJJHHIGGP = new MessageParser<IADGDMLINOB>(() => new IADGDMLINOB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAJGCMCEKCJ = 1;

	private static readonly FieldCodec<EDJHDCPGGKB> OEJMHEECNAA = FieldCodec.ForMessage(10u, EDJHDCPGGKB.IDHIIDONIOL);

	private readonly RepeatedField<EDJHDCPGGKB> AAGOEOIKBHF = new RepeatedField<EDJHDCPGGKB>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IADGDMLINOB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RefreshCtrlReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<EDJHDCPGGKB> OACLEKMCLAH => AAGOEOIKBHF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AAGOEOIKBHF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				AAGOEOIKBHF.AddEntriesFrom(ref NJLELAOLJLP, OEJMHEECNAA);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IADGDMLINOB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IADGDMLINOB Clone()
	{
		return new IADGDMLINOB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IADGDMLINOB(IADGDMLINOB FAGMGGJEEDO)
		: this()
	{
		AAGOEOIKBHF = FAGMGGJEEDO.AAGOEOIKBHF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IADGDMLINOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AAGOEOIKBHF.Add(FAGMGGJEEDO.AAGOEOIKBHF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
	public int CalculateSize()
	{
		int num = 0;
		num += AAGOEOIKBHF.CalculateSize(OEJMHEECNAA);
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
		AAGOEOIKBHF.WriteTo(ref PIDKCNDGKEF, OEJMHEECNAA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IADGDMLINOB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IADGDMLINOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AAGOEOIKBHF.Equals(FAGMGGJEEDO.AAGOEOIKBHF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
