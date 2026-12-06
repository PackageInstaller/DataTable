using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FLLNEIMKAJA : IMessage<FLLNEIMKAJA>, IMessage, IEquatable<FLLNEIMKAJA>, IDeepCloneable<FLLNEIMKAJA>, IBufferMessage
{
	public enum MFMBBGNKJKA
	{
		None,
		NrtPvpBrief,
		HighLvPvpBrief
	}

	private static readonly MessageParser<FLLNEIMKAJA> MMNJJHHIGGP = new MessageParser<FLLNEIMKAJA>(() => new FLLNEIMKAJA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JLBEINLJPOI = 1;

	public const int EAAMPMGPGLN = 2;

	private object EILHJAMMFBF;

	private MFMBBGNKJKA IJKOHBADJIE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FLLNEIMKAJA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MMFMKLDOEPC GAELCJAFNJJ
	{
		get
		{
			if (IJKOHBADJIE != MFMBBGNKJKA.NrtPvpBrief)
			{
				return null;
			}
			return (MMFMKLDOEPC)EILHJAMMFBF;
		}
		set
		{
			EILHJAMMFBF = value;
			IJKOHBADJIE = ((value != null) ? MFMBBGNKJKA.NrtPvpBrief : MFMBBGNKJKA.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CKIMDOPKABF ELEGFKCHFLH
	{
		get
		{
			if (IJKOHBADJIE != MFMBBGNKJKA.HighLvPvpBrief)
			{
				return null;
			}
			return (CKIMDOPKABF)EILHJAMMFBF;
		}
		set
		{
			EILHJAMMFBF = value;
			IJKOHBADJIE = ((value != null) ? MFMBBGNKJKA.HighLvPvpBrief : MFMBBGNKJKA.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MFMBBGNKJKA EBJOGGBDCOH => IJKOHBADJIE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FLLNEIMKAJA()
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
				MMFMKLDOEPC mMFMKLDOEPC = new MMFMKLDOEPC();
				if (IJKOHBADJIE == MFMBBGNKJKA.NrtPvpBrief)
				{
					mMFMKLDOEPC.MergeFrom(GAELCJAFNJJ);
				}
				NJLELAOLJLP.ReadMessage(mMFMKLDOEPC);
				GAELCJAFNJJ = mMFMKLDOEPC;
				break;
			}
			case 18u:
			{
				CKIMDOPKABF cKIMDOPKABF = new CKIMDOPKABF();
				if (IJKOHBADJIE == MFMBBGNKJKA.HighLvPvpBrief)
				{
					cKIMDOPKABF.MergeFrom(ELEGFKCHFLH);
				}
				NJLELAOLJLP.ReadMessage(cKIMDOPKABF);
				ELEGFKCHFLH = cKIMDOPKABF;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FLLNEIMKAJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(GAELCJAFNJJ, FAGMGGJEEDO.GAELCJAFNJJ))
		{
			return false;
		}
		if (!object.Equals(ELEGFKCHFLH, FAGMGGJEEDO.ELEGFKCHFLH))
		{
			return false;
		}
		if (EBJOGGBDCOH != FAGMGGJEEDO.EBJOGGBDCOH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FLLNEIMKAJA Clone()
	{
		return new FLLNEIMKAJA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void LLNJPLFHBFN()
	{
		IJKOHBADJIE = MFMBBGNKJKA.None;
		EILHJAMMFBF = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IJKOHBADJIE == MFMBBGNKJKA.NrtPvpBrief)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(GAELCJAFNJJ);
		}
		if (IJKOHBADJIE == MFMBBGNKJKA.HighLvPvpBrief)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ELEGFKCHFLH);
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
		if (IJKOHBADJIE == MFMBBGNKJKA.NrtPvpBrief)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GAELCJAFNJJ);
		}
		if (IJKOHBADJIE == MFMBBGNKJKA.HighLvPvpBrief)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ELEGFKCHFLH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FLLNEIMKAJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.EBJOGGBDCOH)
		{
		case MFMBBGNKJKA.NrtPvpBrief:
			if (GAELCJAFNJJ == null)
			{
				GAELCJAFNJJ = new MMFMKLDOEPC();
			}
			GAELCJAFNJJ.MergeFrom(FAGMGGJEEDO.GAELCJAFNJJ);
			break;
		case MFMBBGNKJKA.HighLvPvpBrief:
			if (ELEGFKCHFLH == null)
			{
				ELEGFKCHFLH = new CKIMDOPKABF();
			}
			ELEGFKCHFLH.MergeFrom(FAGMGGJEEDO.ELEGFKCHFLH);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FLLNEIMKAJA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FLLNEIMKAJA(FLLNEIMKAJA FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.EBJOGGBDCOH)
		{
		case MFMBBGNKJKA.NrtPvpBrief:
			GAELCJAFNJJ = FAGMGGJEEDO.GAELCJAFNJJ.Clone();
			break;
		case MFMBBGNKJKA.HighLvPvpBrief:
			ELEGFKCHFLH = FAGMGGJEEDO.ELEGFKCHFLH.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (IJKOHBADJIE == MFMBBGNKJKA.NrtPvpBrief)
		{
			num ^= GAELCJAFNJJ.GetHashCode();
		}
		if (IJKOHBADJIE == MFMBBGNKJKA.HighLvPvpBrief)
		{
			num ^= ELEGFKCHFLH.GetHashCode();
		}
		num ^= (int)IJKOHBADJIE;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
