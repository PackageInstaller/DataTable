using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KADDELCNKCL : IMessage<KADDELCNKCL>, IMessage, IEquatable<KADDELCNKCL>, IDeepCloneable<KADDELCNKCL>, IBufferMessage
{
	private static readonly MessageParser<KADDELCNKCL> MMNJJHHIGGP = new MessageParser<KADDELCNKCL>(() => new KADDELCNKCL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DJIKKEJLEOJ = 1;

	private uint PMJNACHCLPD;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int DIBODAGMOPM = 3;

	private uint PHANNGFLJFF;

	public const int FONEEAGDEFP = 4;

	private uint ABICGKIKOKE;

	public const int OHDLDDKACKN = 5;

	private uint OHEKKFEFIIN;

	public const int ECMJMAJMHBJ = 6;

	private uint OIPFECOOLIH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KADDELCNKCL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(119);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EMPDGEHGJHE
	{
		get
		{
			return PMJNACHCLPD;
		}
		set
		{
			PMJNACHCLPD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BLPHMPLFDJN
	{
		get
		{
			return PHANNGFLJFF;
		}
		set
		{
			PHANNGFLJFF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JLDFADONOKJ
	{
		get
		{
			return ABICGKIKOKE;
		}
		set
		{
			ABICGKIKOKE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HELNDKNAENL
	{
		get
		{
			return OIPFECOOLIH;
		}
		set
		{
			OIPFECOOLIH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EMPDGEHGJHE != 0)
		{
			num ^= EMPDGEHGJHE.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (BLPHMPLFDJN != 0)
		{
			num ^= BLPHMPLFDJN.GetHashCode();
		}
		if (JLDFADONOKJ != 0)
		{
			num ^= JLDFADONOKJ.GetHashCode();
		}
		if (KMJFHKHIHJC != 0)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (HELNDKNAENL != 0)
		{
			num ^= HELNDKNAENL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KADDELCNKCL Clone()
	{
		return new KADDELCNKCL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KADDELCNKCL(KADDELCNKCL FAGMGGJEEDO)
		: this()
	{
		PMJNACHCLPD = FAGMGGJEEDO.PMJNACHCLPD;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		PHANNGFLJFF = FAGMGGJEEDO.PHANNGFLJFF;
		ABICGKIKOKE = FAGMGGJEEDO.ABICGKIKOKE;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		OIPFECOOLIH = FAGMGGJEEDO.OIPFECOOLIH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KADDELCNKCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EMPDGEHGJHE != FAGMGGJEEDO.EMPDGEHGJHE)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (BLPHMPLFDJN != FAGMGGJEEDO.BLPHMPLFDJN)
		{
			return false;
		}
		if (JLDFADONOKJ != FAGMGGJEEDO.JLDFADONOKJ)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (HELNDKNAENL != FAGMGGJEEDO.HELNDKNAENL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EMPDGEHGJHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EMPDGEHGJHE);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (BLPHMPLFDJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BLPHMPLFDJN);
		}
		if (JLDFADONOKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JLDFADONOKJ);
		}
		if (KMJFHKHIHJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KMJFHKHIHJC);
		}
		if (HELNDKNAENL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HELNDKNAENL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KADDELCNKCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EMPDGEHGJHE != 0)
			{
				EMPDGEHGJHE = FAGMGGJEEDO.EMPDGEHGJHE;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.BLPHMPLFDJN != 0)
			{
				BLPHMPLFDJN = FAGMGGJEEDO.BLPHMPLFDJN;
			}
			if (FAGMGGJEEDO.JLDFADONOKJ != 0)
			{
				JLDFADONOKJ = FAGMGGJEEDO.JLDFADONOKJ;
			}
			if (FAGMGGJEEDO.KMJFHKHIHJC != 0)
			{
				KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
			}
			if (FAGMGGJEEDO.HELNDKNAENL != 0)
			{
				HELNDKNAENL = FAGMGGJEEDO.HELNDKNAENL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KADDELCNKCL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				EMPDGEHGJHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BLPHMPLFDJN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JLDFADONOKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KMJFHKHIHJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HELNDKNAENL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KADDELCNKCL()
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
	public int CalculateSize()
	{
		int num = 0;
		if (EMPDGEHGJHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMPDGEHGJHE);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (BLPHMPLFDJN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLPHMPLFDJN);
		}
		if (JLDFADONOKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JLDFADONOKJ);
		}
		if (KMJFHKHIHJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMJFHKHIHJC);
		}
		if (HELNDKNAENL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HELNDKNAENL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
