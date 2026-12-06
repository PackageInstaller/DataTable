using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EBGMADJCEIF : IMessage<EBGMADJCEIF>, IMessage, IEquatable<EBGMADJCEIF>, IDeepCloneable<EBGMADJCEIF>, IBufferMessage, DJNHOCIIBMF
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class PCMIMKKCPGI
	{
		public sealed class KJCDOEMJJID : IMessage<KJCDOEMJJID>, IMessage, IEquatable<KJCDOEMJJID>, IDeepCloneable<KJCDOEMJJID>, IBufferMessage
		{
			private static readonly MessageParser<KJCDOEMJJID> MMNJJHHIGGP = new MessageParser<KJCDOEMJJID>(() => new KJCDOEMJJID());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LGKOLOKAINN = 1;

			private IIMIJKPMDCF BFGONOJFLOK;

			public const int JMCJEGIBDFJ = 2;

			private HOPJKOJOIEB ENNAGGKPKNC;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<KJCDOEMJJID> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => EBGMADJCEIF.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IIMIJKPMDCF JNEKBOOAMMN
			{
				get
				{
					return BFGONOJFLOK;
				}
				set
				{
					BFGONOJFLOK = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HOPJKOJOIEB HOHEIBLEKPC
			{
				get
				{
					return ENNAGGKPKNC;
				}
				set
				{
					ENNAGGKPKNC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KJCDOEMJJID(KJCDOEMJJID FAGMGGJEEDO)
				: this()
			{
				BFGONOJFLOK = FAGMGGJEEDO.BFGONOJFLOK;
				ENNAGGKPKNC = ((FAGMGGJEEDO.ENNAGGKPKNC != null) ? FAGMGGJEEDO.ENNAGGKPKNC.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(KJCDOEMJJID FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (JNEKBOOAMMN != FAGMGGJEEDO.JNEKBOOAMMN)
				{
					return false;
				}
				if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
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
				if (JNEKBOOAMMN != IIMIJKPMDCF.PlayerBag)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)JNEKBOOAMMN);
				}
				if (ENNAGGKPKNC != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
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
				if (JNEKBOOAMMN != IIMIJKPMDCF.PlayerBag)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)JNEKBOOAMMN);
				}
				if (ENNAGGKPKNC != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
				}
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
			public KJCDOEMJJID Clone()
			{
				return new KJCDOEMJJID(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (JNEKBOOAMMN != IIMIJKPMDCF.PlayerBag)
				{
					num ^= JNEKBOOAMMN.GetHashCode();
				}
				if (ENNAGGKPKNC != null)
				{
					num ^= HOHEIBLEKPC.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KJCDOEMJJID);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KJCDOEMJJID()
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
						JNEKBOOAMMN = (IIMIJKPMDCF)NJLELAOLJLP.ReadEnum();
						break;
					case 18u:
						if (ENNAGGKPKNC == null)
						{
							HOHEIBLEKPC = new HOPJKOJOIEB();
						}
						NJLELAOLJLP.ReadMessage(HOHEIBLEKPC);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(KJCDOEMJJID FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.JNEKBOOAMMN != IIMIJKPMDCF.PlayerBag)
				{
					JNEKBOOAMMN = FAGMGGJEEDO.JNEKBOOAMMN;
				}
				if (FAGMGGJEEDO.ENNAGGKPKNC != null)
				{
					if (ENNAGGKPKNC == null)
					{
						HOHEIBLEKPC = new HOPJKOJOIEB();
					}
					HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		}
	}

	private static readonly MessageParser<EBGMADJCEIF> MMNJJHHIGGP = new MessageParser<EBGMADJCEIF>(() => new EBGMADJCEIF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FBIBFPJCEAE = 1;

	private static readonly FieldCodec<PCMIMKKCPGI.KJCDOEMJJID> KHADALEEJGA = FieldCodec.ForMessage(10u, PCMIMKKCPGI.KJCDOEMJJID.IDHIIDONIOL);

	private readonly RepeatedField<PCMIMKKCPGI.KJCDOEMJJID> MPOAMJACAEE = new RepeatedField<PCMIMKKCPGI.KJCDOEMJJID>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EBGMADJCEIF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(80);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PCMIMKKCPGI.KJCDOEMJJID> JMHCNFGHNCJ => MPOAMJACAEE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EBGMADJCEIF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MPOAMJACAEE.Add(FAGMGGJEEDO.MPOAMJACAEE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBGMADJCEIF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBGMADJCEIF Clone()
	{
		return new EBGMADJCEIF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MPOAMJACAEE.CalculateSize(KHADALEEJGA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10388u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EBGMADJCEIF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBGMADJCEIF(EBGMADJCEIF FAGMGGJEEDO)
		: this()
	{
		MPOAMJACAEE = FAGMGGJEEDO.MPOAMJACAEE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EBGMADJCEIF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MPOAMJACAEE.Equals(FAGMGGJEEDO.MPOAMJACAEE))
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
		num ^= MPOAMJACAEE.GetHashCode();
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
		MPOAMJACAEE.WriteTo(ref PIDKCNDGKEF, KHADALEEJGA);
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				MPOAMJACAEE.AddEntriesFrom(ref NJLELAOLJLP, KHADALEEJGA);
			}
		}
	}
}
