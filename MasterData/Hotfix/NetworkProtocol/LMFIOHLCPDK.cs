using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LMFIOHLCPDK : IMessage<LMFIOHLCPDK>, IMessage, IEquatable<LMFIOHLCPDK>, IDeepCloneable<LMFIOHLCPDK>, IBufferMessage
{
	private static readonly MessageParser<LMFIOHLCPDK> MMNJJHHIGGP = new MessageParser<LMFIOHLCPDK>(() => new LMFIOHLCPDK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JKCEAGIHEEE = 1;

	private long DLKMCFMOJNJ;

	public const int CCEBEPDAEJE = 2;

	private int HPEJMLMBCNF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LMFIOHLCPDK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(20);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FCHKCIFICEJ
	{
		get
		{
			return DLKMCFMOJNJ;
		}
		set
		{
			DLKMCFMOJNJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int AKDAELLJHIL
	{
		get
		{
			return HPEJMLMBCNF;
		}
		set
		{
			HPEJMLMBCNF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LMFIOHLCPDK Clone()
	{
		return new LMFIOHLCPDK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LMFIOHLCPDK(LMFIOHLCPDK FAGMGGJEEDO)
		: this()
	{
		DLKMCFMOJNJ = FAGMGGJEEDO.DLKMCFMOJNJ;
		HPEJMLMBCNF = FAGMGGJEEDO.HPEJMLMBCNF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LMFIOHLCPDK()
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
				FCHKCIFICEJ = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				AKDAELLJHIL = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMFIOHLCPDK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LMFIOHLCPDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FCHKCIFICEJ != 0L)
			{
				FCHKCIFICEJ = FAGMGGJEEDO.FCHKCIFICEJ;
			}
			if (FAGMGGJEEDO.AKDAELLJHIL != 0)
			{
				AKDAELLJHIL = FAGMGGJEEDO.AKDAELLJHIL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FCHKCIFICEJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FCHKCIFICEJ);
		}
		if (AKDAELLJHIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AKDAELLJHIL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FCHKCIFICEJ != 0L)
		{
			num ^= FCHKCIFICEJ.GetHashCode();
		}
		if (AKDAELLJHIL != 0)
		{
			num ^= AKDAELLJHIL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FCHKCIFICEJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(FCHKCIFICEJ);
		}
		if (AKDAELLJHIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(AKDAELLJHIL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LMFIOHLCPDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FCHKCIFICEJ != FAGMGGJEEDO.FCHKCIFICEJ)
		{
			return false;
		}
		if (AKDAELLJHIL != FAGMGGJEEDO.AKDAELLJHIL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
