using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IFMLMNCNJHB : FNJFJGIKAEC, IMessage<IFMLMNCNJHB>, IMessage, IEquatable<IFMLMNCNJHB>, IDeepCloneable<IFMLMNCNJHB>
{
	private static readonly MessageParser<IFMLMNCNJHB> MMNJJHHIGGP = new MessageParser<IFMLMNCNJHB>(() => new IFMLMNCNJHB());

	public const int GGKFBHKANLA = 1;

	private uint ANIGEPFCIAD;

	public const int KLKPHAFPALG = 2;

	private uint ECPBALEEJBG;

	public const int DJJLKCGFJJG = 3;

	private static readonly MapField<uint, uint>.Codec HPMNAJCGJDG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> OFPLMGJOMID = new MapField<uint, uint>();

	public const int NKGDCLCLBDF = 4;

	private static readonly MapField<uint, uint>.Codec NDBJKIEAGIM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> OOOLILBDCHF = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IFMLMNCNJHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreCashRewardReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GDDPNOKPFNF
	{
		get
		{
			return ECPBALEEJBG;
		}
		set
		{
			ECPBALEEJBG = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> FCBOLMJIFFM => OFPLMGJOMID;

	[DebuggerNonUserCode]
	public MapField<uint, uint> DMKENABJLAA => OOOLILBDCHF;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint CMKDHMDGECO => GDDPNOKPFNF;

	public MapField<uint, uint> PIOMEGEHCFA => FCBOLMJIFFM;

	public MapField<uint, uint> LMHMIJMLCLF => DMKENABJLAA;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFMLMNCNJHB);
	}

	[DebuggerNonUserCode]
	public bool Equals(IFMLMNCNJHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (GDDPNOKPFNF != FAGMGGJEEDO.GDDPNOKPFNF)
		{
			return false;
		}
		if (!FCBOLMJIFFM.Equals(FAGMGGJEEDO.FCBOLMJIFFM))
		{
			return false;
		}
		if (!DMKENABJLAA.Equals(FAGMGGJEEDO.DMKENABJLAA))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IFMLMNCNJHB()
	{
	}

	public override long GetID()
	{
		return CBLHHMLLKCE;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GDDPNOKPFNF = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				OFPLMGJOMID.AddEntriesFrom(NJLELAOLJLP, HPMNAJCGJDG);
				break;
			case 34u:
				OOOLILBDCHF.AddEntriesFrom(NJLELAOLJLP, NDBJKIEAGIM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (GDDPNOKPFNF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDDPNOKPFNF);
		}
		num += OFPLMGJOMID.CalculateSize(HPMNAJCGJDG);
		return num + OOOLILBDCHF.CalculateSize(NDBJKIEAGIM);
	}

	[DebuggerNonUserCode]
	public IFMLMNCNJHB Clone()
	{
		return new IFMLMNCNJHB(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (GDDPNOKPFNF != 0)
		{
			num ^= GDDPNOKPFNF.GetHashCode();
		}
		num ^= FCBOLMJIFFM.GetHashCode();
		return num ^ DMKENABJLAA.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IFMLMNCNJHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.GDDPNOKPFNF != 0)
			{
				GDDPNOKPFNF = FAGMGGJEEDO.GDDPNOKPFNF;
			}
			OFPLMGJOMID.Add(FAGMGGJEEDO.OFPLMGJOMID);
			OOOLILBDCHF.Add(FAGMGGJEEDO.OOOLILBDCHF);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (GDDPNOKPFNF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GDDPNOKPFNF);
		}
		OFPLMGJOMID.WriteTo(PIDKCNDGKEF, HPMNAJCGJDG);
		OOOLILBDCHF.WriteTo(PIDKCNDGKEF, NDBJKIEAGIM);
	}

	[DebuggerNonUserCode]
	public IFMLMNCNJHB(IFMLMNCNJHB FAGMGGJEEDO)
		: this()
	{
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		ECPBALEEJBG = FAGMGGJEEDO.ECPBALEEJBG;
		OFPLMGJOMID = FAGMGGJEEDO.OFPLMGJOMID.Clone();
		OOOLILBDCHF = FAGMGGJEEDO.OOOLILBDCHF.Clone();
	}
}
