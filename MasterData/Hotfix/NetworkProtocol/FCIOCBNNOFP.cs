using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FCIOCBNNOFP : IMessage<FCIOCBNNOFP>, IMessage, IEquatable<FCIOCBNNOFP>, IDeepCloneable<FCIOCBNNOFP>, IBufferMessage
{
	private static readonly MessageParser<FCIOCBNNOFP> MMNJJHHIGGP = new MessageParser<FCIOCBNNOFP>(() => new FCIOCBNNOFP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PJONMCCCBBM = 1;

	private uint APJLOOIEFKI;

	public const int NDNDFIOCFLA = 2;

	private uint HDBPNGFFJOK;

	public const int LKMPNAKCDDJ = 3;

	private uint AGCGBIDMPDI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FCIOCBNNOFP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMaylingStoreReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MFBEFLKHIHE
	{
		get
		{
			return APJLOOIEFKI;
		}
		set
		{
			APJLOOIEFKI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ODMGAMKHBCC
	{
		get
		{
			return HDBPNGFFJOK;
		}
		set
		{
			HDBPNGFFJOK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IJDPPLOPAIJ
	{
		get
		{
			return AGCGBIDMPDI;
		}
		set
		{
			AGCGBIDMPDI = value;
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
	public FCIOCBNNOFP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MFBEFLKHIHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MFBEFLKHIHE);
		}
		if (ODMGAMKHBCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ODMGAMKHBCC);
		}
		if (IJDPPLOPAIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IJDPPLOPAIJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				MFBEFLKHIHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ODMGAMKHBCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IJDPPLOPAIJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MFBEFLKHIHE != 0)
		{
			num ^= MFBEFLKHIHE.GetHashCode();
		}
		if (ODMGAMKHBCC != 0)
		{
			num ^= ODMGAMKHBCC.GetHashCode();
		}
		if (IJDPPLOPAIJ != 0)
		{
			num ^= IJDPPLOPAIJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCIOCBNNOFP Clone()
	{
		return new FCIOCBNNOFP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FCIOCBNNOFP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCIOCBNNOFP(FCIOCBNNOFP FAGMGGJEEDO)
		: this()
	{
		APJLOOIEFKI = FAGMGGJEEDO.APJLOOIEFKI;
		HDBPNGFFJOK = FAGMGGJEEDO.HDBPNGFFJOK;
		AGCGBIDMPDI = FAGMGGJEEDO.AGCGBIDMPDI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MFBEFLKHIHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFBEFLKHIHE);
		}
		if (ODMGAMKHBCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODMGAMKHBCC);
		}
		if (IJDPPLOPAIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IJDPPLOPAIJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FCIOCBNNOFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MFBEFLKHIHE != FAGMGGJEEDO.MFBEFLKHIHE)
		{
			return false;
		}
		if (ODMGAMKHBCC != FAGMGGJEEDO.ODMGAMKHBCC)
		{
			return false;
		}
		if (IJDPPLOPAIJ != FAGMGGJEEDO.IJDPPLOPAIJ)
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
	public void MergeFrom(FCIOCBNNOFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MFBEFLKHIHE != 0)
			{
				MFBEFLKHIHE = FAGMGGJEEDO.MFBEFLKHIHE;
			}
			if (FAGMGGJEEDO.ODMGAMKHBCC != 0)
			{
				ODMGAMKHBCC = FAGMGGJEEDO.ODMGAMKHBCC;
			}
			if (FAGMGGJEEDO.IJDPPLOPAIJ != 0)
			{
				IJDPPLOPAIJ = FAGMGGJEEDO.IJDPPLOPAIJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
