using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MGIBPEGLOLE : IMessage<MGIBPEGLOLE>, IMessage, IEquatable<MGIBPEGLOLE>, IDeepCloneable<MGIBPEGLOLE>, IBufferMessage
{
	private static readonly MessageParser<MGIBPEGLOLE> MMNJJHHIGGP = new MessageParser<MGIBPEGLOLE>(() => new MGIBPEGLOLE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GCDPNIAGFDI = 1;

	private OBCJKIDFLND OFPHJABODPE;

	public const int AGNPGPHKLIE = 3;

	private static readonly MapField<uint, int>.Codec PEACOKGJPPJ = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 26u);

	private readonly MapField<uint, int> IMBJECEMFPI = new MapField<uint, int>();

	public const int KKAEOEFCMOL = 4;

	private ulong IDCDEGHMDLI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MGIBPEGLOLE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StorageReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OBCJKIDFLND BCOCAKLHABK
	{
		get
		{
			return OFPHJABODPE;
		}
		set
		{
			OFPHJABODPE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, int> OLDCFFCHHMK => IMBJECEMFPI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong FAGFJPFNENI
	{
		get
		{
			return IDCDEGHMDLI;
		}
		set
		{
			IDCDEGHMDLI = value;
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
	public MGIBPEGLOLE Clone()
	{
		return new MGIBPEGLOLE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MGIBPEGLOLE(MGIBPEGLOLE FAGMGGJEEDO)
		: this()
	{
		OFPHJABODPE = ((FAGMGGJEEDO.OFPHJABODPE != null) ? FAGMGGJEEDO.OFPHJABODPE.Clone() : null);
		IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
		IDCDEGHMDLI = FAGMGGJEEDO.IDCDEGHMDLI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MGIBPEGLOLE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OFPHJABODPE != null)
		{
			if (OFPHJABODPE == null)
			{
				BCOCAKLHABK = new OBCJKIDFLND();
			}
			BCOCAKLHABK.MergeFrom(FAGMGGJEEDO.BCOCAKLHABK);
		}
		IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
		if (FAGMGGJEEDO.FAGFJPFNENI != 0L)
		{
			FAGFJPFNENI = FAGMGGJEEDO.FAGFJPFNENI;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OFPHJABODPE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BCOCAKLHABK);
		}
		num += IMBJECEMFPI.CalculateSize(PEACOKGJPPJ);
		if (FAGFJPFNENI != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(FAGFJPFNENI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MGIBPEGLOLE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(BCOCAKLHABK, FAGMGGJEEDO.BCOCAKLHABK))
		{
			return false;
		}
		if (!OLDCFFCHHMK.Equals(FAGMGGJEEDO.OLDCFFCHHMK))
		{
			return false;
		}
		if (FAGFJPFNENI != FAGMGGJEEDO.FAGFJPFNENI)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MGIBPEGLOLE()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				if (OFPHJABODPE == null)
				{
					BCOCAKLHABK = new OBCJKIDFLND();
				}
				NJLELAOLJLP.ReadMessage(BCOCAKLHABK);
				break;
			case 26u:
				IMBJECEMFPI.AddEntriesFrom(ref NJLELAOLJLP, PEACOKGJPPJ);
				break;
			case 32u:
				FAGFJPFNENI = NJLELAOLJLP.ReadUInt64();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MGIBPEGLOLE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OFPHJABODPE != null)
		{
			num ^= BCOCAKLHABK.GetHashCode();
		}
		num ^= OLDCFFCHHMK.GetHashCode();
		if (FAGFJPFNENI != 0L)
		{
			num ^= FAGFJPFNENI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OFPHJABODPE != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(BCOCAKLHABK);
		}
		IMBJECEMFPI.WriteTo(ref PIDKCNDGKEF, PEACOKGJPPJ);
		if (FAGFJPFNENI != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(FAGFJPFNENI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
