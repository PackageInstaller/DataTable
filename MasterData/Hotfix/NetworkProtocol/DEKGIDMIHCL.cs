using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DEKGIDMIHCL : IMessage<DEKGIDMIHCL>, IMessage, IEquatable<DEKGIDMIHCL>, IDeepCloneable<DEKGIDMIHCL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DEKGIDMIHCL> MMNJJHHIGGP = new MessageParser<DEKGIDMIHCL>(() => new DEKGIDMIHCL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JLAFGKIPNHP = 1;

	private long MBJOGHCHKED;

	public const int JEGADOOBOKO = 2;

	private static readonly MapField<long, EKGCDJIBGHF>.Codec JILNPHHEAGE = new MapField<long, EKGCDJIBGHF>.Codec(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForMessage(18u, EKGCDJIBGHF.IDHIIDONIOL), 18u);

	private readonly MapField<long, EKGCDJIBGHF> NIGDEKJCPHG = new MapField<long, EKGCDJIBGHF>();

	public const int KIOFDNGCKJC = 3;

	private uint PCIDMODDMFH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DEKGIDMIHCL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DEKGIDMIHCL FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	public uint KGGCAEPMFHB()
	{
		return 11501u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DEKGIDMIHCL Clone()
	{
		return new DEKGIDMIHCL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DEKGIDMIHCL(DEKGIDMIHCL FAGMGGJEEDO)
		: this()
	{
		MBJOGHCHKED = FAGMGGJEEDO.MBJOGHCHKED;
		NIGDEKJCPHG = FAGMGGJEEDO.NIGDEKJCPHG.Clone();
		PCIDMODDMFH = FAGMGGJEEDO.PCIDMODDMFH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DEKGIDMIHCL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DEKGIDMIHCL);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DEKGIDMIHCL FAGMGGJEEDO)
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
}
