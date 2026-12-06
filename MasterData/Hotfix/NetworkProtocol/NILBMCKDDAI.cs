using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NILBMCKDDAI : IMessage<NILBMCKDDAI>, IMessage, IEquatable<NILBMCKDDAI>, IDeepCloneable<NILBMCKDDAI>, IBufferMessage
{
	public enum DLJAJBEJBIC
	{
		None,
		StageGuild
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class LOLKEJGMMIO
	{
		public sealed class OMPHEFLHMPP : IMessage<OMPHEFLHMPP>, IMessage, IEquatable<OMPHEFLHMPP>, IDeepCloneable<OMPHEFLHMPP>, IBufferMessage
		{
			private static readonly MessageParser<OMPHEFLHMPP> MMNJJHHIGGP = new MessageParser<OMPHEFLHMPP>(() => new OMPHEFLHMPP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OAGMJJIGLHF = 1;

			private uint EMPOALIKOMG;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<OMPHEFLHMPP> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NILBMCKDDAI.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint MCECGOJNAPA
			{
				get
				{
					return EMPOALIKOMG;
				}
				set
				{
					EMPOALIKOMG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as OMPHEFLHMPP);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OMPHEFLHMPP Clone()
			{
				return new OMPHEFLHMPP(this);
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
						MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (MCECGOJNAPA != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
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
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MCECGOJNAPA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OMPHEFLHMPP(OMPHEFLHMPP FAGMGGJEEDO)
				: this()
			{
				EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OMPHEFLHMPP()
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
			public bool Equals(OMPHEFLHMPP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(OMPHEFLHMPP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MCECGOJNAPA != 0)
					{
						MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (MCECGOJNAPA != 0)
				{
					num ^= MCECGOJNAPA.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<NILBMCKDDAI> MMNJJHHIGGP = new MessageParser<NILBMCKDDAI>(() => new NILBMCKDDAI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JABPEPMJAGM = 1;

	private object PDHPHNAAMCN;

	private DLJAJBEJBIC KMFNELINNKP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NILBMCKDDAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(13);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LOLKEJGMMIO.OMPHEFLHMPP ACMEIEALJFB
	{
		get
		{
			if (KMFNELINNKP != DLJAJBEJBIC.StageGuild)
			{
				return null;
			}
			return (LOLKEJGMMIO.OMPHEFLHMPP)PDHPHNAAMCN;
		}
		set
		{
			PDHPHNAAMCN = value;
			KMFNELINNKP = ((value != null) ? DLJAJBEJBIC.StageGuild : DLJAJBEJBIC.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DLJAJBEJBIC PMFABMFJHIA => KMFNELINNKP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				continue;
			}
			LOLKEJGMMIO.OMPHEFLHMPP oMPHEFLHMPP = new LOLKEJGMMIO.OMPHEFLHMPP();
			if (KMFNELINNKP == DLJAJBEJBIC.StageGuild)
			{
				oMPHEFLHMPP.MergeFrom(ACMEIEALJFB);
			}
			NJLELAOLJLP.ReadMessage(oMPHEFLHMPP);
			ACMEIEALJFB = oMPHEFLHMPP;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KMFNELINNKP == DLJAJBEJBIC.StageGuild)
		{
			num ^= ACMEIEALJFB.GetHashCode();
		}
		num ^= (int)KMFNELINNKP;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NILBMCKDDAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(ACMEIEALJFB, FAGMGGJEEDO.ACMEIEALJFB))
		{
			return false;
		}
		if (PMFABMFJHIA != FAGMGGJEEDO.PMFABMFJHIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KMFNELINNKP == DLJAJBEJBIC.StageGuild)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(ACMEIEALJFB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MMOPNDKHOPL()
	{
		KMFNELINNKP = DLJAJBEJBIC.None;
		PDHPHNAAMCN = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NILBMCKDDAI Clone()
	{
		return new NILBMCKDDAI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NILBMCKDDAI()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KMFNELINNKP == DLJAJBEJBIC.StageGuild)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ACMEIEALJFB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
		return Equals(FAGMGGJEEDO as NILBMCKDDAI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NILBMCKDDAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		DLJAJBEJBIC dLJAJBEJBIC = FAGMGGJEEDO.PMFABMFJHIA;
		if (dLJAJBEJBIC == DLJAJBEJBIC.StageGuild)
		{
			if (ACMEIEALJFB == null)
			{
				ACMEIEALJFB = new LOLKEJGMMIO.OMPHEFLHMPP();
			}
			ACMEIEALJFB.MergeFrom(FAGMGGJEEDO.ACMEIEALJFB);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NILBMCKDDAI(NILBMCKDDAI FAGMGGJEEDO)
		: this()
	{
		DLJAJBEJBIC dLJAJBEJBIC = FAGMGGJEEDO.PMFABMFJHIA;
		if (dLJAJBEJBIC == DLJAJBEJBIC.StageGuild)
		{
			ACMEIEALJFB = FAGMGGJEEDO.ACMEIEALJFB.Clone();
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
