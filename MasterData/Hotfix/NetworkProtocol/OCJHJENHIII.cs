using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OCJHJENHIII : IMessage<OCJHJENHIII>, IMessage, IEquatable<OCJHJENHIII>, IDeepCloneable<OCJHJENHIII>, IBufferMessage
{
	private static readonly MessageParser<OCJHJENHIII> MMNJJHHIGGP = new MessageParser<OCJHJENHIII>(() => new OCJHJENHIII());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LHOOJMDLAOH = 1;

	private GODMBHJLDDM FKKHLOBNPJF;

	public const int NIBJAJHGAAL = 2;

	private CIGDMMBMJKG GPPOHKNBACD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OCJHJENHIII> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GODMBHJLDDM LCKPJBPHNOJ
	{
		get
		{
			return FKKHLOBNPJF;
		}
		set
		{
			FKKHLOBNPJF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CIGDMMBMJKG FJJNIGNNCBJ
	{
		get
		{
			return GPPOHKNBACD;
		}
		set
		{
			GPPOHKNBACD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OCJHJENHIII);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OCJHJENHIII Clone()
	{
		return new OCJHJENHIII(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OCJHJENHIII FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(LCKPJBPHNOJ, FAGMGGJEEDO.LCKPJBPHNOJ))
		{
			return false;
		}
		if (!object.Equals(FJJNIGNNCBJ, FAGMGGJEEDO.FJJNIGNNCBJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (FKKHLOBNPJF == null)
				{
					LCKPJBPHNOJ = new GODMBHJLDDM();
				}
				NJLELAOLJLP.ReadMessage(LCKPJBPHNOJ);
				break;
			case 18u:
				if (GPPOHKNBACD == null)
				{
					FJJNIGNNCBJ = new CIGDMMBMJKG();
				}
				NJLELAOLJLP.ReadMessage(FJJNIGNNCBJ);
				break;
			}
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
	public OCJHJENHIII(OCJHJENHIII FAGMGGJEEDO)
		: this()
	{
		FKKHLOBNPJF = ((FAGMGGJEEDO.FKKHLOBNPJF != null) ? FAGMGGJEEDO.FKKHLOBNPJF.Clone() : null);
		GPPOHKNBACD = ((FAGMGGJEEDO.GPPOHKNBACD != null) ? FAGMGGJEEDO.GPPOHKNBACD.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OCJHJENHIII()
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
		if (FKKHLOBNPJF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LCKPJBPHNOJ);
		}
		if (GPPOHKNBACD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FJJNIGNNCBJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FKKHLOBNPJF != null)
		{
			num ^= LCKPJBPHNOJ.GetHashCode();
		}
		if (GPPOHKNBACD != null)
		{
			num ^= FJJNIGNNCBJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FKKHLOBNPJF != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(LCKPJBPHNOJ);
		}
		if (GPPOHKNBACD != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(FJJNIGNNCBJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OCJHJENHIII FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FKKHLOBNPJF != null)
		{
			if (FKKHLOBNPJF == null)
			{
				LCKPJBPHNOJ = new GODMBHJLDDM();
			}
			LCKPJBPHNOJ.MergeFrom(FAGMGGJEEDO.LCKPJBPHNOJ);
		}
		if (FAGMGGJEEDO.GPPOHKNBACD != null)
		{
			if (GPPOHKNBACD == null)
			{
				FJJNIGNNCBJ = new CIGDMMBMJKG();
			}
			FJJNIGNNCBJ.MergeFrom(FAGMGGJEEDO.FJJNIGNNCBJ);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
