using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MAICNDALIJC : IMessage<MAICNDALIJC>, IMessage, IEquatable<MAICNDALIJC>, IDeepCloneable<MAICNDALIJC>, IBufferMessage
{
	private static readonly MessageParser<MAICNDALIJC> MMNJJHHIGGP = new MessageParser<MAICNDALIJC>(() => new MAICNDALIJC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NIPBDLMBGNN = 1;

	private ILLHJMBJLDK AIDKHLDOFDO;

	public const int LAGHFOFPBHO = 2;

	private HCOOHIHCDGI JHNPCKDPDJI;

	public const int DHHMHHOKDCP = 3;

	private int CNADDPJEPPD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MAICNDALIJC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(40);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILLHJMBJLDK JCAIGNJFKBG
	{
		get
		{
			return AIDKHLDOFDO;
		}
		set
		{
			AIDKHLDOFDO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HCOOHIHCDGI EEJGKHAFJLI
	{
		get
		{
			return JHNPCKDPDJI;
		}
		set
		{
			JHNPCKDPDJI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ENLKECGLDJF
	{
		get
		{
			return CNADDPJEPPD;
		}
		set
		{
			CNADDPJEPPD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MAICNDALIJC(MAICNDALIJC FAGMGGJEEDO)
		: this()
	{
		AIDKHLDOFDO = ((FAGMGGJEEDO.AIDKHLDOFDO != null) ? FAGMGGJEEDO.AIDKHLDOFDO.Clone() : null);
		JHNPCKDPDJI = ((FAGMGGJEEDO.JHNPCKDPDJI != null) ? FAGMGGJEEDO.JHNPCKDPDJI.Clone() : null);
		CNADDPJEPPD = FAGMGGJEEDO.CNADDPJEPPD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AIDKHLDOFDO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JCAIGNJFKBG);
		}
		if (JHNPCKDPDJI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EEJGKHAFJLI);
		}
		if (ENLKECGLDJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ENLKECGLDJF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MAICNDALIJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(JCAIGNJFKBG, FAGMGGJEEDO.JCAIGNJFKBG))
		{
			return false;
		}
		if (!object.Equals(EEJGKHAFJLI, FAGMGGJEEDO.EEJGKHAFJLI))
		{
			return false;
		}
		if (ENLKECGLDJF != FAGMGGJEEDO.ENLKECGLDJF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (AIDKHLDOFDO != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(JCAIGNJFKBG);
		}
		if (JHNPCKDPDJI != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(EEJGKHAFJLI);
		}
		if (ENLKECGLDJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(ENLKECGLDJF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MAICNDALIJC Clone()
	{
		return new MAICNDALIJC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MAICNDALIJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.AIDKHLDOFDO != null)
		{
			if (AIDKHLDOFDO == null)
			{
				JCAIGNJFKBG = new ILLHJMBJLDK();
			}
			JCAIGNJFKBG.MergeFrom(FAGMGGJEEDO.JCAIGNJFKBG);
		}
		if (FAGMGGJEEDO.JHNPCKDPDJI != null)
		{
			if (JHNPCKDPDJI == null)
			{
				EEJGKHAFJLI = new HCOOHIHCDGI();
			}
			EEJGKHAFJLI.MergeFrom(FAGMGGJEEDO.EEJGKHAFJLI);
		}
		if (FAGMGGJEEDO.ENLKECGLDJF != 0)
		{
			ENLKECGLDJF = FAGMGGJEEDO.ENLKECGLDJF;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MAICNDALIJC);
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
				if (AIDKHLDOFDO == null)
				{
					JCAIGNJFKBG = new ILLHJMBJLDK();
				}
				NJLELAOLJLP.ReadMessage(JCAIGNJFKBG);
				break;
			case 18u:
				if (JHNPCKDPDJI == null)
				{
					EEJGKHAFJLI = new HCOOHIHCDGI();
				}
				NJLELAOLJLP.ReadMessage(EEJGKHAFJLI);
				break;
			case 24u:
				ENLKECGLDJF = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MAICNDALIJC()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (AIDKHLDOFDO != null)
		{
			num ^= JCAIGNJFKBG.GetHashCode();
		}
		if (JHNPCKDPDJI != null)
		{
			num ^= EEJGKHAFJLI.GetHashCode();
		}
		if (ENLKECGLDJF != 0)
		{
			num ^= ENLKECGLDJF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
