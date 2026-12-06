using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HNMPDEFMNGK : IMessage<HNMPDEFMNGK>, IMessage, IEquatable<HNMPDEFMNGK>, IDeepCloneable<HNMPDEFMNGK>, IBufferMessage
{
	public enum FNCNDIJKHCG
	{
		None = 0,
		Battle = 8,
		Upgrade = 9,
		ItemDelete = 10,
		GunBan = 11,
		GunReturn = 12,
		NewEvent = 13,
		ChipDelete = 14,
		PreciousDelete = 15,
		BattleSkip = 16,
		ExtraGacha = 17,
		RewardUp = 18,
		Discount = 19,
		RewardPoolRefresh = 20,
		SectUp = 21,
		SkipGacha = 22,
		ExtraGunPick = 23,
		ShopRefresh = 24,
		SectPointUp = 25,
		GunUpgradeDiscount = 26,
		GunUpgradeSectDiscount = 27
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class GHILIFAPMEP
	{
		public sealed class LABAJGAIIIO : IMessage<LABAJGAIIIO>, IMessage, IEquatable<LABAJGAIIIO>, IDeepCloneable<LABAJGAIIIO>, IBufferMessage
		{
			private static readonly MessageParser<LABAJGAIIIO> MMNJJHHIGGP = new MessageParser<LABAJGAIIIO>(() => new LABAJGAIIIO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PJCKKIAFHJC = 1;

			private static readonly FieldCodec<uint> EEFOJMCKGGO = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> MDCFLNAMNAK = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LABAJGAIIIO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HNMPDEFMNGK.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> HGCFJCOPOND => MDCFLNAMNAK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LABAJGAIIIO);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LABAJGAIIIO Clone()
			{
				return new LABAJGAIIIO(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LABAJGAIIIO(LABAJGAIIIO FAGMGGJEEDO)
				: this()
			{
				MDCFLNAMNAK = FAGMGGJEEDO.MDCFLNAMNAK.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LABAJGAIIIO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!MDCFLNAMNAK.Equals(FAGMGGJEEDO.MDCFLNAMNAK))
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
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						MDCFLNAMNAK.AddEntriesFrom(ref NJLELAOLJLP, EEFOJMCKGGO);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += MDCFLNAMNAK.CalculateSize(EEFOJMCKGGO);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				MDCFLNAMNAK.WriteTo(ref PIDKCNDGKEF, EEFOJMCKGGO);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LABAJGAIIIO()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LABAJGAIIIO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					MDCFLNAMNAK.Add(FAGMGGJEEDO.MDCFLNAMNAK);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			public override int GetHashCode()
			{
				int num = 1;
				num ^= MDCFLNAMNAK.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class PBIMPECLHBE : IMessage<PBIMPECLHBE>, IMessage, IEquatable<PBIMPECLHBE>, IDeepCloneable<PBIMPECLHBE>, IBufferMessage
		{
			private static readonly MessageParser<PBIMPECLHBE> MMNJJHHIGGP = new MessageParser<PBIMPECLHBE>(() => new PBIMPECLHBE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int HNEOOKPKFCH = 1;

			private static readonly FieldCodec<uint> IPKKEPKIOJD = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> BNEFOEIFOCH = new RepeatedField<uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<PBIMPECLHBE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HNMPDEFMNGK.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> DFGMDPABJHD => BNEFOEIFOCH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PBIMPECLHBE()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				BNEFOEIFOCH.WriteTo(ref PIDKCNDGKEF, IPKKEPKIOJD);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PBIMPECLHBE);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PBIMPECLHBE(PBIMPECLHBE FAGMGGJEEDO)
				: this()
			{
				BNEFOEIFOCH = FAGMGGJEEDO.BNEFOEIFOCH.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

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
						BNEFOEIFOCH.AddEntriesFrom(ref NJLELAOLJLP, IPKKEPKIOJD);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(PBIMPECLHBE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!BNEFOEIFOCH.Equals(FAGMGGJEEDO.BNEFOEIFOCH))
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
				num += BNEFOEIFOCH.CalculateSize(IPKKEPKIOJD);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PBIMPECLHBE Clone()
			{
				return new PBIMPECLHBE(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(PBIMPECLHBE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					BNEFOEIFOCH.Add(FAGMGGJEEDO.BNEFOEIFOCH);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= BNEFOEIFOCH.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class HGJMEGLNEHN : IMessage<HGJMEGLNEHN>, IMessage, IEquatable<HGJMEGLNEHN>, IDeepCloneable<HGJMEGLNEHN>, IBufferMessage
		{
			private static readonly MessageParser<HGJMEGLNEHN> MMNJJHHIGGP = new MessageParser<HGJMEGLNEHN>(() => new HGJMEGLNEHN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MPEHDNKHOHF = 1;

			private static readonly FieldCodec<uint> KIIKBEBJNKO = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> CAEDGAEPCAN = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<HGJMEGLNEHN> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HNMPDEFMNGK.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> BJJANLPFFPJ => CAEDGAEPCAN;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += CAEDGAEPCAN.CalculateSize(KIIKBEBJNKO);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HGJMEGLNEHN(HGJMEGLNEHN FAGMGGJEEDO)
				: this()
			{
				CAEDGAEPCAN = FAGMGGJEEDO.CAEDGAEPCAN.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HGJMEGLNEHN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!CAEDGAEPCAN.Equals(FAGMGGJEEDO.CAEDGAEPCAN))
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
			public HGJMEGLNEHN()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(HGJMEGLNEHN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					CAEDGAEPCAN.Add(FAGMGGJEEDO.CAEDGAEPCAN);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				CAEDGAEPCAN.WriteTo(ref PIDKCNDGKEF, KIIKBEBJNKO);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= CAEDGAEPCAN.GetHashCode();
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
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						CAEDGAEPCAN.AddEntriesFrom(ref NJLELAOLJLP, KIIKBEBJNKO);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HGJMEGLNEHN);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HGJMEGLNEHN Clone()
			{
				return new HGJMEGLNEHN(this);
			}
		}

		public sealed class BFJDOAKGAIM : IMessage<BFJDOAKGAIM>, IMessage, IEquatable<BFJDOAKGAIM>, IDeepCloneable<BFJDOAKGAIM>, IBufferMessage
		{
			private static readonly MessageParser<BFJDOAKGAIM> MMNJJHHIGGP = new MessageParser<BFJDOAKGAIM>(() => new BFJDOAKGAIM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int DJEGHBIAOII = 1;

			private uint LJBHJDAOHIG;

			public const int HCLGJPJCMBE = 2;

			private uint GCAEJBDLKCB;

			public const int HOHNPMEEPCI = 3;

			private uint LLHICHBEACF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<BFJDOAKGAIM> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HNMPDEFMNGK.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint ANAJIKKFPHE
			{
				get
				{
					return LJBHJDAOHIG;
				}
				set
				{
					LJBHJDAOHIG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint GMMGCJNJEAI
			{
				get
				{
					return GCAEJBDLKCB;
				}
				set
				{
					GCAEJBDLKCB = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint PAFCOOAMNJC
			{
				get
				{
					return LLHICHBEACF;
				}
				set
				{
					LLHICHBEACF = value;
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
						ANAJIKKFPHE = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						GMMGCJNJEAI = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						PAFCOOAMNJC = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (ANAJIKKFPHE != 0)
				{
					num ^= ANAJIKKFPHE.GetHashCode();
				}
				if (GMMGCJNJEAI != 0)
				{
					num ^= GMMGCJNJEAI.GetHashCode();
				}
				if (PAFCOOAMNJC != 0)
				{
					num ^= PAFCOOAMNJC.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BFJDOAKGAIM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (ANAJIKKFPHE != FAGMGGJEEDO.ANAJIKKFPHE)
				{
					return false;
				}
				if (GMMGCJNJEAI != FAGMGGJEEDO.GMMGCJNJEAI)
				{
					return false;
				}
				if (PAFCOOAMNJC != FAGMGGJEEDO.PAFCOOAMNJC)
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
				if (ANAJIKKFPHE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ANAJIKKFPHE);
				}
				if (GMMGCJNJEAI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GMMGCJNJEAI);
				}
				if (PAFCOOAMNJC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PAFCOOAMNJC);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BFJDOAKGAIM Clone()
			{
				return new BFJDOAKGAIM(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BFJDOAKGAIM);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BFJDOAKGAIM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.ANAJIKKFPHE != 0)
					{
						ANAJIKKFPHE = FAGMGGJEEDO.ANAJIKKFPHE;
					}
					if (FAGMGGJEEDO.GMMGCJNJEAI != 0)
					{
						GMMGCJNJEAI = FAGMGGJEEDO.GMMGCJNJEAI;
					}
					if (FAGMGGJEEDO.PAFCOOAMNJC != 0)
					{
						PAFCOOAMNJC = FAGMGGJEEDO.PAFCOOAMNJC;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BFJDOAKGAIM()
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
			public BFJDOAKGAIM(BFJDOAKGAIM FAGMGGJEEDO)
				: this()
			{
				LJBHJDAOHIG = FAGMGGJEEDO.LJBHJDAOHIG;
				GCAEJBDLKCB = FAGMGGJEEDO.GCAEJBDLKCB;
				LLHICHBEACF = FAGMGGJEEDO.LLHICHBEACF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (ANAJIKKFPHE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(ANAJIKKFPHE);
				}
				if (GMMGCJNJEAI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(GMMGCJNJEAI);
				}
				if (PAFCOOAMNJC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(PAFCOOAMNJC);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class AADGAECDHHK : IMessage<AADGAECDHHK>, IMessage, IEquatable<AADGAECDHHK>, IDeepCloneable<AADGAECDHHK>, IBufferMessage
		{
			private static readonly MessageParser<AADGAECDHHK> MMNJJHHIGGP = new MessageParser<AADGAECDHHK>(() => new AADGAECDHHK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OIOIAIJKDPD = 1;

			private uint PBIAOLFIJOP;

			public const int PLKOLDFLPOC = 2;

			private uint CHALKLCBDKA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<AADGAECDHHK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HNMPDEFMNGK.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint HFECNFHCGGM
			{
				get
				{
					return PBIAOLFIJOP;
				}
				set
				{
					PBIAOLFIJOP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint ICEKAAMLAGN
			{
				get
				{
					return CHALKLCBDKA;
				}
				set
				{
					CHALKLCBDKA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (HFECNFHCGGM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
				}
				if (ICEKAAMLAGN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ICEKAAMLAGN);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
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
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 8u:
						HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						ICEKAAMLAGN = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(AADGAECDHHK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.HFECNFHCGGM != 0)
					{
						HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
					}
					if (FAGMGGJEEDO.ICEKAAMLAGN != 0)
					{
						ICEKAAMLAGN = FAGMGGJEEDO.ICEKAAMLAGN;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AADGAECDHHK(AADGAECDHHK FAGMGGJEEDO)
				: this()
			{
				PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
				CHALKLCBDKA = FAGMGGJEEDO.CHALKLCBDKA;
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
				return Equals(FAGMGGJEEDO as AADGAECDHHK);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AADGAECDHHK()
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (HFECNFHCGGM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
				}
				if (ICEKAAMLAGN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(ICEKAAMLAGN);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (HFECNFHCGGM != 0)
				{
					num ^= HFECNFHCGGM.GetHashCode();
				}
				if (ICEKAAMLAGN != 0)
				{
					num ^= ICEKAAMLAGN.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AADGAECDHHK Clone()
			{
				return new AADGAECDHHK(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(AADGAECDHHK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
				{
					return false;
				}
				if (ICEKAAMLAGN != FAGMGGJEEDO.ICEKAAMLAGN)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class HPMLLNCJJCH : IMessage<HPMLLNCJJCH>, IMessage, IEquatable<HPMLLNCJJCH>, IDeepCloneable<HPMLLNCJJCH>, IBufferMessage
		{
			private static readonly MessageParser<HPMLLNCJJCH> MMNJJHHIGGP = new MessageParser<HPMLLNCJJCH>(() => new HPMLLNCJJCH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PIADNNLKCGI = 1;

			private uint HLGMGGKIHHH;

			public const int HOLMJALLKAF = 2;

			private uint NOINJAEKDNP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<HPMLLNCJJCH> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HNMPDEFMNGK.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint CIPEAMBIJIN
			{
				get
				{
					return HLGMGGKIHHH;
				}
				set
				{
					HLGMGGKIHHH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint FJBBAIBOLII
			{
				get
				{
					return NOINJAEKDNP;
				}
				set
				{
					NOINJAEKDNP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (CIPEAMBIJIN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CIPEAMBIJIN);
				}
				if (FJBBAIBOLII != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FJBBAIBOLII);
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
				if (CIPEAMBIJIN != 0)
				{
					num ^= CIPEAMBIJIN.GetHashCode();
				}
				if (FJBBAIBOLII != 0)
				{
					num ^= FJBBAIBOLII.GetHashCode();
				}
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
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (CIPEAMBIJIN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(CIPEAMBIJIN);
				}
				if (FJBBAIBOLII != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(FJBBAIBOLII);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(HPMLLNCJJCH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.CIPEAMBIJIN != 0)
					{
						CIPEAMBIJIN = FAGMGGJEEDO.CIPEAMBIJIN;
					}
					if (FAGMGGJEEDO.FJBBAIBOLII != 0)
					{
						FJBBAIBOLII = FAGMGGJEEDO.FJBBAIBOLII;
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
						CIPEAMBIJIN = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						FJBBAIBOLII = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HPMLLNCJJCH);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HPMLLNCJJCH Clone()
			{
				return new HPMLLNCJJCH(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HPMLLNCJJCH()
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
			public HPMLLNCJJCH(HPMLLNCJJCH FAGMGGJEEDO)
				: this()
			{
				HLGMGGKIHHH = FAGMGGJEEDO.HLGMGGKIHHH;
				NOINJAEKDNP = FAGMGGJEEDO.NOINJAEKDNP;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(HPMLLNCJJCH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (CIPEAMBIJIN != FAGMGGJEEDO.CIPEAMBIJIN)
				{
					return false;
				}
				if (FJBBAIBOLII != FAGMGGJEEDO.FJBBAIBOLII)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class DLPMDCFJEBJ : IMessage<DLPMDCFJEBJ>, IMessage, IEquatable<DLPMDCFJEBJ>, IDeepCloneable<DLPMDCFJEBJ>, IBufferMessage
		{
			private static readonly MessageParser<DLPMDCFJEBJ> MMNJJHHIGGP = new MessageParser<DLPMDCFJEBJ>(() => new DLPMDCFJEBJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PNMCJNAFGCM = 1;

			private static readonly FieldCodec<uint> GOKBOCPOMJL = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> NLKGJLCCJJF = new RepeatedField<uint>();

			public const int PLKOLDFLPOC = 2;

			private uint CHALKLCBDKA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<DLPMDCFJEBJ> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HNMPDEFMNGK.AJBGJDMNCDO.NestedTypes.get_Item(6);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> HHOGJINJJFJ => NLKGJLCCJJF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint ICEKAAMLAGN
			{
				get
				{
					return CHALKLCBDKA;
				}
				set
				{
					CHALKLCBDKA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DLPMDCFJEBJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!NLKGJLCCJJF.Equals(FAGMGGJEEDO.NLKGJLCCJJF))
				{
					return false;
				}
				if (ICEKAAMLAGN != FAGMGGJEEDO.ICEKAAMLAGN)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				NLKGJLCCJJF.WriteTo(ref PIDKCNDGKEF, GOKBOCPOMJL);
				if (ICEKAAMLAGN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(ICEKAAMLAGN);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(DLPMDCFJEBJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					NLKGJLCCJJF.Add(FAGMGGJEEDO.NLKGJLCCJJF);
					if (FAGMGGJEEDO.ICEKAAMLAGN != 0)
					{
						ICEKAAMLAGN = FAGMGGJEEDO.ICEKAAMLAGN;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DLPMDCFJEBJ()
			{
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
					case 10u:
						NLKGJLCCJJF.AddEntriesFrom(ref NJLELAOLJLP, GOKBOCPOMJL);
						break;
					case 16u:
						ICEKAAMLAGN = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DLPMDCFJEBJ Clone()
			{
				return new DLPMDCFJEBJ(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DLPMDCFJEBJ);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DLPMDCFJEBJ(DLPMDCFJEBJ FAGMGGJEEDO)
				: this()
			{
				NLKGJLCCJJF = FAGMGGJEEDO.NLKGJLCCJJF.Clone();
				CHALKLCBDKA = FAGMGGJEEDO.CHALKLCBDKA;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				num += NLKGJLCCJJF.CalculateSize(GOKBOCPOMJL);
				if (ICEKAAMLAGN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ICEKAAMLAGN);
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
				num ^= NLKGJLCCJJF.GetHashCode();
				if (ICEKAAMLAGN != 0)
				{
					num ^= ICEKAAMLAGN.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class BCGKEFJGANA : IMessage<BCGKEFJGANA>, IMessage, IEquatable<BCGKEFJGANA>, IDeepCloneable<BCGKEFJGANA>, IBufferMessage
		{
			private static readonly MessageParser<BCGKEFJGANA> MMNJJHHIGGP = new MessageParser<BCGKEFJGANA>(() => new BCGKEFJGANA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GLMHLIMCCKA = 1;

			private static readonly MapField<uint, uint>.Codec FEEGGJPFEHM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

			private readonly MapField<uint, uint> JCDMALHIJNJ = new MapField<uint, uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<BCGKEFJGANA> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => HNMPDEFMNGK.AJBGJDMNCDO.NestedTypes.get_Item(7);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> CDLHIAJNJBF => JCDMALHIJNJ;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BCGKEFJGANA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!CDLHIAJNJBF.Equals(FAGMGGJEEDO.CDLHIAJNJBF))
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
				num += JCDMALHIJNJ.CalculateSize(FEEGGJPFEHM);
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
				return Equals(FAGMGGJEEDO as BCGKEFJGANA);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				JCDMALHIJNJ.WriteTo(ref PIDKCNDGKEF, FEEGGJPFEHM);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BCGKEFJGANA Clone()
			{
				return new BCGKEFJGANA(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= CDLHIAJNJBF.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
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
						JCDMALHIJNJ.AddEntriesFrom(ref NJLELAOLJLP, FEEGGJPFEHM);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BCGKEFJGANA()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BCGKEFJGANA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					JCDMALHIJNJ.Add(FAGMGGJEEDO.JCDMALHIJNJ);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BCGKEFJGANA(BCGKEFJGANA FAGMGGJEEDO)
				: this()
			{
				JCDMALHIJNJ = FAGMGGJEEDO.JCDMALHIJNJ.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}

		public sealed class LGNFFOFDHMH : IMessage<LGNFFOFDHMH>, IMessage, IEquatable<LGNFFOFDHMH>, IDeepCloneable<LGNFFOFDHMH>, IBufferMessage
		{
			private static readonly MessageParser<LGNFFOFDHMH> MMNJJHHIGGP = new MessageParser<LGNFFOFDHMH>(() => new LGNFFOFDHMH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PNMCJNAFGCM = 1;

			private uint NLKGJLCCJJF;

			public const int NMODGAHBHLM = 2;

			private uint ILJLFLBDPGE;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<LGNFFOFDHMH> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => HNMPDEFMNGK.AJBGJDMNCDO.NestedTypes.get_Item(8);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint HHOGJINJJFJ
			{
				get
				{
					return NLKGJLCCJJF;
				}
				set
				{
					NLKGJLCCJJF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint JBOMLPKKPFB
			{
				get
				{
					return ILJLFLBDPGE;
				}
				set
				{
					ILJLFLBDPGE = value;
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
			public override int GetHashCode()
			{
				int num = 1;
				if (HHOGJINJJFJ != 0)
				{
					num ^= HHOGJINJJFJ.GetHashCode();
				}
				if (JBOMLPKKPFB != 0)
				{
					num ^= JBOMLPKKPFB.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LGNFFOFDHMH Clone()
			{
				return new LGNFFOFDHMH(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LGNFFOFDHMH(LGNFFOFDHMH FAGMGGJEEDO)
				: this()
			{
				NLKGJLCCJJF = FAGMGGJEEDO.NLKGJLCCJJF;
				ILJLFLBDPGE = FAGMGGJEEDO.ILJLFLBDPGE;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(LGNFFOFDHMH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.HHOGJINJJFJ != 0)
					{
						HHOGJINJJFJ = FAGMGGJEEDO.HHOGJINJJFJ;
					}
					if (FAGMGGJEEDO.JBOMLPKKPFB != 0)
					{
						JBOMLPKKPFB = FAGMGGJEEDO.JBOMLPKKPFB;
					}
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
			public bool Equals(LGNFFOFDHMH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (HHOGJINJJFJ != FAGMGGJEEDO.HHOGJINJJFJ)
				{
					return false;
				}
				if (JBOMLPKKPFB != FAGMGGJEEDO.JBOMLPKKPFB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (HHOGJINJJFJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(HHOGJINJJFJ);
				}
				if (JBOMLPKKPFB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(JBOMLPKKPFB);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LGNFFOFDHMH);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (HHOGJINJJFJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HHOGJINJJFJ);
				}
				if (JBOMLPKKPFB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JBOMLPKKPFB);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LGNFFOFDHMH()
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
						HHOGJINJJFJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						JBOMLPKKPFB = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}
		}

		public sealed class APDCNIJNJIG : IMessage<APDCNIJNJIG>, IMessage, IEquatable<APDCNIJNJIG>, IDeepCloneable<APDCNIJNJIG>, IBufferMessage
		{
			private static readonly MessageParser<APDCNIJNJIG> MMNJJHHIGGP = new MessageParser<APDCNIJNJIG>(() => new APDCNIJNJIG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OAGMJJIGLHF = 1;

			private uint EMPOALIKOMG;

			public const int DIHPDJHCPIB = 2;

			private uint BFFPKEJDMOC;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<APDCNIJNJIG> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => HNMPDEFMNGK.AJBGJDMNCDO.NestedTypes.get_Item(9);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint MCECGOJNAPA
			{
				get
				{
					return EMPOALIKOMG;
				}
				set
				{
					EMPOALIKOMG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint LPGFEJNGPEI
			{
				get
				{
					return BFFPKEJDMOC;
				}
				set
				{
					BFFPKEJDMOC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public APDCNIJNJIG Clone()
			{
				return new APDCNIJNJIG(this);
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
						MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						LPGFEJNGPEI = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(APDCNIJNJIG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
				{
					return false;
				}
				if (LPGFEJNGPEI != FAGMGGJEEDO.LPGFEJNGPEI)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public APDCNIJNJIG(APDCNIJNJIG FAGMGGJEEDO)
				: this()
			{
				EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
				BFFPKEJDMOC = FAGMGGJEEDO.BFFPKEJDMOC;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (MCECGOJNAPA != 0)
				{
					num ^= MCECGOJNAPA.GetHashCode();
				}
				if (LPGFEJNGPEI != 0)
				{
					num ^= LPGFEJNGPEI.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MCECGOJNAPA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
				}
				if (LPGFEJNGPEI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(LPGFEJNGPEI);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(APDCNIJNJIG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MCECGOJNAPA != 0)
					{
						MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
					}
					if (FAGMGGJEEDO.LPGFEJNGPEI != 0)
					{
						LPGFEJNGPEI = FAGMGGJEEDO.LPGFEJNGPEI;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (MCECGOJNAPA != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
				}
				if (LPGFEJNGPEI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LPGFEJNGPEI);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public APDCNIJNJIG()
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as APDCNIJNJIG);
			}
		}

		public sealed class HPGPDKGBBLM : IMessage<HPGPDKGBBLM>, IMessage, IEquatable<HPGPDKGBBLM>, IDeepCloneable<HPGPDKGBBLM>, IBufferMessage
		{
			private static readonly MessageParser<HPGPDKGBBLM> MMNJJHHIGGP = new MessageParser<HPGPDKGBBLM>(() => new HPGPDKGBBLM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PCKCIJAIHMM = 1;

			private uint LABEDHBIMDP;

			public const int JGJPMJGPICP = 2;

			private uint BMJLAIJHMGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<HPGPDKGBBLM> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HNMPDEFMNGK.AJBGJDMNCDO.NestedTypes.get_Item(10);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint JOBCIFKDCAJ
			{
				get
				{
					return LABEDHBIMDP;
				}
				set
				{
					LABEDHBIMDP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint OOGLEBGMADC
			{
				get
				{
					return BMJLAIJHMGP;
				}
				set
				{
					BMJLAIJHMGP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HPGPDKGBBLM);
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
						JOBCIFKDCAJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						OOGLEBGMADC = NJLELAOLJLP.ReadUInt32();
						break;
					}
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(HPGPDKGBBLM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.JOBCIFKDCAJ != 0)
					{
						JOBCIFKDCAJ = FAGMGGJEEDO.JOBCIFKDCAJ;
					}
					if (FAGMGGJEEDO.OOGLEBGMADC != 0)
					{
						OOGLEBGMADC = FAGMGGJEEDO.OOGLEBGMADC;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (JOBCIFKDCAJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(JOBCIFKDCAJ);
				}
				if (OOGLEBGMADC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(OOGLEBGMADC);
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
				if (JOBCIFKDCAJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JOBCIFKDCAJ);
				}
				if (OOGLEBGMADC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OOGLEBGMADC);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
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
			public HPGPDKGBBLM Clone()
			{
				return new HPGPDKGBBLM(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HPGPDKGBBLM()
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
			public override int GetHashCode()
			{
				int num = 1;
				if (JOBCIFKDCAJ != 0)
				{
					num ^= JOBCIFKDCAJ.GetHashCode();
				}
				if (OOGLEBGMADC != 0)
				{
					num ^= OOGLEBGMADC.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HPGPDKGBBLM(HPGPDKGBBLM FAGMGGJEEDO)
				: this()
			{
				LABEDHBIMDP = FAGMGGJEEDO.LABEDHBIMDP;
				BMJLAIJHMGP = FAGMGGJEEDO.BMJLAIJHMGP;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HPGPDKGBBLM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (JOBCIFKDCAJ != FAGMGGJEEDO.JOBCIFKDCAJ)
				{
					return false;
				}
				if (OOGLEBGMADC != FAGMGGJEEDO.OOGLEBGMADC)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class PAPDCDDGOFG : IMessage<PAPDCDDGOFG>, IMessage, IEquatable<PAPDCDDGOFG>, IDeepCloneable<PAPDCDDGOFG>, IBufferMessage
		{
			private static readonly MessageParser<PAPDCDDGOFG> MMNJJHHIGGP = new MessageParser<PAPDCDDGOFG>(() => new PAPDCDDGOFG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OIOIAIJKDPD = 1;

			private uint PBIAOLFIJOP;

			public const int FBMELGGHDHA = 2;

			private uint FLFOEKPLICD;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<PAPDCDDGOFG> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HNMPDEFMNGK.AJBGJDMNCDO.NestedTypes.get_Item(11);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint HFECNFHCGGM
			{
				get
				{
					return PBIAOLFIJOP;
				}
				set
				{
					PBIAOLFIJOP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint PLOJGEPEHHL
			{
				get
				{
					return FLFOEKPLICD;
				}
				set
				{
					FLFOEKPLICD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (HFECNFHCGGM != 0)
				{
					num ^= HFECNFHCGGM.GetHashCode();
				}
				if (PLOJGEPEHHL != 0)
				{
					num ^= PLOJGEPEHHL.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PAPDCDDGOFG()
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
			public bool Equals(PAPDCDDGOFG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
				{
					return false;
				}
				if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PAPDCDDGOFG);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(PAPDCDDGOFG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.HFECNFHCGGM != 0)
					{
						HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
					}
					if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
					{
						PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
					}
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
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 8u:
						HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						PLOJGEPEHHL = NJLELAOLJLP.ReadUInt32();
						break;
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
			public PAPDCDDGOFG(PAPDCDDGOFG FAGMGGJEEDO)
				: this()
			{
				PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
				FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PAPDCDDGOFG Clone()
			{
				return new PAPDCDDGOFG(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (HFECNFHCGGM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
				}
				if (PLOJGEPEHHL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PLOJGEPEHHL);
				}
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
				if (HFECNFHCGGM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
				}
				if (PLOJGEPEHHL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PLOJGEPEHHL);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		public sealed class IFEJFLECMAB : IMessage<IFEJFLECMAB>, IMessage, IEquatable<IFEJFLECMAB>, IDeepCloneable<IFEJFLECMAB>, IBufferMessage
		{
			private static readonly MessageParser<IFEJFLECMAB> MMNJJHHIGGP = new MessageParser<IFEJFLECMAB>(() => new IFEJFLECMAB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OIOIAIJKDPD = 1;

			private uint PBIAOLFIJOP;

			public const int FBMELGGHDHA = 2;

			private uint FLFOEKPLICD;

			public const int POHLJIENEIB = 3;

			private bool JHDAIPAIKIK;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<IFEJFLECMAB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HNMPDEFMNGK.AJBGJDMNCDO.NestedTypes.get_Item(12);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint HFECNFHCGGM
			{
				get
				{
					return PBIAOLFIJOP;
				}
				set
				{
					PBIAOLFIJOP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint PLOJGEPEHHL
			{
				get
				{
					return FLFOEKPLICD;
				}
				set
				{
					FLFOEKPLICD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool KKPCLJBFNJI
			{
				get
				{
					return JHDAIPAIKIK;
				}
				set
				{
					JHDAIPAIKIK = value;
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
			public void MergeFrom(IFEJFLECMAB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.HFECNFHCGGM != 0)
					{
						HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
					}
					if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
					{
						PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
					}
					if (FAGMGGJEEDO.KKPCLJBFNJI)
					{
						KKPCLJBFNJI = FAGMGGJEEDO.KKPCLJBFNJI;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IFEJFLECMAB Clone()
			{
				return new IFEJFLECMAB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IFEJFLECMAB()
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (HFECNFHCGGM != 0)
				{
					num ^= HFECNFHCGGM.GetHashCode();
				}
				if (PLOJGEPEHHL != 0)
				{
					num ^= PLOJGEPEHHL.GetHashCode();
				}
				if (KKPCLJBFNJI)
				{
					num ^= KKPCLJBFNJI.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (HFECNFHCGGM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
				}
				if (PLOJGEPEHHL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PLOJGEPEHHL);
				}
				if (KKPCLJBFNJI)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteBool(KKPCLJBFNJI);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IFEJFLECMAB(IFEJFLECMAB FAGMGGJEEDO)
				: this()
			{
				PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
				FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
				JHDAIPAIKIK = FAGMGGJEEDO.JHDAIPAIKIK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IFEJFLECMAB);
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
						HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						PLOJGEPEHHL = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						KKPCLJBFNJI = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IFEJFLECMAB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
				{
					return false;
				}
				if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
				{
					return false;
				}
				if (KKPCLJBFNJI != FAGMGGJEEDO.KKPCLJBFNJI)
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (HFECNFHCGGM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
				}
				if (PLOJGEPEHHL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PLOJGEPEHHL);
				}
				if (KKPCLJBFNJI)
				{
					num += 2;
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class CJFBCOCHLGF : IMessage<CJFBCOCHLGF>, IMessage, IEquatable<CJFBCOCHLGF>, IDeepCloneable<CJFBCOCHLGF>, IBufferMessage
		{
			private static readonly MessageParser<CJFBCOCHLGF> MMNJJHHIGGP = new MessageParser<CJFBCOCHLGF>(() => new CJFBCOCHLGF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OIOIAIJKDPD = 1;

			private uint PBIAOLFIJOP;

			public const int NINHKCHBFDO = 2;

			private uint PBNMDGHGCGD;

			public const int FGFEAMDAKJI = 3;

			private uint HNAJMBHCKAE;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<CJFBCOCHLGF> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HNMPDEFMNGK.AJBGJDMNCDO.NestedTypes.get_Item(13);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint HFECNFHCGGM
			{
				get
				{
					return PBIAOLFIJOP;
				}
				set
				{
					PBIAOLFIJOP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint MANMOGNCGEF
			{
				get
				{
					return PBNMDGHGCGD;
				}
				set
				{
					PBNMDGHGCGD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint DLHEDNJFJJL
			{
				get
				{
					return HNAJMBHCKAE;
				}
				set
				{
					HNAJMBHCKAE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CJFBCOCHLGF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.HFECNFHCGGM != 0)
					{
						HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
					}
					if (FAGMGGJEEDO.MANMOGNCGEF != 0)
					{
						MANMOGNCGEF = FAGMGGJEEDO.MANMOGNCGEF;
					}
					if (FAGMGGJEEDO.DLHEDNJFJJL != 0)
					{
						DLHEDNJFJJL = FAGMGGJEEDO.DLHEDNJFJJL;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (HFECNFHCGGM != 0)
				{
					num ^= HFECNFHCGGM.GetHashCode();
				}
				if (MANMOGNCGEF != 0)
				{
					num ^= MANMOGNCGEF.GetHashCode();
				}
				if (DLHEDNJFJJL != 0)
				{
					num ^= DLHEDNJFJJL.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(CJFBCOCHLGF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
				{
					return false;
				}
				if (MANMOGNCGEF != FAGMGGJEEDO.MANMOGNCGEF)
				{
					return false;
				}
				if (DLHEDNJFJJL != FAGMGGJEEDO.DLHEDNJFJJL)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CJFBCOCHLGF(CJFBCOCHLGF FAGMGGJEEDO)
				: this()
			{
				PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
				PBNMDGHGCGD = FAGMGGJEEDO.PBNMDGHGCGD;
				HNAJMBHCKAE = FAGMGGJEEDO.HNAJMBHCKAE;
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
						HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						MANMOGNCGEF = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						DLHEDNJFJJL = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CJFBCOCHLGF Clone()
			{
				return new CJFBCOCHLGF(this);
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
				return Equals(FAGMGGJEEDO as CJFBCOCHLGF);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (HFECNFHCGGM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
				}
				if (MANMOGNCGEF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(MANMOGNCGEF);
				}
				if (DLHEDNJFJJL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(DLHEDNJFJJL);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CJFBCOCHLGF()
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
			public int CalculateSize()
			{
				int num = 0;
				if (HFECNFHCGGM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
				}
				if (MANMOGNCGEF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MANMOGNCGEF);
				}
				if (DLHEDNJFJJL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DLHEDNJFJJL);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}

		public sealed class CBCOPACLNDC : IMessage<CBCOPACLNDC>, IMessage, IEquatable<CBCOPACLNDC>, IDeepCloneable<CBCOPACLNDC>, IBufferMessage
		{
			private static readonly MessageParser<CBCOPACLNDC> MMNJJHHIGGP = new MessageParser<CBCOPACLNDC>(() => new CBCOPACLNDC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int NIPGEHKOAOD = 1;

			private static readonly MapField<uint, uint>.Codec BCBJDLHNPHE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

			private readonly MapField<uint, uint> BFDPLPPNIGL = new MapField<uint, uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<CBCOPACLNDC> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => HNMPDEFMNGK.AJBGJDMNCDO.NestedTypes.get_Item(14);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, uint> LOFHBJFHPJJ => BFDPLPPNIGL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CBCOPACLNDC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					BFDPLPPNIGL.Add(FAGMGGJEEDO.BFDPLPPNIGL);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CBCOPACLNDC(CBCOPACLNDC FAGMGGJEEDO)
				: this()
			{
				BFDPLPPNIGL = FAGMGGJEEDO.BFDPLPPNIGL.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += BFDPLPPNIGL.CalculateSize(BCBJDLHNPHE);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CBCOPACLNDC()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CBCOPACLNDC Clone()
			{
				return new CBCOPACLNDC(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= LOFHBJFHPJJ.GetHashCode();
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
				BFDPLPPNIGL.WriteTo(ref PIDKCNDGKEF, BCBJDLHNPHE);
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
						BFDPLPPNIGL.AddEntriesFrom(ref NJLELAOLJLP, BCBJDLHNPHE);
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as CBCOPACLNDC);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(CBCOPACLNDC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!LOFHBJFHPJJ.Equals(FAGMGGJEEDO.LOFHBJFHPJJ))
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

		public sealed class ALBGKMBJLPD : IMessage<ALBGKMBJLPD>, IMessage, IEquatable<ALBGKMBJLPD>, IDeepCloneable<ALBGKMBJLPD>, IBufferMessage
		{
			private static readonly MessageParser<ALBGKMBJLPD> MMNJJHHIGGP = new MessageParser<ALBGKMBJLPD>(() => new ALBGKMBJLPD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CNLHGFAPIBC = 1;

			private uint AFNEJBOHNFN;

			public const int HPHFKLIDINO = 2;

			private uint GJCGJCGPAIG;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<ALBGKMBJLPD> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => HNMPDEFMNGK.AJBGJDMNCDO.NestedTypes.get_Item(15);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint ECLCKNFEEAJ
			{
				get
				{
					return AFNEJBOHNFN;
				}
				set
				{
					AFNEJBOHNFN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint EPNAKKACPFG
			{
				get
				{
					return GJCGJCGPAIG;
				}
				set
				{
					GJCGJCGPAIG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (ECLCKNFEEAJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(ECLCKNFEEAJ);
				}
				if (EPNAKKACPFG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(EPNAKKACPFG);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as ALBGKMBJLPD);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (ECLCKNFEEAJ != 0)
				{
					num ^= ECLCKNFEEAJ.GetHashCode();
				}
				if (EPNAKKACPFG != 0)
				{
					num ^= EPNAKKACPFG.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ALBGKMBJLPD()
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
						ECLCKNFEEAJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						EPNAKKACPFG = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (ECLCKNFEEAJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ECLCKNFEEAJ);
				}
				if (EPNAKKACPFG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EPNAKKACPFG);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(ALBGKMBJLPD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (ECLCKNFEEAJ != FAGMGGJEEDO.ECLCKNFEEAJ)
				{
					return false;
				}
				if (EPNAKKACPFG != FAGMGGJEEDO.EPNAKKACPFG)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ALBGKMBJLPD Clone()
			{
				return new ALBGKMBJLPD(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ALBGKMBJLPD(ALBGKMBJLPD FAGMGGJEEDO)
				: this()
			{
				AFNEJBOHNFN = FAGMGGJEEDO.AFNEJBOHNFN;
				GJCGJCGPAIG = FAGMGGJEEDO.GJCGJCGPAIG;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(ALBGKMBJLPD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.ECLCKNFEEAJ != 0)
					{
						ECLCKNFEEAJ = FAGMGGJEEDO.ECLCKNFEEAJ;
					}
					if (FAGMGGJEEDO.EPNAKKACPFG != 0)
					{
						EPNAKKACPFG = FAGMGGJEEDO.EPNAKKACPFG;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}
		}
	}

	private static readonly MessageParser<HNMPDEFMNGK> MMNJJHHIGGP = new MessageParser<HNMPDEFMNGK>(() => new HNMPDEFMNGK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CGNBMELDHEK = 1;

	private uint HODICAJGOBB;

	public const int ONDBDMNBJLM = 2;

	private uint KJNLHPJOIAL;

	public const int AIBDEODLPIP = 8;

	public const int CHGAPDBIDNJ = 9;

	public const int AMDFOFBDECP = 10;

	public const int NHKDOIIEPID = 11;

	public const int IGHMPAJAHEJ = 12;

	public const int IIKLABCCMHG = 13;

	public const int AJFPBGPJCLD = 14;

	public const int JEBHCLNILKD = 15;

	public const int KMHHBHDDAGE = 16;

	public const int HKJELLAFPPD = 17;

	public const int EGNDMCDAJJF = 18;

	public const int ABAFNKLDHBA = 19;

	public const int BFHDDDGDBGL = 20;

	public const int FKKBMMKKOCK = 21;

	public const int BHLIEMKCPHK = 22;

	public const int DHPOKMDENHG = 23;

	public const int KLFHPIMFAJK = 24;

	public const int KKHLAJNLGLB = 25;

	public const int BKHLMINEICJ = 26;

	public const int CPCJOPHDCIB = 27;

	private object OHEKKFEFIIN;

	private FNCNDIJKHCG CBKHAPFFPEH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HNMPDEFMNGK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(38);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MLDHJPCHLNJ
	{
		get
		{
			return HODICAJGOBB;
		}
		set
		{
			HODICAJGOBB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GIJACPNFDLI
	{
		get
		{
			return KJNLHPJOIAL;
		}
		set
		{
			KJNLHPJOIAL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HJCHLNLOBIE
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.Battle)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = FNCNDIJKHCG.Battle;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOINEEFKECC.OIAGIPBPLIG.DGGHMPGCPKN CKAMNIGDBJH
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.Upgrade)
			{
				return null;
			}
			return (JOINEEFKECC.OIAGIPBPLIG.DGGHMPGCPKN)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? FNCNDIJKHCG.Upgrade : FNCNDIJKHCG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOINEEFKECC.OIAGIPBPLIG.MEAPPBIDLGI NPIIMFMKJEI
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.ItemDelete)
			{
				return null;
			}
			return (JOINEEFKECC.OIAGIPBPLIG.MEAPPBIDLGI)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? FNCNDIJKHCG.ItemDelete : FNCNDIJKHCG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PPCAEDKBKEP
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.GunBan)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = FNCNDIJKHCG.GunBan;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LIIKGDPHFEA
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.GunReturn)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = FNCNDIJKHCG.GunReturn;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GBFJPJDNIGK
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.NewEvent)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = FNCNDIJKHCG.NewEvent;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHILIFAPMEP.LABAJGAIIIO HOAADKGNCEO
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.ChipDelete)
			{
				return null;
			}
			return (GHILIFAPMEP.LABAJGAIIIO)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? FNCNDIJKHCG.ChipDelete : FNCNDIJKHCG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHILIFAPMEP.PBIMPECLHBE NOIFKODBNDO
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.PreciousDelete)
			{
				return null;
			}
			return (GHILIFAPMEP.PBIMPECLHBE)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? FNCNDIJKHCG.PreciousDelete : FNCNDIJKHCG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHILIFAPMEP.HGJMEGLNEHN ICNOJCOFBJL
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.BattleSkip)
			{
				return null;
			}
			return (GHILIFAPMEP.HGJMEGLNEHN)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? FNCNDIJKHCG.BattleSkip : FNCNDIJKHCG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHILIFAPMEP.BFJDOAKGAIM CDCBJNGFIGA
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.ExtraGacha)
			{
				return null;
			}
			return (GHILIFAPMEP.BFJDOAKGAIM)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? FNCNDIJKHCG.ExtraGacha : FNCNDIJKHCG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHILIFAPMEP.AADGAECDHHK ADJEJKOFBGN
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.RewardUp)
			{
				return null;
			}
			return (GHILIFAPMEP.AADGAECDHHK)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? FNCNDIJKHCG.RewardUp : FNCNDIJKHCG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GHILIFAPMEP.HPMLLNCJJCH LIHAIAPLGMA
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.Discount)
			{
				return null;
			}
			return (GHILIFAPMEP.HPMLLNCJJCH)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? FNCNDIJKHCG.Discount : FNCNDIJKHCG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FLFJDMCBBGO
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.RewardPoolRefresh)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = FNCNDIJKHCG.RewardPoolRefresh;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHILIFAPMEP.BCGKEFJGANA BKKODDKHKKB
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.SectUp)
			{
				return null;
			}
			return (GHILIFAPMEP.BCGKEFJGANA)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? FNCNDIJKHCG.SectUp : FNCNDIJKHCG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PJLGDGGBIFL
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.SkipGacha)
			{
				return false;
			}
			return (bool)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = FNCNDIJKHCG.SkipGacha;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DILBIFJCDEC
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.ExtraGunPick)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = FNCNDIJKHCG.ExtraGunPick;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CEIFIAHAFGE
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.ShopRefresh)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = FNCNDIJKHCG.ShopRefresh;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GHILIFAPMEP.DLPMDCFJEBJ GKLOOJOKCOD
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.SectPointUp)
			{
				return null;
			}
			return (GHILIFAPMEP.DLPMDCFJEBJ)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? FNCNDIJKHCG.SectPointUp : FNCNDIJKHCG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KALMOHJEHFP
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.GunUpgradeDiscount)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = FNCNDIJKHCG.GunUpgradeDiscount;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GHILIFAPMEP.LGNFFOFDHMH DKDJMKAPMOC
	{
		get
		{
			if (CBKHAPFFPEH != FNCNDIJKHCG.GunUpgradeSectDiscount)
			{
				return null;
			}
			return (GHILIFAPMEP.LGNFFOFDHMH)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? FNCNDIJKHCG.GunUpgradeSectDiscount : FNCNDIJKHCG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FNCNDIJKHCG BPIKNFFNDBC => CBKHAPFFPEH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void IMGFBGHGOIP()
	{
		CBKHAPFFPEH = FNCNDIJKHCG.None;
		OHEKKFEFIIN = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HNMPDEFMNGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MLDHJPCHLNJ != FAGMGGJEEDO.MLDHJPCHLNJ)
		{
			return false;
		}
		if (GIJACPNFDLI != FAGMGGJEEDO.GIJACPNFDLI)
		{
			return false;
		}
		if (HJCHLNLOBIE != FAGMGGJEEDO.HJCHLNLOBIE)
		{
			return false;
		}
		if (!object.Equals(CKAMNIGDBJH, FAGMGGJEEDO.CKAMNIGDBJH))
		{
			return false;
		}
		if (!object.Equals(NPIIMFMKJEI, FAGMGGJEEDO.NPIIMFMKJEI))
		{
			return false;
		}
		if (PPCAEDKBKEP != FAGMGGJEEDO.PPCAEDKBKEP)
		{
			return false;
		}
		if (LIIKGDPHFEA != FAGMGGJEEDO.LIIKGDPHFEA)
		{
			return false;
		}
		if (GBFJPJDNIGK != FAGMGGJEEDO.GBFJPJDNIGK)
		{
			return false;
		}
		if (!object.Equals(HOAADKGNCEO, FAGMGGJEEDO.HOAADKGNCEO))
		{
			return false;
		}
		if (!object.Equals(NOIFKODBNDO, FAGMGGJEEDO.NOIFKODBNDO))
		{
			return false;
		}
		if (!object.Equals(ICNOJCOFBJL, FAGMGGJEEDO.ICNOJCOFBJL))
		{
			return false;
		}
		if (!object.Equals(CDCBJNGFIGA, FAGMGGJEEDO.CDCBJNGFIGA))
		{
			return false;
		}
		if (!object.Equals(ADJEJKOFBGN, FAGMGGJEEDO.ADJEJKOFBGN))
		{
			return false;
		}
		if (!object.Equals(LIHAIAPLGMA, FAGMGGJEEDO.LIHAIAPLGMA))
		{
			return false;
		}
		if (FLFJDMCBBGO != FAGMGGJEEDO.FLFJDMCBBGO)
		{
			return false;
		}
		if (!object.Equals(BKKODDKHKKB, FAGMGGJEEDO.BKKODDKHKKB))
		{
			return false;
		}
		if (PJLGDGGBIFL != FAGMGGJEEDO.PJLGDGGBIFL)
		{
			return false;
		}
		if (DILBIFJCDEC != FAGMGGJEEDO.DILBIFJCDEC)
		{
			return false;
		}
		if (CEIFIAHAFGE != FAGMGGJEEDO.CEIFIAHAFGE)
		{
			return false;
		}
		if (!object.Equals(GKLOOJOKCOD, FAGMGGJEEDO.GKLOOJOKCOD))
		{
			return false;
		}
		if (KALMOHJEHFP != FAGMGGJEEDO.KALMOHJEHFP)
		{
			return false;
		}
		if (!object.Equals(DKDJMKAPMOC, FAGMGGJEEDO.DKDJMKAPMOC))
		{
			return false;
		}
		if (BPIKNFFNDBC != FAGMGGJEEDO.BPIKNFFNDBC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HNMPDEFMNGK()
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
	public HNMPDEFMNGK Clone()
	{
		return new HNMPDEFMNGK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MLDHJPCHLNJ != 0)
		{
			num ^= MLDHJPCHLNJ.GetHashCode();
		}
		if (GIJACPNFDLI != 0)
		{
			num ^= GIJACPNFDLI.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.Battle)
		{
			num ^= HJCHLNLOBIE.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.Upgrade)
		{
			num ^= CKAMNIGDBJH.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.ItemDelete)
		{
			num ^= NPIIMFMKJEI.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.GunBan)
		{
			num ^= PPCAEDKBKEP.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.GunReturn)
		{
			num ^= LIIKGDPHFEA.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.NewEvent)
		{
			num ^= GBFJPJDNIGK.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.ChipDelete)
		{
			num ^= HOAADKGNCEO.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.PreciousDelete)
		{
			num ^= NOIFKODBNDO.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.BattleSkip)
		{
			num ^= ICNOJCOFBJL.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.ExtraGacha)
		{
			num ^= CDCBJNGFIGA.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.RewardUp)
		{
			num ^= ADJEJKOFBGN.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.Discount)
		{
			num ^= LIHAIAPLGMA.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.RewardPoolRefresh)
		{
			num ^= FLFJDMCBBGO.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.SectUp)
		{
			num ^= BKKODDKHKKB.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.SkipGacha)
		{
			num ^= PJLGDGGBIFL.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.ExtraGunPick)
		{
			num ^= DILBIFJCDEC.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.ShopRefresh)
		{
			num ^= CEIFIAHAFGE.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.SectPointUp)
		{
			num ^= GKLOOJOKCOD.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.GunUpgradeDiscount)
		{
			num ^= KALMOHJEHFP.GetHashCode();
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.GunUpgradeSectDiscount)
		{
			num ^= DKDJMKAPMOC.GetHashCode();
		}
		num ^= (int)CBKHAPFFPEH;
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
		if (MLDHJPCHLNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MLDHJPCHLNJ);
		}
		if (GIJACPNFDLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GIJACPNFDLI);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.Battle)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HJCHLNLOBIE);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.Upgrade)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(CKAMNIGDBJH);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.ItemDelete)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(NPIIMFMKJEI);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.GunBan)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(PPCAEDKBKEP);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.GunReturn)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(LIIKGDPHFEA);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.NewEvent)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(GBFJPJDNIGK);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.ChipDelete)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(HOAADKGNCEO);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.PreciousDelete)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(NOIFKODBNDO);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.BattleSkip)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteMessage(ICNOJCOFBJL);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.ExtraGacha)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteMessage(CDCBJNGFIGA);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.RewardUp)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteMessage(ADJEJKOFBGN);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.Discount)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteMessage(LIHAIAPLGMA);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.RewardPoolRefresh)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(FLFJDMCBBGO);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.SectUp)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteMessage(BKKODDKHKKB);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.SkipGacha)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteBool(PJLGDGGBIFL);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.ExtraGunPick)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(DILBIFJCDEC);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.ShopRefresh)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(CEIFIAHAFGE);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.SectPointUp)
		{
			PIDKCNDGKEF.WriteRawTag(202, 1);
			PIDKCNDGKEF.WriteMessage(GKLOOJOKCOD);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.GunUpgradeDiscount)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteUInt32(KALMOHJEHFP);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.GunUpgradeSectDiscount)
		{
			PIDKCNDGKEF.WriteRawTag(218, 1);
			PIDKCNDGKEF.WriteMessage(DKDJMKAPMOC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HNMPDEFMNGK(HNMPDEFMNGK FAGMGGJEEDO)
		: this()
	{
		HODICAJGOBB = FAGMGGJEEDO.HODICAJGOBB;
		KJNLHPJOIAL = FAGMGGJEEDO.KJNLHPJOIAL;
		switch (FAGMGGJEEDO.BPIKNFFNDBC)
		{
		case FNCNDIJKHCG.Battle:
			HJCHLNLOBIE = FAGMGGJEEDO.HJCHLNLOBIE;
			break;
		case FNCNDIJKHCG.Upgrade:
			CKAMNIGDBJH = FAGMGGJEEDO.CKAMNIGDBJH.Clone();
			break;
		case FNCNDIJKHCG.ItemDelete:
			NPIIMFMKJEI = FAGMGGJEEDO.NPIIMFMKJEI.Clone();
			break;
		case FNCNDIJKHCG.GunBan:
			PPCAEDKBKEP = FAGMGGJEEDO.PPCAEDKBKEP;
			break;
		case FNCNDIJKHCG.GunReturn:
			LIIKGDPHFEA = FAGMGGJEEDO.LIIKGDPHFEA;
			break;
		case FNCNDIJKHCG.NewEvent:
			GBFJPJDNIGK = FAGMGGJEEDO.GBFJPJDNIGK;
			break;
		case FNCNDIJKHCG.ChipDelete:
			HOAADKGNCEO = FAGMGGJEEDO.HOAADKGNCEO.Clone();
			break;
		case FNCNDIJKHCG.PreciousDelete:
			NOIFKODBNDO = FAGMGGJEEDO.NOIFKODBNDO.Clone();
			break;
		case FNCNDIJKHCG.BattleSkip:
			ICNOJCOFBJL = FAGMGGJEEDO.ICNOJCOFBJL.Clone();
			break;
		case FNCNDIJKHCG.ExtraGacha:
			CDCBJNGFIGA = FAGMGGJEEDO.CDCBJNGFIGA.Clone();
			break;
		case FNCNDIJKHCG.RewardUp:
			ADJEJKOFBGN = FAGMGGJEEDO.ADJEJKOFBGN.Clone();
			break;
		case FNCNDIJKHCG.Discount:
			LIHAIAPLGMA = FAGMGGJEEDO.LIHAIAPLGMA.Clone();
			break;
		case FNCNDIJKHCG.RewardPoolRefresh:
			FLFJDMCBBGO = FAGMGGJEEDO.FLFJDMCBBGO;
			break;
		case FNCNDIJKHCG.SectUp:
			BKKODDKHKKB = FAGMGGJEEDO.BKKODDKHKKB.Clone();
			break;
		case FNCNDIJKHCG.SkipGacha:
			PJLGDGGBIFL = FAGMGGJEEDO.PJLGDGGBIFL;
			break;
		case FNCNDIJKHCG.ExtraGunPick:
			DILBIFJCDEC = FAGMGGJEEDO.DILBIFJCDEC;
			break;
		case FNCNDIJKHCG.ShopRefresh:
			CEIFIAHAFGE = FAGMGGJEEDO.CEIFIAHAFGE;
			break;
		case FNCNDIJKHCG.SectPointUp:
			GKLOOJOKCOD = FAGMGGJEEDO.GKLOOJOKCOD.Clone();
			break;
		case FNCNDIJKHCG.GunUpgradeDiscount:
			KALMOHJEHFP = FAGMGGJEEDO.KALMOHJEHFP;
			break;
		case FNCNDIJKHCG.GunUpgradeSectDiscount:
			DKDJMKAPMOC = FAGMGGJEEDO.DKDJMKAPMOC.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HNMPDEFMNGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MLDHJPCHLNJ != 0)
		{
			MLDHJPCHLNJ = FAGMGGJEEDO.MLDHJPCHLNJ;
		}
		if (FAGMGGJEEDO.GIJACPNFDLI != 0)
		{
			GIJACPNFDLI = FAGMGGJEEDO.GIJACPNFDLI;
		}
		switch (FAGMGGJEEDO.BPIKNFFNDBC)
		{
		case FNCNDIJKHCG.Battle:
			HJCHLNLOBIE = FAGMGGJEEDO.HJCHLNLOBIE;
			break;
		case FNCNDIJKHCG.Upgrade:
			if (CKAMNIGDBJH == null)
			{
				CKAMNIGDBJH = new JOINEEFKECC.OIAGIPBPLIG.DGGHMPGCPKN();
			}
			CKAMNIGDBJH.MergeFrom(FAGMGGJEEDO.CKAMNIGDBJH);
			break;
		case FNCNDIJKHCG.ItemDelete:
			if (NPIIMFMKJEI == null)
			{
				NPIIMFMKJEI = new JOINEEFKECC.OIAGIPBPLIG.MEAPPBIDLGI();
			}
			NPIIMFMKJEI.MergeFrom(FAGMGGJEEDO.NPIIMFMKJEI);
			break;
		case FNCNDIJKHCG.GunBan:
			PPCAEDKBKEP = FAGMGGJEEDO.PPCAEDKBKEP;
			break;
		case FNCNDIJKHCG.GunReturn:
			LIIKGDPHFEA = FAGMGGJEEDO.LIIKGDPHFEA;
			break;
		case FNCNDIJKHCG.NewEvent:
			GBFJPJDNIGK = FAGMGGJEEDO.GBFJPJDNIGK;
			break;
		case FNCNDIJKHCG.ChipDelete:
			if (HOAADKGNCEO == null)
			{
				HOAADKGNCEO = new GHILIFAPMEP.LABAJGAIIIO();
			}
			HOAADKGNCEO.MergeFrom(FAGMGGJEEDO.HOAADKGNCEO);
			break;
		case FNCNDIJKHCG.PreciousDelete:
			if (NOIFKODBNDO == null)
			{
				NOIFKODBNDO = new GHILIFAPMEP.PBIMPECLHBE();
			}
			NOIFKODBNDO.MergeFrom(FAGMGGJEEDO.NOIFKODBNDO);
			break;
		case FNCNDIJKHCG.BattleSkip:
			if (ICNOJCOFBJL == null)
			{
				ICNOJCOFBJL = new GHILIFAPMEP.HGJMEGLNEHN();
			}
			ICNOJCOFBJL.MergeFrom(FAGMGGJEEDO.ICNOJCOFBJL);
			break;
		case FNCNDIJKHCG.ExtraGacha:
			if (CDCBJNGFIGA == null)
			{
				CDCBJNGFIGA = new GHILIFAPMEP.BFJDOAKGAIM();
			}
			CDCBJNGFIGA.MergeFrom(FAGMGGJEEDO.CDCBJNGFIGA);
			break;
		case FNCNDIJKHCG.RewardUp:
			if (ADJEJKOFBGN == null)
			{
				ADJEJKOFBGN = new GHILIFAPMEP.AADGAECDHHK();
			}
			ADJEJKOFBGN.MergeFrom(FAGMGGJEEDO.ADJEJKOFBGN);
			break;
		case FNCNDIJKHCG.Discount:
			if (LIHAIAPLGMA == null)
			{
				LIHAIAPLGMA = new GHILIFAPMEP.HPMLLNCJJCH();
			}
			LIHAIAPLGMA.MergeFrom(FAGMGGJEEDO.LIHAIAPLGMA);
			break;
		case FNCNDIJKHCG.RewardPoolRefresh:
			FLFJDMCBBGO = FAGMGGJEEDO.FLFJDMCBBGO;
			break;
		case FNCNDIJKHCG.SectUp:
			if (BKKODDKHKKB == null)
			{
				BKKODDKHKKB = new GHILIFAPMEP.BCGKEFJGANA();
			}
			BKKODDKHKKB.MergeFrom(FAGMGGJEEDO.BKKODDKHKKB);
			break;
		case FNCNDIJKHCG.SkipGacha:
			PJLGDGGBIFL = FAGMGGJEEDO.PJLGDGGBIFL;
			break;
		case FNCNDIJKHCG.ExtraGunPick:
			DILBIFJCDEC = FAGMGGJEEDO.DILBIFJCDEC;
			break;
		case FNCNDIJKHCG.ShopRefresh:
			CEIFIAHAFGE = FAGMGGJEEDO.CEIFIAHAFGE;
			break;
		case FNCNDIJKHCG.SectPointUp:
			if (GKLOOJOKCOD == null)
			{
				GKLOOJOKCOD = new GHILIFAPMEP.DLPMDCFJEBJ();
			}
			GKLOOJOKCOD.MergeFrom(FAGMGGJEEDO.GKLOOJOKCOD);
			break;
		case FNCNDIJKHCG.GunUpgradeDiscount:
			KALMOHJEHFP = FAGMGGJEEDO.KALMOHJEHFP;
			break;
		case FNCNDIJKHCG.GunUpgradeSectDiscount:
			if (DKDJMKAPMOC == null)
			{
				DKDJMKAPMOC = new GHILIFAPMEP.LGNFFOFDHMH();
			}
			DKDJMKAPMOC.MergeFrom(FAGMGGJEEDO.DKDJMKAPMOC);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MLDHJPCHLNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MLDHJPCHLNJ);
		}
		if (GIJACPNFDLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GIJACPNFDLI);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.Battle)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJCHLNLOBIE);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.Upgrade)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CKAMNIGDBJH);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.ItemDelete)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NPIIMFMKJEI);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.GunBan)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPCAEDKBKEP);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.GunReturn)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LIIKGDPHFEA);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.NewEvent)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GBFJPJDNIGK);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.ChipDelete)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOAADKGNCEO);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.PreciousDelete)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NOIFKODBNDO);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.BattleSkip)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ICNOJCOFBJL);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.ExtraGacha)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CDCBJNGFIGA);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.RewardUp)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ADJEJKOFBGN);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.Discount)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LIHAIAPLGMA);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.RewardPoolRefresh)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FLFJDMCBBGO);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.SectUp)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BKKODDKHKKB);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.SkipGacha)
		{
			num += 3;
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.ExtraGunPick)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DILBIFJCDEC);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.ShopRefresh)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CEIFIAHAFGE);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.SectPointUp)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GKLOOJOKCOD);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.GunUpgradeDiscount)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KALMOHJEHFP);
		}
		if (CBKHAPFFPEH == FNCNDIJKHCG.GunUpgradeSectDiscount)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DKDJMKAPMOC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				MLDHJPCHLNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GIJACPNFDLI = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				HJCHLNLOBIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
			{
				JOINEEFKECC.OIAGIPBPLIG.DGGHMPGCPKN dGGHMPGCPKN = new JOINEEFKECC.OIAGIPBPLIG.DGGHMPGCPKN();
				if (CBKHAPFFPEH == FNCNDIJKHCG.Upgrade)
				{
					dGGHMPGCPKN.MergeFrom(CKAMNIGDBJH);
				}
				NJLELAOLJLP.ReadMessage(dGGHMPGCPKN);
				CKAMNIGDBJH = dGGHMPGCPKN;
				break;
			}
			case 82u:
			{
				JOINEEFKECC.OIAGIPBPLIG.MEAPPBIDLGI mEAPPBIDLGI = new JOINEEFKECC.OIAGIPBPLIG.MEAPPBIDLGI();
				if (CBKHAPFFPEH == FNCNDIJKHCG.ItemDelete)
				{
					mEAPPBIDLGI.MergeFrom(NPIIMFMKJEI);
				}
				NJLELAOLJLP.ReadMessage(mEAPPBIDLGI);
				NPIIMFMKJEI = mEAPPBIDLGI;
				break;
			}
			case 88u:
				PPCAEDKBKEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				LIIKGDPHFEA = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				GBFJPJDNIGK = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
			{
				GHILIFAPMEP.LABAJGAIIIO lABAJGAIIIO = new GHILIFAPMEP.LABAJGAIIIO();
				if (CBKHAPFFPEH == FNCNDIJKHCG.ChipDelete)
				{
					lABAJGAIIIO.MergeFrom(HOAADKGNCEO);
				}
				NJLELAOLJLP.ReadMessage(lABAJGAIIIO);
				HOAADKGNCEO = lABAJGAIIIO;
				break;
			}
			case 122u:
			{
				GHILIFAPMEP.PBIMPECLHBE pBIMPECLHBE = new GHILIFAPMEP.PBIMPECLHBE();
				if (CBKHAPFFPEH == FNCNDIJKHCG.PreciousDelete)
				{
					pBIMPECLHBE.MergeFrom(NOIFKODBNDO);
				}
				NJLELAOLJLP.ReadMessage(pBIMPECLHBE);
				NOIFKODBNDO = pBIMPECLHBE;
				break;
			}
			case 130u:
			{
				GHILIFAPMEP.HGJMEGLNEHN hGJMEGLNEHN = new GHILIFAPMEP.HGJMEGLNEHN();
				if (CBKHAPFFPEH == FNCNDIJKHCG.BattleSkip)
				{
					hGJMEGLNEHN.MergeFrom(ICNOJCOFBJL);
				}
				NJLELAOLJLP.ReadMessage(hGJMEGLNEHN);
				ICNOJCOFBJL = hGJMEGLNEHN;
				break;
			}
			case 138u:
			{
				GHILIFAPMEP.BFJDOAKGAIM bFJDOAKGAIM = new GHILIFAPMEP.BFJDOAKGAIM();
				if (CBKHAPFFPEH == FNCNDIJKHCG.ExtraGacha)
				{
					bFJDOAKGAIM.MergeFrom(CDCBJNGFIGA);
				}
				NJLELAOLJLP.ReadMessage(bFJDOAKGAIM);
				CDCBJNGFIGA = bFJDOAKGAIM;
				break;
			}
			case 146u:
			{
				GHILIFAPMEP.AADGAECDHHK aADGAECDHHK = new GHILIFAPMEP.AADGAECDHHK();
				if (CBKHAPFFPEH == FNCNDIJKHCG.RewardUp)
				{
					aADGAECDHHK.MergeFrom(ADJEJKOFBGN);
				}
				NJLELAOLJLP.ReadMessage(aADGAECDHHK);
				ADJEJKOFBGN = aADGAECDHHK;
				break;
			}
			case 154u:
			{
				GHILIFAPMEP.HPMLLNCJJCH hPMLLNCJJCH = new GHILIFAPMEP.HPMLLNCJJCH();
				if (CBKHAPFFPEH == FNCNDIJKHCG.Discount)
				{
					hPMLLNCJJCH.MergeFrom(LIHAIAPLGMA);
				}
				NJLELAOLJLP.ReadMessage(hPMLLNCJJCH);
				LIHAIAPLGMA = hPMLLNCJJCH;
				break;
			}
			case 160u:
				FLFJDMCBBGO = NJLELAOLJLP.ReadUInt32();
				break;
			case 170u:
			{
				GHILIFAPMEP.BCGKEFJGANA bCGKEFJGANA = new GHILIFAPMEP.BCGKEFJGANA();
				if (CBKHAPFFPEH == FNCNDIJKHCG.SectUp)
				{
					bCGKEFJGANA.MergeFrom(BKKODDKHKKB);
				}
				NJLELAOLJLP.ReadMessage(bCGKEFJGANA);
				BKKODDKHKKB = bCGKEFJGANA;
				break;
			}
			case 176u:
				PJLGDGGBIFL = NJLELAOLJLP.ReadBool();
				break;
			case 184u:
				DILBIFJCDEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 192u:
				CEIFIAHAFGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 202u:
			{
				GHILIFAPMEP.DLPMDCFJEBJ dLPMDCFJEBJ = new GHILIFAPMEP.DLPMDCFJEBJ();
				if (CBKHAPFFPEH == FNCNDIJKHCG.SectPointUp)
				{
					dLPMDCFJEBJ.MergeFrom(GKLOOJOKCOD);
				}
				NJLELAOLJLP.ReadMessage(dLPMDCFJEBJ);
				GKLOOJOKCOD = dLPMDCFJEBJ;
				break;
			}
			case 208u:
				KALMOHJEHFP = NJLELAOLJLP.ReadUInt32();
				break;
			case 218u:
			{
				GHILIFAPMEP.LGNFFOFDHMH lGNFFOFDHMH = new GHILIFAPMEP.LGNFFOFDHMH();
				if (CBKHAPFFPEH == FNCNDIJKHCG.GunUpgradeSectDiscount)
				{
					lGNFFOFDHMH.MergeFrom(DKDJMKAPMOC);
				}
				NJLELAOLJLP.ReadMessage(lGNFFOFDHMH);
				DKDJMKAPMOC = lGNFFOFDHMH;
				break;
			}
			}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HNMPDEFMNGK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
