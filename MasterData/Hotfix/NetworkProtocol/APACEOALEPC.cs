using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class APACEOALEPC : IMessage<APACEOALEPC>, IMessage, IEquatable<APACEOALEPC>, IDeepCloneable<APACEOALEPC>, IBufferMessage
{
	private static readonly MessageParser<APACEOALEPC> MMNJJHHIGGP = new MessageParser<APACEOALEPC>(() => new APACEOALEPC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KGAPDNNELLH = 1;

	private uint OGAHMFHPCEC;

	public const int NFFKLFNKNMN = 2;

	private ulong CFKNGNGLEOK;

	public const int HAHGEEOFMJN = 3;

	private uint MODPFBAOKHN;

	public const int OPGLOHMMIII = 4;

	private bool PCOKJCMEKPM;

	public const int HOACFIIJANL = 5;

	private CKDAPIHINHK IFDIDKAAOJG;

	public const int BMDLKJMCBBP = 6;

	private uint ENDAHCENIBB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<APACEOALEPC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(51);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GKPFKAGLMBB
	{
		get
		{
			return OGAHMFHPCEC;
		}
		set
		{
			OGAHMFHPCEC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong LMCEFIBOBLK
	{
		get
		{
			return CFKNGNGLEOK;
		}
		set
		{
			CFKNGNGLEOK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BLBEMIFADIN
	{
		get
		{
			return MODPFBAOKHN;
		}
		set
		{
			MODPFBAOKHN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APACEOALEPC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GKPFKAGLMBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKPFKAGLMBB);
		}
		if (LMCEFIBOBLK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(LMCEFIBOBLK);
		}
		if (BLBEMIFADIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLBEMIFADIN);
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
	public APACEOALEPC(APACEOALEPC FAGMGGJEEDO)
		: this()
	{
		OGAHMFHPCEC = FAGMGGJEEDO.OGAHMFHPCEC;
		CFKNGNGLEOK = FAGMGGJEEDO.CFKNGNGLEOK;
		MODPFBAOKHN = FAGMGGJEEDO.MODPFBAOKHN;
		PCOKJCMEKPM = FAGMGGJEEDO.PCOKJCMEKPM;
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		ENDAHCENIBB = FAGMGGJEEDO.ENDAHCENIBB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public APACEOALEPC()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(APACEOALEPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GKPFKAGLMBB != 0)
			{
				GKPFKAGLMBB = FAGMGGJEEDO.GKPFKAGLMBB;
			}
			if (FAGMGGJEEDO.LMCEFIBOBLK != 0L)
			{
				LMCEFIBOBLK = FAGMGGJEEDO.LMCEFIBOBLK;
			}
			if (FAGMGGJEEDO.BLBEMIFADIN != 0)
			{
				BLBEMIFADIN = FAGMGGJEEDO.BLBEMIFADIN;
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
	public bool Equals(APACEOALEPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GKPFKAGLMBB != FAGMGGJEEDO.GKPFKAGLMBB)
		{
			return false;
		}
		if (LMCEFIBOBLK != FAGMGGJEEDO.LMCEFIBOBLK)
		{
			return false;
		}
		if (BLBEMIFADIN != FAGMGGJEEDO.BLBEMIFADIN)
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
		if (GKPFKAGLMBB != 0)
		{
			num ^= GKPFKAGLMBB.GetHashCode();
		}
		if (LMCEFIBOBLK != 0L)
		{
			num ^= LMCEFIBOBLK.GetHashCode();
		}
		if (BLBEMIFADIN != 0)
		{
			num ^= BLBEMIFADIN.GetHashCode();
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
				GKPFKAGLMBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LMCEFIBOBLK = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				BLBEMIFADIN = NJLELAOLJLP.ReadUInt32();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public APACEOALEPC Clone()
	{
		return new APACEOALEPC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GKPFKAGLMBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GKPFKAGLMBB);
		}
		if (LMCEFIBOBLK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(LMCEFIBOBLK);
		}
		if (BLBEMIFADIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BLBEMIFADIN);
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
}
