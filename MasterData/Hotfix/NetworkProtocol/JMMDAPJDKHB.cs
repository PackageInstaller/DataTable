using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JMMDAPJDKHB : IMessage<JMMDAPJDKHB>, IMessage, IEquatable<JMMDAPJDKHB>, IDeepCloneable<JMMDAPJDKHB>, IBufferMessage
{
	public enum PFLGGCMENCC
	{
		None,
		UpActionPoint,
		UpGunGroup,
		UpEnemyGroup,
		UpMapNode,
		EnemyCombat,
		CombatResult,
		UpTurn,
		PendingSettle,
		PendingSelectEvent,
		UpCollect,
		CollectSettle,
		EnemyNextPosition,
		SpawnReinforce,
		UpSuppression,
		TakeBackInfo,
		TakeBackPreview,
		TakeBackList,
		UpInvestigationPoint
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class JFIHFKOCMFJ
	{
		public enum LIJBIIBDFIH
		{
			[OriginalName("Normal")]
			Normal,
			[OriginalName("ArgsError")]
			ArgsError,
			[OriginalName("TableError")]
			TableError,
			[OriginalName("ServerError")]
			ServerError,
			[OriginalName("MaxTurns")]
			MaxTurns,
			[OriginalName("MaxCharacters")]
			MaxCharacters,
			[OriginalName("MaxGunGroup")]
			MaxGunGroup,
			[OriginalName("NodeNotExist")]
			NodeNotExist,
			[OriginalName("NodeTypeNotMatch")]
			NodeTypeNotMatch,
			[OriginalName("NodeNotOccupied")]
			NodeNotOccupied,
			[OriginalName("NodeInterimUsed")]
			NodeInterimUsed,
			[OriginalName("CharacterUsed")]
			CharacterUsed,
			[OriginalName("ActionPointsNotEnough")]
			ActionPointsNotEnough,
			[OriginalName("NodeOccupiedByEnemy")]
			NodeOccupiedByEnemy,
			[OriginalName("GunGroupNotExist")]
			GunGroupNotExist,
			[OriginalName("EnemyNotExist")]
			EnemyNotExist,
			[OriginalName("GunGroupNotActive")]
			GunGroupNotActive,
			[OriginalName("EnemyNotActive")]
			EnemyNotActive,
			[OriginalName("EnemyTypeNotMatch")]
			EnemyTypeNotMatch,
			[OriginalName("CurrentNodeNotMatch")]
			CurrentNodeNotMatch,
			[OriginalName("PendingCombat")]
			PendingCombat,
			[OriginalName("NotPlayerTurn")]
			NotPlayerTurn,
			[OriginalName("IsFinished")]
			IsFinished,
			[OriginalName("IsFullyCollected")]
			IsFullyCollected,
			[OriginalName("PendingEvent")]
			PendingEvent,
			[OriginalName("GunGroupSupplied")]
			GunGroupSupplied,
			[OriginalName("CannotSupplyHere")]
			CannotSupplyHere,
			[OriginalName("SupplyPointExhausted")]
			SupplyPointExhausted,
			[OriginalName("SupplyAlreadyFull")]
			SupplyAlreadyFull,
			[OriginalName("TakeBackTimesExhausted")]
			TakeBackTimesExhausted,
			[OriginalName("TakeBackTurnExceeded")]
			TakeBackTurnExceeded,
			[OriginalName("TakeBackSnapshotNotFound")]
			TakeBackSnapshotNotFound,
			[OriginalName("TakeBackCostNotEnough")]
			TakeBackCostNotEnough
		}

		public enum KNDECHMMAJK
		{
			[OriginalName("UpType_None")]
			None,
			[OriginalName("UpType_Spawn")]
			Spawn,
			[OriginalName("UpType_Move")]
			Move,
			[OriginalName("UpType_Combat")]
			Combat,
			[OriginalName("UpType_ActionEnded")]
			ActionEnded,
			[OriginalName("UpType_ActionResume")]
			ActionResume,
			[OriginalName("UpType_Teleport")]
			Teleport,
			[OriginalName("UpType_Teleport_Range")]
			TeleportRange
		}

		public sealed class AKCHFEHNNDP : IMessage<AKCHFEHNNDP>, IMessage, IEquatable<AKCHFEHNNDP>, IDeepCloneable<AKCHFEHNNDP>, IBufferMessage
		{
			private static readonly MessageParser<AKCHFEHNNDP> MMNJJHHIGGP = new MessageParser<AKCHFEHNNDP>(() => new AKCHFEHNNDP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LIDFFBBIJFP = 1;

			private uint KDJEBEIEPLD;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<AKCHFEHNNDP> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JMMDAPJDKHB.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint CKKAJNLJBJC
			{
				get
				{
					return KDJEBEIEPLD;
				}
				set
				{
					KDJEBEIEPLD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as AKCHFEHNNDP);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (CKKAJNLJBJC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CKKAJNLJBJC);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AKCHFEHNNDP()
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
			public bool Equals(AKCHFEHNNDP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (CKKAJNLJBJC != FAGMGGJEEDO.CKKAJNLJBJC)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(AKCHFEHNNDP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.CKKAJNLJBJC != 0)
					{
						CKKAJNLJBJC = FAGMGGJEEDO.CKKAJNLJBJC;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AKCHFEHNNDP(AKCHFEHNNDP FAGMGGJEEDO)
				: this()
			{
				KDJEBEIEPLD = FAGMGGJEEDO.KDJEBEIEPLD;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (CKKAJNLJBJC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(CKKAJNLJBJC);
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
				if (CKKAJNLJBJC != 0)
				{
					num ^= CKKAJNLJBJC.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AKCHFEHNNDP Clone()
			{
				return new AKCHFEHNNDP(this);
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
						CKKAJNLJBJC = NJLELAOLJLP.ReadUInt32();
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		public sealed class GLCCCFHPAOB : IMessage<GLCCCFHPAOB>, IMessage, IEquatable<GLCCCFHPAOB>, IDeepCloneable<GLCCCFHPAOB>, IBufferMessage
		{
			private static readonly MessageParser<GLCCCFHPAOB> MMNJJHHIGGP = new MessageParser<GLCCCFHPAOB>(() => new GLCCCFHPAOB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int NLOAMHAADEB = 1;

			private static readonly FieldCodec<EDHAHGGNAJJ> LGOABBDFOCJ = FieldCodec.ForMessage(10u, EDHAHGGNAJJ.IDHIIDONIOL);

			private readonly RepeatedField<EDHAHGGNAJJ> LEIGPGGAINH = new RepeatedField<EDHAHGGNAJJ>();

			public const int LOBJBGNCHPA = 2;

			private static readonly FieldCodec<uint> EJJEIBJGCHF = FieldCodec.ForUInt32(18u);

			private readonly RepeatedField<uint> OCNLAJNNFIF = new RepeatedField<uint>();

			public const int INLCGCIBJKC = 3;

			private KNDECHMMAJK ALKPFPNMKMB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<GLCCCFHPAOB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JMMDAPJDKHB.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<EDHAHGGNAJJ> JAEKIHJKPNM => LEIGPGGAINH;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> PCDMDCIAPAO => OCNLAJNNFIF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KNDECHMMAJK FIJBLEAOANN
			{
				get
				{
					return ALKPFPNMKMB;
				}
				set
				{
					ALKPFPNMKMB = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as GLCCCFHPAOB);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GLCCCFHPAOB(GLCCCFHPAOB FAGMGGJEEDO)
				: this()
			{
				LEIGPGGAINH = FAGMGGJEEDO.LEIGPGGAINH.Clone();
				OCNLAJNNFIF = FAGMGGJEEDO.OCNLAJNNFIF.Clone();
				ALKPFPNMKMB = FAGMGGJEEDO.ALKPFPNMKMB;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= LEIGPGGAINH.GetHashCode();
				num ^= OCNLAJNNFIF.GetHashCode();
				if (FIJBLEAOANN != KNDECHMMAJK.None)
				{
					num ^= FIJBLEAOANN.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(GLCCCFHPAOB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					LEIGPGGAINH.Add(FAGMGGJEEDO.LEIGPGGAINH);
					OCNLAJNNFIF.Add(FAGMGGJEEDO.OCNLAJNNFIF);
					if (FAGMGGJEEDO.FIJBLEAOANN != KNDECHMMAJK.None)
					{
						FIJBLEAOANN = FAGMGGJEEDO.FIJBLEAOANN;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				LEIGPGGAINH.WriteTo(ref PIDKCNDGKEF, LGOABBDFOCJ);
				OCNLAJNNFIF.WriteTo(ref PIDKCNDGKEF, EJJEIBJGCHF);
				if (FIJBLEAOANN != KNDECHMMAJK.None)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteEnum((int)FIJBLEAOANN);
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
				num += LEIGPGGAINH.CalculateSize(LGOABBDFOCJ);
				num += OCNLAJNNFIF.CalculateSize(EJJEIBJGCHF);
				if (FIJBLEAOANN != KNDECHMMAJK.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)FIJBLEAOANN);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(GLCCCFHPAOB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!LEIGPGGAINH.Equals(FAGMGGJEEDO.LEIGPGGAINH))
				{
					return false;
				}
				if (!OCNLAJNNFIF.Equals(FAGMGGJEEDO.OCNLAJNNFIF))
				{
					return false;
				}
				if (FIJBLEAOANN != FAGMGGJEEDO.FIJBLEAOANN)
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
					case 10u:
						LEIGPGGAINH.AddEntriesFrom(ref NJLELAOLJLP, LGOABBDFOCJ);
						break;
					case 16u:
					case 18u:
						OCNLAJNNFIF.AddEntriesFrom(ref NJLELAOLJLP, EJJEIBJGCHF);
						break;
					case 24u:
						FIJBLEAOANN = (KNDECHMMAJK)NJLELAOLJLP.ReadEnum();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GLCCCFHPAOB Clone()
			{
				return new GLCCCFHPAOB(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GLCCCFHPAOB()
			{
			}
		}

		public sealed class BPNALJJHPND : IMessage<BPNALJJHPND>, IMessage, IEquatable<BPNALJJHPND>, IDeepCloneable<BPNALJJHPND>, IBufferMessage
		{
			private static readonly MessageParser<BPNALJJHPND> MMNJJHHIGGP = new MessageParser<BPNALJJHPND>(() => new BPNALJJHPND());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JCIOAEIIEFD = 1;

			private EGGDPBHKNPM DNCKCCAMNGG;

			public const int CCCHMIIFAJO = 2;

			private static readonly FieldCodec<uint> HLEGHFCDDMC = FieldCodec.ForUInt32(18u);

			private readonly RepeatedField<uint> BOOGNCAGOPB = new RepeatedField<uint>();

			public const int INLCGCIBJKC = 3;

			private KNDECHMMAJK ALKPFPNMKMB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BPNALJJHPND> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JMMDAPJDKHB.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EGGDPBHKNPM MDCLOOEMMDH
			{
				get
				{
					return DNCKCCAMNGG;
				}
				set
				{
					DNCKCCAMNGG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> FEMPIBKLDFC => BOOGNCAGOPB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KNDECHMMAJK FIJBLEAOANN
			{
				get
				{
					return ALKPFPNMKMB;
				}
				set
				{
					ALKPFPNMKMB = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BPNALJJHPND(BPNALJJHPND FAGMGGJEEDO)
				: this()
			{
				DNCKCCAMNGG = ((FAGMGGJEEDO.DNCKCCAMNGG != null) ? FAGMGGJEEDO.DNCKCCAMNGG.Clone() : null);
				BOOGNCAGOPB = FAGMGGJEEDO.BOOGNCAGOPB.Clone();
				ALKPFPNMKMB = FAGMGGJEEDO.ALKPFPNMKMB;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(BPNALJJHPND FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(MDCLOOEMMDH, FAGMGGJEEDO.MDCLOOEMMDH))
				{
					return false;
				}
				if (!BOOGNCAGOPB.Equals(FAGMGGJEEDO.BOOGNCAGOPB))
				{
					return false;
				}
				if (FIJBLEAOANN != FAGMGGJEEDO.FIJBLEAOANN)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (DNCKCCAMNGG != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(MDCLOOEMMDH);
				}
				num += BOOGNCAGOPB.CalculateSize(HLEGHFCDDMC);
				if (FIJBLEAOANN != KNDECHMMAJK.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)FIJBLEAOANN);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BPNALJJHPND()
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
					case 10u:
						if (DNCKCCAMNGG == null)
						{
							MDCLOOEMMDH = new EGGDPBHKNPM();
						}
						NJLELAOLJLP.ReadMessage(MDCLOOEMMDH);
						break;
					case 16u:
					case 18u:
						BOOGNCAGOPB.AddEntriesFrom(ref NJLELAOLJLP, HLEGHFCDDMC);
						break;
					case 24u:
						FIJBLEAOANN = (KNDECHMMAJK)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BPNALJJHPND FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.DNCKCCAMNGG != null)
				{
					if (DNCKCCAMNGG == null)
					{
						MDCLOOEMMDH = new EGGDPBHKNPM();
					}
					MDCLOOEMMDH.MergeFrom(FAGMGGJEEDO.MDCLOOEMMDH);
				}
				BOOGNCAGOPB.Add(FAGMGGJEEDO.BOOGNCAGOPB);
				if (FAGMGGJEEDO.FIJBLEAOANN != KNDECHMMAJK.None)
				{
					FIJBLEAOANN = FAGMGGJEEDO.FIJBLEAOANN;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BPNALJJHPND);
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
			public override int GetHashCode()
			{
				int num = 1;
				if (DNCKCCAMNGG != null)
				{
					num ^= MDCLOOEMMDH.GetHashCode();
				}
				num ^= BOOGNCAGOPB.GetHashCode();
				if (FIJBLEAOANN != KNDECHMMAJK.None)
				{
					num ^= FIJBLEAOANN.GetHashCode();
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
				if (DNCKCCAMNGG != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(MDCLOOEMMDH);
				}
				BOOGNCAGOPB.WriteTo(ref PIDKCNDGKEF, HLEGHFCDDMC);
				if (FIJBLEAOANN != KNDECHMMAJK.None)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteEnum((int)FIJBLEAOANN);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BPNALJJHPND Clone()
			{
				return new BPNALJJHPND(this);
			}
		}

		public sealed class HBKNDAFIFDI : IMessage<HBKNDAFIFDI>, IMessage, IEquatable<HBKNDAFIFDI>, IDeepCloneable<HBKNDAFIFDI>, IBufferMessage
		{
			private static readonly MessageParser<HBKNDAFIFDI> MMNJJHHIGGP = new MessageParser<HBKNDAFIFDI>(() => new HBKNDAFIFDI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LFICDCOHGLF = 1;

			private static readonly FieldCodec<MCKACCDGFAN.NKPJEFABGOO.GIELDAMBHKC> HDALNKPLPJK = FieldCodec.ForMessage(10u, MCKACCDGFAN.NKPJEFABGOO.GIELDAMBHKC.IDHIIDONIOL);

			private readonly RepeatedField<MCKACCDGFAN.NKPJEFABGOO.GIELDAMBHKC> KECKOODOAJP = new RepeatedField<MCKACCDGFAN.NKPJEFABGOO.GIELDAMBHKC>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<HBKNDAFIFDI> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JMMDAPJDKHB.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<MCKACCDGFAN.NKPJEFABGOO.GIELDAMBHKC> CONMKNPOAPA => KECKOODOAJP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= KECKOODOAJP.GetHashCode();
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HBKNDAFIFDI Clone()
			{
				return new HBKNDAFIFDI(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HBKNDAFIFDI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!KECKOODOAJP.Equals(FAGMGGJEEDO.KECKOODOAJP))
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
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						KECKOODOAJP.AddEntriesFrom(ref NJLELAOLJLP, HDALNKPLPJK);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(HBKNDAFIFDI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					KECKOODOAJP.Add(FAGMGGJEEDO.KECKOODOAJP);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HBKNDAFIFDI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				KECKOODOAJP.WriteTo(ref PIDKCNDGKEF, HDALNKPLPJK);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HBKNDAFIFDI(HBKNDAFIFDI FAGMGGJEEDO)
				: this()
			{
				KECKOODOAJP = FAGMGGJEEDO.KECKOODOAJP.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += KECKOODOAJP.CalculateSize(HDALNKPLPJK);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HBKNDAFIFDI()
			{
			}
		}

		public sealed class IDEMIINNBJD : IMessage<IDEMIINNBJD>, IMessage, IEquatable<IDEMIINNBJD>, IDeepCloneable<IDEMIINNBJD>, IBufferMessage
		{
			private static readonly MessageParser<IDEMIINNBJD> MMNJJHHIGGP = new MessageParser<IDEMIINNBJD>(() => new IDEMIINNBJD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OBKLCNDHEBC = 1;

			private uint AFDAKIJFIGB;

			public const int BLPBFDOMCMP = 2;

			private uint OEAFLAPGOGN;

			public const int GNHFNDCNBBB = 3;

			private static readonly FieldCodec<uint> FACJDLLIEEP = FieldCodec.ForUInt32(26u);

			private readonly RepeatedField<uint> ANMKBECJPPF = new RepeatedField<uint>();

			public const int PMBMNEEGIEI = 4;

			private bool NNCHKGIECHH;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<IDEMIINNBJD> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JMMDAPJDKHB.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint JMMBCAFFMFE
			{
				get
				{
					return AFDAKIJFIGB;
				}
				set
				{
					AFDAKIJFIGB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint NLCNMFGLMJJ
			{
				get
				{
					return OEAFLAPGOGN;
				}
				set
				{
					OEAFLAPGOGN = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> MOJOFJLLNHE => ANMKBECJPPF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool GEBMFPHEPAG
			{
				get
				{
					return NNCHKGIECHH;
				}
				set
				{
					NNCHKGIECHH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (JMMBCAFFMFE != 0)
				{
					num ^= JMMBCAFFMFE.GetHashCode();
				}
				if (NLCNMFGLMJJ != 0)
				{
					num ^= NLCNMFGLMJJ.GetHashCode();
				}
				num ^= ANMKBECJPPF.GetHashCode();
				if (GEBMFPHEPAG)
				{
					num ^= GEBMFPHEPAG.GetHashCode();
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (JMMBCAFFMFE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(JMMBCAFFMFE);
				}
				if (NLCNMFGLMJJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(NLCNMFGLMJJ);
				}
				ANMKBECJPPF.WriteTo(ref PIDKCNDGKEF, FACJDLLIEEP);
				if (GEBMFPHEPAG)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteBool(GEBMFPHEPAG);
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
			public void MergeFrom(IDEMIINNBJD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.JMMBCAFFMFE != 0)
					{
						JMMBCAFFMFE = FAGMGGJEEDO.JMMBCAFFMFE;
					}
					if (FAGMGGJEEDO.NLCNMFGLMJJ != 0)
					{
						NLCNMFGLMJJ = FAGMGGJEEDO.NLCNMFGLMJJ;
					}
					ANMKBECJPPF.Add(FAGMGGJEEDO.ANMKBECJPPF);
					if (FAGMGGJEEDO.GEBMFPHEPAG)
					{
						GEBMFPHEPAG = FAGMGGJEEDO.GEBMFPHEPAG;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IDEMIINNBJD(IDEMIINNBJD FAGMGGJEEDO)
				: this()
			{
				AFDAKIJFIGB = FAGMGGJEEDO.AFDAKIJFIGB;
				OEAFLAPGOGN = FAGMGGJEEDO.OEAFLAPGOGN;
				ANMKBECJPPF = FAGMGGJEEDO.ANMKBECJPPF.Clone();
				NNCHKGIECHH = FAGMGGJEEDO.NNCHKGIECHH;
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
						JMMBCAFFMFE = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						NLCNMFGLMJJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
					case 26u:
						ANMKBECJPPF.AddEntriesFrom(ref NJLELAOLJLP, FACJDLLIEEP);
						break;
					case 32u:
						GEBMFPHEPAG = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IDEMIINNBJD Clone()
			{
				return new IDEMIINNBJD(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IDEMIINNBJD);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IDEMIINNBJD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (JMMBCAFFMFE != FAGMGGJEEDO.JMMBCAFFMFE)
				{
					return false;
				}
				if (NLCNMFGLMJJ != FAGMGGJEEDO.NLCNMFGLMJJ)
				{
					return false;
				}
				if (!ANMKBECJPPF.Equals(FAGMGGJEEDO.ANMKBECJPPF))
				{
					return false;
				}
				if (GEBMFPHEPAG != FAGMGGJEEDO.GEBMFPHEPAG)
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
			public IDEMIINNBJD()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (JMMBCAFFMFE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JMMBCAFFMFE);
				}
				if (NLCNMFGLMJJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NLCNMFGLMJJ);
				}
				num += ANMKBECJPPF.CalculateSize(FACJDLLIEEP);
				if (GEBMFPHEPAG)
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

		public sealed class OAOOMEEGBGG : IMessage<OAOOMEEGBGG>, IMessage, IEquatable<OAOOMEEGBGG>, IDeepCloneable<OAOOMEEGBGG>, IBufferMessage
		{
			private static readonly MessageParser<OAOOMEEGBGG> MMNJJHHIGGP = new MessageParser<OAOOMEEGBGG>(() => new OAOOMEEGBGG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CHELAMFJEHL = 1;

			private bool PJOIELBKELG;

			public const int BEBIGFMOKOK = 2;

			private uint CKKCABFLOED;

			public const int OICJPKIDBFM = 3;

			private uint CLMLKMICHDI;

			public const int CICNMHHPGGK = 4;

			private EIJDILBKAGF NLHNNJCHOMH;

			public const int OKMLHDAHKMB = 5;

			private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

			private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

			public const int OBKLCNDHEBC = 6;

			private uint AFDAKIJFIGB;

			public const int BLPBFDOMCMP = 7;

			private uint OEAFLAPGOGN;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<OAOOMEEGBGG> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JMMDAPJDKHB.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool PJNEKEEHNKE
			{
				get
				{
					return PJOIELBKELG;
				}
				set
				{
					PJOIELBKELG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint PAPOFKLLPFO
			{
				get
				{
					return CKKCABFLOED;
				}
				set
				{
					CKKCABFLOED = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BHIIBCPEPKG
			{
				get
				{
					return CLMLKMICHDI;
				}
				set
				{
					CLMLKMICHDI = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EIJDILBKAGF GCFHIBAFOEN
			{
				get
				{
					return NLHNNJCHOMH;
				}
				set
				{
					NLHNNJCHOMH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint JMMBCAFFMFE
			{
				get
				{
					return AFDAKIJFIGB;
				}
				set
				{
					AFDAKIJFIGB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint NLCNMFGLMJJ
			{
				get
				{
					return OEAFLAPGOGN;
				}
				set
				{
					OEAFLAPGOGN = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OAOOMEEGBGG(OAOOMEEGBGG FAGMGGJEEDO)
				: this()
			{
				PJOIELBKELG = FAGMGGJEEDO.PJOIELBKELG;
				CKKCABFLOED = FAGMGGJEEDO.CKKCABFLOED;
				CLMLKMICHDI = FAGMGGJEEDO.CLMLKMICHDI;
				NLHNNJCHOMH = FAGMGGJEEDO.NLHNNJCHOMH;
				NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
				AFDAKIJFIGB = FAGMGGJEEDO.AFDAKIJFIGB;
				OEAFLAPGOGN = FAGMGGJEEDO.OEAFLAPGOGN;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(OAOOMEEGBGG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (PJNEKEEHNKE != FAGMGGJEEDO.PJNEKEEHNKE)
				{
					return false;
				}
				if (PAPOFKLLPFO != FAGMGGJEEDO.PAPOFKLLPFO)
				{
					return false;
				}
				if (BHIIBCPEPKG != FAGMGGJEEDO.BHIIBCPEPKG)
				{
					return false;
				}
				if (GCFHIBAFOEN != FAGMGGJEEDO.GCFHIBAFOEN)
				{
					return false;
				}
				if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
				{
					return false;
				}
				if (JMMBCAFFMFE != FAGMGGJEEDO.JMMBCAFFMFE)
				{
					return false;
				}
				if (NLCNMFGLMJJ != FAGMGGJEEDO.NLCNMFGLMJJ)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (PJNEKEEHNKE)
				{
					num ^= PJNEKEEHNKE.GetHashCode();
				}
				if (PAPOFKLLPFO != 0)
				{
					num ^= PAPOFKLLPFO.GetHashCode();
				}
				if (BHIIBCPEPKG != 0)
				{
					num ^= BHIIBCPEPKG.GetHashCode();
				}
				if (GCFHIBAFOEN != EIJDILBKAGF.InvestigationTypeNone)
				{
					num ^= GCFHIBAFOEN.GetHashCode();
				}
				num ^= CDLGLPAMBLK.GetHashCode();
				if (JMMBCAFFMFE != 0)
				{
					num ^= JMMBCAFFMFE.GetHashCode();
				}
				if (NLCNMFGLMJJ != 0)
				{
					num ^= NLCNMFGLMJJ.GetHashCode();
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
				if (PJNEKEEHNKE)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteBool(PJNEKEEHNKE);
				}
				if (PAPOFKLLPFO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PAPOFKLLPFO);
				}
				if (BHIIBCPEPKG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(BHIIBCPEPKG);
				}
				if (GCFHIBAFOEN != EIJDILBKAGF.InvestigationTypeNone)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteEnum((int)GCFHIBAFOEN);
				}
				NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, JEHNMJICHEL);
				if (JMMBCAFFMFE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteUInt32(JMMBCAFFMFE);
				}
				if (NLCNMFGLMJJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteUInt32(NLCNMFGLMJJ);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OAOOMEEGBGG Clone()
			{
				return new OAOOMEEGBGG(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (PJNEKEEHNKE)
				{
					num += 2;
				}
				if (PAPOFKLLPFO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PAPOFKLLPFO);
				}
				if (BHIIBCPEPKG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BHIIBCPEPKG);
				}
				if (GCFHIBAFOEN != EIJDILBKAGF.InvestigationTypeNone)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)GCFHIBAFOEN);
				}
				num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
				if (JMMBCAFFMFE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JMMBCAFFMFE);
				}
				if (NLCNMFGLMJJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NLCNMFGLMJJ);
				}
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
				return Equals(FAGMGGJEEDO as OAOOMEEGBGG);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OAOOMEEGBGG()
			{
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
						PJNEKEEHNKE = NJLELAOLJLP.ReadBool();
						break;
					case 16u:
						PAPOFKLLPFO = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						BHIIBCPEPKG = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						GCFHIBAFOEN = (EIJDILBKAGF)NJLELAOLJLP.ReadEnum();
						break;
					case 42u:
						NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, JEHNMJICHEL);
						break;
					case 48u:
						JMMBCAFFMFE = NJLELAOLJLP.ReadUInt32();
						break;
					case 56u:
						NLCNMFGLMJJ = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(OAOOMEEGBGG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.PJNEKEEHNKE)
					{
						PJNEKEEHNKE = FAGMGGJEEDO.PJNEKEEHNKE;
					}
					if (FAGMGGJEEDO.PAPOFKLLPFO != 0)
					{
						PAPOFKLLPFO = FAGMGGJEEDO.PAPOFKLLPFO;
					}
					if (FAGMGGJEEDO.BHIIBCPEPKG != 0)
					{
						BHIIBCPEPKG = FAGMGGJEEDO.BHIIBCPEPKG;
					}
					if (FAGMGGJEEDO.GCFHIBAFOEN != EIJDILBKAGF.InvestigationTypeNone)
					{
						GCFHIBAFOEN = FAGMGGJEEDO.GCFHIBAFOEN;
					}
					NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
					if (FAGMGGJEEDO.JMMBCAFFMFE != 0)
					{
						JMMBCAFFMFE = FAGMGGJEEDO.JMMBCAFFMFE;
					}
					if (FAGMGGJEEDO.NLCNMFGLMJJ != 0)
					{
						NLCNMFGLMJJ = FAGMGGJEEDO.NLCNMFGLMJJ;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}

		public sealed class MDKEHDKOBJP : IMessage<MDKEHDKOBJP>, IMessage, IEquatable<MDKEHDKOBJP>, IDeepCloneable<MDKEHDKOBJP>, IBufferMessage
		{
			private static readonly MessageParser<MDKEHDKOBJP> MMNJJHHIGGP = new MessageParser<MDKEHDKOBJP>(() => new MDKEHDKOBJP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BMJMLLPGCNE = 1;

			private bool POIFGPLBIEP;

			public const int MJKGHMIGOMG = 2;

			private uint CNKPKHAPNJL;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<MDKEHDKOBJP> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JMMDAPJDKHB.AJBGJDMNCDO.NestedTypes.get_Item(6);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool KPMECCMIGIL
			{
				get
				{
					return POIFGPLBIEP;
				}
				set
				{
					POIFGPLBIEP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint PBKHAEPHDDN
			{
				get
				{
					return CNKPKHAPNJL;
				}
				set
				{
					CNKPKHAPNJL = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MDKEHDKOBJP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (KPMECCMIGIL != FAGMGGJEEDO.KPMECCMIGIL)
				{
					return false;
				}
				if (PBKHAEPHDDN != FAGMGGJEEDO.PBKHAEPHDDN)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MDKEHDKOBJP(MDKEHDKOBJP FAGMGGJEEDO)
				: this()
			{
				POIFGPLBIEP = FAGMGGJEEDO.POIFGPLBIEP;
				CNKPKHAPNJL = FAGMGGJEEDO.CNKPKHAPNJL;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (KPMECCMIGIL)
				{
					num ^= KPMECCMIGIL.GetHashCode();
				}
				if (PBKHAEPHDDN != 0)
				{
					num ^= PBKHAEPHDDN.GetHashCode();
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
				if (KPMECCMIGIL)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteBool(KPMECCMIGIL);
				}
				if (PBKHAEPHDDN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PBKHAEPHDDN);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MDKEHDKOBJP()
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
			public void MergeFrom(MDKEHDKOBJP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.KPMECCMIGIL)
					{
						KPMECCMIGIL = FAGMGGJEEDO.KPMECCMIGIL;
					}
					if (FAGMGGJEEDO.PBKHAEPHDDN != 0)
					{
						PBKHAEPHDDN = FAGMGGJEEDO.PBKHAEPHDDN;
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MDKEHDKOBJP);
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
						KPMECCMIGIL = NJLELAOLJLP.ReadBool();
						break;
					case 16u:
						PBKHAEPHDDN = NJLELAOLJLP.ReadUInt32();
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
			public MDKEHDKOBJP Clone()
			{
				return new MDKEHDKOBJP(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (KPMECCMIGIL)
				{
					num += 2;
				}
				if (PBKHAEPHDDN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PBKHAEPHDDN);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class LKBJMOPHDDM : IMessage<LKBJMOPHDDM>, IMessage, IEquatable<LKBJMOPHDDM>, IDeepCloneable<LKBJMOPHDDM>, IBufferMessage
		{
			private static readonly MessageParser<LKBJMOPHDDM> MMNJJHHIGGP = new MessageParser<LKBJMOPHDDM>(() => new LKBJMOPHDDM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CIHDJPOEAEL = 1;

			private bool MMBJGPEKMKG;

			public const int IDCEKCIKJBB = 2;

			private OGBNBLEHKMA GNMMKACGAII;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LKBJMOPHDDM> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JMMDAPJDKHB.AJBGJDMNCDO.NestedTypes.get_Item(7);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool CHBHOPHEGHL
			{
				get
				{
					return MMBJGPEKMKG;
				}
				set
				{
					MMBJGPEKMKG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OGBNBLEHKMA JPKGADFIJAC
			{
				get
				{
					return GNMMKACGAII;
				}
				set
				{
					GNMMKACGAII = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LKBJMOPHDDM);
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
				if (CHBHOPHEGHL)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteBool(CHBHOPHEGHL);
				}
				if (JPKGADFIJAC != OGBNBLEHKMA.FinishReasonNone)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteEnum((int)JPKGADFIJAC);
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
						CHBHOPHEGHL = NJLELAOLJLP.ReadBool();
						break;
					case 16u:
						JPKGADFIJAC = (OGBNBLEHKMA)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LKBJMOPHDDM Clone()
			{
				return new LKBJMOPHDDM(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (CHBHOPHEGHL)
				{
					num ^= CHBHOPHEGHL.GetHashCode();
				}
				if (JPKGADFIJAC != OGBNBLEHKMA.FinishReasonNone)
				{
					num ^= JPKGADFIJAC.GetHashCode();
				}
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
				if (CHBHOPHEGHL)
				{
					num += 2;
				}
				if (JPKGADFIJAC != OGBNBLEHKMA.FinishReasonNone)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)JPKGADFIJAC);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LKBJMOPHDDM(LKBJMOPHDDM FAGMGGJEEDO)
				: this()
			{
				MMBJGPEKMKG = FAGMGGJEEDO.MMBJGPEKMKG;
				GNMMKACGAII = FAGMGGJEEDO.GNMMKACGAII;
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
			public void MergeFrom(LKBJMOPHDDM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.CHBHOPHEGHL)
					{
						CHBHOPHEGHL = FAGMGGJEEDO.CHBHOPHEGHL;
					}
					if (FAGMGGJEEDO.JPKGADFIJAC != OGBNBLEHKMA.FinishReasonNone)
					{
						JPKGADFIJAC = FAGMGGJEEDO.JPKGADFIJAC;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LKBJMOPHDDM()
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
			public bool Equals(LKBJMOPHDDM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (CHBHOPHEGHL != FAGMGGJEEDO.CHBHOPHEGHL)
				{
					return false;
				}
				if (JPKGADFIJAC != FAGMGGJEEDO.JPKGADFIJAC)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}

		public sealed class HNDNNCFGFMH : IMessage<HNDNNCFGFMH>, IMessage, IEquatable<HNDNNCFGFMH>, IDeepCloneable<HNDNNCFGFMH>, IBufferMessage
		{
			private static readonly MessageParser<HNDNNCFGFMH> MMNJJHHIGGP = new MessageParser<HNDNNCFGFMH>(() => new HNDNNCFGFMH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EHNAKONEFOC = 1;

			private uint OKPBJOFNPLG;

			public const int GBDHDCOKKAH = 2;

			private uint HCOJDKJBFPP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<HNDNNCFGFMH> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JMMDAPJDKHB.AJBGJDMNCDO.NestedTypes.get_Item(8);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint OMLLHNECHED
			{
				get
				{
					return OKPBJOFNPLG;
				}
				set
				{
					OKPBJOFNPLG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint EGMMPPMFOHG
			{
				get
				{
					return HCOJDKJBFPP;
				}
				set
				{
					HCOJDKJBFPP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (OMLLHNECHED != 0)
				{
					num ^= OMLLHNECHED.GetHashCode();
				}
				if (EGMMPPMFOHG != 0)
				{
					num ^= EGMMPPMFOHG.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HNDNNCFGFMH()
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
			public void MergeFrom(HNDNNCFGFMH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.OMLLHNECHED != 0)
					{
						OMLLHNECHED = FAGMGGJEEDO.OMLLHNECHED;
					}
					if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
					{
						EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (OMLLHNECHED != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(OMLLHNECHED);
				}
				if (EGMMPPMFOHG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HNDNNCFGFMH(HNDNNCFGFMH FAGMGGJEEDO)
				: this()
			{
				OKPBJOFNPLG = FAGMGGJEEDO.OKPBJOFNPLG;
				HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (OMLLHNECHED != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OMLLHNECHED);
				}
				if (EGMMPPMFOHG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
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
				return Equals(FAGMGGJEEDO as HNDNNCFGFMH);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HNDNNCFGFMH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (OMLLHNECHED != FAGMGGJEEDO.OMLLHNECHED)
				{
					return false;
				}
				if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HNDNNCFGFMH Clone()
			{
				return new HNDNNCFGFMH(this);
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
						OMLLHNECHED = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
		}

		public sealed class IMAJILMEPKJ : IMessage<IMAJILMEPKJ>, IMessage, IEquatable<IMAJILMEPKJ>, IDeepCloneable<IMAJILMEPKJ>, IBufferMessage
		{
			private static readonly MessageParser<IMAJILMEPKJ> MMNJJHHIGGP = new MessageParser<IMAJILMEPKJ>(() => new IMAJILMEPKJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PCEBKBLKBHJ = 1;

			private static readonly FieldCodec<LBAGHINDFLB> BKMFEHAPFAJ = FieldCodec.ForMessage(10u, LBAGHINDFLB.IDHIIDONIOL);

			private readonly RepeatedField<LBAGHINDFLB> MPBEEDFOKLA = new RepeatedField<LBAGHINDFLB>();

			public const int MLJGKEFAFDN = 2;

			private uint BKPFCIHPLEK;

			public const int OICJPKIDBFM = 3;

			private uint CLMLKMICHDI;

			public const int CICNMHHPGGK = 4;

			private EIJDILBKAGF NLHNNJCHOMH;

			public const int EHNAKONEFOC = 5;

			private uint OKPBJOFNPLG;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<IMAJILMEPKJ> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JMMDAPJDKHB.AJBGJDMNCDO.NestedTypes.get_Item(9);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<LBAGHINDFLB> EIPHNADLMNH => MPBEEDFOKLA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BPBOIKKJPMH
			{
				get
				{
					return BKPFCIHPLEK;
				}
				set
				{
					BKPFCIHPLEK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BHIIBCPEPKG
			{
				get
				{
					return CLMLKMICHDI;
				}
				set
				{
					CLMLKMICHDI = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EIJDILBKAGF GCFHIBAFOEN
			{
				get
				{
					return NLHNNJCHOMH;
				}
				set
				{
					NLHNNJCHOMH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OMLLHNECHED
			{
				get
				{
					return OKPBJOFNPLG;
				}
				set
				{
					OKPBJOFNPLG = value;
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
					case 10u:
						MPBEEDFOKLA.AddEntriesFrom(ref NJLELAOLJLP, BKMFEHAPFAJ);
						break;
					case 16u:
						BPBOIKKJPMH = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						BHIIBCPEPKG = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						GCFHIBAFOEN = (EIJDILBKAGF)NJLELAOLJLP.ReadEnum();
						break;
					case 40u:
						OMLLHNECHED = NJLELAOLJLP.ReadUInt32();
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
				MPBEEDFOKLA.WriteTo(ref PIDKCNDGKEF, BKMFEHAPFAJ);
				if (BPBOIKKJPMH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(BPBOIKKJPMH);
				}
				if (BHIIBCPEPKG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(BHIIBCPEPKG);
				}
				if (GCFHIBAFOEN != EIJDILBKAGF.InvestigationTypeNone)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteEnum((int)GCFHIBAFOEN);
				}
				if (OMLLHNECHED != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(OMLLHNECHED);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IMAJILMEPKJ Clone()
			{
				return new IMAJILMEPKJ(this);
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
				num ^= MPBEEDFOKLA.GetHashCode();
				if (BPBOIKKJPMH != 0)
				{
					num ^= BPBOIKKJPMH.GetHashCode();
				}
				if (BHIIBCPEPKG != 0)
				{
					num ^= BHIIBCPEPKG.GetHashCode();
				}
				if (GCFHIBAFOEN != EIJDILBKAGF.InvestigationTypeNone)
				{
					num ^= GCFHIBAFOEN.GetHashCode();
				}
				if (OMLLHNECHED != 0)
				{
					num ^= OMLLHNECHED.GetHashCode();
				}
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
				num += MPBEEDFOKLA.CalculateSize(BKMFEHAPFAJ);
				if (BPBOIKKJPMH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BPBOIKKJPMH);
				}
				if (BHIIBCPEPKG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BHIIBCPEPKG);
				}
				if (GCFHIBAFOEN != EIJDILBKAGF.InvestigationTypeNone)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)GCFHIBAFOEN);
				}
				if (OMLLHNECHED != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OMLLHNECHED);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IMAJILMEPKJ()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IMAJILMEPKJ);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IMAJILMEPKJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!MPBEEDFOKLA.Equals(FAGMGGJEEDO.MPBEEDFOKLA))
				{
					return false;
				}
				if (BPBOIKKJPMH != FAGMGGJEEDO.BPBOIKKJPMH)
				{
					return false;
				}
				if (BHIIBCPEPKG != FAGMGGJEEDO.BHIIBCPEPKG)
				{
					return false;
				}
				if (GCFHIBAFOEN != FAGMGGJEEDO.GCFHIBAFOEN)
				{
					return false;
				}
				if (OMLLHNECHED != FAGMGGJEEDO.OMLLHNECHED)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IMAJILMEPKJ(IMAJILMEPKJ FAGMGGJEEDO)
				: this()
			{
				MPBEEDFOKLA = FAGMGGJEEDO.MPBEEDFOKLA.Clone();
				BKPFCIHPLEK = FAGMGGJEEDO.BKPFCIHPLEK;
				CLMLKMICHDI = FAGMGGJEEDO.CLMLKMICHDI;
				NLHNNJCHOMH = FAGMGGJEEDO.NLHNNJCHOMH;
				OKPBJOFNPLG = FAGMGGJEEDO.OKPBJOFNPLG;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(IMAJILMEPKJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					MPBEEDFOKLA.Add(FAGMGGJEEDO.MPBEEDFOKLA);
					if (FAGMGGJEEDO.BPBOIKKJPMH != 0)
					{
						BPBOIKKJPMH = FAGMGGJEEDO.BPBOIKKJPMH;
					}
					if (FAGMGGJEEDO.BHIIBCPEPKG != 0)
					{
						BHIIBCPEPKG = FAGMGGJEEDO.BHIIBCPEPKG;
					}
					if (FAGMGGJEEDO.GCFHIBAFOEN != EIJDILBKAGF.InvestigationTypeNone)
					{
						GCFHIBAFOEN = FAGMGGJEEDO.GCFHIBAFOEN;
					}
					if (FAGMGGJEEDO.OMLLHNECHED != 0)
					{
						OMLLHNECHED = FAGMGGJEEDO.OMLLHNECHED;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}
		}

		public sealed class JANJFDEJFJC : IMessage<JANJFDEJFJC>, IMessage, IEquatable<JANJFDEJFJC>, IDeepCloneable<JANJFDEJFJC>, IBufferMessage
		{
			private static readonly MessageParser<JANJFDEJFJC> MMNJJHHIGGP = new MessageParser<JANJFDEJFJC>(() => new JANJFDEJFJC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OKMLHDAHKMB = 1;

			private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

			private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

			public const int PHNPINPEHPJ = 2;

			private uint JMFJEKICBEH;

			public const int OICJPKIDBFM = 3;

			private uint CLMLKMICHDI;

			public const int CICNMHHPGGK = 4;

			private EIJDILBKAGF NLHNNJCHOMH;

			public const int EHNAKONEFOC = 5;

			private uint OKPBJOFNPLG;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JANJFDEJFJC> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JMMDAPJDKHB.AJBGJDMNCDO.NestedTypes.get_Item(10);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint KBCMAGMBEGE
			{
				get
				{
					return JMFJEKICBEH;
				}
				set
				{
					JMFJEKICBEH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BHIIBCPEPKG
			{
				get
				{
					return CLMLKMICHDI;
				}
				set
				{
					CLMLKMICHDI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EIJDILBKAGF GCFHIBAFOEN
			{
				get
				{
					return NLHNNJCHOMH;
				}
				set
				{
					NLHNNJCHOMH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OMLLHNECHED
			{
				get
				{
					return OKPBJOFNPLG;
				}
				set
				{
					OKPBJOFNPLG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JANJFDEJFJC()
			{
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JANJFDEJFJC);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
				if (KBCMAGMBEGE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KBCMAGMBEGE);
				}
				if (BHIIBCPEPKG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BHIIBCPEPKG);
				}
				if (GCFHIBAFOEN != EIJDILBKAGF.InvestigationTypeNone)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)GCFHIBAFOEN);
				}
				if (OMLLHNECHED != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OMLLHNECHED);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(JANJFDEJFJC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
				{
					return false;
				}
				if (KBCMAGMBEGE != FAGMGGJEEDO.KBCMAGMBEGE)
				{
					return false;
				}
				if (BHIIBCPEPKG != FAGMGGJEEDO.BHIIBCPEPKG)
				{
					return false;
				}
				if (GCFHIBAFOEN != FAGMGGJEEDO.GCFHIBAFOEN)
				{
					return false;
				}
				if (OMLLHNECHED != FAGMGGJEEDO.OMLLHNECHED)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= CDLGLPAMBLK.GetHashCode();
				if (KBCMAGMBEGE != 0)
				{
					num ^= KBCMAGMBEGE.GetHashCode();
				}
				if (BHIIBCPEPKG != 0)
				{
					num ^= BHIIBCPEPKG.GetHashCode();
				}
				if (GCFHIBAFOEN != EIJDILBKAGF.InvestigationTypeNone)
				{
					num ^= GCFHIBAFOEN.GetHashCode();
				}
				if (OMLLHNECHED != 0)
				{
					num ^= OMLLHNECHED.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JANJFDEJFJC(JANJFDEJFJC FAGMGGJEEDO)
				: this()
			{
				NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
				JMFJEKICBEH = FAGMGGJEEDO.JMFJEKICBEH;
				CLMLKMICHDI = FAGMGGJEEDO.CLMLKMICHDI;
				NLHNNJCHOMH = FAGMGGJEEDO.NLHNNJCHOMH;
				OKPBJOFNPLG = FAGMGGJEEDO.OKPBJOFNPLG;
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
					case 10u:
						NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, JEHNMJICHEL);
						break;
					case 16u:
						KBCMAGMBEGE = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						BHIIBCPEPKG = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						GCFHIBAFOEN = (EIJDILBKAGF)NJLELAOLJLP.ReadEnum();
						break;
					case 40u:
						OMLLHNECHED = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(JANJFDEJFJC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
					if (FAGMGGJEEDO.KBCMAGMBEGE != 0)
					{
						KBCMAGMBEGE = FAGMGGJEEDO.KBCMAGMBEGE;
					}
					if (FAGMGGJEEDO.BHIIBCPEPKG != 0)
					{
						BHIIBCPEPKG = FAGMGGJEEDO.BHIIBCPEPKG;
					}
					if (FAGMGGJEEDO.GCFHIBAFOEN != EIJDILBKAGF.InvestigationTypeNone)
					{
						GCFHIBAFOEN = FAGMGGJEEDO.GCFHIBAFOEN;
					}
					if (FAGMGGJEEDO.OMLLHNECHED != 0)
					{
						OMLLHNECHED = FAGMGGJEEDO.OMLLHNECHED;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, JEHNMJICHEL);
				if (KBCMAGMBEGE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(KBCMAGMBEGE);
				}
				if (BHIIBCPEPKG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(BHIIBCPEPKG);
				}
				if (GCFHIBAFOEN != EIJDILBKAGF.InvestigationTypeNone)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteEnum((int)GCFHIBAFOEN);
				}
				if (OMLLHNECHED != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(OMLLHNECHED);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JANJFDEJFJC Clone()
			{
				return new JANJFDEJFJC(this);
			}
		}

		public sealed class KDGBEJLFGIP : IMessage<KDGBEJLFGIP>, IMessage, IEquatable<KDGBEJLFGIP>, IDeepCloneable<KDGBEJLFGIP>, IBufferMessage
		{
			private static readonly MessageParser<KDGBEJLFGIP> MMNJJHHIGGP = new MessageParser<KDGBEJLFGIP>(() => new KDGBEJLFGIP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OBKLCNDHEBC = 1;

			private uint AFDAKIJFIGB;

			public const int PKNGGEPFDNN = 2;

			private uint LBEDOJFIFAC;

			public const int FIIGMHDLLHF = 3;

			private bool FFOMALNAKFO;

			public const int GNHFNDCNBBB = 4;

			private static readonly FieldCodec<uint> FACJDLLIEEP = FieldCodec.ForUInt32(34u);

			private readonly RepeatedField<uint> ANMKBECJPPF = new RepeatedField<uint>();

			public const int CCCHMIIFAJO = 5;

			private static readonly FieldCodec<uint> HLEGHFCDDMC = FieldCodec.ForUInt32(42u);

			private readonly RepeatedField<uint> BOOGNCAGOPB = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<KDGBEJLFGIP> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JMMDAPJDKHB.AJBGJDMNCDO.NestedTypes.get_Item(11);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint JMMBCAFFMFE
			{
				get
				{
					return AFDAKIJFIGB;
				}
				set
				{
					AFDAKIJFIGB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint NLBDNIPGPJP
			{
				get
				{
					return LBEDOJFIFAC;
				}
				set
				{
					LBEDOJFIFAC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool FJEONMMDFDL
			{
				get
				{
					return FFOMALNAKFO;
				}
				set
				{
					FFOMALNAKFO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> MOJOFJLLNHE => ANMKBECJPPF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> FEMPIBKLDFC => BOOGNCAGOPB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KDGBEJLFGIP Clone()
			{
				return new KDGBEJLFGIP(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KDGBEJLFGIP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (JMMBCAFFMFE != FAGMGGJEEDO.JMMBCAFFMFE)
				{
					return false;
				}
				if (NLBDNIPGPJP != FAGMGGJEEDO.NLBDNIPGPJP)
				{
					return false;
				}
				if (FJEONMMDFDL != FAGMGGJEEDO.FJEONMMDFDL)
				{
					return false;
				}
				if (!ANMKBECJPPF.Equals(FAGMGGJEEDO.ANMKBECJPPF))
				{
					return false;
				}
				if (!BOOGNCAGOPB.Equals(FAGMGGJEEDO.BOOGNCAGOPB))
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
				if (JMMBCAFFMFE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JMMBCAFFMFE);
				}
				if (NLBDNIPGPJP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NLBDNIPGPJP);
				}
				if (FJEONMMDFDL)
				{
					num += 2;
				}
				num += ANMKBECJPPF.CalculateSize(FACJDLLIEEP);
				num += BOOGNCAGOPB.CalculateSize(HLEGHFCDDMC);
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
				return Equals(FAGMGGJEEDO as KDGBEJLFGIP);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KDGBEJLFGIP(KDGBEJLFGIP FAGMGGJEEDO)
				: this()
			{
				AFDAKIJFIGB = FAGMGGJEEDO.AFDAKIJFIGB;
				LBEDOJFIFAC = FAGMGGJEEDO.LBEDOJFIFAC;
				FFOMALNAKFO = FAGMGGJEEDO.FFOMALNAKFO;
				ANMKBECJPPF = FAGMGGJEEDO.ANMKBECJPPF.Clone();
				BOOGNCAGOPB = FAGMGGJEEDO.BOOGNCAGOPB.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
						JMMBCAFFMFE = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						NLBDNIPGPJP = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						FJEONMMDFDL = NJLELAOLJLP.ReadBool();
						break;
					case 32u:
					case 34u:
						ANMKBECJPPF.AddEntriesFrom(ref NJLELAOLJLP, FACJDLLIEEP);
						break;
					case 40u:
					case 42u:
						BOOGNCAGOPB.AddEntriesFrom(ref NJLELAOLJLP, HLEGHFCDDMC);
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (JMMBCAFFMFE != 0)
				{
					num ^= JMMBCAFFMFE.GetHashCode();
				}
				if (NLBDNIPGPJP != 0)
				{
					num ^= NLBDNIPGPJP.GetHashCode();
				}
				if (FJEONMMDFDL)
				{
					num ^= FJEONMMDFDL.GetHashCode();
				}
				num ^= ANMKBECJPPF.GetHashCode();
				num ^= BOOGNCAGOPB.GetHashCode();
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
				if (JMMBCAFFMFE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(JMMBCAFFMFE);
				}
				if (NLBDNIPGPJP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(NLBDNIPGPJP);
				}
				if (FJEONMMDFDL)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteBool(FJEONMMDFDL);
				}
				ANMKBECJPPF.WriteTo(ref PIDKCNDGKEF, FACJDLLIEEP);
				BOOGNCAGOPB.WriteTo(ref PIDKCNDGKEF, HLEGHFCDDMC);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(KDGBEJLFGIP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.JMMBCAFFMFE != 0)
					{
						JMMBCAFFMFE = FAGMGGJEEDO.JMMBCAFFMFE;
					}
					if (FAGMGGJEEDO.NLBDNIPGPJP != 0)
					{
						NLBDNIPGPJP = FAGMGGJEEDO.NLBDNIPGPJP;
					}
					if (FAGMGGJEEDO.FJEONMMDFDL)
					{
						FJEONMMDFDL = FAGMGGJEEDO.FJEONMMDFDL;
					}
					ANMKBECJPPF.Add(FAGMGGJEEDO.ANMKBECJPPF);
					BOOGNCAGOPB.Add(FAGMGGJEEDO.BOOGNCAGOPB);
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
			public KDGBEJLFGIP()
			{
			}
		}

		public sealed class FAHIDEEPOJM : IMessage<FAHIDEEPOJM>, IMessage, IEquatable<FAHIDEEPOJM>, IDeepCloneable<FAHIDEEPOJM>, IBufferMessage
		{
			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class EMAMOHMHDFF
			{
				public sealed class DHGGEJNKOBG : IMessage<DHGGEJNKOBG>, IMessage, IEquatable<DHGGEJNKOBG>, IDeepCloneable<DHGGEJNKOBG>, IBufferMessage
				{
					private static readonly MessageParser<DHGGEJNKOBG> MMNJJHHIGGP = new MessageParser<DHGGEJNKOBG>(() => new DHGGEJNKOBG());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int GBDHDCOKKAH = 1;

					private uint HCOJDKJBFPP;

					public const int MOEGHMDOLHO = 2;

					private uint PIBKDOIHAHD;

					public const int LIMEMMDHFFK = 3;

					private static readonly FieldCodec<EGGDPBHKNPM> LADBLNHEDCA = FieldCodec.ForMessage(26u, EGGDPBHKNPM.IDHIIDONIOL);

					private readonly RepeatedField<EGGDPBHKNPM> KAIFPOMCAAG = new RepeatedField<EGGDPBHKNPM>();

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<DHGGEJNKOBG> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => FAHIDEEPOJM.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint EGMMPPMFOHG
					{
						get
						{
							return HCOJDKJBFPP;
						}
						set
						{
							HCOJDKJBFPP = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint HEGHDFHPEED
					{
						get
						{
							return PIBKDOIHAHD;
						}
						set
						{
							PIBKDOIHAHD = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public RepeatedField<EGGDPBHKNPM> IHBBCFGAKCH => KAIFPOMCAAG;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(DHGGEJNKOBG FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
						{
							return false;
						}
						if (HEGHDFHPEED != FAGMGGJEEDO.HEGHDFHPEED)
						{
							return false;
						}
						if (!KAIFPOMCAAG.Equals(FAGMGGJEEDO.KAIFPOMCAAG))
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
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as DHGGEJNKOBG);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public DHGGEJNKOBG(DHGGEJNKOBG FAGMGGJEEDO)
						: this()
					{
						HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
						PIBKDOIHAHD = FAGMGGJEEDO.PIBKDOIHAHD;
						KAIFPOMCAAG = FAGMGGJEEDO.KAIFPOMCAAG.Clone();
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(DHGGEJNKOBG FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
							{
								EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
							}
							if (FAGMGGJEEDO.HEGHDFHPEED != 0)
							{
								HEGHDFHPEED = FAGMGGJEEDO.HEGHDFHPEED;
							}
							KAIFPOMCAAG.Add(FAGMGGJEEDO.KAIFPOMCAAG);
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						if (EGMMPPMFOHG != 0)
						{
							num ^= EGMMPPMFOHG.GetHashCode();
						}
						if (HEGHDFHPEED != 0)
						{
							num ^= HEGHDFHPEED.GetHashCode();
						}
						num ^= KAIFPOMCAAG.GetHashCode();
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public DHGGEJNKOBG Clone()
					{
						return new DHGGEJNKOBG(this);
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
								EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
								break;
							case 16u:
								HEGHDFHPEED = NJLELAOLJLP.ReadUInt32();
								break;
							case 26u:
								KAIFPOMCAAG.AddEntriesFrom(ref NJLELAOLJLP, LADBLNHEDCA);
								break;
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						if (EGMMPPMFOHG != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
						}
						if (HEGHDFHPEED != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(HEGHDFHPEED);
						}
						num += KAIFPOMCAAG.CalculateSize(LADBLNHEDCA);
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public DHGGEJNKOBG()
					{
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (EGMMPPMFOHG != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
						}
						if (HEGHDFHPEED != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(HEGHDFHPEED);
						}
						KAIFPOMCAAG.WriteTo(ref PIDKCNDGKEF, LADBLNHEDCA);
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}
				}
			}

			private static readonly MessageParser<FAHIDEEPOJM> MMNJJHHIGGP = new MessageParser<FAHIDEEPOJM>(() => new FAHIDEEPOJM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BDEOFIHKDIG = 1;

			private static readonly FieldCodec<EMAMOHMHDFF.DHGGEJNKOBG> FHHEENOFHFO = FieldCodec.ForMessage(10u, EMAMOHMHDFF.DHGGEJNKOBG.IDHIIDONIOL);

			private readonly RepeatedField<EMAMOHMHDFF.DHGGEJNKOBG> GLHLAJIALOJ = new RepeatedField<EMAMOHMHDFF.DHGGEJNKOBG>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FAHIDEEPOJM> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JMMDAPJDKHB.AJBGJDMNCDO.NestedTypes.get_Item(12);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<EMAMOHMHDFF.DHGGEJNKOBG> POGLFGLLHIO => GLHLAJIALOJ;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				GLHLAJIALOJ.WriteTo(ref PIDKCNDGKEF, FHHEENOFHFO);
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
				num += GLHLAJIALOJ.CalculateSize(FHHEENOFHFO);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= GLHLAJIALOJ.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FAHIDEEPOJM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					GLHLAJIALOJ.Add(FAGMGGJEEDO.GLHLAJIALOJ);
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
			public FAHIDEEPOJM()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FAHIDEEPOJM);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FAHIDEEPOJM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!GLHLAJIALOJ.Equals(FAGMGGJEEDO.GLHLAJIALOJ))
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FAHIDEEPOJM Clone()
			{
				return new FAHIDEEPOJM(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FAHIDEEPOJM(FAHIDEEPOJM FAGMGGJEEDO)
				: this()
			{
				GLHLAJIALOJ = FAGMGGJEEDO.GLHLAJIALOJ.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
						GLHLAJIALOJ.AddEntriesFrom(ref NJLELAOLJLP, FHHEENOFHFO);
					}
				}
			}
		}

		public sealed class DGCAPPEDDMB : IMessage<DGCAPPEDDMB>, IMessage, IEquatable<DGCAPPEDDMB>, IDeepCloneable<DGCAPPEDDMB>, IBufferMessage
		{
			private static readonly MessageParser<DGCAPPEDDMB> MMNJJHHIGGP = new MessageParser<DGCAPPEDDMB>(() => new DGCAPPEDDMB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JDODNDKNDBK = 1;

			private uint MAKKOIODCMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<DGCAPPEDDMB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JMMDAPJDKHB.AJBGJDMNCDO.NestedTypes.get_Item(13);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint ILMMMDOBPKP
			{
				get
				{
					return MAKKOIODCMA;
				}
				set
				{
					MAKKOIODCMA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (ILMMMDOBPKP != 0)
				{
					num ^= ILMMMDOBPKP.GetHashCode();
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
				if (ILMMMDOBPKP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(ILMMMDOBPKP);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DGCAPPEDDMB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.ILMMMDOBPKP != 0)
					{
						ILMMMDOBPKP = FAGMGGJEEDO.ILMMMDOBPKP;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(DGCAPPEDDMB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (ILMMMDOBPKP != FAGMGGJEEDO.ILMMMDOBPKP)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DGCAPPEDDMB Clone()
			{
				return new DGCAPPEDDMB(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (ILMMMDOBPKP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ILMMMDOBPKP);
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
					if (num != 8)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						ILMMMDOBPKP = NJLELAOLJLP.ReadUInt32();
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DGCAPPEDDMB);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DGCAPPEDDMB()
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
			public DGCAPPEDDMB(DGCAPPEDDMB FAGMGGJEEDO)
				: this()
			{
				MAKKOIODCMA = FAGMGGJEEDO.MAKKOIODCMA;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class ANEJELBEAGN : IMessage<ANEJELBEAGN>, IMessage, IEquatable<ANEJELBEAGN>, IDeepCloneable<ANEJELBEAGN>, IBufferMessage
		{
			private static readonly MessageParser<ANEJELBEAGN> MMNJJHHIGGP = new MessageParser<ANEJELBEAGN>(() => new ANEJELBEAGN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int AJICJFKCIEA = 1;

			private static readonly FieldCodec<uint> NADDFILGCBB = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> HBHHOIDNJAH = new RepeatedField<uint>();

			public const int GOKDJADMIEO = 2;

			private static readonly FieldCodec<uint> PAHNAMOFHFC = FieldCodec.ForUInt32(18u);

			private readonly RepeatedField<uint> OBHPHDGMOOE = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ANEJELBEAGN> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JMMDAPJDKHB.AJBGJDMNCDO.NestedTypes.get_Item(14);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> JKJKLNFNMHJ => HBHHOIDNJAH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> HAGGLHELCBO => OBHPHDGMOOE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ANEJELBEAGN()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ANEJELBEAGN(ANEJELBEAGN FAGMGGJEEDO)
				: this()
			{
				HBHHOIDNJAH = FAGMGGJEEDO.HBHHOIDNJAH.Clone();
				OBHPHDGMOOE = FAGMGGJEEDO.OBHPHDGMOOE.Clone();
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as ANEJELBEAGN);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= HBHHOIDNJAH.GetHashCode();
				num ^= OBHPHDGMOOE.GetHashCode();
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
					case 10u:
						HBHHOIDNJAH.AddEntriesFrom(ref NJLELAOLJLP, NADDFILGCBB);
						break;
					case 16u:
					case 18u:
						OBHPHDGMOOE.AddEntriesFrom(ref NJLELAOLJLP, PAHNAMOFHFC);
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ANEJELBEAGN Clone()
			{
				return new ANEJELBEAGN(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				HBHHOIDNJAH.WriteTo(ref PIDKCNDGKEF, NADDFILGCBB);
				OBHPHDGMOOE.WriteTo(ref PIDKCNDGKEF, PAHNAMOFHFC);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(ANEJELBEAGN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					HBHHOIDNJAH.Add(FAGMGGJEEDO.HBHHOIDNJAH);
					OBHPHDGMOOE.Add(FAGMGGJEEDO.OBHPHDGMOOE);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += HBHHOIDNJAH.CalculateSize(NADDFILGCBB);
				num += OBHPHDGMOOE.CalculateSize(PAHNAMOFHFC);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(ANEJELBEAGN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!HBHHOIDNJAH.Equals(FAGMGGJEEDO.HBHHOIDNJAH))
				{
					return false;
				}
				if (!OBHPHDGMOOE.Equals(FAGMGGJEEDO.OBHPHDGMOOE))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}

		public sealed class BAIHJJNNODO : IMessage<BAIHJJNNODO>, IMessage, IEquatable<BAIHJJNNODO>, IDeepCloneable<BAIHJJNNODO>, IBufferMessage
		{
			private static readonly MessageParser<BAIHJJNNODO> MMNJJHHIGGP = new MessageParser<BAIHJJNNODO>(() => new BAIHJJNNODO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JNFOBKOLJDA = 1;

			private LHPPKDFDOLP DICILPOHALE;

			public const int EOFDLEILCIM = 2;

			private ALHJGPGADJP CLHJJJPFKMC;

			public const int ANNEFAIDGHG = 3;

			private uint NNMLMDPGMGK;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<BAIHJJNNODO> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JMMDAPJDKHB.AJBGJDMNCDO.NestedTypes.get_Item(15);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LHPPKDFDOLP NNHJJLMMAJO
			{
				get
				{
					return DICILPOHALE;
				}
				set
				{
					DICILPOHALE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ALHJGPGADJP GPOBKFJFIDK
			{
				get
				{
					return CLHJJJPFKMC;
				}
				set
				{
					CLHJJJPFKMC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OKEJKLPHHEM
			{
				get
				{
					return NNMLMDPGMGK;
				}
				set
				{
					NNMLMDPGMGK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BAIHJJNNODO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(NNHJJLMMAJO, FAGMGGJEEDO.NNHJJLMMAJO))
				{
					return false;
				}
				if (GPOBKFJFIDK != FAGMGGJEEDO.GPOBKFJFIDK)
				{
					return false;
				}
				if (OKEJKLPHHEM != FAGMGGJEEDO.OKEJKLPHHEM)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (DICILPOHALE != null)
				{
					num ^= NNHJJLMMAJO.GetHashCode();
				}
				if (GPOBKFJFIDK != ALHJGPGADJP.None)
				{
					num ^= GPOBKFJFIDK.GetHashCode();
				}
				if (OKEJKLPHHEM != 0)
				{
					num ^= OKEJKLPHHEM.GetHashCode();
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
			public void MergeFrom(BAIHJJNNODO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.DICILPOHALE != null)
				{
					if (DICILPOHALE == null)
					{
						NNHJJLMMAJO = new LHPPKDFDOLP();
					}
					NNHJJLMMAJO.MergeFrom(FAGMGGJEEDO.NNHJJLMMAJO);
				}
				if (FAGMGGJEEDO.GPOBKFJFIDK != ALHJGPGADJP.None)
				{
					GPOBKFJFIDK = FAGMGGJEEDO.GPOBKFJFIDK;
				}
				if (FAGMGGJEEDO.OKEJKLPHHEM != 0)
				{
					OKEJKLPHHEM = FAGMGGJEEDO.OKEJKLPHHEM;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BAIHJJNNODO);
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
					case 10u:
						if (DICILPOHALE == null)
						{
							NNHJJLMMAJO = new LHPPKDFDOLP();
						}
						NJLELAOLJLP.ReadMessage(NNHJJLMMAJO);
						break;
					case 16u:
						GPOBKFJFIDK = (ALHJGPGADJP)NJLELAOLJLP.ReadEnum();
						break;
					case 24u:
						OKEJKLPHHEM = NJLELAOLJLP.ReadUInt32();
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
			public BAIHJJNNODO()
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
				if (DICILPOHALE != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NNHJJLMMAJO);
				}
				if (GPOBKFJFIDK != ALHJGPGADJP.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)GPOBKFJFIDK);
				}
				if (OKEJKLPHHEM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OKEJKLPHHEM);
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
				if (DICILPOHALE != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(NNHJJLMMAJO);
				}
				if (GPOBKFJFIDK != ALHJGPGADJP.None)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteEnum((int)GPOBKFJFIDK);
				}
				if (OKEJKLPHHEM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(OKEJKLPHHEM);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BAIHJJNNODO(BAIHJJNNODO FAGMGGJEEDO)
				: this()
			{
				DICILPOHALE = ((FAGMGGJEEDO.DICILPOHALE != null) ? FAGMGGJEEDO.DICILPOHALE.Clone() : null);
				CLHJJJPFKMC = FAGMGGJEEDO.CLHJJJPFKMC;
				NNMLMDPGMGK = FAGMGGJEEDO.NNMLMDPGMGK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BAIHJJNNODO Clone()
			{
				return new BAIHJJNNODO(this);
			}
		}

		public sealed class JADCPOEDICP : IMessage<JADCPOEDICP>, IMessage, IEquatable<JADCPOEDICP>, IDeepCloneable<JADCPOEDICP>, IBufferMessage
		{
			private static readonly MessageParser<JADCPOEDICP> MMNJJHHIGGP = new MessageParser<JADCPOEDICP>(() => new JADCPOEDICP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JNFOBKOLJDA = 1;

			private ByteString DICILPOHALE = ByteString.Empty;

			public const int EOFDLEILCIM = 2;

			private ALHJGPGADJP CLHJJJPFKMC;

			public const int DJKFPGGEHGG = 3;

			private MFKJINEKIMD.HJJOKFNNFEE.LGAGOPBNLAE KPINFJPHDIM;

			public const int ANNEFAIDGHG = 4;

			private uint NNMLMDPGMGK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JADCPOEDICP> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JMMDAPJDKHB.AJBGJDMNCDO.NestedTypes.get_Item(16);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ByteString NNHJJLMMAJO
			{
				get
				{
					return DICILPOHALE;
				}
				set
				{
					DICILPOHALE = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ALHJGPGADJP GPOBKFJFIDK
			{
				get
				{
					return CLHJJJPFKMC;
				}
				set
				{
					CLHJJJPFKMC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MFKJINEKIMD.HJJOKFNNFEE.LGAGOPBNLAE DGLKPNPFLJJ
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
			public uint OKEJKLPHHEM
			{
				get
				{
					return NNMLMDPGMGK;
				}
				set
				{
					NNMLMDPGMGK = value;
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
			public bool Equals(JADCPOEDICP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (NNHJJLMMAJO != FAGMGGJEEDO.NNHJJLMMAJO)
				{
					return false;
				}
				if (GPOBKFJFIDK != FAGMGGJEEDO.GPOBKFJFIDK)
				{
					return false;
				}
				if (DGLKPNPFLJJ != FAGMGGJEEDO.DGLKPNPFLJJ)
				{
					return false;
				}
				if (OKEJKLPHHEM != FAGMGGJEEDO.OKEJKLPHHEM)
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
				if (NNHJJLMMAJO.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeBytesSize(NNHJJLMMAJO);
				}
				if (GPOBKFJFIDK != ALHJGPGADJP.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)GPOBKFJFIDK);
				}
				if (DGLKPNPFLJJ != MFKJINEKIMD.HJJOKFNNFEE.LGAGOPBNLAE.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)DGLKPNPFLJJ);
				}
				if (OKEJKLPHHEM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OKEJKLPHHEM);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JADCPOEDICP Clone()
			{
				return new JADCPOEDICP(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (NNHJJLMMAJO.Length != 0)
				{
					num ^= NNHJJLMMAJO.GetHashCode();
				}
				if (GPOBKFJFIDK != ALHJGPGADJP.None)
				{
					num ^= GPOBKFJFIDK.GetHashCode();
				}
				if (DGLKPNPFLJJ != MFKJINEKIMD.HJJOKFNNFEE.LGAGOPBNLAE.None)
				{
					num ^= DGLKPNPFLJJ.GetHashCode();
				}
				if (OKEJKLPHHEM != 0)
				{
					num ^= OKEJKLPHHEM.GetHashCode();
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
					case 10u:
						NNHJJLMMAJO = NJLELAOLJLP.ReadBytes();
						break;
					case 16u:
						GPOBKFJFIDK = (ALHJGPGADJP)NJLELAOLJLP.ReadEnum();
						break;
					case 24u:
						DGLKPNPFLJJ = (MFKJINEKIMD.HJJOKFNNFEE.LGAGOPBNLAE)NJLELAOLJLP.ReadEnum();
						break;
					case 32u:
						OKEJKLPHHEM = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JADCPOEDICP()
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
			public JADCPOEDICP(JADCPOEDICP FAGMGGJEEDO)
				: this()
			{
				DICILPOHALE = FAGMGGJEEDO.DICILPOHALE;
				CLHJJJPFKMC = FAGMGGJEEDO.CLHJJJPFKMC;
				KPINFJPHDIM = FAGMGGJEEDO.KPINFJPHDIM;
				NNMLMDPGMGK = FAGMGGJEEDO.NNMLMDPGMGK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JADCPOEDICP);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(JADCPOEDICP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.NNHJJLMMAJO.Length != 0)
					{
						NNHJJLMMAJO = FAGMGGJEEDO.NNHJJLMMAJO;
					}
					if (FAGMGGJEEDO.GPOBKFJFIDK != ALHJGPGADJP.None)
					{
						GPOBKFJFIDK = FAGMGGJEEDO.GPOBKFJFIDK;
					}
					if (FAGMGGJEEDO.DGLKPNPFLJJ != MFKJINEKIMD.HJJOKFNNFEE.LGAGOPBNLAE.None)
					{
						DGLKPNPFLJJ = FAGMGGJEEDO.DGLKPNPFLJJ;
					}
					if (FAGMGGJEEDO.OKEJKLPHHEM != 0)
					{
						OKEJKLPHHEM = FAGMGGJEEDO.OKEJKLPHHEM;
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (NNHJJLMMAJO.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteBytes(NNHJJLMMAJO);
				}
				if (GPOBKFJFIDK != ALHJGPGADJP.None)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteEnum((int)GPOBKFJFIDK);
				}
				if (DGLKPNPFLJJ != MFKJINEKIMD.HJJOKFNNFEE.LGAGOPBNLAE.None)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteEnum((int)DGLKPNPFLJJ);
				}
				if (OKEJKLPHHEM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(OKEJKLPHHEM);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class EGCIDEAKKJO : IMessage<EGCIDEAKKJO>, IMessage, IEquatable<EGCIDEAKKJO>, IDeepCloneable<EGCIDEAKKJO>, IBufferMessage
		{
			private static readonly MessageParser<EGCIDEAKKJO> MMNJJHHIGGP = new MessageParser<EGCIDEAKKJO>(() => new EGCIDEAKKJO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CICNMHHPGGK = 1;

			private EIJDILBKAGF NLHNNJCHOMH;

			public const int MKMFGODLAEL = 2;

			private uint OKOCIEJJNBL;

			public const int GKPKMMEMDFD = 3;

			private uint MPKIFDKKIGD;

			public const int CGCAGJPPMAM = 4;

			private uint NHILFDDCMEO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<EGCIDEAKKJO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JMMDAPJDKHB.AJBGJDMNCDO.NestedTypes.get_Item(17);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EIJDILBKAGF GCFHIBAFOEN
			{
				get
				{
					return NLHNNJCHOMH;
				}
				set
				{
					NLHNNJCHOMH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint MCKHHCCDILN
			{
				get
				{
					return OKOCIEJJNBL;
				}
				set
				{
					OKOCIEJJNBL = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint FCFNMMLHOJA
			{
				get
				{
					return MPKIFDKKIGD;
				}
				set
				{
					MPKIFDKKIGD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint ALKMOFFIJPH
			{
				get
				{
					return NHILFDDCMEO;
				}
				set
				{
					NHILFDDCMEO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EGCIDEAKKJO Clone()
			{
				return new EGCIDEAKKJO(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as EGCIDEAKKJO);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (GCFHIBAFOEN != EIJDILBKAGF.InvestigationTypeNone)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)GCFHIBAFOEN);
				}
				if (MCKHHCCDILN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MCKHHCCDILN);
				}
				if (FCFNMMLHOJA != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FCFNMMLHOJA);
				}
				if (ALKMOFFIJPH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ALKMOFFIJPH);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EGCIDEAKKJO(EGCIDEAKKJO FAGMGGJEEDO)
				: this()
			{
				NLHNNJCHOMH = FAGMGGJEEDO.NLHNNJCHOMH;
				OKOCIEJJNBL = FAGMGGJEEDO.OKOCIEJJNBL;
				MPKIFDKKIGD = FAGMGGJEEDO.MPKIFDKKIGD;
				NHILFDDCMEO = FAGMGGJEEDO.NHILFDDCMEO;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (GCFHIBAFOEN != EIJDILBKAGF.InvestigationTypeNone)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)GCFHIBAFOEN);
				}
				if (MCKHHCCDILN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(MCKHHCCDILN);
				}
				if (FCFNMMLHOJA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(FCFNMMLHOJA);
				}
				if (ALKMOFFIJPH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(ALKMOFFIJPH);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(EGCIDEAKKJO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (GCFHIBAFOEN != FAGMGGJEEDO.GCFHIBAFOEN)
				{
					return false;
				}
				if (MCKHHCCDILN != FAGMGGJEEDO.MCKHHCCDILN)
				{
					return false;
				}
				if (FCFNMMLHOJA != FAGMGGJEEDO.FCFNMMLHOJA)
				{
					return false;
				}
				if (ALKMOFFIJPH != FAGMGGJEEDO.ALKMOFFIJPH)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EGCIDEAKKJO()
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
			public void MergeFrom(EGCIDEAKKJO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.GCFHIBAFOEN != EIJDILBKAGF.InvestigationTypeNone)
					{
						GCFHIBAFOEN = FAGMGGJEEDO.GCFHIBAFOEN;
					}
					if (FAGMGGJEEDO.MCKHHCCDILN != 0)
					{
						MCKHHCCDILN = FAGMGGJEEDO.MCKHHCCDILN;
					}
					if (FAGMGGJEEDO.FCFNMMLHOJA != 0)
					{
						FCFNMMLHOJA = FAGMGGJEEDO.FCFNMMLHOJA;
					}
					if (FAGMGGJEEDO.ALKMOFFIJPH != 0)
					{
						ALKMOFFIJPH = FAGMGGJEEDO.ALKMOFFIJPH;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (GCFHIBAFOEN != EIJDILBKAGF.InvestigationTypeNone)
				{
					num ^= GCFHIBAFOEN.GetHashCode();
				}
				if (MCKHHCCDILN != 0)
				{
					num ^= MCKHHCCDILN.GetHashCode();
				}
				if (FCFNMMLHOJA != 0)
				{
					num ^= FCFNMMLHOJA.GetHashCode();
				}
				if (ALKMOFFIJPH != 0)
				{
					num ^= ALKMOFFIJPH.GetHashCode();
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
						GCFHIBAFOEN = (EIJDILBKAGF)NJLELAOLJLP.ReadEnum();
						break;
					case 16u:
						MCKHHCCDILN = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						FCFNMMLHOJA = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						ALKMOFFIJPH = NJLELAOLJLP.ReadUInt32();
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
		}
	}

	private static readonly MessageParser<JMMDAPJDKHB> MMNJJHHIGGP = new MessageParser<JMMDAPJDKHB>(() => new JMMDAPJDKHB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AIKDFOJHJJN = 1;

	public const int JLFMKMNIMID = 2;

	public const int EFBJJCAFOGL = 3;

	public const int NPJFDFPDIEJ = 4;

	public const int PFCEBNBMEGI = 5;

	public const int LJBMDPJDAAL = 6;

	public const int PJJEEOLLFLD = 7;

	public const int GIHLBDCEHMN = 8;

	public const int FLNLALKOELO = 9;

	public const int IKKNODPLPBK = 10;

	public const int LNDJEFEBJJF = 11;

	public const int NPGMHFGCLDH = 12;

	public const int BIIJHCGJMDG = 13;

	public const int FECGMGOIEAB = 14;

	public const int DAPNAJBPBPK = 15;

	public const int BBAFHDPEHEB = 16;

	public const int HCADKAHBDOG = 17;

	public const int LJHAKHMHMJA = 18;

	private object ADCPJPLDBEE;

	private PFLGGCMENCC FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JMMDAPJDKHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFIHFKOCMFJ.AKCHFEHNNDP ONKJKOGDAEI
	{
		get
		{
			if (FMJKOJJGBMA != PFLGGCMENCC.UpActionPoint)
			{
				return null;
			}
			return (JFIHFKOCMFJ.AKCHFEHNNDP)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PFLGGCMENCC.UpActionPoint : PFLGGCMENCC.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFIHFKOCMFJ.GLCCCFHPAOB BMBFOLKNCJC
	{
		get
		{
			if (FMJKOJJGBMA != PFLGGCMENCC.UpGunGroup)
			{
				return null;
			}
			return (JFIHFKOCMFJ.GLCCCFHPAOB)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PFLGGCMENCC.UpGunGroup : PFLGGCMENCC.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFIHFKOCMFJ.BPNALJJHPND EELEHDBEBCD
	{
		get
		{
			if (FMJKOJJGBMA != PFLGGCMENCC.UpEnemyGroup)
			{
				return null;
			}
			return (JFIHFKOCMFJ.BPNALJJHPND)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PFLGGCMENCC.UpEnemyGroup : PFLGGCMENCC.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFIHFKOCMFJ.HBKNDAFIFDI MBMJANLJDPA
	{
		get
		{
			if (FMJKOJJGBMA != PFLGGCMENCC.UpMapNode)
			{
				return null;
			}
			return (JFIHFKOCMFJ.HBKNDAFIFDI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PFLGGCMENCC.UpMapNode : PFLGGCMENCC.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFIHFKOCMFJ.IDEMIINNBJD NAHNIEFAOGG
	{
		get
		{
			if (FMJKOJJGBMA != PFLGGCMENCC.EnemyCombat)
			{
				return null;
			}
			return (JFIHFKOCMFJ.IDEMIINNBJD)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PFLGGCMENCC.EnemyCombat : PFLGGCMENCC.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFIHFKOCMFJ.OAOOMEEGBGG BLNBGEJJDFL
	{
		get
		{
			if (FMJKOJJGBMA != PFLGGCMENCC.CombatResult)
			{
				return null;
			}
			return (JFIHFKOCMFJ.OAOOMEEGBGG)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PFLGGCMENCC.CombatResult : PFLGGCMENCC.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JFIHFKOCMFJ.MDKEHDKOBJP EEDPGDLHPBO
	{
		get
		{
			if (FMJKOJJGBMA != PFLGGCMENCC.UpTurn)
			{
				return null;
			}
			return (JFIHFKOCMFJ.MDKEHDKOBJP)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PFLGGCMENCC.UpTurn : PFLGGCMENCC.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFIHFKOCMFJ.LKBJMOPHDDM NNIGHPCCHOG
	{
		get
		{
			if (FMJKOJJGBMA != PFLGGCMENCC.PendingSettle)
			{
				return null;
			}
			return (JFIHFKOCMFJ.LKBJMOPHDDM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PFLGGCMENCC.PendingSettle : PFLGGCMENCC.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFIHFKOCMFJ.HNDNNCFGFMH GBABNIJDFKA
	{
		get
		{
			if (FMJKOJJGBMA != PFLGGCMENCC.PendingSelectEvent)
			{
				return null;
			}
			return (JFIHFKOCMFJ.HNDNNCFGFMH)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PFLGGCMENCC.PendingSelectEvent : PFLGGCMENCC.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFIHFKOCMFJ.IMAJILMEPKJ EMDPBBFDOMA
	{
		get
		{
			if (FMJKOJJGBMA != PFLGGCMENCC.UpCollect)
			{
				return null;
			}
			return (JFIHFKOCMFJ.IMAJILMEPKJ)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PFLGGCMENCC.UpCollect : PFLGGCMENCC.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JFIHFKOCMFJ.JANJFDEJFJC GLOMHELOJDN
	{
		get
		{
			if (FMJKOJJGBMA != PFLGGCMENCC.CollectSettle)
			{
				return null;
			}
			return (JFIHFKOCMFJ.JANJFDEJFJC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PFLGGCMENCC.CollectSettle : PFLGGCMENCC.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JFIHFKOCMFJ.KDGBEJLFGIP COHECGICIOO
	{
		get
		{
			if (FMJKOJJGBMA != PFLGGCMENCC.EnemyNextPosition)
			{
				return null;
			}
			return (JFIHFKOCMFJ.KDGBEJLFGIP)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PFLGGCMENCC.EnemyNextPosition : PFLGGCMENCC.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFIHFKOCMFJ.FAHIDEEPOJM IDJACAKHHKE
	{
		get
		{
			if (FMJKOJJGBMA != PFLGGCMENCC.SpawnReinforce)
			{
				return null;
			}
			return (JFIHFKOCMFJ.FAHIDEEPOJM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PFLGGCMENCC.SpawnReinforce : PFLGGCMENCC.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFIHFKOCMFJ.DGCAPPEDDMB ACJKPPLJNPD
	{
		get
		{
			if (FMJKOJJGBMA != PFLGGCMENCC.UpSuppression)
			{
				return null;
			}
			return (JFIHFKOCMFJ.DGCAPPEDDMB)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PFLGGCMENCC.UpSuppression : PFLGGCMENCC.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JFIHFKOCMFJ.BAIHJJNNODO EEHINBEOICA
	{
		get
		{
			if (FMJKOJJGBMA != PFLGGCMENCC.TakeBackInfo)
			{
				return null;
			}
			return (JFIHFKOCMFJ.BAIHJJNNODO)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PFLGGCMENCC.TakeBackInfo : PFLGGCMENCC.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JFIHFKOCMFJ.JADCPOEDICP AICNEFPEGDD
	{
		get
		{
			if (FMJKOJJGBMA != PFLGGCMENCC.TakeBackPreview)
			{
				return null;
			}
			return (JFIHFKOCMFJ.JADCPOEDICP)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PFLGGCMENCC.TakeBackPreview : PFLGGCMENCC.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFIHFKOCMFJ.ANEJELBEAGN CDKEMMMPMCH
	{
		get
		{
			if (FMJKOJJGBMA != PFLGGCMENCC.TakeBackList)
			{
				return null;
			}
			return (JFIHFKOCMFJ.ANEJELBEAGN)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PFLGGCMENCC.TakeBackList : PFLGGCMENCC.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JFIHFKOCMFJ.EGCIDEAKKJO GBKFAFCIBLO
	{
		get
		{
			if (FMJKOJJGBMA != PFLGGCMENCC.UpInvestigationPoint)
			{
				return null;
			}
			return (JFIHFKOCMFJ.EGCIDEAKKJO)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? PFLGGCMENCC.UpInvestigationPoint : PFLGGCMENCC.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PFLGGCMENCC OCBKOKIHDOB => FMJKOJJGBMA;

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
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JMMDAPJDKHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(ONKJKOGDAEI, FAGMGGJEEDO.ONKJKOGDAEI))
		{
			return false;
		}
		if (!object.Equals(BMBFOLKNCJC, FAGMGGJEEDO.BMBFOLKNCJC))
		{
			return false;
		}
		if (!object.Equals(EELEHDBEBCD, FAGMGGJEEDO.EELEHDBEBCD))
		{
			return false;
		}
		if (!object.Equals(MBMJANLJDPA, FAGMGGJEEDO.MBMJANLJDPA))
		{
			return false;
		}
		if (!object.Equals(NAHNIEFAOGG, FAGMGGJEEDO.NAHNIEFAOGG))
		{
			return false;
		}
		if (!object.Equals(BLNBGEJJDFL, FAGMGGJEEDO.BLNBGEJJDFL))
		{
			return false;
		}
		if (!object.Equals(EEDPGDLHPBO, FAGMGGJEEDO.EEDPGDLHPBO))
		{
			return false;
		}
		if (!object.Equals(NNIGHPCCHOG, FAGMGGJEEDO.NNIGHPCCHOG))
		{
			return false;
		}
		if (!object.Equals(GBABNIJDFKA, FAGMGGJEEDO.GBABNIJDFKA))
		{
			return false;
		}
		if (!object.Equals(EMDPBBFDOMA, FAGMGGJEEDO.EMDPBBFDOMA))
		{
			return false;
		}
		if (!object.Equals(GLOMHELOJDN, FAGMGGJEEDO.GLOMHELOJDN))
		{
			return false;
		}
		if (!object.Equals(COHECGICIOO, FAGMGGJEEDO.COHECGICIOO))
		{
			return false;
		}
		if (!object.Equals(IDJACAKHHKE, FAGMGGJEEDO.IDJACAKHHKE))
		{
			return false;
		}
		if (!object.Equals(ACJKPPLJNPD, FAGMGGJEEDO.ACJKPPLJNPD))
		{
			return false;
		}
		if (!object.Equals(EEHINBEOICA, FAGMGGJEEDO.EEHINBEOICA))
		{
			return false;
		}
		if (!object.Equals(AICNEFPEGDD, FAGMGGJEEDO.AICNEFPEGDD))
		{
			return false;
		}
		if (!object.Equals(CDKEMMMPMCH, FAGMGGJEEDO.CDKEMMMPMCH))
		{
			return false;
		}
		if (!object.Equals(GBKFAFCIBLO, FAGMGGJEEDO.GBKFAFCIBLO))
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JMMDAPJDKHB);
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
			case 10u:
			{
				JFIHFKOCMFJ.AKCHFEHNNDP aKCHFEHNNDP = new JFIHFKOCMFJ.AKCHFEHNNDP();
				if (FMJKOJJGBMA == PFLGGCMENCC.UpActionPoint)
				{
					aKCHFEHNNDP.MergeFrom(ONKJKOGDAEI);
				}
				NJLELAOLJLP.ReadMessage(aKCHFEHNNDP);
				ONKJKOGDAEI = aKCHFEHNNDP;
				break;
			}
			case 18u:
			{
				JFIHFKOCMFJ.GLCCCFHPAOB gLCCCFHPAOB = new JFIHFKOCMFJ.GLCCCFHPAOB();
				if (FMJKOJJGBMA == PFLGGCMENCC.UpGunGroup)
				{
					gLCCCFHPAOB.MergeFrom(BMBFOLKNCJC);
				}
				NJLELAOLJLP.ReadMessage(gLCCCFHPAOB);
				BMBFOLKNCJC = gLCCCFHPAOB;
				break;
			}
			case 26u:
			{
				JFIHFKOCMFJ.BPNALJJHPND bPNALJJHPND = new JFIHFKOCMFJ.BPNALJJHPND();
				if (FMJKOJJGBMA == PFLGGCMENCC.UpEnemyGroup)
				{
					bPNALJJHPND.MergeFrom(EELEHDBEBCD);
				}
				NJLELAOLJLP.ReadMessage(bPNALJJHPND);
				EELEHDBEBCD = bPNALJJHPND;
				break;
			}
			case 34u:
			{
				JFIHFKOCMFJ.HBKNDAFIFDI hBKNDAFIFDI = new JFIHFKOCMFJ.HBKNDAFIFDI();
				if (FMJKOJJGBMA == PFLGGCMENCC.UpMapNode)
				{
					hBKNDAFIFDI.MergeFrom(MBMJANLJDPA);
				}
				NJLELAOLJLP.ReadMessage(hBKNDAFIFDI);
				MBMJANLJDPA = hBKNDAFIFDI;
				break;
			}
			case 42u:
			{
				JFIHFKOCMFJ.IDEMIINNBJD iDEMIINNBJD = new JFIHFKOCMFJ.IDEMIINNBJD();
				if (FMJKOJJGBMA == PFLGGCMENCC.EnemyCombat)
				{
					iDEMIINNBJD.MergeFrom(NAHNIEFAOGG);
				}
				NJLELAOLJLP.ReadMessage(iDEMIINNBJD);
				NAHNIEFAOGG = iDEMIINNBJD;
				break;
			}
			case 50u:
			{
				JFIHFKOCMFJ.OAOOMEEGBGG oAOOMEEGBGG = new JFIHFKOCMFJ.OAOOMEEGBGG();
				if (FMJKOJJGBMA == PFLGGCMENCC.CombatResult)
				{
					oAOOMEEGBGG.MergeFrom(BLNBGEJJDFL);
				}
				NJLELAOLJLP.ReadMessage(oAOOMEEGBGG);
				BLNBGEJJDFL = oAOOMEEGBGG;
				break;
			}
			case 58u:
			{
				JFIHFKOCMFJ.MDKEHDKOBJP mDKEHDKOBJP = new JFIHFKOCMFJ.MDKEHDKOBJP();
				if (FMJKOJJGBMA == PFLGGCMENCC.UpTurn)
				{
					mDKEHDKOBJP.MergeFrom(EEDPGDLHPBO);
				}
				NJLELAOLJLP.ReadMessage(mDKEHDKOBJP);
				EEDPGDLHPBO = mDKEHDKOBJP;
				break;
			}
			case 66u:
			{
				JFIHFKOCMFJ.LKBJMOPHDDM lKBJMOPHDDM = new JFIHFKOCMFJ.LKBJMOPHDDM();
				if (FMJKOJJGBMA == PFLGGCMENCC.PendingSettle)
				{
					lKBJMOPHDDM.MergeFrom(NNIGHPCCHOG);
				}
				NJLELAOLJLP.ReadMessage(lKBJMOPHDDM);
				NNIGHPCCHOG = lKBJMOPHDDM;
				break;
			}
			case 74u:
			{
				JFIHFKOCMFJ.HNDNNCFGFMH hNDNNCFGFMH = new JFIHFKOCMFJ.HNDNNCFGFMH();
				if (FMJKOJJGBMA == PFLGGCMENCC.PendingSelectEvent)
				{
					hNDNNCFGFMH.MergeFrom(GBABNIJDFKA);
				}
				NJLELAOLJLP.ReadMessage(hNDNNCFGFMH);
				GBABNIJDFKA = hNDNNCFGFMH;
				break;
			}
			case 82u:
			{
				JFIHFKOCMFJ.IMAJILMEPKJ iMAJILMEPKJ = new JFIHFKOCMFJ.IMAJILMEPKJ();
				if (FMJKOJJGBMA == PFLGGCMENCC.UpCollect)
				{
					iMAJILMEPKJ.MergeFrom(EMDPBBFDOMA);
				}
				NJLELAOLJLP.ReadMessage(iMAJILMEPKJ);
				EMDPBBFDOMA = iMAJILMEPKJ;
				break;
			}
			case 90u:
			{
				JFIHFKOCMFJ.JANJFDEJFJC jANJFDEJFJC = new JFIHFKOCMFJ.JANJFDEJFJC();
				if (FMJKOJJGBMA == PFLGGCMENCC.CollectSettle)
				{
					jANJFDEJFJC.MergeFrom(GLOMHELOJDN);
				}
				NJLELAOLJLP.ReadMessage(jANJFDEJFJC);
				GLOMHELOJDN = jANJFDEJFJC;
				break;
			}
			case 98u:
			{
				JFIHFKOCMFJ.KDGBEJLFGIP kDGBEJLFGIP = new JFIHFKOCMFJ.KDGBEJLFGIP();
				if (FMJKOJJGBMA == PFLGGCMENCC.EnemyNextPosition)
				{
					kDGBEJLFGIP.MergeFrom(COHECGICIOO);
				}
				NJLELAOLJLP.ReadMessage(kDGBEJLFGIP);
				COHECGICIOO = kDGBEJLFGIP;
				break;
			}
			case 106u:
			{
				JFIHFKOCMFJ.FAHIDEEPOJM fAHIDEEPOJM = new JFIHFKOCMFJ.FAHIDEEPOJM();
				if (FMJKOJJGBMA == PFLGGCMENCC.SpawnReinforce)
				{
					fAHIDEEPOJM.MergeFrom(IDJACAKHHKE);
				}
				NJLELAOLJLP.ReadMessage(fAHIDEEPOJM);
				IDJACAKHHKE = fAHIDEEPOJM;
				break;
			}
			case 114u:
			{
				JFIHFKOCMFJ.DGCAPPEDDMB dGCAPPEDDMB = new JFIHFKOCMFJ.DGCAPPEDDMB();
				if (FMJKOJJGBMA == PFLGGCMENCC.UpSuppression)
				{
					dGCAPPEDDMB.MergeFrom(ACJKPPLJNPD);
				}
				NJLELAOLJLP.ReadMessage(dGCAPPEDDMB);
				ACJKPPLJNPD = dGCAPPEDDMB;
				break;
			}
			case 122u:
			{
				JFIHFKOCMFJ.BAIHJJNNODO bAIHJJNNODO = new JFIHFKOCMFJ.BAIHJJNNODO();
				if (FMJKOJJGBMA == PFLGGCMENCC.TakeBackInfo)
				{
					bAIHJJNNODO.MergeFrom(EEHINBEOICA);
				}
				NJLELAOLJLP.ReadMessage(bAIHJJNNODO);
				EEHINBEOICA = bAIHJJNNODO;
				break;
			}
			case 130u:
			{
				JFIHFKOCMFJ.JADCPOEDICP jADCPOEDICP = new JFIHFKOCMFJ.JADCPOEDICP();
				if (FMJKOJJGBMA == PFLGGCMENCC.TakeBackPreview)
				{
					jADCPOEDICP.MergeFrom(AICNEFPEGDD);
				}
				NJLELAOLJLP.ReadMessage(jADCPOEDICP);
				AICNEFPEGDD = jADCPOEDICP;
				break;
			}
			case 138u:
			{
				JFIHFKOCMFJ.ANEJELBEAGN aNEJELBEAGN = new JFIHFKOCMFJ.ANEJELBEAGN();
				if (FMJKOJJGBMA == PFLGGCMENCC.TakeBackList)
				{
					aNEJELBEAGN.MergeFrom(CDKEMMMPMCH);
				}
				NJLELAOLJLP.ReadMessage(aNEJELBEAGN);
				CDKEMMMPMCH = aNEJELBEAGN;
				break;
			}
			case 146u:
			{
				JFIHFKOCMFJ.EGCIDEAKKJO eGCIDEAKKJO = new JFIHFKOCMFJ.EGCIDEAKKJO();
				if (FMJKOJJGBMA == PFLGGCMENCC.UpInvestigationPoint)
				{
					eGCIDEAKKJO.MergeFrom(GBKFAFCIBLO);
				}
				NJLELAOLJLP.ReadMessage(eGCIDEAKKJO);
				GBKFAFCIBLO = eGCIDEAKKJO;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FMJKOJJGBMA == PFLGGCMENCC.UpActionPoint)
		{
			num ^= ONKJKOGDAEI.GetHashCode();
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpGunGroup)
		{
			num ^= BMBFOLKNCJC.GetHashCode();
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpEnemyGroup)
		{
			num ^= EELEHDBEBCD.GetHashCode();
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpMapNode)
		{
			num ^= MBMJANLJDPA.GetHashCode();
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.EnemyCombat)
		{
			num ^= NAHNIEFAOGG.GetHashCode();
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.CombatResult)
		{
			num ^= BLNBGEJJDFL.GetHashCode();
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpTurn)
		{
			num ^= EEDPGDLHPBO.GetHashCode();
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.PendingSettle)
		{
			num ^= NNIGHPCCHOG.GetHashCode();
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.PendingSelectEvent)
		{
			num ^= GBABNIJDFKA.GetHashCode();
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpCollect)
		{
			num ^= EMDPBBFDOMA.GetHashCode();
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.CollectSettle)
		{
			num ^= GLOMHELOJDN.GetHashCode();
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.EnemyNextPosition)
		{
			num ^= COHECGICIOO.GetHashCode();
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.SpawnReinforce)
		{
			num ^= IDJACAKHHKE.GetHashCode();
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpSuppression)
		{
			num ^= ACJKPPLJNPD.GetHashCode();
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.TakeBackInfo)
		{
			num ^= EEHINBEOICA.GetHashCode();
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.TakeBackPreview)
		{
			num ^= AICNEFPEGDD.GetHashCode();
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.TakeBackList)
		{
			num ^= CDKEMMMPMCH.GetHashCode();
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpInvestigationPoint)
		{
			num ^= GBKFAFCIBLO.GetHashCode();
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
	public JMMDAPJDKHB(JMMDAPJDKHB FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case PFLGGCMENCC.UpActionPoint:
			ONKJKOGDAEI = FAGMGGJEEDO.ONKJKOGDAEI.Clone();
			break;
		case PFLGGCMENCC.UpGunGroup:
			BMBFOLKNCJC = FAGMGGJEEDO.BMBFOLKNCJC.Clone();
			break;
		case PFLGGCMENCC.UpEnemyGroup:
			EELEHDBEBCD = FAGMGGJEEDO.EELEHDBEBCD.Clone();
			break;
		case PFLGGCMENCC.UpMapNode:
			MBMJANLJDPA = FAGMGGJEEDO.MBMJANLJDPA.Clone();
			break;
		case PFLGGCMENCC.EnemyCombat:
			NAHNIEFAOGG = FAGMGGJEEDO.NAHNIEFAOGG.Clone();
			break;
		case PFLGGCMENCC.CombatResult:
			BLNBGEJJDFL = FAGMGGJEEDO.BLNBGEJJDFL.Clone();
			break;
		case PFLGGCMENCC.UpTurn:
			EEDPGDLHPBO = FAGMGGJEEDO.EEDPGDLHPBO.Clone();
			break;
		case PFLGGCMENCC.PendingSettle:
			NNIGHPCCHOG = FAGMGGJEEDO.NNIGHPCCHOG.Clone();
			break;
		case PFLGGCMENCC.PendingSelectEvent:
			GBABNIJDFKA = FAGMGGJEEDO.GBABNIJDFKA.Clone();
			break;
		case PFLGGCMENCC.UpCollect:
			EMDPBBFDOMA = FAGMGGJEEDO.EMDPBBFDOMA.Clone();
			break;
		case PFLGGCMENCC.CollectSettle:
			GLOMHELOJDN = FAGMGGJEEDO.GLOMHELOJDN.Clone();
			break;
		case PFLGGCMENCC.EnemyNextPosition:
			COHECGICIOO = FAGMGGJEEDO.COHECGICIOO.Clone();
			break;
		case PFLGGCMENCC.SpawnReinforce:
			IDJACAKHHKE = FAGMGGJEEDO.IDJACAKHHKE.Clone();
			break;
		case PFLGGCMENCC.UpSuppression:
			ACJKPPLJNPD = FAGMGGJEEDO.ACJKPPLJNPD.Clone();
			break;
		case PFLGGCMENCC.TakeBackInfo:
			EEHINBEOICA = FAGMGGJEEDO.EEHINBEOICA.Clone();
			break;
		case PFLGGCMENCC.TakeBackPreview:
			AICNEFPEGDD = FAGMGGJEEDO.AICNEFPEGDD.Clone();
			break;
		case PFLGGCMENCC.TakeBackList:
			CDKEMMMPMCH = FAGMGGJEEDO.CDKEMMMPMCH.Clone();
			break;
		case PFLGGCMENCC.UpInvestigationPoint:
			GBKFAFCIBLO = FAGMGGJEEDO.GBKFAFCIBLO.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FMJKOJJGBMA == PFLGGCMENCC.UpActionPoint)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(ONKJKOGDAEI);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpGunGroup)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BMBFOLKNCJC);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpEnemyGroup)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(EELEHDBEBCD);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpMapNode)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MBMJANLJDPA);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.EnemyCombat)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(NAHNIEFAOGG);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.CombatResult)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(BLNBGEJJDFL);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpTurn)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(EEDPGDLHPBO);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.PendingSettle)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(NNIGHPCCHOG);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.PendingSelectEvent)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(GBABNIJDFKA);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpCollect)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(EMDPBBFDOMA);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.CollectSettle)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(GLOMHELOJDN);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.EnemyNextPosition)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(COHECGICIOO);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.SpawnReinforce)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(IDJACAKHHKE);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpSuppression)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(ACJKPPLJNPD);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.TakeBackInfo)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(EEHINBEOICA);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.TakeBackPreview)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteMessage(AICNEFPEGDD);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.TakeBackList)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteMessage(CDKEMMMPMCH);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpInvestigationPoint)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteMessage(GBKFAFCIBLO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public JMMDAPJDKHB Clone()
	{
		return new JMMDAPJDKHB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMMDAPJDKHB()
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
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = PFLGGCMENCC.None;
		ADCPJPLDBEE = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FMJKOJJGBMA == PFLGGCMENCC.UpActionPoint)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ONKJKOGDAEI);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpGunGroup)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BMBFOLKNCJC);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpEnemyGroup)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EELEHDBEBCD);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpMapNode)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MBMJANLJDPA);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.EnemyCombat)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NAHNIEFAOGG);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.CombatResult)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BLNBGEJJDFL);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpTurn)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EEDPGDLHPBO);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.PendingSettle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NNIGHPCCHOG);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.PendingSelectEvent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GBABNIJDFKA);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpCollect)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EMDPBBFDOMA);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.CollectSettle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GLOMHELOJDN);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.EnemyNextPosition)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(COHECGICIOO);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.SpawnReinforce)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IDJACAKHHKE);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpSuppression)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ACJKPPLJNPD);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.TakeBackInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EEHINBEOICA);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.TakeBackPreview)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AICNEFPEGDD);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.TakeBackList)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CDKEMMMPMCH);
		}
		if (FMJKOJJGBMA == PFLGGCMENCC.UpInvestigationPoint)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GBKFAFCIBLO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JMMDAPJDKHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case PFLGGCMENCC.UpActionPoint:
			if (ONKJKOGDAEI == null)
			{
				ONKJKOGDAEI = new JFIHFKOCMFJ.AKCHFEHNNDP();
			}
			ONKJKOGDAEI.MergeFrom(FAGMGGJEEDO.ONKJKOGDAEI);
			break;
		case PFLGGCMENCC.UpGunGroup:
			if (BMBFOLKNCJC == null)
			{
				BMBFOLKNCJC = new JFIHFKOCMFJ.GLCCCFHPAOB();
			}
			BMBFOLKNCJC.MergeFrom(FAGMGGJEEDO.BMBFOLKNCJC);
			break;
		case PFLGGCMENCC.UpEnemyGroup:
			if (EELEHDBEBCD == null)
			{
				EELEHDBEBCD = new JFIHFKOCMFJ.BPNALJJHPND();
			}
			EELEHDBEBCD.MergeFrom(FAGMGGJEEDO.EELEHDBEBCD);
			break;
		case PFLGGCMENCC.UpMapNode:
			if (MBMJANLJDPA == null)
			{
				MBMJANLJDPA = new JFIHFKOCMFJ.HBKNDAFIFDI();
			}
			MBMJANLJDPA.MergeFrom(FAGMGGJEEDO.MBMJANLJDPA);
			break;
		case PFLGGCMENCC.EnemyCombat:
			if (NAHNIEFAOGG == null)
			{
				NAHNIEFAOGG = new JFIHFKOCMFJ.IDEMIINNBJD();
			}
			NAHNIEFAOGG.MergeFrom(FAGMGGJEEDO.NAHNIEFAOGG);
			break;
		case PFLGGCMENCC.CombatResult:
			if (BLNBGEJJDFL == null)
			{
				BLNBGEJJDFL = new JFIHFKOCMFJ.OAOOMEEGBGG();
			}
			BLNBGEJJDFL.MergeFrom(FAGMGGJEEDO.BLNBGEJJDFL);
			break;
		case PFLGGCMENCC.UpTurn:
			if (EEDPGDLHPBO == null)
			{
				EEDPGDLHPBO = new JFIHFKOCMFJ.MDKEHDKOBJP();
			}
			EEDPGDLHPBO.MergeFrom(FAGMGGJEEDO.EEDPGDLHPBO);
			break;
		case PFLGGCMENCC.PendingSettle:
			if (NNIGHPCCHOG == null)
			{
				NNIGHPCCHOG = new JFIHFKOCMFJ.LKBJMOPHDDM();
			}
			NNIGHPCCHOG.MergeFrom(FAGMGGJEEDO.NNIGHPCCHOG);
			break;
		case PFLGGCMENCC.PendingSelectEvent:
			if (GBABNIJDFKA == null)
			{
				GBABNIJDFKA = new JFIHFKOCMFJ.HNDNNCFGFMH();
			}
			GBABNIJDFKA.MergeFrom(FAGMGGJEEDO.GBABNIJDFKA);
			break;
		case PFLGGCMENCC.UpCollect:
			if (EMDPBBFDOMA == null)
			{
				EMDPBBFDOMA = new JFIHFKOCMFJ.IMAJILMEPKJ();
			}
			EMDPBBFDOMA.MergeFrom(FAGMGGJEEDO.EMDPBBFDOMA);
			break;
		case PFLGGCMENCC.CollectSettle:
			if (GLOMHELOJDN == null)
			{
				GLOMHELOJDN = new JFIHFKOCMFJ.JANJFDEJFJC();
			}
			GLOMHELOJDN.MergeFrom(FAGMGGJEEDO.GLOMHELOJDN);
			break;
		case PFLGGCMENCC.EnemyNextPosition:
			if (COHECGICIOO == null)
			{
				COHECGICIOO = new JFIHFKOCMFJ.KDGBEJLFGIP();
			}
			COHECGICIOO.MergeFrom(FAGMGGJEEDO.COHECGICIOO);
			break;
		case PFLGGCMENCC.SpawnReinforce:
			if (IDJACAKHHKE == null)
			{
				IDJACAKHHKE = new JFIHFKOCMFJ.FAHIDEEPOJM();
			}
			IDJACAKHHKE.MergeFrom(FAGMGGJEEDO.IDJACAKHHKE);
			break;
		case PFLGGCMENCC.UpSuppression:
			if (ACJKPPLJNPD == null)
			{
				ACJKPPLJNPD = new JFIHFKOCMFJ.DGCAPPEDDMB();
			}
			ACJKPPLJNPD.MergeFrom(FAGMGGJEEDO.ACJKPPLJNPD);
			break;
		case PFLGGCMENCC.TakeBackInfo:
			if (EEHINBEOICA == null)
			{
				EEHINBEOICA = new JFIHFKOCMFJ.BAIHJJNNODO();
			}
			EEHINBEOICA.MergeFrom(FAGMGGJEEDO.EEHINBEOICA);
			break;
		case PFLGGCMENCC.TakeBackPreview:
			if (AICNEFPEGDD == null)
			{
				AICNEFPEGDD = new JFIHFKOCMFJ.JADCPOEDICP();
			}
			AICNEFPEGDD.MergeFrom(FAGMGGJEEDO.AICNEFPEGDD);
			break;
		case PFLGGCMENCC.TakeBackList:
			if (CDKEMMMPMCH == null)
			{
				CDKEMMMPMCH = new JFIHFKOCMFJ.ANEJELBEAGN();
			}
			CDKEMMMPMCH.MergeFrom(FAGMGGJEEDO.CDKEMMMPMCH);
			break;
		case PFLGGCMENCC.UpInvestigationPoint:
			if (GBKFAFCIBLO == null)
			{
				GBKFAFCIBLO = new JFIHFKOCMFJ.EGCIDEAKKJO();
			}
			GBKFAFCIBLO.MergeFrom(FAGMGGJEEDO.GBKFAFCIBLO);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
