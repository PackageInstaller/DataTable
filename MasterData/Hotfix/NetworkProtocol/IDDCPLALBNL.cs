using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IDDCPLALBNL : IMessage<IDDCPLALBNL>, IMessage, IEquatable<IDDCPLALBNL>, IDeepCloneable<IDDCPLALBNL>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class HNKOLBJAOEE
	{
		public sealed class INHFFMIMLMD : IMessage<INHFFMIMLMD>, IMessage, IEquatable<INHFFMIMLMD>, IDeepCloneable<INHFFMIMLMD>, IBufferMessage
		{
			private static readonly MessageParser<INHFFMIMLMD> MMNJJHHIGGP = new MessageParser<INHFFMIMLMD>(() => new INHFFMIMLMD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EDEPKCKJCJC = 1;

			private static readonly FieldCodec<uint> HCHCJNCPIOD = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> CJHLLCFFFDP = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<INHFFMIMLMD> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => IDDCPLALBNL.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> AILLJFKNAEJ => CJHLLCFFFDP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public INHFFMIMLMD Clone()
			{
				return new INHFFMIMLMD(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public INHFFMIMLMD(INHFFMIMLMD FAGMGGJEEDO)
				: this()
			{
				CJHLLCFFFDP = FAGMGGJEEDO.CJHLLCFFFDP.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= CJHLLCFFFDP.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public INHFFMIMLMD()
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
						CJHLLCFFFDP.AddEntriesFrom(ref NJLELAOLJLP, HCHCJNCPIOD);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				CJHLLCFFFDP.WriteTo(ref PIDKCNDGKEF, HCHCJNCPIOD);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(INHFFMIMLMD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					CJHLLCFFFDP.Add(FAGMGGJEEDO.CJHLLCFFFDP);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as INHFFMIMLMD);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += CJHLLCFFFDP.CalculateSize(HCHCJNCPIOD);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(INHFFMIMLMD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!CJHLLCFFFDP.Equals(FAGMGGJEEDO.CJHLLCFFFDP))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<IDDCPLALBNL> MMNJJHHIGGP = new MessageParser<IDDCPLALBNL>(() => new IDDCPLALBNL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HFHKLENBHEC = 1;

	private static readonly MapField<uint, HNKOLBJAOEE.INHFFMIMLMD>.Codec IPEAPLKKDLG = new MapField<uint, HNKOLBJAOEE.INHFFMIMLMD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HNKOLBJAOEE.INHFFMIMLMD.IDHIIDONIOL), 10u);

	private readonly MapField<uint, HNKOLBJAOEE.INHFFMIMLMD> BBEAPJFGOHH = new MapField<uint, HNKOLBJAOEE.INHFFMIMLMD>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IDDCPLALBNL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RecordsReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, HNKOLBJAOEE.INHFFMIMLMD> GOCAMJAKBHG => BBEAPJFGOHH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += BBEAPJFGOHH.CalculateSize(IPEAPLKKDLG);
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
		num ^= GOCAMJAKBHG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDDCPLALBNL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IDDCPLALBNL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDDCPLALBNL(IDDCPLALBNL FAGMGGJEEDO)
		: this()
	{
		BBEAPJFGOHH = FAGMGGJEEDO.BBEAPJFGOHH.Clone();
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
	public IDDCPLALBNL Clone()
	{
		return new IDDCPLALBNL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IDDCPLALBNL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BBEAPJFGOHH.Add(FAGMGGJEEDO.BBEAPJFGOHH);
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
				BBEAPJFGOHH.AddEntriesFrom(ref NJLELAOLJLP, IPEAPLKKDLG);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IDDCPLALBNL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GOCAMJAKBHG.Equals(FAGMGGJEEDO.GOCAMJAKBHG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BBEAPJFGOHH.WriteTo(ref PIDKCNDGKEF, IPEAPLKKDLG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
}
