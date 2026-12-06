using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FKJEKFHMLGG : IMessage<FKJEKFHMLGG>, IMessage, IEquatable<FKJEKFHMLGG>, IDeepCloneable<FKJEKFHMLGG>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class EIHFLLLNMKD
	{
		public sealed class AGABLDBJKCB : IMessage<AGABLDBJKCB>, IMessage, IEquatable<AGABLDBJKCB>, IDeepCloneable<AGABLDBJKCB>, IBufferMessage
		{
			private static readonly MessageParser<AGABLDBJKCB> MMNJJHHIGGP = new MessageParser<AGABLDBJKCB>(() => new AGABLDBJKCB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CAHDCAANIAF = 1;

			private uint HOIPBJHLMHO;

			public const int GCCGCNFCLPA = 3;

			private static readonly MapField<uint, AGGFACEECLB>.Codec MPFGBKMNLIE = new MapField<uint, AGGFACEECLB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, AGGFACEECLB.IDHIIDONIOL), 26u);

			private readonly MapField<uint, AGGFACEECLB> KOJNINPMFKO = new MapField<uint, AGGFACEECLB>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<AGABLDBJKCB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => FKJEKFHMLGG.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint FAJNOBILAIG
			{
				get
				{
					return HOIPBJHLMHO;
				}
				set
				{
					HOIPBJHLMHO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, AGGFACEECLB> PGEFKNOHHMM => KOJNINPMFKO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(AGABLDBJKCB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.FAJNOBILAIG != 0)
					{
						FAJNOBILAIG = FAGMGGJEEDO.FAJNOBILAIG;
					}
					KOJNINPMFKO.Add(FAGMGGJEEDO.KOJNINPMFKO);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(AGABLDBJKCB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (FAJNOBILAIG != FAGMGGJEEDO.FAJNOBILAIG)
				{
					return false;
				}
				if (!PGEFKNOHHMM.Equals(FAGMGGJEEDO.PGEFKNOHHMM))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AGABLDBJKCB(AGABLDBJKCB FAGMGGJEEDO)
				: this()
			{
				HOIPBJHLMHO = FAGMGGJEEDO.HOIPBJHLMHO;
				KOJNINPMFKO = FAGMGGJEEDO.KOJNINPMFKO.Clone();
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
						FAJNOBILAIG = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
						KOJNINPMFKO.AddEntriesFrom(ref NJLELAOLJLP, MPFGBKMNLIE);
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as AGABLDBJKCB);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (FAJNOBILAIG != 0)
				{
					num ^= FAJNOBILAIG.GetHashCode();
				}
				num ^= PGEFKNOHHMM.GetHashCode();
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AGABLDBJKCB Clone()
			{
				return new AGABLDBJKCB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AGABLDBJKCB()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (FAJNOBILAIG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(FAJNOBILAIG);
				}
				KOJNINPMFKO.WriteTo(ref PIDKCNDGKEF, MPFGBKMNLIE);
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
				if (FAJNOBILAIG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FAJNOBILAIG);
				}
				num += KOJNINPMFKO.CalculateSize(MPFGBKMNLIE);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<FKJEKFHMLGG> MMNJJHHIGGP = new MessageParser<FKJEKFHMLGG>(() => new FKJEKFHMLGG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int APFHCKLLLBK = 1;

	private uint KAAALFCKJAC;

	public const int CJJDNEHKMPB = 2;

	private static readonly MapField<uint, EIHFLLLNMKD.AGABLDBJKCB>.Codec ANNDGNCNJDA = new MapField<uint, EIHFLLLNMKD.AGABLDBJKCB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EIHFLLLNMKD.AGABLDBJKCB.IDHIIDONIOL), 18u);

	private readonly MapField<uint, EIHFLLLNMKD.AGABLDBJKCB> HIHKNCCCFCC = new MapField<uint, EIHFLLLNMKD.AGABLDBJKCB>();

	public const int JIDGLKBCGLH = 4;

	private static readonly FieldCodec<FBABFDCANHJ> IOOOOKJHJBO = FieldCodec.ForMessage(34u, FBABFDCANHJ.IDHIIDONIOL);

	private readonly RepeatedField<FBABFDCANHJ> JAIMFCMCLOM = new RepeatedField<FBABFDCANHJ>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FKJEKFHMLGG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDishReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BMHBKICIBPC
	{
		get
		{
			return KAAALFCKJAC;
		}
		set
		{
			KAAALFCKJAC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, EIHFLLLNMKD.AGABLDBJKCB> CIEGMJLDADI => HIHKNCCCFCC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FBABFDCANHJ> CKIOEKAGNNF => JAIMFCMCLOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FKJEKFHMLGG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FKJEKFHMLGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BMHBKICIBPC != FAGMGGJEEDO.BMHBKICIBPC)
		{
			return false;
		}
		if (!CIEGMJLDADI.Equals(FAGMGGJEEDO.CIEGMJLDADI))
		{
			return false;
		}
		if (!JAIMFCMCLOM.Equals(FAGMGGJEEDO.JAIMFCMCLOM))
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
			case 8u:
				BMHBKICIBPC = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				HIHKNCCCFCC.AddEntriesFrom(ref NJLELAOLJLP, ANNDGNCNJDA);
				break;
			case 34u:
				JAIMFCMCLOM.AddEntriesFrom(ref NJLELAOLJLP, IOOOOKJHJBO);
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
	public void MergeFrom(FKJEKFHMLGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BMHBKICIBPC != 0)
			{
				BMHBKICIBPC = FAGMGGJEEDO.BMHBKICIBPC;
			}
			HIHKNCCCFCC.Add(FAGMGGJEEDO.HIHKNCCCFCC);
			JAIMFCMCLOM.Add(FAGMGGJEEDO.JAIMFCMCLOM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FKJEKFHMLGG Clone()
	{
		return new FKJEKFHMLGG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FKJEKFHMLGG(FKJEKFHMLGG FAGMGGJEEDO)
		: this()
	{
		KAAALFCKJAC = FAGMGGJEEDO.KAAALFCKJAC;
		HIHKNCCCFCC = FAGMGGJEEDO.HIHKNCCCFCC.Clone();
		JAIMFCMCLOM = FAGMGGJEEDO.JAIMFCMCLOM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FKJEKFHMLGG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BMHBKICIBPC != 0)
		{
			num ^= BMHBKICIBPC.GetHashCode();
		}
		num ^= CIEGMJLDADI.GetHashCode();
		num ^= JAIMFCMCLOM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
		if (BMHBKICIBPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMHBKICIBPC);
		}
		num += HIHKNCCCFCC.CalculateSize(ANNDGNCNJDA);
		num += JAIMFCMCLOM.CalculateSize(IOOOOKJHJBO);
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
		if (BMHBKICIBPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BMHBKICIBPC);
		}
		HIHKNCCCFCC.WriteTo(ref PIDKCNDGKEF, ANNDGNCNJDA);
		JAIMFCMCLOM.WriteTo(ref PIDKCNDGKEF, IOOOOKJHJBO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
