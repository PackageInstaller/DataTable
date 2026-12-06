using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MHFIKIPKGJJ : IMessage<MHFIKIPKGJJ>, IMessage, IEquatable<MHFIKIPKGJJ>, IDeepCloneable<MHFIKIPKGJJ>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class INDNEIBFNCC
	{
		public sealed class OGFEENHFKCB : IMessage<OGFEENHFKCB>, IMessage, IEquatable<OGFEENHFKCB>, IDeepCloneable<OGFEENHFKCB>, IBufferMessage
		{
			private static readonly MessageParser<OGFEENHFKCB> MMNJJHHIGGP = new MessageParser<OGFEENHFKCB>(() => new OGFEENHFKCB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BEGBLHENJHM = 1;

			private uint LOFIGDBOIND;

			public const int CFIKHIBCKCI = 2;

			private uint LOJNGGLGEEC;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<OGFEENHFKCB> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => MHFIKIPKGJJ.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint AEBGIGLHENM
			{
				get
				{
					return LOFIGDBOIND;
				}
				set
				{
					LOFIGDBOIND = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint NAEJIDJEDKH
			{
				get
				{
					return LOJNGGLGEEC;
				}
				set
				{
					LOJNGGLGEEC = value;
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
						AEBGIGLHENM = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						NAEJIDJEDKH = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as OGFEENHFKCB);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (AEBGIGLHENM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(AEBGIGLHENM);
				}
				if (NAEJIDJEDKH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(NAEJIDJEDKH);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (AEBGIGLHENM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(AEBGIGLHENM);
				}
				if (NAEJIDJEDKH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NAEJIDJEDKH);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OGFEENHFKCB()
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
			public OGFEENHFKCB(OGFEENHFKCB FAGMGGJEEDO)
				: this()
			{
				LOFIGDBOIND = FAGMGGJEEDO.LOFIGDBOIND;
				LOJNGGLGEEC = FAGMGGJEEDO.LOJNGGLGEEC;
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
			public override int GetHashCode()
			{
				int num = 1;
				if (AEBGIGLHENM != 0)
				{
					num ^= AEBGIGLHENM.GetHashCode();
				}
				if (NAEJIDJEDKH != 0)
				{
					num ^= NAEJIDJEDKH.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(OGFEENHFKCB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (AEBGIGLHENM != FAGMGGJEEDO.AEBGIGLHENM)
				{
					return false;
				}
				if (NAEJIDJEDKH != FAGMGGJEEDO.NAEJIDJEDKH)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(OGFEENHFKCB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.AEBGIGLHENM != 0)
					{
						AEBGIGLHENM = FAGMGGJEEDO.AEBGIGLHENM;
					}
					if (FAGMGGJEEDO.NAEJIDJEDKH != 0)
					{
						NAEJIDJEDKH = FAGMGGJEEDO.NAEJIDJEDKH;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OGFEENHFKCB Clone()
			{
				return new OGFEENHFKCB(this);
			}
		}

		public sealed class AGPKCDDOGJN : IMessage<AGPKCDDOGJN>, IMessage, IEquatable<AGPKCDDOGJN>, IDeepCloneable<AGPKCDDOGJN>, IBufferMessage
		{
			private static readonly MessageParser<AGPKCDDOGJN> MMNJJHHIGGP = new MessageParser<AGPKCDDOGJN>(() => new AGPKCDDOGJN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BEGBLHENJHM = 1;

			private uint LOFIGDBOIND;

			public const int CFIKHIBCKCI = 2;

			private uint LOJNGGLGEEC;

			public const int DHKPMLOPFNI = 3;

			private static readonly FieldCodec<OGFEENHFKCB> NGBKNIDHMDO = FieldCodec.ForMessage(26u, OGFEENHFKCB.IDHIIDONIOL);

			private readonly RepeatedField<OGFEENHFKCB> EPOHEMGDDPC = new RepeatedField<OGFEENHFKCB>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<AGPKCDDOGJN> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => MHFIKIPKGJJ.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint AEBGIGLHENM
			{
				get
				{
					return LOFIGDBOIND;
				}
				set
				{
					LOFIGDBOIND = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint NAEJIDJEDKH
			{
				get
				{
					return LOJNGGLGEEC;
				}
				set
				{
					LOJNGGLGEEC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<OGFEENHFKCB> IGKILMKGMBL => EPOHEMGDDPC;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (AEBGIGLHENM != 0)
				{
					num ^= AEBGIGLHENM.GetHashCode();
				}
				if (NAEJIDJEDKH != 0)
				{
					num ^= NAEJIDJEDKH.GetHashCode();
				}
				num ^= EPOHEMGDDPC.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AGPKCDDOGJN Clone()
			{
				return new AGPKCDDOGJN(this);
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(AGPKCDDOGJN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (AEBGIGLHENM != FAGMGGJEEDO.AEBGIGLHENM)
				{
					return false;
				}
				if (NAEJIDJEDKH != FAGMGGJEEDO.NAEJIDJEDKH)
				{
					return false;
				}
				if (!EPOHEMGDDPC.Equals(FAGMGGJEEDO.EPOHEMGDDPC))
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
						AEBGIGLHENM = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						NAEJIDJEDKH = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
						EPOHEMGDDPC.AddEntriesFrom(ref NJLELAOLJLP, NGBKNIDHMDO);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as AGPKCDDOGJN);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AGPKCDDOGJN(AGPKCDDOGJN FAGMGGJEEDO)
				: this()
			{
				LOFIGDBOIND = FAGMGGJEEDO.LOFIGDBOIND;
				LOJNGGLGEEC = FAGMGGJEEDO.LOJNGGLGEEC;
				EPOHEMGDDPC = FAGMGGJEEDO.EPOHEMGDDPC.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (AEBGIGLHENM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(AEBGIGLHENM);
				}
				if (NAEJIDJEDKH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NAEJIDJEDKH);
				}
				num += EPOHEMGDDPC.CalculateSize(NGBKNIDHMDO);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(AGPKCDDOGJN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.AEBGIGLHENM != 0)
					{
						AEBGIGLHENM = FAGMGGJEEDO.AEBGIGLHENM;
					}
					if (FAGMGGJEEDO.NAEJIDJEDKH != 0)
					{
						NAEJIDJEDKH = FAGMGGJEEDO.NAEJIDJEDKH;
					}
					EPOHEMGDDPC.Add(FAGMGGJEEDO.EPOHEMGDDPC);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AGPKCDDOGJN()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (AEBGIGLHENM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(AEBGIGLHENM);
				}
				if (NAEJIDJEDKH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(NAEJIDJEDKH);
				}
				EPOHEMGDDPC.WriteTo(ref PIDKCNDGKEF, NGBKNIDHMDO);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}
	}

	private static readonly MessageParser<MHFIKIPKGJJ> MMNJJHHIGGP = new MessageParser<MHFIKIPKGJJ>(() => new MHFIKIPKGJJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OGLAIJFCCMC = 1;

	private uint DKPKAHOMFFC;

	public const int HFKNLALJEON = 2;

	private static readonly FieldCodec<INDNEIBFNCC.AGPKCDDOGJN> GPCADLPDHJG = FieldCodec.ForMessage(18u, INDNEIBFNCC.AGPKCDDOGJN.IDHIIDONIOL);

	private readonly RepeatedField<INDNEIBFNCC.AGPKCDDOGJN> IOIMDBBKCKD = new RepeatedField<INDNEIBFNCC.AGPKCDDOGJN>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MHFIKIPKGJJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(43);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJJDGJBHGNC
	{
		get
		{
			return DKPKAHOMFFC;
		}
		set
		{
			DKPKAHOMFFC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<INDNEIBFNCC.AGPKCDDOGJN> CELBPCHDMMA => IOIMDBBKCKD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MHFIKIPKGJJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MHFIKIPKGJJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		if (!IOIMDBBKCKD.Equals(FAGMGGJEEDO.IOIMDBBKCKD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHFIKIPKGJJ()
	{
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
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				IOIMDBBKCKD.AddEntriesFrom(ref NJLELAOLJLP, GPCADLPDHJG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		IOIMDBBKCKD.WriteTo(ref PIDKCNDGKEF, GPCADLPDHJG);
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
		if (BJJDGJBHGNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		num += IOIMDBBKCKD.CalculateSize(GPCADLPDHJG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MHFIKIPKGJJ Clone()
	{
		return new MHFIKIPKGJJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MHFIKIPKGJJ(MHFIKIPKGJJ FAGMGGJEEDO)
		: this()
	{
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		IOIMDBBKCKD = FAGMGGJEEDO.IOIMDBBKCKD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		num ^= IOIMDBBKCKD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MHFIKIPKGJJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
			{
				BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
			}
			IOIMDBBKCKD.Add(FAGMGGJEEDO.IOIMDBBKCKD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
