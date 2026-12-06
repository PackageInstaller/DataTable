using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NFKHOCMCHMN : IMessage<NFKHOCMCHMN>, IMessage, IEquatable<NFKHOCMCHMN>, IDeepCloneable<NFKHOCMCHMN>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class BFLGBBPDJKD
	{
		public sealed class FLOILJOKPHN : IMessage<FLOILJOKPHN>, IMessage, IEquatable<FLOILJOKPHN>, IDeepCloneable<FLOILJOKPHN>, IBufferMessage
		{
			private static readonly MessageParser<FLOILJOKPHN> MMNJJHHIGGP = new MessageParser<FLOILJOKPHN>(() => new FLOILJOKPHN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int DLBKJPPCCOB = 1;

			private int LOMMLHFDEBO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FLOILJOKPHN> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => NFKHOCMCHMN.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int MDOEPDEILIN
			{
				get
				{
					return LOMMLHFDEBO;
				}
				set
				{
					LOMMLHFDEBO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MDOEPDEILIN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt32(MDOEPDEILIN);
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
				if (MDOEPDEILIN != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(MDOEPDEILIN);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FLOILJOKPHN(FLOILJOKPHN FAGMGGJEEDO)
				: this()
			{
				LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FLOILJOKPHN);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FLOILJOKPHN()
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
			public override int GetHashCode()
			{
				int num = 1;
				if (MDOEPDEILIN != 0)
				{
					num ^= MDOEPDEILIN.GetHashCode();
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
						MDOEPDEILIN = NJLELAOLJLP.ReadInt32();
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
			public FLOILJOKPHN Clone()
			{
				return new FLOILJOKPHN(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(FLOILJOKPHN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MDOEPDEILIN != FAGMGGJEEDO.MDOEPDEILIN)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FLOILJOKPHN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MDOEPDEILIN != 0)
					{
						MDOEPDEILIN = FAGMGGJEEDO.MDOEPDEILIN;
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
		}
	}

	private static readonly MessageParser<NFKHOCMCHMN> MMNJJHHIGGP = new MessageParser<NFKHOCMCHMN>(() => new NFKHOCMCHMN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IDIHFJJPANK = 1;

	private BFLGBBPDJKD.FLOILJOKPHN GJJNNHLOBNP;

	public const int CADPNHDLJFH = 2;

	private static readonly MapField<uint, double>.Codec DHMECECJABJ = new MapField<uint, double>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForDouble(17u, 0.0), 18u);

	private readonly MapField<uint, double> ELMCGKIGCKP = new MapField<uint, double>();

	public const int EKMFKAJOJHF = 3;

	private static readonly MapField<uint, uint>.Codec OCPJEBKBPDP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> BGNOFNDMHMJ = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NFKHOCMCHMN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BFLGBBPDJKD.FLOILJOKPHN PAHKHMFNGOB
	{
		get
		{
			return GJJNNHLOBNP;
		}
		set
		{
			GJJNNHLOBNP = value;
		}
	}

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, double> KCEMALOKMPJ => ELMCGKIGCKP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> IHBCAPPIKON => BGNOFNDMHMJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NFKHOCMCHMN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NFKHOCMCHMN(NFKHOCMCHMN FAGMGGJEEDO)
		: this()
	{
		GJJNNHLOBNP = ((FAGMGGJEEDO.GJJNNHLOBNP != null) ? FAGMGGJEEDO.GJJNNHLOBNP.Clone() : null);
		ELMCGKIGCKP = FAGMGGJEEDO.ELMCGKIGCKP.Clone();
		BGNOFNDMHMJ = FAGMGGJEEDO.BGNOFNDMHMJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GJJNNHLOBNP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PAHKHMFNGOB);
		}
		num += ELMCGKIGCKP.CalculateSize(DHMECECJABJ);
		num += BGNOFNDMHMJ.CalculateSize(OCPJEBKBPDP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		return Equals(FAGMGGJEEDO as NFKHOCMCHMN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NFKHOCMCHMN Clone()
	{
		return new NFKHOCMCHMN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GJJNNHLOBNP != null)
		{
			num ^= PAHKHMFNGOB.GetHashCode();
		}
		num ^= KCEMALOKMPJ.GetHashCode();
		num ^= IHBCAPPIKON.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NFKHOCMCHMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(PAHKHMFNGOB, FAGMGGJEEDO.PAHKHMFNGOB))
		{
			return false;
		}
		if (!KCEMALOKMPJ.Equals(FAGMGGJEEDO.KCEMALOKMPJ))
		{
			return false;
		}
		if (!IHBCAPPIKON.Equals(FAGMGGJEEDO.IHBCAPPIKON))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
				if (GJJNNHLOBNP == null)
				{
					PAHKHMFNGOB = new BFLGBBPDJKD.FLOILJOKPHN();
				}
				NJLELAOLJLP.ReadMessage(PAHKHMFNGOB);
				break;
			case 18u:
				ELMCGKIGCKP.AddEntriesFrom(ref NJLELAOLJLP, DHMECECJABJ);
				break;
			case 26u:
				BGNOFNDMHMJ.AddEntriesFrom(ref NJLELAOLJLP, OCPJEBKBPDP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NFKHOCMCHMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GJJNNHLOBNP != null)
		{
			if (GJJNNHLOBNP == null)
			{
				PAHKHMFNGOB = new BFLGBBPDJKD.FLOILJOKPHN();
			}
			PAHKHMFNGOB.MergeFrom(FAGMGGJEEDO.PAHKHMFNGOB);
		}
		ELMCGKIGCKP.Add(FAGMGGJEEDO.ELMCGKIGCKP);
		BGNOFNDMHMJ.Add(FAGMGGJEEDO.BGNOFNDMHMJ);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GJJNNHLOBNP != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(PAHKHMFNGOB);
		}
		ELMCGKIGCKP.WriteTo(ref PIDKCNDGKEF, DHMECECJABJ);
		BGNOFNDMHMJ.WriteTo(ref PIDKCNDGKEF, OCPJEBKBPDP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public override string ToString()
	{
		return string.Empty;
	}
}
