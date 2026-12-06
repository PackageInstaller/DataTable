using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HJOALBHOCPA : IMessage<HJOALBHOCPA>, IMessage, IEquatable<HJOALBHOCPA>, IDeepCloneable<HJOALBHOCPA>, IBufferMessage
{
	private static readonly MessageParser<HJOALBHOCPA> MMNJJHHIGGP = new MessageParser<HJOALBHOCPA>(() => new HJOALBHOCPA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MBKDANLEPDK = 1;

	private uint GCMIOPOCHGH;

	public const int LHOOJMDLAOH = 2;

	private GODMBHJLDDM FKKHLOBNPJF;

	public const int NIBJAJHGAAL = 3;

	private CIGDMMBMJKG GPPOHKNBACD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HJOALBHOCPA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public HJOALBHOCPA()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HJOALBHOCPA);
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (FKKHLOBNPJF == null)
				{
					LCKPJBPHNOJ = new GODMBHJLDDM();
				}
				NJLELAOLJLP.ReadMessage(LCKPJBPHNOJ);
				break;
			case 26u:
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
	public bool Equals(HJOALBHOCPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJOALBHOCPA Clone()
	{
		return new HJOALBHOCPA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HJOALBHOCPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (FKKHLOBNPJF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LCKPJBPHNOJ);
		}
		if (GPPOHKNBACD != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(FJJNIGNNCBJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJOALBHOCPA(HJOALBHOCPA FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		FKKHLOBNPJF = ((FAGMGGJEEDO.FKKHLOBNPJF != null) ? FAGMGGJEEDO.FKKHLOBNPJF.Clone() : null);
		GPPOHKNBACD = ((FAGMGGJEEDO.GPPOHKNBACD != null) ? FAGMGGJEEDO.GPPOHKNBACD.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
