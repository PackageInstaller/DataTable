using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LGMILHKLLEC : IMessage<LGMILHKLLEC>, IMessage, IEquatable<LGMILHKLLEC>, IDeepCloneable<LGMILHKLLEC>, IBufferMessage
{
	private static readonly MessageParser<LGMILHKLLEC> MMNJJHHIGGP = new MessageParser<LGMILHKLLEC>(() => new LGMILHKLLEC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JLAFGKIPNHP = 1;

	private long MBJOGHCHKED;

	public const int JEGADOOBOKO = 2;

	private static readonly MapField<long, EKGCDJIBGHF>.Codec JILNPHHEAGE = new MapField<long, EKGCDJIBGHF>.Codec(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForMessage(18u, EKGCDJIBGHF.IDHIIDONIOL), 18u);

	private readonly MapField<long, EKGCDJIBGHF> NIGDEKJCPHG = new MapField<long, EKGCDJIBGHF>();

	public const int KIOFDNGCKJC = 3;

	private uint PCIDMODDMFH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LGMILHKLLEC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GFLPPDNFHOG
	{
		get
		{
			return MBJOGHCHKED;
		}
		set
		{
			MBJOGHCHKED = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<long, EKGCDJIBGHF> LKOLGBFGPFJ => NIGDEKJCPHG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MDKGIOCKMEP
	{
		get
		{
			return PCIDMODDMFH;
		}
		set
		{
			PCIDMODDMFH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GFLPPDNFHOG != 0L)
		{
			num ^= GFLPPDNFHOG.GetHashCode();
		}
		num ^= LKOLGBFGPFJ.GetHashCode();
		if (MDKGIOCKMEP != 0)
		{
			num ^= MDKGIOCKMEP.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LGMILHKLLEC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GFLPPDNFHOG != 0L)
			{
				GFLPPDNFHOG = FAGMGGJEEDO.GFLPPDNFHOG;
			}
			NIGDEKJCPHG.Add(FAGMGGJEEDO.NIGDEKJCPHG);
			if (FAGMGGJEEDO.MDKGIOCKMEP != 0)
			{
				MDKGIOCKMEP = FAGMGGJEEDO.MDKGIOCKMEP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LGMILHKLLEC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LGMILHKLLEC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GFLPPDNFHOG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GFLPPDNFHOG);
		}
		num += NIGDEKJCPHG.CalculateSize(JILNPHHEAGE);
		if (MDKGIOCKMEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MDKGIOCKMEP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GFLPPDNFHOG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GFLPPDNFHOG);
		}
		NIGDEKJCPHG.WriteTo(ref PIDKCNDGKEF, JILNPHHEAGE);
		if (MDKGIOCKMEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MDKGIOCKMEP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LGMILHKLLEC(LGMILHKLLEC FAGMGGJEEDO)
		: this()
	{
		MBJOGHCHKED = FAGMGGJEEDO.MBJOGHCHKED;
		NIGDEKJCPHG = FAGMGGJEEDO.NIGDEKJCPHG.Clone();
		PCIDMODDMFH = FAGMGGJEEDO.PCIDMODDMFH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LGMILHKLLEC Clone()
	{
		return new LGMILHKLLEC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LGMILHKLLEC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GFLPPDNFHOG != FAGMGGJEEDO.GFLPPDNFHOG)
		{
			return false;
		}
		if (!LKOLGBFGPFJ.Equals(FAGMGGJEEDO.LKOLGBFGPFJ))
		{
			return false;
		}
		if (MDKGIOCKMEP != FAGMGGJEEDO.MDKGIOCKMEP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
			case 8u:
				GFLPPDNFHOG = NJLELAOLJLP.ReadInt64();
				break;
			case 18u:
				NIGDEKJCPHG.AddEntriesFrom(ref NJLELAOLJLP, JILNPHHEAGE);
				break;
			case 24u:
				MDKGIOCKMEP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
