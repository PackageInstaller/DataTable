using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FFEFCPKIPME : IMessage<FFEFCPKIPME>, IMessage, IEquatable<FFEFCPKIPME>, IDeepCloneable<FFEFCPKIPME>, IBufferMessage
{
	private static readonly MessageParser<FFEFCPKIPME> MMNJJHHIGGP = new MessageParser<FFEFCPKIPME>(() => new FFEFCPKIPME());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KPBJLPOALOH = 1;

	private uint JKPPCLGHOOP;

	public const int NNNLDEKHOBP = 2;

	private static readonly FieldCodec<ulong> GFFJGJBBFGG = FieldCodec.ForUInt64(18u);

	private readonly RepeatedField<ulong> KOJPNMPNNOA = new RepeatedField<ulong>();

	public const int BCMNEOIHLDG = 3;

	private uint MJFFPKPOJJJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FFEFCPKIPME> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(26);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CMPPNBJHLLP
	{
		get
		{
			return JKPPCLGHOOP;
		}
		set
		{
			JKPPCLGHOOP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ulong> DKDMEJBBMDG => KOJPNMPNNOA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FMKFMEAFALO
	{
		get
		{
			return MJFFPKPOJJJ;
		}
		set
		{
			MJFFPKPOJJJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CMPPNBJHLLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CMPPNBJHLLP);
		}
		KOJPNMPNNOA.WriteTo(ref PIDKCNDGKEF, GFFJGJBBFGG);
		if (FMKFMEAFALO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FMKFMEAFALO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FFEFCPKIPME(FFEFCPKIPME FAGMGGJEEDO)
		: this()
	{
		JKPPCLGHOOP = FAGMGGJEEDO.JKPPCLGHOOP;
		KOJPNMPNNOA = FAGMGGJEEDO.KOJPNMPNNOA.Clone();
		MJFFPKPOJJJ = FAGMGGJEEDO.MJFFPKPOJJJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FFEFCPKIPME FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CMPPNBJHLLP != FAGMGGJEEDO.CMPPNBJHLLP)
		{
			return false;
		}
		if (!KOJPNMPNNOA.Equals(FAGMGGJEEDO.KOJPNMPNNOA))
		{
			return false;
		}
		if (FMKFMEAFALO != FAGMGGJEEDO.FMKFMEAFALO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
			case 8u:
				CMPPNBJHLLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				KOJPNMPNNOA.AddEntriesFrom(ref NJLELAOLJLP, GFFJGJBBFGG);
				break;
			case 24u:
				FMKFMEAFALO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FFEFCPKIPME FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CMPPNBJHLLP != 0)
			{
				CMPPNBJHLLP = FAGMGGJEEDO.CMPPNBJHLLP;
			}
			KOJPNMPNNOA.Add(FAGMGGJEEDO.KOJPNMPNNOA);
			if (FAGMGGJEEDO.FMKFMEAFALO != 0)
			{
				FMKFMEAFALO = FAGMGGJEEDO.FMKFMEAFALO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFEFCPKIPME);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CMPPNBJHLLP != 0)
		{
			num ^= CMPPNBJHLLP.GetHashCode();
		}
		num ^= KOJPNMPNNOA.GetHashCode();
		if (FMKFMEAFALO != 0)
		{
			num ^= FMKFMEAFALO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CMPPNBJHLLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMPPNBJHLLP);
		}
		num += KOJPNMPNNOA.CalculateSize(GFFJGJBBFGG);
		if (FMKFMEAFALO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMKFMEAFALO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FFEFCPKIPME()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FFEFCPKIPME Clone()
	{
		return new FFEFCPKIPME(this);
	}
}
