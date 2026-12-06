using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MHJENMPDLOM : IMessage<MHJENMPDLOM>, IMessage, IEquatable<MHJENMPDLOM>, IDeepCloneable<MHJENMPDLOM>, IBufferMessage
{
	private static readonly MessageParser<MHJENMPDLOM> MMNJJHHIGGP = new MessageParser<MHJENMPDLOM>(() => new MHJENMPDLOM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JJNNHNPLHLA = 1;

	private long ANKGGAPGFMG;

	public const int BEGBLHENJHM = 2;

	private long LOFIGDBOIND;

	public const int LGOJLECCMPJ = 3;

	private uint INCOHHFLCLH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MHJENMPDLOM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GLNBLEOKKKC.AJBGJDMNCDO.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long OLGAMPAGFCE
	{
		get
		{
			return ANKGGAPGFMG;
		}
		set
		{
			ANKGGAPGFMG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long AEBGIGLHENM
	{
		get
		{
			return LOFIGDBOIND;
		}
		set
		{
			LOFIGDBOIND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JPEMOBGHGEJ
	{
		get
		{
			return INCOHHFLCLH;
		}
		set
		{
			INCOHHFLCLH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OLGAMPAGFCE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLGAMPAGFCE);
		}
		if (AEBGIGLHENM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AEBGIGLHENM);
		}
		if (JPEMOBGHGEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPEMOBGHGEJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHJENMPDLOM()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OLGAMPAGFCE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(OLGAMPAGFCE);
		}
		if (AEBGIGLHENM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(AEBGIGLHENM);
		}
		if (JPEMOBGHGEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JPEMOBGHGEJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MHJENMPDLOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OLGAMPAGFCE != FAGMGGJEEDO.OLGAMPAGFCE)
		{
			return false;
		}
		if (AEBGIGLHENM != FAGMGGJEEDO.AEBGIGLHENM)
		{
			return false;
		}
		if (JPEMOBGHGEJ != FAGMGGJEEDO.JPEMOBGHGEJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MHJENMPDLOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OLGAMPAGFCE != 0L)
			{
				OLGAMPAGFCE = FAGMGGJEEDO.OLGAMPAGFCE;
			}
			if (FAGMGGJEEDO.AEBGIGLHENM != 0L)
			{
				AEBGIGLHENM = FAGMGGJEEDO.AEBGIGLHENM;
			}
			if (FAGMGGJEEDO.JPEMOBGHGEJ != 0)
			{
				JPEMOBGHGEJ = FAGMGGJEEDO.JPEMOBGHGEJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHJENMPDLOM Clone()
	{
		return new MHJENMPDLOM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHJENMPDLOM(MHJENMPDLOM FAGMGGJEEDO)
		: this()
	{
		ANKGGAPGFMG = FAGMGGJEEDO.ANKGGAPGFMG;
		LOFIGDBOIND = FAGMGGJEEDO.LOFIGDBOIND;
		INCOHHFLCLH = FAGMGGJEEDO.INCOHHFLCLH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				OLGAMPAGFCE = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				AEBGIGLHENM = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				JPEMOBGHGEJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OLGAMPAGFCE != 0L)
		{
			num ^= OLGAMPAGFCE.GetHashCode();
		}
		if (AEBGIGLHENM != 0L)
		{
			num ^= AEBGIGLHENM.GetHashCode();
		}
		if (JPEMOBGHGEJ != 0)
		{
			num ^= JPEMOBGHGEJ.GetHashCode();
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
		return Equals(FAGMGGJEEDO as MHJENMPDLOM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
