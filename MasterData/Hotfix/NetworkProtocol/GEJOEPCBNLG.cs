using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GEJOEPCBNLG : IMessage<GEJOEPCBNLG>, IMessage, IEquatable<GEJOEPCBNLG>, IDeepCloneable<GEJOEPCBNLG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GEJOEPCBNLG> MMNJJHHIGGP = new MessageParser<GEJOEPCBNLG>(() => new GEJOEPCBNLG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GJMPNNHOGHD = 1;

	private BALMLACNNLJ OOOMMMNLEPJ;

	public const int EGBJCDFMHGB = 2;

	private DKBLEJMPCPE PNILCIBEBOB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GEJOEPCBNLG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ChatChannelReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BALMLACNNLJ BLAKAMDOOPG
	{
		get
		{
			return OOOMMMNLEPJ;
		}
		set
		{
			OOOMMMNLEPJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DKBLEJMPCPE NHEALLGIAOD
	{
		get
		{
			return PNILCIBEBOB;
		}
		set
		{
			PNILCIBEBOB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GEJOEPCBNLG);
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
			case 10u:
				if (OOOMMMNLEPJ == null)
				{
					BLAKAMDOOPG = new BALMLACNNLJ();
				}
				NJLELAOLJLP.ReadMessage(BLAKAMDOOPG);
				break;
			case 18u:
				if (PNILCIBEBOB == null)
				{
					NHEALLGIAOD = new DKBLEJMPCPE();
				}
				NJLELAOLJLP.ReadMessage(NHEALLGIAOD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GEJOEPCBNLG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(BLAKAMDOOPG, FAGMGGJEEDO.BLAKAMDOOPG))
		{
			return false;
		}
		if (!object.Equals(NHEALLGIAOD, FAGMGGJEEDO.NHEALLGIAOD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OOOMMMNLEPJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BLAKAMDOOPG);
		}
		if (PNILCIBEBOB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NHEALLGIAOD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 11723u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OOOMMMNLEPJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(BLAKAMDOOPG);
		}
		if (PNILCIBEBOB != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NHEALLGIAOD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GEJOEPCBNLG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OOOMMMNLEPJ != null)
		{
			if (OOOMMMNLEPJ == null)
			{
				BLAKAMDOOPG = new BALMLACNNLJ();
			}
			BLAKAMDOOPG.MergeFrom(FAGMGGJEEDO.BLAKAMDOOPG);
		}
		if (FAGMGGJEEDO.PNILCIBEBOB != null)
		{
			if (PNILCIBEBOB == null)
			{
				NHEALLGIAOD = new DKBLEJMPCPE();
			}
			NHEALLGIAOD.MergeFrom(FAGMGGJEEDO.NHEALLGIAOD);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OOOMMMNLEPJ != null)
		{
			num ^= BLAKAMDOOPG.GetHashCode();
		}
		if (PNILCIBEBOB != null)
		{
			num ^= NHEALLGIAOD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GEJOEPCBNLG Clone()
	{
		return new GEJOEPCBNLG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GEJOEPCBNLG()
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
	public GEJOEPCBNLG(GEJOEPCBNLG FAGMGGJEEDO)
		: this()
	{
		OOOMMMNLEPJ = ((FAGMGGJEEDO.OOOMMMNLEPJ != null) ? FAGMGGJEEDO.OOOMMMNLEPJ.Clone() : null);
		PNILCIBEBOB = ((FAGMGGJEEDO.PNILCIBEBOB != null) ? FAGMGGJEEDO.PNILCIBEBOB.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
