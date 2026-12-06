using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IGONAOMGKDB : IMessage<IGONAOMGKDB>, IMessage, IEquatable<IGONAOMGKDB>, IDeepCloneable<IGONAOMGKDB>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class GCLEBMIDKGK
	{
		public sealed class FIIGHOJLJII : IMessage<FIIGHOJLJII>, IMessage, IEquatable<FIIGHOJLJII>, IDeepCloneable<FIIGHOJLJII>, IBufferMessage
		{
			private static readonly MessageParser<FIIGHOJLJII> MMNJJHHIGGP = new MessageParser<FIIGHOJLJII>(() => new FIIGHOJLJII());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GLJMILGPGFK = 1;

			private float OKLDKKHLGLP;

			public const int ENMOIMKILDK = 2;

			private float PHLDKFOHNEF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<FIIGHOJLJII> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => IGONAOMGKDB.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float KOHENAGFNJB
			{
				get
				{
					return OKLDKKHLGLP;
				}
				set
				{
					OKLDKKHLGLP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float DPGBJOENADJ
			{
				get
				{
					return PHLDKFOHNEF;
				}
				set
				{
					PHLDKFOHNEF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FIIGHOJLJII()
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FIIGHOJLJII(FIIGHOJLJII FAGMGGJEEDO)
				: this()
			{
				OKLDKKHLGLP = FAGMGGJEEDO.OKLDKKHLGLP;
				PHLDKFOHNEF = FAGMGGJEEDO.PHLDKFOHNEF;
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
			public bool Equals(FIIGHOJLJII FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(KOHENAGFNJB, FAGMGGJEEDO.KOHENAGFNJB))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DPGBJOENADJ, FAGMGGJEEDO.DPGBJOENADJ))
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
				if (KOHENAGFNJB != 0f)
				{
					num += 5;
				}
				if (DPGBJOENADJ != 0f)
				{
					num += 5;
				}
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
				if (KOHENAGFNJB != 0f)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(KOHENAGFNJB);
				}
				if (DPGBJOENADJ != 0f)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DPGBJOENADJ);
				}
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
				if (KOHENAGFNJB != 0f)
				{
					PIDKCNDGKEF.WriteRawTag(13);
					PIDKCNDGKEF.WriteFloat(KOHENAGFNJB);
				}
				if (DPGBJOENADJ != 0f)
				{
					PIDKCNDGKEF.WriteRawTag(21);
					PIDKCNDGKEF.WriteFloat(DPGBJOENADJ);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FIIGHOJLJII Clone()
			{
				return new FIIGHOJLJII(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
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
					case 13u:
						KOHENAGFNJB = NJLELAOLJLP.ReadFloat();
						break;
					case 21u:
						DPGBJOENADJ = NJLELAOLJLP.ReadFloat();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FIIGHOJLJII FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.KOHENAGFNJB != 0f)
					{
						KOHENAGFNJB = FAGMGGJEEDO.KOHENAGFNJB;
					}
					if (FAGMGGJEEDO.DPGBJOENADJ != 0f)
					{
						DPGBJOENADJ = FAGMGGJEEDO.DPGBJOENADJ;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FIIGHOJLJII);
			}
		}
	}

	private static readonly MessageParser<IGONAOMGKDB> MMNJJHHIGGP = new MessageParser<IGONAOMGKDB>(() => new IGONAOMGKDB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int KDHPJMJHLKK = 2;

	private uint HIFFDIIOHOJ;

	public const int AGKACFFOMEG = 3;

	private uint INNCKILGHPN;

	public const int DMAMLEABGCI = 4;

	private static readonly FieldCodec<uint> LDEEEHMKNPF = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> GGJONNFONBN = new RepeatedField<uint>();

	public const int INANHJLLBNI = 5;

	private static readonly MapField<uint, GCLEBMIDKGK.FIIGHOJLJII>.Codec CBEJDGHNADJ = new MapField<uint, GCLEBMIDKGK.FIIGHOJLJII>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GCLEBMIDKGK.FIIGHOJLJII.IDHIIDONIOL), 42u);

	private readonly MapField<uint, GCLEBMIDKGK.FIIGHOJLJII> AKMFJLLDAKH = new MapField<uint, GCLEBMIDKGK.FIIGHOJLJII>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IGONAOMGKDB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EBMDNLECIFP
	{
		get
		{
			return HIFFDIIOHOJ;
		}
		set
		{
			HIFFDIIOHOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BOFNDDFNGMD
	{
		get
		{
			return INNCKILGHPN;
		}
		set
		{
			INNCKILGHPN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> GGOACJOHDGJ => GGJONNFONBN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, GCLEBMIDKGK.FIIGHOJLJII> PHMIPFILKJD => AKMFJLLDAKH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IGONAOMGKDB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		if (EBMDNLECIFP != 0)
		{
			num ^= EBMDNLECIFP.GetHashCode();
		}
		if (BOFNDDFNGMD != 0)
		{
			num ^= BOFNDDFNGMD.GetHashCode();
		}
		num ^= GGJONNFONBN.GetHashCode();
		num ^= PHMIPFILKJD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		if (EBMDNLECIFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EBMDNLECIFP);
		}
		if (BOFNDDFNGMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
		}
		num += GGJONNFONBN.CalculateSize(LDEEEHMKNPF);
		num += AKMFJLLDAKH.CalculateSize(CBEJDGHNADJ);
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				EBMDNLECIFP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				GGJONNFONBN.AddEntriesFrom(ref NJLELAOLJLP, LDEEEHMKNPF);
				break;
			case 42u:
				AKMFJLLDAKH.AddEntriesFrom(ref NJLELAOLJLP, CBEJDGHNADJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IGONAOMGKDB(IGONAOMGKDB FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		HIFFDIIOHOJ = FAGMGGJEEDO.HIFFDIIOHOJ;
		INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
		GGJONNFONBN = FAGMGGJEEDO.GGJONNFONBN.Clone();
		AKMFJLLDAKH = FAGMGGJEEDO.AKMFJLLDAKH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		if (EBMDNLECIFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EBMDNLECIFP);
		}
		if (BOFNDDFNGMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
		}
		GGJONNFONBN.WriteTo(ref PIDKCNDGKEF, LDEEEHMKNPF);
		AKMFJLLDAKH.WriteTo(ref PIDKCNDGKEF, CBEJDGHNADJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IGONAOMGKDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			if (FAGMGGJEEDO.EBMDNLECIFP != 0)
			{
				EBMDNLECIFP = FAGMGGJEEDO.EBMDNLECIFP;
			}
			if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
			{
				BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
			}
			GGJONNFONBN.Add(FAGMGGJEEDO.GGJONNFONBN);
			AKMFJLLDAKH.Add(FAGMGGJEEDO.AKMFJLLDAKH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IGONAOMGKDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (EBMDNLECIFP != FAGMGGJEEDO.EBMDNLECIFP)
		{
			return false;
		}
		if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
		{
			return false;
		}
		if (!GGJONNFONBN.Equals(FAGMGGJEEDO.GGJONNFONBN))
		{
			return false;
		}
		if (!PHMIPFILKJD.Equals(FAGMGGJEEDO.PHMIPFILKJD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IGONAOMGKDB()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IGONAOMGKDB Clone()
	{
		return new IGONAOMGKDB(this);
	}
}
