using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HCDHNLGDPJB : IMessage<HCDHNLGDPJB>, IMessage, IEquatable<HCDHNLGDPJB>, IDeepCloneable<HCDHNLGDPJB>, IBufferMessage
{
	private static readonly MessageParser<HCDHNLGDPJB> MMNJJHHIGGP = new MessageParser<HCDHNLGDPJB>(() => new HCDHNLGDPJB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GBDHDCOKKAH = 1;

	private uint HCOJDKJBFPP;

	public const int MOEGHMDOLHO = 2;

	private uint PIBKDOIHAHD;

	public const int MCFMDKBJDPI = 3;

	private uint FMFONPCIJGK;

	public const int HPOIOAMFOKK = 4;

	private int LFKFFIHNFJM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HCDHNLGDPJB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EGMMPPMFOHG
	{
		get
		{
			return HCOJDKJBFPP;
		}
		set
		{
			HCOJDKJBFPP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HEGHDFHPEED
	{
		get
		{
			return PIBKDOIHAHD;
		}
		set
		{
			PIBKDOIHAHD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KDIOFDMJNEA
	{
		get
		{
			return FMFONPCIJGK;
		}
		set
		{
			FMFONPCIJGK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int OLCAFJLDGGE
	{
		get
		{
			return LFKFFIHNFJM;
		}
		set
		{
			LFKFFIHNFJM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EGMMPPMFOHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
		}
		if (HEGHDFHPEED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HEGHDFHPEED);
		}
		if (KDIOFDMJNEA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KDIOFDMJNEA);
		}
		if (OLCAFJLDGGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OLCAFJLDGGE);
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
		if (EGMMPPMFOHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
		}
		if (HEGHDFHPEED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HEGHDFHPEED);
		}
		if (KDIOFDMJNEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KDIOFDMJNEA);
		}
		if (OLCAFJLDGGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(OLCAFJLDGGE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCDHNLGDPJB()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HCDHNLGDPJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
			{
				EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
			}
			if (FAGMGGJEEDO.HEGHDFHPEED != 0)
			{
				HEGHDFHPEED = FAGMGGJEEDO.HEGHDFHPEED;
			}
			if (FAGMGGJEEDO.KDIOFDMJNEA != 0)
			{
				KDIOFDMJNEA = FAGMGGJEEDO.KDIOFDMJNEA;
			}
			if (FAGMGGJEEDO.OLCAFJLDGGE != 0)
			{
				OLCAFJLDGGE = FAGMGGJEEDO.OLCAFJLDGGE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HCDHNLGDPJB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCDHNLGDPJB(HCDHNLGDPJB FAGMGGJEEDO)
		: this()
	{
		HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
		PIBKDOIHAHD = FAGMGGJEEDO.PIBKDOIHAHD;
		FMFONPCIJGK = FAGMGGJEEDO.FMFONPCIJGK;
		LFKFFIHNFJM = FAGMGGJEEDO.LFKFFIHNFJM;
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
				EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HEGHDFHPEED = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KDIOFDMJNEA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OLCAFJLDGGE = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HCDHNLGDPJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
		{
			return false;
		}
		if (HEGHDFHPEED != FAGMGGJEEDO.HEGHDFHPEED)
		{
			return false;
		}
		if (KDIOFDMJNEA != FAGMGGJEEDO.KDIOFDMJNEA)
		{
			return false;
		}
		if (OLCAFJLDGGE != FAGMGGJEEDO.OLCAFJLDGGE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EGMMPPMFOHG != 0)
		{
			num ^= EGMMPPMFOHG.GetHashCode();
		}
		if (HEGHDFHPEED != 0)
		{
			num ^= HEGHDFHPEED.GetHashCode();
		}
		if (KDIOFDMJNEA != 0)
		{
			num ^= KDIOFDMJNEA.GetHashCode();
		}
		if (OLCAFJLDGGE != 0)
		{
			num ^= OLCAFJLDGGE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCDHNLGDPJB Clone()
	{
		return new HCDHNLGDPJB(this);
	}
}
