using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JIMFKOKNFGF : IMessage<JIMFKOKNFGF>, IMessage, IEquatable<JIMFKOKNFGF>, IDeepCloneable<JIMFKOKNFGF>, IBufferMessage
{
	private static readonly MessageParser<JIMFKOKNFGF> MMNJJHHIGGP = new MessageParser<JIMFKOKNFGF>(() => new JIMFKOKNFGF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int DKGIKBAGJIC = 2;

	private bool PBNLLEIOOLB;

	public const int PIJDHKIIABI = 3;

	private bool GLNJECBHPBL;

	public const int DOOLONOEODJ = 4;

	private bool IPDMFMHBKIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JIMFKOKNFGF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GPNEDNDNELJ
	{
		get
		{
			return OJBCMJOEKIJ;
		}
		set
		{
			OJBCMJOEKIJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool JAPMGIGGKDP
	{
		get
		{
			return PBNLLEIOOLB;
		}
		set
		{
			PBNLLEIOOLB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ANEJDFIEIEM
	{
		get
		{
			return GLNJECBHPBL;
		}
		set
		{
			GLNJECBHPBL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool ABNKINHJJGO
	{
		get
		{
			return IPDMFMHBKIK;
		}
		set
		{
			IPDMFMHBKIK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JIMFKOKNFGF(JIMFKOKNFGF FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		PBNLLEIOOLB = FAGMGGJEEDO.PBNLLEIOOLB;
		GLNJECBHPBL = FAGMGGJEEDO.GLNJECBHPBL;
		IPDMFMHBKIK = FAGMGGJEEDO.IPDMFMHBKIK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIMFKOKNFGF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNEDNDNELJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GPNEDNDNELJ);
		}
		if (JAPMGIGGKDP)
		{
			num += 2;
		}
		if (ANEJDFIEIEM)
		{
			num += 2;
		}
		if (ABNKINHJJGO)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JIMFKOKNFGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPNEDNDNELJ != FAGMGGJEEDO.GPNEDNDNELJ)
		{
			return false;
		}
		if (JAPMGIGGKDP != FAGMGGJEEDO.JAPMGIGGKDP)
		{
			return false;
		}
		if (ANEJDFIEIEM != FAGMGGJEEDO.ANEJDFIEIEM)
		{
			return false;
		}
		if (ABNKINHJJGO != FAGMGGJEEDO.ABNKINHJJGO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNEDNDNELJ != 0L)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		if (JAPMGIGGKDP)
		{
			num ^= JAPMGIGGKDP.GetHashCode();
		}
		if (ANEJDFIEIEM)
		{
			num ^= ANEJDFIEIEM.GetHashCode();
		}
		if (ABNKINHJJGO)
		{
			num ^= ABNKINHJJGO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JIMFKOKNFGF Clone()
	{
		return new JIMFKOKNFGF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				JAPMGIGGKDP = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				ANEJDFIEIEM = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				ABNKINHJJGO = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPNEDNDNELJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GPNEDNDNELJ);
		}
		if (JAPMGIGGKDP)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(JAPMGIGGKDP);
		}
		if (ANEJDFIEIEM)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(ANEJDFIEIEM);
		}
		if (ABNKINHJJGO)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(ABNKINHJJGO);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JIMFKOKNFGF()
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
	public void MergeFrom(JIMFKOKNFGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
			{
				GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
			}
			if (FAGMGGJEEDO.JAPMGIGGKDP)
			{
				JAPMGIGGKDP = FAGMGGJEEDO.JAPMGIGGKDP;
			}
			if (FAGMGGJEEDO.ANEJDFIEIEM)
			{
				ANEJDFIEIEM = FAGMGGJEEDO.ANEJDFIEIEM;
			}
			if (FAGMGGJEEDO.ABNKINHJJGO)
			{
				ABNKINHJJGO = FAGMGGJEEDO.ABNKINHJJGO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
