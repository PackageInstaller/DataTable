using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MLOILAHJBKM : IMessage<MLOILAHJBKM>, IMessage, IEquatable<MLOILAHJBKM>, IDeepCloneable<MLOILAHJBKM>, IBufferMessage
{
	private static readonly MessageParser<MLOILAHJBKM> MMNJJHHIGGP = new MessageParser<MLOILAHJBKM>(() => new MLOILAHJBKM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NBOOAHDCEKD = 1;

	private long EHCKIMFKAOK;

	public const int JAIBFCOMBDA = 2;

	private LOFHGBGKOJO KLLMADFFEKB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MLOILAHJBKM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GLNBLEOKKKC.AJBGJDMNCDO.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long HBLLANIANHO
	{
		get
		{
			return EHCKIMFKAOK;
		}
		set
		{
			EHCKIMFKAOK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LOFHGBGKOJO KEDKDBNFCJF
	{
		get
		{
			return KLLMADFFEKB;
		}
		set
		{
			KLLMADFFEKB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MLOILAHJBKM Clone()
	{
		return new MLOILAHJBKM(this);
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
			case 8u:
				HBLLANIANHO = NJLELAOLJLP.ReadInt64();
				break;
			case 18u:
				if (KLLMADFFEKB == null)
				{
					KEDKDBNFCJF = new LOFHGBGKOJO();
				}
				NJLELAOLJLP.ReadMessage(KEDKDBNFCJF);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HBLLANIANHO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HBLLANIANHO);
		}
		if (KLLMADFFEKB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KEDKDBNFCJF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MLOILAHJBKM()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HBLLANIANHO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(HBLLANIANHO);
		}
		if (KLLMADFFEKB != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(KEDKDBNFCJF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MLOILAHJBKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HBLLANIANHO != FAGMGGJEEDO.HBLLANIANHO)
		{
			return false;
		}
		if (!object.Equals(KEDKDBNFCJF, FAGMGGJEEDO.KEDKDBNFCJF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MLOILAHJBKM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MLOILAHJBKM(MLOILAHJBKM FAGMGGJEEDO)
		: this()
	{
		EHCKIMFKAOK = FAGMGGJEEDO.EHCKIMFKAOK;
		KLLMADFFEKB = ((FAGMGGJEEDO.KLLMADFFEKB != null) ? FAGMGGJEEDO.KLLMADFFEKB.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HBLLANIANHO != 0L)
		{
			num ^= HBLLANIANHO.GetHashCode();
		}
		if (KLLMADFFEKB != null)
		{
			num ^= KEDKDBNFCJF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public void MergeFrom(MLOILAHJBKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HBLLANIANHO != 0L)
		{
			HBLLANIANHO = FAGMGGJEEDO.HBLLANIANHO;
		}
		if (FAGMGGJEEDO.KLLMADFFEKB != null)
		{
			if (KLLMADFFEKB == null)
			{
				KEDKDBNFCJF = new LOFHGBGKOJO();
			}
			KEDKDBNFCJF.MergeFrom(FAGMGGJEEDO.KEDKDBNFCJF);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
