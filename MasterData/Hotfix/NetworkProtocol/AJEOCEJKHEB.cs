using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AJEOCEJKHEB : IMessage<AJEOCEJKHEB>, IMessage, IEquatable<AJEOCEJKHEB>, IDeepCloneable<AJEOCEJKHEB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AJEOCEJKHEB> MMNJJHHIGGP = new MessageParser<AJEOCEJKHEB>(() => new AJEOCEJKHEB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NNKHCNFPIAN = 1;

	private uint EPOBJFCNDEF;

	public const int OOANKKAECCJ = 2;

	private EMNBFCMAIDN AKCEOIFPLMA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AJEOCEJKHEB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(26);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KJGPHDEPMHI
	{
		get
		{
			return EPOBJFCNDEF;
		}
		set
		{
			EPOBJFCNDEF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMNBFCMAIDN EHLIFPPFBJN
	{
		get
		{
			return AKCEOIFPLMA;
		}
		set
		{
			AKCEOIFPLMA = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 11526u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AJEOCEJKHEB(AJEOCEJKHEB FAGMGGJEEDO)
		: this()
	{
		EPOBJFCNDEF = FAGMGGJEEDO.EPOBJFCNDEF;
		AKCEOIFPLMA = ((FAGMGGJEEDO.AKCEOIFPLMA != null) ? FAGMGGJEEDO.AKCEOIFPLMA.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AJEOCEJKHEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KJGPHDEPMHI != 0)
		{
			KJGPHDEPMHI = FAGMGGJEEDO.KJGPHDEPMHI;
		}
		if (FAGMGGJEEDO.AKCEOIFPLMA != null)
		{
			if (AKCEOIFPLMA == null)
			{
				EHLIFPPFBJN = new EMNBFCMAIDN();
			}
			EHLIFPPFBJN.MergeFrom(FAGMGGJEEDO.EHLIFPPFBJN);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KJGPHDEPMHI != 0)
		{
			num ^= KJGPHDEPMHI.GetHashCode();
		}
		if (AKCEOIFPLMA != null)
		{
			num ^= EHLIFPPFBJN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AJEOCEJKHEB()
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
	public bool Equals(AJEOCEJKHEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KJGPHDEPMHI != FAGMGGJEEDO.KJGPHDEPMHI)
		{
			return false;
		}
		if (!object.Equals(EHLIFPPFBJN, FAGMGGJEEDO.EHLIFPPFBJN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AJEOCEJKHEB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KJGPHDEPMHI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJGPHDEPMHI);
		}
		if (AKCEOIFPLMA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EHLIFPPFBJN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AJEOCEJKHEB Clone()
	{
		return new AJEOCEJKHEB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KJGPHDEPMHI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KJGPHDEPMHI);
		}
		if (AKCEOIFPLMA != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(EHLIFPPFBJN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				KJGPHDEPMHI = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (AKCEOIFPLMA == null)
				{
					EHLIFPPFBJN = new EMNBFCMAIDN();
				}
				NJLELAOLJLP.ReadMessage(EHLIFPPFBJN);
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
