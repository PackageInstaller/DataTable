using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BPPCLCBFLJI : IMessage<BPPCLCBFLJI>, IMessage, IEquatable<BPPCLCBFLJI>, IDeepCloneable<BPPCLCBFLJI>, IBufferMessage
{
	private static readonly MessageParser<BPPCLCBFLJI> MMNJJHHIGGP = new MessageParser<BPPCLCBFLJI>(() => new BPPCLCBFLJI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HCOHDKJEGLB = 1;

	private uint KDMHOCADNGI;

	public const int DDFJJPDPMFG = 2;

	private uint GIPPPJHAECC;

	public const int PNDMAPBIPKN = 3;

	private uint BDMINIABLGH;

	public const int OPGLOHMMIII = 4;

	private bool PCOKJCMEKPM;

	public const int HOACFIIJANL = 5;

	private CKDAPIHINHK IFDIDKAAOJG;

	public const int BMDLKJMCBBP = 6;

	private uint ENDAHCENIBB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BPPCLCBFLJI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(174);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HHPLEHHLHJN
	{
		get
		{
			return KDMHOCADNGI;
		}
		set
		{
			KDMHOCADNGI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MGFFHPMFDKK
	{
		get
		{
			return GIPPPJHAECC;
		}
		set
		{
			GIPPPJHAECC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CCLPHCLEKND
	{
		get
		{
			return BDMINIABLGH;
		}
		set
		{
			BDMINIABLGH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool BDECDKOIEJO
	{
		get
		{
			return PCOKJCMEKPM;
		}
		set
		{
			PCOKJCMEKPM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CKDAPIHINHK MAAHNFPPCKM
	{
		get
		{
			return IFDIDKAAOJG;
		}
		set
		{
			IFDIDKAAOJG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NOHGJOLBDLP
	{
		get
		{
			return ENDAHCENIBB;
		}
		set
		{
			ENDAHCENIBB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HHPLEHHLHJN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHPLEHHLHJN);
		}
		if (MGFFHPMFDKK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGFFHPMFDKK);
		}
		if (CCLPHCLEKND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCLPHCLEKND);
		}
		if (BDECDKOIEJO)
		{
			num += 2;
		}
		if (MAAHNFPPCKM != CKDAPIHINHK.NoneNull)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MAAHNFPPCKM);
		}
		if (NOHGJOLBDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NOHGJOLBDLP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BPPCLCBFLJI Clone()
	{
		return new BPPCLCBFLJI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HHPLEHHLHJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HHPLEHHLHJN);
		}
		if (MGFFHPMFDKK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MGFFHPMFDKK);
		}
		if (CCLPHCLEKND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CCLPHCLEKND);
		}
		if (BDECDKOIEJO)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(BDECDKOIEJO);
		}
		if (MAAHNFPPCKM != CKDAPIHINHK.NoneNull)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)MAAHNFPPCKM);
		}
		if (NOHGJOLBDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NOHGJOLBDLP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BPPCLCBFLJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BPPCLCBFLJI()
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
	public bool Equals(BPPCLCBFLJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HHPLEHHLHJN != FAGMGGJEEDO.HHPLEHHLHJN)
		{
			return false;
		}
		if (MGFFHPMFDKK != FAGMGGJEEDO.MGFFHPMFDKK)
		{
			return false;
		}
		if (CCLPHCLEKND != FAGMGGJEEDO.CCLPHCLEKND)
		{
			return false;
		}
		if (BDECDKOIEJO != FAGMGGJEEDO.BDECDKOIEJO)
		{
			return false;
		}
		if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
		{
			return false;
		}
		if (NOHGJOLBDLP != FAGMGGJEEDO.NOHGJOLBDLP)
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
		if (HHPLEHHLHJN != 0)
		{
			num ^= HHPLEHHLHJN.GetHashCode();
		}
		if (MGFFHPMFDKK != 0)
		{
			num ^= MGFFHPMFDKK.GetHashCode();
		}
		if (CCLPHCLEKND != 0)
		{
			num ^= CCLPHCLEKND.GetHashCode();
		}
		if (BDECDKOIEJO)
		{
			num ^= BDECDKOIEJO.GetHashCode();
		}
		if (MAAHNFPPCKM != CKDAPIHINHK.NoneNull)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		if (NOHGJOLBDLP != 0)
		{
			num ^= NOHGJOLBDLP.GetHashCode();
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
	public void MergeFrom(BPPCLCBFLJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HHPLEHHLHJN != 0)
			{
				HHPLEHHLHJN = FAGMGGJEEDO.HHPLEHHLHJN;
			}
			if (FAGMGGJEEDO.MGFFHPMFDKK != 0)
			{
				MGFFHPMFDKK = FAGMGGJEEDO.MGFFHPMFDKK;
			}
			if (FAGMGGJEEDO.CCLPHCLEKND != 0)
			{
				CCLPHCLEKND = FAGMGGJEEDO.CCLPHCLEKND;
			}
			if (FAGMGGJEEDO.BDECDKOIEJO)
			{
				BDECDKOIEJO = FAGMGGJEEDO.BDECDKOIEJO;
			}
			if (FAGMGGJEEDO.MAAHNFPPCKM != CKDAPIHINHK.NoneNull)
			{
				MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
			}
			if (FAGMGGJEEDO.NOHGJOLBDLP != 0)
			{
				NOHGJOLBDLP = FAGMGGJEEDO.NOHGJOLBDLP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BPPCLCBFLJI(BPPCLCBFLJI FAGMGGJEEDO)
		: this()
	{
		KDMHOCADNGI = FAGMGGJEEDO.KDMHOCADNGI;
		GIPPPJHAECC = FAGMGGJEEDO.GIPPPJHAECC;
		BDMINIABLGH = FAGMGGJEEDO.BDMINIABLGH;
		PCOKJCMEKPM = FAGMGGJEEDO.PCOKJCMEKPM;
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		ENDAHCENIBB = FAGMGGJEEDO.ENDAHCENIBB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				HHPLEHHLHJN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MGFFHPMFDKK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CCLPHCLEKND = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BDECDKOIEJO = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				MAAHNFPPCKM = (CKDAPIHINHK)NJLELAOLJLP.ReadEnum();
				break;
			case 48u:
				NOHGJOLBDLP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
