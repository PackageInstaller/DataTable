using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EMEFCJJMCAL : IMessage<EMEFCJJMCAL>, IMessage, IEquatable<EMEFCJJMCAL>, IDeepCloneable<EMEFCJJMCAL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EMEFCJJMCAL> MMNJJHHIGGP = new MessageParser<EMEFCJJMCAL>(() => new EMEFCJJMCAL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BLLLGBFDLHI = 1;

	private EPILKPFIIHM JNNABPFEAJK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EMEFCJJMCAL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(55);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EPILKPFIIHM CKFFBGOHEDF
	{
		get
		{
			return JNNABPFEAJK;
		}
		set
		{
			JNNABPFEAJK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JNNABPFEAJK != null)
		{
			num ^= CKFFBGOHEDF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EMEFCJJMCAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JNNABPFEAJK != null)
		{
			if (JNNABPFEAJK == null)
			{
				CKFFBGOHEDF = new EPILKPFIIHM();
			}
			CKFFBGOHEDF.MergeFrom(FAGMGGJEEDO.CKFFBGOHEDF);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JNNABPFEAJK != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(CKFFBGOHEDF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EMEFCJJMCAL Clone()
	{
		return new EMEFCJJMCAL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMEFCJJMCAL(EMEFCJJMCAL FAGMGGJEEDO)
		: this()
	{
		JNNABPFEAJK = ((FAGMGGJEEDO.JNNABPFEAJK != null) ? FAGMGGJEEDO.JNNABPFEAJK.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JNNABPFEAJK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CKFFBGOHEDF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 11196u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMEFCJJMCAL()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
			if (JNNABPFEAJK == null)
			{
				CKFFBGOHEDF = new EPILKPFIIHM();
			}
			NJLELAOLJLP.ReadMessage(CKFFBGOHEDF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EMEFCJJMCAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(CKFFBGOHEDF, FAGMGGJEEDO.CKFFBGOHEDF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EMEFCJJMCAL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
