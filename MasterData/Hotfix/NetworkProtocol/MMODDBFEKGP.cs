using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MMODDBFEKGP : IMessage<MMODDBFEKGP>, IMessage, IEquatable<MMODDBFEKGP>, IDeepCloneable<MMODDBFEKGP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MMODDBFEKGP> MMNJJHHIGGP = new MessageParser<MMODDBFEKGP>(() => new MMODDBFEKGP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BOGOBLIEHNH = 1;

	private JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC IIJNKJNAEBA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MMODDBFEKGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RichmanReflection.Descriptor.MessageTypes.get_Item(10);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC IPDLJHFJDII
	{
		get
		{
			return IIJNKJNAEBA;
		}
		set
		{
			IIJNKJNAEBA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MMODDBFEKGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IIJNKJNAEBA != null)
		{
			if (IIJNKJNAEBA == null)
			{
				IPDLJHFJDII = new JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC();
			}
			IPDLJHFJDII.MergeFrom(FAGMGGJEEDO.IPDLJHFJDII);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IIJNKJNAEBA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IPDLJHFJDII);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			if (IIJNKJNAEBA == null)
			{
				IPDLJHFJDII = new JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC();
			}
			NJLELAOLJLP.ReadMessage(IPDLJHFJDII);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IIJNKJNAEBA != null)
		{
			num ^= IPDLJHFJDII.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MMODDBFEKGP(MMODDBFEKGP FAGMGGJEEDO)
		: this()
	{
		IIJNKJNAEBA = ((FAGMGGJEEDO.IIJNKJNAEBA != null) ? FAGMGGJEEDO.IIJNKJNAEBA.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 23010u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MMODDBFEKGP()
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
		if (IIJNKJNAEBA != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(IPDLJHFJDII);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MMODDBFEKGP Clone()
	{
		return new MMODDBFEKGP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MMODDBFEKGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(IPDLJHFJDII, FAGMGGJEEDO.IPDLJHFJDII))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MMODDBFEKGP);
	}
}
