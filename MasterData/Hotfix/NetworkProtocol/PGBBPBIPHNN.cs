using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;
using ProtoCsmsg;

public sealed class PGBBPBIPHNN : IMessage<PGBBPBIPHNN>, IMessage, IEquatable<PGBBPBIPHNN>, IDeepCloneable<PGBBPBIPHNN>, IBufferMessage, DJNHOCIIBMF
{
	public enum OBICCNPJCNC
	{
		None,
		Now,
		BattleResult,
		PlayerRetreated,
		Current
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class INAMAPNFMEM
	{
		public sealed class EOMIMAKHIDD : IMessage<EOMIMAKHIDD>, IMessage, IEquatable<EOMIMAKHIDD>, IDeepCloneable<EOMIMAKHIDD>, IBufferMessage
		{
			private static readonly MessageParser<EOMIMAKHIDD> MMNJJHHIGGP = new MessageParser<EOMIMAKHIDD>(() => new EOMIMAKHIDD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int HEOJLGHLHDE = 1;

			private uint AIPIKJDPOIC;

			public const int NMFLEEAPCEB = 2;

			private uint POBHMBEHOCJ;

			public const int JOGMAPECBPI = 3;

			private uint ADILGLJIKOL;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<EOMIMAKHIDD> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PGBBPBIPHNN.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OHCCHCMLBPH
			{
				get
				{
					return AIPIKJDPOIC;
				}
				set
				{
					AIPIKJDPOIC = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint NIPLNPAHNPP
			{
				get
				{
					return POBHMBEHOCJ;
				}
				set
				{
					POBHMBEHOCJ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint MCIGDBDIPKC
			{
				get
				{
					return ADILGLJIKOL;
				}
				set
				{
					ADILGLJIKOL = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EOMIMAKHIDD(EOMIMAKHIDD FAGMGGJEEDO)
				: this()
			{
				AIPIKJDPOIC = FAGMGGJEEDO.AIPIKJDPOIC;
				POBHMBEHOCJ = FAGMGGJEEDO.POBHMBEHOCJ;
				ADILGLJIKOL = FAGMGGJEEDO.ADILGLJIKOL;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (OHCCHCMLBPH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OHCCHCMLBPH);
				}
				if (NIPLNPAHNPP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NIPLNPAHNPP);
				}
				if (MCIGDBDIPKC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MCIGDBDIPKC);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EOMIMAKHIDD()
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (OHCCHCMLBPH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(OHCCHCMLBPH);
				}
				if (NIPLNPAHNPP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(NIPLNPAHNPP);
				}
				if (MCIGDBDIPKC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(MCIGDBDIPKC);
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
						OHCCHCMLBPH = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						NIPLNPAHNPP = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						MCIGDBDIPKC = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EOMIMAKHIDD Clone()
			{
				return new EOMIMAKHIDD(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(EOMIMAKHIDD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (OHCCHCMLBPH != FAGMGGJEEDO.OHCCHCMLBPH)
				{
					return false;
				}
				if (NIPLNPAHNPP != FAGMGGJEEDO.NIPLNPAHNPP)
				{
					return false;
				}
				if (MCIGDBDIPKC != FAGMGGJEEDO.MCIGDBDIPKC)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (OHCCHCMLBPH != 0)
				{
					num ^= OHCCHCMLBPH.GetHashCode();
				}
				if (NIPLNPAHNPP != 0)
				{
					num ^= NIPLNPAHNPP.GetHashCode();
				}
				if (MCIGDBDIPKC != 0)
				{
					num ^= MCIGDBDIPKC.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(EOMIMAKHIDD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.OHCCHCMLBPH != 0)
					{
						OHCCHCMLBPH = FAGMGGJEEDO.OHCCHCMLBPH;
					}
					if (FAGMGGJEEDO.NIPLNPAHNPP != 0)
					{
						NIPLNPAHNPP = FAGMGGJEEDO.NIPLNPAHNPP;
					}
					if (FAGMGGJEEDO.MCIGDBDIPKC != 0)
					{
						MCIGDBDIPKC = FAGMGGJEEDO.MCIGDBDIPKC;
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as EOMIMAKHIDD);
			}
		}
	}

	private static readonly MessageParser<PGBBPBIPHNN> MMNJJHHIGGP = new MessageParser<PGBBPBIPHNN>(() => new PGBBPBIPHNN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GAONLKEMEMH = 1;

	public const int MCNDBJMKOHK = 2;

	public const int PPFGPIDMPKM = 3;

	public const int IPFLCKFIDLB = 4;

	private object ADCPJPLDBEE;

	private OBICCNPJCNC FMJKOJJGBMA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PGBBPBIPHNN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(74);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Timestamp GDFGOLLMMHI
	{
		get
		{
			if (FMJKOJJGBMA != OBICCNPJCNC.Now)
			{
				return null;
			}
			return (Timestamp)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((!(value == null)) ? OBICCNPJCNC.Now : OBICCNPJCNC.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public INAMAPNFMEM.EOMIMAKHIDD AKKIOHAPEMJ
	{
		get
		{
			if (FMJKOJJGBMA != OBICCNPJCNC.BattleResult)
			{
				return null;
			}
			return (INAMAPNFMEM.EOMIMAKHIDD)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? OBICCNPJCNC.BattleResult : OBICCNPJCNC.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OHCNKFNGGOE
	{
		get
		{
			if (FMJKOJJGBMA != OBICCNPJCNC.PlayerRetreated)
			{
				return 0u;
			}
			return (uint)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = OBICCNPJCNC.PlayerRetreated;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Timestamp CPBCCELOMJJ
	{
		get
		{
			if (FMJKOJJGBMA != OBICCNPJCNC.Current)
			{
				return null;
			}
			return (Timestamp)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((!(value == null)) ? OBICCNPJCNC.Current : OBICCNPJCNC.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OBICCNPJCNC OCBKOKIHDOB => FMJKOJJGBMA;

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
			case 10u:
			{
				Timestamp timestamp2 = new Timestamp();
				if (FMJKOJJGBMA == OBICCNPJCNC.Now)
				{
					timestamp2.MergeFrom(GDFGOLLMMHI);
				}
				NJLELAOLJLP.ReadMessage(timestamp2);
				GDFGOLLMMHI = timestamp2;
				break;
			}
			case 18u:
			{
				INAMAPNFMEM.EOMIMAKHIDD eOMIMAKHIDD = new INAMAPNFMEM.EOMIMAKHIDD();
				if (FMJKOJJGBMA == OBICCNPJCNC.BattleResult)
				{
					eOMIMAKHIDD.MergeFrom(AKKIOHAPEMJ);
				}
				NJLELAOLJLP.ReadMessage(eOMIMAKHIDD);
				AKKIOHAPEMJ = eOMIMAKHIDD;
				break;
			}
			case 24u:
				OHCNKFNGGOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
			{
				Timestamp timestamp = new Timestamp();
				if (FMJKOJJGBMA == OBICCNPJCNC.Current)
				{
					timestamp.MergeFrom(CPBCCELOMJJ);
				}
				NJLELAOLJLP.ReadMessage(timestamp);
				CPBCCELOMJJ = timestamp;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = OBICCNPJCNC.None;
		ADCPJPLDBEE = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FMJKOJJGBMA == OBICCNPJCNC.Now)
		{
			num ^= GDFGOLLMMHI.GetHashCode();
		}
		if (FMJKOJJGBMA == OBICCNPJCNC.BattleResult)
		{
			num ^= AKKIOHAPEMJ.GetHashCode();
		}
		if (FMJKOJJGBMA == OBICCNPJCNC.PlayerRetreated)
		{
			num ^= OHCNKFNGGOE.GetHashCode();
		}
		if (FMJKOJJGBMA == OBICCNPJCNC.Current)
		{
			num ^= CPBCCELOMJJ.GetHashCode();
		}
		num ^= (int)FMJKOJJGBMA;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PGBBPBIPHNN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case OBICCNPJCNC.Now:
			if (GDFGOLLMMHI == null)
			{
				GDFGOLLMMHI = new Timestamp();
			}
			GDFGOLLMMHI.MergeFrom(FAGMGGJEEDO.GDFGOLLMMHI);
			break;
		case OBICCNPJCNC.BattleResult:
			if (AKKIOHAPEMJ == null)
			{
				AKKIOHAPEMJ = new INAMAPNFMEM.EOMIMAKHIDD();
			}
			AKKIOHAPEMJ.MergeFrom(FAGMGGJEEDO.AKKIOHAPEMJ);
			break;
		case OBICCNPJCNC.PlayerRetreated:
			OHCNKFNGGOE = FAGMGGJEEDO.OHCNKFNGGOE;
			break;
		case OBICCNPJCNC.Current:
			if (CPBCCELOMJJ == null)
			{
				CPBCCELOMJJ = new Timestamp();
			}
			CPBCCELOMJJ.MergeFrom(FAGMGGJEEDO.CPBCCELOMJJ);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FMJKOJJGBMA == OBICCNPJCNC.Now)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(GDFGOLLMMHI);
		}
		if (FMJKOJJGBMA == OBICCNPJCNC.BattleResult)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(AKKIOHAPEMJ);
		}
		if (FMJKOJJGBMA == OBICCNPJCNC.PlayerRetreated)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OHCNKFNGGOE);
		}
		if (FMJKOJJGBMA == OBICCNPJCNC.Current)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(CPBCCELOMJJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FMJKOJJGBMA == OBICCNPJCNC.Now)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GDFGOLLMMHI);
		}
		if (FMJKOJJGBMA == OBICCNPJCNC.BattleResult)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AKKIOHAPEMJ);
		}
		if (FMJKOJJGBMA == OBICCNPJCNC.PlayerRetreated)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHCNKFNGGOE);
		}
		if (FMJKOJJGBMA == OBICCNPJCNC.Current)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CPBCCELOMJJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 20004u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PGBBPBIPHNN()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGBBPBIPHNN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PGBBPBIPHNN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(GDFGOLLMMHI, FAGMGGJEEDO.GDFGOLLMMHI))
		{
			return false;
		}
		if (!object.Equals(AKKIOHAPEMJ, FAGMGGJEEDO.AKKIOHAPEMJ))
		{
			return false;
		}
		if (OHCNKFNGGOE != FAGMGGJEEDO.OHCNKFNGGOE)
		{
			return false;
		}
		if (!object.Equals(CPBCCELOMJJ, FAGMGGJEEDO.CPBCCELOMJJ))
		{
			return false;
		}
		if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PGBBPBIPHNN(PGBBPBIPHNN FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case OBICCNPJCNC.Now:
			GDFGOLLMMHI = FAGMGGJEEDO.GDFGOLLMMHI.Clone();
			break;
		case OBICCNPJCNC.BattleResult:
			AKKIOHAPEMJ = FAGMGGJEEDO.AKKIOHAPEMJ.Clone();
			break;
		case OBICCNPJCNC.PlayerRetreated:
			OHCNKFNGGOE = FAGMGGJEEDO.OHCNKFNGGOE;
			break;
		case OBICCNPJCNC.Current:
			CPBCCELOMJJ = FAGMGGJEEDO.CPBCCELOMJJ.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGBBPBIPHNN Clone()
	{
		return new PGBBPBIPHNN(this);
	}
}
