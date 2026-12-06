using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GGGHEMNKGGL : IMessage<GGGHEMNKGGL>, IMessage, IEquatable<GGGHEMNKGGL>, IDeepCloneable<GGGHEMNKGGL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GGGHEMNKGGL> MMNJJHHIGGP = new MessageParser<GGGHEMNKGGL>(() => new GGGHEMNKGGL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OPOMIMPFNHI = 1;

	private uint CPMEEIPPOEH;

	public const int LJGGHNHHPIM = 2;

	private uint HJEGDGOMLNL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GGGHEMNKGGL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MOLPHLKCLKJ
	{
		get
		{
			return CPMEEIPPOEH;
		}
		set
		{
			CPMEEIPPOEH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GKCIGCHBGCD
	{
		get
		{
			return HJEGDGOMLNL;
		}
		set
		{
			HJEGDGOMLNL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GGGHEMNKGGL(GGGHEMNKGGL FAGMGGJEEDO)
		: this()
	{
		CPMEEIPPOEH = FAGMGGJEEDO.CPMEEIPPOEH;
		HJEGDGOMLNL = FAGMGGJEEDO.HJEGDGOMLNL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MOLPHLKCLKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOLPHLKCLKJ);
		}
		if (GKCIGCHBGCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKCIGCHBGCD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public GGGHEMNKGGL Clone()
	{
		return new GGGHEMNKGGL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GGGHEMNKGGL()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GGGHEMNKGGL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MOLPHLKCLKJ != 0)
			{
				MOLPHLKCLKJ = FAGMGGJEEDO.MOLPHLKCLKJ;
			}
			if (FAGMGGJEEDO.GKCIGCHBGCD != 0)
			{
				GKCIGCHBGCD = FAGMGGJEEDO.GKCIGCHBGCD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				MOLPHLKCLKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GKCIGCHBGCD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 11150u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGGHEMNKGGL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MOLPHLKCLKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MOLPHLKCLKJ);
		}
		if (GKCIGCHBGCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GKCIGCHBGCD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GGGHEMNKGGL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MOLPHLKCLKJ != FAGMGGJEEDO.MOLPHLKCLKJ)
		{
			return false;
		}
		if (GKCIGCHBGCD != FAGMGGJEEDO.GKCIGCHBGCD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MOLPHLKCLKJ != 0)
		{
			num ^= MOLPHLKCLKJ.GetHashCode();
		}
		if (GKCIGCHBGCD != 0)
		{
			num ^= GKCIGCHBGCD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
