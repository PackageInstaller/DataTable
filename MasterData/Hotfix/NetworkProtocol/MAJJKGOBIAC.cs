using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MAJJKGOBIAC : IMessage<MAJJKGOBIAC>, IMessage, IEquatable<MAJJKGOBIAC>, IDeepCloneable<MAJJKGOBIAC>, IBufferMessage
{
	public enum LLEELLGJEDK
	{
		None = 0,
		Battlev2 = 61,
		Move = 3,
		Idle = 4,
		PrepareBattle = 7,
		CancelPrepareBattle = 8,
		Ladder = 9,
		CancelLadder = 10,
		Interaction = 13,
		CancelInteraction = 14,
		SetLeader = 31,
		Equip = 32,
		PickInteraction = 56,
		InteractWith = 60,
		PickDown = 52,
		TakeCoverTo = 57,
		LeaveCover = 58,
		OpenPanel = 62,
		ClosePanel = 63,
		ClimbLadder = 64,
		ChoosePath = 66,
		CarOperation = 67,
		AimInteraction = 68,
		FireInteraction = 69,
		InteractionActive = 70,
		RoomRefresh = 71,
		EatDish = 72
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class LCJGKPGCDHA
	{
		public enum AGAANHMLNFO
		{
			[OriginalName("Normal")]
			Normal = 0,
			[OriginalName("StateError")]
			StateError = 1,
			[OriginalName("ArgsError")]
			ArgsError = 2,
			[OriginalName("ItemNotFound")]
			ItemNotFound = 3,
			[OriginalName("BagsFull")]
			BagsFull = 4,
			[OriginalName("MoveError")]
			MoveError = 5,
			[OriginalName("PickError")]
			PickError = 6,
			[OriginalName("PickDownError")]
			PickDownError = 7,
			[OriginalName("PickDownBagIsFull")]
			PickDownBagIsFull = 8,
			[OriginalName("RetreatError")]
			RetreatError = 10,
			[OriginalName("BattleError")]
			BattleError = 11,
			[OriginalName("BulletError")]
			BulletError = 12,
			[OriginalName("TakeCoverError")]
			TakeCoverError = 13,
			[OriginalName("LadderNotExistError")]
			LadderNotExistError = 14,
			[OriginalName("NotInLadderAreaError")]
			NotInLadderAreaError = 15,
			[OriginalName("TimeSeqError")]
			TimeSeqError = 16,
			[OriginalName("RoomNotExistError")]
			RoomNotExistError = 17,
			[OriginalName("MoveWithBarrierError")]
			MoveWithBarrierError = 18
		}

		public enum GFBJHFEAMFO
		{
			[OriginalName("Default")]
			Default = 0,
			[OriginalName("OpenTask")]
			OpenTask = 1,
			[OriginalName("OpenCamera")]
			OpenCamera = 2,
			[OriginalName("Tutorial")]
			Tutorial = 4,
			[OriginalName("Aiming")]
			Aiming = 8,
			[OriginalName("Server")]
			Server = 0x10,
			[OriginalName("InteractTo")]
			InteractTo = 0x20,
			[OriginalName("Perform")]
			Perform = 0x40
		}

		public sealed class LEMMICCELMI : IMessage<LEMMICCELMI>, IMessage, IEquatable<LEMMICCELMI>, IDeepCloneable<LEMMICCELMI>, IBufferMessage
		{
			private static readonly MessageParser<LEMMICCELMI> MMNJJHHIGGP = new MessageParser<LEMMICCELMI>(() => new LEMMICCELMI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LEMMICCELMI> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => MAJJKGOBIAC.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LEMMICCELMI()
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
			public LEMMICCELMI(LEMMICCELMI FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LEMMICCELMI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LEMMICCELMI Clone()
			{
				return new LEMMICCELMI(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LEMMICCELMI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LEMMICCELMI FAGMGGJEEDO)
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
		}

		public sealed class BEPHPHJFLHG : IMessage<BEPHPHJFLHG>, IMessage, IEquatable<BEPHPHJFLHG>, IDeepCloneable<BEPHPHJFLHG>, IBufferMessage
		{
			private static readonly MessageParser<BEPHPHJFLHG> MMNJJHHIGGP = new MessageParser<BEPHPHJFLHG>(() => new BEPHPHJFLHG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EDEPKCKJCJC = 1;

			private static readonly FieldCodec<ulong> HCHCJNCPIOD = FieldCodec.ForUInt64(10u);

			private readonly RepeatedField<ulong> CJHLLCFFFDP = new RepeatedField<ulong>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BEPHPHJFLHG> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => MAJJKGOBIAC.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<ulong> AILLJFKNAEJ => CJHLLCFFFDP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BEPHPHJFLHG FAGMGGJEEDO)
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BEPHPHJFLHG(BEPHPHJFLHG FAGMGGJEEDO)
				: this()
			{
				CJHLLCFFFDP = FAGMGGJEEDO.CJHLLCFFFDP.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BEPHPHJFLHG()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
			public void MergeFrom(BEPHPHJFLHG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					CJHLLCFFFDP.Add(FAGMGGJEEDO.CJHLLCFFFDP);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BEPHPHJFLHG);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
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
						CJHLLCFFFDP.AddEntriesFrom(ref NJLELAOLJLP, HCHCJNCPIOD);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BEPHPHJFLHG Clone()
			{
				return new BEPHPHJFLHG(this);
			}
		}

		public sealed class JMCCBALMCJC : IMessage<JMCCBALMCJC>, IMessage, IEquatable<JMCCBALMCJC>, IDeepCloneable<JMCCBALMCJC>, IBufferMessage
		{
			private static readonly MessageParser<JMCCBALMCJC> MMNJJHHIGGP = new MessageParser<JMCCBALMCJC>(() => new JMCCBALMCJC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BFFFJAFHEFN = 1;

			private uint HBKIGBMGKNE;

			public const int LOOEMEHOFIF = 2;

			private static readonly FieldCodec<ulong> OCACGECBCJN = FieldCodec.ForUInt64(18u);

			private readonly RepeatedField<ulong> IDLOOGLINAH = new RepeatedField<ulong>();

			public const int LDELACJEAHH = 3;

			private static readonly FieldCodec<CKNBAEMJBAB> FGLHNFMDNBO = FieldCodec.ForMessage(26u, CKNBAEMJBAB.IDHIIDONIOL);

			private readonly RepeatedField<CKNBAEMJBAB> HCHMGIIPJAG = new RepeatedField<CKNBAEMJBAB>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JMCCBALMCJC> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => MAJJKGOBIAC.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint HEFPHBCPCNN
			{
				get
				{
					return HBKIGBMGKNE;
				}
				set
				{
					HBKIGBMGKNE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<ulong> ILPHFBAEMLG => IDLOOGLINAH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<CKNBAEMJBAB> AINLKIFCIBG => HCHMGIIPJAG;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JMCCBALMCJC()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(JMCCBALMCJC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (HEFPHBCPCNN != FAGMGGJEEDO.HEFPHBCPCNN)
				{
					return false;
				}
				if (!IDLOOGLINAH.Equals(FAGMGGJEEDO.IDLOOGLINAH))
				{
					return false;
				}
				if (!HCHMGIIPJAG.Equals(FAGMGGJEEDO.HCHMGIIPJAG))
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
				if (HEFPHBCPCNN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HEFPHBCPCNN);
				}
				num += IDLOOGLINAH.CalculateSize(OCACGECBCJN);
				num += HCHMGIIPJAG.CalculateSize(FGLHNFMDNBO);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JMCCBALMCJC Clone()
			{
				return new JMCCBALMCJC(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(JMCCBALMCJC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.HEFPHBCPCNN != 0)
					{
						HEFPHBCPCNN = FAGMGGJEEDO.HEFPHBCPCNN;
					}
					IDLOOGLINAH.Add(FAGMGGJEEDO.IDLOOGLINAH);
					HCHMGIIPJAG.Add(FAGMGGJEEDO.HCHMGIIPJAG);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JMCCBALMCJC);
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
						HEFPHBCPCNN = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
					case 18u:
						IDLOOGLINAH.AddEntriesFrom(ref NJLELAOLJLP, OCACGECBCJN);
						break;
					case 26u:
						HCHMGIIPJAG.AddEntriesFrom(ref NJLELAOLJLP, FGLHNFMDNBO);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JMCCBALMCJC(JMCCBALMCJC FAGMGGJEEDO)
				: this()
			{
				HBKIGBMGKNE = FAGMGGJEEDO.HBKIGBMGKNE;
				IDLOOGLINAH = FAGMGGJEEDO.IDLOOGLINAH.Clone();
				HCHMGIIPJAG = FAGMGGJEEDO.HCHMGIIPJAG.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (HEFPHBCPCNN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(HEFPHBCPCNN);
				}
				IDLOOGLINAH.WriteTo(ref PIDKCNDGKEF, OCACGECBCJN);
				HCHMGIIPJAG.WriteTo(ref PIDKCNDGKEF, FGLHNFMDNBO);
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
				if (HEFPHBCPCNN != 0)
				{
					num ^= HEFPHBCPCNN.GetHashCode();
				}
				num ^= IDLOOGLINAH.GetHashCode();
				num ^= HCHMGIIPJAG.GetHashCode();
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}

		public sealed class LBAFIBJLMND : IMessage<LBAFIBJLMND>, IMessage, IEquatable<LBAFIBJLMND>, IDeepCloneable<LBAFIBJLMND>, IBufferMessage
		{
			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class LOCBGPBFGFG
			{
				public enum JAGGJCCHBPF
				{
					[OriginalName("AddBlood")]
					AddBlood,
					[OriginalName("Revive")]
					Revive
				}
			}

			private static readonly MessageParser<LBAFIBJLMND> MMNJJHHIGGP = new MessageParser<LBAFIBJLMND>(() => new LBAFIBJLMND());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int JEKJPCMBFMH = 2;

			private LOCBGPBFGFG.JAGGJCCHBPF MPHPLEHCJJJ;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<LBAFIBJLMND> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => MAJJKGOBIAC.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LOCBGPBFGFG.JAGGJCCHBPF GKLDPPIANGH
			{
				get
				{
					return MPHPLEHCJJJ;
				}
				set
				{
					MPHPLEHCJJJ = value;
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LBAFIBJLMND);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LBAFIBJLMND FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.GKLDPPIANGH != LOCBGPBFGFG.JAGGJCCHBPF.AddBlood)
					{
						GKLDPPIANGH = FAGMGGJEEDO.GKLDPPIANGH;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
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
				if (GKLDPPIANGH != LOCBGPBFGFG.JAGGJCCHBPF.AddBlood)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)GKLDPPIANGH);
				}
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
			public LBAFIBJLMND Clone()
			{
				return new LBAFIBJLMND(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LBAFIBJLMND(LBAFIBJLMND FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				MPHPLEHCJJJ = FAGMGGJEEDO.MPHPLEHCJJJ;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LBAFIBJLMND()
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
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (GKLDPPIANGH != LOCBGPBFGFG.JAGGJCCHBPF.AddBlood)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteEnum((int)GKLDPPIANGH);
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
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (GKLDPPIANGH != LOCBGPBFGFG.JAGGJCCHBPF.AddBlood)
				{
					num ^= GKLDPPIANGH.GetHashCode();
				}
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
			public bool Equals(LBAFIBJLMND FAGMGGJEEDO)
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
				if (GKLDPPIANGH != FAGMGGJEEDO.GKLDPPIANGH)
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
						GKLDPPIANGH = (LOCBGPBFGFG.JAGGJCCHBPF)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}
		}

		public sealed class HOHKKDMDFLJ : IMessage<HOHKKDMDFLJ>, IMessage, IEquatable<HOHKKDMDFLJ>, IDeepCloneable<HOHKKDMDFLJ>, IBufferMessage
		{
			public enum GCFBANPBKAN
			{
				None = 0,
				PickInteraction = 2,
				Item = 3,
				Repair = 4
			}

			private static readonly MessageParser<HOHKKDMDFLJ> MMNJJHHIGGP = new MessageParser<HOHKKDMDFLJ>(() => new HOHKKDMDFLJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CJKNAADOOHC = 1;

			private uint MEOKILPIJBK;

			public const int FCGECMCNPHB = 2;

			public const int ADPDJHAPKEB = 3;

			public const int NMPEFMOGKDN = 4;

			private object ADCPJPLDBEE;

			private GCFBANPBKAN FMJKOJJGBMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<HOHKKDMDFLJ> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => MAJJKGOBIAC.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint ACIBPBNJPFD
			{
				get
				{
					return MEOKILPIJBK;
				}
				set
				{
					MEOKILPIJBK = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JMCCBALMCJC GHDABLAMFJN
			{
				get
				{
					if (FMJKOJJGBMA != GCFBANPBKAN.PickInteraction)
					{
						return null;
					}
					return (JMCCBALMCJC)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? GCFBANPBKAN.PickInteraction : GCFBANPBKAN.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CKNBAEMJBAB BBIPLPPPFFN
			{
				get
				{
					if (FMJKOJJGBMA != GCFBANPBKAN.Item)
					{
						return null;
					}
					return (CKNBAEMJBAB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? GCFBANPBKAN.Item : GCFBANPBKAN.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LBAFIBJLMND EEOPLCOGJAJ
			{
				get
				{
					if (FMJKOJJGBMA != GCFBANPBKAN.Repair)
					{
						return null;
					}
					return (LBAFIBJLMND)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? GCFBANPBKAN.Repair : GCFBANPBKAN.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GCFBANPBKAN OCBKOKIHDOB => FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = GCFBANPBKAN.None;
				ADCPJPLDBEE = null;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HOHKKDMDFLJ);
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
				if (ACIBPBNJPFD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
				}
				if (FMJKOJJGBMA == GCFBANPBKAN.PickInteraction)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(GHDABLAMFJN);
				}
				if (FMJKOJJGBMA == GCFBANPBKAN.Item)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BBIPLPPPFFN);
				}
				if (FMJKOJJGBMA == GCFBANPBKAN.Repair)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(EEOPLCOGJAJ);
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
						ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
					{
						JMCCBALMCJC jMCCBALMCJC = new JMCCBALMCJC();
						if (FMJKOJJGBMA == GCFBANPBKAN.PickInteraction)
						{
							jMCCBALMCJC.MergeFrom(GHDABLAMFJN);
						}
						NJLELAOLJLP.ReadMessage(jMCCBALMCJC);
						GHDABLAMFJN = jMCCBALMCJC;
						break;
					}
					case 26u:
					{
						CKNBAEMJBAB cKNBAEMJBAB = new CKNBAEMJBAB();
						if (FMJKOJJGBMA == GCFBANPBKAN.Item)
						{
							cKNBAEMJBAB.MergeFrom(BBIPLPPPFFN);
						}
						NJLELAOLJLP.ReadMessage(cKNBAEMJBAB);
						BBIPLPPPFFN = cKNBAEMJBAB;
						break;
					}
					case 34u:
					{
						LBAFIBJLMND lBAFIBJLMND = new LBAFIBJLMND();
						if (FMJKOJJGBMA == GCFBANPBKAN.Repair)
						{
							lBAFIBJLMND.MergeFrom(EEOPLCOGJAJ);
						}
						NJLELAOLJLP.ReadMessage(lBAFIBJLMND);
						EEOPLCOGJAJ = lBAFIBJLMND;
						break;
					}
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HOHKKDMDFLJ(HOHKKDMDFLJ FAGMGGJEEDO)
				: this()
			{
				MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case GCFBANPBKAN.PickInteraction:
					GHDABLAMFJN = FAGMGGJEEDO.GHDABLAMFJN.Clone();
					break;
				case GCFBANPBKAN.Item:
					BBIPLPPPFFN = FAGMGGJEEDO.BBIPLPPPFFN.Clone();
					break;
				case GCFBANPBKAN.Repair:
					EEOPLCOGJAJ = FAGMGGJEEDO.EEOPLCOGJAJ.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(HOHKKDMDFLJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
				{
					ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case GCFBANPBKAN.PickInteraction:
					if (GHDABLAMFJN == null)
					{
						GHDABLAMFJN = new JMCCBALMCJC();
					}
					GHDABLAMFJN.MergeFrom(FAGMGGJEEDO.GHDABLAMFJN);
					break;
				case GCFBANPBKAN.Item:
					if (BBIPLPPPFFN == null)
					{
						BBIPLPPPFFN = new CKNBAEMJBAB();
					}
					BBIPLPPPFFN.MergeFrom(FAGMGGJEEDO.BBIPLPPPFFN);
					break;
				case GCFBANPBKAN.Repair:
					if (EEOPLCOGJAJ == null)
					{
						EEOPLCOGJAJ = new LBAFIBJLMND();
					}
					EEOPLCOGJAJ.MergeFrom(FAGMGGJEEDO.EEOPLCOGJAJ);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (ACIBPBNJPFD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
				}
				if (FMJKOJJGBMA == GCFBANPBKAN.PickInteraction)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(GHDABLAMFJN);
				}
				if (FMJKOJJGBMA == GCFBANPBKAN.Item)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(BBIPLPPPFFN);
				}
				if (FMJKOJJGBMA == GCFBANPBKAN.Repair)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(EEOPLCOGJAJ);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HOHKKDMDFLJ()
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
			public HOHKKDMDFLJ Clone()
			{
				return new HOHKKDMDFLJ(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (ACIBPBNJPFD != 0)
				{
					num ^= ACIBPBNJPFD.GetHashCode();
				}
				if (FMJKOJJGBMA == GCFBANPBKAN.PickInteraction)
				{
					num ^= GHDABLAMFJN.GetHashCode();
				}
				if (FMJKOJJGBMA == GCFBANPBKAN.Item)
				{
					num ^= BBIPLPPPFFN.GetHashCode();
				}
				if (FMJKOJJGBMA == GCFBANPBKAN.Repair)
				{
					num ^= EEOPLCOGJAJ.GetHashCode();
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
			public bool Equals(HOHKKDMDFLJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (ACIBPBNJPFD != FAGMGGJEEDO.ACIBPBNJPFD)
				{
					return false;
				}
				if (!object.Equals(GHDABLAMFJN, FAGMGGJEEDO.GHDABLAMFJN))
				{
					return false;
				}
				if (!object.Equals(BBIPLPPPFFN, FAGMGGJEEDO.BBIPLPPPFFN))
				{
					return false;
				}
				if (!object.Equals(EEOPLCOGJAJ, FAGMGGJEEDO.EEOPLCOGJAJ))
				{
					return false;
				}
				if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class NNBGACALBLI : IMessage<NNBGACALBLI>, IMessage, IEquatable<NNBGACALBLI>, IDeepCloneable<NNBGACALBLI>, IBufferMessage
		{
			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class CLHNPNCDDMP
			{
				public enum HMHLJALBFFL
				{
					[OriginalName("Default")]
					Default,
					[OriginalName("Interaction")]
					Interaction,
					[OriginalName("ActiveAndClimb")]
					ActiveAndClimb
				}
			}

			private static readonly MessageParser<NNBGACALBLI> MMNJJHHIGGP = new MessageParser<NNBGACALBLI>(() => new NNBGACALBLI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GGPLJCOMEBG = 1;

			private uint ILAIAFOEKEL;

			public const int JCPFIHABGJF = 2;

			private GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ EBCFFIJJPBG;

			public const int BKBEFDKAMED = 3;

			private CLHNPNCDDMP.HMHLJALBFFL FPIDAEMJIGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<NNBGACALBLI> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => MAJJKGOBIAC.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint HMFMJOHEJPD
			{
				get
				{
					return ILAIAFOEKEL;
				}
				set
				{
					ILAIAFOEKEL = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ FMGBEOFMIDM
			{
				get
				{
					return EBCFFIJJPBG;
				}
				set
				{
					EBCFFIJJPBG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CLHNPNCDDMP.HMHLJALBFFL HLKAPJPOODP
			{
				get
				{
					return FPIDAEMJIGP;
				}
				set
				{
					FPIDAEMJIGP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NNBGACALBLI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.HMFMJOHEJPD != 0)
				{
					HMFMJOHEJPD = FAGMGGJEEDO.HMFMJOHEJPD;
				}
				if (FAGMGGJEEDO.EBCFFIJJPBG != null)
				{
					if (EBCFFIJJPBG == null)
					{
						FMGBEOFMIDM = new GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ();
					}
					FMGBEOFMIDM.MergeFrom(FAGMGGJEEDO.FMGBEOFMIDM);
				}
				if (FAGMGGJEEDO.HLKAPJPOODP != CLHNPNCDDMP.HMHLJALBFFL.Default)
				{
					HLKAPJPOODP = FAGMGGJEEDO.HLKAPJPOODP;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (HMFMJOHEJPD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HMFMJOHEJPD);
				}
				if (EBCFFIJJPBG != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FMGBEOFMIDM);
				}
				if (HLKAPJPOODP != CLHNPNCDDMP.HMHLJALBFFL.Default)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)HLKAPJPOODP);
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
			public NNBGACALBLI()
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
				if (HMFMJOHEJPD != 0)
				{
					num ^= HMFMJOHEJPD.GetHashCode();
				}
				if (EBCFFIJJPBG != null)
				{
					num ^= FMGBEOFMIDM.GetHashCode();
				}
				if (HLKAPJPOODP != CLHNPNCDDMP.HMHLJALBFFL.Default)
				{
					num ^= HLKAPJPOODP.GetHashCode();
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
				if (HMFMJOHEJPD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(HMFMJOHEJPD);
				}
				if (EBCFFIJJPBG != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(FMGBEOFMIDM);
				}
				if (HLKAPJPOODP != CLHNPNCDDMP.HMHLJALBFFL.Default)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteEnum((int)HLKAPJPOODP);
				}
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
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 8u:
						HMFMJOHEJPD = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						if (EBCFFIJJPBG == null)
						{
							FMGBEOFMIDM = new GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ();
						}
						NJLELAOLJLP.ReadMessage(FMGBEOFMIDM);
						break;
					case 24u:
						HLKAPJPOODP = (CLHNPNCDDMP.HMHLJALBFFL)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NNBGACALBLI Clone()
			{
				return new NNBGACALBLI(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NNBGACALBLI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(NNBGACALBLI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (HMFMJOHEJPD != FAGMGGJEEDO.HMFMJOHEJPD)
				{
					return false;
				}
				if (!object.Equals(FMGBEOFMIDM, FAGMGGJEEDO.FMGBEOFMIDM))
				{
					return false;
				}
				if (HLKAPJPOODP != FAGMGGJEEDO.HLKAPJPOODP)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NNBGACALBLI(NNBGACALBLI FAGMGGJEEDO)
				: this()
			{
				ILAIAFOEKEL = FAGMGGJEEDO.ILAIAFOEKEL;
				EBCFFIJJPBG = ((FAGMGGJEEDO.EBCFFIJJPBG != null) ? FAGMGGJEEDO.EBCFFIJJPBG.Clone() : null);
				FPIDAEMJIGP = FAGMGGJEEDO.FPIDAEMJIGP;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}

		public sealed class MKIFJJHKOBK : IMessage<MKIFJJHKOBK>, IMessage, IEquatable<MKIFJJHKOBK>, IDeepCloneable<MKIFJJHKOBK>, IBufferMessage
		{
			private static readonly MessageParser<MKIFJJHKOBK> MMNJJHHIGGP = new MessageParser<MKIFJJHKOBK>(() => new MKIFJJHKOBK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BHIFOAAPFKA = 1;

			private uint JCEEIACFNBA;

			public const int LHJBCCHLLHB = 2;

			private int OABFILPBLDD;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MKIFJJHKOBK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => MAJJKGOBIAC.AJBGJDMNCDO.NestedTypes.get_Item(6);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint JALCFFBOLHM
			{
				get
				{
					return JCEEIACFNBA;
				}
				set
				{
					JCEEIACFNBA = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int BFNMHCFDELN
			{
				get
				{
					return OABFILPBLDD;
				}
				set
				{
					OABFILPBLDD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MKIFJJHKOBK Clone()
			{
				return new MKIFJJHKOBK(this);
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
						JALCFFBOLHM = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						BFNMHCFDELN = NJLELAOLJLP.ReadInt32();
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
			public int CalculateSize()
			{
				int num = 0;
				if (JALCFFBOLHM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JALCFFBOLHM);
				}
				if (BFNMHCFDELN != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(BFNMHCFDELN);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MKIFJJHKOBK(MKIFJJHKOBK FAGMGGJEEDO)
				: this()
			{
				JCEEIACFNBA = FAGMGGJEEDO.JCEEIACFNBA;
				OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MKIFJJHKOBK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (JALCFFBOLHM != FAGMGGJEEDO.JALCFFBOLHM)
				{
					return false;
				}
				if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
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
				if (JALCFFBOLHM != 0)
				{
					num ^= JALCFFBOLHM.GetHashCode();
				}
				if (BFNMHCFDELN != 0)
				{
					num ^= BFNMHCFDELN.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(MKIFJJHKOBK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.JALCFFBOLHM != 0)
					{
						JALCFFBOLHM = FAGMGGJEEDO.JALCFFBOLHM;
					}
					if (FAGMGGJEEDO.BFNMHCFDELN != 0)
					{
						BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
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
			public MKIFJJHKOBK()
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
				if (JALCFFBOLHM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(JALCFFBOLHM);
				}
				if (BFNMHCFDELN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(BFNMHCFDELN);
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
				return Equals(FAGMGGJEEDO as MKIFJJHKOBK);
			}
		}

		public sealed class ILFKPOOPINP : IMessage<ILFKPOOPINP>, IMessage, IEquatable<ILFKPOOPINP>, IDeepCloneable<ILFKPOOPINP>, IBufferMessage
		{
			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class MODGDJAJEMN
			{
				public enum NGKODNBPAJG
				{
					[OriginalName("Default")]
					Default,
					[OriginalName("EngineStart")]
					EngineStart,
					[OriginalName("Move")]
					Move,
					[OriginalName("Stop")]
					Stop,
					[OriginalName("Reverse")]
					Reverse,
					[OriginalName("StopReverse")]
					StopReverse
				}
			}

			private static readonly MessageParser<ILFKPOOPINP> MMNJJHHIGGP = new MessageParser<ILFKPOOPINP>(() => new ILFKPOOPINP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BHIFOAAPFKA = 1;

			private uint JCEEIACFNBA;

			public const int DJKFPGGEHGG = 2;

			private MODGDJAJEMN.NGKODNBPAJG KPINFJPHDIM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ILFKPOOPINP> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => MAJJKGOBIAC.AJBGJDMNCDO.NestedTypes.get_Item(7);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint JALCFFBOLHM
			{
				get
				{
					return JCEEIACFNBA;
				}
				set
				{
					JCEEIACFNBA = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MODGDJAJEMN.NGKODNBPAJG DGLKPNPFLJJ
			{
				get
				{
					return KPINFJPHDIM;
				}
				set
				{
					KPINFJPHDIM = value;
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
			public ILFKPOOPINP()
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (JALCFFBOLHM != 0)
				{
					num ^= JALCFFBOLHM.GetHashCode();
				}
				if (DGLKPNPFLJJ != MODGDJAJEMN.NGKODNBPAJG.Default)
				{
					num ^= DGLKPNPFLJJ.GetHashCode();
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
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 8u:
						JALCFFBOLHM = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						DGLKPNPFLJJ = (MODGDJAJEMN.NGKODNBPAJG)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ILFKPOOPINP(ILFKPOOPINP FAGMGGJEEDO)
				: this()
			{
				JCEEIACFNBA = FAGMGGJEEDO.JCEEIACFNBA;
				KPINFJPHDIM = FAGMGGJEEDO.KPINFJPHDIM;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(ILFKPOOPINP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (JALCFFBOLHM != FAGMGGJEEDO.JALCFFBOLHM)
				{
					return false;
				}
				if (DGLKPNPFLJJ != FAGMGGJEEDO.DGLKPNPFLJJ)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ILFKPOOPINP Clone()
			{
				return new ILFKPOOPINP(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (JALCFFBOLHM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JALCFFBOLHM);
				}
				if (DGLKPNPFLJJ != MODGDJAJEMN.NGKODNBPAJG.Default)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)DGLKPNPFLJJ);
				}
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
				return Equals(FAGMGGJEEDO as ILFKPOOPINP);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(ILFKPOOPINP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.JALCFFBOLHM != 0)
					{
						JALCFFBOLHM = FAGMGGJEEDO.JALCFFBOLHM;
					}
					if (FAGMGGJEEDO.DGLKPNPFLJJ != MODGDJAJEMN.NGKODNBPAJG.Default)
					{
						DGLKPNPFLJJ = FAGMGGJEEDO.DGLKPNPFLJJ;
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (JALCFFBOLHM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(JALCFFBOLHM);
				}
				if (DGLKPNPFLJJ != MODGDJAJEMN.NGKODNBPAJG.Default)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteEnum((int)DGLKPNPFLJJ);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class KEMIIDBNNFC : IMessage<KEMIIDBNNFC>, IMessage, IEquatable<KEMIIDBNNFC>, IDeepCloneable<KEMIIDBNNFC>, IBufferMessage
		{
			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class HJEGDPDGOLI
			{
				public enum BFNAGAEKPLE
				{
					[OriginalName("Default")]
					Default,
					[OriginalName("Aim")]
					Aim,
					[OriginalName("Fire")]
					Fire
				}
			}

			private static readonly MessageParser<KEMIIDBNNFC> MMNJJHHIGGP = new MessageParser<KEMIIDBNNFC>(() => new KEMIIDBNNFC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CJKNAADOOHC = 1;

			private uint MEOKILPIJBK;

			public const int DJKFPGGEHGG = 2;

			private HJEGDPDGOLI.BFNAGAEKPLE KPINFJPHDIM;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<KEMIIDBNNFC> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => MAJJKGOBIAC.AJBGJDMNCDO.NestedTypes.get_Item(8);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint ACIBPBNJPFD
			{
				get
				{
					return MEOKILPIJBK;
				}
				set
				{
					MEOKILPIJBK = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HJEGDPDGOLI.BFNAGAEKPLE DGLKPNPFLJJ
			{
				get
				{
					return KPINFJPHDIM;
				}
				set
				{
					KPINFJPHDIM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KEMIIDBNNFC()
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(KEMIIDBNNFC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
					{
						ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
					}
					if (FAGMGGJEEDO.DGLKPNPFLJJ != HJEGDPDGOLI.BFNAGAEKPLE.Default)
					{
						DGLKPNPFLJJ = FAGMGGJEEDO.DGLKPNPFLJJ;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KEMIIDBNNFC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (ACIBPBNJPFD != FAGMGGJEEDO.ACIBPBNJPFD)
				{
					return false;
				}
				if (DGLKPNPFLJJ != FAGMGGJEEDO.DGLKPNPFLJJ)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KEMIIDBNNFC Clone()
			{
				return new KEMIIDBNNFC(this);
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
						ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						DGLKPNPFLJJ = (HJEGDPDGOLI.BFNAGAEKPLE)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KEMIIDBNNFC(KEMIIDBNNFC FAGMGGJEEDO)
				: this()
			{
				MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
				KPINFJPHDIM = FAGMGGJEEDO.KPINFJPHDIM;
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (ACIBPBNJPFD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
				}
				if (DGLKPNPFLJJ != HJEGDPDGOLI.BFNAGAEKPLE.Default)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)DGLKPNPFLJJ);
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
				if (ACIBPBNJPFD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
				}
				if (DGLKPNPFLJJ != HJEGDPDGOLI.BFNAGAEKPLE.Default)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteEnum((int)DGLKPNPFLJJ);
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
				if (ACIBPBNJPFD != 0)
				{
					num ^= ACIBPBNJPFD.GetHashCode();
				}
				if (DGLKPNPFLJJ != HJEGDPDGOLI.BFNAGAEKPLE.Default)
				{
					num ^= DGLKPNPFLJJ.GetHashCode();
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
				return Equals(FAGMGGJEEDO as KEMIIDBNNFC);
			}
		}
	}

	private static readonly MessageParser<MAJJKGOBIAC> MMNJJHHIGGP = new MessageParser<MAJJKGOBIAC>(() => new MAJJKGOBIAC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DEINPPDCHKA = 1;

	private OIHFCFDHHEC MOEILLAAMFC;

	public const int HDNBIJHEKMD = 61;

	public const int BHPKEFCGCLK = 3;

	public const int OJHNLJMEFIN = 4;

	public const int DCMLPNHMEPL = 7;

	public const int CILHCBJDGCB = 8;

	public const int HNLIEDHJGOP = 9;

	public const int EMAPBCMKEEJ = 10;

	public const int HDFPHLMDPAM = 13;

	public const int BIIJEEAPIJM = 14;

	public const int AGELHGOBGLE = 31;

	public const int CKGHCJNABNH = 32;

	public const int FCGECMCNPHB = 56;

	public const int MMAIDJCNGFE = 60;

	public const int NNHCNLOCIEB = 52;

	public const int PCMGGNGGIDH = 57;

	public const int IHAECLPGFJB = 58;

	public const int MOEGIIDPBLF = 62;

	public const int HDNKEICHJOC = 63;

	public const int DCCCIONAPNH = 64;

	public const int EIGDNMOEKBO = 66;

	public const int FAANMIOKPNG = 67;

	public const int HJKLAAIEOAL = 68;

	public const int GPKKFJAFCKA = 69;

	public const int LMIMHDNBNKL = 70;

	public const int CPOJCOHLOIH = 71;

	public const int JIDGLKBCGLH = 72;

	private object ADCPJPLDBEE;

	private LLEELLGJEDK FMJKOJJGBMA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MAJJKGOBIAC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(33);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIHFCFDHHEC HBCDMCHLCLP
	{
		get
		{
			return MOEILLAAMFC;
		}
		set
		{
			MOEILLAAMFC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCJGKPGCDHA.LEMMICCELMI NEOEFDAGDKA
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.Battlev2)
			{
				return null;
			}
			return (LCJGKPGCDHA.LEMMICCELMI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.Battlev2 : LLEELLGJEDK.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ FEEJPOONKEC
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.Move)
			{
				return null;
			}
			return (GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.Move : LLEELLGJEDK.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ MOAPPNEMJEO
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.Idle)
			{
				return null;
			}
			return (GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.Idle : LLEELLGJEDK.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ EGEKNAAOEBP
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.PrepareBattle)
			{
				return null;
			}
			return (GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.PrepareBattle : LLEELLGJEDK.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ GGCEKENKKOJ
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.CancelPrepareBattle)
			{
				return null;
			}
			return (GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.CancelPrepareBattle : LLEELLGJEDK.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DFGBEKENGEA
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.Ladder)
			{
				return 0u;
			}
			return (uint)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = LLEELLGJEDK.Ladder;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ HPEEODDABGO
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.CancelLadder)
			{
				return null;
			}
			return (GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.CancelLadder : LLEELLGJEDK.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCJGKPGCDHA.LEMMICCELMI DAMCOCEBPJB
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.Interaction)
			{
				return null;
			}
			return (LCJGKPGCDHA.LEMMICCELMI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.Interaction : LLEELLGJEDK.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCJGKPGCDHA.LEMMICCELMI MBKGKJIFEKB
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.CancelInteraction)
			{
				return null;
			}
			return (LCJGKPGCDHA.LEMMICCELMI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.CancelInteraction : LLEELLGJEDK.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCJGKPGCDHA.LEMMICCELMI GKELJHHJBNI
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.SetLeader)
			{
				return null;
			}
			return (LCJGKPGCDHA.LEMMICCELMI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.SetLeader : LLEELLGJEDK.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LCJGKPGCDHA.BEPHPHJFLHG MGELNDAFOJK
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.Equip)
			{
				return null;
			}
			return (LCJGKPGCDHA.BEPHPHJFLHG)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.Equip : LLEELLGJEDK.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCJGKPGCDHA.JMCCBALMCJC GHDABLAMFJN
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.PickInteraction)
			{
				return null;
			}
			return (LCJGKPGCDHA.JMCCBALMCJC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.PickInteraction : LLEELLGJEDK.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCJGKPGCDHA.HOHKKDMDFLJ EJJKBMDMLEO
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.InteractWith)
			{
				return null;
			}
			return (LCJGKPGCDHA.HOHKKDMDFLJ)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.InteractWith : LLEELLGJEDK.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCJGKPGCDHA.JMCCBALMCJC GLCNINCMMAK
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.PickDown)
			{
				return null;
			}
			return (LCJGKPGCDHA.JMCCBALMCJC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.PickDown : LLEELLGJEDK.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LCJGKPGCDHA.LEMMICCELMI GELMJGFMJHE
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.TakeCoverTo)
			{
				return null;
			}
			return (LCJGKPGCDHA.LEMMICCELMI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.TakeCoverTo : LLEELLGJEDK.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LCJGKPGCDHA.LEMMICCELMI INCCDJGEKPP
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.LeaveCover)
			{
				return null;
			}
			return (LCJGKPGCDHA.LEMMICCELMI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.LeaveCover : LLEELLGJEDK.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LCJGKPGCDHA.LEMMICCELMI JLAGCKLLMEN
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.OpenPanel)
			{
				return null;
			}
			return (LCJGKPGCDHA.LEMMICCELMI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.OpenPanel : LLEELLGJEDK.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCJGKPGCDHA.LEMMICCELMI JIEKJGNMANP
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.ClosePanel)
			{
				return null;
			}
			return (LCJGKPGCDHA.LEMMICCELMI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.ClosePanel : LLEELLGJEDK.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LCJGKPGCDHA.NNBGACALBLI CNEEJHCPLBK
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.ClimbLadder)
			{
				return null;
			}
			return (LCJGKPGCDHA.NNBGACALBLI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.ClimbLadder : LLEELLGJEDK.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LGHFAOIEHAJ
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.ChoosePath)
			{
				return 0u;
			}
			return (uint)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = LLEELLGJEDK.ChoosePath;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LCJGKPGCDHA.ILFKPOOPINP LICIJGBPMAD
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.CarOperation)
			{
				return null;
			}
			return (LCJGKPGCDHA.ILFKPOOPINP)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.CarOperation : LLEELLGJEDK.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LCJGKPGCDHA.KEMIIDBNNFC FENIPFJBDFI
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.AimInteraction)
			{
				return null;
			}
			return (LCJGKPGCDHA.KEMIIDBNNFC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.AimInteraction : LLEELLGJEDK.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCJGKPGCDHA.KEMIIDBNNFC BAPOEMCKGDP
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.FireInteraction)
			{
				return null;
			}
			return (LCJGKPGCDHA.KEMIIDBNNFC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.FireInteraction : LLEELLGJEDK.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCJGKPGCDHA.LEMMICCELMI MAJHNGONAFI
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.InteractionActive)
			{
				return null;
			}
			return (LCJGKPGCDHA.LEMMICCELMI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.InteractionActive : LLEELLGJEDK.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCJGKPGCDHA.LEMMICCELMI FBKFMFMEMKB
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.RoomRefresh)
			{
				return null;
			}
			return (LCJGKPGCDHA.LEMMICCELMI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.RoomRefresh : LLEELLGJEDK.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBABFDCANHJ CKIOEKAGNNF
	{
		get
		{
			if (FMJKOJJGBMA != LLEELLGJEDK.EatDish)
			{
				return null;
			}
			return (FBABFDCANHJ)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? LLEELLGJEDK.EatDish : LLEELLGJEDK.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LLEELLGJEDK OCBKOKIHDOB => FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MOEILLAAMFC != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(HBCDMCHLCLP);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.Move)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(FEEJPOONKEC);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.Idle)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOAPPNEMJEO);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.PrepareBattle)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(EGEKNAAOEBP);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.CancelPrepareBattle)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(GGCEKENKKOJ);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.Ladder)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DFGBEKENGEA);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.CancelLadder)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(HPEEODDABGO);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.Interaction)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(DAMCOCEBPJB);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.CancelInteraction)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(MBKGKJIFEKB);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.SetLeader)
		{
			PIDKCNDGKEF.WriteRawTag(250, 1);
			PIDKCNDGKEF.WriteMessage(GKELJHHJBNI);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.Equip)
		{
			PIDKCNDGKEF.WriteRawTag(130, 2);
			PIDKCNDGKEF.WriteMessage(MGELNDAFOJK);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.PickDown)
		{
			PIDKCNDGKEF.WriteRawTag(162, 3);
			PIDKCNDGKEF.WriteMessage(GLCNINCMMAK);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.PickInteraction)
		{
			PIDKCNDGKEF.WriteRawTag(194, 3);
			PIDKCNDGKEF.WriteMessage(GHDABLAMFJN);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.TakeCoverTo)
		{
			PIDKCNDGKEF.WriteRawTag(202, 3);
			PIDKCNDGKEF.WriteMessage(GELMJGFMJHE);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.LeaveCover)
		{
			PIDKCNDGKEF.WriteRawTag(210, 3);
			PIDKCNDGKEF.WriteMessage(INCCDJGEKPP);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.InteractWith)
		{
			PIDKCNDGKEF.WriteRawTag(226, 3);
			PIDKCNDGKEF.WriteMessage(EJJKBMDMLEO);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.Battlev2)
		{
			PIDKCNDGKEF.WriteRawTag(234, 3);
			PIDKCNDGKEF.WriteMessage(NEOEFDAGDKA);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.OpenPanel)
		{
			PIDKCNDGKEF.WriteRawTag(242, 3);
			PIDKCNDGKEF.WriteMessage(JLAGCKLLMEN);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.ClosePanel)
		{
			PIDKCNDGKEF.WriteRawTag(250, 3);
			PIDKCNDGKEF.WriteMessage(JIEKJGNMANP);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.ClimbLadder)
		{
			PIDKCNDGKEF.WriteRawTag(130, 4);
			PIDKCNDGKEF.WriteMessage(CNEEJHCPLBK);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.ChoosePath)
		{
			PIDKCNDGKEF.WriteRawTag(144, 4);
			PIDKCNDGKEF.WriteUInt32(LGHFAOIEHAJ);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.CarOperation)
		{
			PIDKCNDGKEF.WriteRawTag(154, 4);
			PIDKCNDGKEF.WriteMessage(LICIJGBPMAD);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.AimInteraction)
		{
			PIDKCNDGKEF.WriteRawTag(162, 4);
			PIDKCNDGKEF.WriteMessage(FENIPFJBDFI);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.FireInteraction)
		{
			PIDKCNDGKEF.WriteRawTag(170, 4);
			PIDKCNDGKEF.WriteMessage(BAPOEMCKGDP);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.InteractionActive)
		{
			PIDKCNDGKEF.WriteRawTag(178, 4);
			PIDKCNDGKEF.WriteMessage(MAJHNGONAFI);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.RoomRefresh)
		{
			PIDKCNDGKEF.WriteRawTag(186, 4);
			PIDKCNDGKEF.WriteMessage(FBKFMFMEMKB);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.EatDish)
		{
			PIDKCNDGKEF.WriteRawTag(194, 4);
			PIDKCNDGKEF.WriteMessage(CKIOEKAGNNF);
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
		if (MOEILLAAMFC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HBCDMCHLCLP);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.Battlev2)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NEOEFDAGDKA);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.Move)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FEEJPOONKEC);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.Idle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOAPPNEMJEO);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.PrepareBattle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EGEKNAAOEBP);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.CancelPrepareBattle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GGCEKENKKOJ);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.Ladder)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DFGBEKENGEA);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.CancelLadder)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HPEEODDABGO);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.Interaction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DAMCOCEBPJB);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.CancelInteraction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MBKGKJIFEKB);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.SetLeader)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GKELJHHJBNI);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.Equip)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MGELNDAFOJK);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.PickInteraction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GHDABLAMFJN);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.InteractWith)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EJJKBMDMLEO);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.PickDown)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GLCNINCMMAK);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.TakeCoverTo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GELMJGFMJHE);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.LeaveCover)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(INCCDJGEKPP);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.OpenPanel)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JLAGCKLLMEN);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.ClosePanel)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JIEKJGNMANP);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.ClimbLadder)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CNEEJHCPLBK);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.ChoosePath)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LGHFAOIEHAJ);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.CarOperation)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LICIJGBPMAD);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.AimInteraction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FENIPFJBDFI);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.FireInteraction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BAPOEMCKGDP);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.InteractionActive)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MAJHNGONAFI);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.RoomRefresh)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FBKFMFMEMKB);
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.EatDish)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CKIOEKAGNNF);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MAJJKGOBIAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(HBCDMCHLCLP, FAGMGGJEEDO.HBCDMCHLCLP))
		{
			return false;
		}
		if (!object.Equals(NEOEFDAGDKA, FAGMGGJEEDO.NEOEFDAGDKA))
		{
			return false;
		}
		if (!object.Equals(FEEJPOONKEC, FAGMGGJEEDO.FEEJPOONKEC))
		{
			return false;
		}
		if (!object.Equals(MOAPPNEMJEO, FAGMGGJEEDO.MOAPPNEMJEO))
		{
			return false;
		}
		if (!object.Equals(EGEKNAAOEBP, FAGMGGJEEDO.EGEKNAAOEBP))
		{
			return false;
		}
		if (!object.Equals(GGCEKENKKOJ, FAGMGGJEEDO.GGCEKENKKOJ))
		{
			return false;
		}
		if (DFGBEKENGEA != FAGMGGJEEDO.DFGBEKENGEA)
		{
			return false;
		}
		if (!object.Equals(HPEEODDABGO, FAGMGGJEEDO.HPEEODDABGO))
		{
			return false;
		}
		if (!object.Equals(DAMCOCEBPJB, FAGMGGJEEDO.DAMCOCEBPJB))
		{
			return false;
		}
		if (!object.Equals(MBKGKJIFEKB, FAGMGGJEEDO.MBKGKJIFEKB))
		{
			return false;
		}
		if (!object.Equals(GKELJHHJBNI, FAGMGGJEEDO.GKELJHHJBNI))
		{
			return false;
		}
		if (!object.Equals(MGELNDAFOJK, FAGMGGJEEDO.MGELNDAFOJK))
		{
			return false;
		}
		if (!object.Equals(GHDABLAMFJN, FAGMGGJEEDO.GHDABLAMFJN))
		{
			return false;
		}
		if (!object.Equals(EJJKBMDMLEO, FAGMGGJEEDO.EJJKBMDMLEO))
		{
			return false;
		}
		if (!object.Equals(GLCNINCMMAK, FAGMGGJEEDO.GLCNINCMMAK))
		{
			return false;
		}
		if (!object.Equals(GELMJGFMJHE, FAGMGGJEEDO.GELMJGFMJHE))
		{
			return false;
		}
		if (!object.Equals(INCCDJGEKPP, FAGMGGJEEDO.INCCDJGEKPP))
		{
			return false;
		}
		if (!object.Equals(JLAGCKLLMEN, FAGMGGJEEDO.JLAGCKLLMEN))
		{
			return false;
		}
		if (!object.Equals(JIEKJGNMANP, FAGMGGJEEDO.JIEKJGNMANP))
		{
			return false;
		}
		if (!object.Equals(CNEEJHCPLBK, FAGMGGJEEDO.CNEEJHCPLBK))
		{
			return false;
		}
		if (LGHFAOIEHAJ != FAGMGGJEEDO.LGHFAOIEHAJ)
		{
			return false;
		}
		if (!object.Equals(LICIJGBPMAD, FAGMGGJEEDO.LICIJGBPMAD))
		{
			return false;
		}
		if (!object.Equals(FENIPFJBDFI, FAGMGGJEEDO.FENIPFJBDFI))
		{
			return false;
		}
		if (!object.Equals(BAPOEMCKGDP, FAGMGGJEEDO.BAPOEMCKGDP))
		{
			return false;
		}
		if (!object.Equals(MAJHNGONAFI, FAGMGGJEEDO.MAJHNGONAFI))
		{
			return false;
		}
		if (!object.Equals(FBKFMFMEMKB, FAGMGGJEEDO.FBKFMFMEMKB))
		{
			return false;
		}
		if (!object.Equals(CKIOEKAGNNF, FAGMGGJEEDO.CKIOEKAGNNF))
		{
			return false;
		}
		if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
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
	public override int GetHashCode()
	{
		int num = 1;
		if (MOEILLAAMFC != null)
		{
			num ^= HBCDMCHLCLP.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.Battlev2)
		{
			num ^= NEOEFDAGDKA.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.Move)
		{
			num ^= FEEJPOONKEC.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.Idle)
		{
			num ^= MOAPPNEMJEO.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.PrepareBattle)
		{
			num ^= EGEKNAAOEBP.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.CancelPrepareBattle)
		{
			num ^= GGCEKENKKOJ.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.Ladder)
		{
			num ^= DFGBEKENGEA.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.CancelLadder)
		{
			num ^= HPEEODDABGO.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.Interaction)
		{
			num ^= DAMCOCEBPJB.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.CancelInteraction)
		{
			num ^= MBKGKJIFEKB.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.SetLeader)
		{
			num ^= GKELJHHJBNI.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.Equip)
		{
			num ^= MGELNDAFOJK.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.PickInteraction)
		{
			num ^= GHDABLAMFJN.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.InteractWith)
		{
			num ^= EJJKBMDMLEO.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.PickDown)
		{
			num ^= GLCNINCMMAK.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.TakeCoverTo)
		{
			num ^= GELMJGFMJHE.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.LeaveCover)
		{
			num ^= INCCDJGEKPP.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.OpenPanel)
		{
			num ^= JLAGCKLLMEN.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.ClosePanel)
		{
			num ^= JIEKJGNMANP.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.ClimbLadder)
		{
			num ^= CNEEJHCPLBK.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.ChoosePath)
		{
			num ^= LGHFAOIEHAJ.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.CarOperation)
		{
			num ^= LICIJGBPMAD.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.AimInteraction)
		{
			num ^= FENIPFJBDFI.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.FireInteraction)
		{
			num ^= BAPOEMCKGDP.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.InteractionActive)
		{
			num ^= MAJHNGONAFI.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.RoomRefresh)
		{
			num ^= FBKFMFMEMKB.GetHashCode();
		}
		if (FMJKOJJGBMA == LLEELLGJEDK.EatDish)
		{
			num ^= CKIOEKAGNNF.GetHashCode();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MAJJKGOBIAC);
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
				if (MOEILLAAMFC == null)
				{
					HBCDMCHLCLP = new OIHFCFDHHEC();
				}
				NJLELAOLJLP.ReadMessage(HBCDMCHLCLP);
				break;
			case 26u:
			{
				GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ nEENLNEMEPJ2 = new GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ();
				if (FMJKOJJGBMA == LLEELLGJEDK.Move)
				{
					nEENLNEMEPJ2.MergeFrom(FEEJPOONKEC);
				}
				NJLELAOLJLP.ReadMessage(nEENLNEMEPJ2);
				FEEJPOONKEC = nEENLNEMEPJ2;
				break;
			}
			case 34u:
			{
				GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ nEENLNEMEPJ5 = new GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ();
				if (FMJKOJJGBMA == LLEELLGJEDK.Idle)
				{
					nEENLNEMEPJ5.MergeFrom(MOAPPNEMJEO);
				}
				NJLELAOLJLP.ReadMessage(nEENLNEMEPJ5);
				MOAPPNEMJEO = nEENLNEMEPJ5;
				break;
			}
			case 58u:
			{
				GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ nEENLNEMEPJ4 = new GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ();
				if (FMJKOJJGBMA == LLEELLGJEDK.PrepareBattle)
				{
					nEENLNEMEPJ4.MergeFrom(EGEKNAAOEBP);
				}
				NJLELAOLJLP.ReadMessage(nEENLNEMEPJ4);
				EGEKNAAOEBP = nEENLNEMEPJ4;
				break;
			}
			case 66u:
			{
				GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ nEENLNEMEPJ3 = new GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ();
				if (FMJKOJJGBMA == LLEELLGJEDK.CancelPrepareBattle)
				{
					nEENLNEMEPJ3.MergeFrom(GGCEKENKKOJ);
				}
				NJLELAOLJLP.ReadMessage(nEENLNEMEPJ3);
				GGCEKENKKOJ = nEENLNEMEPJ3;
				break;
			}
			case 72u:
				DFGBEKENGEA = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
			{
				GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ nEENLNEMEPJ = new GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ();
				if (FMJKOJJGBMA == LLEELLGJEDK.CancelLadder)
				{
					nEENLNEMEPJ.MergeFrom(HPEEODDABGO);
				}
				NJLELAOLJLP.ReadMessage(nEENLNEMEPJ);
				HPEEODDABGO = nEENLNEMEPJ;
				break;
			}
			case 106u:
			{
				LCJGKPGCDHA.LEMMICCELMI lEMMICCELMI8 = new LCJGKPGCDHA.LEMMICCELMI();
				if (FMJKOJJGBMA == LLEELLGJEDK.Interaction)
				{
					lEMMICCELMI8.MergeFrom(DAMCOCEBPJB);
				}
				NJLELAOLJLP.ReadMessage(lEMMICCELMI8);
				DAMCOCEBPJB = lEMMICCELMI8;
				break;
			}
			case 114u:
			{
				LCJGKPGCDHA.LEMMICCELMI lEMMICCELMI7 = new LCJGKPGCDHA.LEMMICCELMI();
				if (FMJKOJJGBMA == LLEELLGJEDK.CancelInteraction)
				{
					lEMMICCELMI7.MergeFrom(MBKGKJIFEKB);
				}
				NJLELAOLJLP.ReadMessage(lEMMICCELMI7);
				MBKGKJIFEKB = lEMMICCELMI7;
				break;
			}
			case 250u:
			{
				LCJGKPGCDHA.LEMMICCELMI lEMMICCELMI4 = new LCJGKPGCDHA.LEMMICCELMI();
				if (FMJKOJJGBMA == LLEELLGJEDK.SetLeader)
				{
					lEMMICCELMI4.MergeFrom(GKELJHHJBNI);
				}
				NJLELAOLJLP.ReadMessage(lEMMICCELMI4);
				GKELJHHJBNI = lEMMICCELMI4;
				break;
			}
			case 258u:
			{
				LCJGKPGCDHA.BEPHPHJFLHG bEPHPHJFLHG = new LCJGKPGCDHA.BEPHPHJFLHG();
				if (FMJKOJJGBMA == LLEELLGJEDK.Equip)
				{
					bEPHPHJFLHG.MergeFrom(MGELNDAFOJK);
				}
				NJLELAOLJLP.ReadMessage(bEPHPHJFLHG);
				MGELNDAFOJK = bEPHPHJFLHG;
				break;
			}
			case 418u:
			{
				LCJGKPGCDHA.JMCCBALMCJC jMCCBALMCJC2 = new LCJGKPGCDHA.JMCCBALMCJC();
				if (FMJKOJJGBMA == LLEELLGJEDK.PickDown)
				{
					jMCCBALMCJC2.MergeFrom(GLCNINCMMAK);
				}
				NJLELAOLJLP.ReadMessage(jMCCBALMCJC2);
				GLCNINCMMAK = jMCCBALMCJC2;
				break;
			}
			case 450u:
			{
				LCJGKPGCDHA.JMCCBALMCJC jMCCBALMCJC = new LCJGKPGCDHA.JMCCBALMCJC();
				if (FMJKOJJGBMA == LLEELLGJEDK.PickInteraction)
				{
					jMCCBALMCJC.MergeFrom(GHDABLAMFJN);
				}
				NJLELAOLJLP.ReadMessage(jMCCBALMCJC);
				GHDABLAMFJN = jMCCBALMCJC;
				break;
			}
			case 458u:
			{
				LCJGKPGCDHA.LEMMICCELMI lEMMICCELMI6 = new LCJGKPGCDHA.LEMMICCELMI();
				if (FMJKOJJGBMA == LLEELLGJEDK.TakeCoverTo)
				{
					lEMMICCELMI6.MergeFrom(GELMJGFMJHE);
				}
				NJLELAOLJLP.ReadMessage(lEMMICCELMI6);
				GELMJGFMJHE = lEMMICCELMI6;
				break;
			}
			case 466u:
			{
				LCJGKPGCDHA.LEMMICCELMI lEMMICCELMI5 = new LCJGKPGCDHA.LEMMICCELMI();
				if (FMJKOJJGBMA == LLEELLGJEDK.LeaveCover)
				{
					lEMMICCELMI5.MergeFrom(INCCDJGEKPP);
				}
				NJLELAOLJLP.ReadMessage(lEMMICCELMI5);
				INCCDJGEKPP = lEMMICCELMI5;
				break;
			}
			case 482u:
			{
				LCJGKPGCDHA.HOHKKDMDFLJ hOHKKDMDFLJ = new LCJGKPGCDHA.HOHKKDMDFLJ();
				if (FMJKOJJGBMA == LLEELLGJEDK.InteractWith)
				{
					hOHKKDMDFLJ.MergeFrom(EJJKBMDMLEO);
				}
				NJLELAOLJLP.ReadMessage(hOHKKDMDFLJ);
				EJJKBMDMLEO = hOHKKDMDFLJ;
				break;
			}
			case 490u:
			{
				LCJGKPGCDHA.LEMMICCELMI lEMMICCELMI = new LCJGKPGCDHA.LEMMICCELMI();
				if (FMJKOJJGBMA == LLEELLGJEDK.Battlev2)
				{
					lEMMICCELMI.MergeFrom(NEOEFDAGDKA);
				}
				NJLELAOLJLP.ReadMessage(lEMMICCELMI);
				NEOEFDAGDKA = lEMMICCELMI;
				break;
			}
			case 498u:
			{
				LCJGKPGCDHA.LEMMICCELMI lEMMICCELMI10 = new LCJGKPGCDHA.LEMMICCELMI();
				if (FMJKOJJGBMA == LLEELLGJEDK.OpenPanel)
				{
					lEMMICCELMI10.MergeFrom(JLAGCKLLMEN);
				}
				NJLELAOLJLP.ReadMessage(lEMMICCELMI10);
				JLAGCKLLMEN = lEMMICCELMI10;
				break;
			}
			case 506u:
			{
				LCJGKPGCDHA.LEMMICCELMI lEMMICCELMI9 = new LCJGKPGCDHA.LEMMICCELMI();
				if (FMJKOJJGBMA == LLEELLGJEDK.ClosePanel)
				{
					lEMMICCELMI9.MergeFrom(JIEKJGNMANP);
				}
				NJLELAOLJLP.ReadMessage(lEMMICCELMI9);
				JIEKJGNMANP = lEMMICCELMI9;
				break;
			}
			case 514u:
			{
				LCJGKPGCDHA.NNBGACALBLI nNBGACALBLI = new LCJGKPGCDHA.NNBGACALBLI();
				if (FMJKOJJGBMA == LLEELLGJEDK.ClimbLadder)
				{
					nNBGACALBLI.MergeFrom(CNEEJHCPLBK);
				}
				NJLELAOLJLP.ReadMessage(nNBGACALBLI);
				CNEEJHCPLBK = nNBGACALBLI;
				break;
			}
			case 528u:
				LGHFAOIEHAJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 538u:
			{
				LCJGKPGCDHA.ILFKPOOPINP iLFKPOOPINP = new LCJGKPGCDHA.ILFKPOOPINP();
				if (FMJKOJJGBMA == LLEELLGJEDK.CarOperation)
				{
					iLFKPOOPINP.MergeFrom(LICIJGBPMAD);
				}
				NJLELAOLJLP.ReadMessage(iLFKPOOPINP);
				LICIJGBPMAD = iLFKPOOPINP;
				break;
			}
			case 546u:
			{
				LCJGKPGCDHA.KEMIIDBNNFC kEMIIDBNNFC2 = new LCJGKPGCDHA.KEMIIDBNNFC();
				if (FMJKOJJGBMA == LLEELLGJEDK.AimInteraction)
				{
					kEMIIDBNNFC2.MergeFrom(FENIPFJBDFI);
				}
				NJLELAOLJLP.ReadMessage(kEMIIDBNNFC2);
				FENIPFJBDFI = kEMIIDBNNFC2;
				break;
			}
			case 554u:
			{
				LCJGKPGCDHA.KEMIIDBNNFC kEMIIDBNNFC = new LCJGKPGCDHA.KEMIIDBNNFC();
				if (FMJKOJJGBMA == LLEELLGJEDK.FireInteraction)
				{
					kEMIIDBNNFC.MergeFrom(BAPOEMCKGDP);
				}
				NJLELAOLJLP.ReadMessage(kEMIIDBNNFC);
				BAPOEMCKGDP = kEMIIDBNNFC;
				break;
			}
			case 562u:
			{
				LCJGKPGCDHA.LEMMICCELMI lEMMICCELMI3 = new LCJGKPGCDHA.LEMMICCELMI();
				if (FMJKOJJGBMA == LLEELLGJEDK.InteractionActive)
				{
					lEMMICCELMI3.MergeFrom(MAJHNGONAFI);
				}
				NJLELAOLJLP.ReadMessage(lEMMICCELMI3);
				MAJHNGONAFI = lEMMICCELMI3;
				break;
			}
			case 570u:
			{
				LCJGKPGCDHA.LEMMICCELMI lEMMICCELMI2 = new LCJGKPGCDHA.LEMMICCELMI();
				if (FMJKOJJGBMA == LLEELLGJEDK.RoomRefresh)
				{
					lEMMICCELMI2.MergeFrom(FBKFMFMEMKB);
				}
				NJLELAOLJLP.ReadMessage(lEMMICCELMI2);
				FBKFMFMEMKB = lEMMICCELMI2;
				break;
			}
			case 578u:
			{
				FBABFDCANHJ fBABFDCANHJ = new FBABFDCANHJ();
				if (FMJKOJJGBMA == LLEELLGJEDK.EatDish)
				{
					fBABFDCANHJ.MergeFrom(CKIOEKAGNNF);
				}
				NJLELAOLJLP.ReadMessage(fBABFDCANHJ);
				CKIOEKAGNNF = fBABFDCANHJ;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MAJJKGOBIAC()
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
	public void MergeFrom(MAJJKGOBIAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MOEILLAAMFC != null)
		{
			if (MOEILLAAMFC == null)
			{
				HBCDMCHLCLP = new OIHFCFDHHEC();
			}
			HBCDMCHLCLP.MergeFrom(FAGMGGJEEDO.HBCDMCHLCLP);
		}
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case LLEELLGJEDK.Battlev2:
			if (NEOEFDAGDKA == null)
			{
				NEOEFDAGDKA = new LCJGKPGCDHA.LEMMICCELMI();
			}
			NEOEFDAGDKA.MergeFrom(FAGMGGJEEDO.NEOEFDAGDKA);
			break;
		case LLEELLGJEDK.Move:
			if (FEEJPOONKEC == null)
			{
				FEEJPOONKEC = new GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ();
			}
			FEEJPOONKEC.MergeFrom(FAGMGGJEEDO.FEEJPOONKEC);
			break;
		case LLEELLGJEDK.Idle:
			if (MOAPPNEMJEO == null)
			{
				MOAPPNEMJEO = new GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ();
			}
			MOAPPNEMJEO.MergeFrom(FAGMGGJEEDO.MOAPPNEMJEO);
			break;
		case LLEELLGJEDK.PrepareBattle:
			if (EGEKNAAOEBP == null)
			{
				EGEKNAAOEBP = new GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ();
			}
			EGEKNAAOEBP.MergeFrom(FAGMGGJEEDO.EGEKNAAOEBP);
			break;
		case LLEELLGJEDK.CancelPrepareBattle:
			if (GGCEKENKKOJ == null)
			{
				GGCEKENKKOJ = new GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ();
			}
			GGCEKENKKOJ.MergeFrom(FAGMGGJEEDO.GGCEKENKKOJ);
			break;
		case LLEELLGJEDK.Ladder:
			DFGBEKENGEA = FAGMGGJEEDO.DFGBEKENGEA;
			break;
		case LLEELLGJEDK.CancelLadder:
			if (HPEEODDABGO == null)
			{
				HPEEODDABGO = new GBDDENNDLIH.AHMHENJLGLJ.NEENLNEMEPJ();
			}
			HPEEODDABGO.MergeFrom(FAGMGGJEEDO.HPEEODDABGO);
			break;
		case LLEELLGJEDK.Interaction:
			if (DAMCOCEBPJB == null)
			{
				DAMCOCEBPJB = new LCJGKPGCDHA.LEMMICCELMI();
			}
			DAMCOCEBPJB.MergeFrom(FAGMGGJEEDO.DAMCOCEBPJB);
			break;
		case LLEELLGJEDK.CancelInteraction:
			if (MBKGKJIFEKB == null)
			{
				MBKGKJIFEKB = new LCJGKPGCDHA.LEMMICCELMI();
			}
			MBKGKJIFEKB.MergeFrom(FAGMGGJEEDO.MBKGKJIFEKB);
			break;
		case LLEELLGJEDK.SetLeader:
			if (GKELJHHJBNI == null)
			{
				GKELJHHJBNI = new LCJGKPGCDHA.LEMMICCELMI();
			}
			GKELJHHJBNI.MergeFrom(FAGMGGJEEDO.GKELJHHJBNI);
			break;
		case LLEELLGJEDK.Equip:
			if (MGELNDAFOJK == null)
			{
				MGELNDAFOJK = new LCJGKPGCDHA.BEPHPHJFLHG();
			}
			MGELNDAFOJK.MergeFrom(FAGMGGJEEDO.MGELNDAFOJK);
			break;
		case LLEELLGJEDK.PickInteraction:
			if (GHDABLAMFJN == null)
			{
				GHDABLAMFJN = new LCJGKPGCDHA.JMCCBALMCJC();
			}
			GHDABLAMFJN.MergeFrom(FAGMGGJEEDO.GHDABLAMFJN);
			break;
		case LLEELLGJEDK.InteractWith:
			if (EJJKBMDMLEO == null)
			{
				EJJKBMDMLEO = new LCJGKPGCDHA.HOHKKDMDFLJ();
			}
			EJJKBMDMLEO.MergeFrom(FAGMGGJEEDO.EJJKBMDMLEO);
			break;
		case LLEELLGJEDK.PickDown:
			if (GLCNINCMMAK == null)
			{
				GLCNINCMMAK = new LCJGKPGCDHA.JMCCBALMCJC();
			}
			GLCNINCMMAK.MergeFrom(FAGMGGJEEDO.GLCNINCMMAK);
			break;
		case LLEELLGJEDK.TakeCoverTo:
			if (GELMJGFMJHE == null)
			{
				GELMJGFMJHE = new LCJGKPGCDHA.LEMMICCELMI();
			}
			GELMJGFMJHE.MergeFrom(FAGMGGJEEDO.GELMJGFMJHE);
			break;
		case LLEELLGJEDK.LeaveCover:
			if (INCCDJGEKPP == null)
			{
				INCCDJGEKPP = new LCJGKPGCDHA.LEMMICCELMI();
			}
			INCCDJGEKPP.MergeFrom(FAGMGGJEEDO.INCCDJGEKPP);
			break;
		case LLEELLGJEDK.OpenPanel:
			if (JLAGCKLLMEN == null)
			{
				JLAGCKLLMEN = new LCJGKPGCDHA.LEMMICCELMI();
			}
			JLAGCKLLMEN.MergeFrom(FAGMGGJEEDO.JLAGCKLLMEN);
			break;
		case LLEELLGJEDK.ClosePanel:
			if (JIEKJGNMANP == null)
			{
				JIEKJGNMANP = new LCJGKPGCDHA.LEMMICCELMI();
			}
			JIEKJGNMANP.MergeFrom(FAGMGGJEEDO.JIEKJGNMANP);
			break;
		case LLEELLGJEDK.ClimbLadder:
			if (CNEEJHCPLBK == null)
			{
				CNEEJHCPLBK = new LCJGKPGCDHA.NNBGACALBLI();
			}
			CNEEJHCPLBK.MergeFrom(FAGMGGJEEDO.CNEEJHCPLBK);
			break;
		case LLEELLGJEDK.ChoosePath:
			LGHFAOIEHAJ = FAGMGGJEEDO.LGHFAOIEHAJ;
			break;
		case LLEELLGJEDK.CarOperation:
			if (LICIJGBPMAD == null)
			{
				LICIJGBPMAD = new LCJGKPGCDHA.ILFKPOOPINP();
			}
			LICIJGBPMAD.MergeFrom(FAGMGGJEEDO.LICIJGBPMAD);
			break;
		case LLEELLGJEDK.AimInteraction:
			if (FENIPFJBDFI == null)
			{
				FENIPFJBDFI = new LCJGKPGCDHA.KEMIIDBNNFC();
			}
			FENIPFJBDFI.MergeFrom(FAGMGGJEEDO.FENIPFJBDFI);
			break;
		case LLEELLGJEDK.FireInteraction:
			if (BAPOEMCKGDP == null)
			{
				BAPOEMCKGDP = new LCJGKPGCDHA.KEMIIDBNNFC();
			}
			BAPOEMCKGDP.MergeFrom(FAGMGGJEEDO.BAPOEMCKGDP);
			break;
		case LLEELLGJEDK.InteractionActive:
			if (MAJHNGONAFI == null)
			{
				MAJHNGONAFI = new LCJGKPGCDHA.LEMMICCELMI();
			}
			MAJHNGONAFI.MergeFrom(FAGMGGJEEDO.MAJHNGONAFI);
			break;
		case LLEELLGJEDK.RoomRefresh:
			if (FBKFMFMEMKB == null)
			{
				FBKFMFMEMKB = new LCJGKPGCDHA.LEMMICCELMI();
			}
			FBKFMFMEMKB.MergeFrom(FAGMGGJEEDO.FBKFMFMEMKB);
			break;
		case LLEELLGJEDK.EatDish:
			if (CKIOEKAGNNF == null)
			{
				CKIOEKAGNNF = new FBABFDCANHJ();
			}
			CKIOEKAGNNF.MergeFrom(FAGMGGJEEDO.CKIOEKAGNNF);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = LLEELLGJEDK.None;
		ADCPJPLDBEE = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MAJJKGOBIAC(MAJJKGOBIAC FAGMGGJEEDO)
		: this()
	{
		MOEILLAAMFC = ((FAGMGGJEEDO.MOEILLAAMFC != null) ? FAGMGGJEEDO.MOEILLAAMFC.Clone() : null);
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case LLEELLGJEDK.Battlev2:
			NEOEFDAGDKA = FAGMGGJEEDO.NEOEFDAGDKA.Clone();
			break;
		case LLEELLGJEDK.Move:
			FEEJPOONKEC = FAGMGGJEEDO.FEEJPOONKEC.Clone();
			break;
		case LLEELLGJEDK.Idle:
			MOAPPNEMJEO = FAGMGGJEEDO.MOAPPNEMJEO.Clone();
			break;
		case LLEELLGJEDK.PrepareBattle:
			EGEKNAAOEBP = FAGMGGJEEDO.EGEKNAAOEBP.Clone();
			break;
		case LLEELLGJEDK.CancelPrepareBattle:
			GGCEKENKKOJ = FAGMGGJEEDO.GGCEKENKKOJ.Clone();
			break;
		case LLEELLGJEDK.Ladder:
			DFGBEKENGEA = FAGMGGJEEDO.DFGBEKENGEA;
			break;
		case LLEELLGJEDK.CancelLadder:
			HPEEODDABGO = FAGMGGJEEDO.HPEEODDABGO.Clone();
			break;
		case LLEELLGJEDK.Interaction:
			DAMCOCEBPJB = FAGMGGJEEDO.DAMCOCEBPJB.Clone();
			break;
		case LLEELLGJEDK.CancelInteraction:
			MBKGKJIFEKB = FAGMGGJEEDO.MBKGKJIFEKB.Clone();
			break;
		case LLEELLGJEDK.SetLeader:
			GKELJHHJBNI = FAGMGGJEEDO.GKELJHHJBNI.Clone();
			break;
		case LLEELLGJEDK.Equip:
			MGELNDAFOJK = FAGMGGJEEDO.MGELNDAFOJK.Clone();
			break;
		case LLEELLGJEDK.PickInteraction:
			GHDABLAMFJN = FAGMGGJEEDO.GHDABLAMFJN.Clone();
			break;
		case LLEELLGJEDK.InteractWith:
			EJJKBMDMLEO = FAGMGGJEEDO.EJJKBMDMLEO.Clone();
			break;
		case LLEELLGJEDK.PickDown:
			GLCNINCMMAK = FAGMGGJEEDO.GLCNINCMMAK.Clone();
			break;
		case LLEELLGJEDK.TakeCoverTo:
			GELMJGFMJHE = FAGMGGJEEDO.GELMJGFMJHE.Clone();
			break;
		case LLEELLGJEDK.LeaveCover:
			INCCDJGEKPP = FAGMGGJEEDO.INCCDJGEKPP.Clone();
			break;
		case LLEELLGJEDK.OpenPanel:
			JLAGCKLLMEN = FAGMGGJEEDO.JLAGCKLLMEN.Clone();
			break;
		case LLEELLGJEDK.ClosePanel:
			JIEKJGNMANP = FAGMGGJEEDO.JIEKJGNMANP.Clone();
			break;
		case LLEELLGJEDK.ClimbLadder:
			CNEEJHCPLBK = FAGMGGJEEDO.CNEEJHCPLBK.Clone();
			break;
		case LLEELLGJEDK.ChoosePath:
			LGHFAOIEHAJ = FAGMGGJEEDO.LGHFAOIEHAJ;
			break;
		case LLEELLGJEDK.CarOperation:
			LICIJGBPMAD = FAGMGGJEEDO.LICIJGBPMAD.Clone();
			break;
		case LLEELLGJEDK.AimInteraction:
			FENIPFJBDFI = FAGMGGJEEDO.FENIPFJBDFI.Clone();
			break;
		case LLEELLGJEDK.FireInteraction:
			BAPOEMCKGDP = FAGMGGJEEDO.BAPOEMCKGDP.Clone();
			break;
		case LLEELLGJEDK.InteractionActive:
			MAJHNGONAFI = FAGMGGJEEDO.MAJHNGONAFI.Clone();
			break;
		case LLEELLGJEDK.RoomRefresh:
			FBKFMFMEMKB = FAGMGGJEEDO.FBKFMFMEMKB.Clone();
			break;
		case LLEELLGJEDK.EatDish:
			CKIOEKAGNNF = FAGMGGJEEDO.CKIOEKAGNNF.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MAJJKGOBIAC Clone()
	{
		return new MAJJKGOBIAC(this);
	}
}
