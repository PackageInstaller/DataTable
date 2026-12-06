using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DOLMMFBECKG : IMessage<DOLMMFBECKG>, IMessage, IEquatable<DOLMMFBECKG>, IDeepCloneable<DOLMMFBECKG>, IBufferMessage
{
	private static readonly MessageParser<DOLMMFBECKG> MMNJJHHIGGP = new MessageParser<DOLMMFBECKG>(() => new DOLMMFBECKG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private uint BCMPLBCHPBF;

	public const int PJONMCCCBBM = 2;

	private uint APJLOOIEFKI;

	public const int NDNDFIOCFLA = 3;

	private uint HDBPNGFFJOK;

	public const int LKMPNAKCDDJ = 4;

	private uint AGCGBIDMPDI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DOLMMFBECKG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityAmoTescoReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DOLMMFBECKG()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EEKPIJAHOFK);
		}
		if (MFBEFLKHIHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MFBEFLKHIHE);
		}
		if (ODMGAMKHBCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ODMGAMKHBCC);
		}
		if (IJDPPLOPAIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IJDPPLOPAIJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DOLMMFBECKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DOLMMFBECKG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DOLMMFBECKG(DOLMMFBECKG FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		APJLOOIEFKI = FAGMGGJEEDO.APJLOOIEFKI;
		HDBPNGFFJOK = FAGMGGJEEDO.HDBPNGFFJOK;
		AGCGBIDMPDI = FAGMGGJEEDO.AGCGBIDMPDI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DOLMMFBECKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MFBEFLKHIHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ODMGAMKHBCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IJDPPLOPAIJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DOLMMFBECKG Clone()
	{
		return new DOLMMFBECKG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEKPIJAHOFK);
		}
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
}
