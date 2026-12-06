using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BFNINMDGFLE : IMessage<BFNINMDGFLE>, IMessage, IEquatable<BFNINMDGFLE>, IDeepCloneable<BFNINMDGFLE>, IBufferMessage
{
	public enum BNKOOOGNKIE
	{
		None,
		Random,
		BattleCommand
	}

	private static readonly MessageParser<BFNINMDGFLE> MMNJJHHIGGP = new MessageParser<BFNINMDGFLE>(() => new BFNINMDGFLE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PJBPJMPBJGL = 1;

	public const int CPPMPGMJMDA = 2;

	private object ADCPJPLDBEE;

	private BNKOOOGNKIE FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BFNINMDGFLE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PONJBOOJEOA HPDKHEDKEFP
	{
		get
		{
			if (FMJKOJJGBMA != BNKOOOGNKIE.Random)
			{
				return null;
			}
			return (PONJBOOJEOA)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BNKOOOGNKIE.Random : BNKOOOGNKIE.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MOGOBNBKANE HHAMDAPJONP
	{
		get
		{
			if (FMJKOJJGBMA != BNKOOOGNKIE.BattleCommand)
			{
				return null;
			}
			return (MOGOBNBKANE)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BNKOOOGNKIE.BattleCommand : BNKOOOGNKIE.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNKOOOGNKIE OCBKOKIHDOB => FMJKOJJGBMA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BFNINMDGFLE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(HPDKHEDKEFP, FAGMGGJEEDO.HPDKHEDKEFP))
		{
			return false;
		}
		if (!object.Equals(HHAMDAPJONP, FAGMGGJEEDO.HHAMDAPJONP))
		{
			return false;
		}
		if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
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
			{
				PONJBOOJEOA pONJBOOJEOA = new PONJBOOJEOA();
				if (FMJKOJJGBMA == BNKOOOGNKIE.Random)
				{
					pONJBOOJEOA.MergeFrom(HPDKHEDKEFP);
				}
				NJLELAOLJLP.ReadMessage(pONJBOOJEOA);
				HPDKHEDKEFP = pONJBOOJEOA;
				break;
			}
			case 18u:
			{
				MOGOBNBKANE mOGOBNBKANE = new MOGOBNBKANE();
				if (FMJKOJJGBMA == BNKOOOGNKIE.BattleCommand)
				{
					mOGOBNBKANE.MergeFrom(HHAMDAPJONP);
				}
				NJLELAOLJLP.ReadMessage(mOGOBNBKANE);
				HHAMDAPJONP = mOGOBNBKANE;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FMJKOJJGBMA == BNKOOOGNKIE.Random)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(HPDKHEDKEFP);
		}
		if (FMJKOJJGBMA == BNKOOOGNKIE.BattleCommand)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HHAMDAPJONP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BFNINMDGFLE Clone()
	{
		return new BFNINMDGFLE(this);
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
		if (FMJKOJJGBMA == BNKOOOGNKIE.Random)
		{
			num ^= HPDKHEDKEFP.GetHashCode();
		}
		if (FMJKOJJGBMA == BNKOOOGNKIE.BattleCommand)
		{
			num ^= HHAMDAPJONP.GetHashCode();
		}
		num ^= (int)FMJKOJJGBMA;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BFNINMDGFLE(BFNINMDGFLE FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case BNKOOOGNKIE.Random:
			HPDKHEDKEFP = FAGMGGJEEDO.HPDKHEDKEFP.Clone();
			break;
		case BNKOOOGNKIE.BattleCommand:
			HHAMDAPJONP = FAGMGGJEEDO.HHAMDAPJONP.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FMJKOJJGBMA == BNKOOOGNKIE.Random)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HPDKHEDKEFP);
		}
		if (FMJKOJJGBMA == BNKOOOGNKIE.BattleCommand)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HHAMDAPJONP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BFNINMDGFLE()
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
	public void MergeFrom(BFNINMDGFLE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case BNKOOOGNKIE.Random:
			if (HPDKHEDKEFP == null)
			{
				HPDKHEDKEFP = new PONJBOOJEOA();
			}
			HPDKHEDKEFP.MergeFrom(FAGMGGJEEDO.HPDKHEDKEFP);
			break;
		case BNKOOOGNKIE.BattleCommand:
			if (HHAMDAPJONP == null)
			{
				HHAMDAPJONP = new MOGOBNBKANE();
			}
			HHAMDAPJONP.MergeFrom(FAGMGGJEEDO.HHAMDAPJONP);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = BNKOOOGNKIE.None;
		ADCPJPLDBEE = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BFNINMDGFLE);
	}
}
