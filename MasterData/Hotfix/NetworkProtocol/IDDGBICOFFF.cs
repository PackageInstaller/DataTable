using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IDDGBICOFFF : IMessage<IDDGBICOFFF>, IMessage, IEquatable<IDDGBICOFFF>, IDeepCloneable<IDDGBICOFFF>, IBufferMessage
{
	private static readonly MessageParser<IDDGBICOFFF> MMNJJHHIGGP = new MessageParser<IDDGBICOFFF>(() => new IDDGBICOFFF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CGFJNLJOGLE = 1;

	private uint AFHEJLGIDKB;

	public const int BONGOPICDIA = 2;

	private uint OFCGOIDAPBF;

	public const int FPBFEMEAENC = 3;

	private long FFBDCNBGFPM;

	public const int OJLNBLLEKCF = 4;

	private uint NBHPGFPMBAM;

	public const int DAOBDGNPGCM = 5;

	private bool FFIJCAKGMGD;

	public const int GANJKIFJGNL = 6;

	private uint HMDNPLIMFDN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IDDGBICOFFF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => NNINJKGIHNM.AJBGJDMNCDO.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ABJMHMEFHOE
	{
		get
		{
			return AFHEJLGIDKB;
		}
		set
		{
			AFHEJLGIDKB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MAGLNDLMBOE
	{
		get
		{
			return OFCGOIDAPBF;
		}
		set
		{
			OFCGOIDAPBF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GIHKAGKCKEL
	{
		get
		{
			return FFBDCNBGFPM;
		}
		set
		{
			FFBDCNBGFPM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EMFKGEAMNNG
	{
		get
		{
			return NBHPGFPMBAM;
		}
		set
		{
			NBHPGFPMBAM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool ONNJFJKGKBA
	{
		get
		{
			return FFIJCAKGMGD;
		}
		set
		{
			FFIJCAKGMGD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BMIIGAFHLBN
	{
		get
		{
			return HMDNPLIMFDN;
		}
		set
		{
			HMDNPLIMFDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ABJMHMEFHOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ABJMHMEFHOE);
		}
		if (MAGLNDLMBOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MAGLNDLMBOE);
		}
		if (GIHKAGKCKEL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(GIHKAGKCKEL);
		}
		if (EMFKGEAMNNG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EMFKGEAMNNG);
		}
		if (ONNJFJKGKBA)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(ONNJFJKGKBA);
		}
		if (BMIIGAFHLBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BMIIGAFHLBN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (ABJMHMEFHOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABJMHMEFHOE);
		}
		if (MAGLNDLMBOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAGLNDLMBOE);
		}
		if (GIHKAGKCKEL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GIHKAGKCKEL);
		}
		if (EMFKGEAMNNG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMFKGEAMNNG);
		}
		if (ONNJFJKGKBA)
		{
			num += 2;
		}
		if (BMIIGAFHLBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMIIGAFHLBN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IDDGBICOFFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ABJMHMEFHOE != 0)
			{
				ABJMHMEFHOE = FAGMGGJEEDO.ABJMHMEFHOE;
			}
			if (FAGMGGJEEDO.MAGLNDLMBOE != 0)
			{
				MAGLNDLMBOE = FAGMGGJEEDO.MAGLNDLMBOE;
			}
			if (FAGMGGJEEDO.GIHKAGKCKEL != 0L)
			{
				GIHKAGKCKEL = FAGMGGJEEDO.GIHKAGKCKEL;
			}
			if (FAGMGGJEEDO.EMFKGEAMNNG != 0)
			{
				EMFKGEAMNNG = FAGMGGJEEDO.EMFKGEAMNNG;
			}
			if (FAGMGGJEEDO.ONNJFJKGKBA)
			{
				ONNJFJKGKBA = FAGMGGJEEDO.ONNJFJKGKBA;
			}
			if (FAGMGGJEEDO.BMIIGAFHLBN != 0)
			{
				BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDDGBICOFFF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDDGBICOFFF()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IDDGBICOFFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ABJMHMEFHOE != FAGMGGJEEDO.ABJMHMEFHOE)
		{
			return false;
		}
		if (MAGLNDLMBOE != FAGMGGJEEDO.MAGLNDLMBOE)
		{
			return false;
		}
		if (GIHKAGKCKEL != FAGMGGJEEDO.GIHKAGKCKEL)
		{
			return false;
		}
		if (EMFKGEAMNNG != FAGMGGJEEDO.EMFKGEAMNNG)
		{
			return false;
		}
		if (ONNJFJKGKBA != FAGMGGJEEDO.ONNJFJKGKBA)
		{
			return false;
		}
		if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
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
				ABJMHMEFHOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MAGLNDLMBOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GIHKAGKCKEL = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				EMFKGEAMNNG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				ONNJFJKGKBA = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				BMIIGAFHLBN = NJLELAOLJLP.ReadUInt32();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IDDGBICOFFF(IDDGBICOFFF FAGMGGJEEDO)
		: this()
	{
		AFHEJLGIDKB = FAGMGGJEEDO.AFHEJLGIDKB;
		OFCGOIDAPBF = FAGMGGJEEDO.OFCGOIDAPBF;
		FFBDCNBGFPM = FAGMGGJEEDO.FFBDCNBGFPM;
		NBHPGFPMBAM = FAGMGGJEEDO.NBHPGFPMBAM;
		FFIJCAKGMGD = FAGMGGJEEDO.FFIJCAKGMGD;
		HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ABJMHMEFHOE != 0)
		{
			num ^= ABJMHMEFHOE.GetHashCode();
		}
		if (MAGLNDLMBOE != 0)
		{
			num ^= MAGLNDLMBOE.GetHashCode();
		}
		if (GIHKAGKCKEL != 0L)
		{
			num ^= GIHKAGKCKEL.GetHashCode();
		}
		if (EMFKGEAMNNG != 0)
		{
			num ^= EMFKGEAMNNG.GetHashCode();
		}
		if (ONNJFJKGKBA)
		{
			num ^= ONNJFJKGKBA.GetHashCode();
		}
		if (BMIIGAFHLBN != 0)
		{
			num ^= BMIIGAFHLBN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDDGBICOFFF Clone()
	{
		return new IDDGBICOFFF(this);
	}
}
