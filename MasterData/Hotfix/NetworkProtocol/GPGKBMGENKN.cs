using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class GPGKBMGENKN : IMessage<GPGKBMGENKN>, IMessage, IEquatable<GPGKBMGENKN>, IDeepCloneable<GPGKBMGENKN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GPGKBMGENKN> MMNJJHHIGGP = new MessageParser<GPGKBMGENKN>(() => new GPGKBMGENKN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HNGNJJIGGMM = 1;

	private HJKODLFMCMM HHNGGACLBDM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GPGKBMGENKN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DungeonReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HJKODLFMCMM PDAFKCDKCPM
	{
		get
		{
			return HHNGGACLBDM;
		}
		set
		{
			HHNGGACLBDM = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 22203u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GPGKBMGENKN Clone()
	{
		return new GPGKBMGENKN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HHNGGACLBDM != null)
		{
			num ^= PDAFKCDKCPM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HHNGGACLBDM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PDAFKCDKCPM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HHNGGACLBDM != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(PDAFKCDKCPM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GPGKBMGENKN()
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
	public GPGKBMGENKN(GPGKBMGENKN FAGMGGJEEDO)
		: this()
	{
		HHNGGACLBDM = ((FAGMGGJEEDO.HHNGGACLBDM != null) ? FAGMGGJEEDO.HHNGGACLBDM.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GPGKBMGENKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(PDAFKCDKCPM, FAGMGGJEEDO.PDAFKCDKCPM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			if (HHNGGACLBDM == null)
			{
				PDAFKCDKCPM = new HJKODLFMCMM();
			}
			NJLELAOLJLP.ReadMessage(PDAFKCDKCPM);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GPGKBMGENKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HHNGGACLBDM != null)
		{
			if (HHNGGACLBDM == null)
			{
				PDAFKCDKCPM = new HJKODLFMCMM();
			}
			PDAFKCDKCPM.MergeFrom(FAGMGGJEEDO.PDAFKCDKCPM);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GPGKBMGENKN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
