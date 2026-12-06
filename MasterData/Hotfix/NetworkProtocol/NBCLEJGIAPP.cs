using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NBCLEJGIAPP : IMessage<NBCLEJGIAPP>, IMessage, IEquatable<NBCLEJGIAPP>, IDeepCloneable<NBCLEJGIAPP>, IBufferMessage
{
	private static readonly MessageParser<NBCLEJGIAPP> MMNJJHHIGGP = new MessageParser<NBCLEJGIAPP>(() => new NBCLEJGIAPP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MKIKFMOOHKM = 1;

	private CAEGLBFAMDG PKICACDCCIK;

	public const int NHODKBLNIAB = 2;

	private OJKEJHNPFEH BKIOPCGACNA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NBCLEJGIAPP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CAEGLBFAMDG JBGLLFEKJMH
	{
		get
		{
			return PKICACDCCIK;
		}
		set
		{
			PKICACDCCIK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJKEJHNPFEH CFAGEAGKLIM
	{
		get
		{
			return BKIOPCGACNA;
		}
		set
		{
			BKIOPCGACNA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NBCLEJGIAPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PKICACDCCIK != null)
		{
			if (PKICACDCCIK == null)
			{
				JBGLLFEKJMH = new CAEGLBFAMDG();
			}
			JBGLLFEKJMH.MergeFrom(FAGMGGJEEDO.JBGLLFEKJMH);
		}
		if (FAGMGGJEEDO.BKIOPCGACNA != null)
		{
			if (BKIOPCGACNA == null)
			{
				CFAGEAGKLIM = new OJKEJHNPFEH();
			}
			CFAGEAGKLIM.MergeFrom(FAGMGGJEEDO.CFAGEAGKLIM);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PKICACDCCIK != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(JBGLLFEKJMH);
		}
		if (BKIOPCGACNA != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(CFAGEAGKLIM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NBCLEJGIAPP(NBCLEJGIAPP FAGMGGJEEDO)
		: this()
	{
		PKICACDCCIK = ((FAGMGGJEEDO.PKICACDCCIK != null) ? FAGMGGJEEDO.PKICACDCCIK.Clone() : null);
		BKIOPCGACNA = ((FAGMGGJEEDO.BKIOPCGACNA != null) ? FAGMGGJEEDO.BKIOPCGACNA.Clone() : null);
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
				if (PKICACDCCIK == null)
				{
					JBGLLFEKJMH = new CAEGLBFAMDG();
				}
				NJLELAOLJLP.ReadMessage(JBGLLFEKJMH);
				break;
			case 18u:
				if (BKIOPCGACNA == null)
				{
					CFAGEAGKLIM = new OJKEJHNPFEH();
				}
				NJLELAOLJLP.ReadMessage(CFAGEAGKLIM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NBCLEJGIAPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(JBGLLFEKJMH, FAGMGGJEEDO.JBGLLFEKJMH))
		{
			return false;
		}
		if (!object.Equals(CFAGEAGKLIM, FAGMGGJEEDO.CFAGEAGKLIM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NBCLEJGIAPP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PKICACDCCIK != null)
		{
			num ^= JBGLLFEKJMH.GetHashCode();
		}
		if (BKIOPCGACNA != null)
		{
			num ^= CFAGEAGKLIM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBCLEJGIAPP Clone()
	{
		return new NBCLEJGIAPP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PKICACDCCIK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JBGLLFEKJMH);
		}
		if (BKIOPCGACNA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CFAGEAGKLIM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBCLEJGIAPP()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
