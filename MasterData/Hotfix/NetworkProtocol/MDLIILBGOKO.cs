using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MDLIILBGOKO : IMessage<MDLIILBGOKO>, IMessage, IEquatable<MDLIILBGOKO>, IDeepCloneable<MDLIILBGOKO>, IBufferMessage
{
	private static readonly MessageParser<MDLIILBGOKO> MMNJJHHIGGP = new MessageParser<MDLIILBGOKO>(() => new MDLIILBGOKO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HBJNBLCKLJI = 1;

	private uint MKJKMENALNN;

	public const int BADHNPBLCED = 2;

	private uint LJCIAGCAIDH;

	public const int OANJDNCLLAM = 3;

	private EKCINHELLGD PHNGNDPCFFA;

	public const int LHEBGENAIHC = 4;

	private uint KDKPEEPDPDK;

	public const int GNCFBEDNGBI = 5;

	private uint EGANBPIPPPL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MDLIILBGOKO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FEMEDFDIMII
	{
		get
		{
			return MKJKMENALNN;
		}
		set
		{
			MKJKMENALNN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KCLNHFELMPA
	{
		get
		{
			return LJCIAGCAIDH;
		}
		set
		{
			LJCIAGCAIDH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKCINHELLGD APDEAGJFCDI
	{
		get
		{
			return PHNGNDPCFFA;
		}
		set
		{
			PHNGNDPCFFA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IHDMLAPKKBH
	{
		get
		{
			return KDKPEEPDPDK;
		}
		set
		{
			KDKPEEPDPDK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HPCDKENPEDD
	{
		get
		{
			return EGANBPIPPPL;
		}
		set
		{
			EGANBPIPPPL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MDLIILBGOKO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FEMEDFDIMII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FEMEDFDIMII);
		}
		if (KCLNHFELMPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KCLNHFELMPA);
		}
		if (APDEAGJFCDI != EKCINHELLGD.Waiting)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)APDEAGJFCDI);
		}
		if (IHDMLAPKKBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IHDMLAPKKBH);
		}
		if (HPCDKENPEDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HPCDKENPEDD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public MDLIILBGOKO()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MDLIILBGOKO(MDLIILBGOKO FAGMGGJEEDO)
		: this()
	{
		MKJKMENALNN = FAGMGGJEEDO.MKJKMENALNN;
		LJCIAGCAIDH = FAGMGGJEEDO.LJCIAGCAIDH;
		PHNGNDPCFFA = FAGMGGJEEDO.PHNGNDPCFFA;
		KDKPEEPDPDK = FAGMGGJEEDO.KDKPEEPDPDK;
		EGANBPIPPPL = FAGMGGJEEDO.EGANBPIPPPL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MDLIILBGOKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FEMEDFDIMII != 0)
			{
				FEMEDFDIMII = FAGMGGJEEDO.FEMEDFDIMII;
			}
			if (FAGMGGJEEDO.KCLNHFELMPA != 0)
			{
				KCLNHFELMPA = FAGMGGJEEDO.KCLNHFELMPA;
			}
			if (FAGMGGJEEDO.APDEAGJFCDI != EKCINHELLGD.Waiting)
			{
				APDEAGJFCDI = FAGMGGJEEDO.APDEAGJFCDI;
			}
			if (FAGMGGJEEDO.IHDMLAPKKBH != 0)
			{
				IHDMLAPKKBH = FAGMGGJEEDO.IHDMLAPKKBH;
			}
			if (FAGMGGJEEDO.HPCDKENPEDD != 0)
			{
				HPCDKENPEDD = FAGMGGJEEDO.HPCDKENPEDD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MDLIILBGOKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FEMEDFDIMII != FAGMGGJEEDO.FEMEDFDIMII)
		{
			return false;
		}
		if (KCLNHFELMPA != FAGMGGJEEDO.KCLNHFELMPA)
		{
			return false;
		}
		if (APDEAGJFCDI != FAGMGGJEEDO.APDEAGJFCDI)
		{
			return false;
		}
		if (IHDMLAPKKBH != FAGMGGJEEDO.IHDMLAPKKBH)
		{
			return false;
		}
		if (HPCDKENPEDD != FAGMGGJEEDO.HPCDKENPEDD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MDLIILBGOKO Clone()
	{
		return new MDLIILBGOKO(this);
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
				FEMEDFDIMII = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KCLNHFELMPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				APDEAGJFCDI = (EKCINHELLGD)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				IHDMLAPKKBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				HPCDKENPEDD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FEMEDFDIMII != 0)
		{
			num ^= FEMEDFDIMII.GetHashCode();
		}
		if (KCLNHFELMPA != 0)
		{
			num ^= KCLNHFELMPA.GetHashCode();
		}
		if (APDEAGJFCDI != EKCINHELLGD.Waiting)
		{
			num ^= APDEAGJFCDI.GetHashCode();
		}
		if (IHDMLAPKKBH != 0)
		{
			num ^= IHDMLAPKKBH.GetHashCode();
		}
		if (HPCDKENPEDD != 0)
		{
			num ^= HPCDKENPEDD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FEMEDFDIMII != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEMEDFDIMII);
		}
		if (KCLNHFELMPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KCLNHFELMPA);
		}
		if (APDEAGJFCDI != EKCINHELLGD.Waiting)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)APDEAGJFCDI);
		}
		if (IHDMLAPKKBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHDMLAPKKBH);
		}
		if (HPCDKENPEDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HPCDKENPEDD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
