using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EFEBDHNKABE : IMessage<EFEBDHNKABE>, IMessage, IEquatable<EFEBDHNKABE>, IDeepCloneable<EFEBDHNKABE>, IBufferMessage
{
	private static readonly MessageParser<EFEBDHNKABE> MMNJJHHIGGP = new MessageParser<EFEBDHNKABE>(() => new EFEBDHNKABE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EINOPHFKENG = 2;

	private KIBHIIEOPFP HJCHKHBHHLI;

	public const int INBOBIOCNPN = 3;

	private KIBHIIEOPFP EGGBLBDGIBO;

	public const int OCOMAIBEIEM = 4;

	private PECALGDCHPP KJMIJJLCKFE;

	public const int POJFCHOEKIL = 5;

	private PECALGDCHPP MDMBPAGHFGN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EFEBDHNKABE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(51);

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
	public KIBHIIEOPFP OFLDIBIFBOM
	{
		get
		{
			return HJCHKHBHHLI;
		}
		set
		{
			HJCHKHBHHLI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KIBHIIEOPFP ICJDDFFPLOH
	{
		get
		{
			return EGGBLBDGIBO;
		}
		set
		{
			EGGBLBDGIBO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PECALGDCHPP NPGEHOMKLCC
	{
		get
		{
			return KJMIJJLCKFE;
		}
		set
		{
			KJMIJJLCKFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PECALGDCHPP LJENIFNKBOO
	{
		get
		{
			return MDMBPAGHFGN;
		}
		set
		{
			MDMBPAGHFGN = value;
		}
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
		if (HJCHKHBHHLI != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(OFLDIBIFBOM);
		}
		if (EGGBLBDGIBO != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(ICJDDFFPLOH);
		}
		if (KJMIJJLCKFE != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(NPGEHOMKLCC);
		}
		if (MDMBPAGHFGN != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(LJENIFNKBOO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
			case 18u:
				if (HJCHKHBHHLI == null)
				{
					OFLDIBIFBOM = new KIBHIIEOPFP();
				}
				NJLELAOLJLP.ReadMessage(OFLDIBIFBOM);
				break;
			case 26u:
				if (EGGBLBDGIBO == null)
				{
					ICJDDFFPLOH = new KIBHIIEOPFP();
				}
				NJLELAOLJLP.ReadMessage(ICJDDFFPLOH);
				break;
			case 34u:
				if (KJMIJJLCKFE == null)
				{
					NPGEHOMKLCC = new PECALGDCHPP();
				}
				NJLELAOLJLP.ReadMessage(NPGEHOMKLCC);
				break;
			case 42u:
				if (MDMBPAGHFGN == null)
				{
					LJENIFNKBOO = new PECALGDCHPP();
				}
				NJLELAOLJLP.ReadMessage(LJENIFNKBOO);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EFEBDHNKABE()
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
	public bool Equals(EFEBDHNKABE FAGMGGJEEDO)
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
		if (!object.Equals(OFLDIBIFBOM, FAGMGGJEEDO.OFLDIBIFBOM))
		{
			return false;
		}
		if (!object.Equals(ICJDDFFPLOH, FAGMGGJEEDO.ICJDDFFPLOH))
		{
			return false;
		}
		if (!object.Equals(NPGEHOMKLCC, FAGMGGJEEDO.NPGEHOMKLCC))
		{
			return false;
		}
		if (!object.Equals(LJENIFNKBOO, FAGMGGJEEDO.LJENIFNKBOO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EFEBDHNKABE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HJCHKHBHHLI != null)
		{
			if (HJCHKHBHHLI == null)
			{
				OFLDIBIFBOM = new KIBHIIEOPFP();
			}
			OFLDIBIFBOM.MergeFrom(FAGMGGJEEDO.OFLDIBIFBOM);
		}
		if (FAGMGGJEEDO.EGGBLBDGIBO != null)
		{
			if (EGGBLBDGIBO == null)
			{
				ICJDDFFPLOH = new KIBHIIEOPFP();
			}
			ICJDDFFPLOH.MergeFrom(FAGMGGJEEDO.ICJDDFFPLOH);
		}
		if (FAGMGGJEEDO.KJMIJJLCKFE != null)
		{
			if (KJMIJJLCKFE == null)
			{
				NPGEHOMKLCC = new PECALGDCHPP();
			}
			NPGEHOMKLCC.MergeFrom(FAGMGGJEEDO.NPGEHOMKLCC);
		}
		if (FAGMGGJEEDO.MDMBPAGHFGN != null)
		{
			if (MDMBPAGHFGN == null)
			{
				LJENIFNKBOO = new PECALGDCHPP();
			}
			LJENIFNKBOO.MergeFrom(FAGMGGJEEDO.LJENIFNKBOO);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EFEBDHNKABE Clone()
	{
		return new EFEBDHNKABE(this);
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
		if (HJCHKHBHHLI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OFLDIBIFBOM);
		}
		if (EGGBLBDGIBO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ICJDDFFPLOH);
		}
		if (KJMIJJLCKFE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NPGEHOMKLCC);
		}
		if (MDMBPAGHFGN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LJENIFNKBOO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EFEBDHNKABE(EFEBDHNKABE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HJCHKHBHHLI = ((FAGMGGJEEDO.HJCHKHBHHLI != null) ? FAGMGGJEEDO.HJCHKHBHHLI.Clone() : null);
		EGGBLBDGIBO = ((FAGMGGJEEDO.EGGBLBDGIBO != null) ? FAGMGGJEEDO.EGGBLBDGIBO.Clone() : null);
		KJMIJJLCKFE = ((FAGMGGJEEDO.KJMIJJLCKFE != null) ? FAGMGGJEEDO.KJMIJJLCKFE.Clone() : null);
		MDMBPAGHFGN = ((FAGMGGJEEDO.MDMBPAGHFGN != null) ? FAGMGGJEEDO.MDMBPAGHFGN.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EFEBDHNKABE);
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HJCHKHBHHLI != null)
		{
			num ^= OFLDIBIFBOM.GetHashCode();
		}
		if (EGGBLBDGIBO != null)
		{
			num ^= ICJDDFFPLOH.GetHashCode();
		}
		if (KJMIJJLCKFE != null)
		{
			num ^= NPGEHOMKLCC.GetHashCode();
		}
		if (MDMBPAGHFGN != null)
		{
			num ^= LJENIFNKBOO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
