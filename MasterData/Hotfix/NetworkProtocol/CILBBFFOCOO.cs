using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CILBBFFOCOO : IMessage<CILBBFFOCOO>, IMessage, IEquatable<CILBBFFOCOO>, IDeepCloneable<CILBBFFOCOO>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class FDOJIEPAIJG
	{
		public enum MAMOPEDNFNA
		{
			[OriginalName("TypeNone")]
			None,
			[OriginalName("Customize")]
			Customize,
			[OriginalName("Normal")]
			Normal,
			[OriginalName("Slg")]
			Slg
		}

		public enum HIAOKDEHGDC
		{
			[OriginalName("None")]
			None,
			[OriginalName("Playing")]
			Playing,
			[OriginalName("Complete")]
			Complete,
			[OriginalName("Pause")]
			Pause
		}
	}

	private static readonly MessageParser<CILBBFFOCOO> MMNJJHHIGGP = new MessageParser<CILBBFFOCOO>(() => new CILBBFFOCOO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 4;

	private FDOJIEPAIJG.MAMOPEDNFNA GCMIOPOCHGH;

	public const int PNOFBLHLOIM = 2;

	private FDOJIEPAIJG.HIAOKDEHGDC ENGLNJNNAOJ;

	public const int KAPFLDAODCJ = 3;

	private bool CFPGMINJHLJ;

	public const int NJFHPHCBCGC = 5;

	private bool BKMHKNCBBGO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CILBBFFOCOO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJHIGAPDGBP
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDOJIEPAIJG.MAMOPEDNFNA NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public FDOJIEPAIJG.HIAOKDEHGDC OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AMIMBJODCHH
	{
		get
		{
			return CFPGMINJHLJ;
		}
		set
		{
			CFPGMINJHLJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool ILBKNBPAGEC
	{
		get
		{
			return BKMHKNCBBGO;
		}
		set
		{
			BKMHKNCBBGO = value;
		}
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OFCHBADIANN = (FDOJIEPAIJG.HIAOKDEHGDC)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				AMIMBJODCHH = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				NLCEOGLCJCH = (FDOJIEPAIJG.MAMOPEDNFNA)NJLELAOLJLP.ReadEnum();
				break;
			case 40u:
				ILBKNBPAGEC = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CILBBFFOCOO FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (AMIMBJODCHH != FAGMGGJEEDO.AMIMBJODCHH)
		{
			return false;
		}
		if (ILBKNBPAGEC != FAGMGGJEEDO.ILBKNBPAGEC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != FDOJIEPAIJG.MAMOPEDNFNA.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (OFCHBADIANN != FDOJIEPAIJG.HIAOKDEHGDC.None)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (AMIMBJODCHH)
		{
			num ^= AMIMBJODCHH.GetHashCode();
		}
		if (ILBKNBPAGEC)
		{
			num ^= ILBKNBPAGEC.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != FDOJIEPAIJG.MAMOPEDNFNA.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (OFCHBADIANN != FDOJIEPAIJG.HIAOKDEHGDC.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (AMIMBJODCHH)
		{
			num += 2;
		}
		if (ILBKNBPAGEC)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CILBBFFOCOO()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OFCHBADIANN != FDOJIEPAIJG.HIAOKDEHGDC.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (AMIMBJODCHH)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(AMIMBJODCHH);
		}
		if (NLCEOGLCJCH != FDOJIEPAIJG.MAMOPEDNFNA.None)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (ILBKNBPAGEC)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(ILBKNBPAGEC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CILBBFFOCOO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != FDOJIEPAIJG.MAMOPEDNFNA.None)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.OFCHBADIANN != FDOJIEPAIJG.HIAOKDEHGDC.None)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			if (FAGMGGJEEDO.AMIMBJODCHH)
			{
				AMIMBJODCHH = FAGMGGJEEDO.AMIMBJODCHH;
			}
			if (FAGMGGJEEDO.ILBKNBPAGEC)
			{
				ILBKNBPAGEC = FAGMGGJEEDO.ILBKNBPAGEC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CILBBFFOCOO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CILBBFFOCOO Clone()
	{
		return new CILBBFFOCOO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CILBBFFOCOO(CILBBFFOCOO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		CFPGMINJHLJ = FAGMGGJEEDO.CFPGMINJHLJ;
		BKMHKNCBBGO = FAGMGGJEEDO.BKMHKNCBBGO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
