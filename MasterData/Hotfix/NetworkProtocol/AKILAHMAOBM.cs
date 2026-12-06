using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AKILAHMAOBM : IMessage<AKILAHMAOBM>, IMessage, IEquatable<AKILAHMAOBM>, IDeepCloneable<AKILAHMAOBM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AKILAHMAOBM> MMNJJHHIGGP = new MessageParser<AKILAHMAOBM>(() => new AKILAHMAOBM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PLIADJGEFJC = 1;

	private JNDFKOPLJAE NBNAALCLFHN;

	public const int AFPKANKKIJC = 2;

	private bool BOKGIILJJNA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AKILAHMAOBM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(48);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNDFKOPLJAE OMOPNANKOLE
	{
		get
		{
			return NBNAALCLFHN;
		}
		set
		{
			NBNAALCLFHN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ENGADFKMDHK
	{
		get
		{
			return BOKGIILJJNA;
		}
		set
		{
			BOKGIILJJNA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 10460u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NBNAALCLFHN != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(OMOPNANKOLE);
		}
		if (ENGADFKMDHK)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(ENGADFKMDHK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKILAHMAOBM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NBNAALCLFHN != null)
		{
			num ^= OMOPNANKOLE.GetHashCode();
		}
		if (ENGADFKMDHK)
		{
			num ^= ENGADFKMDHK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AKILAHMAOBM Clone()
	{
		return new AKILAHMAOBM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AKILAHMAOBM()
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
	public AKILAHMAOBM(AKILAHMAOBM FAGMGGJEEDO)
		: this()
	{
		NBNAALCLFHN = ((FAGMGGJEEDO.NBNAALCLFHN != null) ? FAGMGGJEEDO.NBNAALCLFHN.Clone() : null);
		BOKGIILJJNA = FAGMGGJEEDO.BOKGIILJJNA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AKILAHMAOBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NBNAALCLFHN != null)
		{
			if (NBNAALCLFHN == null)
			{
				OMOPNANKOLE = new JNDFKOPLJAE();
			}
			OMOPNANKOLE.MergeFrom(FAGMGGJEEDO.OMOPNANKOLE);
		}
		if (FAGMGGJEEDO.ENGADFKMDHK)
		{
			ENGADFKMDHK = FAGMGGJEEDO.ENGADFKMDHK;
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
			case 10u:
				if (NBNAALCLFHN == null)
				{
					OMOPNANKOLE = new JNDFKOPLJAE();
				}
				NJLELAOLJLP.ReadMessage(OMOPNANKOLE);
				break;
			case 16u:
				ENGADFKMDHK = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NBNAALCLFHN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMOPNANKOLE);
		}
		if (ENGADFKMDHK)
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
	public bool Equals(AKILAHMAOBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(OMOPNANKOLE, FAGMGGJEEDO.OMOPNANKOLE))
		{
			return false;
		}
		if (ENGADFKMDHK != FAGMGGJEEDO.ENGADFKMDHK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
