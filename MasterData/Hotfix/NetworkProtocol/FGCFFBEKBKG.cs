using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FGCFFBEKBKG : IMessage<FGCFFBEKBKG>, IMessage, IEquatable<FGCFFBEKBKG>, IDeepCloneable<FGCFFBEKBKG>, IBufferMessage
{
	private static readonly MessageParser<FGCFFBEKBKG> MMNJJHHIGGP = new MessageParser<FGCFFBEKBKG>(() => new FGCFFBEKBKG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ANNAHBHIDNL = 1;

	private bool ANCEJPMKKBP;

	public const int PIIFNNDEBOG = 2;

	private uint PNNFGDCAMDM;

	public const int ODMGKBBLPEP = 3;

	private bool NDONEGOCFAD;

	public const int GHIHLDHAOLF = 4;

	private uint CPKAHBBGIDB;

	public const int KOKKDJNNMBI = 5;

	private uint NLDEODNPBLM;

	public const int KKOMPCNADMC = 6;

	private uint GBMIEMFFMLF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FGCFFBEKBKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RecordsReflection.Descriptor.MessageTypes.get_Item(12);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MAJNCELIEMP
	{
		get
		{
			return ANCEJPMKKBP;
		}
		set
		{
			ANCEJPMKKBP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MBIDFIICBKL
	{
		get
		{
			return PNNFGDCAMDM;
		}
		set
		{
			PNNFGDCAMDM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JNGMMMLOJON
	{
		get
		{
			return NDONEGOCFAD;
		}
		set
		{
			NDONEGOCFAD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FOEJEHOKKMA
	{
		get
		{
			return CPKAHBBGIDB;
		}
		set
		{
			CPKAHBBGIDB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GKCHGMGIHOO
	{
		get
		{
			return NLDEODNPBLM;
		}
		set
		{
			NLDEODNPBLM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JEOOIECEMAO
	{
		get
		{
			return GBMIEMFFMLF;
		}
		set
		{
			GBMIEMFFMLF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FGCFFBEKBKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MAJNCELIEMP != FAGMGGJEEDO.MAJNCELIEMP)
		{
			return false;
		}
		if (MBIDFIICBKL != FAGMGGJEEDO.MBIDFIICBKL)
		{
			return false;
		}
		if (JNGMMMLOJON != FAGMGGJEEDO.JNGMMMLOJON)
		{
			return false;
		}
		if (FOEJEHOKKMA != FAGMGGJEEDO.FOEJEHOKKMA)
		{
			return false;
		}
		if (GKCHGMGIHOO != FAGMGGJEEDO.GKCHGMGIHOO)
		{
			return false;
		}
		if (JEOOIECEMAO != FAGMGGJEEDO.JEOOIECEMAO)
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
		if (MAJNCELIEMP)
		{
			num ^= MAJNCELIEMP.GetHashCode();
		}
		if (MBIDFIICBKL != 0)
		{
			num ^= MBIDFIICBKL.GetHashCode();
		}
		if (JNGMMMLOJON)
		{
			num ^= JNGMMMLOJON.GetHashCode();
		}
		if (FOEJEHOKKMA != 0)
		{
			num ^= FOEJEHOKKMA.GetHashCode();
		}
		if (GKCHGMGIHOO != 0)
		{
			num ^= GKCHGMGIHOO.GetHashCode();
		}
		if (JEOOIECEMAO != 0)
		{
			num ^= JEOOIECEMAO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MAJNCELIEMP)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(MAJNCELIEMP);
		}
		if (MBIDFIICBKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MBIDFIICBKL);
		}
		if (JNGMMMLOJON)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(JNGMMMLOJON);
		}
		if (FOEJEHOKKMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FOEJEHOKKMA);
		}
		if (GKCHGMGIHOO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GKCHGMGIHOO);
		}
		if (JEOOIECEMAO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JEOOIECEMAO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FGCFFBEKBKG(FGCFFBEKBKG FAGMGGJEEDO)
		: this()
	{
		ANCEJPMKKBP = FAGMGGJEEDO.ANCEJPMKKBP;
		PNNFGDCAMDM = FAGMGGJEEDO.PNNFGDCAMDM;
		NDONEGOCFAD = FAGMGGJEEDO.NDONEGOCFAD;
		CPKAHBBGIDB = FAGMGGJEEDO.CPKAHBBGIDB;
		NLDEODNPBLM = FAGMGGJEEDO.NLDEODNPBLM;
		GBMIEMFFMLF = FAGMGGJEEDO.GBMIEMFFMLF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MAJNCELIEMP)
		{
			num += 2;
		}
		if (MBIDFIICBKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBIDFIICBKL);
		}
		if (JNGMMMLOJON)
		{
			num += 2;
		}
		if (FOEJEHOKKMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FOEJEHOKKMA);
		}
		if (GKCHGMGIHOO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKCHGMGIHOO);
		}
		if (JEOOIECEMAO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JEOOIECEMAO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGCFFBEKBKG Clone()
	{
		return new FGCFFBEKBKG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FGCFFBEKBKG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				MAJNCELIEMP = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				MBIDFIICBKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JNGMMMLOJON = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				FOEJEHOKKMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GKCHGMGIHOO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JEOOIECEMAO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FGCFFBEKBKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MAJNCELIEMP)
			{
				MAJNCELIEMP = FAGMGGJEEDO.MAJNCELIEMP;
			}
			if (FAGMGGJEEDO.MBIDFIICBKL != 0)
			{
				MBIDFIICBKL = FAGMGGJEEDO.MBIDFIICBKL;
			}
			if (FAGMGGJEEDO.JNGMMMLOJON)
			{
				JNGMMMLOJON = FAGMGGJEEDO.JNGMMMLOJON;
			}
			if (FAGMGGJEEDO.FOEJEHOKKMA != 0)
			{
				FOEJEHOKKMA = FAGMGGJEEDO.FOEJEHOKKMA;
			}
			if (FAGMGGJEEDO.GKCHGMGIHOO != 0)
			{
				GKCHGMGIHOO = FAGMGGJEEDO.GKCHGMGIHOO;
			}
			if (FAGMGGJEEDO.JEOOIECEMAO != 0)
			{
				JEOOIECEMAO = FAGMGGJEEDO.JEOOIECEMAO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FGCFFBEKBKG()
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
