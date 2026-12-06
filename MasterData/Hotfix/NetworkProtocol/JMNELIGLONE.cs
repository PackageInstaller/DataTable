using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JMNELIGLONE : IMessage<JMNELIGLONE>, IMessage, IEquatable<JMNELIGLONE>, IDeepCloneable<JMNELIGLONE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JMNELIGLONE> MMNJJHHIGGP = new MessageParser<JMNELIGLONE>(() => new JMNELIGLONE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DLDOAGBLGDG = 1;

	private uint OKOKLBPBCDD;

	public const int KMEKHIJCFFI = 2;

	private MPIJAONDIEH CFBKIGCEBBL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JMNELIGLONE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(249);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FELJPPCKCLO
	{
		get
		{
			return OKOKLBPBCDD;
		}
		set
		{
			OKOKLBPBCDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MPIJAONDIEH BJLHMOBMAMJ
	{
		get
		{
			return CFBKIGCEBBL;
		}
		set
		{
			CFBKIGCEBBL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JMNELIGLONE()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMNELIGLONE(JMNELIGLONE FAGMGGJEEDO)
		: this()
	{
		OKOKLBPBCDD = FAGMGGJEEDO.OKOKLBPBCDD;
		CFBKIGCEBBL = ((FAGMGGJEEDO.CFBKIGCEBBL != null) ? FAGMGGJEEDO.CFBKIGCEBBL.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMNELIGLONE Clone()
	{
		return new JMNELIGLONE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JMNELIGLONE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FELJPPCKCLO != 0)
		{
			FELJPPCKCLO = FAGMGGJEEDO.FELJPPCKCLO;
		}
		if (FAGMGGJEEDO.CFBKIGCEBBL != null)
		{
			if (CFBKIGCEBBL == null)
			{
				BJLHMOBMAMJ = new MPIJAONDIEH();
			}
			BJLHMOBMAMJ.MergeFrom(FAGMGGJEEDO.BJLHMOBMAMJ);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JMNELIGLONE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 29056u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FELJPPCKCLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FELJPPCKCLO);
		}
		if (CFBKIGCEBBL != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BJLHMOBMAMJ);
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
		if (FELJPPCKCLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FELJPPCKCLO);
		}
		if (CFBKIGCEBBL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BJLHMOBMAMJ);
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
		if (FELJPPCKCLO != 0)
		{
			num ^= FELJPPCKCLO.GetHashCode();
		}
		if (CFBKIGCEBBL != null)
		{
			num ^= BJLHMOBMAMJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JMNELIGLONE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FELJPPCKCLO != FAGMGGJEEDO.FELJPPCKCLO)
		{
			return false;
		}
		if (!object.Equals(BJLHMOBMAMJ, FAGMGGJEEDO.BJLHMOBMAMJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				FELJPPCKCLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (CFBKIGCEBBL == null)
				{
					BJLHMOBMAMJ = new MPIJAONDIEH();
				}
				NJLELAOLJLP.ReadMessage(BJLHMOBMAMJ);
				break;
			}
		}
	}
}
