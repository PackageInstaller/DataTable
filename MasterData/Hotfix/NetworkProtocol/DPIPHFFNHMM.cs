using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DPIPHFFNHMM : IMessage<DPIPHFFNHMM>, IMessage, IEquatable<DPIPHFFNHMM>, IDeepCloneable<DPIPHFFNHMM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DPIPHFFNHMM> MMNJJHHIGGP = new MessageParser<DPIPHFFNHMM>(() => new DPIPHFFNHMM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EIOEEPJIAOI = 1;

	private uint HPLLEPEKMHB;

	public const int CCAGHMFNJHP = 2;

	private uint FEMBJDFMEPH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DPIPHFFNHMM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => CounterReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DMIOBCMDCGG
	{
		get
		{
			return HPLLEPEKMHB;
		}
		set
		{
			HPLLEPEKMHB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HCJPPENCLFB
	{
		get
		{
			return FEMBJDFMEPH;
		}
		set
		{
			FEMBJDFMEPH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DPIPHFFNHMM Clone()
	{
		return new DPIPHFFNHMM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DPIPHFFNHMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DMIOBCMDCGG != FAGMGGJEEDO.DMIOBCMDCGG)
		{
			return false;
		}
		if (HCJPPENCLFB != FAGMGGJEEDO.HCJPPENCLFB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DPIPHFFNHMM()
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
	public int CalculateSize()
	{
		int num = 0;
		if (DMIOBCMDCGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMIOBCMDCGG);
		}
		if (HCJPPENCLFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HCJPPENCLFB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DMIOBCMDCGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DMIOBCMDCGG);
		}
		if (HCJPPENCLFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HCJPPENCLFB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 20064u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DPIPHFFNHMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DMIOBCMDCGG != 0)
			{
				DMIOBCMDCGG = FAGMGGJEEDO.DMIOBCMDCGG;
			}
			if (FAGMGGJEEDO.HCJPPENCLFB != 0)
			{
				HCJPPENCLFB = FAGMGGJEEDO.HCJPPENCLFB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DMIOBCMDCGG != 0)
		{
			num ^= DMIOBCMDCGG.GetHashCode();
		}
		if (HCJPPENCLFB != 0)
		{
			num ^= HCJPPENCLFB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
		return Equals(FAGMGGJEEDO as DPIPHFFNHMM);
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
				DMIOBCMDCGG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HCJPPENCLFB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DPIPHFFNHMM(DPIPHFFNHMM FAGMGGJEEDO)
		: this()
	{
		HPLLEPEKMHB = FAGMGGJEEDO.HPLLEPEKMHB;
		FEMBJDFMEPH = FAGMGGJEEDO.FEMBJDFMEPH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
