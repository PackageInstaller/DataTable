using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BIJEFKJBKGI : IMessage<BIJEFKJBKGI>, IMessage, IEquatable<BIJEFKJBKGI>, IDeepCloneable<BIJEFKJBKGI>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class FEJGOHGFLLM
	{
		public sealed class JPBEJAFKCCE : IMessage<JPBEJAFKCCE>, IMessage, IEquatable<JPBEJAFKCCE>, IDeepCloneable<JPBEJAFKCCE>, IBufferMessage
		{
			private static readonly MessageParser<JPBEJAFKCCE> MMNJJHHIGGP = new MessageParser<JPBEJAFKCCE>(() => new JPBEJAFKCCE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LEBGMIDHPCK = 1;

			private bool KJDAGIOCGEO;

			public const int IIKELDLOOFM = 2;

			private bool IHHBEMMENOH;

			public const int LEPEBGPPIHA = 3;

			private uint PHGIBNINHOG;

			public const int PHPCAFFLKJA = 4;

			private uint EPKMKKOFDOF;

			public const int EAJAAJCJIPE = 5;

			private uint JAGCAKOHMGF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JPBEJAFKCCE> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => BIJEFKJBKGI.AJBGJDMNCDO.NestedTypes.get_Item(1);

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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public uint PLELILHFDON
			{
				get
				{
					return EPKMKKOFDOF;
				}
				set
				{
					EPKMKKOFDOF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
				if (PLELILHFDON != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(PLELILHFDON);
				}
				if (BMEIDPOBFAE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(BMEIDPOBFAE);
				}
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
						PLELILHFDON = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						BMEIDPOBFAE = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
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
				if (PLELILHFDON != 0)
				{
					num ^= PLELILHFDON.GetHashCode();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(JPBEJAFKCCE FAGMGGJEEDO)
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
					if (FAGMGGJEEDO.PLELILHFDON != 0)
					{
						PLELILHFDON = FAGMGGJEEDO.PLELILHFDON;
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
			public JPBEJAFKCCE()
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
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JPBEJAFKCCE(JPBEJAFKCCE FAGMGGJEEDO)
				: this()
			{
				KJDAGIOCGEO = FAGMGGJEEDO.KJDAGIOCGEO;
				IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
				PHGIBNINHOG = FAGMGGJEEDO.PHGIBNINHOG;
				EPKMKKOFDOF = FAGMGGJEEDO.EPKMKKOFDOF;
				JAGCAKOHMGF = FAGMGGJEEDO.JAGCAKOHMGF;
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JPBEJAFKCCE);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(JPBEJAFKCCE FAGMGGJEEDO)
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
				if (PLELILHFDON != FAGMGGJEEDO.PLELILHFDON)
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
				if (PLELILHFDON != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PLELILHFDON);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JPBEJAFKCCE Clone()
			{
				return new JPBEJAFKCCE(this);
			}
		}
	}

	private static readonly MessageParser<BIJEFKJBKGI> MMNJJHHIGGP = new MessageParser<BIJEFKJBKGI>(() => new BIJEFKJBKGI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GMHIEDPKOLI = 1;

	private static readonly MapField<uint, FEJGOHGFLLM.JPBEJAFKCCE>.Codec EAHHHEENIIJ = new MapField<uint, FEJGOHGFLLM.JPBEJAFKCCE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, FEJGOHGFLLM.JPBEJAFKCCE.IDHIIDONIOL), 10u);

	private readonly MapField<uint, FEJGOHGFLLM.JPBEJAFKCCE> FEENMAJJHJJ = new MapField<uint, FEJGOHGFLLM.JPBEJAFKCCE>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BIJEFKJBKGI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MinigameReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, FEJGOHGFLLM.JPBEJAFKCCE> HPOFMLPILJM => FEENMAJJHJJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BIJEFKJBKGI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BIJEFKJBKGI Clone()
	{
		return new BIJEFKJBKGI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BIJEFKJBKGI);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BIJEFKJBKGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FEENMAJJHJJ.Add(FAGMGGJEEDO.FEENMAJJHJJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
	public BIJEFKJBKGI(BIJEFKJBKGI FAGMGGJEEDO)
		: this()
	{
		FEENMAJJHJJ = FAGMGGJEEDO.FEENMAJJHJJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BIJEFKJBKGI FAGMGGJEEDO)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
