using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FIFECLOFLIH : IMessage<FIFECLOFLIH>, IMessage, IEquatable<FIFECLOFLIH>, IDeepCloneable<FIFECLOFLIH>, IBufferMessage
{
	private static readonly MessageParser<FIFECLOFLIH> MMNJJHHIGGP = new MessageParser<FIFECLOFLIH>(() => new FIFECLOFLIH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBAJKBNLJGH = 1;

	private long GOAJGHEMLFI;

	public const int MGMIOEICKDD = 2;

	private int CMGPCBCBHDH;

	public const int EMHGEIMLNOD = 3;

	private uint IINCPHMGKLC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FIFECLOFLIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(20);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GGCNAAFDMME
	{
		get
		{
			return GOAJGHEMLFI;
		}
		set
		{
			GOAJGHEMLFI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IFCEHBFCGPK
	{
		get
		{
			return CMGPCBCBHDH;
		}
		set
		{
			CMGPCBCBHDH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KPNMKGPNDEO
	{
		get
		{
			return IINCPHMGKLC;
		}
		set
		{
			IINCPHMGKLC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FIFECLOFLIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GGCNAAFDMME != FAGMGGJEEDO.GGCNAAFDMME)
		{
			return false;
		}
		if (IFCEHBFCGPK != FAGMGGJEEDO.IFCEHBFCGPK)
		{
			return false;
		}
		if (KPNMKGPNDEO != FAGMGGJEEDO.KPNMKGPNDEO)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FIFECLOFLIH(FIFECLOFLIH FAGMGGJEEDO)
		: this()
	{
		GOAJGHEMLFI = FAGMGGJEEDO.GOAJGHEMLFI;
		CMGPCBCBHDH = FAGMGGJEEDO.CMGPCBCBHDH;
		IINCPHMGKLC = FAGMGGJEEDO.IINCPHMGKLC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GGCNAAFDMME != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GGCNAAFDMME);
		}
		if (IFCEHBFCGPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(IFCEHBFCGPK);
		}
		if (KPNMKGPNDEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KPNMKGPNDEO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GGCNAAFDMME != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GGCNAAFDMME);
		}
		if (IFCEHBFCGPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IFCEHBFCGPK);
		}
		if (KPNMKGPNDEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPNMKGPNDEO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FIFECLOFLIH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FIFECLOFLIH()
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
			case 8u:
				GGCNAAFDMME = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				IFCEHBFCGPK = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				KPNMKGPNDEO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FIFECLOFLIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GGCNAAFDMME != 0L)
			{
				GGCNAAFDMME = FAGMGGJEEDO.GGCNAAFDMME;
			}
			if (FAGMGGJEEDO.IFCEHBFCGPK != 0)
			{
				IFCEHBFCGPK = FAGMGGJEEDO.IFCEHBFCGPK;
			}
			if (FAGMGGJEEDO.KPNMKGPNDEO != 0)
			{
				KPNMKGPNDEO = FAGMGGJEEDO.KPNMKGPNDEO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FIFECLOFLIH Clone()
	{
		return new FIFECLOFLIH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GGCNAAFDMME != 0L)
		{
			num ^= GGCNAAFDMME.GetHashCode();
		}
		if (IFCEHBFCGPK != 0)
		{
			num ^= IFCEHBFCGPK.GetHashCode();
		}
		if (KPNMKGPNDEO != 0)
		{
			num ^= KPNMKGPNDEO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
