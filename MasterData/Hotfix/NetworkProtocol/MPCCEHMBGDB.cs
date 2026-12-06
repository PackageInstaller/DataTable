using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MPCCEHMBGDB : IMessage<MPCCEHMBGDB>, IMessage, IEquatable<MPCCEHMBGDB>, IDeepCloneable<MPCCEHMBGDB>, IBufferMessage
{
	private static readonly MessageParser<MPCCEHMBGDB> MMNJJHHIGGP = new MessageParser<MPCCEHMBGDB>(() => new MPCCEHMBGDB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JLBEINLJPOI = 1;

	private MMFMKLDOEPC JEPCCKIDBON;

	public const int EAAMPMGPGLN = 2;

	private CKIMDOPKABF DJBBEEONMAE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MPCCEHMBGDB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MMFMKLDOEPC GAELCJAFNJJ
	{
		get
		{
			return JEPCCKIDBON;
		}
		set
		{
			JEPCCKIDBON = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CKIMDOPKABF ELEGFKCHFLH
	{
		get
		{
			return DJBBEEONMAE;
		}
		set
		{
			DJBBEEONMAE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MPCCEHMBGDB FAGMGGJEEDO)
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
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MPCCEHMBGDB(MPCCEHMBGDB FAGMGGJEEDO)
		: this()
	{
		JEPCCKIDBON = ((FAGMGGJEEDO.JEPCCKIDBON != null) ? FAGMGGJEEDO.JEPCCKIDBON.Clone() : null);
		DJBBEEONMAE = ((FAGMGGJEEDO.DJBBEEONMAE != null) ? FAGMGGJEEDO.DJBBEEONMAE.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MPCCEHMBGDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JEPCCKIDBON != null)
		{
			if (JEPCCKIDBON == null)
			{
				GAELCJAFNJJ = new MMFMKLDOEPC();
			}
			GAELCJAFNJJ.MergeFrom(FAGMGGJEEDO.GAELCJAFNJJ);
		}
		if (FAGMGGJEEDO.DJBBEEONMAE != null)
		{
			if (DJBBEEONMAE == null)
			{
				ELEGFKCHFLH = new CKIMDOPKABF();
			}
			ELEGFKCHFLH.MergeFrom(FAGMGGJEEDO.ELEGFKCHFLH);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MPCCEHMBGDB()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JEPCCKIDBON != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(GAELCJAFNJJ);
		}
		if (DJBBEEONMAE != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ELEGFKCHFLH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MPCCEHMBGDB Clone()
	{
		return new MPCCEHMBGDB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JEPCCKIDBON != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GAELCJAFNJJ);
		}
		if (DJBBEEONMAE != null)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MPCCEHMBGDB);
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
				if (JEPCCKIDBON == null)
				{
					GAELCJAFNJJ = new MMFMKLDOEPC();
				}
				NJLELAOLJLP.ReadMessage(GAELCJAFNJJ);
				break;
			case 18u:
				if (DJBBEEONMAE == null)
				{
					ELEGFKCHFLH = new CKIMDOPKABF();
				}
				NJLELAOLJLP.ReadMessage(ELEGFKCHFLH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JEPCCKIDBON != null)
		{
			num ^= GAELCJAFNJJ.GetHashCode();
		}
		if (DJBBEEONMAE != null)
		{
			num ^= ELEGFKCHFLH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
