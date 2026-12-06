using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KPFLDDNKGMF : IMessage<KPFLDDNKGMF>, IMessage, IEquatable<KPFLDDNKGMF>, IDeepCloneable<KPFLDDNKGMF>, IBufferMessage
{
	private static readonly MessageParser<KPFLDDNKGMF> MMNJJHHIGGP = new MessageParser<KPFLDDNKGMF>(() => new KPFLDDNKGMF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JEOLHCBJKEK = 1;

	private static readonly FieldCodec<DBHBEODLNHM> ABIMNBNHMJD = FieldCodec.ForMessage(10u, DBHBEODLNHM.IDHIIDONIOL);

	private readonly RepeatedField<DBHBEODLNHM> IIDPMHDJDCO = new RepeatedField<DBHBEODLNHM>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KPFLDDNKGMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(29);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<DBHBEODLNHM> GJOCDJLDMNJ => IIDPMHDJDCO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KPFLDDNKGMF(KPFLDDNKGMF FAGMGGJEEDO)
		: this()
	{
		IIDPMHDJDCO = FAGMGGJEEDO.IIDPMHDJDCO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KPFLDDNKGMF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IIDPMHDJDCO.WriteTo(ref PIDKCNDGKEF, ABIMNBNHMJD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KPFLDDNKGMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IIDPMHDJDCO.Add(FAGMGGJEEDO.IIDPMHDJDCO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KPFLDDNKGMF()
	{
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
				IIDPMHDJDCO.AddEntriesFrom(ref NJLELAOLJLP, ABIMNBNHMJD);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += IIDPMHDJDCO.CalculateSize(ABIMNBNHMJD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KPFLDDNKGMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IIDPMHDJDCO.Equals(FAGMGGJEEDO.IIDPMHDJDCO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KPFLDDNKGMF Clone()
	{
		return new KPFLDDNKGMF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IIDPMHDJDCO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
