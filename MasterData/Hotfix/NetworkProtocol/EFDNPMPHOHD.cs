using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EFDNPMPHOHD : IMessage<EFDNPMPHOHD>, IMessage, IEquatable<EFDNPMPHOHD>, IDeepCloneable<EFDNPMPHOHD>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class NLKNHPGDKJB
	{
		public sealed class HLAJGBKMLBA : IMessage<HLAJGBKMLBA>, IMessage, IEquatable<HLAJGBKMLBA>, IDeepCloneable<HLAJGBKMLBA>, IBufferMessage
		{
			private static readonly MessageParser<HLAJGBKMLBA> MMNJJHHIGGP = new MessageParser<HLAJGBKMLBA>(() => new HLAJGBKMLBA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PJONMCCCBBM = 1;

			private uint APJLOOIEFKI;

			public const int JLCOCOHNBNC = 2;

			private uint NBIOPBKHAGF;

			public const int LIBCHMICBMJ = 3;

			private uint DMFALCOONOL;

			public const int EJOKPOGLHOE = 4;

			private ulong AKEIIHNAOKB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<HLAJGBKMLBA> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => EFDNPMPHOHD.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint MFBEFLKHIHE
			{
				get
				{
					return APJLOOIEFKI;
				}
				set
				{
					APJLOOIEFKI = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint HMDNBAFCKDC
			{
				get
				{
					return NBIOPBKHAGF;
				}
				set
				{
					NBIOPBKHAGF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint KBEJIBLKNKM
			{
				get
				{
					return DMFALCOONOL;
				}
				set
				{
					DMFALCOONOL = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ulong CINGKCFMPDI
			{
				get
				{
					return AKEIIHNAOKB;
				}
				set
				{
					AKEIIHNAOKB = value;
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
			public HLAJGBKMLBA()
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
			public int CalculateSize()
			{
				int num = 0;
				if (MFBEFLKHIHE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MFBEFLKHIHE);
				}
				if (HMDNBAFCKDC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HMDNBAFCKDC);
				}
				if (KBEJIBLKNKM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KBEJIBLKNKM);
				}
				if (CINGKCFMPDI != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(CINGKCFMPDI);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HLAJGBKMLBA Clone()
			{
				return new HLAJGBKMLBA(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HLAJGBKMLBA(HLAJGBKMLBA FAGMGGJEEDO)
				: this()
			{
				APJLOOIEFKI = FAGMGGJEEDO.APJLOOIEFKI;
				NBIOPBKHAGF = FAGMGGJEEDO.NBIOPBKHAGF;
				DMFALCOONOL = FAGMGGJEEDO.DMFALCOONOL;
				AKEIIHNAOKB = FAGMGGJEEDO.AKEIIHNAOKB;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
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
						MFBEFLKHIHE = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						HMDNBAFCKDC = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						KBEJIBLKNKM = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						CINGKCFMPDI = NJLELAOLJLP.ReadUInt64();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MFBEFLKHIHE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(MFBEFLKHIHE);
				}
				if (HMDNBAFCKDC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(HMDNBAFCKDC);
				}
				if (KBEJIBLKNKM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(KBEJIBLKNKM);
				}
				if (CINGKCFMPDI != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt64(CINGKCFMPDI);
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
				return Equals(FAGMGGJEEDO as HLAJGBKMLBA);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HLAJGBKMLBA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MFBEFLKHIHE != FAGMGGJEEDO.MFBEFLKHIHE)
				{
					return false;
				}
				if (HMDNBAFCKDC != FAGMGGJEEDO.HMDNBAFCKDC)
				{
					return false;
				}
				if (KBEJIBLKNKM != FAGMGGJEEDO.KBEJIBLKNKM)
				{
					return false;
				}
				if (CINGKCFMPDI != FAGMGGJEEDO.CINGKCFMPDI)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (MFBEFLKHIHE != 0)
				{
					num ^= MFBEFLKHIHE.GetHashCode();
				}
				if (HMDNBAFCKDC != 0)
				{
					num ^= HMDNBAFCKDC.GetHashCode();
				}
				if (KBEJIBLKNKM != 0)
				{
					num ^= KBEJIBLKNKM.GetHashCode();
				}
				if (CINGKCFMPDI != 0L)
				{
					num ^= CINGKCFMPDI.GetHashCode();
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
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(HLAJGBKMLBA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MFBEFLKHIHE != 0)
					{
						MFBEFLKHIHE = FAGMGGJEEDO.MFBEFLKHIHE;
					}
					if (FAGMGGJEEDO.HMDNBAFCKDC != 0)
					{
						HMDNBAFCKDC = FAGMGGJEEDO.HMDNBAFCKDC;
					}
					if (FAGMGGJEEDO.KBEJIBLKNKM != 0)
					{
						KBEJIBLKNKM = FAGMGGJEEDO.KBEJIBLKNKM;
					}
					if (FAGMGGJEEDO.CINGKCFMPDI != 0L)
					{
						CINGKCFMPDI = FAGMGGJEEDO.CINGKCFMPDI;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}
		}
	}

	private static readonly MessageParser<EFDNPMPHOHD> MMNJJHHIGGP = new MessageParser<EFDNPMPHOHD>(() => new EFDNPMPHOHD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKOGKOHIKOL = 2;

	private NLKNHPGDKJB.HLAJGBKMLBA AAMBJCCDHAK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EFDNPMPHOHD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(41);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NLKNHPGDKJB.HLAJGBKMLBA AHAJGMLIJFK
	{
		get
		{
			return AAMBJCCDHAK;
		}
		set
		{
			AAMBJCCDHAK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 18)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				continue;
			}
			if (AAMBJCCDHAK == null)
			{
				AHAJGMLIJFK = new NLKNHPGDKJB.HLAJGBKMLBA();
			}
			NJLELAOLJLP.ReadMessage(AHAJGMLIJFK);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (AAMBJCCDHAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(AHAJGMLIJFK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EFDNPMPHOHD Clone()
	{
		return new EFDNPMPHOHD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EFDNPMPHOHD(EFDNPMPHOHD FAGMGGJEEDO)
		: this()
	{
		AAMBJCCDHAK = ((FAGMGGJEEDO.AAMBJCCDHAK != null) ? FAGMGGJEEDO.AAMBJCCDHAK.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EFDNPMPHOHD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.AAMBJCCDHAK != null)
		{
			if (AAMBJCCDHAK == null)
			{
				AHAJGMLIJFK = new NLKNHPGDKJB.HLAJGBKMLBA();
			}
			AHAJGMLIJFK.MergeFrom(FAGMGGJEEDO.AHAJGMLIJFK);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AAMBJCCDHAK != null)
		{
			num ^= AHAJGMLIJFK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EFDNPMPHOHD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(AHAJGMLIJFK, FAGMGGJEEDO.AHAJGMLIJFK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EFDNPMPHOHD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (AAMBJCCDHAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AHAJGMLIJFK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EFDNPMPHOHD()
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
