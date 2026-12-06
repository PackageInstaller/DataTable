using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GHHEAGGPFBF : IMessage<GHHEAGGPFBF>, IMessage, IEquatable<GHHEAGGPFBF>, IDeepCloneable<GHHEAGGPFBF>, IBufferMessage
{
	private static readonly MessageParser<GHHEAGGPFBF> MMNJJHHIGGP = new MessageParser<GHHEAGGPFBF>(() => new GHHEAGGPFBF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JCFPCDNHBNF = 2;

	private long FPBBNPDAMLI;

	public const int LJBIJJGOFLL = 3;

	private long OMAJABJDNOB;

	public const int EOHEDGBLBHD = 4;

	private string EAHJFPAKIOH = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GHHEAGGPFBF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => NoticeReflection.Descriptor.MessageTypes.get_Item(1);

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
	public long JGBOPJGLHIM
	{
		get
		{
			return FPBBNPDAMLI;
		}
		set
		{
			FPBBNPDAMLI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OLHCEDOOEKK
	{
		get
		{
			return OMAJABJDNOB;
		}
		set
		{
			OMAJABJDNOB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string ODABMLGKIBL
	{
		get
		{
			return EAHJFPAKIOH;
		}
		set
		{
			EAHJFPAKIOH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JGBOPJGLHIM != 0L)
		{
			num ^= JGBOPJGLHIM.GetHashCode();
		}
		if (OLHCEDOOEKK != 0L)
		{
			num ^= OLHCEDOOEKK.GetHashCode();
		}
		if (ODABMLGKIBL.Length != 0)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHHEAGGPFBF Clone()
	{
		return new GHHEAGGPFBF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHHEAGGPFBF(GHHEAGGPFBF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FPBBNPDAMLI = FAGMGGJEEDO.FPBBNPDAMLI;
		OMAJABJDNOB = FAGMGGJEEDO.OMAJABJDNOB;
		EAHJFPAKIOH = FAGMGGJEEDO.EAHJFPAKIOH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHHEAGGPFBF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GHHEAGGPFBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JGBOPJGLHIM != 0L)
			{
				JGBOPJGLHIM = FAGMGGJEEDO.JGBOPJGLHIM;
			}
			if (FAGMGGJEEDO.OLHCEDOOEKK != 0L)
			{
				OLHCEDOOEKK = FAGMGGJEEDO.OLHCEDOOEKK;
			}
			if (FAGMGGJEEDO.ODABMLGKIBL.Length != 0)
			{
				ODABMLGKIBL = FAGMGGJEEDO.ODABMLGKIBL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
		if (JGBOPJGLHIM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(JGBOPJGLHIM);
		}
		if (OLHCEDOOEKK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(OLHCEDOOEKK);
		}
		if (ODABMLGKIBL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(ODABMLGKIBL);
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
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JGBOPJGLHIM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JGBOPJGLHIM);
		}
		if (OLHCEDOOEKK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLHCEDOOEKK);
		}
		if (ODABMLGKIBL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ODABMLGKIBL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GHHEAGGPFBF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JGBOPJGLHIM = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				OLHCEDOOEKK = NJLELAOLJLP.ReadInt64();
				break;
			case 34u:
				ODABMLGKIBL = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GHHEAGGPFBF FAGMGGJEEDO)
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
		if (JGBOPJGLHIM != FAGMGGJEEDO.JGBOPJGLHIM)
		{
			return false;
		}
		if (OLHCEDOOEKK != FAGMGGJEEDO.OLHCEDOOEKK)
		{
			return false;
		}
		if (ODABMLGKIBL != FAGMGGJEEDO.ODABMLGKIBL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
