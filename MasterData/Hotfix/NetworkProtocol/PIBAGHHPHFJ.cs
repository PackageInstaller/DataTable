using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PIBAGHHPHFJ : IMessage<PIBAGHHPHFJ>, IMessage, IEquatable<PIBAGHHPHFJ>, IDeepCloneable<PIBAGHHPHFJ>, IBufferMessage
{
	private static readonly MessageParser<PIBAGHHPHFJ> MMNJJHHIGGP = new MessageParser<PIBAGHHPHFJ>(() => new PIBAGHHPHFJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private long NAJBBPEDLOM;

	public const int POEHEIADFKL = 2;

	private uint EAOJMAAMDBI;

	public const int LKBJIOKHGDL = 3;

	private uint FEAGPJOMFEL;

	public const int KELOAIPBLBF = 4;

	private bool IBBIECCHLIB;

	public const int BAEBEONMEJN = 5;

	private bool IEHCKFDJPKN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PIBAGHHPHFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoungeMessageReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JIGEFNHJBBE
	{
		get
		{
			return EAOJMAAMDBI;
		}
		set
		{
			EAOJMAAMDBI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OHNMMOEDKCL
	{
		get
		{
			return FEAGPJOMFEL;
		}
		set
		{
			FEAGPJOMFEL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool OIHHBFNPPFH
	{
		get
		{
			return IBBIECCHLIB;
		}
		set
		{
			IBBIECCHLIB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool BKNKGKHAKON
	{
		get
		{
			return IEHCKFDJPKN;
		}
		set
		{
			IEHCKFDJPKN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PIBAGHHPHFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JIGEFNHJBBE != 0)
			{
				JIGEFNHJBBE = FAGMGGJEEDO.JIGEFNHJBBE;
			}
			if (FAGMGGJEEDO.OHNMMOEDKCL != 0)
			{
				OHNMMOEDKCL = FAGMGGJEEDO.OHNMMOEDKCL;
			}
			if (FAGMGGJEEDO.OIHHBFNPPFH)
			{
				OIHHBFNPPFH = FAGMGGJEEDO.OIHHBFNPPFH;
			}
			if (FAGMGGJEEDO.BKNKGKHAKON)
			{
				BKNKGKHAKON = FAGMGGJEEDO.BKNKGKHAKON;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PIBAGHHPHFJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BJHIGAPDGBP);
		}
		if (JIGEFNHJBBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIGEFNHJBBE);
		}
		if (OHNMMOEDKCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHNMMOEDKCL);
		}
		if (OIHHBFNPPFH)
		{
			num += 2;
		}
		if (BKNKGKHAKON)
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
	public PIBAGHHPHFJ Clone()
	{
		return new PIBAGHHPHFJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIBAGHHPHFJ(PIBAGHHPHFJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EAOJMAAMDBI = FAGMGGJEEDO.EAOJMAAMDBI;
		FEAGPJOMFEL = FAGMGGJEEDO.FEAGPJOMFEL;
		IBBIECCHLIB = FAGMGGJEEDO.IBBIECCHLIB;
		IEHCKFDJPKN = FAGMGGJEEDO.IEHCKFDJPKN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JIGEFNHJBBE != 0)
		{
			num ^= JIGEFNHJBBE.GetHashCode();
		}
		if (OHNMMOEDKCL != 0)
		{
			num ^= OHNMMOEDKCL.GetHashCode();
		}
		if (OIHHBFNPPFH)
		{
			num ^= OIHHBFNPPFH.GetHashCode();
		}
		if (BKNKGKHAKON)
		{
			num ^= BKNKGKHAKON.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				JIGEFNHJBBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OHNMMOEDKCL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OIHHBFNPPFH = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				BKNKGKHAKON = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PIBAGHHPHFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (JIGEFNHJBBE != FAGMGGJEEDO.JIGEFNHJBBE)
		{
			return false;
		}
		if (OHNMMOEDKCL != FAGMGGJEEDO.OHNMMOEDKCL)
		{
			return false;
		}
		if (OIHHBFNPPFH != FAGMGGJEEDO.OIHHBFNPPFH)
		{
			return false;
		}
		if (BKNKGKHAKON != FAGMGGJEEDO.BKNKGKHAKON)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(BJHIGAPDGBP);
		}
		if (JIGEFNHJBBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JIGEFNHJBBE);
		}
		if (OHNMMOEDKCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OHNMMOEDKCL);
		}
		if (OIHHBFNPPFH)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(OIHHBFNPPFH);
		}
		if (BKNKGKHAKON)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(BKNKGKHAKON);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIBAGHHPHFJ()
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
}
