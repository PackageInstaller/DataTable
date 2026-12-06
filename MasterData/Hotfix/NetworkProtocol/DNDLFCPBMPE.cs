using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DNDLFCPBMPE : IMessage<DNDLFCPBMPE>, IMessage, IEquatable<DNDLFCPBMPE>, IDeepCloneable<DNDLFCPBMPE>, IBufferMessage, DJNHOCIIBMF
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class ECDKLBDEPND
	{
		public enum CPNPGNJHMDM
		{
			[OriginalName("Null")]
			Null,
			[OriginalName("Enable")]
			Enable,
			[OriginalName("Disable")]
			Disable
		}
	}

	private static readonly MessageParser<DNDLFCPBMPE> MMNJJHHIGGP = new MessageParser<DNDLFCPBMPE>(() => new DNDLFCPBMPE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JKDIFLCEFCE = 1;

	private PGAKLIGGILP AJCAOLCPKLJ;

	public const int CIFFLHNHEMG = 2;

	private ECDKLBDEPND.CPNPGNJHMDM LFPGPOLJKHH;

	public const int HKDGDFGDDNP = 3;

	private KLEEELOBOAA NOGOFIHBMNO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DNDLFCPBMPE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(83);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PGAKLIGGILP BDFOCHGIHLA
	{
		get
		{
			return AJCAOLCPKLJ;
		}
		set
		{
			AJCAOLCPKLJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ECDKLBDEPND.CPNPGNJHMDM MHIFIHGPNOO
	{
		get
		{
			return LFPGPOLJKHH;
		}
		set
		{
			LFPGPOLJKHH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLEEELOBOAA ACDBIDFPPPC
	{
		get
		{
			return NOGOFIHBMNO;
		}
		set
		{
			NOGOFIHBMNO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DNDLFCPBMPE(DNDLFCPBMPE FAGMGGJEEDO)
		: this()
	{
		AJCAOLCPKLJ = ((FAGMGGJEEDO.AJCAOLCPKLJ != null) ? FAGMGGJEEDO.AJCAOLCPKLJ.Clone() : null);
		LFPGPOLJKHH = FAGMGGJEEDO.LFPGPOLJKHH;
		NOGOFIHBMNO = ((FAGMGGJEEDO.NOGOFIHBMNO != null) ? FAGMGGJEEDO.NOGOFIHBMNO.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (AJCAOLCPKLJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BDFOCHGIHLA);
		}
		if (MHIFIHGPNOO != ECDKLBDEPND.CPNPGNJHMDM.Null)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MHIFIHGPNOO);
		}
		if (NOGOFIHBMNO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ACDBIDFPPPC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNDLFCPBMPE Clone()
	{
		return new DNDLFCPBMPE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DNDLFCPBMPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(BDFOCHGIHLA, FAGMGGJEEDO.BDFOCHGIHLA))
		{
			return false;
		}
		if (MHIFIHGPNOO != FAGMGGJEEDO.MHIFIHGPNOO)
		{
			return false;
		}
		if (!object.Equals(ACDBIDFPPPC, FAGMGGJEEDO.ACDBIDFPPPC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNDLFCPBMPE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DNDLFCPBMPE()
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
				if (AJCAOLCPKLJ == null)
				{
					BDFOCHGIHLA = new PGAKLIGGILP();
				}
				NJLELAOLJLP.ReadMessage(BDFOCHGIHLA);
				break;
			case 16u:
				MHIFIHGPNOO = (ECDKLBDEPND.CPNPGNJHMDM)NJLELAOLJLP.ReadEnum();
				break;
			case 26u:
				if (NOGOFIHBMNO == null)
				{
					ACDBIDFPPPC = new KLEEELOBOAA();
				}
				NJLELAOLJLP.ReadMessage(ACDBIDFPPPC);
				break;
			}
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (AJCAOLCPKLJ != null)
		{
			num ^= BDFOCHGIHLA.GetHashCode();
		}
		if (MHIFIHGPNOO != ECDKLBDEPND.CPNPGNJHMDM.Null)
		{
			num ^= MHIFIHGPNOO.GetHashCode();
		}
		if (NOGOFIHBMNO != null)
		{
			num ^= ACDBIDFPPPC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 20029u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DNDLFCPBMPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.AJCAOLCPKLJ != null)
		{
			if (AJCAOLCPKLJ == null)
			{
				BDFOCHGIHLA = new PGAKLIGGILP();
			}
			BDFOCHGIHLA.MergeFrom(FAGMGGJEEDO.BDFOCHGIHLA);
		}
		if (FAGMGGJEEDO.MHIFIHGPNOO != ECDKLBDEPND.CPNPGNJHMDM.Null)
		{
			MHIFIHGPNOO = FAGMGGJEEDO.MHIFIHGPNOO;
		}
		if (FAGMGGJEEDO.NOGOFIHBMNO != null)
		{
			if (NOGOFIHBMNO == null)
			{
				ACDBIDFPPPC = new KLEEELOBOAA();
			}
			ACDBIDFPPPC.MergeFrom(FAGMGGJEEDO.ACDBIDFPPPC);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (AJCAOLCPKLJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(BDFOCHGIHLA);
		}
		if (MHIFIHGPNOO != ECDKLBDEPND.CPNPGNJHMDM.Null)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)MHIFIHGPNOO);
		}
		if (NOGOFIHBMNO != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(ACDBIDFPPPC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
