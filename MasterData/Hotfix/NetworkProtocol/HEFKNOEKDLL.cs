using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HEFKNOEKDLL : IMessage<HEFKNOEKDLL>, IMessage, IEquatable<HEFKNOEKDLL>, IDeepCloneable<HEFKNOEKDLL>, IBufferMessage
{
	public enum NJNEAIDFIGO
	{
		None = 0,
		CheckIn = 50
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class AHGOIEGJJLB
	{
		public sealed class NMOENBEFOPC : IMessage<NMOENBEFOPC>, IMessage, IEquatable<NMOENBEFOPC>, IDeepCloneable<NMOENBEFOPC>, IBufferMessage
		{
			private static readonly MessageParser<NMOENBEFOPC> MMNJJHHIGGP = new MessageParser<NMOENBEFOPC>(() => new NMOENBEFOPC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EJOKPOGLHOE = 1;

			private long AKEIIHNAOKB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NMOENBEFOPC> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HEFKNOEKDLL.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long CINGKCFMPDI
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NMOENBEFOPC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.CINGKCFMPDI != 0L)
					{
						CINGKCFMPDI = FAGMGGJEEDO.CINGKCFMPDI;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (CINGKCFMPDI != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(CINGKCFMPDI);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NMOENBEFOPC(NMOENBEFOPC FAGMGGJEEDO)
				: this()
			{
				AKEIIHNAOKB = FAGMGGJEEDO.AKEIIHNAOKB;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (CINGKCFMPDI != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt64(CINGKCFMPDI);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NMOENBEFOPC);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NMOENBEFOPC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (CINGKCFMPDI != FAGMGGJEEDO.CINGKCFMPDI)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NMOENBEFOPC Clone()
			{
				return new NMOENBEFOPC(this);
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
					if (num != 8)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						CINGKCFMPDI = NJLELAOLJLP.ReadInt64();
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NMOENBEFOPC()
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

	private static readonly MessageParser<HEFKNOEKDLL> MMNJJHHIGGP = new MessageParser<HEFKNOEKDLL>(() => new HEFKNOEKDLL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NMAOHKLJBGJ = 50;

	private object IFGEKNPHOLG;

	private NJNEAIDFIGO NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HEFKNOEKDLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BaseReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AHGOIEGJJLB.NMOENBEFOPC ANPDBMJHFLC
	{
		get
		{
			if (NFMKFPDAPIK != NJNEAIDFIGO.CheckIn)
			{
				return null;
			}
			return (AHGOIEGJJLB.NMOENBEFOPC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? NJNEAIDFIGO.CheckIn : NJNEAIDFIGO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NJNEAIDFIGO BMNIEEOHEIA => NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HEFKNOEKDLL(HEFKNOEKDLL FAGMGGJEEDO)
		: this()
	{
		NJNEAIDFIGO nJNEAIDFIGO = FAGMGGJEEDO.BMNIEEOHEIA;
		if (nJNEAIDFIGO == NJNEAIDFIGO.CheckIn)
		{
			ANPDBMJHFLC = FAGMGGJEEDO.ANPDBMJHFLC.Clone();
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = NJNEAIDFIGO.None;
		IFGEKNPHOLG = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HEFKNOEKDLL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 402)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				continue;
			}
			AHGOIEGJJLB.NMOENBEFOPC nMOENBEFOPC = new AHGOIEGJJLB.NMOENBEFOPC();
			if (NFMKFPDAPIK == NJNEAIDFIGO.CheckIn)
			{
				nMOENBEFOPC.MergeFrom(ANPDBMJHFLC);
			}
			NJLELAOLJLP.ReadMessage(nMOENBEFOPC);
			ANPDBMJHFLC = nMOENBEFOPC;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NFMKFPDAPIK == NJNEAIDFIGO.CheckIn)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ANPDBMJHFLC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NFMKFPDAPIK == NJNEAIDFIGO.CheckIn)
		{
			PIDKCNDGKEF.WriteRawTag(146, 3);
			PIDKCNDGKEF.WriteMessage(ANPDBMJHFLC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HEFKNOEKDLL()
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
	public bool Equals(HEFKNOEKDLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(ANPDBMJHFLC, FAGMGGJEEDO.ANPDBMJHFLC))
		{
			return false;
		}
		if (BMNIEEOHEIA != FAGMGGJEEDO.BMNIEEOHEIA)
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
	public override int GetHashCode()
	{
		int num = 1;
		if (NFMKFPDAPIK == NJNEAIDFIGO.CheckIn)
		{
			num ^= ANPDBMJHFLC.GetHashCode();
		}
		num ^= (int)NFMKFPDAPIK;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HEFKNOEKDLL Clone()
	{
		return new HEFKNOEKDLL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HEFKNOEKDLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		NJNEAIDFIGO nJNEAIDFIGO = FAGMGGJEEDO.BMNIEEOHEIA;
		if (nJNEAIDFIGO == NJNEAIDFIGO.CheckIn)
		{
			if (ANPDBMJHFLC == null)
			{
				ANPDBMJHFLC = new AHGOIEGJJLB.NMOENBEFOPC();
			}
			ANPDBMJHFLC.MergeFrom(FAGMGGJEEDO.ANPDBMJHFLC);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
