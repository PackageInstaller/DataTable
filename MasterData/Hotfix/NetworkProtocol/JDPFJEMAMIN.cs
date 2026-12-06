using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JDPFJEMAMIN : IMessage<JDPFJEMAMIN>, IMessage, IEquatable<JDPFJEMAMIN>, IDeepCloneable<JDPFJEMAMIN>, IBufferMessage
{
	public enum BPCDFCDGKMC
	{
		None,
		LotteryItemId,
		EndlessTowerInfo
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class MHBPNNBFABI
	{
		public sealed class HOLNGHJIKLB : IMessage<HOLNGHJIKLB>, IMessage, IEquatable<HOLNGHJIKLB>, IDeepCloneable<HOLNGHJIKLB>, IBufferMessage
		{
			private static readonly MessageParser<HOLNGHJIKLB> MMNJJHHIGGP = new MessageParser<HOLNGHJIKLB>(() => new HOLNGHJIKLB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PGDICCPJIMO = 1;

			private uint LEEGEFDPOFE;

			public const int ODMLBHBOFEG = 2;

			private uint OBLBBPAPCMM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<HOLNGHJIKLB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JDPFJEMAMIN.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint KPHCPDGPJBC
			{
				get
				{
					return LEEGEFDPOFE;
				}
				set
				{
					LEEGEFDPOFE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint AKNKPAIBMKE
			{
				get
				{
					return OBLBBPAPCMM;
				}
				set
				{
					OBLBBPAPCMM = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(HOLNGHJIKLB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
					{
						KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
					}
					if (FAGMGGJEEDO.AKNKPAIBMKE != 0)
					{
						AKNKPAIBMKE = FAGMGGJEEDO.AKNKPAIBMKE;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HOLNGHJIKLB Clone()
			{
				return new HOLNGHJIKLB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (KPHCPDGPJBC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
				}
				if (AKNKPAIBMKE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(AKNKPAIBMKE);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HOLNGHJIKLB(HOLNGHJIKLB FAGMGGJEEDO)
				: this()
			{
				LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
				OBLBBPAPCMM = FAGMGGJEEDO.OBLBBPAPCMM;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HOLNGHJIKLB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
				{
					return false;
				}
				if (AKNKPAIBMKE != FAGMGGJEEDO.AKNKPAIBMKE)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (KPHCPDGPJBC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
				}
				if (AKNKPAIBMKE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(AKNKPAIBMKE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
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
						KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						AKNKPAIBMKE = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HOLNGHJIKLB()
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
			public override int GetHashCode()
			{
				int num = 1;
				if (KPHCPDGPJBC != 0)
				{
					num ^= KPHCPDGPJBC.GetHashCode();
				}
				if (AKNKPAIBMKE != 0)
				{
					num ^= AKNKPAIBMKE.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HOLNGHJIKLB);
			}
		}
	}

	private static readonly MessageParser<JDPFJEMAMIN> MMNJJHHIGGP = new MessageParser<JDPFJEMAMIN>(() => new JDPFJEMAMIN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FKJGFMHJPCA = 1;

	public const int KDCBJJMGIFF = 2;

	private object PNAEENDMOFE;

	private BPCDFCDGKMC CEBLGFIIJEF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JDPFJEMAMIN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChannelMessageReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LNEHJDCIOMK
	{
		get
		{
			if (CEBLGFIIJEF != BPCDFCDGKMC.LotteryItemId)
			{
				return 0u;
			}
			return (uint)PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = value;
			CEBLGFIIJEF = BPCDFCDGKMC.LotteryItemId;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHBPNNBFABI.HOLNGHJIKLB FOLAHKCCLIB
	{
		get
		{
			if (CEBLGFIIJEF != BPCDFCDGKMC.EndlessTowerInfo)
			{
				return null;
			}
			return (MHBPNNBFABI.HOLNGHJIKLB)PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = value;
			CEBLGFIIJEF = ((value != null) ? BPCDFCDGKMC.EndlessTowerInfo : BPCDFCDGKMC.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BPCDFCDGKMC NMECDGCELDA => CEBLGFIIJEF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CEBLGFIIJEF == BPCDFCDGKMC.LotteryItemId)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LNEHJDCIOMK);
		}
		if (CEBLGFIIJEF == BPCDFCDGKMC.EndlessTowerInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FOLAHKCCLIB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CEBLGFIIJEF == BPCDFCDGKMC.LotteryItemId)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LNEHJDCIOMK);
		}
		if (CEBLGFIIJEF == BPCDFCDGKMC.EndlessTowerInfo)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(FOLAHKCCLIB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JDPFJEMAMIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.NMECDGCELDA)
		{
		case BPCDFCDGKMC.LotteryItemId:
			LNEHJDCIOMK = FAGMGGJEEDO.LNEHJDCIOMK;
			break;
		case BPCDFCDGKMC.EndlessTowerInfo:
			if (FOLAHKCCLIB == null)
			{
				FOLAHKCCLIB = new MHBPNNBFABI.HOLNGHJIKLB();
			}
			FOLAHKCCLIB.MergeFrom(FAGMGGJEEDO.FOLAHKCCLIB);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JDPFJEMAMIN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JDPFJEMAMIN Clone()
	{
		return new JDPFJEMAMIN(this);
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
				LNEHJDCIOMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
			{
				MHBPNNBFABI.HOLNGHJIKLB hOLNGHJIKLB = new MHBPNNBFABI.HOLNGHJIKLB();
				if (CEBLGFIIJEF == BPCDFCDGKMC.EndlessTowerInfo)
				{
					hOLNGHJIKLB.MergeFrom(FOLAHKCCLIB);
				}
				NJLELAOLJLP.ReadMessage(hOLNGHJIKLB);
				FOLAHKCCLIB = hOLNGHJIKLB;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CEBLGFIIJEF == BPCDFCDGKMC.LotteryItemId)
		{
			num ^= LNEHJDCIOMK.GetHashCode();
		}
		if (CEBLGFIIJEF == BPCDFCDGKMC.EndlessTowerInfo)
		{
			num ^= FOLAHKCCLIB.GetHashCode();
		}
		num ^= (int)CEBLGFIIJEF;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JDPFJEMAMIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LNEHJDCIOMK != FAGMGGJEEDO.LNEHJDCIOMK)
		{
			return false;
		}
		if (!object.Equals(FOLAHKCCLIB, FAGMGGJEEDO.FOLAHKCCLIB))
		{
			return false;
		}
		if (NMECDGCELDA != FAGMGGJEEDO.NMECDGCELDA)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JDPFJEMAMIN()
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
	public void FIBFCHJMAOJ()
	{
		CEBLGFIIJEF = BPCDFCDGKMC.None;
		PNAEENDMOFE = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JDPFJEMAMIN(JDPFJEMAMIN FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.NMECDGCELDA)
		{
		case BPCDFCDGKMC.LotteryItemId:
			LNEHJDCIOMK = FAGMGGJEEDO.LNEHJDCIOMK;
			break;
		case BPCDFCDGKMC.EndlessTowerInfo:
			FOLAHKCCLIB = FAGMGGJEEDO.FOLAHKCCLIB.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
