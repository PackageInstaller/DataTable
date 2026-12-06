using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HODKCDNNKCG : IMessage<HODKCDNNKCG>, IMessage, IEquatable<HODKCDNNKCG>, IDeepCloneable<HODKCDNNKCG>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class EHECJJMPJFI
	{
		public sealed class MCMMDCGIIAP : IMessage<MCMMDCGIIAP>, IMessage, IEquatable<MCMMDCGIIAP>, IDeepCloneable<MCMMDCGIIAP>, IBufferMessage
		{
			private static readonly MessageParser<MCMMDCGIIAP> MMNJJHHIGGP = new MessageParser<MCMMDCGIIAP>(() => new MCMMDCGIIAP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LEBGMIDHPCK = 1;

			private bool KJDAGIOCGEO;

			public const int IIKELDLOOFM = 2;

			private bool IHHBEMMENOH;

			public const int LEPEBGPPIHA = 3;

			private uint PHGIBNINHOG;

			public const int EAJAAJCJIPE = 4;

			private uint JAGCAKOHMGF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MCMMDCGIIAP> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HODKCDNNKCG.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool DEKFDKHELHK
			{
				get
				{
					return KJDAGIOCGEO;
				}
				set
				{
					KJDAGIOCGEO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool IDHNKHMOEHN
			{
				get
				{
					return IHHBEMMENOH;
				}
				set
				{
					IHHBEMMENOH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint JPHBINHCMEL
			{
				get
				{
					return PHGIBNINHOG;
				}
				set
				{
					PHGIBNINHOG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BMEIDPOBFAE
			{
				get
				{
					return JAGCAKOHMGF;
				}
				set
				{
					JAGCAKOHMGF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MCMMDCGIIAP Clone()
			{
				return new MCMMDCGIIAP(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MCMMDCGIIAP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (DEKFDKHELHK != FAGMGGJEEDO.DEKFDKHELHK)
				{
					return false;
				}
				if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
				{
					return false;
				}
				if (JPHBINHCMEL != FAGMGGJEEDO.JPHBINHCMEL)
				{
					return false;
				}
				if (BMEIDPOBFAE != FAGMGGJEEDO.BMEIDPOBFAE)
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
				if (DEKFDKHELHK)
				{
					num ^= DEKFDKHELHK.GetHashCode();
				}
				if (IDHNKHMOEHN)
				{
					num ^= IDHNKHMOEHN.GetHashCode();
				}
				if (JPHBINHCMEL != 0)
				{
					num ^= JPHBINHCMEL.GetHashCode();
				}
				if (BMEIDPOBFAE != 0)
				{
					num ^= BMEIDPOBFAE.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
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
				return Equals(FAGMGGJEEDO as MCMMDCGIIAP);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MCMMDCGIIAP(MCMMDCGIIAP FAGMGGJEEDO)
				: this()
			{
				KJDAGIOCGEO = FAGMGGJEEDO.KJDAGIOCGEO;
				IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
				PHGIBNINHOG = FAGMGGJEEDO.PHGIBNINHOG;
				JAGCAKOHMGF = FAGMGGJEEDO.JAGCAKOHMGF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
						DEKFDKHELHK = NJLELAOLJLP.ReadBool();
						break;
					case 16u:
						IDHNKHMOEHN = NJLELAOLJLP.ReadBool();
						break;
					case 24u:
						JPHBINHCMEL = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						BMEIDPOBFAE = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (DEKFDKHELHK)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteBool(DEKFDKHELHK);
				}
				if (IDHNKHMOEHN)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteBool(IDHNKHMOEHN);
				}
				if (JPHBINHCMEL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(JPHBINHCMEL);
				}
				if (BMEIDPOBFAE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(BMEIDPOBFAE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(MCMMDCGIIAP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.DEKFDKHELHK)
					{
						DEKFDKHELHK = FAGMGGJEEDO.DEKFDKHELHK;
					}
					if (FAGMGGJEEDO.IDHNKHMOEHN)
					{
						IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
					}
					if (FAGMGGJEEDO.JPHBINHCMEL != 0)
					{
						JPHBINHCMEL = FAGMGGJEEDO.JPHBINHCMEL;
					}
					if (FAGMGGJEEDO.BMEIDPOBFAE != 0)
					{
						BMEIDPOBFAE = FAGMGGJEEDO.BMEIDPOBFAE;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MCMMDCGIIAP()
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
			public int CalculateSize()
			{
				int num = 0;
				if (DEKFDKHELHK)
				{
					num += 2;
				}
				if (IDHNKHMOEHN)
				{
					num += 2;
				}
				if (JPHBINHCMEL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JPHBINHCMEL);
				}
				if (BMEIDPOBFAE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BMEIDPOBFAE);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<HODKCDNNKCG> MMNJJHHIGGP = new MessageParser<HODKCDNNKCG>(() => new HODKCDNNKCG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GMHIEDPKOLI = 1;

	private static readonly MapField<uint, EHECJJMPJFI.MCMMDCGIIAP>.Codec EAHHHEENIIJ = new MapField<uint, EHECJJMPJFI.MCMMDCGIIAP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EHECJJMPJFI.MCMMDCGIIAP.IDHIIDONIOL), 10u);

	private readonly MapField<uint, EHECJJMPJFI.MCMMDCGIIAP> FEENMAJJHJJ = new MapField<uint, EHECJJMPJFI.MCMMDCGIIAP>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HODKCDNNKCG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MinigameReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, EHECJJMPJFI.MCMMDCGIIAP> HPOFMLPILJM => FEENMAJJHJJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HODKCDNNKCG Clone()
	{
		return new HODKCDNNKCG(this);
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
		FEENMAJJHJJ.WriteTo(ref PIDKCNDGKEF, EAHHHEENIIJ);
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
	public int CalculateSize()
	{
		int num = 0;
		num += FEENMAJJHJJ.CalculateSize(EAHHHEENIIJ);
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
		return Equals(FAGMGGJEEDO as HODKCDNNKCG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HODKCDNNKCG(HODKCDNNKCG FAGMGGJEEDO)
		: this()
	{
		FEENMAJJHJJ = FAGMGGJEEDO.FEENMAJJHJJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				FEENMAJJHJJ.AddEntriesFrom(ref NJLELAOLJLP, EAHHHEENIIJ);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HODKCDNNKCG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HODKCDNNKCG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HPOFMLPILJM.Equals(FAGMGGJEEDO.HPOFMLPILJM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HODKCDNNKCG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FEENMAJJHJJ.Add(FAGMGGJEEDO.FEENMAJJHJJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HPOFMLPILJM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
