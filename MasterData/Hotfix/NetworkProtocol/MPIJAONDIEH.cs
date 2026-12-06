using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MPIJAONDIEH : IMessage<MPIJAONDIEH>, IMessage, IEquatable<MPIJAONDIEH>, IDeepCloneable<MPIJAONDIEH>, IBufferMessage
{
	private static readonly MessageParser<MPIJAONDIEH> MMNJJHHIGGP = new MessageParser<MPIJAONDIEH>(() => new MPIJAONDIEH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MHHEGCDDPHC = 1;

	private uint IBCAACDAEEE;

	public const int AGNPGPHKLIE = 2;

	private static readonly MapField<uint, ulong>.Codec PEACOKGJPPJ = new MapField<uint, ulong>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt64(16u, 0uL), 18u);

	private readonly MapField<uint, ulong> IMBJECEMFPI = new MapField<uint, ulong>();

	public const int HHFBKGLELAJ = 3;

	private static readonly MapField<uint, ulong>.Codec JPKCIMNKKHB = new MapField<uint, ulong>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt64(16u, 0uL), 26u);

	private readonly MapField<uint, ulong> JDCCCBLOGLA = new MapField<uint, ulong>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MPIJAONDIEH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BKGGEFEJHCM
	{
		get
		{
			return IBCAACDAEEE;
		}
		set
		{
			IBCAACDAEEE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, ulong> OLDCFFCHHMK => IMBJECEMFPI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, ulong> HPILIGMCEDM => JDCCCBLOGLA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MPIJAONDIEH Clone()
	{
		return new MPIJAONDIEH(this);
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
				BKGGEFEJHCM = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				IMBJECEMFPI.AddEntriesFrom(ref NJLELAOLJLP, PEACOKGJPPJ);
				break;
			case 26u:
				JDCCCBLOGLA.AddEntriesFrom(ref NJLELAOLJLP, JPKCIMNKKHB);
				break;
			}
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
	public bool Equals(MPIJAONDIEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BKGGEFEJHCM != FAGMGGJEEDO.BKGGEFEJHCM)
		{
			return false;
		}
		if (!OLDCFFCHHMK.Equals(FAGMGGJEEDO.OLDCFFCHHMK))
		{
			return false;
		}
		if (!HPILIGMCEDM.Equals(FAGMGGJEEDO.HPILIGMCEDM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BKGGEFEJHCM != 0)
		{
			num ^= BKGGEFEJHCM.GetHashCode();
		}
		num ^= OLDCFFCHHMK.GetHashCode();
		num ^= HPILIGMCEDM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MPIJAONDIEH()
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
	public MPIJAONDIEH(MPIJAONDIEH FAGMGGJEEDO)
		: this()
	{
		IBCAACDAEEE = FAGMGGJEEDO.IBCAACDAEEE;
		IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
		JDCCCBLOGLA = FAGMGGJEEDO.JDCCCBLOGLA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MPIJAONDIEH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MPIJAONDIEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BKGGEFEJHCM != 0)
			{
				BKGGEFEJHCM = FAGMGGJEEDO.BKGGEFEJHCM;
			}
			IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
			JDCCCBLOGLA.Add(FAGMGGJEEDO.JDCCCBLOGLA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BKGGEFEJHCM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BKGGEFEJHCM);
		}
		IMBJECEMFPI.WriteTo(ref PIDKCNDGKEF, PEACOKGJPPJ);
		JDCCCBLOGLA.WriteTo(ref PIDKCNDGKEF, JPKCIMNKKHB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BKGGEFEJHCM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BKGGEFEJHCM);
		}
		num += IMBJECEMFPI.CalculateSize(PEACOKGJPPJ);
		num += JDCCCBLOGLA.CalculateSize(JPKCIMNKKHB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
