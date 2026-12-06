using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CIGDMMBMJKG : IMessage<CIGDMMBMJKG>, IMessage, IEquatable<CIGDMMBMJKG>, IDeepCloneable<CIGDMMBMJKG>, IBufferMessage
{
	private static readonly MessageParser<CIGDMMBMJKG> MMNJJHHIGGP = new MessageParser<CIGDMMBMJKG>(() => new CIGDMMBMJKG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LODFLNPEBML = 1;

	private static readonly MapField<uint, uint>.Codec DOKLEMGCGEK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> MAMBIDMCCHH = new MapField<uint, uint>();

	public const int ABGHJGEAMBK = 2;

	private static readonly FieldCodec<NIMFFLHOIJE> JJHAGLLMGFF = FieldCodec.ForMessage(18u, NIMFFLHOIJE.IDHIIDONIOL);

	private readonly RepeatedField<NIMFFLHOIJE> FPEDEOCBAPN = new RepeatedField<NIMFFLHOIJE>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CIGDMMBMJKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> PGHPFLCPKCM => MAMBIDMCCHH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NIMFFLHOIJE> MIOFCFIHHKF => FPEDEOCBAPN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MAMBIDMCCHH.CalculateSize(DOKLEMGCGEK);
		num += FPEDEOCBAPN.CalculateSize(JJHAGLLMGFF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CIGDMMBMJKG Clone()
	{
		return new CIGDMMBMJKG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PGHPFLCPKCM.GetHashCode();
		num ^= FPEDEOCBAPN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CIGDMMBMJKG(CIGDMMBMJKG FAGMGGJEEDO)
		: this()
	{
		MAMBIDMCCHH = FAGMGGJEEDO.MAMBIDMCCHH.Clone();
		FPEDEOCBAPN = FAGMGGJEEDO.FPEDEOCBAPN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CIGDMMBMJKG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				MAMBIDMCCHH.AddEntriesFrom(ref NJLELAOLJLP, DOKLEMGCGEK);
				break;
			case 18u:
				FPEDEOCBAPN.AddEntriesFrom(ref NJLELAOLJLP, JJHAGLLMGFF);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CIGDMMBMJKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MAMBIDMCCHH.Add(FAGMGGJEEDO.MAMBIDMCCHH);
			FPEDEOCBAPN.Add(FAGMGGJEEDO.FPEDEOCBAPN);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CIGDMMBMJKG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MAMBIDMCCHH.WriteTo(ref PIDKCNDGKEF, DOKLEMGCGEK);
		FPEDEOCBAPN.WriteTo(ref PIDKCNDGKEF, JJHAGLLMGFF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CIGDMMBMJKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PGHPFLCPKCM.Equals(FAGMGGJEEDO.PGHPFLCPKCM))
		{
			return false;
		}
		if (!FPEDEOCBAPN.Equals(FAGMGGJEEDO.FPEDEOCBAPN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
