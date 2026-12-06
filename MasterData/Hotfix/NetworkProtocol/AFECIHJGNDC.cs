using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AFECIHJGNDC : IMessage<AFECIHJGNDC>, IMessage, IEquatable<AFECIHJGNDC>, IDeepCloneable<AFECIHJGNDC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AFECIHJGNDC> MMNJJHHIGGP = new MessageParser<AFECIHJGNDC>(() => new AFECIHJGNDC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GOBMJIAIIHE = 2;

	private ILPCPGIGEDM HPIAPCHABKF;

	public const int OOHOCNOFPLP = 3;

	private JFODBBADNMB FPGOOIIDMAK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AFECIHJGNDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public ILPCPGIGEDM HCNBMBCLDMO
	{
		get
		{
			return HPIAPCHABKF;
		}
		set
		{
			HPIAPCHABKF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JFODBBADNMB JJGHENLFGGN
	{
		get
		{
			return FPGOOIIDMAK;
		}
		set
		{
			FPGOOIIDMAK = value;
		}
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
			case 18u:
				if (HPIAPCHABKF == null)
				{
					HCNBMBCLDMO = new ILPCPGIGEDM();
				}
				NJLELAOLJLP.ReadMessage(HCNBMBCLDMO);
				break;
			case 26u:
				if (FPGOOIIDMAK == null)
				{
					JJGHENLFGGN = new JFODBBADNMB();
				}
				NJLELAOLJLP.ReadMessage(JJGHENLFGGN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFECIHJGNDC()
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
		if (HPIAPCHABKF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HCNBMBCLDMO);
		}
		if (FPGOOIIDMAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(JJGHENLFGGN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HPIAPCHABKF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HCNBMBCLDMO);
		}
		if (FPGOOIIDMAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JJGHENLFGGN);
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
		if (HPIAPCHABKF != null)
		{
			num ^= HCNBMBCLDMO.GetHashCode();
		}
		if (FPGOOIIDMAK != null)
		{
			num ^= JJGHENLFGGN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFECIHJGNDC(AFECIHJGNDC FAGMGGJEEDO)
		: this()
	{
		HPIAPCHABKF = ((FAGMGGJEEDO.HPIAPCHABKF != null) ? FAGMGGJEEDO.HPIAPCHABKF.Clone() : null);
		FPGOOIIDMAK = ((FAGMGGJEEDO.FPGOOIIDMAK != null) ? FAGMGGJEEDO.FPGOOIIDMAK.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AFECIHJGNDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HPIAPCHABKF != null)
		{
			if (HPIAPCHABKF == null)
			{
				HCNBMBCLDMO = new ILPCPGIGEDM();
			}
			HCNBMBCLDMO.MergeFrom(FAGMGGJEEDO.HCNBMBCLDMO);
		}
		if (FAGMGGJEEDO.FPGOOIIDMAK != null)
		{
			if (FPGOOIIDMAK == null)
			{
				JJGHENLFGGN = new JFODBBADNMB();
			}
			JJGHENLFGGN.MergeFrom(FAGMGGJEEDO.JJGHENLFGGN);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 21201u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AFECIHJGNDC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AFECIHJGNDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(HCNBMBCLDMO, FAGMGGJEEDO.HCNBMBCLDMO))
		{
			return false;
		}
		if (!object.Equals(JJGHENLFGGN, FAGMGGJEEDO.JJGHENLFGGN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFECIHJGNDC Clone()
	{
		return new AFECIHJGNDC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
