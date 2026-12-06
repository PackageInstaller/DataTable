using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PEDNIDHPHNE : IMessage<PEDNIDHPHNE>, IMessage, IEquatable<PEDNIDHPHNE>, IDeepCloneable<PEDNIDHPHNE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PEDNIDHPHNE> MMNJJHHIGGP = new MessageParser<PEDNIDHPHNE>(() => new PEDNIDHPHNE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NKGBMAPMLFG = 1;

	private long HJJLLCMDBBH;

	public const int CIDEGMKMANF = 2;

	private bool PKOMBPCMKGN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PEDNIDHPHNE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(212);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long FEBELJIIFMC
	{
		get
		{
			return HJJLLCMDBBH;
		}
		set
		{
			HJJLLCMDBBH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool PADJHECFOCO
	{
		get
		{
			return PKOMBPCMKGN;
		}
		set
		{
			PKOMBPCMKGN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FEBELJIIFMC != 0L)
		{
			num ^= FEBELJIIFMC.GetHashCode();
		}
		if (PADJHECFOCO)
		{
			num ^= PADJHECFOCO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PEDNIDHPHNE Clone()
	{
		return new PEDNIDHPHNE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FEBELJIIFMC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(FEBELJIIFMC);
		}
		if (PADJHECFOCO)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(PADJHECFOCO);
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
		if (FEBELJIIFMC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FEBELJIIFMC);
		}
		if (PADJHECFOCO)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 29283u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PEDNIDHPHNE()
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
	public PEDNIDHPHNE(PEDNIDHPHNE FAGMGGJEEDO)
		: this()
	{
		HJJLLCMDBBH = FAGMGGJEEDO.HJJLLCMDBBH;
		PKOMBPCMKGN = FAGMGGJEEDO.PKOMBPCMKGN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEDNIDHPHNE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PEDNIDHPHNE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FEBELJIIFMC != 0L)
			{
				FEBELJIIFMC = FAGMGGJEEDO.FEBELJIIFMC;
			}
			if (FAGMGGJEEDO.PADJHECFOCO)
			{
				PADJHECFOCO = FAGMGGJEEDO.PADJHECFOCO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
			case 8u:
				FEBELJIIFMC = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				PADJHECFOCO = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PEDNIDHPHNE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FEBELJIIFMC != FAGMGGJEEDO.FEBELJIIFMC)
		{
			return false;
		}
		if (PADJHECFOCO != FAGMGGJEEDO.PADJHECFOCO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
