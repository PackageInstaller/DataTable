using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NADFLOMKIBN : IMessage<NADFLOMKIBN>, IMessage, IEquatable<NADFLOMKIBN>, IDeepCloneable<NADFLOMKIBN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NADFLOMKIBN> MMNJJHHIGGP = new MessageParser<NADFLOMKIBN>(() => new NADFLOMKIBN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CDNMMGIIDPC = 1;

	private DOINJOFPEKI ABNBNGJELJJ;

	public const int BBBBKOCOPFN = 2;

	private EKOEKCAODMP MEOPLFMEKGE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NADFLOMKIBN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DOINJOFPEKI IMNMKKMKADP
	{
		get
		{
			return ABNBNGJELJJ;
		}
		set
		{
			ABNBNGJELJJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKOEKCAODMP JEJCMIEDHAP
	{
		get
		{
			return MEOPLFMEKGE;
		}
		set
		{
			MEOPLFMEKGE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NADFLOMKIBN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(IMNMKKMKADP, FAGMGGJEEDO.IMNMKKMKADP))
		{
			return false;
		}
		if (JEJCMIEDHAP != FAGMGGJEEDO.JEJCMIEDHAP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 26061u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NADFLOMKIBN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NADFLOMKIBN()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ABNBNGJELJJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(IMNMKKMKADP);
		}
		if (JEJCMIEDHAP != EKOEKCAODMP.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)JEJCMIEDHAP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ABNBNGJELJJ != null)
		{
			num ^= IMNMKKMKADP.GetHashCode();
		}
		if (JEJCMIEDHAP != EKOEKCAODMP.None)
		{
			num ^= JEJCMIEDHAP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ABNBNGJELJJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IMNMKKMKADP);
		}
		if (JEJCMIEDHAP != EKOEKCAODMP.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JEJCMIEDHAP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NADFLOMKIBN Clone()
	{
		return new NADFLOMKIBN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NADFLOMKIBN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ABNBNGJELJJ != null)
		{
			if (ABNBNGJELJJ == null)
			{
				IMNMKKMKADP = new DOINJOFPEKI();
			}
			IMNMKKMKADP.MergeFrom(FAGMGGJEEDO.IMNMKKMKADP);
		}
		if (FAGMGGJEEDO.JEJCMIEDHAP != EKOEKCAODMP.None)
		{
			JEJCMIEDHAP = FAGMGGJEEDO.JEJCMIEDHAP;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NADFLOMKIBN(NADFLOMKIBN FAGMGGJEEDO)
		: this()
	{
		ABNBNGJELJJ = ((FAGMGGJEEDO.ABNBNGJELJJ != null) ? FAGMGGJEEDO.ABNBNGJELJJ.Clone() : null);
		MEOPLFMEKGE = FAGMGGJEEDO.MEOPLFMEKGE;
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
			case 10u:
				if (ABNBNGJELJJ == null)
				{
					IMNMKKMKADP = new DOINJOFPEKI();
				}
				NJLELAOLJLP.ReadMessage(IMNMKKMKADP);
				break;
			case 16u:
				JEJCMIEDHAP = (EKOEKCAODMP)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}
}
