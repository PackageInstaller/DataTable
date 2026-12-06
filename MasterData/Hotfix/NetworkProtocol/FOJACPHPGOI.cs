using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FOJACPHPGOI : IMessage<FOJACPHPGOI>, IMessage, IEquatable<FOJACPHPGOI>, IDeepCloneable<FOJACPHPGOI>, IBufferMessage
{
	private static readonly MessageParser<FOJACPHPGOI> MMNJJHHIGGP = new MessageParser<FOJACPHPGOI>(() => new FOJACPHPGOI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NPPDMCOEJIN = 1;

	private ulong ACEKKOPEAMO;

	public const int HCADNPFCBOA = 2;

	private static readonly MapField<uint, bool>.Codec DHIAFGLDONF = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<uint, bool> KJHDPMEKIEL = new MapField<uint, bool>();

	public const int PONOKGEPKOG = 3;

	private uint ANKENFMPIKA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FOJACPHPGOI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(39);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong NDCPOHDFIPB
	{
		get
		{
			return ACEKKOPEAMO;
		}
		set
		{
			ACEKKOPEAMO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> NHPBMHOLNIJ => KJHDPMEKIEL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KKKCENBMFKI
	{
		get
		{
			return ANKENFMPIKA;
		}
		set
		{
			ANKENFMPIKA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FOJACPHPGOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NDCPOHDFIPB != FAGMGGJEEDO.NDCPOHDFIPB)
		{
			return false;
		}
		if (!NHPBMHOLNIJ.Equals(FAGMGGJEEDO.NHPBMHOLNIJ))
		{
			return false;
		}
		if (KKKCENBMFKI != FAGMGGJEEDO.KKKCENBMFKI)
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FOJACPHPGOI(FOJACPHPGOI FAGMGGJEEDO)
		: this()
	{
		ACEKKOPEAMO = FAGMGGJEEDO.ACEKKOPEAMO;
		KJHDPMEKIEL = FAGMGGJEEDO.KJHDPMEKIEL.Clone();
		ANKENFMPIKA = FAGMGGJEEDO.ANKENFMPIKA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FOJACPHPGOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NDCPOHDFIPB != 0L)
			{
				NDCPOHDFIPB = FAGMGGJEEDO.NDCPOHDFIPB;
			}
			KJHDPMEKIEL.Add(FAGMGGJEEDO.KJHDPMEKIEL);
			if (FAGMGGJEEDO.KKKCENBMFKI != 0)
			{
				KKKCENBMFKI = FAGMGGJEEDO.KKKCENBMFKI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FOJACPHPGOI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NDCPOHDFIPB != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(NDCPOHDFIPB);
		}
		num += KJHDPMEKIEL.CalculateSize(DHIAFGLDONF);
		if (KKKCENBMFKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKKCENBMFKI);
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
		if (NDCPOHDFIPB != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(NDCPOHDFIPB);
		}
		KJHDPMEKIEL.WriteTo(ref PIDKCNDGKEF, DHIAFGLDONF);
		if (KKKCENBMFKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KKKCENBMFKI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FOJACPHPGOI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NDCPOHDFIPB != 0L)
		{
			num ^= NDCPOHDFIPB.GetHashCode();
		}
		num ^= NHPBMHOLNIJ.GetHashCode();
		if (KKKCENBMFKI != 0)
		{
			num ^= KKKCENBMFKI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FOJACPHPGOI Clone()
	{
		return new FOJACPHPGOI(this);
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
				NDCPOHDFIPB = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				KJHDPMEKIEL.AddEntriesFrom(ref NJLELAOLJLP, DHIAFGLDONF);
				break;
			case 24u:
				KKKCENBMFKI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
