using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PHKIJKNICFI : IMessage<PHKIJKNICFI>, IMessage, IEquatable<PHKIJKNICFI>, IDeepCloneable<PHKIJKNICFI>, IBufferMessage
{
	private static readonly MessageParser<PHKIJKNICFI> MMNJJHHIGGP = new MessageParser<PHKIJKNICFI>(() => new PHKIJKNICFI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FHMIAGILMHJ = 1;

	private long EPAEPPHCHDC;

	public const int AFGGNAABDNO = 2;

	private uint LEFJACKMMLB;

	public const int OCGHPKAEPFL = 3;

	private long AADOIBGMNHK;

	public const int POHIMOHJIMN = 4;

	private uint ONHKLFKPBNI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PHKIJKNICFI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MPBGKOFLLMF.AJBGJDMNCDO.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long HDNOFLPMLOE
	{
		get
		{
			return EPAEPPHCHDC;
		}
		set
		{
			EPAEPPHCHDC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ILPBKBJOJJO
	{
		get
		{
			return LEFJACKMMLB;
		}
		set
		{
			LEFJACKMMLB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long DNKINNAGKKE
	{
		get
		{
			return AADOIBGMNHK;
		}
		set
		{
			AADOIBGMNHK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CKMIEEGJOLL
	{
		get
		{
			return ONHKLFKPBNI;
		}
		set
		{
			ONHKLFKPBNI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HDNOFLPMLOE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HDNOFLPMLOE);
		}
		if (ILPBKBJOJJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ILPBKBJOJJO);
		}
		if (DNKINNAGKKE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DNKINNAGKKE);
		}
		if (CKMIEEGJOLL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CKMIEEGJOLL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PHKIJKNICFI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PHKIJKNICFI(PHKIJKNICFI FAGMGGJEEDO)
		: this()
	{
		EPAEPPHCHDC = FAGMGGJEEDO.EPAEPPHCHDC;
		LEFJACKMMLB = FAGMGGJEEDO.LEFJACKMMLB;
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
		ONHKLFKPBNI = FAGMGGJEEDO.ONHKLFKPBNI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				HDNOFLPMLOE = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				ILPBKBJOJJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DNKINNAGKKE = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				CKMIEEGJOLL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PHKIJKNICFI()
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
	public bool Equals(PHKIJKNICFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HDNOFLPMLOE != FAGMGGJEEDO.HDNOFLPMLOE)
		{
			return false;
		}
		if (ILPBKBJOJJO != FAGMGGJEEDO.ILPBKBJOJJO)
		{
			return false;
		}
		if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
		{
			return false;
		}
		if (CKMIEEGJOLL != FAGMGGJEEDO.CKMIEEGJOLL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PHKIJKNICFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HDNOFLPMLOE != 0L)
			{
				HDNOFLPMLOE = FAGMGGJEEDO.HDNOFLPMLOE;
			}
			if (FAGMGGJEEDO.ILPBKBJOJJO != 0)
			{
				ILPBKBJOJJO = FAGMGGJEEDO.ILPBKBJOJJO;
			}
			if (FAGMGGJEEDO.DNKINNAGKKE != 0L)
			{
				DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
			}
			if (FAGMGGJEEDO.CKMIEEGJOLL != 0)
			{
				CKMIEEGJOLL = FAGMGGJEEDO.CKMIEEGJOLL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HDNOFLPMLOE != 0L)
		{
			num ^= HDNOFLPMLOE.GetHashCode();
		}
		if (ILPBKBJOJJO != 0)
		{
			num ^= ILPBKBJOJJO.GetHashCode();
		}
		if (DNKINNAGKKE != 0L)
		{
			num ^= DNKINNAGKKE.GetHashCode();
		}
		if (CKMIEEGJOLL != 0)
		{
			num ^= CKMIEEGJOLL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HDNOFLPMLOE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(HDNOFLPMLOE);
		}
		if (ILPBKBJOJJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ILPBKBJOJJO);
		}
		if (DNKINNAGKKE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(DNKINNAGKKE);
		}
		if (CKMIEEGJOLL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CKMIEEGJOLL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PHKIJKNICFI Clone()
	{
		return new PHKIJKNICFI(this);
	}
}
