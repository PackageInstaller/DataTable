using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MPFPGKLNEOG : IMessage<MPFPGKLNEOG>, IMessage, IEquatable<MPFPGKLNEOG>, IDeepCloneable<MPFPGKLNEOG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MPFPGKLNEOG> MMNJJHHIGGP = new MessageParser<MPFPGKLNEOG>(() => new MPFPGKLNEOG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BOEJANCIAAE = 1;

	private HOPMHHFPBGO JCBELJILGAD;

	public const int IBDANEAIKPI = 2;

	private uint JFCMEMECAFO;

	public const int ABAPGACIMID = 3;

	private long PHIHNMPDJDJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MPFPGKLNEOG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPlantReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HOPMHHFPBGO KFADGNCMBGM
	{
		get
		{
			return JCBELJILGAD;
		}
		set
		{
			JCBELJILGAD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JENMMJFKBCO
	{
		get
		{
			return JFCMEMECAFO;
		}
		set
		{
			JFCMEMECAFO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long JCNCAPNCKAC
	{
		get
		{
			return PHIHNMPDJDJ;
		}
		set
		{
			PHIHNMPDJDJ = value;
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
			case 10u:
				if (JCBELJILGAD == null)
				{
					KFADGNCMBGM = new HOPMHHFPBGO();
				}
				NJLELAOLJLP.ReadMessage(KFADGNCMBGM);
				break;
			case 16u:
				JENMMJFKBCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JCNCAPNCKAC = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29433u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MPFPGKLNEOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(KFADGNCMBGM, FAGMGGJEEDO.KFADGNCMBGM))
		{
			return false;
		}
		if (JENMMJFKBCO != FAGMGGJEEDO.JENMMJFKBCO)
		{
			return false;
		}
		if (JCNCAPNCKAC != FAGMGGJEEDO.JCNCAPNCKAC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MPFPGKLNEOG(MPFPGKLNEOG FAGMGGJEEDO)
		: this()
	{
		JCBELJILGAD = ((FAGMGGJEEDO.JCBELJILGAD != null) ? FAGMGGJEEDO.JCBELJILGAD.Clone() : null);
		JFCMEMECAFO = FAGMGGJEEDO.JFCMEMECAFO;
		PHIHNMPDJDJ = FAGMGGJEEDO.PHIHNMPDJDJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JCBELJILGAD != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(KFADGNCMBGM);
		}
		if (JENMMJFKBCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JENMMJFKBCO);
		}
		if (JCNCAPNCKAC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(JCNCAPNCKAC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MPFPGKLNEOG Clone()
	{
		return new MPFPGKLNEOG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JCBELJILGAD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KFADGNCMBGM);
		}
		if (JENMMJFKBCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JENMMJFKBCO);
		}
		if (JCNCAPNCKAC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JCNCAPNCKAC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public override int GetHashCode()
	{
		int num = 1;
		if (JCBELJILGAD != null)
		{
			num ^= KFADGNCMBGM.GetHashCode();
		}
		if (JENMMJFKBCO != 0)
		{
			num ^= JENMMJFKBCO.GetHashCode();
		}
		if (JCNCAPNCKAC != 0L)
		{
			num ^= JCNCAPNCKAC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MPFPGKLNEOG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MPFPGKLNEOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JCBELJILGAD != null)
		{
			if (JCBELJILGAD == null)
			{
				KFADGNCMBGM = new HOPMHHFPBGO();
			}
			KFADGNCMBGM.MergeFrom(FAGMGGJEEDO.KFADGNCMBGM);
		}
		if (FAGMGGJEEDO.JENMMJFKBCO != 0)
		{
			JENMMJFKBCO = FAGMGGJEEDO.JENMMJFKBCO;
		}
		if (FAGMGGJEEDO.JCNCAPNCKAC != 0L)
		{
			JCNCAPNCKAC = FAGMGGJEEDO.JCNCAPNCKAC;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MPFPGKLNEOG()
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
}
