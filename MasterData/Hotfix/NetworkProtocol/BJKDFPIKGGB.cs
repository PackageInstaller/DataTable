using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BJKDFPIKGGB : IMessage<BJKDFPIKGGB>, IMessage, IEquatable<BJKDFPIKGGB>, IDeepCloneable<BJKDFPIKGGB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BJKDFPIKGGB> MMNJJHHIGGP = new MessageParser<BJKDFPIKGGB>(() => new BJKDFPIKGGB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FDKHLMIMDFN = 1;

	private ulong KNMOEHPGIFE;

	public const int AOIKEMMAKNH = 2;

	private EPLKCCAFIED.PECCMABEDCK.CLKMKFDIKEE DDLCFCKKAKP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BJKDFPIKGGB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => AsyncPvpReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EPLKCCAFIED.PECCMABEDCK.CLKMKFDIKEE NDKIIECELIC
	{
		get
		{
			return DDLCFCKKAKP;
		}
		set
		{
			DDLCFCKKAKP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIGNAOPNOIE != 0L)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (DDLCFCKKAKP != null)
		{
			num ^= NDKIIECELIC.GetHashCode();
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
		if (NIGNAOPNOIE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(NIGNAOPNOIE);
		}
		if (DDLCFCKKAKP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NDKIIECELIC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BJKDFPIKGGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0L)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.DDLCFCKKAKP != null)
		{
			if (DDLCFCKKAKP == null)
			{
				NDKIIECELIC = new EPLKCCAFIED.PECCMABEDCK.CLKMKFDIKEE();
			}
			NDKIIECELIC.MergeFrom(FAGMGGJEEDO.NDKIIECELIC);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJKDFPIKGGB(BJKDFPIKGGB FAGMGGJEEDO)
		: this()
	{
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		DDLCFCKKAKP = ((FAGMGGJEEDO.DDLCFCKKAKP != null) ? FAGMGGJEEDO.DDLCFCKKAKP.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NIGNAOPNOIE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(NIGNAOPNOIE);
		}
		if (DDLCFCKKAKP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NDKIIECELIC);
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
	public bool Equals(BJKDFPIKGGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (!object.Equals(NDKIIECELIC, FAGMGGJEEDO.NDKIIECELIC))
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJKDFPIKGGB()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BJKDFPIKGGB);
	}

	public uint KGGCAEPMFHB()
	{
		return 22951u;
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				if (DDLCFCKKAKP == null)
				{
					NDKIIECELIC = new EPLKCCAFIED.PECCMABEDCK.CLKMKFDIKEE();
				}
				NJLELAOLJLP.ReadMessage(NDKIIECELIC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BJKDFPIKGGB Clone()
	{
		return new BJKDFPIKGGB(this);
	}
}
