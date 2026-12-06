using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DFFOPCHHMHG : IMessage<DFFOPCHHMHG>, IMessage, IEquatable<DFFOPCHHMHG>, IDeepCloneable<DFFOPCHHMHG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DFFOPCHHMHG> MMNJJHHIGGP = new MessageParser<DFFOPCHHMHG>(() => new DFFOPCHHMHG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KDPNLDDMEFA = 4;

	private uint JDJIENLCKFK;

	public const int MFELPFGPLHK = 3;

	private HPPHKKKPFKF NCJLPOHNFNA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DFFOPCHHMHG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GAOKALKJIPG
	{
		get
		{
			return JDJIENLCKFK;
		}
		set
		{
			JDJIENLCKFK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HPPHKKKPFKF CHJJOPECNMG
	{
		get
		{
			return NCJLPOHNFNA;
		}
		set
		{
			NCJLPOHNFNA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GAOKALKJIPG != 0)
		{
			num ^= GAOKALKJIPG.GetHashCode();
		}
		if (NCJLPOHNFNA != null)
		{
			num ^= CHJJOPECNMG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GAOKALKJIPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GAOKALKJIPG);
		}
		if (NCJLPOHNFNA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CHJJOPECNMG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFFOPCHHMHG()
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

	public uint KGGCAEPMFHB()
	{
		return 21202u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NCJLPOHNFNA != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CHJJOPECNMG);
		}
		if (GAOKALKJIPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GAOKALKJIPG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DFFOPCHHMHG(DFFOPCHHMHG FAGMGGJEEDO)
		: this()
	{
		JDJIENLCKFK = FAGMGGJEEDO.JDJIENLCKFK;
		NCJLPOHNFNA = ((FAGMGGJEEDO.NCJLPOHNFNA != null) ? FAGMGGJEEDO.NCJLPOHNFNA.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFFOPCHHMHG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DFFOPCHHMHG Clone()
	{
		return new DFFOPCHHMHG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DFFOPCHHMHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GAOKALKJIPG != FAGMGGJEEDO.GAOKALKJIPG)
		{
			return false;
		}
		if (!object.Equals(CHJJOPECNMG, FAGMGGJEEDO.CHJJOPECNMG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DFFOPCHHMHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GAOKALKJIPG != 0)
		{
			GAOKALKJIPG = FAGMGGJEEDO.GAOKALKJIPG;
		}
		if (FAGMGGJEEDO.NCJLPOHNFNA != null)
		{
			if (NCJLPOHNFNA == null)
			{
				CHJJOPECNMG = new HPPHKKKPFKF();
			}
			CHJJOPECNMG.MergeFrom(FAGMGGJEEDO.CHJJOPECNMG);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 26u:
				if (NCJLPOHNFNA == null)
				{
					CHJJOPECNMG = new HPPHKKKPFKF();
				}
				NJLELAOLJLP.ReadMessage(CHJJOPECNMG);
				break;
			case 32u:
				GAOKALKJIPG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
