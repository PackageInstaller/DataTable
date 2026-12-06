using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KHFIEJLOHFK : IMessage<KHFIEJLOHFK>, IMessage, IEquatable<KHFIEJLOHFK>, IDeepCloneable<KHFIEJLOHFK>, IBufferMessage
{
	public enum JKOGOKDPIOE
	{
		None = 0,
		AbsorbBuffInfo = 100
	}

	private static readonly MessageParser<KHFIEJLOHFK> MMNJJHHIGGP = new MessageParser<KHFIEJLOHFK>(() => new KHFIEJLOHFK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int OAGMJJIGLHF = 2;

	private int EMPOALIKOMG;

	public const int LMMJKBEAIAJ = 3;

	private bool EDHPKILOLLP;

	public const int GLGHMLCNEOC = 4;

	private ulong OPGNKEEGEDL;

	public const int NDNBKJLNIEI = 100;

	private object IFGEKNPHOLG;

	private JKOGOKDPIOE NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KHFIEJLOHFK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(15);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GPNEDNDNELJ
	{
		get
		{
			return OJBCMJOEKIJ;
		}
		set
		{
			OJBCMJOEKIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NDMPJBOBCBP
	{
		get
		{
			return EDHPKILOLLP;
		}
		set
		{
			EDHPKILOLLP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong PICJJNDIPCL
	{
		get
		{
			return OPGNKEEGEDL;
		}
		set
		{
			OPGNKEEGEDL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HIDHAADGJBE MBPDEJNHAGE
	{
		get
		{
			if (NFMKFPDAPIK != JKOGOKDPIOE.AbsorbBuffInfo)
			{
				return null;
			}
			return (HIDHAADGJBE)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? JKOGOKDPIOE.AbsorbBuffInfo : JKOGOKDPIOE.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JKOGOKDPIOE BMNIEEOHEIA => NFMKFPDAPIK;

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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				MCECGOJNAPA = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				NDMPJBOBCBP = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				PICJJNDIPCL = NJLELAOLJLP.ReadUInt64();
				break;
			case 802u:
			{
				HIDHAADGJBE hIDHAADGJBE = new HIDHAADGJBE();
				if (NFMKFPDAPIK == JKOGOKDPIOE.AbsorbBuffInfo)
				{
					hIDHAADGJBE.MergeFrom(MBPDEJNHAGE);
				}
				NJLELAOLJLP.ReadMessage(hIDHAADGJBE);
				MBPDEJNHAGE = hIDHAADGJBE;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = JKOGOKDPIOE.None;
		IFGEKNPHOLG = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KHFIEJLOHFK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KHFIEJLOHFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
		{
			GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
		}
		if (FAGMGGJEEDO.MCECGOJNAPA != 0)
		{
			MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
		}
		if (FAGMGGJEEDO.NDMPJBOBCBP)
		{
			NDMPJBOBCBP = FAGMGGJEEDO.NDMPJBOBCBP;
		}
		if (FAGMGGJEEDO.PICJJNDIPCL != 0L)
		{
			PICJJNDIPCL = FAGMGGJEEDO.PICJJNDIPCL;
		}
		JKOGOKDPIOE jKOGOKDPIOE = FAGMGGJEEDO.BMNIEEOHEIA;
		if (jKOGOKDPIOE == JKOGOKDPIOE.AbsorbBuffInfo)
		{
			if (MBPDEJNHAGE == null)
			{
				MBPDEJNHAGE = new HIDHAADGJBE();
			}
			MBPDEJNHAGE.MergeFrom(FAGMGGJEEDO.MBPDEJNHAGE);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KHFIEJLOHFK()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNEDNDNELJ != 0L)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (NDMPJBOBCBP)
		{
			num ^= NDMPJBOBCBP.GetHashCode();
		}
		if (PICJJNDIPCL != 0L)
		{
			num ^= PICJJNDIPCL.GetHashCode();
		}
		if (NFMKFPDAPIK == JKOGOKDPIOE.AbsorbBuffInfo)
		{
			num ^= MBPDEJNHAGE.GetHashCode();
		}
		num ^= (int)NFMKFPDAPIK;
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
		if (GPNEDNDNELJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GPNEDNDNELJ);
		}
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(MCECGOJNAPA);
		}
		if (NDMPJBOBCBP)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(NDMPJBOBCBP);
		}
		if (PICJJNDIPCL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(PICJJNDIPCL);
		}
		if (NFMKFPDAPIK == JKOGOKDPIOE.AbsorbBuffInfo)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(MBPDEJNHAGE);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KHFIEJLOHFK(KHFIEJLOHFK FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		EDHPKILOLLP = FAGMGGJEEDO.EDHPKILOLLP;
		OPGNKEEGEDL = FAGMGGJEEDO.OPGNKEEGEDL;
		JKOGOKDPIOE jKOGOKDPIOE = FAGMGGJEEDO.BMNIEEOHEIA;
		if (jKOGOKDPIOE == JKOGOKDPIOE.AbsorbBuffInfo)
		{
			MBPDEJNHAGE = FAGMGGJEEDO.MBPDEJNHAGE.Clone();
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNEDNDNELJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GPNEDNDNELJ);
		}
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MCECGOJNAPA);
		}
		if (NDMPJBOBCBP)
		{
			num += 2;
		}
		if (PICJJNDIPCL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(PICJJNDIPCL);
		}
		if (NFMKFPDAPIK == JKOGOKDPIOE.AbsorbBuffInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MBPDEJNHAGE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public KHFIEJLOHFK Clone()
	{
		return new KHFIEJLOHFK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KHFIEJLOHFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPNEDNDNELJ != FAGMGGJEEDO.GPNEDNDNELJ)
		{
			return false;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (NDMPJBOBCBP != FAGMGGJEEDO.NDMPJBOBCBP)
		{
			return false;
		}
		if (PICJJNDIPCL != FAGMGGJEEDO.PICJJNDIPCL)
		{
			return false;
		}
		if (!object.Equals(MBPDEJNHAGE, FAGMGGJEEDO.MBPDEJNHAGE))
		{
			return false;
		}
		if (BMNIEEOHEIA != FAGMGGJEEDO.BMNIEEOHEIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
