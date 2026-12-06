using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KJJMGKGAOAK : IMessage<KJJMGKGAOAK>, IMessage, IEquatable<KJJMGKGAOAK>, IDeepCloneable<KJJMGKGAOAK>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class EMPCJEBNGKN
	{
		public enum GIPHHNGPOCJ
		{
			[OriginalName("lock")]
			Lock,
			[OriginalName("read_dot")]
			ReadDot
		}

		public sealed class CDBELMFCFAC : IMessage<CDBELMFCFAC>, IMessage, IEquatable<CDBELMFCFAC>, IDeepCloneable<CDBELMFCFAC>, IBufferMessage
		{
			private static readonly MessageParser<CDBELMFCFAC> MMNJJHHIGGP = new MessageParser<CDBELMFCFAC>(() => new CDBELMFCFAC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GNHJLGGAJLC = 1;

			private uint JPIJPDELMIH;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<CDBELMFCFAC> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => KJJMGKGAOAK.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint GPBJEJBJEGD
			{
				get
				{
					return JPIJPDELMIH;
				}
				set
				{
					JPIJPDELMIH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(CDBELMFCFAC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (GPBJEJBJEGD != FAGMGGJEEDO.GPBJEJBJEGD)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CDBELMFCFAC(CDBELMFCFAC FAGMGGJEEDO)
				: this()
			{
				JPIJPDELMIH = FAGMGGJEEDO.JPIJPDELMIH;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 8)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						GPBJEJBJEGD = NJLELAOLJLP.ReadUInt32();
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (GPBJEJBJEGD != 0)
				{
					num ^= GPBJEJBJEGD.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CDBELMFCFAC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.GPBJEJBJEGD != 0)
					{
						GPBJEJBJEGD = FAGMGGJEEDO.GPBJEJBJEGD;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (GPBJEJBJEGD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(GPBJEJBJEGD);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CDBELMFCFAC Clone()
			{
				return new CDBELMFCFAC(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as CDBELMFCFAC);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (GPBJEJBJEGD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GPBJEJBJEGD);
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
			public CDBELMFCFAC()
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
		}
	}

	private static readonly MessageParser<KJJMGKGAOAK> MMNJJHHIGGP = new MessageParser<KJJMGKGAOAK>(() => new KJJMGKGAOAK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DCPNIIOJOCH = 2;

	private uint APNMEOPBCKI;

	public const int JDEMFFCNCFD = 3;

	private ulong FNJBMBBMFMD;

	public const int GNHJLGGAJLC = 4;

	private uint JPIJPDELMIH;

	public const int JAHJFCEMCOJ = 5;

	private uint JBNAALBJGJI;

	public const int JHENGFHOPDN = 6;

	private uint EIKIEKDJDIN;

	public const int BGPHCLNNKJK = 7;

	private ulong DLAGNHHDANG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KJJMGKGAOAK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MCGAGLHLLPG
	{
		get
		{
			return APNMEOPBCKI;
		}
		set
		{
			APNMEOPBCKI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong MGCIMBFOPEC
	{
		get
		{
			return FNJBMBBMFMD;
		}
		set
		{
			FNJBMBBMFMD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GPBJEJBJEGD
	{
		get
		{
			return JPIJPDELMIH;
		}
		set
		{
			JPIJPDELMIH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AIDPJEAJFIO
	{
		get
		{
			return JBNAALBJGJI;
		}
		set
		{
			JBNAALBJGJI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NOIONHMEMJM
	{
		get
		{
			return EIKIEKDJDIN;
		}
		set
		{
			EIKIEKDJDIN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong IELALKMFKPN
	{
		get
		{
			return DLAGNHHDANG;
		}
		set
		{
			DLAGNHHDANG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KJJMGKGAOAK Clone()
	{
		return new KJJMGKGAOAK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KJJMGKGAOAK(KJJMGKGAOAK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		FNJBMBBMFMD = FAGMGGJEEDO.FNJBMBBMFMD;
		JPIJPDELMIH = FAGMGGJEEDO.JPIJPDELMIH;
		JBNAALBJGJI = FAGMGGJEEDO.JBNAALBJGJI;
		EIKIEKDJDIN = FAGMGGJEEDO.EIKIEKDJDIN;
		DLAGNHHDANG = FAGMGGJEEDO.DLAGNHHDANG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KJJMGKGAOAK FAGMGGJEEDO)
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
		if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
		{
			return false;
		}
		if (MGCIMBFOPEC != FAGMGGJEEDO.MGCIMBFOPEC)
		{
			return false;
		}
		if (GPBJEJBJEGD != FAGMGGJEEDO.GPBJEJBJEGD)
		{
			return false;
		}
		if (AIDPJEAJFIO != FAGMGGJEEDO.AIDPJEAJFIO)
		{
			return false;
		}
		if (NOIONHMEMJM != FAGMGGJEEDO.NOIONHMEMJM)
		{
			return false;
		}
		if (IELALKMFKPN != FAGMGGJEEDO.IELALKMFKPN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KJJMGKGAOAK()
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
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MCGAGLHLLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
		}
		if (MGCIMBFOPEC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MGCIMBFOPEC);
		}
		if (GPBJEJBJEGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPBJEJBJEGD);
		}
		if (AIDPJEAJFIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AIDPJEAJFIO);
		}
		if (NOIONHMEMJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NOIONHMEMJM);
		}
		if (IELALKMFKPN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IELALKMFKPN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		if (MCGAGLHLLPG != 0)
		{
			num ^= MCGAGLHLLPG.GetHashCode();
		}
		if (MGCIMBFOPEC != 0L)
		{
			num ^= MGCIMBFOPEC.GetHashCode();
		}
		if (GPBJEJBJEGD != 0)
		{
			num ^= GPBJEJBJEGD.GetHashCode();
		}
		if (AIDPJEAJFIO != 0)
		{
			num ^= AIDPJEAJFIO.GetHashCode();
		}
		if (NOIONHMEMJM != 0)
		{
			num ^= NOIONHMEMJM.GetHashCode();
		}
		if (IELALKMFKPN != 0L)
		{
			num ^= IELALKMFKPN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KJJMGKGAOAK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
			{
				MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
			}
			if (FAGMGGJEEDO.MGCIMBFOPEC != 0L)
			{
				MGCIMBFOPEC = FAGMGGJEEDO.MGCIMBFOPEC;
			}
			if (FAGMGGJEEDO.GPBJEJBJEGD != 0)
			{
				GPBJEJBJEGD = FAGMGGJEEDO.GPBJEJBJEGD;
			}
			if (FAGMGGJEEDO.AIDPJEAJFIO != 0)
			{
				AIDPJEAJFIO = FAGMGGJEEDO.AIDPJEAJFIO;
			}
			if (FAGMGGJEEDO.NOIONHMEMJM != 0)
			{
				NOIONHMEMJM = FAGMGGJEEDO.NOIONHMEMJM;
			}
			if (FAGMGGJEEDO.IELALKMFKPN != 0L)
			{
				IELALKMFKPN = FAGMGGJEEDO.IELALKMFKPN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
		}
		if (MGCIMBFOPEC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(MGCIMBFOPEC);
		}
		if (GPBJEJBJEGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GPBJEJBJEGD);
		}
		if (AIDPJEAJFIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(AIDPJEAJFIO);
		}
		if (NOIONHMEMJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NOIONHMEMJM);
		}
		if (IELALKMFKPN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt64(IELALKMFKPN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KJJMGKGAOAK);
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
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MGCIMBFOPEC = NJLELAOLJLP.ReadUInt64();
				break;
			case 32u:
				GPBJEJBJEGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				AIDPJEAJFIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NOIONHMEMJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				IELALKMFKPN = NJLELAOLJLP.ReadUInt64();
				break;
			}
		}
	}
}
