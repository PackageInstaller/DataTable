using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CNBHDHJFNKP : IMessage<CNBHDHJFNKP>, IMessage, IEquatable<CNBHDHJFNKP>, IDeepCloneable<CNBHDHJFNKP>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class PEOCHLMMPCB
	{
		public sealed class LNDNDEGDBOP : IMessage<LNDNDEGDBOP>, IMessage, IEquatable<LNDNDEGDBOP>, IDeepCloneable<LNDNDEGDBOP>, IBufferMessage
		{
			private static readonly MessageParser<LNDNDEGDBOP> MMNJJHHIGGP = new MessageParser<LNDNDEGDBOP>(() => new LNDNDEGDBOP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int IAPCGBPLHMN = 1;

			private static readonly MapField<uint, HJJBEMBKFIA>.Codec FLNNOHPNDII = new MapField<uint, HJJBEMBKFIA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HJJBEMBKFIA.IDHIIDONIOL), 10u);

			private readonly MapField<uint, HJJBEMBKFIA> CDIONDPMLKA = new MapField<uint, HJJBEMBKFIA>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LNDNDEGDBOP> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => CNBHDHJFNKP.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, HJJBEMBKFIA> NOHBAMKFEMK => CDIONDPMLKA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= NOHBAMKFEMK.GetHashCode();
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				CDIONDPMLKA.WriteTo(ref PIDKCNDGKEF, FLNNOHPNDII);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						CDIONDPMLKA.AddEntriesFrom(ref NJLELAOLJLP, FLNNOHPNDII);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LNDNDEGDBOP()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LNDNDEGDBOP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!NOHBAMKFEMK.Equals(FAGMGGJEEDO.NOHBAMKFEMK))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += CDIONDPMLKA.CalculateSize(FLNNOHPNDII);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LNDNDEGDBOP Clone()
			{
				return new LNDNDEGDBOP(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LNDNDEGDBOP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					CDIONDPMLKA.Add(FAGMGGJEEDO.CDIONDPMLKA);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LNDNDEGDBOP);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LNDNDEGDBOP(LNDNDEGDBOP FAGMGGJEEDO)
				: this()
			{
				CDIONDPMLKA = FAGMGGJEEDO.CDIONDPMLKA.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class HJJBEMBKFIA : IMessage<HJJBEMBKFIA>, IMessage, IEquatable<HJJBEMBKFIA>, IDeepCloneable<HJJBEMBKFIA>, IBufferMessage
		{
			private static readonly MessageParser<HJJBEMBKFIA> MMNJJHHIGGP = new MessageParser<HJJBEMBKFIA>(() => new HJJBEMBKFIA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GHHNNDEEFHB = 1;

			private static readonly MapField<uint, uint>.Codec AOGAPJCKBFG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

			private readonly MapField<uint, uint> HKAOJOMNHJF = new MapField<uint, uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<HJJBEMBKFIA> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => CNBHDHJFNKP.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, uint> OJIINIMNNCL => HKAOJOMNHJF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HJJBEMBKFIA);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						HKAOJOMNHJF.AddEntriesFrom(ref NJLELAOLJLP, AOGAPJCKBFG);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(HJJBEMBKFIA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					HKAOJOMNHJF.Add(FAGMGGJEEDO.HKAOJOMNHJF);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(HJJBEMBKFIA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!OJIINIMNNCL.Equals(FAGMGGJEEDO.OJIINIMNNCL))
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
				num ^= OJIINIMNNCL.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HJJBEMBKFIA()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += HKAOJOMNHJF.CalculateSize(AOGAPJCKBFG);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				HKAOJOMNHJF.WriteTo(ref PIDKCNDGKEF, AOGAPJCKBFG);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HJJBEMBKFIA Clone()
			{
				return new HJJBEMBKFIA(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HJJBEMBKFIA(HJJBEMBKFIA FAGMGGJEEDO)
				: this()
			{
				HKAOJOMNHJF = FAGMGGJEEDO.HKAOJOMNHJF.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<CNBHDHJFNKP> MMNJJHHIGGP = new MessageParser<CNBHDHJFNKP>(() => new CNBHDHJFNKP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KBEGLIPKGOA = 1;

	private static readonly MapField<uint, PEOCHLMMPCB.LNDNDEGDBOP>.Codec DOEPGIEFCKP = new MapField<uint, PEOCHLMMPCB.LNDNDEGDBOP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PEOCHLMMPCB.LNDNDEGDBOP.IDHIIDONIOL), 10u);

	private readonly MapField<uint, PEOCHLMMPCB.LNDNDEGDBOP> MIGGOPPHIMB = new MapField<uint, PEOCHLMMPCB.LNDNDEGDBOP>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CNBHDHJFNKP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDishReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, PEOCHLMMPCB.LNDNDEGDBOP> KOGFPKJFJMG => MIGGOPPHIMB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CNBHDHJFNKP(CNBHDHJFNKP FAGMGGJEEDO)
		: this()
	{
		MIGGOPPHIMB = FAGMGGJEEDO.MIGGOPPHIMB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CNBHDHJFNKP Clone()
	{
		return new CNBHDHJFNKP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				MIGGOPPHIMB.AddEntriesFrom(ref NJLELAOLJLP, DOEPGIEFCKP);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MIGGOPPHIMB.WriteTo(ref PIDKCNDGKEF, DOEPGIEFCKP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNBHDHJFNKP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CNBHDHJFNKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MIGGOPPHIMB.Add(FAGMGGJEEDO.MIGGOPPHIMB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KOGFPKJFJMG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MIGGOPPHIMB.CalculateSize(DOEPGIEFCKP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CNBHDHJFNKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!KOGFPKJFJMG.Equals(FAGMGGJEEDO.KOGFPKJFJMG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CNBHDHJFNKP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
