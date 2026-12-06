using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GHCBKGMPAIJ : IMessage<GHCBKGMPAIJ>, IMessage, IEquatable<GHCBKGMPAIJ>, IDeepCloneable<GHCBKGMPAIJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GHCBKGMPAIJ> MMNJJHHIGGP = new MessageParser<GHCBKGMPAIJ>(() => new GHCBKGMPAIJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OAAFKDNHGLJ = 1;

	private CONCICJNLAD MFDJAPCJGPJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GHCBKGMPAIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CONCICJNLAD GHBMOGLGNPK
	{
		get
		{
			return MFDJAPCJGPJ;
		}
		set
		{
			MFDJAPCJGPJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GHCBKGMPAIJ(GHCBKGMPAIJ FAGMGGJEEDO)
		: this()
	{
		MFDJAPCJGPJ = ((FAGMGGJEEDO.MFDJAPCJGPJ != null) ? FAGMGGJEEDO.MFDJAPCJGPJ.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GHCBKGMPAIJ()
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
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				continue;
			}
			if (MFDJAPCJGPJ == null)
			{
				GHBMOGLGNPK = new CONCICJNLAD();
			}
			NJLELAOLJLP.ReadMessage(GHBMOGLGNPK);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 11521u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GHCBKGMPAIJ Clone()
	{
		return new GHCBKGMPAIJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MFDJAPCJGPJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(GHBMOGLGNPK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHCBKGMPAIJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MFDJAPCJGPJ != null)
		{
			num ^= GHBMOGLGNPK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GHCBKGMPAIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(GHBMOGLGNPK, FAGMGGJEEDO.GHBMOGLGNPK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MFDJAPCJGPJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GHBMOGLGNPK);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GHCBKGMPAIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MFDJAPCJGPJ != null)
		{
			if (MFDJAPCJGPJ == null)
			{
				GHBMOGLGNPK = new CONCICJNLAD();
			}
			GHBMOGLGNPK.MergeFrom(FAGMGGJEEDO.GHBMOGLGNPK);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
