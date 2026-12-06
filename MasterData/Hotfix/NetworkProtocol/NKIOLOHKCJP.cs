using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NKIOLOHKCJP : IMessage<NKIOLOHKCJP>, IMessage, IEquatable<NKIOLOHKCJP>, IDeepCloneable<NKIOLOHKCJP>, IBufferMessage
{
	public enum ILFMFMFINMG
	{
		None = 0,
		TriggerOrder = 18,
		Remove = 19,
		Buy = 20,
		Compose = 21,
		Treat = 22,
		Toward = 23,
		RefreshShop = 24,
		LineUp = 25,
		Finish = 26,
		Transfer = 27,
		SlgRes = 28,
		CloseShop = 29,
		PickReward = 30,
		ExchangeOrder = 31,
		CopyOrder = 32,
		ShopInfo = 33,
		ChooseOrder = 34
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class FPCGMHFADOF
	{
		public enum BIHPLDAFKNO
		{
			[OriginalName("Normal")]
			Normal,
			[OriginalName("StateError")]
			StateError,
			[OriginalName("ArgsError")]
			ArgsError,
			[OriginalName("GridCanNotChoose")]
			GridCanNotChoose,
			[OriginalName("GridFunctionInvalid")]
			GridFunctionInvalid,
			[OriginalName("TowardCanNotReach")]
			TowardCanNotReach,
			[OriginalName("InstructionFull")]
			InstructionFull,
			[OriginalName("InstructionReplaceFail")]
			InstructionReplaceFail,
			[OriginalName("InstructionCanNotOperate")]
			InstructionCanNotOperate,
			[OriginalName("InstructionNotObtained")]
			InstructionNotObtained,
			[OriginalName("InstructionRequiredNotMatch")]
			InstructionRequiredNotMatch,
			[OriginalName("InstructionTargetNotInRange")]
			InstructionTargetNotInRange,
			[OriginalName("NoTeamInfo")]
			NoTeamInfo,
			[OriginalName("TeamHadAlreadySet")]
			TeamHadAlreadySet,
			[OriginalName("PointsNotEnough")]
			PointsNotEnough,
			[OriginalName("ShopStockNotEnough")]
			ShopStockNotEnough,
			[OriginalName("RoomNotExistError")]
			RoomNotExistError,
			[OriginalName("ShopAlreadyClosed")]
			ShopAlreadyClosed,
			[OriginalName("ShopRefreshLimited")]
			ShopRefreshLimited,
			[OriginalName("TeamMemberLimited")]
			TeamMemberLimited,
			[OriginalName("MonopolyFinished")]
			MonopolyFinished,
			[OriginalName("TeamMemberMismatch")]
			TeamMemberMismatch,
			[OriginalName("InvalidInstruction")]
			InvalidInstruction,
			[OriginalName("NoMoreRewardNeedPick")]
			NoMoreRewardNeedPick
		}

		[Obsolete]
		public sealed class LDDMHMADFFH : IMessage<LDDMHMADFFH>, IMessage, IEquatable<LDDMHMADFFH>, IDeepCloneable<LDDMHMADFFH>, IBufferMessage
		{
			private static readonly MessageParser<LDDMHMADFFH> MMNJJHHIGGP = new MessageParser<LDDMHMADFFH>(() => new LDDMHMADFFH());

			private UnknownFieldSet KJKHBLOGOJI;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<LDDMHMADFFH> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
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
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LDDMHMADFFH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LDDMHMADFFH);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LDDMHMADFFH Clone()
			{
				return new LDDMHMADFFH(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LDDMHMADFFH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LDDMHMADFFH(LDDMHMADFFH FAGMGGJEEDO)
				: this()
			{
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LDDMHMADFFH()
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
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		[Obsolete]
		public sealed class MFCPDKBEPNB : IMessage<MFCPDKBEPNB>, IMessage, IEquatable<MFCPDKBEPNB>, IDeepCloneable<MFCPDKBEPNB>, IBufferMessage
		{
			private static readonly MessageParser<MFCPDKBEPNB> MMNJJHHIGGP = new MessageParser<MFCPDKBEPNB>(() => new MFCPDKBEPNB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GNHDJFKFFBF = 1;

			private static readonly FieldCodec<uint> LCKNPBLHAFP = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> OGPECADBACO = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MFCPDKBEPNB> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> NJBFHPBJMMG => OGPECADBACO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MFCPDKBEPNB Clone()
			{
				return new MFCPDKBEPNB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += OGPECADBACO.CalculateSize(LCKNPBLHAFP);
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
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						OGPECADBACO.AddEntriesFrom(ref NJLELAOLJLP, LCKNPBLHAFP);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= OGPECADBACO.GetHashCode();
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
				return Equals(FAGMGGJEEDO as MFCPDKBEPNB);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MFCPDKBEPNB(MFCPDKBEPNB FAGMGGJEEDO)
				: this()
			{
				OGPECADBACO = FAGMGGJEEDO.OGPECADBACO.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				OGPECADBACO.WriteTo(ref PIDKCNDGKEF, LCKNPBLHAFP);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(MFCPDKBEPNB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					OGPECADBACO.Add(FAGMGGJEEDO.OGPECADBACO);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MFCPDKBEPNB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!OGPECADBACO.Equals(FAGMGGJEEDO.OGPECADBACO))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MFCPDKBEPNB()
			{
			}
		}

		[Obsolete]
		public sealed class NFHPCMDPIIL : IMessage<NFHPCMDPIIL>, IMessage, IEquatable<NFHPCMDPIIL>, IDeepCloneable<NFHPCMDPIIL>, IBufferMessage
		{
			private static readonly MessageParser<NFHPCMDPIIL> MMNJJHHIGGP = new MessageParser<NFHPCMDPIIL>(() => new NFHPCMDPIIL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int BHPKEFCGCLK = 2;

			private uint BPJMLFLHJJI;

			public const int MHMKHLLBLAG = 3;

			private static readonly FieldCodec<ulong> FAAPGBDAOII = FieldCodec.ForUInt64(26u);

			private readonly RepeatedField<ulong> BBFMEGMPIEK = new RepeatedField<ulong>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<NFHPCMDPIIL> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BJHIGAPDGBP
			{
				get
				{
					return NAJBBPEDLOM;
				}
				set
				{
					NAJBBPEDLOM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint FEEJPOONKEC
			{
				get
				{
					return BPJMLFLHJJI;
				}
				set
				{
					BPJMLFLHJJI = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<ulong> KKGEHCPMFDC => BBFMEGMPIEK;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(NFHPCMDPIIL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
				{
					return false;
				}
				if (FEEJPOONKEC != FAGMGGJEEDO.FEEJPOONKEC)
				{
					return false;
				}
				if (!BBFMEGMPIEK.Equals(FAGMGGJEEDO.BBFMEGMPIEK))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						FEEJPOONKEC = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
					case 26u:
						BBFMEGMPIEK.AddEntriesFrom(ref NJLELAOLJLP, FAAPGBDAOII);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(NFHPCMDPIIL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.FEEJPOONKEC != 0)
					{
						FEEJPOONKEC = FAGMGGJEEDO.FEEJPOONKEC;
					}
					BBFMEGMPIEK.Add(FAGMGGJEEDO.BBFMEGMPIEK);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NFHPCMDPIIL(NFHPCMDPIIL FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				BPJMLFLHJJI = FAGMGGJEEDO.BPJMLFLHJJI;
				BBFMEGMPIEK = FAGMGGJEEDO.BBFMEGMPIEK.Clone();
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (FEEJPOONKEC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(FEEJPOONKEC);
				}
				BBFMEGMPIEK.WriteTo(ref PIDKCNDGKEF, FAAPGBDAOII);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NFHPCMDPIIL Clone()
			{
				return new NFHPCMDPIIL(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NFHPCMDPIIL);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (FEEJPOONKEC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FEEJPOONKEC);
				}
				num += BBFMEGMPIEK.CalculateSize(FAAPGBDAOII);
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
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (FEEJPOONKEC != 0)
				{
					num ^= FEEJPOONKEC.GetHashCode();
				}
				num ^= BBFMEGMPIEK.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NFHPCMDPIIL()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		[Obsolete]
		public sealed class OLMFBDFIAEH : IMessage<OLMFBDFIAEH>, IMessage, IEquatable<OLMFBDFIAEH>, IDeepCloneable<OLMFBDFIAEH>, IBufferMessage
		{
			private static readonly MessageParser<OLMFBDFIAEH> MMNJJHHIGGP = new MessageParser<OLMFBDFIAEH>(() => new OLMFBDFIAEH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<OLMFBDFIAEH> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OLMFBDFIAEH(OLMFBDFIAEH FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= NAJBBPEDLOM.GetHashCode();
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
				num += NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(OLMFBDFIAEH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			public OLMFBDFIAEH Clone()
			{
				return new OLMFBDFIAEH(this);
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
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						NAJBBPEDLOM.AddEntriesFrom(ref NJLELAOLJLP, KDIKPJJACML);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as OLMFBDFIAEH);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OLMFBDFIAEH()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				NAJBBPEDLOM.WriteTo(ref PIDKCNDGKEF, KDIKPJJACML);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			public bool Equals(OLMFBDFIAEH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class EMMGJGHKGML : IMessage<EMMGJGHKGML>, IMessage, IEquatable<EMMGJGHKGML>, IDeepCloneable<EMMGJGHKGML>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class IMPCBKEKFGC
			{
				public enum JDIJHGKBMGJ
				{
					[OriginalName("Grid")]
					Grid,
					[OriginalName("Teammate")]
					Teammate
				}
			}

			private static readonly MessageParser<EMMGJGHKGML> MMNJJHHIGGP = new MessageParser<EMMGJGHKGML>(() => new EMMGJGHKGML());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MMCABONCJLH = 1;

			private IMPCBKEKFGC.JDIJHGKBMGJ LCFNDCBLCGL;

			public const int HOFEIGJJBHE = 2;

			private static readonly FieldCodec<uint> ONJGKLGKAOI = FieldCodec.ForUInt32(18u);

			private readonly RepeatedField<uint> HELJGCENGLP = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<EMMGJGHKGML> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IMPCBKEKFGC.JDIJHGKBMGJ GPKFJNBHPEA
			{
				get
				{
					return LCFNDCBLCGL;
				}
				set
				{
					LCFNDCBLCGL = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> CPKAEMIMMKK => HELJGCENGLP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EMMGJGHKGML(EMMGJGHKGML FAGMGGJEEDO)
				: this()
			{
				LCFNDCBLCGL = FAGMGGJEEDO.LCFNDCBLCGL;
				HELJGCENGLP = FAGMGGJEEDO.HELJGCENGLP.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as EMMGJGHKGML);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EMMGJGHKGML Clone()
			{
				return new EMMGJGHKGML(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (GPKFJNBHPEA != IMPCBKEKFGC.JDIJHGKBMGJ.Grid)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)GPKFJNBHPEA);
				}
				num += HELJGCENGLP.CalculateSize(ONJGKLGKAOI);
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
						GPKFJNBHPEA = (IMPCBKEKFGC.JDIJHGKBMGJ)NJLELAOLJLP.ReadEnum();
						break;
					case 16u:
					case 18u:
						HELJGCENGLP.AddEntriesFrom(ref NJLELAOLJLP, ONJGKLGKAOI);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(EMMGJGHKGML FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.GPKFJNBHPEA != IMPCBKEKFGC.JDIJHGKBMGJ.Grid)
					{
						GPKFJNBHPEA = FAGMGGJEEDO.GPKFJNBHPEA;
					}
					HELJGCENGLP.Add(FAGMGGJEEDO.HELJGCENGLP);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (GPKFJNBHPEA != IMPCBKEKFGC.JDIJHGKBMGJ.Grid)
				{
					num ^= GPKFJNBHPEA.GetHashCode();
				}
				num ^= HELJGCENGLP.GetHashCode();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(EMMGJGHKGML FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (GPKFJNBHPEA != FAGMGGJEEDO.GPKFJNBHPEA)
				{
					return false;
				}
				if (!HELJGCENGLP.Equals(FAGMGGJEEDO.HELJGCENGLP))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (GPKFJNBHPEA != IMPCBKEKFGC.JDIJHGKBMGJ.Grid)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)GPKFJNBHPEA);
				}
				HELJGCENGLP.WriteTo(ref PIDKCNDGKEF, ONJGKLGKAOI);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EMMGJGHKGML()
			{
			}
		}

		public sealed class OLMGPKDCLNE : IMessage<OLMGPKDCLNE>, IMessage, IEquatable<OLMGPKDCLNE>, IDeepCloneable<OLMGPKDCLNE>, IBufferMessage
		{
			private static readonly MessageParser<OLMGPKDCLNE> MMNJJHHIGGP = new MessageParser<OLMGPKDCLNE>(() => new OLMGPKDCLNE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GNHDJFKFFBF = 1;

			private static readonly FieldCodec<uint> LCKNPBLHAFP = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> OGPECADBACO = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<OLMGPKDCLNE> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> NJBFHPBJMMG => OGPECADBACO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(OLMGPKDCLNE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!OGPECADBACO.Equals(FAGMGGJEEDO.OGPECADBACO))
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
			public OLMGPKDCLNE(OLMGPKDCLNE FAGMGGJEEDO)
				: this()
			{
				OGPECADBACO = FAGMGGJEEDO.OGPECADBACO.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						OGPECADBACO.AddEntriesFrom(ref NJLELAOLJLP, LCKNPBLHAFP);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OLMGPKDCLNE()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as OLMGPKDCLNE);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				OGPECADBACO.WriteTo(ref PIDKCNDGKEF, LCKNPBLHAFP);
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
				num += OGPECADBACO.CalculateSize(LCKNPBLHAFP);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(OLMGPKDCLNE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					OGPECADBACO.Add(FAGMGGJEEDO.OGPECADBACO);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OLMGPKDCLNE Clone()
			{
				return new OLMGPKDCLNE(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= OGPECADBACO.GetHashCode();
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
		}

		public sealed class KLENGNKCGPE : IMessage<KLENGNKCGPE>, IMessage, IEquatable<KLENGNKCGPE>, IDeepCloneable<KLENGNKCGPE>, IBufferMessage
		{
			private static readonly MessageParser<KLENGNKCGPE> MMNJJHHIGGP = new MessageParser<KLENGNKCGPE>(() => new KLENGNKCGPE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int DFLLFLMMOON = 1;

			private uint LAGOLKAGBBG;

			public const int KHIEMFCEJID = 2;

			private uint IGLNBKILGMD;

			public const int AAKJPINANBF = 3;

			private static readonly FieldCodec<EMMGJGHKGML> EAILLAELHIP = FieldCodec.ForMessage(26u, EMMGJGHKGML.IDHIIDONIOL);

			private readonly RepeatedField<EMMGJGHKGML> EMBDCAJICBO = new RepeatedField<EMMGJGHKGML>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<KLENGNKCGPE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(6);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint CANANCBGLIJ
			{
				get
				{
					return LAGOLKAGBBG;
				}
				set
				{
					LAGOLKAGBBG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OGIJELGGCCI
			{
				get
				{
					return IGLNBKILGMD;
				}
				set
				{
					IGLNBKILGMD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<EMMGJGHKGML> NANMNJOCJPM => EMBDCAJICBO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KLENGNKCGPE(KLENGNKCGPE FAGMGGJEEDO)
				: this()
			{
				LAGOLKAGBBG = FAGMGGJEEDO.LAGOLKAGBBG;
				IGLNBKILGMD = FAGMGGJEEDO.IGLNBKILGMD;
				EMBDCAJICBO = FAGMGGJEEDO.EMBDCAJICBO.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (CANANCBGLIJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(CANANCBGLIJ);
				}
				if (OGIJELGGCCI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(OGIJELGGCCI);
				}
				EMBDCAJICBO.WriteTo(ref PIDKCNDGKEF, EAILLAELHIP);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (CANANCBGLIJ != 0)
				{
					num ^= CANANCBGLIJ.GetHashCode();
				}
				if (OGIJELGGCCI != 0)
				{
					num ^= OGIJELGGCCI.GetHashCode();
				}
				num ^= EMBDCAJICBO.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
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
						CANANCBGLIJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						OGIJELGGCCI = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
						EMBDCAJICBO.AddEntriesFrom(ref NJLELAOLJLP, EAILLAELHIP);
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(KLENGNKCGPE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.CANANCBGLIJ != 0)
					{
						CANANCBGLIJ = FAGMGGJEEDO.CANANCBGLIJ;
					}
					if (FAGMGGJEEDO.OGIJELGGCCI != 0)
					{
						OGIJELGGCCI = FAGMGGJEEDO.OGIJELGGCCI;
					}
					EMBDCAJICBO.Add(FAGMGGJEEDO.EMBDCAJICBO);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (CANANCBGLIJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CANANCBGLIJ);
				}
				if (OGIJELGGCCI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OGIJELGGCCI);
				}
				num += EMBDCAJICBO.CalculateSize(EAILLAELHIP);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KLENGNKCGPE()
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KLENGNKCGPE);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(KLENGNKCGPE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (CANANCBGLIJ != FAGMGGJEEDO.CANANCBGLIJ)
				{
					return false;
				}
				if (OGIJELGGCCI != FAGMGGJEEDO.OGIJELGGCCI)
				{
					return false;
				}
				if (!EMBDCAJICBO.Equals(FAGMGGJEEDO.EMBDCAJICBO))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KLENGNKCGPE Clone()
			{
				return new KLENGNKCGPE(this);
			}
		}

		public sealed class BGBLFLJJDLC : IMessage<BGBLFLJJDLC>, IMessage, IEquatable<BGBLFLJJDLC>, IDeepCloneable<BGBLFLJJDLC>, IBufferMessage
		{
			private static readonly MessageParser<BGBLFLJJDLC> MMNJJHHIGGP = new MessageParser<BGBLFLJJDLC>(() => new BGBLFLJJDLC());

			private UnknownFieldSet KJKHBLOGOJI;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BGBLFLJJDLC> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(7);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BGBLFLJJDLC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BGBLFLJJDLC Clone()
			{
				return new BGBLFLJJDLC(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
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
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BGBLFLJJDLC(BGBLFLJJDLC FAGMGGJEEDO)
				: this()
			{
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(BGBLFLJJDLC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BGBLFLJJDLC()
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BGBLFLJJDLC);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		public sealed class LOHPEEKKPLP : IMessage<LOHPEEKKPLP>, IMessage, IEquatable<LOHPEEKKPLP>, IDeepCloneable<LOHPEEKKPLP>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class KNGIMELBGEA
			{
				public sealed class INBGBDLHLLC : IMessage<INBGBDLHLLC>, IMessage, IEquatable<INBGBDLHLLC>, IDeepCloneable<INBGBDLHLLC>, IBufferMessage
				{
					private static readonly MessageParser<INBGBDLHLLC> MMNJJHHIGGP = new MessageParser<INBGBDLHLLC>(() => new INBGBDLHLLC());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int OCKGNFDNJHP = 1;

					private uint KMEPBMOJCCM;

					public const int AHAKDNLIKAM = 2;

					private int BPDNONMCBPE;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<INBGBDLHLLC> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => LOHPEEKKPLP.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint JGHOMMNALCB
					{
						get
						{
							return KMEPBMOJCCM;
						}
						set
						{
							KMEPBMOJCCM = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int IDAKMJMBEJM
					{
						get
						{
							return BPDNONMCBPE;
						}
						set
						{
							BPDNONMCBPE = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public INBGBDLHLLC Clone()
					{
						return new INBGBDLHLLC(this);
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
								JGHOMMNALCB = NJLELAOLJLP.ReadUInt32();
								break;
							case 16u:
								IDAKMJMBEJM = NJLELAOLJLP.ReadInt32();
								break;
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						if (JGHOMMNALCB != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(JGHOMMNALCB);
						}
						if (IDAKMJMBEJM != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(IDAKMJMBEJM);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(INBGBDLHLLC FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (JGHOMMNALCB != FAGMGGJEEDO.JGHOMMNALCB)
						{
							return false;
						}
						if (IDAKMJMBEJM != FAGMGGJEEDO.IDAKMJMBEJM)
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
						if (JGHOMMNALCB != 0)
						{
							num ^= JGHOMMNALCB.GetHashCode();
						}
						if (IDAKMJMBEJM != 0)
						{
							num ^= IDAKMJMBEJM.GetHashCode();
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
						return Equals(FAGMGGJEEDO as INBGBDLHLLC);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (JGHOMMNALCB != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(JGHOMMNALCB);
						}
						if (IDAKMJMBEJM != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteInt32(IDAKMJMBEJM);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public INBGBDLHLLC(INBGBDLHLLC FAGMGGJEEDO)
						: this()
					{
						KMEPBMOJCCM = FAGMGGJEEDO.KMEPBMOJCCM;
						BPDNONMCBPE = FAGMGGJEEDO.BPDNONMCBPE;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
					public INBGBDLHLLC()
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
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(INBGBDLHLLC FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.JGHOMMNALCB != 0)
							{
								JGHOMMNALCB = FAGMGGJEEDO.JGHOMMNALCB;
							}
							if (FAGMGGJEEDO.IDAKMJMBEJM != 0)
							{
								IDAKMJMBEJM = FAGMGGJEEDO.IDAKMJMBEJM;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}
				}
			}

			private static readonly MessageParser<LOHPEEKKPLP> MMNJJHHIGGP = new MessageParser<LOHPEEKKPLP>(() => new LOHPEEKKPLP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int HGGFIBDKJFC = 1;

			private static readonly FieldCodec<KNGIMELBGEA.INBGBDLHLLC> MFNNKMFEGIA = FieldCodec.ForMessage(10u, KNGIMELBGEA.INBGBDLHLLC.IDHIIDONIOL);

			private readonly RepeatedField<KNGIMELBGEA.INBGBDLHLLC> ELDLNOEPHDD = new RepeatedField<KNGIMELBGEA.INBGBDLHLLC>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LOHPEEKKPLP> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(8);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<KNGIMELBGEA.INBGBDLHLLC> ODDMLHJIHPJ => ELDLNOEPHDD;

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
				num += ELDLNOEPHDD.CalculateSize(MFNNKMFEGIA);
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
				ELDLNOEPHDD.WriteTo(ref PIDKCNDGKEF, MFNNKMFEGIA);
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
				num ^= ELDLNOEPHDD.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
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
						ELDLNOEPHDD.AddEntriesFrom(ref NJLELAOLJLP, MFNNKMFEGIA);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LOHPEEKKPLP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					ELDLNOEPHDD.Add(FAGMGGJEEDO.ELDLNOEPHDD);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LOHPEEKKPLP);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LOHPEEKKPLP Clone()
			{
				return new LOHPEEKKPLP(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LOHPEEKKPLP()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(LOHPEEKKPLP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!ELDLNOEPHDD.Equals(FAGMGGJEEDO.ELDLNOEPHDD))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LOHPEEKKPLP(LOHPEEKKPLP FAGMGGJEEDO)
				: this()
			{
				ELDLNOEPHDD = FAGMGGJEEDO.ELDLNOEPHDD.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class DMKHMFIEFON : IMessage<DMKHMFIEFON>, IMessage, IEquatable<DMKHMFIEFON>, IDeepCloneable<DMKHMFIEFON>, IBufferMessage
		{
			private static readonly MessageParser<DMKHMFIEFON> MMNJJHHIGGP = new MessageParser<DMKHMFIEFON>(() => new DMKHMFIEFON());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BGALCGJLHFE = 1;

			private static readonly FieldCodec<uint> IABBJGOGCFH = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> MPJOGNOEFIB = new RepeatedField<uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<DMKHMFIEFON> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(9);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> GIOLAPKJKCG => MPJOGNOEFIB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				MPJOGNOEFIB.WriteTo(ref PIDKCNDGKEF, IABBJGOGCFH);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DMKHMFIEFON()
			{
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DMKHMFIEFON FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					MPJOGNOEFIB.Add(FAGMGGJEEDO.MPJOGNOEFIB);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += MPJOGNOEFIB.CalculateSize(IABBJGOGCFH);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DMKHMFIEFON);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DMKHMFIEFON Clone()
			{
				return new DMKHMFIEFON(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DMKHMFIEFON(DMKHMFIEFON FAGMGGJEEDO)
				: this()
			{
				MPJOGNOEFIB = FAGMGGJEEDO.MPJOGNOEFIB.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DMKHMFIEFON FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!MPJOGNOEFIB.Equals(FAGMGGJEEDO.MPJOGNOEFIB))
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
				num ^= MPJOGNOEFIB.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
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
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						MPJOGNOEFIB.AddEntriesFrom(ref NJLELAOLJLP, IABBJGOGCFH);
					}
				}
			}
		}

		public sealed class GHKCNFPJBEL : IMessage<GHKCNFPJBEL>, IMessage, IEquatable<GHKCNFPJBEL>, IDeepCloneable<GHKCNFPJBEL>, IBufferMessage
		{
			private static readonly MessageParser<GHKCNFPJBEL> MMNJJHHIGGP = new MessageParser<GHKCNFPJBEL>(() => new GHKCNFPJBEL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OCKGNFDNJHP = 1;

			private uint KMEPBMOJCCM;

			public const int AHAKDNLIKAM = 2;

			private int BPDNONMCBPE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<GHKCNFPJBEL> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(10);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint JGHOMMNALCB
			{
				get
				{
					return KMEPBMOJCCM;
				}
				set
				{
					KMEPBMOJCCM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int IDAKMJMBEJM
			{
				get
				{
					return BPDNONMCBPE;
				}
				set
				{
					BPDNONMCBPE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (JGHOMMNALCB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(JGHOMMNALCB);
				}
				if (IDAKMJMBEJM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(IDAKMJMBEJM);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (JGHOMMNALCB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JGHOMMNALCB);
				}
				if (IDAKMJMBEJM != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(IDAKMJMBEJM);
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
			public GHKCNFPJBEL(GHKCNFPJBEL FAGMGGJEEDO)
				: this()
			{
				KMEPBMOJCCM = FAGMGGJEEDO.KMEPBMOJCCM;
				BPDNONMCBPE = FAGMGGJEEDO.BPDNONMCBPE;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (JGHOMMNALCB != 0)
				{
					num ^= JGHOMMNALCB.GetHashCode();
				}
				if (IDAKMJMBEJM != 0)
				{
					num ^= IDAKMJMBEJM.GetHashCode();
				}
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
				return Equals(FAGMGGJEEDO as GHKCNFPJBEL);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(GHKCNFPJBEL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (JGHOMMNALCB != FAGMGGJEEDO.JGHOMMNALCB)
				{
					return false;
				}
				if (IDAKMJMBEJM != FAGMGGJEEDO.IDAKMJMBEJM)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(GHKCNFPJBEL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.JGHOMMNALCB != 0)
					{
						JGHOMMNALCB = FAGMGGJEEDO.JGHOMMNALCB;
					}
					if (FAGMGGJEEDO.IDAKMJMBEJM != 0)
					{
						IDAKMJMBEJM = FAGMGGJEEDO.IDAKMJMBEJM;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GHKCNFPJBEL Clone()
			{
				return new GHKCNFPJBEL(this);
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
						JGHOMMNALCB = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						IDAKMJMBEJM = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GHKCNFPJBEL()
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}

		public sealed class AJBOIBLJBAF : IMessage<AJBOIBLJBAF>, IMessage, IEquatable<AJBOIBLJBAF>, IDeepCloneable<AJBOIBLJBAF>, IBufferMessage
		{
			private static readonly MessageParser<AJBOIBLJBAF> MMNJJHHIGGP = new MessageParser<AJBOIBLJBAF>(() => new AJBOIBLJBAF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OCKGNFDNJHP = 1;

			private uint KMEPBMOJCCM;

			public const int AHAKDNLIKAM = 2;

			private int BPDNONMCBPE;

			public const int AOCFHAGIBPH = 3;

			private static readonly FieldCodec<GHKCNFPJBEL> PHOEBNNAGCN = FieldCodec.ForMessage(26u, GHKCNFPJBEL.IDHIIDONIOL);

			private readonly RepeatedField<GHKCNFPJBEL> OOBKHHMFEKN = new RepeatedField<GHKCNFPJBEL>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<AJBOIBLJBAF> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(11);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[Obsolete]
			[DebuggerNonUserCode]
			public uint JGHOMMNALCB
			{
				get
				{
					return KMEPBMOJCCM;
				}
				set
				{
					KMEPBMOJCCM = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			[Obsolete]
			public int IDAKMJMBEJM
			{
				get
				{
					return BPDNONMCBPE;
				}
				set
				{
					BPDNONMCBPE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<GHKCNFPJBEL> DDNMLLHKJAN => OOBKHHMFEKN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AJBOIBLJBAF()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AJBOIBLJBAF Clone()
			{
				return new AJBOIBLJBAF(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (JGHOMMNALCB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JGHOMMNALCB);
				}
				if (IDAKMJMBEJM != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(IDAKMJMBEJM);
				}
				num += OOBKHHMFEKN.CalculateSize(PHOEBNNAGCN);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(AJBOIBLJBAF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.JGHOMMNALCB != 0)
					{
						JGHOMMNALCB = FAGMGGJEEDO.JGHOMMNALCB;
					}
					if (FAGMGGJEEDO.IDAKMJMBEJM != 0)
					{
						IDAKMJMBEJM = FAGMGGJEEDO.IDAKMJMBEJM;
					}
					OOBKHHMFEKN.Add(FAGMGGJEEDO.OOBKHHMFEKN);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(AJBOIBLJBAF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (JGHOMMNALCB != FAGMGGJEEDO.JGHOMMNALCB)
				{
					return false;
				}
				if (IDAKMJMBEJM != FAGMGGJEEDO.IDAKMJMBEJM)
				{
					return false;
				}
				if (!OOBKHHMFEKN.Equals(FAGMGGJEEDO.OOBKHHMFEKN))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AJBOIBLJBAF(AJBOIBLJBAF FAGMGGJEEDO)
				: this()
			{
				KMEPBMOJCCM = FAGMGGJEEDO.KMEPBMOJCCM;
				BPDNONMCBPE = FAGMGGJEEDO.BPDNONMCBPE;
				OOBKHHMFEKN = FAGMGGJEEDO.OOBKHHMFEKN.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (JGHOMMNALCB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(JGHOMMNALCB);
				}
				if (IDAKMJMBEJM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(IDAKMJMBEJM);
				}
				OOBKHHMFEKN.WriteTo(ref PIDKCNDGKEF, PHOEBNNAGCN);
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
				if (JGHOMMNALCB != 0)
				{
					num ^= JGHOMMNALCB.GetHashCode();
				}
				if (IDAKMJMBEJM != 0)
				{
					num ^= IDAKMJMBEJM.GetHashCode();
				}
				num ^= OOBKHHMFEKN.GetHashCode();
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
						JGHOMMNALCB = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						IDAKMJMBEJM = NJLELAOLJLP.ReadInt32();
						break;
					case 26u:
						OOBKHHMFEKN.AddEntriesFrom(ref NJLELAOLJLP, PHOEBNNAGCN);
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as AJBOIBLJBAF);
			}
		}

		public sealed class BAJKMLLJBBF : IMessage<BAJKMLLJBBF>, IMessage, IEquatable<BAJKMLLJBBF>, IDeepCloneable<BAJKMLLJBBF>, IBufferMessage
		{
			private static readonly MessageParser<BAJKMLLJBBF> MMNJJHHIGGP = new MessageParser<BAJKMLLJBBF>(() => new BAJKMLLJBBF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OJDALFDCKDB = 1;

			private uint BLCNLDHHEDD;

			public const int AHAKDNLIKAM = 2;

			private int BPDNONMCBPE;

			public const int PJONMCCCBBM = 3;

			private uint APJLOOIEFKI;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<BAJKMLLJBBF> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(12);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			[Obsolete]
			public uint KOLHNBOLNNM
			{
				get
				{
					return BLCNLDHHEDD;
				}
				set
				{
					BLCNLDHHEDD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int IDAKMJMBEJM
			{
				get
				{
					return BPDNONMCBPE;
				}
				set
				{
					BPDNONMCBPE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint MFBEFLKHIHE
			{
				get
				{
					return APJLOOIEFKI;
				}
				set
				{
					APJLOOIEFKI = value;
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
			public BAJKMLLJBBF Clone()
			{
				return new BAJKMLLJBBF(this);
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
						KOLHNBOLNNM = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						IDAKMJMBEJM = NJLELAOLJLP.ReadInt32();
						break;
					case 24u:
						MFBEFLKHIHE = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(BAJKMLLJBBF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (KOLHNBOLNNM != FAGMGGJEEDO.KOLHNBOLNNM)
				{
					return false;
				}
				if (IDAKMJMBEJM != FAGMGGJEEDO.IDAKMJMBEJM)
				{
					return false;
				}
				if (MFBEFLKHIHE != FAGMGGJEEDO.MFBEFLKHIHE)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(BAJKMLLJBBF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.KOLHNBOLNNM != 0)
					{
						KOLHNBOLNNM = FAGMGGJEEDO.KOLHNBOLNNM;
					}
					if (FAGMGGJEEDO.IDAKMJMBEJM != 0)
					{
						IDAKMJMBEJM = FAGMGGJEEDO.IDAKMJMBEJM;
					}
					if (FAGMGGJEEDO.MFBEFLKHIHE != 0)
					{
						MFBEFLKHIHE = FAGMGGJEEDO.MFBEFLKHIHE;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BAJKMLLJBBF(BAJKMLLJBBF FAGMGGJEEDO)
				: this()
			{
				BLCNLDHHEDD = FAGMGGJEEDO.BLCNLDHHEDD;
				BPDNONMCBPE = FAGMGGJEEDO.BPDNONMCBPE;
				APJLOOIEFKI = FAGMGGJEEDO.APJLOOIEFKI;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (KOLHNBOLNNM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KOLHNBOLNNM);
				}
				if (IDAKMJMBEJM != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(IDAKMJMBEJM);
				}
				if (MFBEFLKHIHE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MFBEFLKHIHE);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BAJKMLLJBBF()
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BAJKMLLJBBF);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (KOLHNBOLNNM != 0)
				{
					num ^= KOLHNBOLNNM.GetHashCode();
				}
				if (IDAKMJMBEJM != 0)
				{
					num ^= IDAKMJMBEJM.GetHashCode();
				}
				if (MFBEFLKHIHE != 0)
				{
					num ^= MFBEFLKHIHE.GetHashCode();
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
				if (KOLHNBOLNNM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(KOLHNBOLNNM);
				}
				if (IDAKMJMBEJM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(IDAKMJMBEJM);
				}
				if (MFBEFLKHIHE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(MFBEFLKHIHE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class HGJDNNBJABL : IMessage<HGJDNNBJABL>, IMessage, IEquatable<HGJDNNBJABL>, IDeepCloneable<HGJDNNBJABL>, IBufferMessage
		{
			private static readonly MessageParser<HGJDNNBJABL> MMNJJHHIGGP = new MessageParser<HGJDNNBJABL>(() => new HGJDNNBJABL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KCLKLCIGNEM = 1;

			private uint CJDMNHDHKLE;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<HGJDNNBJABL> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(13);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint PHFLBOFBCPL
			{
				get
				{
					return CJDMNHDHKLE;
				}
				set
				{
					CJDMNHDHKLE = value;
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
			public bool Equals(HGJDNNBJABL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (PHFLBOFBCPL != FAGMGGJEEDO.PHFLBOFBCPL)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
						PHFLBOFBCPL = NJLELAOLJLP.ReadUInt32();
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (PHFLBOFBCPL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(PHFLBOFBCPL);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HGJDNNBJABL()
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
			public void MergeFrom(HGJDNNBJABL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.PHFLBOFBCPL != 0)
					{
						PHFLBOFBCPL = FAGMGGJEEDO.PHFLBOFBCPL;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (PHFLBOFBCPL != 0)
				{
					num ^= PHFLBOFBCPL.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HGJDNNBJABL Clone()
			{
				return new HGJDNNBJABL(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HGJDNNBJABL);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HGJDNNBJABL(HGJDNNBJABL FAGMGGJEEDO)
				: this()
			{
				CJDMNHDHKLE = FAGMGGJEEDO.CJDMNHDHKLE;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (PHFLBOFBCPL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PHFLBOFBCPL);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class OAFBPHAOLOP : IMessage<OAFBPHAOLOP>, IMessage, IEquatable<OAFBPHAOLOP>, IDeepCloneable<OAFBPHAOLOP>, IBufferMessage
		{
			private static readonly MessageParser<OAFBPHAOLOP> MMNJJHHIGGP = new MessageParser<OAFBPHAOLOP>(() => new OAFBPHAOLOP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LPDMKABEHLJ = 1;

			private static readonly FieldCodec<uint> MNAIPCFIFFB = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> PPEKMLDDNND = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<OAFBPHAOLOP> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(14);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> OMPKIALFHKL => PPEKMLDDNND;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				PPEKMLDDNND.WriteTo(ref PIDKCNDGKEF, MNAIPCFIFFB);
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
				num ^= PPEKMLDDNND.GetHashCode();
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
			public int CalculateSize()
			{
				int num = 0;
				num += PPEKMLDDNND.CalculateSize(MNAIPCFIFFB);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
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
			public OAFBPHAOLOP()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as OAFBPHAOLOP);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(OAFBPHAOLOP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					PPEKMLDDNND.Add(FAGMGGJEEDO.PPEKMLDDNND);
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
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						PPEKMLDDNND.AddEntriesFrom(ref NJLELAOLJLP, MNAIPCFIFFB);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OAFBPHAOLOP(OAFBPHAOLOP FAGMGGJEEDO)
				: this()
			{
				PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(OAFBPHAOLOP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!PPEKMLDDNND.Equals(FAGMGGJEEDO.PPEKMLDDNND))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OAFBPHAOLOP Clone()
			{
				return new OAFBPHAOLOP(this);
			}
		}

		public sealed class IIGPABIFINE : IMessage<IIGPABIFINE>, IMessage, IEquatable<IIGPABIFINE>, IDeepCloneable<IIGPABIFINE>, IBufferMessage
		{
			private static readonly MessageParser<IIGPABIFINE> MMNJJHHIGGP = new MessageParser<IIGPABIFINE>(() => new IIGPABIFINE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OCKGNFDNJHP = 1;

			private uint KMEPBMOJCCM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IIGPABIFINE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(15);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint JGHOMMNALCB
			{
				get
				{
					return KMEPBMOJCCM;
				}
				set
				{
					KMEPBMOJCCM = value;
				}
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
						JGHOMMNALCB = NJLELAOLJLP.ReadUInt32();
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(IIGPABIFINE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (JGHOMMNALCB != FAGMGGJEEDO.JGHOMMNALCB)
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
				if (JGHOMMNALCB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JGHOMMNALCB);
				}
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
				if (JGHOMMNALCB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(JGHOMMNALCB);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IIGPABIFINE Clone()
			{
				return new IIGPABIFINE(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (JGHOMMNALCB != 0)
				{
					num ^= JGHOMMNALCB.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(IIGPABIFINE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.JGHOMMNALCB != 0)
					{
						JGHOMMNALCB = FAGMGGJEEDO.JGHOMMNALCB;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IIGPABIFINE(IIGPABIFINE FAGMGGJEEDO)
				: this()
			{
				KMEPBMOJCCM = FAGMGGJEEDO.KMEPBMOJCCM;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IIGPABIFINE);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IIGPABIFINE()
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
		}

		public sealed class NNBNKGACPBL : IMessage<NNBNKGACPBL>, IMessage, IEquatable<NNBNKGACPBL>, IDeepCloneable<NNBNKGACPBL>, IBufferMessage
		{
			private static readonly MessageParser<NNBNKGACPBL> MMNJJHHIGGP = new MessageParser<NNBNKGACPBL>(() => new NNBNKGACPBL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CLMGOGLDOIJ = 1;

			private uint LDJKFJGCFPK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NNBNKGACPBL> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(16);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint NLNIOFKGBOH
			{
				get
				{
					return LDJKFJGCFPK;
				}
				set
				{
					LDJKFJGCFPK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NNBNKGACPBL Clone()
			{
				return new NNBNKGACPBL(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NNBNKGACPBL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.NLNIOFKGBOH != 0)
					{
						NLNIOFKGBOH = FAGMGGJEEDO.NLNIOFKGBOH;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(NNBNKGACPBL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (NLNIOFKGBOH != FAGMGGJEEDO.NLNIOFKGBOH)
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
				if (NLNIOFKGBOH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NLNIOFKGBOH);
				}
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
						NLNIOFKGBOH = NJLELAOLJLP.ReadUInt32();
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NNBNKGACPBL()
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
			public NNBNKGACPBL(NNBNKGACPBL FAGMGGJEEDO)
				: this()
			{
				LDJKFJGCFPK = FAGMGGJEEDO.LDJKFJGCFPK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NNBNKGACPBL);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (NLNIOFKGBOH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(NLNIOFKGBOH);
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
				if (NLNIOFKGBOH != 0)
				{
					num ^= NLNIOFKGBOH.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class BAGJOOALLII : IMessage<BAGJOOALLII>, IMessage, IEquatable<BAGJOOALLII>, IDeepCloneable<BAGJOOALLII>, IBufferMessage
		{
			private static readonly MessageParser<BAGJOOALLII> MMNJJHHIGGP = new MessageParser<BAGJOOALLII>(() => new BAGJOOALLII());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CIBDNDPHGAD = 1;

			private uint BPIOBIEJNBB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BAGJOOALLII> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(17);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint MCLOGDOBJIH
			{
				get
				{
					return BPIOBIEJNBB;
				}
				set
				{
					BPIOBIEJNBB = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (MCLOGDOBJIH != 0)
				{
					num ^= MCLOGDOBJIH.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BAGJOOALLII FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MCLOGDOBJIH != FAGMGGJEEDO.MCLOGDOBJIH)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			public BAGJOOALLII Clone()
			{
				return new BAGJOOALLII(this);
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
						MCLOGDOBJIH = NJLELAOLJLP.ReadUInt32();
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MCLOGDOBJIH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(MCLOGDOBJIH);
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
				if (MCLOGDOBJIH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MCLOGDOBJIH);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BAGJOOALLII(BAGJOOALLII FAGMGGJEEDO)
				: this()
			{
				BPIOBIEJNBB = FAGMGGJEEDO.BPIOBIEJNBB;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(BAGJOOALLII FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MCLOGDOBJIH != 0)
					{
						MCLOGDOBJIH = FAGMGGJEEDO.MCLOGDOBJIH;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BAGJOOALLII);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BAGJOOALLII()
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
		}

		public sealed class PKIJOCGCDFA : IMessage<PKIJOCGCDFA>, IMessage, IEquatable<PKIJOCGCDFA>, IDeepCloneable<PKIJOCGCDFA>, IBufferMessage
		{
			private static readonly MessageParser<PKIJOCGCDFA> MMNJJHHIGGP = new MessageParser<PKIJOCGCDFA>(() => new PKIJOCGCDFA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KCLKLCIGNEM = 1;

			private uint CJDMNHDHKLE;

			public const int AHAKDNLIKAM = 2;

			private int BPDNONMCBPE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<PKIJOCGCDFA> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NKIOLOHKCJP.AJBGJDMNCDO.NestedTypes.get_Item(18);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint PHFLBOFBCPL
			{
				get
				{
					return CJDMNHDHKLE;
				}
				set
				{
					CJDMNHDHKLE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int IDAKMJMBEJM
			{
				get
				{
					return BPDNONMCBPE;
				}
				set
				{
					BPDNONMCBPE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (PHFLBOFBCPL != 0)
				{
					num ^= PHFLBOFBCPL.GetHashCode();
				}
				if (IDAKMJMBEJM != 0)
				{
					num ^= IDAKMJMBEJM.GetHashCode();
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
				if (PHFLBOFBCPL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(PHFLBOFBCPL);
				}
				if (IDAKMJMBEJM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(IDAKMJMBEJM);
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
				return Equals(FAGMGGJEEDO as PKIJOCGCDFA);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PKIJOCGCDFA()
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
						PHFLBOFBCPL = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						IDAKMJMBEJM = NJLELAOLJLP.ReadInt32();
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
			public void MergeFrom(PKIJOCGCDFA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.PHFLBOFBCPL != 0)
					{
						PHFLBOFBCPL = FAGMGGJEEDO.PHFLBOFBCPL;
					}
					if (FAGMGGJEEDO.IDAKMJMBEJM != 0)
					{
						IDAKMJMBEJM = FAGMGGJEEDO.IDAKMJMBEJM;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(PKIJOCGCDFA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (PHFLBOFBCPL != FAGMGGJEEDO.PHFLBOFBCPL)
				{
					return false;
				}
				if (IDAKMJMBEJM != FAGMGGJEEDO.IDAKMJMBEJM)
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
				if (PHFLBOFBCPL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PHFLBOFBCPL);
				}
				if (IDAKMJMBEJM != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(IDAKMJMBEJM);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PKIJOCGCDFA Clone()
			{
				return new PKIJOCGCDFA(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PKIJOCGCDFA(PKIJOCGCDFA FAGMGGJEEDO)
				: this()
			{
				CJDMNHDHKLE = FAGMGGJEEDO.CJDMNHDHKLE;
				BPDNONMCBPE = FAGMGGJEEDO.BPDNONMCBPE;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<NKIOLOHKCJP> MMNJJHHIGGP = new MessageParser<NKIOLOHKCJP>(() => new NKIOLOHKCJP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BCMPIBJHMHM = 18;

	public const int DFKGFMJGALG = 19;

	public const int GJMNPOJADIM = 20;

	public const int GIFPPLHPLCJ = 21;

	public const int EMOPEAFFIIF = 22;

	public const int BOBECNPGBEG = 23;

	public const int OBNMFFINNPO = 24;

	public const int GNHDJFKFFBF = 25;

	public const int HCCAMJDCMPI = 26;

	public const int HKNMEGNEBPD = 27;

	public const int PFEELDNIJNO = 28;

	public const int GGCBOPBONFD = 29;

	public const int FOBKNJNAJCE = 30;

	public const int JFHNPNNPKED = 31;

	public const int AOCFHAGIBPH = 32;

	public const int NEECFIJHDPN = 33;

	public const int AIBNDMPHCMP = 34;

	private object ADCPJPLDBEE;

	private ILFMFMFINMG FMJKOJJGBMA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NKIOLOHKCJP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(27);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPCGMHFADOF.KLENGNKCGPE PPKIDCHCGCA
	{
		get
		{
			if (FMJKOJJGBMA != ILFMFMFINMG.TriggerOrder)
			{
				return null;
			}
			return (FPCGMHFADOF.KLENGNKCGPE)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ILFMFMFINMG.TriggerOrder : ILFMFMFINMG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPCGMHFADOF.IIGPABIFINE BPHECINOEEH
	{
		get
		{
			if (FMJKOJJGBMA != ILFMFMFINMG.Remove)
			{
				return null;
			}
			return (FPCGMHFADOF.IIGPABIFINE)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ILFMFMFINMG.Remove : ILFMFMFINMG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPCGMHFADOF.BAJKMLLJBBF DCHKNKLFPOG
	{
		get
		{
			if (FMJKOJJGBMA != ILFMFMFINMG.Buy)
			{
				return null;
			}
			return (FPCGMHFADOF.BAJKMLLJBBF)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ILFMFMFINMG.Buy : ILFMFMFINMG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPCGMHFADOF.HGJDNNBJABL FDENMFLKEEK
	{
		get
		{
			if (FMJKOJJGBMA != ILFMFMFINMG.Compose)
			{
				return null;
			}
			return (FPCGMHFADOF.HGJDNNBJABL)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ILFMFMFINMG.Compose : ILFMFMFINMG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPCGMHFADOF.OAFBPHAOLOP FOACMOLNOOO
	{
		get
		{
			if (FMJKOJJGBMA != ILFMFMFINMG.Treat)
			{
				return null;
			}
			return (FPCGMHFADOF.OAFBPHAOLOP)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ILFMFMFINMG.Treat : ILFMFMFINMG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPCGMHFADOF.NNBNKGACPBL DNIIFPFGJFM
	{
		get
		{
			if (FMJKOJJGBMA != ILFMFMFINMG.Toward)
			{
				return null;
			}
			return (FPCGMHFADOF.NNBNKGACPBL)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ILFMFMFINMG.Toward : ILFMFMFINMG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPCGMHFADOF.BGBLFLJJDLC KCLKDHOFCPD
	{
		get
		{
			if (FMJKOJJGBMA != ILFMFMFINMG.RefreshShop)
			{
				return null;
			}
			return (FPCGMHFADOF.BGBLFLJJDLC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ILFMFMFINMG.RefreshShop : ILFMFMFINMG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPCGMHFADOF.OLMGPKDCLNE NJBFHPBJMMG
	{
		get
		{
			if (FMJKOJJGBMA != ILFMFMFINMG.LineUp)
			{
				return null;
			}
			return (FPCGMHFADOF.OLMGPKDCLNE)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ILFMFMFINMG.LineUp : ILFMFMFINMG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPCGMHFADOF.BGBLFLJJDLC HJHNNCMCBGH
	{
		get
		{
			if (FMJKOJJGBMA != ILFMFMFINMG.Finish)
			{
				return null;
			}
			return (FPCGMHFADOF.BGBLFLJJDLC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ILFMFMFINMG.Finish : ILFMFMFINMG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPCGMHFADOF.BAGJOOALLII FPMOGLKCHAM
	{
		get
		{
			if (FMJKOJJGBMA != ILFMFMFINMG.Transfer)
			{
				return null;
			}
			return (FPCGMHFADOF.BAGJOOALLII)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ILFMFMFINMG.Transfer : ILFMFMFINMG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPCGMHFADOF.BGBLFLJJDLC JBBFJOCHCNE
	{
		get
		{
			if (FMJKOJJGBMA != ILFMFMFINMG.SlgRes)
			{
				return null;
			}
			return (FPCGMHFADOF.BGBLFLJJDLC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ILFMFMFINMG.SlgRes : ILFMFMFINMG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPCGMHFADOF.BGBLFLJJDLC NPPHPIIIIEN
	{
		get
		{
			if (FMJKOJJGBMA != ILFMFMFINMG.CloseShop)
			{
				return null;
			}
			return (FPCGMHFADOF.BGBLFLJJDLC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ILFMFMFINMG.CloseShop : ILFMFMFINMG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPCGMHFADOF.LOHPEEKKPLP JBFDMBGNELN
	{
		get
		{
			if (FMJKOJJGBMA != ILFMFMFINMG.PickReward)
			{
				return null;
			}
			return (FPCGMHFADOF.LOHPEEKKPLP)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ILFMFMFINMG.PickReward : ILFMFMFINMG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPCGMHFADOF.DMKHMFIEFON LBJCPKGFECA
	{
		get
		{
			if (FMJKOJJGBMA != ILFMFMFINMG.ExchangeOrder)
			{
				return null;
			}
			return (FPCGMHFADOF.DMKHMFIEFON)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ILFMFMFINMG.ExchangeOrder : ILFMFMFINMG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPCGMHFADOF.AJBOIBLJBAF DDNMLLHKJAN
	{
		get
		{
			if (FMJKOJJGBMA != ILFMFMFINMG.CopyOrder)
			{
				return null;
			}
			return (FPCGMHFADOF.AJBOIBLJBAF)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ILFMFMFINMG.CopyOrder : ILFMFMFINMG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPCGMHFADOF.BGBLFLJJDLC OHMABFMKPKE
	{
		get
		{
			if (FMJKOJJGBMA != ILFMFMFINMG.ShopInfo)
			{
				return null;
			}
			return (FPCGMHFADOF.BGBLFLJJDLC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ILFMFMFINMG.ShopInfo : ILFMFMFINMG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPCGMHFADOF.PKIJOCGCDFA HAJKMBELKDF
	{
		get
		{
			if (FMJKOJJGBMA != ILFMFMFINMG.ChooseOrder)
			{
				return null;
			}
			return (FPCGMHFADOF.PKIJOCGCDFA)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ILFMFMFINMG.ChooseOrder : ILFMFMFINMG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ILFMFMFINMG OCBKOKIHDOB => FMJKOJJGBMA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NKIOLOHKCJP()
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
	public NKIOLOHKCJP Clone()
	{
		return new NKIOLOHKCJP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FMJKOJJGBMA == ILFMFMFINMG.TriggerOrder)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PPKIDCHCGCA);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Remove)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BPHECINOEEH);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Buy)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DCHKNKLFPOG);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Compose)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FDENMFLKEEK);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Treat)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FOACMOLNOOO);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Toward)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DNIIFPFGJFM);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.RefreshShop)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KCLKDHOFCPD);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.LineUp)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NJBFHPBJMMG);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Finish)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HJHNNCMCBGH);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Transfer)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FPMOGLKCHAM);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.SlgRes)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JBBFJOCHCNE);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.CloseShop)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NPPHPIIIIEN);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.PickReward)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JBFDMBGNELN);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.ExchangeOrder)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LBJCPKGFECA);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.CopyOrder)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DDNMLLHKJAN);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.ShopInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OHMABFMKPKE);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.ChooseOrder)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HAJKMBELKDF);
		}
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKIOLOHKCJP);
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 146u:
			{
				FPCGMHFADOF.KLENGNKCGPE kLENGNKCGPE = new FPCGMHFADOF.KLENGNKCGPE();
				if (FMJKOJJGBMA == ILFMFMFINMG.TriggerOrder)
				{
					kLENGNKCGPE.MergeFrom(PPKIDCHCGCA);
				}
				NJLELAOLJLP.ReadMessage(kLENGNKCGPE);
				PPKIDCHCGCA = kLENGNKCGPE;
				break;
			}
			case 154u:
			{
				FPCGMHFADOF.IIGPABIFINE iIGPABIFINE = new FPCGMHFADOF.IIGPABIFINE();
				if (FMJKOJJGBMA == ILFMFMFINMG.Remove)
				{
					iIGPABIFINE.MergeFrom(BPHECINOEEH);
				}
				NJLELAOLJLP.ReadMessage(iIGPABIFINE);
				BPHECINOEEH = iIGPABIFINE;
				break;
			}
			case 162u:
			{
				FPCGMHFADOF.BAJKMLLJBBF bAJKMLLJBBF = new FPCGMHFADOF.BAJKMLLJBBF();
				if (FMJKOJJGBMA == ILFMFMFINMG.Buy)
				{
					bAJKMLLJBBF.MergeFrom(DCHKNKLFPOG);
				}
				NJLELAOLJLP.ReadMessage(bAJKMLLJBBF);
				DCHKNKLFPOG = bAJKMLLJBBF;
				break;
			}
			case 170u:
			{
				FPCGMHFADOF.HGJDNNBJABL hGJDNNBJABL = new FPCGMHFADOF.HGJDNNBJABL();
				if (FMJKOJJGBMA == ILFMFMFINMG.Compose)
				{
					hGJDNNBJABL.MergeFrom(FDENMFLKEEK);
				}
				NJLELAOLJLP.ReadMessage(hGJDNNBJABL);
				FDENMFLKEEK = hGJDNNBJABL;
				break;
			}
			case 178u:
			{
				FPCGMHFADOF.OAFBPHAOLOP oAFBPHAOLOP = new FPCGMHFADOF.OAFBPHAOLOP();
				if (FMJKOJJGBMA == ILFMFMFINMG.Treat)
				{
					oAFBPHAOLOP.MergeFrom(FOACMOLNOOO);
				}
				NJLELAOLJLP.ReadMessage(oAFBPHAOLOP);
				FOACMOLNOOO = oAFBPHAOLOP;
				break;
			}
			case 186u:
			{
				FPCGMHFADOF.NNBNKGACPBL nNBNKGACPBL = new FPCGMHFADOF.NNBNKGACPBL();
				if (FMJKOJJGBMA == ILFMFMFINMG.Toward)
				{
					nNBNKGACPBL.MergeFrom(DNIIFPFGJFM);
				}
				NJLELAOLJLP.ReadMessage(nNBNKGACPBL);
				DNIIFPFGJFM = nNBNKGACPBL;
				break;
			}
			case 194u:
			{
				FPCGMHFADOF.BGBLFLJJDLC bGBLFLJJDLC3 = new FPCGMHFADOF.BGBLFLJJDLC();
				if (FMJKOJJGBMA == ILFMFMFINMG.RefreshShop)
				{
					bGBLFLJJDLC3.MergeFrom(KCLKDHOFCPD);
				}
				NJLELAOLJLP.ReadMessage(bGBLFLJJDLC3);
				KCLKDHOFCPD = bGBLFLJJDLC3;
				break;
			}
			case 202u:
			{
				FPCGMHFADOF.OLMGPKDCLNE oLMGPKDCLNE = new FPCGMHFADOF.OLMGPKDCLNE();
				if (FMJKOJJGBMA == ILFMFMFINMG.LineUp)
				{
					oLMGPKDCLNE.MergeFrom(NJBFHPBJMMG);
				}
				NJLELAOLJLP.ReadMessage(oLMGPKDCLNE);
				NJBFHPBJMMG = oLMGPKDCLNE;
				break;
			}
			case 210u:
			{
				FPCGMHFADOF.BGBLFLJJDLC bGBLFLJJDLC4 = new FPCGMHFADOF.BGBLFLJJDLC();
				if (FMJKOJJGBMA == ILFMFMFINMG.Finish)
				{
					bGBLFLJJDLC4.MergeFrom(HJHNNCMCBGH);
				}
				NJLELAOLJLP.ReadMessage(bGBLFLJJDLC4);
				HJHNNCMCBGH = bGBLFLJJDLC4;
				break;
			}
			case 218u:
			{
				FPCGMHFADOF.BAGJOOALLII bAGJOOALLII = new FPCGMHFADOF.BAGJOOALLII();
				if (FMJKOJJGBMA == ILFMFMFINMG.Transfer)
				{
					bAGJOOALLII.MergeFrom(FPMOGLKCHAM);
				}
				NJLELAOLJLP.ReadMessage(bAGJOOALLII);
				FPMOGLKCHAM = bAGJOOALLII;
				break;
			}
			case 226u:
			{
				FPCGMHFADOF.BGBLFLJJDLC bGBLFLJJDLC = new FPCGMHFADOF.BGBLFLJJDLC();
				if (FMJKOJJGBMA == ILFMFMFINMG.SlgRes)
				{
					bGBLFLJJDLC.MergeFrom(JBBFJOCHCNE);
				}
				NJLELAOLJLP.ReadMessage(bGBLFLJJDLC);
				JBBFJOCHCNE = bGBLFLJJDLC;
				break;
			}
			case 234u:
			{
				FPCGMHFADOF.BGBLFLJJDLC bGBLFLJJDLC5 = new FPCGMHFADOF.BGBLFLJJDLC();
				if (FMJKOJJGBMA == ILFMFMFINMG.CloseShop)
				{
					bGBLFLJJDLC5.MergeFrom(NPPHPIIIIEN);
				}
				NJLELAOLJLP.ReadMessage(bGBLFLJJDLC5);
				NPPHPIIIIEN = bGBLFLJJDLC5;
				break;
			}
			case 242u:
			{
				FPCGMHFADOF.LOHPEEKKPLP lOHPEEKKPLP = new FPCGMHFADOF.LOHPEEKKPLP();
				if (FMJKOJJGBMA == ILFMFMFINMG.PickReward)
				{
					lOHPEEKKPLP.MergeFrom(JBFDMBGNELN);
				}
				NJLELAOLJLP.ReadMessage(lOHPEEKKPLP);
				JBFDMBGNELN = lOHPEEKKPLP;
				break;
			}
			case 250u:
			{
				FPCGMHFADOF.DMKHMFIEFON dMKHMFIEFON = new FPCGMHFADOF.DMKHMFIEFON();
				if (FMJKOJJGBMA == ILFMFMFINMG.ExchangeOrder)
				{
					dMKHMFIEFON.MergeFrom(LBJCPKGFECA);
				}
				NJLELAOLJLP.ReadMessage(dMKHMFIEFON);
				LBJCPKGFECA = dMKHMFIEFON;
				break;
			}
			case 258u:
			{
				FPCGMHFADOF.AJBOIBLJBAF aJBOIBLJBAF = new FPCGMHFADOF.AJBOIBLJBAF();
				if (FMJKOJJGBMA == ILFMFMFINMG.CopyOrder)
				{
					aJBOIBLJBAF.MergeFrom(DDNMLLHKJAN);
				}
				NJLELAOLJLP.ReadMessage(aJBOIBLJBAF);
				DDNMLLHKJAN = aJBOIBLJBAF;
				break;
			}
			case 266u:
			{
				FPCGMHFADOF.BGBLFLJJDLC bGBLFLJJDLC2 = new FPCGMHFADOF.BGBLFLJJDLC();
				if (FMJKOJJGBMA == ILFMFMFINMG.ShopInfo)
				{
					bGBLFLJJDLC2.MergeFrom(OHMABFMKPKE);
				}
				NJLELAOLJLP.ReadMessage(bGBLFLJJDLC2);
				OHMABFMKPKE = bGBLFLJJDLC2;
				break;
			}
			case 274u:
			{
				FPCGMHFADOF.PKIJOCGCDFA pKIJOCGCDFA = new FPCGMHFADOF.PKIJOCGCDFA();
				if (FMJKOJJGBMA == ILFMFMFINMG.ChooseOrder)
				{
					pKIJOCGCDFA.MergeFrom(HAJKMBELKDF);
				}
				NJLELAOLJLP.ReadMessage(pKIJOCGCDFA);
				HAJKMBELKDF = pKIJOCGCDFA;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NKIOLOHKCJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case ILFMFMFINMG.TriggerOrder:
			if (PPKIDCHCGCA == null)
			{
				PPKIDCHCGCA = new FPCGMHFADOF.KLENGNKCGPE();
			}
			PPKIDCHCGCA.MergeFrom(FAGMGGJEEDO.PPKIDCHCGCA);
			break;
		case ILFMFMFINMG.Remove:
			if (BPHECINOEEH == null)
			{
				BPHECINOEEH = new FPCGMHFADOF.IIGPABIFINE();
			}
			BPHECINOEEH.MergeFrom(FAGMGGJEEDO.BPHECINOEEH);
			break;
		case ILFMFMFINMG.Buy:
			if (DCHKNKLFPOG == null)
			{
				DCHKNKLFPOG = new FPCGMHFADOF.BAJKMLLJBBF();
			}
			DCHKNKLFPOG.MergeFrom(FAGMGGJEEDO.DCHKNKLFPOG);
			break;
		case ILFMFMFINMG.Compose:
			if (FDENMFLKEEK == null)
			{
				FDENMFLKEEK = new FPCGMHFADOF.HGJDNNBJABL();
			}
			FDENMFLKEEK.MergeFrom(FAGMGGJEEDO.FDENMFLKEEK);
			break;
		case ILFMFMFINMG.Treat:
			if (FOACMOLNOOO == null)
			{
				FOACMOLNOOO = new FPCGMHFADOF.OAFBPHAOLOP();
			}
			FOACMOLNOOO.MergeFrom(FAGMGGJEEDO.FOACMOLNOOO);
			break;
		case ILFMFMFINMG.Toward:
			if (DNIIFPFGJFM == null)
			{
				DNIIFPFGJFM = new FPCGMHFADOF.NNBNKGACPBL();
			}
			DNIIFPFGJFM.MergeFrom(FAGMGGJEEDO.DNIIFPFGJFM);
			break;
		case ILFMFMFINMG.RefreshShop:
			if (KCLKDHOFCPD == null)
			{
				KCLKDHOFCPD = new FPCGMHFADOF.BGBLFLJJDLC();
			}
			KCLKDHOFCPD.MergeFrom(FAGMGGJEEDO.KCLKDHOFCPD);
			break;
		case ILFMFMFINMG.LineUp:
			if (NJBFHPBJMMG == null)
			{
				NJBFHPBJMMG = new FPCGMHFADOF.OLMGPKDCLNE();
			}
			NJBFHPBJMMG.MergeFrom(FAGMGGJEEDO.NJBFHPBJMMG);
			break;
		case ILFMFMFINMG.Finish:
			if (HJHNNCMCBGH == null)
			{
				HJHNNCMCBGH = new FPCGMHFADOF.BGBLFLJJDLC();
			}
			HJHNNCMCBGH.MergeFrom(FAGMGGJEEDO.HJHNNCMCBGH);
			break;
		case ILFMFMFINMG.Transfer:
			if (FPMOGLKCHAM == null)
			{
				FPMOGLKCHAM = new FPCGMHFADOF.BAGJOOALLII();
			}
			FPMOGLKCHAM.MergeFrom(FAGMGGJEEDO.FPMOGLKCHAM);
			break;
		case ILFMFMFINMG.SlgRes:
			if (JBBFJOCHCNE == null)
			{
				JBBFJOCHCNE = new FPCGMHFADOF.BGBLFLJJDLC();
			}
			JBBFJOCHCNE.MergeFrom(FAGMGGJEEDO.JBBFJOCHCNE);
			break;
		case ILFMFMFINMG.CloseShop:
			if (NPPHPIIIIEN == null)
			{
				NPPHPIIIIEN = new FPCGMHFADOF.BGBLFLJJDLC();
			}
			NPPHPIIIIEN.MergeFrom(FAGMGGJEEDO.NPPHPIIIIEN);
			break;
		case ILFMFMFINMG.PickReward:
			if (JBFDMBGNELN == null)
			{
				JBFDMBGNELN = new FPCGMHFADOF.LOHPEEKKPLP();
			}
			JBFDMBGNELN.MergeFrom(FAGMGGJEEDO.JBFDMBGNELN);
			break;
		case ILFMFMFINMG.ExchangeOrder:
			if (LBJCPKGFECA == null)
			{
				LBJCPKGFECA = new FPCGMHFADOF.DMKHMFIEFON();
			}
			LBJCPKGFECA.MergeFrom(FAGMGGJEEDO.LBJCPKGFECA);
			break;
		case ILFMFMFINMG.CopyOrder:
			if (DDNMLLHKJAN == null)
			{
				DDNMLLHKJAN = new FPCGMHFADOF.AJBOIBLJBAF();
			}
			DDNMLLHKJAN.MergeFrom(FAGMGGJEEDO.DDNMLLHKJAN);
			break;
		case ILFMFMFINMG.ShopInfo:
			if (OHMABFMKPKE == null)
			{
				OHMABFMKPKE = new FPCGMHFADOF.BGBLFLJJDLC();
			}
			OHMABFMKPKE.MergeFrom(FAGMGGJEEDO.OHMABFMKPKE);
			break;
		case ILFMFMFINMG.ChooseOrder:
			if (HAJKMBELKDF == null)
			{
				HAJKMBELKDF = new FPCGMHFADOF.PKIJOCGCDFA();
			}
			HAJKMBELKDF.MergeFrom(FAGMGGJEEDO.HAJKMBELKDF);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = ILFMFMFINMG.None;
		ADCPJPLDBEE = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FMJKOJJGBMA == ILFMFMFINMG.TriggerOrder)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteMessage(PPKIDCHCGCA);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Remove)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteMessage(BPHECINOEEH);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Buy)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteMessage(DCHKNKLFPOG);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Compose)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteMessage(FDENMFLKEEK);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Treat)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteMessage(FOACMOLNOOO);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Toward)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteMessage(DNIIFPFGJFM);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.RefreshShop)
		{
			PIDKCNDGKEF.WriteRawTag(194, 1);
			PIDKCNDGKEF.WriteMessage(KCLKDHOFCPD);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.LineUp)
		{
			PIDKCNDGKEF.WriteRawTag(202, 1);
			PIDKCNDGKEF.WriteMessage(NJBFHPBJMMG);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Finish)
		{
			PIDKCNDGKEF.WriteRawTag(210, 1);
			PIDKCNDGKEF.WriteMessage(HJHNNCMCBGH);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Transfer)
		{
			PIDKCNDGKEF.WriteRawTag(218, 1);
			PIDKCNDGKEF.WriteMessage(FPMOGLKCHAM);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.SlgRes)
		{
			PIDKCNDGKEF.WriteRawTag(226, 1);
			PIDKCNDGKEF.WriteMessage(JBBFJOCHCNE);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.CloseShop)
		{
			PIDKCNDGKEF.WriteRawTag(234, 1);
			PIDKCNDGKEF.WriteMessage(NPPHPIIIIEN);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.PickReward)
		{
			PIDKCNDGKEF.WriteRawTag(242, 1);
			PIDKCNDGKEF.WriteMessage(JBFDMBGNELN);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.ExchangeOrder)
		{
			PIDKCNDGKEF.WriteRawTag(250, 1);
			PIDKCNDGKEF.WriteMessage(LBJCPKGFECA);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.CopyOrder)
		{
			PIDKCNDGKEF.WriteRawTag(130, 2);
			PIDKCNDGKEF.WriteMessage(DDNMLLHKJAN);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.ShopInfo)
		{
			PIDKCNDGKEF.WriteRawTag(138, 2);
			PIDKCNDGKEF.WriteMessage(OHMABFMKPKE);
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.ChooseOrder)
		{
			PIDKCNDGKEF.WriteRawTag(146, 2);
			PIDKCNDGKEF.WriteMessage(HAJKMBELKDF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NKIOLOHKCJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(PPKIDCHCGCA, FAGMGGJEEDO.PPKIDCHCGCA))
		{
			return false;
		}
		if (!object.Equals(BPHECINOEEH, FAGMGGJEEDO.BPHECINOEEH))
		{
			return false;
		}
		if (!object.Equals(DCHKNKLFPOG, FAGMGGJEEDO.DCHKNKLFPOG))
		{
			return false;
		}
		if (!object.Equals(FDENMFLKEEK, FAGMGGJEEDO.FDENMFLKEEK))
		{
			return false;
		}
		if (!object.Equals(FOACMOLNOOO, FAGMGGJEEDO.FOACMOLNOOO))
		{
			return false;
		}
		if (!object.Equals(DNIIFPFGJFM, FAGMGGJEEDO.DNIIFPFGJFM))
		{
			return false;
		}
		if (!object.Equals(KCLKDHOFCPD, FAGMGGJEEDO.KCLKDHOFCPD))
		{
			return false;
		}
		if (!object.Equals(NJBFHPBJMMG, FAGMGGJEEDO.NJBFHPBJMMG))
		{
			return false;
		}
		if (!object.Equals(HJHNNCMCBGH, FAGMGGJEEDO.HJHNNCMCBGH))
		{
			return false;
		}
		if (!object.Equals(FPMOGLKCHAM, FAGMGGJEEDO.FPMOGLKCHAM))
		{
			return false;
		}
		if (!object.Equals(JBBFJOCHCNE, FAGMGGJEEDO.JBBFJOCHCNE))
		{
			return false;
		}
		if (!object.Equals(NPPHPIIIIEN, FAGMGGJEEDO.NPPHPIIIIEN))
		{
			return false;
		}
		if (!object.Equals(JBFDMBGNELN, FAGMGGJEEDO.JBFDMBGNELN))
		{
			return false;
		}
		if (!object.Equals(LBJCPKGFECA, FAGMGGJEEDO.LBJCPKGFECA))
		{
			return false;
		}
		if (!object.Equals(DDNMLLHKJAN, FAGMGGJEEDO.DDNMLLHKJAN))
		{
			return false;
		}
		if (!object.Equals(OHMABFMKPKE, FAGMGGJEEDO.OHMABFMKPKE))
		{
			return false;
		}
		if (!object.Equals(HAJKMBELKDF, FAGMGGJEEDO.HAJKMBELKDF))
		{
			return false;
		}
		if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FMJKOJJGBMA == ILFMFMFINMG.TriggerOrder)
		{
			num ^= PPKIDCHCGCA.GetHashCode();
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Remove)
		{
			num ^= BPHECINOEEH.GetHashCode();
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Buy)
		{
			num ^= DCHKNKLFPOG.GetHashCode();
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Compose)
		{
			num ^= FDENMFLKEEK.GetHashCode();
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Treat)
		{
			num ^= FOACMOLNOOO.GetHashCode();
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Toward)
		{
			num ^= DNIIFPFGJFM.GetHashCode();
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.RefreshShop)
		{
			num ^= KCLKDHOFCPD.GetHashCode();
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.LineUp)
		{
			num ^= NJBFHPBJMMG.GetHashCode();
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Finish)
		{
			num ^= HJHNNCMCBGH.GetHashCode();
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.Transfer)
		{
			num ^= FPMOGLKCHAM.GetHashCode();
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.SlgRes)
		{
			num ^= JBBFJOCHCNE.GetHashCode();
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.CloseShop)
		{
			num ^= NPPHPIIIIEN.GetHashCode();
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.PickReward)
		{
			num ^= JBFDMBGNELN.GetHashCode();
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.ExchangeOrder)
		{
			num ^= LBJCPKGFECA.GetHashCode();
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.CopyOrder)
		{
			num ^= DDNMLLHKJAN.GetHashCode();
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.ShopInfo)
		{
			num ^= OHMABFMKPKE.GetHashCode();
		}
		if (FMJKOJJGBMA == ILFMFMFINMG.ChooseOrder)
		{
			num ^= HAJKMBELKDF.GetHashCode();
		}
		num ^= (int)FMJKOJJGBMA;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NKIOLOHKCJP(NKIOLOHKCJP FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case ILFMFMFINMG.TriggerOrder:
			PPKIDCHCGCA = FAGMGGJEEDO.PPKIDCHCGCA.Clone();
			break;
		case ILFMFMFINMG.Remove:
			BPHECINOEEH = FAGMGGJEEDO.BPHECINOEEH.Clone();
			break;
		case ILFMFMFINMG.Buy:
			DCHKNKLFPOG = FAGMGGJEEDO.DCHKNKLFPOG.Clone();
			break;
		case ILFMFMFINMG.Compose:
			FDENMFLKEEK = FAGMGGJEEDO.FDENMFLKEEK.Clone();
			break;
		case ILFMFMFINMG.Treat:
			FOACMOLNOOO = FAGMGGJEEDO.FOACMOLNOOO.Clone();
			break;
		case ILFMFMFINMG.Toward:
			DNIIFPFGJFM = FAGMGGJEEDO.DNIIFPFGJFM.Clone();
			break;
		case ILFMFMFINMG.RefreshShop:
			KCLKDHOFCPD = FAGMGGJEEDO.KCLKDHOFCPD.Clone();
			break;
		case ILFMFMFINMG.LineUp:
			NJBFHPBJMMG = FAGMGGJEEDO.NJBFHPBJMMG.Clone();
			break;
		case ILFMFMFINMG.Finish:
			HJHNNCMCBGH = FAGMGGJEEDO.HJHNNCMCBGH.Clone();
			break;
		case ILFMFMFINMG.Transfer:
			FPMOGLKCHAM = FAGMGGJEEDO.FPMOGLKCHAM.Clone();
			break;
		case ILFMFMFINMG.SlgRes:
			JBBFJOCHCNE = FAGMGGJEEDO.JBBFJOCHCNE.Clone();
			break;
		case ILFMFMFINMG.CloseShop:
			NPPHPIIIIEN = FAGMGGJEEDO.NPPHPIIIIEN.Clone();
			break;
		case ILFMFMFINMG.PickReward:
			JBFDMBGNELN = FAGMGGJEEDO.JBFDMBGNELN.Clone();
			break;
		case ILFMFMFINMG.ExchangeOrder:
			LBJCPKGFECA = FAGMGGJEEDO.LBJCPKGFECA.Clone();
			break;
		case ILFMFMFINMG.CopyOrder:
			DDNMLLHKJAN = FAGMGGJEEDO.DDNMLLHKJAN.Clone();
			break;
		case ILFMFMFINMG.ShopInfo:
			OHMABFMKPKE = FAGMGGJEEDO.OHMABFMKPKE.Clone();
			break;
		case ILFMFMFINMG.ChooseOrder:
			HAJKMBELKDF = FAGMGGJEEDO.HAJKMBELKDF.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
