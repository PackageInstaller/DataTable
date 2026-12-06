using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JABKDKLPKKF : IMessage<JABKDKLPKKF>, IMessage, IEquatable<JABKDKLPKKF>, IDeepCloneable<JABKDKLPKKF>, IBufferMessage, DJNHOCIIBMF
{
	public enum GNEKAECNIHH
	{
		None = 0,
		Motorcycle = 4
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class GACFNPJILNB
	{
		public sealed class LDJLMJNELBJ : IMessage<LDJLMJNELBJ>, IMessage, IEquatable<LDJLMJNELBJ>, IDeepCloneable<LDJLMJNELBJ>, IBufferMessage
		{
			private static readonly MessageParser<LDJLMJNELBJ> MMNJJHHIGGP = new MessageParser<LDJLMJNELBJ>(() => new LDJLMJNELBJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CLBDKGGIIGK = 1;

			private uint CILLLGLGPHK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LDJLMJNELBJ> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JABKDKLPKKF.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint EMBCIGDFDOG
			{
				get
				{
					return CILLLGLGPHK;
				}
				set
				{
					CILLLGLGPHK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LDJLMJNELBJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (EMBCIGDFDOG != FAGMGGJEEDO.EMBCIGDFDOG)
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
				if (EMBCIGDFDOG != 0)
				{
					num ^= EMBCIGDFDOG.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
						EMBCIGDFDOG = NJLELAOLJLP.ReadUInt32();
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LDJLMJNELBJ()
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
			public LDJLMJNELBJ(LDJLMJNELBJ FAGMGGJEEDO)
				: this()
			{
				CILLLGLGPHK = FAGMGGJEEDO.CILLLGLGPHK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LDJLMJNELBJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.EMBCIGDFDOG != 0)
					{
						EMBCIGDFDOG = FAGMGGJEEDO.EMBCIGDFDOG;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (EMBCIGDFDOG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EMBCIGDFDOG);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LDJLMJNELBJ Clone()
			{
				return new LDJLMJNELBJ(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LDJLMJNELBJ);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (EMBCIGDFDOG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(EMBCIGDFDOG);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}
	}

	private static readonly MessageParser<JABKDKLPKKF> MMNJJHHIGGP = new MessageParser<JABKDKLPKKF>(() => new JABKDKLPKKF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int KKCODGOKNFC = 2;

	private uint MBCKKJCEDDP;

	public const int IFDGBIKAIDP = 3;

	private uint ECGNGHNHPJI;

	public const int PEMDBFOMAEL = 4;

	private object IPBAMDFKMMK;

	private GNEKAECNIHH MGHIEIPIEPH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JABKDKLPKKF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(109);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HGECGHMPGJA
	{
		get
		{
			return MBCKKJCEDDP;
		}
		set
		{
			MBCKKJCEDDP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BOEJKPDMCBH
	{
		get
		{
			return ECGNGHNHPJI;
		}
		set
		{
			ECGNGHNHPJI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GACFNPJILNB.LDJLMJNELBJ FFALIINJPKO
	{
		get
		{
			if (MGHIEIPIEPH != GNEKAECNIHH.Motorcycle)
			{
				return null;
			}
			return (GACFNPJILNB.LDJLMJNELBJ)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? GNEKAECNIHH.Motorcycle : GNEKAECNIHH.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GNEKAECNIHH IEFGLJHAPNI => MGHIEIPIEPH;

	public uint KGGCAEPMFHB()
	{
		return 23257u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void AKOKLCPIBAD()
	{
		MGHIEIPIEPH = GNEKAECNIHH.None;
		IPBAMDFKMMK = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HGECGHMPGJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
			{
				GACFNPJILNB.LDJLMJNELBJ lDJLMJNELBJ = new GACFNPJILNB.LDJLMJNELBJ();
				if (MGHIEIPIEPH == GNEKAECNIHH.Motorcycle)
				{
					lDJLMJNELBJ.MergeFrom(FFALIINJPKO);
				}
				NJLELAOLJLP.ReadMessage(lDJLMJNELBJ);
				FFALIINJPKO = lDJLMJNELBJ;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (HGECGHMPGJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HGECGHMPGJA);
		}
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
		if (MGHIEIPIEPH == GNEKAECNIHH.Motorcycle)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(FFALIINJPKO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (HGECGHMPGJA != 0)
		{
			num ^= HGECGHMPGJA.GetHashCode();
		}
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		if (MGHIEIPIEPH == GNEKAECNIHH.Motorcycle)
		{
			num ^= FFALIINJPKO.GetHashCode();
		}
		num ^= (int)MGHIEIPIEPH;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (HGECGHMPGJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGECGHMPGJA);
		}
		if (BOEJKPDMCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		if (MGHIEIPIEPH == GNEKAECNIHH.Motorcycle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFALIINJPKO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JABKDKLPKKF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JABKDKLPKKF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (HGECGHMPGJA != FAGMGGJEEDO.HGECGHMPGJA)
		{
			return false;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
		{
			return false;
		}
		if (!object.Equals(FFALIINJPKO, FAGMGGJEEDO.FFALIINJPKO))
		{
			return false;
		}
		if (IEFGLJHAPNI != FAGMGGJEEDO.IEFGLJHAPNI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JABKDKLPKKF(JABKDKLPKKF FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		MBCKKJCEDDP = FAGMGGJEEDO.MBCKKJCEDDP;
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
		GNEKAECNIHH gNEKAECNIHH = FAGMGGJEEDO.IEFGLJHAPNI;
		if (gNEKAECNIHH == GNEKAECNIHH.Motorcycle)
		{
			FFALIINJPKO = FAGMGGJEEDO.FFALIINJPKO.Clone();
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JABKDKLPKKF()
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
	public void MergeFrom(JABKDKLPKKF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
		{
			FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
		}
		if (FAGMGGJEEDO.HGECGHMPGJA != 0)
		{
			HGECGHMPGJA = FAGMGGJEEDO.HGECGHMPGJA;
		}
		if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
		{
			BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
		}
		GNEKAECNIHH gNEKAECNIHH = FAGMGGJEEDO.IEFGLJHAPNI;
		if (gNEKAECNIHH == GNEKAECNIHH.Motorcycle)
		{
			if (FFALIINJPKO == null)
			{
				FFALIINJPKO = new GACFNPJILNB.LDJLMJNELBJ();
			}
			FFALIINJPKO.MergeFrom(FAGMGGJEEDO.FFALIINJPKO);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JABKDKLPKKF Clone()
	{
		return new JABKDKLPKKF(this);
	}
}
