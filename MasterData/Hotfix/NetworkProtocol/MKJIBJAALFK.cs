using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MKJIBJAALFK : IMessage<MKJIBJAALFK>, IMessage, IEquatable<MKJIBJAALFK>, IDeepCloneable<MKJIBJAALFK>, IBufferMessage
{
	private static readonly MessageParser<MKJIBJAALFK> MMNJJHHIGGP = new MessageParser<MKJIBJAALFK>(() => new MKJIBJAALFK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFCPKKOMDBD = 1;

	private uint FDBKCDIOHJO;

	public const int GMIJBHMMJPH = 2;

	private uint JCBGFDPAJJD;

	public const int DLGCIPCHPKH = 3;

	private bool BBHNCFMGIIM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MKJIBJAALFK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(68);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EJNJEKKMDMC
	{
		get
		{
			return FDBKCDIOHJO;
		}
		set
		{
			FDBKCDIOHJO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DLNMMODBIIJ
	{
		get
		{
			return JCBGFDPAJJD;
		}
		set
		{
			JCBGFDPAJJD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DPLOAMHFIBC
	{
		get
		{
			return BBHNCFMGIIM;
		}
		set
		{
			BBHNCFMGIIM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MKJIBJAALFK(MKJIBJAALFK FAGMGGJEEDO)
		: this()
	{
		FDBKCDIOHJO = FAGMGGJEEDO.FDBKCDIOHJO;
		JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
		BBHNCFMGIIM = FAGMGGJEEDO.BBHNCFMGIIM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MKJIBJAALFK()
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
	public bool Equals(MKJIBJAALFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EJNJEKKMDMC != FAGMGGJEEDO.EJNJEKKMDMC)
		{
			return false;
		}
		if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
		{
			return false;
		}
		if (DPLOAMHFIBC != FAGMGGJEEDO.DPLOAMHFIBC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EJNJEKKMDMC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EJNJEKKMDMC);
		}
		if (DLNMMODBIIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
		}
		if (DPLOAMHFIBC)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(DPLOAMHFIBC);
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
				EJNJEKKMDMC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DPLOAMHFIBC = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EJNJEKKMDMC != 0)
		{
			num ^= EJNJEKKMDMC.GetHashCode();
		}
		if (DLNMMODBIIJ != 0)
		{
			num ^= DLNMMODBIIJ.GetHashCode();
		}
		if (DPLOAMHFIBC)
		{
			num ^= DPLOAMHFIBC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MKJIBJAALFK Clone()
	{
		return new MKJIBJAALFK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EJNJEKKMDMC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJNJEKKMDMC);
		}
		if (DLNMMODBIIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
		}
		if (DPLOAMHFIBC)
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
	public void MergeFrom(MKJIBJAALFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EJNJEKKMDMC != 0)
			{
				EJNJEKKMDMC = FAGMGGJEEDO.EJNJEKKMDMC;
			}
			if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
			{
				DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
			}
			if (FAGMGGJEEDO.DPLOAMHFIBC)
			{
				DPLOAMHFIBC = FAGMGGJEEDO.DPLOAMHFIBC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MKJIBJAALFK);
	}
}
