using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KKHIALHCCFB : IMessage<KKHIALHCCFB>, IMessage, IEquatable<KKHIALHCCFB>, IDeepCloneable<KKHIALHCCFB>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class HJFGHLFCFIK
	{
		public enum FGKNOAHLOLG
		{
			[OriginalName("Alive")]
			Alive,
			[OriginalName("Die")]
			Die
		}
	}

	private static readonly MessageParser<KKHIALHCCFB> MMNJJHHIGGP = new MessageParser<KKHIALHCCFB>(() => new KKHIALHCCFB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DONENAMGJOF = 2;

	private InheritProperty OKAHPFHGICI;

	public const int PNOFBLHLOIM = 3;

	private HJFGHLFCFIK.FGKNOAHLOLG ENGLNJNNAOJ;

	public const int CPHGJKEPAPG = 4;

	private uint DLDDAHJJDIO;

	public const int LBDPPBIMCBF = 5;

	private uint NFJNHIGJJEJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KKHIALHCCFB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public InheritProperty NBPPJHMEIBG
	{
		get
		{
			return OKAHPFHGICI;
		}
		set
		{
			OKAHPFHGICI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJFGHLFCFIK.FGKNOAHLOLG OFCHBADIANN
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
	public uint NCIGKMGMEJI
	{
		get
		{
			return DLDDAHJJDIO;
		}
		set
		{
			DLDDAHJJDIO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JAGLPOOGBGB
	{
		get
		{
			return NFJNHIGJJEJ;
		}
		set
		{
			NFJNHIGJJEJ = value;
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OKAHPFHGICI != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NBPPJHMEIBG);
		}
		if (OFCHBADIANN != HJFGHLFCFIK.FGKNOAHLOLG.Alive)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (NCIGKMGMEJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NCIGKMGMEJI);
		}
		if (JAGLPOOGBGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JAGLPOOGBGB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KKHIALHCCFB(KKHIALHCCFB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OKAHPFHGICI = ((FAGMGGJEEDO.OKAHPFHGICI != null) ? FAGMGGJEEDO.OKAHPFHGICI.Clone() : null);
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		DLDDAHJJDIO = FAGMGGJEEDO.DLDDAHJJDIO;
		NFJNHIGJJEJ = FAGMGGJEEDO.NFJNHIGJJEJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KKHIALHCCFB Clone()
	{
		return new KKHIALHCCFB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KKHIALHCCFB()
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
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OKAHPFHGICI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NBPPJHMEIBG);
		}
		if (OFCHBADIANN != HJFGHLFCFIK.FGKNOAHLOLG.Alive)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (NCIGKMGMEJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCIGKMGMEJI);
		}
		if (JAGLPOOGBGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JAGLPOOGBGB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KKHIALHCCFB FAGMGGJEEDO)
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
		if (!object.Equals(NBPPJHMEIBG, FAGMGGJEEDO.NBPPJHMEIBG))
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (NCIGKMGMEJI != FAGMGGJEEDO.NCIGKMGMEJI)
		{
			return false;
		}
		if (JAGLPOOGBGB != FAGMGGJEEDO.JAGLPOOGBGB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OKAHPFHGICI != null)
		{
			num ^= NBPPJHMEIBG.GetHashCode();
		}
		if (OFCHBADIANN != HJFGHLFCFIK.FGKNOAHLOLG.Alive)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (NCIGKMGMEJI != 0)
		{
			num ^= NCIGKMGMEJI.GetHashCode();
		}
		if (JAGLPOOGBGB != 0)
		{
			num ^= JAGLPOOGBGB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KKHIALHCCFB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KKHIALHCCFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OKAHPFHGICI != null)
		{
			if (OKAHPFHGICI == null)
			{
				NBPPJHMEIBG = new InheritProperty();
			}
			NBPPJHMEIBG.MergeFrom(FAGMGGJEEDO.NBPPJHMEIBG);
		}
		if (FAGMGGJEEDO.OFCHBADIANN != HJFGHLFCFIK.FGKNOAHLOLG.Alive)
		{
			OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
		}
		if (FAGMGGJEEDO.NCIGKMGMEJI != 0)
		{
			NCIGKMGMEJI = FAGMGGJEEDO.NCIGKMGMEJI;
		}
		if (FAGMGGJEEDO.JAGLPOOGBGB != 0)
		{
			JAGLPOOGBGB = FAGMGGJEEDO.JAGLPOOGBGB;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (OKAHPFHGICI == null)
				{
					NBPPJHMEIBG = new InheritProperty();
				}
				NJLELAOLJLP.ReadMessage(NBPPJHMEIBG);
				break;
			case 24u:
				OFCHBADIANN = (HJFGHLFCFIK.FGKNOAHLOLG)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				NCIGKMGMEJI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JAGLPOOGBGB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
