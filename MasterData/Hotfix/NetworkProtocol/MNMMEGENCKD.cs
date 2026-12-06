using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MNMMEGENCKD : IMessage<MNMMEGENCKD>, IMessage, IEquatable<MNMMEGENCKD>, IDeepCloneable<MNMMEGENCKD>, IBufferMessage
{
	private static readonly MessageParser<MNMMEGENCKD> MMNJJHHIGGP = new MessageParser<MNMMEGENCKD>(() => new MNMMEGENCKD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BOODEHDIHEJ = 1;

	private uint OMNMGDNAAEM;

	public const int LAKKDLHLHIN = 2;

	private uint NLEBCMOPMNC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MNMMEGENCKD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BaseReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EBKGAODHDJF
	{
		get
		{
			return OMNMGDNAAEM;
		}
		set
		{
			OMNMGDNAAEM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FGPDKANEMNA
	{
		get
		{
			return NLEBCMOPMNC;
		}
		set
		{
			NLEBCMOPMNC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EBKGAODHDJF != 0)
		{
			num ^= EBKGAODHDJF.GetHashCode();
		}
		if (FGPDKANEMNA != 0)
		{
			num ^= FGPDKANEMNA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNMMEGENCKD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MNMMEGENCKD Clone()
	{
		return new MNMMEGENCKD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MNMMEGENCKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EBKGAODHDJF != 0)
			{
				EBKGAODHDJF = FAGMGGJEEDO.EBKGAODHDJF;
			}
			if (FAGMGGJEEDO.FGPDKANEMNA != 0)
			{
				FGPDKANEMNA = FAGMGGJEEDO.FGPDKANEMNA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MNMMEGENCKD(MNMMEGENCKD FAGMGGJEEDO)
		: this()
	{
		OMNMGDNAAEM = FAGMGGJEEDO.OMNMGDNAAEM;
		NLEBCMOPMNC = FAGMGGJEEDO.NLEBCMOPMNC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EBKGAODHDJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EBKGAODHDJF);
		}
		if (FGPDKANEMNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGPDKANEMNA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MNMMEGENCKD()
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
				EBKGAODHDJF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FGPDKANEMNA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MNMMEGENCKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EBKGAODHDJF != FAGMGGJEEDO.EBKGAODHDJF)
		{
			return false;
		}
		if (FGPDKANEMNA != FAGMGGJEEDO.FGPDKANEMNA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EBKGAODHDJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EBKGAODHDJF);
		}
		if (FGPDKANEMNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FGPDKANEMNA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
}
