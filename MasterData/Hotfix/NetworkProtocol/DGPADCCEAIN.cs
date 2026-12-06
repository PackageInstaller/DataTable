using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DGPADCCEAIN : IMessage<DGPADCCEAIN>, IMessage, IEquatable<DGPADCCEAIN>, IDeepCloneable<DGPADCCEAIN>, IBufferMessage
{
	private static readonly MessageParser<DGPADCCEAIN> MMNJJHHIGGP = new MessageParser<DGPADCCEAIN>(() => new DGPADCCEAIN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GBIJLMCLBLO = 2;

	private uint MNOIIFGOHNO;

	public const int OBDFFDIAJJF = 3;

	private uint HIDAFMJINHM;

	public const int MIBONCLHCNC = 4;

	private static readonly FieldCodec<MAMGJCKKPIB> HABBEKNAJJD = FieldCodec.ForMessage(34u, MAMGJCKKPIB.IDHIIDONIOL);

	private readonly RepeatedField<MAMGJCKKPIB> LBBAFGKLIMK = new RepeatedField<MAMGJCKKPIB>();

	public const int DGGGMMDLHCE = 5;

	private uint NONMHGHFFIC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DGPADCCEAIN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public uint KPHIFCKLLDD
	{
		get
		{
			return MNOIIFGOHNO;
		}
		set
		{
			MNOIIFGOHNO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OJOKKLLBDIH
	{
		get
		{
			return HIDAFMJINHM;
		}
		set
		{
			HIDAFMJINHM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MAMGJCKKPIB> GNGFOOLAGLF => LBBAFGKLIMK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PCMMOEJPPCC
	{
		get
		{
			return NONMHGHFFIC;
		}
		set
		{
			NONMHGHFFIC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DGPADCCEAIN Clone()
	{
		return new DGPADCCEAIN(this);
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
		if (KPHIFCKLLDD != 0)
		{
			num ^= KPHIFCKLLDD.GetHashCode();
		}
		if (OJOKKLLBDIH != 0)
		{
			num ^= OJOKKLLBDIH.GetHashCode();
		}
		num ^= LBBAFGKLIMK.GetHashCode();
		if (PCMMOEJPPCC != 0)
		{
			num ^= PCMMOEJPPCC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DGPADCCEAIN FAGMGGJEEDO)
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
		if (KPHIFCKLLDD != FAGMGGJEEDO.KPHIFCKLLDD)
		{
			return false;
		}
		if (OJOKKLLBDIH != FAGMGGJEEDO.OJOKKLLBDIH)
		{
			return false;
		}
		if (!LBBAFGKLIMK.Equals(FAGMGGJEEDO.LBBAFGKLIMK))
		{
			return false;
		}
		if (PCMMOEJPPCC != FAGMGGJEEDO.PCMMOEJPPCC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				KPHIFCKLLDD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OJOKKLLBDIH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				LBBAFGKLIMK.AddEntriesFrom(ref NJLELAOLJLP, HABBEKNAJJD);
				break;
			case 40u:
				PCMMOEJPPCC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KPHIFCKLLDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KPHIFCKLLDD);
		}
		if (OJOKKLLBDIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OJOKKLLBDIH);
		}
		LBBAFGKLIMK.WriteTo(ref PIDKCNDGKEF, HABBEKNAJJD);
		if (PCMMOEJPPCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PCMMOEJPPCC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DGPADCCEAIN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DGPADCCEAIN(DGPADCCEAIN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MNOIIFGOHNO = FAGMGGJEEDO.MNOIIFGOHNO;
		HIDAFMJINHM = FAGMGGJEEDO.HIDAFMJINHM;
		LBBAFGKLIMK = FAGMGGJEEDO.LBBAFGKLIMK.Clone();
		NONMHGHFFIC = FAGMGGJEEDO.NONMHGHFFIC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DGPADCCEAIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KPHIFCKLLDD != 0)
			{
				KPHIFCKLLDD = FAGMGGJEEDO.KPHIFCKLLDD;
			}
			if (FAGMGGJEEDO.OJOKKLLBDIH != 0)
			{
				OJOKKLLBDIH = FAGMGGJEEDO.OJOKKLLBDIH;
			}
			LBBAFGKLIMK.Add(FAGMGGJEEDO.LBBAFGKLIMK);
			if (FAGMGGJEEDO.PCMMOEJPPCC != 0)
			{
				PCMMOEJPPCC = FAGMGGJEEDO.PCMMOEJPPCC;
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
	public DGPADCCEAIN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KPHIFCKLLDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHIFCKLLDD);
		}
		if (OJOKKLLBDIH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJOKKLLBDIH);
		}
		num += LBBAFGKLIMK.CalculateSize(HABBEKNAJJD);
		if (PCMMOEJPPCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCMMOEJPPCC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
