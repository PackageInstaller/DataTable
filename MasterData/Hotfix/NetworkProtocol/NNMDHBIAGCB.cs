using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NNMDHBIAGCB : IMessage<NNMDHBIAGCB>, IMessage, IEquatable<NNMDHBIAGCB>, IDeepCloneable<NNMDHBIAGCB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NNMDHBIAGCB> MMNJJHHIGGP = new MessageParser<NNMDHBIAGCB>(() => new NNMDHBIAGCB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int ACAKDIKPJJF = 2;

	private LHPPKDFDOLP NGABGFMPJPG;

	public const int PJKHKCCNGBE = 3;

	private bool KBFAIOKAEOK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NNMDHBIAGCB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarV2Reflection.Descriptor.MessageTypes.get_Item(27);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHPPKDFDOLP CKLBPDAHMPO
	{
		get
		{
			return NGABGFMPJPG;
		}
		set
		{
			NGABGFMPJPG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FPJOMMCDKLE
	{
		get
		{
			return KBFAIOKAEOK;
		}
		set
		{
			KBFAIOKAEOK = value;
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
	public NNMDHBIAGCB(NNMDHBIAGCB FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		NGABGFMPJPG = ((FAGMGGJEEDO.NGABGFMPJPG != null) ? FAGMGGJEEDO.NGABGFMPJPG.Clone() : null);
		KBFAIOKAEOK = FAGMGGJEEDO.KBFAIOKAEOK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		if (NGABGFMPJPG != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(CKLBPDAHMPO);
		}
		if (FPJOMMCDKLE)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(FPJOMMCDKLE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			case 8u:
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (NGABGFMPJPG == null)
				{
					CKLBPDAHMPO = new LHPPKDFDOLP();
				}
				NJLELAOLJLP.ReadMessage(CKLBPDAHMPO);
				break;
			case 24u:
				FPJOMMCDKLE = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		if (NGABGFMPJPG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CKLBPDAHMPO);
		}
		if (FPJOMMCDKLE)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NNMDHBIAGCB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
		{
			LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
		}
		if (FAGMGGJEEDO.NGABGFMPJPG != null)
		{
			if (NGABGFMPJPG == null)
			{
				CKLBPDAHMPO = new LHPPKDFDOLP();
			}
			CKLBPDAHMPO.MergeFrom(FAGMGGJEEDO.CKLBPDAHMPO);
		}
		if (FAGMGGJEEDO.FPJOMMCDKLE)
		{
			FPJOMMCDKLE = FAGMGGJEEDO.FPJOMMCDKLE;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		if (NGABGFMPJPG != null)
		{
			num ^= CKLBPDAHMPO.GetHashCode();
		}
		if (FPJOMMCDKLE)
		{
			num ^= FPJOMMCDKLE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NNMDHBIAGCB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (!object.Equals(CKLBPDAHMPO, FAGMGGJEEDO.CKLBPDAHMPO))
		{
			return false;
		}
		if (FPJOMMCDKLE != FAGMGGJEEDO.FPJOMMCDKLE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NNMDHBIAGCB Clone()
	{
		return new NNMDHBIAGCB(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 22090u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NNMDHBIAGCB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NNMDHBIAGCB()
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
}
