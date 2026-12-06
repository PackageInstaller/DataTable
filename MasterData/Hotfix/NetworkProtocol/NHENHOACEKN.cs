using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NHENHOACEKN : IMessage<NHENHOACEKN>, IMessage, IEquatable<NHENHOACEKN>, IDeepCloneable<NHENHOACEKN>, IBufferMessage
{
	private static readonly MessageParser<NHENHOACEKN> MMNJJHHIGGP = new MessageParser<NHENHOACEKN>(() => new NHENHOACEKN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IJKINFCLGOP = 2;

	private uint JHNIAJCIECM;

	public const int ACDIOKNNAOB = 3;

	private uint ONGLHLJFDLN;

	public const int IFONNJEBJGG = 4;

	private LIIOENDJCBB FHNJDCELAMI;

	public const int BAIEJKHDKKP = 5;

	private uint HECJMGJOHNB;

	public const int FOLAOOAHPIN = 6;

	private bool DBCDPNCCANJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NHENHOACEKN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RobotChatReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GDOAHCCCLBN
	{
		get
		{
			return JHNIAJCIECM;
		}
		set
		{
			JHNIAJCIECM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FPKNKKNEFMB
	{
		get
		{
			return ONGLHLJFDLN;
		}
		set
		{
			ONGLHLJFDLN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LIIOENDJCBB DOIBGILMEGL
	{
		get
		{
			return FHNJDCELAMI;
		}
		set
		{
			FHNJDCELAMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MAPCELAKEAH
	{
		get
		{
			return HECJMGJOHNB;
		}
		set
		{
			HECJMGJOHNB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BAHAOJPLAEG
	{
		get
		{
			return DBCDPNCCANJ;
		}
		set
		{
			DBCDPNCCANJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GDOAHCCCLBN != 0)
		{
			num ^= GDOAHCCCLBN.GetHashCode();
		}
		if (FPKNKKNEFMB != 0)
		{
			num ^= FPKNKKNEFMB.GetHashCode();
		}
		if (DOIBGILMEGL != LIIOENDJCBB.Special)
		{
			num ^= DOIBGILMEGL.GetHashCode();
		}
		if (MAPCELAKEAH != 0)
		{
			num ^= MAPCELAKEAH.GetHashCode();
		}
		if (BAHAOJPLAEG)
		{
			num ^= BAHAOJPLAEG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NHENHOACEKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (GDOAHCCCLBN != FAGMGGJEEDO.GDOAHCCCLBN)
		{
			return false;
		}
		if (FPKNKKNEFMB != FAGMGGJEEDO.FPKNKKNEFMB)
		{
			return false;
		}
		if (DOIBGILMEGL != FAGMGGJEEDO.DOIBGILMEGL)
		{
			return false;
		}
		if (MAPCELAKEAH != FAGMGGJEEDO.MAPCELAKEAH)
		{
			return false;
		}
		if (BAHAOJPLAEG != FAGMGGJEEDO.BAHAOJPLAEG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NHENHOACEKN Clone()
	{
		return new NHENHOACEKN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NHENHOACEKN()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NHENHOACEKN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NHENHOACEKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GDOAHCCCLBN != 0)
			{
				GDOAHCCCLBN = FAGMGGJEEDO.GDOAHCCCLBN;
			}
			if (FAGMGGJEEDO.FPKNKKNEFMB != 0)
			{
				FPKNKKNEFMB = FAGMGGJEEDO.FPKNKKNEFMB;
			}
			if (FAGMGGJEEDO.DOIBGILMEGL != LIIOENDJCBB.Special)
			{
				DOIBGILMEGL = FAGMGGJEEDO.DOIBGILMEGL;
			}
			if (FAGMGGJEEDO.MAPCELAKEAH != 0)
			{
				MAPCELAKEAH = FAGMGGJEEDO.MAPCELAKEAH;
			}
			if (FAGMGGJEEDO.BAHAOJPLAEG)
			{
				BAHAOJPLAEG = FAGMGGJEEDO.BAHAOJPLAEG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public NHENHOACEKN(NHENHOACEKN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JHNIAJCIECM = FAGMGGJEEDO.JHNIAJCIECM;
		ONGLHLJFDLN = FAGMGGJEEDO.ONGLHLJFDLN;
		FHNJDCELAMI = FAGMGGJEEDO.FHNJDCELAMI;
		HECJMGJOHNB = FAGMGGJEEDO.HECJMGJOHNB;
		DBCDPNCCANJ = FAGMGGJEEDO.DBCDPNCCANJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GDOAHCCCLBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FPKNKKNEFMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DOIBGILMEGL = (LIIOENDJCBB)NJLELAOLJLP.ReadEnum();
				break;
			case 40u:
				MAPCELAKEAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BAHAOJPLAEG = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GDOAHCCCLBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDOAHCCCLBN);
		}
		if (FPKNKKNEFMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPKNKKNEFMB);
		}
		if (DOIBGILMEGL != LIIOENDJCBB.Special)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DOIBGILMEGL);
		}
		if (MAPCELAKEAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAPCELAKEAH);
		}
		if (BAHAOJPLAEG)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GDOAHCCCLBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GDOAHCCCLBN);
		}
		if (FPKNKKNEFMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FPKNKKNEFMB);
		}
		if (DOIBGILMEGL != LIIOENDJCBB.Special)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)DOIBGILMEGL);
		}
		if (MAPCELAKEAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MAPCELAKEAH);
		}
		if (BAHAOJPLAEG)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(BAHAOJPLAEG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
