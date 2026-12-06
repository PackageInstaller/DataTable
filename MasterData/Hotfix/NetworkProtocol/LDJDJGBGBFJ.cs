using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LDJDJGBGBFJ : IMessage<LDJDJGBGBFJ>, IMessage, IEquatable<LDJDJGBGBFJ>, IDeepCloneable<LDJDJGBGBFJ>, IBufferMessage
{
	private static readonly MessageParser<LDJDJGBGBFJ> MMNJJHHIGGP = new MessageParser<LDJDJGBGBFJ>(() => new LDJDJGBGBFJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private uint BCMPLBCHPBF;

	public const int PJONMCCCBBM = 2;

	private uint APJLOOIEFKI;

	public const int NDNDFIOCFLA = 3;

	private uint HDBPNGFFJOK;

	public const int LKMPNAKCDDJ = 4;

	private uint AGCGBIDMPDI;

	public const int KDPDIJIECAJ = 5;

	private bool FKNAMKFMMAJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LDJDJGBGBFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMaylingStoreReflection.Descriptor.MessageTypes.get_Item(3);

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public bool ODGDJAFJMOE
	{
		get
		{
			return FKNAMKFMMAJ;
		}
		set
		{
			FKNAMKFMMAJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LDJDJGBGBFJ(LDJDJGBGBFJ FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		APJLOOIEFKI = FAGMGGJEEDO.APJLOOIEFKI;
		HDBPNGFFJOK = FAGMGGJEEDO.HDBPNGFFJOK;
		AGCGBIDMPDI = FAGMGGJEEDO.AGCGBIDMPDI;
		FKNAMKFMMAJ = FAGMGGJEEDO.FKNAMKFMMAJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (ODGDJAFJMOE)
		{
			num ^= ODGDJAFJMOE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
		if (ODGDJAFJMOE)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(ODGDJAFJMOE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LDJDJGBGBFJ FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.ODGDJAFJMOE)
			{
				ODGDJAFJMOE = FAGMGGJEEDO.ODGDJAFJMOE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public LDJDJGBGBFJ Clone()
	{
		return new LDJDJGBGBFJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (ODGDJAFJMOE)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LDJDJGBGBFJ()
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
			case 40u:
				ODGDJAFJMOE = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LDJDJGBGBFJ FAGMGGJEEDO)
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
		if (ODGDJAFJMOE != FAGMGGJEEDO.ODGDJAFJMOE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LDJDJGBGBFJ);
	}
}
