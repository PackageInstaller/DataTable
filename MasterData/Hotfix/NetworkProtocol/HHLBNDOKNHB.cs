using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HHLBNDOKNHB : IMessage<HHLBNDOKNHB>, IMessage, IEquatable<HHLBNDOKNHB>, IDeepCloneable<HHLBNDOKNHB>, IBufferMessage, DJNHOCIIBMF
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class GBJNJMKBLKK
	{
		public sealed class PKGHAMPOGAJ : IMessage<PKGHAMPOGAJ>, IMessage, IEquatable<PKGHAMPOGAJ>, IDeepCloneable<PKGHAMPOGAJ>, IBufferMessage
		{
			private static readonly MessageParser<PKGHAMPOGAJ> MMNJJHHIGGP = new MessageParser<PKGHAMPOGAJ>(() => new PKGHAMPOGAJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CDMDIOLBCIF = 1;

			private static readonly FieldCodec<uint> HEGDLBPMENG = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> BHGCLFCOJDO = new RepeatedField<uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<PKGHAMPOGAJ> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => HHLBNDOKNHB.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> DMPHBCMIKDG => BHGCLFCOJDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						BHGCLFCOJDO.AddEntriesFrom(ref NJLELAOLJLP, HEGDLBPMENG);
					}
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				BHGCLFCOJDO.WriteTo(ref PIDKCNDGKEF, HEGDLBPMENG);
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
			public override int GetHashCode()
			{
				int num = 1;
				num ^= BHGCLFCOJDO.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PKGHAMPOGAJ Clone()
			{
				return new PKGHAMPOGAJ(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(PKGHAMPOGAJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!BHGCLFCOJDO.Equals(FAGMGGJEEDO.BHGCLFCOJDO))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PKGHAMPOGAJ()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(PKGHAMPOGAJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					BHGCLFCOJDO.Add(FAGMGGJEEDO.BHGCLFCOJDO);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PKGHAMPOGAJ(PKGHAMPOGAJ FAGMGGJEEDO)
				: this()
			{
				BHGCLFCOJDO = FAGMGGJEEDO.BHGCLFCOJDO.Clone();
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PKGHAMPOGAJ);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += BHGCLFCOJDO.CalculateSize(HEGDLBPMENG);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<HHLBNDOKNHB> MMNJJHHIGGP = new MessageParser<HHLBNDOKNHB>(() => new HHLBNDOKNHB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PMNOHGCFJOL = 1;

	private static readonly MapField<uint, GBJNJMKBLKK.PKGHAMPOGAJ>.Codec KCDHCBOOOFA = new MapField<uint, GBJNJMKBLKK.PKGHAMPOGAJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GBJNJMKBLKK.PKGHAMPOGAJ.IDHIIDONIOL), 10u);

	private readonly MapField<uint, GBJNJMKBLKK.PKGHAMPOGAJ> EMGBHNEELKN = new MapField<uint, GBJNJMKBLKK.PKGHAMPOGAJ>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HHLBNDOKNHB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(29);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, GBJNJMKBLKK.PKGHAMPOGAJ> JIELACDLNAL => EMGBHNEELKN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += EMGBHNEELKN.CalculateSize(KCDHCBOOOFA);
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
		EMGBHNEELKN.WriteTo(ref PIDKCNDGKEF, KCDHCBOOOFA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HHLBNDOKNHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			EMGBHNEELKN.Add(FAGMGGJEEDO.EMGBHNEELKN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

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
			}
			else
			{
				EMGBHNEELKN.AddEntriesFrom(ref NJLELAOLJLP, KCDHCBOOOFA);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHLBNDOKNHB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HHLBNDOKNHB(HHLBNDOKNHB FAGMGGJEEDO)
		: this()
	{
		EMGBHNEELKN = FAGMGGJEEDO.EMGBHNEELKN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HHLBNDOKNHB Clone()
	{
		return new HHLBNDOKNHB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HHLBNDOKNHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JIELACDLNAL.Equals(FAGMGGJEEDO.JIELACDLNAL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HHLBNDOKNHB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 26068u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JIELACDLNAL.GetHashCode();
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
}
