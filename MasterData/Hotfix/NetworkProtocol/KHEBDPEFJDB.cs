using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KHEBDPEFJDB : IMessage<KHEBDPEFJDB>, IMessage, IEquatable<KHEBDPEFJDB>, IDeepCloneable<KHEBDPEFJDB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KHEBDPEFJDB> MMNJJHHIGGP = new MessageParser<KHEBDPEFJDB>(() => new KHEBDPEFJDB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IACFADAFLIG = 1;

	private NODFEJPDEFA AKPNOFKMICD;

	public const int DCNKPNMMNFE = 2;

	private uint HJNAFFBFFLN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KHEBDPEFJDB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NODFEJPDEFA OJAABOLCFIE
	{
		get
		{
			return AKPNOFKMICD;
		}
		set
		{
			AKPNOFKMICD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PNHBNHHPGEF
	{
		get
		{
			return HJNAFFBFFLN;
		}
		set
		{
			HJNAFFBFFLN = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 12188u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KHEBDPEFJDB Clone()
	{
		return new KHEBDPEFJDB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KHEBDPEFJDB()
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
	public bool Equals(KHEBDPEFJDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OJAABOLCFIE != FAGMGGJEEDO.OJAABOLCFIE)
		{
			return false;
		}
		if (PNHBNHHPGEF != FAGMGGJEEDO.PNHBNHHPGEF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)OJAABOLCFIE);
		}
		if (PNHBNHHPGEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PNHBNHHPGEF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				OJAABOLCFIE = (NODFEJPDEFA)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				PNHBNHHPGEF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			num ^= OJAABOLCFIE.GetHashCode();
		}
		if (PNHBNHHPGEF != 0)
		{
			num ^= PNHBNHHPGEF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KHEBDPEFJDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OJAABOLCFIE != NODFEJPDEFA.DzDefault)
			{
				OJAABOLCFIE = FAGMGGJEEDO.OJAABOLCFIE;
			}
			if (FAGMGGJEEDO.PNHBNHHPGEF != 0)
			{
				PNHBNHHPGEF = FAGMGGJEEDO.PNHBNHHPGEF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OJAABOLCFIE);
		}
		if (PNHBNHHPGEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PNHBNHHPGEF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KHEBDPEFJDB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KHEBDPEFJDB(KHEBDPEFJDB FAGMGGJEEDO)
		: this()
	{
		AKPNOFKMICD = FAGMGGJEEDO.AKPNOFKMICD;
		HJNAFFBFFLN = FAGMGGJEEDO.HJNAFFBFFLN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
