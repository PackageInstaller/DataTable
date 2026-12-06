using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JBMCOJOIJKO : IMessage<JBMCOJOIJKO>, IMessage, IEquatable<JBMCOJOIJKO>, IDeepCloneable<JBMCOJOIJKO>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class FNFAPNNDOMG
	{
		public enum MEICBKILDEM
		{
			[OriginalName("DiceTypeNormal")]
			Normal,
			[OriginalName("DiceTypeControl")]
			Control,
			[OriginalName("DiceTypeDouble")]
			Double,
			[OriginalName("DiceTypeMax")]
			Max
		}

		public enum JKOAHACPEJO
		{
			[OriginalName("RichManGridType_None")]
			RichManGridTypeNone = 0,
			[OriginalName("RichManGridType_Normal")]
			RichManGridTypeNormal = 2,
			[OriginalName("RichManGridType_MiniGame")]
			RichManGridTypeMiniGame = 5,
			[OriginalName("RichManGridType_Random")]
			RichManGridTypeRandom = 6,
			[OriginalName("RichManGridType_BuildingDeploy")]
			RichManGridTypeBuildingDeploy = 8,
			[OriginalName("RichManGridType_Loot")]
			RichManGridTypeLoot = 9,
			[OriginalName("RichManGridType_Shop")]
			RichManGridTypeShop = 10,
			[OriginalName("RichManGridType_Build")]
			RichManGridTypeBuild = 11,
			[OriginalName("RichManGridType_PassTrans")]
			RichManGridTypePassTrans = 12,
			[OriginalName("RichManGridType_StopTrans")]
			RichManGridTypeStopTrans = 13
		}

		public enum NKCNIPAAMLC
		{
			[OriginalName("ErrNone")]
			ErrNone = 0,
			[OriginalName("ErrCmdNil")]
			ErrCmdNil = 1,
			[OriginalName("ErrDiceTypeInvalid")]
			ErrDiceTypeInvalid = 2,
			[OriginalName("ErrCardIdInvalid")]
			ErrCardIdInvalid = 3,
			[OriginalName("ErrCardIndexInvalid")]
			ErrCardIndexInvalid = 4,
			[OriginalName("ErrOpEventNotMatch")]
			ErrOpEventNotMatch = 5,
			[OriginalName("ErrGoodIndexInvalid")]
			ErrGoodIndexInvalid = 6,
			[OriginalName("ErrTableInvalid")]
			ErrTableInvalid = 7,
			[OriginalName("ErrDiceNumNotEnough")]
			ErrDiceNumNotEnough = 8,
			[OriginalName("ErrMoveAlreadyStart")]
			ErrMoveAlreadyStart = 9,
			[OriginalName("ErrLandLevelMax")]
			ErrLandLevelMax = 10,
			[OriginalName("ErrGoldNotEnough")]
			ErrGoldNotEnough = 11,
			[OriginalName("ErrRefreshNumNotEnough")]
			ErrRefreshNumNotEnough = 12,
			[OriginalName("ErrGoodBought")]
			ErrGoodBought = 14,
			[OriginalName("ErrGameFinish")]
			ErrGameFinish = 15,
			[OriginalName("ErrBuildingIdInvalid")]
			ErrBuildingIdInvalid = 16,
			[OriginalName("ErrBuildingIdDuplicate")]
			ErrBuildingIdDuplicate = 17,
			[OriginalName("ErrScoreNotEnough")]
			ErrScoreNotEnough = 18,
			[OriginalName("ErrServerInternalFailed")]
			ErrServerInternalFailed = 19,
			[OriginalName("ErrPawnNotExist")]
			ErrPawnNotExist = 20,
			[OriginalName("ErrOpLootSelf")]
			ErrOpLootSelf = 21
		}

		public enum PMBOGKDFDJP
		{
			[OriginalName("None")]
			None = 0,
			[OriginalName("Shop")]
			Shop = 2,
			[OriginalName("MiniGame_FlipCard")]
			MiniGameFlipCard = 4,
			[OriginalName("MiniGame_Slot")]
			MiniGameSlot = 5,
			[OriginalName("Loot")]
			Loot = 10,
			[OriginalName("Building")]
			Building = 11,
			[OriginalName("Transport")]
			Transport = 12
		}

		public enum IKIMEJJMKFK
		{
			[OriginalName("BuildTypeNone")]
			None,
			[OriginalName("BuildTypeBuild")]
			Build,
			[OriginalName("BuildTypeBuy")]
			Buy,
			[OriginalName("BuildTypeRebuild")]
			Rebuild
		}

		public enum HNNFJDEABKH
		{
			[OriginalName("HideMoveTypeNone")]
			None,
			[OriginalName("HideMoveTypeIn")]
			In,
			[OriginalName("HideMoveTypeOut")]
			Out
		}

		public enum HPLKLNGOJLN
		{
			[OriginalName("HideMapLabelNone")]
			None,
			[OriginalName("HideMapLabelStart")]
			Start,
			[OriginalName("HideMapLabelEnd")]
			End
		}

		public sealed class JHLJCPOOGKM : IMessage<JHLJCPOOGKM>, IMessage, IEquatable<JHLJCPOOGKM>, IDeepCloneable<JHLJCPOOGKM>, IBufferMessage
		{
			private static readonly MessageParser<JHLJCPOOGKM> MMNJJHHIGGP = new MessageParser<JHLJCPOOGKM>(() => new JHLJCPOOGKM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LLLJPIKJAPN = 1;

			private static readonly MapField<uint, JEJDMMBLKFK>.Codec IFEHCLBJFOL = new MapField<uint, JEJDMMBLKFK>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JEJDMMBLKFK.IDHIIDONIOL), 10u);

			private readonly MapField<uint, JEJDMMBLKFK> PGNJGJFNECM = new MapField<uint, JEJDMMBLKFK>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<JHLJCPOOGKM> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, JEJDMMBLKFK> NAFMLNDGLNP => PGNJGJFNECM;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				PGNJGJFNECM.WriteTo(ref PIDKCNDGKEF, IFEHCLBJFOL);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JHLJCPOOGKM);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(JHLJCPOOGKM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					PGNJGJFNECM.Add(FAGMGGJEEDO.PGNJGJFNECM);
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
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						PGNJGJFNECM.AddEntriesFrom(ref NJLELAOLJLP, IFEHCLBJFOL);
					}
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
			public JHLJCPOOGKM Clone()
			{
				return new JHLJCPOOGKM(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += PGNJGJFNECM.CalculateSize(IFEHCLBJFOL);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JHLJCPOOGKM(JHLJCPOOGKM FAGMGGJEEDO)
				: this()
			{
				PGNJGJFNECM = FAGMGGJEEDO.PGNJGJFNECM.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(JHLJCPOOGKM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!NAFMLNDGLNP.Equals(FAGMGGJEEDO.NAFMLNDGLNP))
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
				num ^= NAFMLNDGLNP.GetHashCode();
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
			public JHLJCPOOGKM()
			{
			}
		}

		public sealed class JEJDMMBLKFK : IMessage<JEJDMMBLKFK>, IMessage, IEquatable<JEJDMMBLKFK>, IDeepCloneable<JEJDMMBLKFK>, IBufferMessage
		{
			private static readonly MessageParser<JEJDMMBLKFK> MMNJJHHIGGP = new MessageParser<JEJDMMBLKFK>(() => new JEJDMMBLKFK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LKMFBFFEDAK = 1;

			private uint JIBLHLBHOCC;

			public const int MKGEMJOFJCO = 2;

			private int EIDNBGPJECN;

			public const int LEBGMIDHPCK = 3;

			private bool KJDAGIOCGEO;

			public const int AOJPCNJOHIN = 4;

			private int BHFDICKFBIN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JEJDMMBLKFK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint GICFPAGICGE
			{
				get
				{
					return JIBLHLBHOCC;
				}
				set
				{
					JIBLHLBHOCC = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int NFDFIGIEGLN
			{
				get
				{
					return EIDNBGPJECN;
				}
				set
				{
					EIDNBGPJECN = value;
				}
			}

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
			public int KAEOMAPOFJA
			{
				get
				{
					return BHFDICKFBIN;
				}
				set
				{
					BHFDICKFBIN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(JEJDMMBLKFK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.GICFPAGICGE != 0)
					{
						GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
					}
					if (FAGMGGJEEDO.NFDFIGIEGLN != 0)
					{
						NFDFIGIEGLN = FAGMGGJEEDO.NFDFIGIEGLN;
					}
					if (FAGMGGJEEDO.DEKFDKHELHK)
					{
						DEKFDKHELHK = FAGMGGJEEDO.DEKFDKHELHK;
					}
					if (FAGMGGJEEDO.KAEOMAPOFJA != 0)
					{
						KAEOMAPOFJA = FAGMGGJEEDO.KAEOMAPOFJA;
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
				if (GICFPAGICGE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
				}
				if (NFDFIGIEGLN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(NFDFIGIEGLN);
				}
				if (DEKFDKHELHK)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteBool(DEKFDKHELHK);
				}
				if (KAEOMAPOFJA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteInt32(KAEOMAPOFJA);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JEJDMMBLKFK()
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
						GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						NFDFIGIEGLN = NJLELAOLJLP.ReadInt32();
						break;
					case 24u:
						DEKFDKHELHK = NJLELAOLJLP.ReadBool();
						break;
					case 32u:
						KAEOMAPOFJA = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JEJDMMBLKFK Clone()
			{
				return new JEJDMMBLKFK(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (GICFPAGICGE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
				}
				if (NFDFIGIEGLN != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(NFDFIGIEGLN);
				}
				if (DEKFDKHELHK)
				{
					num += 2;
				}
				if (KAEOMAPOFJA != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(KAEOMAPOFJA);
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
			public JEJDMMBLKFK(JEJDMMBLKFK FAGMGGJEEDO)
				: this()
			{
				JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
				EIDNBGPJECN = FAGMGGJEEDO.EIDNBGPJECN;
				KJDAGIOCGEO = FAGMGGJEEDO.KJDAGIOCGEO;
				BHFDICKFBIN = FAGMGGJEEDO.BHFDICKFBIN;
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
			public bool Equals(JEJDMMBLKFK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
				{
					return false;
				}
				if (NFDFIGIEGLN != FAGMGGJEEDO.NFDFIGIEGLN)
				{
					return false;
				}
				if (DEKFDKHELHK != FAGMGGJEEDO.DEKFDKHELHK)
				{
					return false;
				}
				if (KAEOMAPOFJA != FAGMGGJEEDO.KAEOMAPOFJA)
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
				if (GICFPAGICGE != 0)
				{
					num ^= GICFPAGICGE.GetHashCode();
				}
				if (NFDFIGIEGLN != 0)
				{
					num ^= NFDFIGIEGLN.GetHashCode();
				}
				if (DEKFDKHELHK)
				{
					num ^= DEKFDKHELHK.GetHashCode();
				}
				if (KAEOMAPOFJA != 0)
				{
					num ^= KAEOMAPOFJA.GetHashCode();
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
				return Equals(FAGMGGJEEDO as JEJDMMBLKFK);
			}
		}

		public sealed class CLGIEBDGBND : IMessage<CLGIEBDGBND>, IMessage, IEquatable<CLGIEBDGBND>, IDeepCloneable<CLGIEBDGBND>, IBufferMessage
		{
			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class DNPIFAGEIKI
			{
				public enum ELCMLPOAPNA
				{
					[OriginalName("Base")]
					Base,
					[OriginalName("Rate")]
					Rate
				}
			}

			private static readonly MessageParser<CLGIEBDGBND> MMNJJHHIGGP = new MessageParser<CLGIEBDGBND>(() => new CLGIEBDGBND());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int NNGFBIMIEFA = 1;

			private DNPIFAGEIKI.ELCMLPOAPNA EKNIMAHMDGK;

			public const int JNLMBFCNNLI = 2;

			private int IEJINBIPDOP;

			public const int FKLKIJGCJOL = 3;

			private uint HODGPJMHFCG;

			public const int OAGMJJIGLHF = 4;

			private uint EMPOALIKOMG;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<CLGIEBDGBND> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DNPIFAGEIKI.ELCMLPOAPNA KOMDHMBBMGL
			{
				get
				{
					return EKNIMAHMDGK;
				}
				set
				{
					EKNIMAHMDGK = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int FLPJGEBEKOJ
			{
				get
				{
					return IEJINBIPDOP;
				}
				set
				{
					IEJINBIPDOP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BDLBLCAEKGM
			{
				get
				{
					return HODGPJMHFCG;
				}
				set
				{
					HODGPJMHFCG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public CLGIEBDGBND Clone()
			{
				return new CLGIEBDGBND(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CLGIEBDGBND()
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
				if (KOMDHMBBMGL != DNPIFAGEIKI.ELCMLPOAPNA.Base)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)KOMDHMBBMGL);
				}
				if (FLPJGEBEKOJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(FLPJGEBEKOJ);
				}
				if (BDLBLCAEKGM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(BDLBLCAEKGM);
				}
				if (MCECGOJNAPA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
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
						KOMDHMBBMGL = (DNPIFAGEIKI.ELCMLPOAPNA)NJLELAOLJLP.ReadEnum();
						break;
					case 16u:
						FLPJGEBEKOJ = NJLELAOLJLP.ReadInt32();
						break;
					case 24u:
						BDLBLCAEKGM = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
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
				return Equals(FAGMGGJEEDO as CLGIEBDGBND);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (KOMDHMBBMGL != DNPIFAGEIKI.ELCMLPOAPNA.Base)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)KOMDHMBBMGL);
				}
				if (FLPJGEBEKOJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(FLPJGEBEKOJ);
				}
				if (BDLBLCAEKGM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BDLBLCAEKGM);
				}
				if (MCECGOJNAPA != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
				}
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
				if (KOMDHMBBMGL != DNPIFAGEIKI.ELCMLPOAPNA.Base)
				{
					num ^= KOMDHMBBMGL.GetHashCode();
				}
				if (FLPJGEBEKOJ != 0)
				{
					num ^= FLPJGEBEKOJ.GetHashCode();
				}
				if (BDLBLCAEKGM != 0)
				{
					num ^= BDLBLCAEKGM.GetHashCode();
				}
				if (MCECGOJNAPA != 0)
				{
					num ^= MCECGOJNAPA.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CLGIEBDGBND FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.KOMDHMBBMGL != DNPIFAGEIKI.ELCMLPOAPNA.Base)
					{
						KOMDHMBBMGL = FAGMGGJEEDO.KOMDHMBBMGL;
					}
					if (FAGMGGJEEDO.FLPJGEBEKOJ != 0)
					{
						FLPJGEBEKOJ = FAGMGGJEEDO.FLPJGEBEKOJ;
					}
					if (FAGMGGJEEDO.BDLBLCAEKGM != 0)
					{
						BDLBLCAEKGM = FAGMGGJEEDO.BDLBLCAEKGM;
					}
					if (FAGMGGJEEDO.MCECGOJNAPA != 0)
					{
						MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(CLGIEBDGBND FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (KOMDHMBBMGL != FAGMGGJEEDO.KOMDHMBBMGL)
				{
					return false;
				}
				if (FLPJGEBEKOJ != FAGMGGJEEDO.FLPJGEBEKOJ)
				{
					return false;
				}
				if (BDLBLCAEKGM != FAGMGGJEEDO.BDLBLCAEKGM)
				{
					return false;
				}
				if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CLGIEBDGBND(CLGIEBDGBND FAGMGGJEEDO)
				: this()
			{
				EKNIMAHMDGK = FAGMGGJEEDO.EKNIMAHMDGK;
				IEJINBIPDOP = FAGMGGJEEDO.IEJINBIPDOP;
				HODGPJMHFCG = FAGMGGJEEDO.HODGPJMHFCG;
				EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}

		public sealed class JIGLFIMEOEF : IMessage<JIGLFIMEOEF>, IMessage, IEquatable<JIGLFIMEOEF>, IDeepCloneable<JIGLFIMEOEF>, IBufferMessage
		{
			private static readonly MessageParser<JIGLFIMEOEF> MMNJJHHIGGP = new MessageParser<JIGLFIMEOEF>(() => new JIGLFIMEOEF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GNNMDKPABCP = 1;

			private static readonly MapField<int, int>.Codec IIALKGKEOJP = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 10u);

			private readonly MapField<int, int> FAEPCHNJPGI = new MapField<int, int>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<JIGLFIMEOEF> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<int, int> POPPEEDIEMP => FAEPCHNJPGI;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JIGLFIMEOEF(JIGLFIMEOEF FAGMGGJEEDO)
				: this()
			{
				FAEPCHNJPGI = FAGMGGJEEDO.FAEPCHNJPGI.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JIGLFIMEOEF Clone()
			{
				return new JIGLFIMEOEF(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				FAEPCHNJPGI.WriteTo(ref PIDKCNDGKEF, IIALKGKEOJP);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(JIGLFIMEOEF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!POPPEEDIEMP.Equals(FAGMGGJEEDO.POPPEEDIEMP))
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
				num ^= POPPEEDIEMP.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JIGLFIMEOEF()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(JIGLFIMEOEF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					FAEPCHNJPGI.Add(FAGMGGJEEDO.FAEPCHNJPGI);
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JIGLFIMEOEF);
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
				num += FAEPCHNJPGI.CalculateSize(IIALKGKEOJP);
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
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						FAEPCHNJPGI.AddEntriesFrom(ref NJLELAOLJLP, IIALKGKEOJP);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}

		public sealed class CNIBDLDFLHE : IMessage<CNIBDLDFLHE>, IMessage, IEquatable<CNIBDLDFLHE>, IDeepCloneable<CNIBDLDFLHE>, IBufferMessage
		{
			private static readonly MessageParser<CNIBDLDFLHE> MMNJJHHIGGP = new MessageParser<CNIBDLDFLHE>(() => new CNIBDLDFLHE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int NFKDBLNJLID = 1;

			private int JHPPEJBMFCE;

			public const int MMIKPGPFCAK = 2;

			private static readonly FieldCodec<CLGIEBDGBND> AOFJNBLGGLD = FieldCodec.ForMessage(18u, CLGIEBDGBND.IDHIIDONIOL);

			private readonly RepeatedField<CLGIEBDGBND> FMKIFEIKDPJ = new RepeatedField<CLGIEBDGBND>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<CNIBDLDFLHE> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int MOHAJLPMJFC
			{
				get
				{
					return JHPPEJBMFCE;
				}
				set
				{
					JHPPEJBMFCE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<CLGIEBDGBND> EJGMFJCFFHG => FMKIFEIKDPJ;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CNIBDLDFLHE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MOHAJLPMJFC != 0)
					{
						MOHAJLPMJFC = FAGMGGJEEDO.MOHAJLPMJFC;
					}
					FMKIFEIKDPJ.Add(FAGMGGJEEDO.FMKIFEIKDPJ);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MOHAJLPMJFC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt32(MOHAJLPMJFC);
				}
				FMKIFEIKDPJ.WriteTo(ref PIDKCNDGKEF, AOFJNBLGGLD);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CNIBDLDFLHE()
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
			public int CalculateSize()
			{
				int num = 0;
				if (MOHAJLPMJFC != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(MOHAJLPMJFC);
				}
				num += FMKIFEIKDPJ.CalculateSize(AOFJNBLGGLD);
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
			public override int GetHashCode()
			{
				int num = 1;
				if (MOHAJLPMJFC != 0)
				{
					num ^= MOHAJLPMJFC.GetHashCode();
				}
				num ^= FMKIFEIKDPJ.GetHashCode();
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
				return Equals(FAGMGGJEEDO as CNIBDLDFLHE);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CNIBDLDFLHE Clone()
			{
				return new CNIBDLDFLHE(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CNIBDLDFLHE(CNIBDLDFLHE FAGMGGJEEDO)
				: this()
			{
				JHPPEJBMFCE = FAGMGGJEEDO.JHPPEJBMFCE;
				FMKIFEIKDPJ = FAGMGGJEEDO.FMKIFEIKDPJ.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(CNIBDLDFLHE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MOHAJLPMJFC != FAGMGGJEEDO.MOHAJLPMJFC)
				{
					return false;
				}
				if (!FMKIFEIKDPJ.Equals(FAGMGGJEEDO.FMKIFEIKDPJ))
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
						MOHAJLPMJFC = NJLELAOLJLP.ReadInt32();
						break;
					case 18u:
						FMKIFEIKDPJ.AddEntriesFrom(ref NJLELAOLJLP, AOFJNBLGGLD);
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
		}

		public sealed class NDALIIOONOD : IMessage<NDALIIOONOD>, IMessage, IEquatable<NDALIIOONOD>, IDeepCloneable<NDALIIOONOD>, IBufferMessage
		{
			private static readonly MessageParser<NDALIIOONOD> MMNJJHHIGGP = new MessageParser<NDALIIOONOD>(() => new NDALIIOONOD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BKCDKBKNKBG = 1;

			private static readonly MapField<uint, CNIBDLDFLHE>.Codec DILNINGMANM = new MapField<uint, CNIBDLDFLHE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CNIBDLDFLHE.IDHIIDONIOL), 10u);

			private readonly MapField<uint, CNIBDLDFLHE> MKMIHPFIGMC = new MapField<uint, CNIBDLDFLHE>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NDALIIOONOD> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, CNIBDLDFLHE> EOBIKOEGCPF => MKMIHPFIGMC;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NDALIIOONOD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!EOBIKOEGCPF.Equals(FAGMGGJEEDO.EOBIKOEGCPF))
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
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						MKMIHPFIGMC.AddEntriesFrom(ref NJLELAOLJLP, DILNINGMANM);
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
				return Equals(FAGMGGJEEDO as NDALIIOONOD);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= EOBIKOEGCPF.GetHashCode();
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
				MKMIHPFIGMC.WriteTo(ref PIDKCNDGKEF, DILNINGMANM);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NDALIIOONOD Clone()
			{
				return new NDALIIOONOD(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(NDALIIOONOD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					MKMIHPFIGMC.Add(FAGMGGJEEDO.MKMIHPFIGMC);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NDALIIOONOD()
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
			public NDALIIOONOD(NDALIIOONOD FAGMGGJEEDO)
				: this()
			{
				MKMIHPFIGMC = FAGMGGJEEDO.MKMIHPFIGMC.Clone();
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
			public int CalculateSize()
			{
				int num = 0;
				num += MKMIHPFIGMC.CalculateSize(DILNINGMANM);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class MDEIDLKKCFK : IMessage<MDEIDLKKCFK>, IMessage, IEquatable<MDEIDLKKCFK>, IDeepCloneable<MDEIDLKKCFK>, IBufferMessage
		{
			private static readonly MessageParser<MDEIDLKKCFK> MMNJJHHIGGP = new MessageParser<MDEIDLKKCFK>(() => new MDEIDLKKCFK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BJDGGEFLBFF = 1;

			private uint AMNPIGBKFCJ;

			public const int GGKFBHKANLA = 2;

			private int ANIGEPFCIAD;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MDEIDLKKCFK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(6);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BHHDFGNPJGE
			{
				get
				{
					return AMNPIGBKFCJ;
				}
				set
				{
					AMNPIGBKFCJ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CBLHHMLLKCE
			{
				get
				{
					return ANIGEPFCIAD;
				}
				set
				{
					ANIGEPFCIAD = value;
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
				if (BHHDFGNPJGE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BHHDFGNPJGE);
				}
				if (CBLHHMLLKCE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(CBLHHMLLKCE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MDEIDLKKCFK(MDEIDLKKCFK FAGMGGJEEDO)
				: this()
			{
				AMNPIGBKFCJ = FAGMGGJEEDO.AMNPIGBKFCJ;
				ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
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
			public void MergeFrom(MDEIDLKKCFK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BHHDFGNPJGE != 0)
					{
						BHHDFGNPJGE = FAGMGGJEEDO.BHHDFGNPJGE;
					}
					if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
					{
						CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (BHHDFGNPJGE != 0)
				{
					num ^= BHHDFGNPJGE.GetHashCode();
				}
				if (CBLHHMLLKCE != 0)
				{
					num ^= CBLHHMLLKCE.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MDEIDLKKCFK()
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
			public MDEIDLKKCFK Clone()
			{
				return new MDEIDLKKCFK(this);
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
						BHHDFGNPJGE = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						CBLHHMLLKCE = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MDEIDLKKCFK);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(MDEIDLKKCFK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BHHDFGNPJGE != FAGMGGJEEDO.BHHDFGNPJGE)
				{
					return false;
				}
				if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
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
				if (BHHDFGNPJGE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BHHDFGNPJGE);
				}
				if (CBLHHMLLKCE != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(CBLHHMLLKCE);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class MKOOMIDFJJA : IMessage<MKOOMIDFJJA>, IMessage, IEquatable<MKOOMIDFJJA>, IDeepCloneable<MKOOMIDFJJA>, IBufferMessage
		{
			private static readonly MessageParser<MKOOMIDFJJA> MMNJJHHIGGP = new MessageParser<MKOOMIDFJJA>(() => new MKOOMIDFJJA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OECHDKMKEPK = 1;

			private static readonly MapField<uint, MDEIDLKKCFK>.Codec DHOIEGFFLNE = new MapField<uint, MDEIDLKKCFK>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, MDEIDLKKCFK.IDHIIDONIOL), 10u);

			private readonly MapField<uint, MDEIDLKKCFK> OIMBICDAIDK = new MapField<uint, MDEIDLKKCFK>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<MKOOMIDFJJA> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(7);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, MDEIDLKKCFK> GBOEDEIDMDJ => OIMBICDAIDK;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MKOOMIDFJJA);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= GBOEDEIDMDJ.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MKOOMIDFJJA Clone()
			{
				return new MKOOMIDFJJA(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						OIMBICDAIDK.AddEntriesFrom(ref NJLELAOLJLP, DHOIEGFFLNE);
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
			public void MergeFrom(MKOOMIDFJJA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					OIMBICDAIDK.Add(FAGMGGJEEDO.OIMBICDAIDK);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += OIMBICDAIDK.CalculateSize(DHOIEGFFLNE);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(MKOOMIDFJJA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!GBOEDEIDMDJ.Equals(FAGMGGJEEDO.GBOEDEIDMDJ))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MKOOMIDFJJA()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MKOOMIDFJJA(MKOOMIDFJJA FAGMGGJEEDO)
				: this()
			{
				OIMBICDAIDK = FAGMGGJEEDO.OIMBICDAIDK.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				OIMBICDAIDK.WriteTo(ref PIDKCNDGKEF, DHOIEGFFLNE);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class JFCGKHIFAKM : IMessage<JFCGKHIFAKM>, IMessage, IEquatable<JFCGKHIFAKM>, IDeepCloneable<JFCGKHIFAKM>, IBufferMessage
		{
			private static readonly MessageParser<JFCGKHIFAKM> MMNJJHHIGGP = new MessageParser<JFCGKHIFAKM>(() => new JFCGKHIFAKM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PLMPMOMKDLB = 1;

			private static readonly FieldCodec<CLGIEBDGBND> KHIBJENEELO = FieldCodec.ForMessage(10u, CLGIEBDGBND.IDHIIDONIOL);

			private readonly RepeatedField<CLGIEBDGBND> JIGDMMOKDMI = new RepeatedField<CLGIEBDGBND>();

			public const int MOIFKMCCHCN = 5;

			private static readonly FieldCodec<CLGIEBDGBND> KIFPHDPAHAL = FieldCodec.ForMessage(42u, CLGIEBDGBND.IDHIIDONIOL);

			private readonly RepeatedField<CLGIEBDGBND> IDPGOFEMKHM = new RepeatedField<CLGIEBDGBND>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JFCGKHIFAKM> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(8);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<CLGIEBDGBND> NBKAPCAFMOG => JIGDMMOKDMI;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<CLGIEBDGBND> KJDIEFHBDLJ => IDPGOFEMKHM;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += JIGDMMOKDMI.CalculateSize(KHIBJENEELO);
				num += IDPGOFEMKHM.CalculateSize(KIFPHDPAHAL);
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
					case 10u:
						JIGDMMOKDMI.AddEntriesFrom(ref NJLELAOLJLP, KHIBJENEELO);
						break;
					case 42u:
						IDPGOFEMKHM.AddEntriesFrom(ref NJLELAOLJLP, KIFPHDPAHAL);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JFCGKHIFAKM);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= JIGDMMOKDMI.GetHashCode();
				num ^= IDPGOFEMKHM.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JFCGKHIFAKM Clone()
			{
				return new JFCGKHIFAKM(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JFCGKHIFAKM()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JFCGKHIFAKM(JFCGKHIFAKM FAGMGGJEEDO)
				: this()
			{
				JIGDMMOKDMI = FAGMGGJEEDO.JIGDMMOKDMI.Clone();
				IDPGOFEMKHM = FAGMGGJEEDO.IDPGOFEMKHM.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(JFCGKHIFAKM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!JIGDMMOKDMI.Equals(FAGMGGJEEDO.JIGDMMOKDMI))
				{
					return false;
				}
				if (!IDPGOFEMKHM.Equals(FAGMGGJEEDO.IDPGOFEMKHM))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				JIGDMMOKDMI.WriteTo(ref PIDKCNDGKEF, KHIBJENEELO);
				IDPGOFEMKHM.WriteTo(ref PIDKCNDGKEF, KIFPHDPAHAL);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(JFCGKHIFAKM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					JIGDMMOKDMI.Add(FAGMGGJEEDO.JIGDMMOKDMI);
					IDPGOFEMKHM.Add(FAGMGGJEEDO.IDPGOFEMKHM);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		public sealed class MLEJEHPJFID : IMessage<MLEJEHPJFID>, IMessage, IEquatable<MLEJEHPJFID>, IDeepCloneable<MLEJEHPJFID>, IBufferMessage
		{
			private static readonly MessageParser<MLEJEHPJFID> MMNJJHHIGGP = new MessageParser<MLEJEHPJFID>(() => new MLEJEHPJFID());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BKCPKIFNOBK = 3;

			private static readonly MapField<uint, JFCGKHIFAKM>.Codec DLDELLKNEHI = new MapField<uint, JFCGKHIFAKM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JFCGKHIFAKM.IDHIIDONIOL), 26u);

			private readonly MapField<uint, JFCGKHIFAKM> KGIPFIDLAID = new MapField<uint, JFCGKHIFAKM>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<MLEJEHPJFID> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(9);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, JFCGKHIFAKM> IOPNODLAOAN => KGIPFIDLAID;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= IOPNODLAOAN.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(MLEJEHPJFID FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					KGIPFIDLAID.Add(FAGMGGJEEDO.KGIPFIDLAID);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += KGIPFIDLAID.CalculateSize(DLDELLKNEHI);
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
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 26)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						KGIPFIDLAID.AddEntriesFrom(ref NJLELAOLJLP, DLDELLKNEHI);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(MLEJEHPJFID FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!IOPNODLAOAN.Equals(FAGMGGJEEDO.IOPNODLAOAN))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MLEJEHPJFID);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MLEJEHPJFID Clone()
			{
				return new MLEJEHPJFID(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				KGIPFIDLAID.WriteTo(ref PIDKCNDGKEF, DLDELLKNEHI);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MLEJEHPJFID()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MLEJEHPJFID(MLEJEHPJFID FAGMGGJEEDO)
				: this()
			{
				KGIPFIDLAID = FAGMGGJEEDO.KGIPFIDLAID.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class DCFKKPLKKBH : IMessage<DCFKKPLKKBH>, IMessage, IEquatable<DCFKKPLKKBH>, IDeepCloneable<DCFKKPLKKBH>, IBufferMessage
		{
			private static readonly MessageParser<DCFKKPLKKBH> MMNJJHHIGGP = new MessageParser<DCFKKPLKKBH>(() => new DCFKKPLKKBH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PGOJFGALHLD = 2;

			private KEAHGLNHGFO DOHKMFAMKFL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<DCFKKPLKKBH> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(10);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KEAHGLNHGFO PPDKBKHHELE
			{
				get
				{
					return DOHKMFAMKFL;
				}
				set
				{
					DOHKMFAMKFL = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DCFKKPLKKBH);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(DCFKKPLKKBH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.DOHKMFAMKFL != null)
				{
					if (DOHKMFAMKFL == null)
					{
						PPDKBKHHELE = new KEAHGLNHGFO();
					}
					PPDKBKHHELE.MergeFrom(FAGMGGJEEDO.PPDKBKHHELE);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 18)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						continue;
					}
					if (DOHKMFAMKFL == null)
					{
						PPDKBKHHELE = new KEAHGLNHGFO();
					}
					NJLELAOLJLP.ReadMessage(PPDKBKHHELE);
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
			public DCFKKPLKKBH Clone()
			{
				return new DCFKKPLKKBH(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (DOHKMFAMKFL != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(PPDKBKHHELE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DCFKKPLKKBH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(PPDKBKHHELE, FAGMGGJEEDO.PPDKBKHHELE))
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
				if (DOHKMFAMKFL != null)
				{
					num ^= PPDKBKHHELE.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DCFKKPLKKBH(DCFKKPLKKBH FAGMGGJEEDO)
				: this()
			{
				DOHKMFAMKFL = ((FAGMGGJEEDO.DOHKMFAMKFL != null) ? FAGMGGJEEDO.DOHKMFAMKFL.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DCFKKPLKKBH()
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
			public int CalculateSize()
			{
				int num = 0;
				if (DOHKMFAMKFL != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(PPDKBKHHELE);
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
		}

		public sealed class KEAHGLNHGFO : IMessage<KEAHGLNHGFO>, IMessage, IEquatable<KEAHGLNHGFO>, IDeepCloneable<KEAHGLNHGFO>, IBufferMessage
		{
			private static readonly MessageParser<KEAHGLNHGFO> MMNJJHHIGGP = new MessageParser<KEAHGLNHGFO>(() => new KEAHGLNHGFO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LOBFJAGJBCN = 1;

			private int GKIJOKPJDKG;

			public const int DJGKEAFAGHE = 2;

			private static readonly MapField<int, int>.Codec HLPJAJGKILF = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 18u);

			private readonly MapField<int, int> FDGGKIHOHEH = new MapField<int, int>();

			public const int JBBLEJFNBJN = 3;

			private static readonly MapField<int, int>.Codec JGLBACHGOBN = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 26u);

			private readonly MapField<int, int> IHIKOHDPNEF = new MapField<int, int>();

			public const int NBFJLIAJMJB = 4;

			private int IHHJFBICCLA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<KEAHGLNHGFO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(11);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int GNIHPCNLFAD
			{
				get
				{
					return GKIJOKPJDKG;
				}
				set
				{
					GKIJOKPJDKG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<int, int> CJKKKKOHLEE => FDGGKIHOHEH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<int, int> NEJBHKGJJJD => IHIKOHDPNEF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CCIPBCJNHKH
			{
				get
				{
					return IHHJFBICCLA;
				}
				set
				{
					IHHJFBICCLA = value;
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
			public override int GetHashCode()
			{
				int num = 1;
				if (GNIHPCNLFAD != 0)
				{
					num ^= GNIHPCNLFAD.GetHashCode();
				}
				num ^= CJKKKKOHLEE.GetHashCode();
				num ^= NEJBHKGJJJD.GetHashCode();
				if (CCIPBCJNHKH != 0)
				{
					num ^= CCIPBCJNHKH.GetHashCode();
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
				return Equals(FAGMGGJEEDO as KEAHGLNHGFO);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(KEAHGLNHGFO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.GNIHPCNLFAD != 0)
					{
						GNIHPCNLFAD = FAGMGGJEEDO.GNIHPCNLFAD;
					}
					FDGGKIHOHEH.Add(FAGMGGJEEDO.FDGGKIHOHEH);
					IHIKOHDPNEF.Add(FAGMGGJEEDO.IHIKOHDPNEF);
					if (FAGMGGJEEDO.CCIPBCJNHKH != 0)
					{
						CCIPBCJNHKH = FAGMGGJEEDO.CCIPBCJNHKH;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (GNIHPCNLFAD != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(GNIHPCNLFAD);
				}
				num += FDGGKIHOHEH.CalculateSize(HLPJAJGKILF);
				num += IHIKOHDPNEF.CalculateSize(JGLBACHGOBN);
				if (CCIPBCJNHKH != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(CCIPBCJNHKH);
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
						GNIHPCNLFAD = NJLELAOLJLP.ReadInt32();
						break;
					case 18u:
						FDGGKIHOHEH.AddEntriesFrom(ref NJLELAOLJLP, HLPJAJGKILF);
						break;
					case 26u:
						IHIKOHDPNEF.AddEntriesFrom(ref NJLELAOLJLP, JGLBACHGOBN);
						break;
					case 32u:
						CCIPBCJNHKH = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KEAHGLNHGFO Clone()
			{
				return new KEAHGLNHGFO(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KEAHGLNHGFO()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (GNIHPCNLFAD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt32(GNIHPCNLFAD);
				}
				FDGGKIHOHEH.WriteTo(ref PIDKCNDGKEF, HLPJAJGKILF);
				IHIKOHDPNEF.WriteTo(ref PIDKCNDGKEF, JGLBACHGOBN);
				if (CCIPBCJNHKH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteInt32(CCIPBCJNHKH);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KEAHGLNHGFO(KEAHGLNHGFO FAGMGGJEEDO)
				: this()
			{
				GKIJOKPJDKG = FAGMGGJEEDO.GKIJOKPJDKG;
				FDGGKIHOHEH = FAGMGGJEEDO.FDGGKIHOHEH.Clone();
				IHIKOHDPNEF = FAGMGGJEEDO.IHIKOHDPNEF.Clone();
				IHHJFBICCLA = FAGMGGJEEDO.IHHJFBICCLA;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(KEAHGLNHGFO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (GNIHPCNLFAD != FAGMGGJEEDO.GNIHPCNLFAD)
				{
					return false;
				}
				if (!CJKKKKOHLEE.Equals(FAGMGGJEEDO.CJKKKKOHLEE))
				{
					return false;
				}
				if (!NEJBHKGJJJD.Equals(FAGMGGJEEDO.NEJBHKGJJJD))
				{
					return false;
				}
				if (CCIPBCJNHKH != FAGMGGJEEDO.CCIPBCJNHKH)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class EAPPPOANJFB : IMessage<EAPPPOANJFB>, IMessage, IEquatable<EAPPPOANJFB>, IDeepCloneable<EAPPPOANJFB>, IBufferMessage
		{
			private static readonly MessageParser<EAPPPOANJFB> MMNJJHHIGGP = new MessageParser<EAPPPOANJFB>(() => new EAPPPOANJFB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PAIMCPPOHAI = 1;

			private uint BCMPLBCHPBF;

			public const int OAGMJJIGLHF = 2;

			private uint EMPOALIKOMG;

			public const int NFKCFHBGEIB = 3;

			private int LIODBJJILFD;

			public const int BAGAKKOJHGA = 4;

			private int OOEFNGAJBKP;

			public const int DCDJLKHJAGD = 5;

			private int OFCGCOIMKEG;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<EAPPPOANJFB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(12);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint EEKPIJAHOFK
			{
				get
				{
					return BCMPLBCHPBF;
				}
				set
				{
					BCMPLBCHPBF = value;
				}
			}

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
			public int CGNAHFNJAJG
			{
				get
				{
					return LIODBJJILFD;
				}
				set
				{
					LIODBJJILFD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int COJELFICNNK
			{
				get
				{
					return OOEFNGAJBKP;
				}
				set
				{
					OOEFNGAJBKP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int HCCEKGHIDPL
			{
				get
				{
					return OFCGCOIMKEG;
				}
				set
				{
					OFCGCOIMKEG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (EEKPIJAHOFK != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EEKPIJAHOFK);
				}
				if (MCECGOJNAPA != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
				}
				if (CGNAHFNJAJG != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(CGNAHFNJAJG);
				}
				if (COJELFICNNK != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(COJELFICNNK);
				}
				if (HCCEKGHIDPL != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(HCCEKGHIDPL);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(EAPPPOANJFB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.EEKPIJAHOFK != 0)
					{
						EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
					}
					if (FAGMGGJEEDO.MCECGOJNAPA != 0)
					{
						MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
					}
					if (FAGMGGJEEDO.CGNAHFNJAJG != 0)
					{
						CGNAHFNJAJG = FAGMGGJEEDO.CGNAHFNJAJG;
					}
					if (FAGMGGJEEDO.COJELFICNNK != 0)
					{
						COJELFICNNK = FAGMGGJEEDO.COJELFICNNK;
					}
					if (FAGMGGJEEDO.HCCEKGHIDPL != 0)
					{
						HCCEKGHIDPL = FAGMGGJEEDO.HCCEKGHIDPL;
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EAPPPOANJFB Clone()
			{
				return new EAPPPOANJFB(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (EEKPIJAHOFK != 0)
				{
					num ^= EEKPIJAHOFK.GetHashCode();
				}
				if (MCECGOJNAPA != 0)
				{
					num ^= MCECGOJNAPA.GetHashCode();
				}
				if (CGNAHFNJAJG != 0)
				{
					num ^= CGNAHFNJAJG.GetHashCode();
				}
				if (COJELFICNNK != 0)
				{
					num ^= COJELFICNNK.GetHashCode();
				}
				if (HCCEKGHIDPL != 0)
				{
					num ^= HCCEKGHIDPL.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(EAPPPOANJFB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
				{
					return false;
				}
				if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
				{
					return false;
				}
				if (CGNAHFNJAJG != FAGMGGJEEDO.CGNAHFNJAJG)
				{
					return false;
				}
				if (COJELFICNNK != FAGMGGJEEDO.COJELFICNNK)
				{
					return false;
				}
				if (HCCEKGHIDPL != FAGMGGJEEDO.HCCEKGHIDPL)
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EAPPPOANJFB()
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
			public EAPPPOANJFB(EAPPPOANJFB FAGMGGJEEDO)
				: this()
			{
				BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
				EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
				LIODBJJILFD = FAGMGGJEEDO.LIODBJJILFD;
				OOEFNGAJBKP = FAGMGGJEEDO.OOEFNGAJBKP;
				OFCGCOIMKEG = FAGMGGJEEDO.OFCGCOIMKEG;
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
						EEKPIJAHOFK = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						CGNAHFNJAJG = NJLELAOLJLP.ReadInt32();
						break;
					case 32u:
						COJELFICNNK = NJLELAOLJLP.ReadInt32();
						break;
					case 40u:
						HCCEKGHIDPL = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as EAPPPOANJFB);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (EEKPIJAHOFK != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(EEKPIJAHOFK);
				}
				if (MCECGOJNAPA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
				}
				if (CGNAHFNJAJG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt32(CGNAHFNJAJG);
				}
				if (COJELFICNNK != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteInt32(COJELFICNNK);
				}
				if (HCCEKGHIDPL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteInt32(HCCEKGHIDPL);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class OHOLKBAOLBO : IMessage<OHOLKBAOLBO>, IMessage, IEquatable<OHOLKBAOLBO>, IDeepCloneable<OHOLKBAOLBO>, IBufferMessage
		{
			private static readonly MessageParser<OHOLKBAOLBO> MMNJJHHIGGP = new MessageParser<OHOLKBAOLBO>(() => new OHOLKBAOLBO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MNJJGDMOKBK = 1;

			private static readonly FieldCodec<EAPPPOANJFB> IAFPABLIJAL = FieldCodec.ForMessage(10u, EAPPPOANJFB.IDHIIDONIOL);

			private readonly RepeatedField<EAPPPOANJFB> FDMGNBGPNKB = new RepeatedField<EAPPPOANJFB>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<OHOLKBAOLBO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(13);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<EAPPPOANJFB> HFLCJLGGCDK => FDMGNBGPNKB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				FDMGNBGPNKB.WriteTo(ref PIDKCNDGKEF, IAFPABLIJAL);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as OHOLKBAOLBO);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(OHOLKBAOLBO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!FDMGNBGPNKB.Equals(FAGMGGJEEDO.FDMGNBGPNKB))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OHOLKBAOLBO(OHOLKBAOLBO FAGMGGJEEDO)
				: this()
			{
				FDMGNBGPNKB = FAGMGGJEEDO.FDMGNBGPNKB.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OHOLKBAOLBO()
			{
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
						FDMGNBGPNKB.AddEntriesFrom(ref NJLELAOLJLP, IAFPABLIJAL);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += FDMGNBGPNKB.CalculateSize(IAFPABLIJAL);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OHOLKBAOLBO Clone()
			{
				return new OHOLKBAOLBO(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(OHOLKBAOLBO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					FDMGNBGPNKB.Add(FAGMGGJEEDO.FDMGNBGPNKB);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= FDMGNBGPNKB.GetHashCode();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
		}

		public sealed class NPBLAPHEDDL : IMessage<NPBLAPHEDDL>, IMessage, IEquatable<NPBLAPHEDDL>, IDeepCloneable<NPBLAPHEDDL>, IBufferMessage
		{
			private static readonly MessageParser<NPBLAPHEDDL> MMNJJHHIGGP = new MessageParser<NPBLAPHEDDL>(() => new NPBLAPHEDDL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JEKGGHCINBO = 1;

			private int KJMMPPHKDJM;

			public const int AMEOGGOEFDJ = 2;

			private int MGKJGKOPMEP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NPBLAPHEDDL> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(14);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int MOJCOEKONEI
			{
				get
				{
					return KJMMPPHKDJM;
				}
				set
				{
					KJMMPPHKDJM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int LEOEDMNMGPD
			{
				get
				{
					return MGKJGKOPMEP;
				}
				set
				{
					MGKJGKOPMEP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NPBLAPHEDDL(NPBLAPHEDDL FAGMGGJEEDO)
				: this()
			{
				KJMMPPHKDJM = FAGMGGJEEDO.KJMMPPHKDJM;
				MGKJGKOPMEP = FAGMGGJEEDO.MGKJGKOPMEP;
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
						MOJCOEKONEI = NJLELAOLJLP.ReadInt32();
						break;
					case 16u:
						LEOEDMNMGPD = NJLELAOLJLP.ReadInt32();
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
			public NPBLAPHEDDL Clone()
			{
				return new NPBLAPHEDDL(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NPBLAPHEDDL);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NPBLAPHEDDL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MOJCOEKONEI != 0)
					{
						MOJCOEKONEI = FAGMGGJEEDO.MOJCOEKONEI;
					}
					if (FAGMGGJEEDO.LEOEDMNMGPD != 0)
					{
						LEOEDMNMGPD = FAGMGGJEEDO.LEOEDMNMGPD;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NPBLAPHEDDL()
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
				if (MOJCOEKONEI != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(MOJCOEKONEI);
				}
				if (LEOEDMNMGPD != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(LEOEDMNMGPD);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(NPBLAPHEDDL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MOJCOEKONEI != FAGMGGJEEDO.MOJCOEKONEI)
				{
					return false;
				}
				if (LEOEDMNMGPD != FAGMGGJEEDO.LEOEDMNMGPD)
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MOJCOEKONEI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt32(MOJCOEKONEI);
				}
				if (LEOEDMNMGPD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(LEOEDMNMGPD);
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
				if (MOJCOEKONEI != 0)
				{
					num ^= MOJCOEKONEI.GetHashCode();
				}
				if (LEOEDMNMGPD != 0)
				{
					num ^= LEOEDMNMGPD.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class NHAEKDIHIDA : IMessage<NHAEKDIHIDA>, IMessage, IEquatable<NHAEKDIHIDA>, IDeepCloneable<NHAEKDIHIDA>, IBufferMessage
		{
			private static readonly MessageParser<NHAEKDIHIDA> MMNJJHHIGGP = new MessageParser<NHAEKDIHIDA>(() => new NHAEKDIHIDA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int COPGAKGDELG = 1;

			private int ENOCEBDBCJP;

			public const int AFLHCGOFJHB = 2;

			private static readonly MapField<int, NPBLAPHEDDL>.Codec GIOOEJGAHDA = new MapField<int, NPBLAPHEDDL>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage(18u, NPBLAPHEDDL.IDHIIDONIOL), 18u);

			private readonly MapField<int, NPBLAPHEDDL> OPFJDKAEBNB = new MapField<int, NPBLAPHEDDL>();

			public const int LCBEEABEGKE = 3;

			private static readonly MapField<int, AOOONHNFHOM>.Codec KEKAKJHIHGO = new MapField<int, AOOONHNFHOM>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage(18u, AOOONHNFHOM.IDHIIDONIOL), 26u);

			private readonly MapField<int, AOOONHNFHOM> DPNHNKMCGKC = new MapField<int, AOOONHNFHOM>();

			public const int DKFKCCBHIBC = 5;

			private static readonly MapField<int, AOOONHNFHOM>.Codec BHGPPBIGLDG = new MapField<int, AOOONHNFHOM>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage(18u, AOOONHNFHOM.IDHIIDONIOL), 42u);

			private readonly MapField<int, AOOONHNFHOM> PGNGDGJMIJB = new MapField<int, AOOONHNFHOM>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NHAEKDIHIDA> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(15);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int IBCDFLEIFEI
			{
				get
				{
					return ENOCEBDBCJP;
				}
				set
				{
					ENOCEBDBCJP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<int, NPBLAPHEDDL> DKFFBEINEIF => OPFJDKAEBNB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<int, AOOONHNFHOM> ACINMJKKHEI => DPNHNKMCGKC;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<int, AOOONHNFHOM> BIBLKOMNJNC => PGNGDGJMIJB;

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
				if (IBCDFLEIFEI != 0)
				{
					num ^= IBCDFLEIFEI.GetHashCode();
				}
				num ^= DKFFBEINEIF.GetHashCode();
				num ^= ACINMJKKHEI.GetHashCode();
				num ^= BIBLKOMNJNC.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(NHAEKDIHIDA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.IBCDFLEIFEI != 0)
					{
						IBCDFLEIFEI = FAGMGGJEEDO.IBCDFLEIFEI;
					}
					OPFJDKAEBNB.Add(FAGMGGJEEDO.OPFJDKAEBNB);
					DPNHNKMCGKC.Add(FAGMGGJEEDO.DPNHNKMCGKC);
					PGNGDGJMIJB.Add(FAGMGGJEEDO.PGNGDGJMIJB);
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
			public NHAEKDIHIDA()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (IBCDFLEIFEI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt32(IBCDFLEIFEI);
				}
				OPFJDKAEBNB.WriteTo(ref PIDKCNDGKEF, GIOOEJGAHDA);
				DPNHNKMCGKC.WriteTo(ref PIDKCNDGKEF, KEKAKJHIHGO);
				PGNGDGJMIJB.WriteTo(ref PIDKCNDGKEF, BHGPPBIGLDG);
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
						IBCDFLEIFEI = NJLELAOLJLP.ReadInt32();
						break;
					case 18u:
						OPFJDKAEBNB.AddEntriesFrom(ref NJLELAOLJLP, GIOOEJGAHDA);
						break;
					case 26u:
						DPNHNKMCGKC.AddEntriesFrom(ref NJLELAOLJLP, KEKAKJHIHGO);
						break;
					case 42u:
						PGNGDGJMIJB.AddEntriesFrom(ref NJLELAOLJLP, BHGPPBIGLDG);
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(NHAEKDIHIDA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (IBCDFLEIFEI != FAGMGGJEEDO.IBCDFLEIFEI)
				{
					return false;
				}
				if (!DKFFBEINEIF.Equals(FAGMGGJEEDO.DKFFBEINEIF))
				{
					return false;
				}
				if (!ACINMJKKHEI.Equals(FAGMGGJEEDO.ACINMJKKHEI))
				{
					return false;
				}
				if (!BIBLKOMNJNC.Equals(FAGMGGJEEDO.BIBLKOMNJNC))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NHAEKDIHIDA(NHAEKDIHIDA FAGMGGJEEDO)
				: this()
			{
				ENOCEBDBCJP = FAGMGGJEEDO.ENOCEBDBCJP;
				OPFJDKAEBNB = FAGMGGJEEDO.OPFJDKAEBNB.Clone();
				DPNHNKMCGKC = FAGMGGJEEDO.DPNHNKMCGKC.Clone();
				PGNGDGJMIJB = FAGMGGJEEDO.PGNGDGJMIJB.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (IBCDFLEIFEI != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(IBCDFLEIFEI);
				}
				num += OPFJDKAEBNB.CalculateSize(GIOOEJGAHDA);
				num += DPNHNKMCGKC.CalculateSize(KEKAKJHIHGO);
				num += PGNGDGJMIJB.CalculateSize(BHGPPBIGLDG);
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
				return Equals(FAGMGGJEEDO as NHAEKDIHIDA);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NHAEKDIHIDA Clone()
			{
				return new NHAEKDIHIDA(this);
			}
		}

		public sealed class AOOONHNFHOM : IMessage<AOOONHNFHOM>, IMessage, IEquatable<AOOONHNFHOM>, IDeepCloneable<AOOONHNFHOM>, IBufferMessage
		{
			private static readonly MessageParser<AOOONHNFHOM> MMNJJHHIGGP = new MessageParser<AOOONHNFHOM>(() => new AOOONHNFHOM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LMDDDPMPCOL = 1;

			private int AGDGGJDHJGL;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<AOOONHNFHOM> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(16);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int JEFIOIDJCMD
			{
				get
				{
					return AGDGGJDHJGL;
				}
				set
				{
					AGDGGJDHJGL = value;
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
				if (JEFIOIDJCMD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt32(JEFIOIDJCMD);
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
			public override int GetHashCode()
			{
				int num = 1;
				if (JEFIOIDJCMD != 0)
				{
					num ^= JEFIOIDJCMD.GetHashCode();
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
						JEFIOIDJCMD = NJLELAOLJLP.ReadInt32();
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AOOONHNFHOM(AOOONHNFHOM FAGMGGJEEDO)
				: this()
			{
				AGDGGJDHJGL = FAGMGGJEEDO.AGDGGJDHJGL;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (JEFIOIDJCMD != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(JEFIOIDJCMD);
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
				return Equals(FAGMGGJEEDO as AOOONHNFHOM);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(AOOONHNFHOM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (JEFIOIDJCMD != FAGMGGJEEDO.JEFIOIDJCMD)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AOOONHNFHOM Clone()
			{
				return new AOOONHNFHOM(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(AOOONHNFHOM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.JEFIOIDJCMD != 0)
					{
						JEFIOIDJCMD = FAGMGGJEEDO.JEFIOIDJCMD;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AOOONHNFHOM()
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

		public sealed class BEGFPLLLFBN : IMessage<BEGFPLLLFBN>, IMessage, IEquatable<BEGFPLLLFBN>, IDeepCloneable<BEGFPLLLFBN>, IBufferMessage
		{
			private static readonly MessageParser<BEGFPLLLFBN> MMNJJHHIGGP = new MessageParser<BEGFPLLLFBN>(() => new BEGFPLLLFBN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int FFEGKFCMBGD = 1;

			private static readonly MapField<uint, ALBOKFGPLGI>.Codec IGEOMOHOKHB = new MapField<uint, ALBOKFGPLGI>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, ALBOKFGPLGI.IDHIIDONIOL), 10u);

			private readonly MapField<uint, ALBOKFGPLGI> NJOOILHLMBB = new MapField<uint, ALBOKFGPLGI>();

			public const int OCLKPAKMIAF = 2;

			private uint GKKEAOBAPMF;

			public const int LLLCIIAFIJF = 3;

			private bool KBILDBLHIAB;

			public const int IGPBNKGOFCH = 4;

			private static readonly FieldCodec<CLGIEBDGBND> ECGDKKMBPCM = FieldCodec.ForMessage(34u, CLGIEBDGBND.IDHIIDONIOL);

			private readonly RepeatedField<CLGIEBDGBND> FDIHCONCDGL = new RepeatedField<CLGIEBDGBND>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BEGFPLLLFBN> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(17);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, ALBOKFGPLGI> CECLMEMBDDN => NJOOILHLMBB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint GNPGPJNIHPO
			{
				get
				{
					return GKKEAOBAPMF;
				}
				set
				{
					GKKEAOBAPMF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool DGELGBKMCFC
			{
				get
				{
					return KBILDBLHIAB;
				}
				set
				{
					KBILDBLHIAB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<CLGIEBDGBND> DAGGFOLMNNK => FDIHCONCDGL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BEGFPLLLFBN);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BEGFPLLLFBN Clone()
			{
				return new BEGFPLLLFBN(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				NJOOILHLMBB.WriteTo(ref PIDKCNDGKEF, IGEOMOHOKHB);
				if (GNPGPJNIHPO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(GNPGPJNIHPO);
				}
				if (DGELGBKMCFC)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteBool(DGELGBKMCFC);
				}
				FDIHCONCDGL.WriteTo(ref PIDKCNDGKEF, ECGDKKMBPCM);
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
			public BEGFPLLLFBN()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BEGFPLLLFBN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					NJOOILHLMBB.Add(FAGMGGJEEDO.NJOOILHLMBB);
					if (FAGMGGJEEDO.GNPGPJNIHPO != 0)
					{
						GNPGPJNIHPO = FAGMGGJEEDO.GNPGPJNIHPO;
					}
					if (FAGMGGJEEDO.DGELGBKMCFC)
					{
						DGELGBKMCFC = FAGMGGJEEDO.DGELGBKMCFC;
					}
					FDIHCONCDGL.Add(FAGMGGJEEDO.FDIHCONCDGL);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(BEGFPLLLFBN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!CECLMEMBDDN.Equals(FAGMGGJEEDO.CECLMEMBDDN))
				{
					return false;
				}
				if (GNPGPJNIHPO != FAGMGGJEEDO.GNPGPJNIHPO)
				{
					return false;
				}
				if (DGELGBKMCFC != FAGMGGJEEDO.DGELGBKMCFC)
				{
					return false;
				}
				if (!FDIHCONCDGL.Equals(FAGMGGJEEDO.FDIHCONCDGL))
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
				num += NJOOILHLMBB.CalculateSize(IGEOMOHOKHB);
				if (GNPGPJNIHPO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GNPGPJNIHPO);
				}
				if (DGELGBKMCFC)
				{
					num += 2;
				}
				num += FDIHCONCDGL.CalculateSize(ECGDKKMBPCM);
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
					case 10u:
						NJOOILHLMBB.AddEntriesFrom(ref NJLELAOLJLP, IGEOMOHOKHB);
						break;
					case 16u:
						GNPGPJNIHPO = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						DGELGBKMCFC = NJLELAOLJLP.ReadBool();
						break;
					case 34u:
						FDIHCONCDGL.AddEntriesFrom(ref NJLELAOLJLP, ECGDKKMBPCM);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= CECLMEMBDDN.GetHashCode();
				if (GNPGPJNIHPO != 0)
				{
					num ^= GNPGPJNIHPO.GetHashCode();
				}
				if (DGELGBKMCFC)
				{
					num ^= DGELGBKMCFC.GetHashCode();
				}
				num ^= FDIHCONCDGL.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BEGFPLLLFBN(BEGFPLLLFBN FAGMGGJEEDO)
				: this()
			{
				NJOOILHLMBB = FAGMGGJEEDO.NJOOILHLMBB.Clone();
				GKKEAOBAPMF = FAGMGGJEEDO.GKKEAOBAPMF;
				KBILDBLHIAB = FAGMGGJEEDO.KBILDBLHIAB;
				FDIHCONCDGL = FAGMGGJEEDO.FDIHCONCDGL.Clone();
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		public sealed class ALBOKFGPLGI : IMessage<ALBOKFGPLGI>, IMessage, IEquatable<ALBOKFGPLGI>, IDeepCloneable<ALBOKFGPLGI>, IBufferMessage
		{
			private static readonly MessageParser<ALBOKFGPLGI> MMNJJHHIGGP = new MessageParser<ALBOKFGPLGI>(() => new ALBOKFGPLGI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int ILEMDMMKCCG = 1;

			private static readonly FieldCodec<CLGIEBDGBND> PCNKIILHGFO = FieldCodec.ForMessage(10u, CLGIEBDGBND.IDHIIDONIOL);

			private readonly RepeatedField<CLGIEBDGBND> KCJHNLMIIPI = new RepeatedField<CLGIEBDGBND>();

			public const int CJHMNFKNJIF = 2;

			private static readonly FieldCodec<CLGIEBDGBND> BDNJHEJGGKO = FieldCodec.ForMessage(18u, CLGIEBDGBND.IDHIIDONIOL);

			private readonly RepeatedField<CLGIEBDGBND> AAGEALCPJJC = new RepeatedField<CLGIEBDGBND>();

			public const int KLBLPFABNBD = 3;

			private static readonly FieldCodec<CLGIEBDGBND> MBCFMFCJGPB = FieldCodec.ForMessage(26u, CLGIEBDGBND.IDHIIDONIOL);

			private readonly RepeatedField<CLGIEBDGBND> LOCNHMJPPMC = new RepeatedField<CLGIEBDGBND>();

			public const int EMDDBAJHELK = 4;

			private static readonly FieldCodec<CLGIEBDGBND> BEFDLLILFNN = FieldCodec.ForMessage(34u, CLGIEBDGBND.IDHIIDONIOL);

			private readonly RepeatedField<CLGIEBDGBND> ACOBHJKPMJP = new RepeatedField<CLGIEBDGBND>();

			public const int FLJCNKBBHJC = 5;

			private static readonly FieldCodec<CLGIEBDGBND> DGMODIAHBID = FieldCodec.ForMessage(42u, CLGIEBDGBND.IDHIIDONIOL);

			private readonly RepeatedField<CLGIEBDGBND> CPKPKOAKOFJ = new RepeatedField<CLGIEBDGBND>();

			public const int CDEGFAKCCJK = 6;

			private static readonly FieldCodec<CLGIEBDGBND> PAGCPANDGBA = FieldCodec.ForMessage(50u, CLGIEBDGBND.IDHIIDONIOL);

			private readonly RepeatedField<CLGIEBDGBND> ALEJOJCODHF = new RepeatedField<CLGIEBDGBND>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ALBOKFGPLGI> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(18);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<CLGIEBDGBND> OFCAINMCDHG => KCJHNLMIIPI;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<CLGIEBDGBND> NEAOMOEHPIE => AAGEALCPJJC;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<CLGIEBDGBND> NGGLPFMGKGC => LOCNHMJPPMC;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<CLGIEBDGBND> IOHJCHPOEIB => ACOBHJKPMJP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<CLGIEBDGBND> EFOCHGFPHNA => CPKPKOAKOFJ;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<CLGIEBDGBND> FCBIIOKBCKO => ALEJOJCODHF;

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
				num += KCJHNLMIIPI.CalculateSize(PCNKIILHGFO);
				num += AAGEALCPJJC.CalculateSize(BDNJHEJGGKO);
				num += LOCNHMJPPMC.CalculateSize(MBCFMFCJGPB);
				num += ACOBHJKPMJP.CalculateSize(BEFDLLILFNN);
				num += CPKPKOAKOFJ.CalculateSize(DGMODIAHBID);
				num += ALEJOJCODHF.CalculateSize(PAGCPANDGBA);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ALBOKFGPLGI()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as ALBOKFGPLGI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(ALBOKFGPLGI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					KCJHNLMIIPI.Add(FAGMGGJEEDO.KCJHNLMIIPI);
					AAGEALCPJJC.Add(FAGMGGJEEDO.AAGEALCPJJC);
					LOCNHMJPPMC.Add(FAGMGGJEEDO.LOCNHMJPPMC);
					ACOBHJKPMJP.Add(FAGMGGJEEDO.ACOBHJKPMJP);
					CPKPKOAKOFJ.Add(FAGMGGJEEDO.CPKPKOAKOFJ);
					ALEJOJCODHF.Add(FAGMGGJEEDO.ALEJOJCODHF);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(ALBOKFGPLGI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!KCJHNLMIIPI.Equals(FAGMGGJEEDO.KCJHNLMIIPI))
				{
					return false;
				}
				if (!AAGEALCPJJC.Equals(FAGMGGJEEDO.AAGEALCPJJC))
				{
					return false;
				}
				if (!LOCNHMJPPMC.Equals(FAGMGGJEEDO.LOCNHMJPPMC))
				{
					return false;
				}
				if (!ACOBHJKPMJP.Equals(FAGMGGJEEDO.ACOBHJKPMJP))
				{
					return false;
				}
				if (!CPKPKOAKOFJ.Equals(FAGMGGJEEDO.CPKPKOAKOFJ))
				{
					return false;
				}
				if (!ALEJOJCODHF.Equals(FAGMGGJEEDO.ALEJOJCODHF))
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ALBOKFGPLGI Clone()
			{
				return new ALBOKFGPLGI(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= KCJHNLMIIPI.GetHashCode();
				num ^= AAGEALCPJJC.GetHashCode();
				num ^= LOCNHMJPPMC.GetHashCode();
				num ^= ACOBHJKPMJP.GetHashCode();
				num ^= CPKPKOAKOFJ.GetHashCode();
				num ^= ALEJOJCODHF.GetHashCode();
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
				KCJHNLMIIPI.WriteTo(ref PIDKCNDGKEF, PCNKIILHGFO);
				AAGEALCPJJC.WriteTo(ref PIDKCNDGKEF, BDNJHEJGGKO);
				LOCNHMJPPMC.WriteTo(ref PIDKCNDGKEF, MBCFMFCJGPB);
				ACOBHJKPMJP.WriteTo(ref PIDKCNDGKEF, BEFDLLILFNN);
				CPKPKOAKOFJ.WriteTo(ref PIDKCNDGKEF, DGMODIAHBID);
				ALEJOJCODHF.WriteTo(ref PIDKCNDGKEF, PAGCPANDGBA);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
						KCJHNLMIIPI.AddEntriesFrom(ref NJLELAOLJLP, PCNKIILHGFO);
						break;
					case 18u:
						AAGEALCPJJC.AddEntriesFrom(ref NJLELAOLJLP, BDNJHEJGGKO);
						break;
					case 26u:
						LOCNHMJPPMC.AddEntriesFrom(ref NJLELAOLJLP, MBCFMFCJGPB);
						break;
					case 34u:
						ACOBHJKPMJP.AddEntriesFrom(ref NJLELAOLJLP, BEFDLLILFNN);
						break;
					case 42u:
						CPKPKOAKOFJ.AddEntriesFrom(ref NJLELAOLJLP, DGMODIAHBID);
						break;
					case 50u:
						ALEJOJCODHF.AddEntriesFrom(ref NJLELAOLJLP, PAGCPANDGBA);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ALBOKFGPLGI(ALBOKFGPLGI FAGMGGJEEDO)
				: this()
			{
				KCJHNLMIIPI = FAGMGGJEEDO.KCJHNLMIIPI.Clone();
				AAGEALCPJJC = FAGMGGJEEDO.AAGEALCPJJC.Clone();
				LOCNHMJPPMC = FAGMGGJEEDO.LOCNHMJPPMC.Clone();
				ACOBHJKPMJP = FAGMGGJEEDO.ACOBHJKPMJP.Clone();
				CPKPKOAKOFJ = FAGMGGJEEDO.CPKPKOAKOFJ.Clone();
				ALEJOJCODHF = FAGMGGJEEDO.ALEJOJCODHF.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class HFEONDBAKJL : IMessage<HFEONDBAKJL>, IMessage, IEquatable<HFEONDBAKJL>, IDeepCloneable<HFEONDBAKJL>, IBufferMessage
		{
			private static readonly MessageParser<HFEONDBAKJL> MMNJJHHIGGP = new MessageParser<HFEONDBAKJL>(() => new HFEONDBAKJL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int HLIIALOLGHF = 1;

			private static readonly FieldCodec<int> GJNNOHOPGGH = FieldCodec.ForInt32(10u);

			private readonly RepeatedField<int> CABJNAKKGCD = new RepeatedField<int>();

			public const int CBDKANIEJJC = 2;

			private static readonly FieldCodec<uint> PIFGGAPLBCN = FieldCodec.ForUInt32(18u);

			private readonly RepeatedField<uint> LDJBBOBCAPM = new RepeatedField<uint>();

			public const int IAJLIFLGCGD = 3;

			private static readonly FieldCodec<uint> EPFNBHGMIGA = FieldCodec.ForUInt32(26u);

			private readonly RepeatedField<uint> BGNOFFFHIBB = new RepeatedField<uint>();

			public const int GOGLKOOFGGF = 4;

			private uint HDNFIKAOHFH;

			public const int BHPKEFCGCLK = 6;

			private int BPJMLFLHJJI;

			public const int LGJGEALGIBK = 7;

			private int JCGGNJMJEHE;

			public const int OKJONKNELJE = 8;

			private bool AOPLHCKKDNH;

			public const int DCDJLKHJAGD = 9;

			private uint OFCGCOIMKEG;

			public const int ANNJPEPIAIF = 10;

			private MLEJEHPJFID IJOIAHECPJF;

			public const int NGIOFDEEFMJ = 11;

			private NHAEKDIHIDA DHKFEAIOMCG;

			public const int ELDHKENNKOB = 12;

			private DCFKKPLKKBH CELEGGBNEGO;

			public const int PFOLMBFLKDL = 13;

			private JIGLFIMEOEF FCJHEHIAMOO;

			public const int CJAPAIHEHKK = 14;

			private NDALIIOONOD DMGCOCCGHDG;

			public const int LJELOEFONGG = 15;

			private BEGFPLLLFBN KHPEFIKGJGI;

			public const int CPJEJBFDPIO = 16;

			private uint NEGEGNCFEHN;

			public const int IJPHHHFONLD = 17;

			private DNGBGMJCCEB BNPFECJGOCG;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<HFEONDBAKJL> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(19);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<int> CBDDJEKDDMO => CABJNAKKGCD;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> MCACIJBFFEH => LDJBBOBCAPM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> OHMLMMPJKAD => BGNOFFFHIBB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint GCIBEMFJJKI
			{
				get
				{
					return HDNFIKAOHFH;
				}
				set
				{
					HDNFIKAOHFH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int FEEJPOONKEC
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
			public int OOPCDMFNNIE
			{
				get
				{
					return JCGGNJMJEHE;
				}
				set
				{
					JCGGNJMJEHE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HEOOJPLCFJB
			{
				get
				{
					return AOPLHCKKDNH;
				}
				set
				{
					AOPLHCKKDNH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint HCCEKGHIDPL
			{
				get
				{
					return OFCGCOIMKEG;
				}
				set
				{
					OFCGCOIMKEG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MLEJEHPJFID AAKDFMJOGPP
			{
				get
				{
					return IJOIAHECPJF;
				}
				set
				{
					IJOIAHECPJF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NHAEKDIHIDA ABCEKOGCODG
			{
				get
				{
					return DHKFEAIOMCG;
				}
				set
				{
					DHKFEAIOMCG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DCFKKPLKKBH PDEDIOGAIFD
			{
				get
				{
					return CELEGGBNEGO;
				}
				set
				{
					CELEGGBNEGO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JIGLFIMEOEF CENPEDNLFMG
			{
				get
				{
					return FCJHEHIAMOO;
				}
				set
				{
					FCJHEHIAMOO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NDALIIOONOD LGABGNCLEBF
			{
				get
				{
					return DMGCOCCGHDG;
				}
				set
				{
					DMGCOCCGHDG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BEGFPLLLFBN EMFNNDNKJDA
			{
				get
				{
					return KHPEFIKGJGI;
				}
				set
				{
					KHPEFIKGJGI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint CEAMKDOBBCD
			{
				get
				{
					return NEGEGNCFEHN;
				}
				set
				{
					NEGEGNCFEHN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DNGBGMJCCEB BNMIMODLHDJ
			{
				get
				{
					return BNPFECJGOCG;
				}
				set
				{
					BNPFECJGOCG = value;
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
			public HFEONDBAKJL()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(HFEONDBAKJL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				CABJNAKKGCD.Add(FAGMGGJEEDO.CABJNAKKGCD);
				LDJBBOBCAPM.Add(FAGMGGJEEDO.LDJBBOBCAPM);
				BGNOFFFHIBB.Add(FAGMGGJEEDO.BGNOFFFHIBB);
				if (FAGMGGJEEDO.GCIBEMFJJKI != 0)
				{
					GCIBEMFJJKI = FAGMGGJEEDO.GCIBEMFJJKI;
				}
				if (FAGMGGJEEDO.FEEJPOONKEC != 0)
				{
					FEEJPOONKEC = FAGMGGJEEDO.FEEJPOONKEC;
				}
				if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
				{
					OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
				}
				if (FAGMGGJEEDO.HEOOJPLCFJB)
				{
					HEOOJPLCFJB = FAGMGGJEEDO.HEOOJPLCFJB;
				}
				if (FAGMGGJEEDO.HCCEKGHIDPL != 0)
				{
					HCCEKGHIDPL = FAGMGGJEEDO.HCCEKGHIDPL;
				}
				if (FAGMGGJEEDO.IJOIAHECPJF != null)
				{
					if (IJOIAHECPJF == null)
					{
						AAKDFMJOGPP = new MLEJEHPJFID();
					}
					AAKDFMJOGPP.MergeFrom(FAGMGGJEEDO.AAKDFMJOGPP);
				}
				if (FAGMGGJEEDO.DHKFEAIOMCG != null)
				{
					if (DHKFEAIOMCG == null)
					{
						ABCEKOGCODG = new NHAEKDIHIDA();
					}
					ABCEKOGCODG.MergeFrom(FAGMGGJEEDO.ABCEKOGCODG);
				}
				if (FAGMGGJEEDO.CELEGGBNEGO != null)
				{
					if (CELEGGBNEGO == null)
					{
						PDEDIOGAIFD = new DCFKKPLKKBH();
					}
					PDEDIOGAIFD.MergeFrom(FAGMGGJEEDO.PDEDIOGAIFD);
				}
				if (FAGMGGJEEDO.FCJHEHIAMOO != null)
				{
					if (FCJHEHIAMOO == null)
					{
						CENPEDNLFMG = new JIGLFIMEOEF();
					}
					CENPEDNLFMG.MergeFrom(FAGMGGJEEDO.CENPEDNLFMG);
				}
				if (FAGMGGJEEDO.DMGCOCCGHDG != null)
				{
					if (DMGCOCCGHDG == null)
					{
						LGABGNCLEBF = new NDALIIOONOD();
					}
					LGABGNCLEBF.MergeFrom(FAGMGGJEEDO.LGABGNCLEBF);
				}
				if (FAGMGGJEEDO.KHPEFIKGJGI != null)
				{
					if (KHPEFIKGJGI == null)
					{
						EMFNNDNKJDA = new BEGFPLLLFBN();
					}
					EMFNNDNKJDA.MergeFrom(FAGMGGJEEDO.EMFNNDNKJDA);
				}
				if (FAGMGGJEEDO.CEAMKDOBBCD != 0)
				{
					CEAMKDOBBCD = FAGMGGJEEDO.CEAMKDOBBCD;
				}
				if (FAGMGGJEEDO.BNPFECJGOCG != null)
				{
					if (BNPFECJGOCG == null)
					{
						BNMIMODLHDJ = new DNGBGMJCCEB();
					}
					BNMIMODLHDJ.MergeFrom(FAGMGGJEEDO.BNMIMODLHDJ);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
						CABJNAKKGCD.AddEntriesFrom(ref NJLELAOLJLP, GJNNOHOPGGH);
						break;
					case 16u:
					case 18u:
						LDJBBOBCAPM.AddEntriesFrom(ref NJLELAOLJLP, PIFGGAPLBCN);
						break;
					case 24u:
					case 26u:
						BGNOFFFHIBB.AddEntriesFrom(ref NJLELAOLJLP, EPFNBHGMIGA);
						break;
					case 32u:
						GCIBEMFJJKI = NJLELAOLJLP.ReadUInt32();
						break;
					case 48u:
						FEEJPOONKEC = NJLELAOLJLP.ReadInt32();
						break;
					case 56u:
						OOPCDMFNNIE = NJLELAOLJLP.ReadInt32();
						break;
					case 64u:
						HEOOJPLCFJB = NJLELAOLJLP.ReadBool();
						break;
					case 72u:
						HCCEKGHIDPL = NJLELAOLJLP.ReadUInt32();
						break;
					case 82u:
						if (IJOIAHECPJF == null)
						{
							AAKDFMJOGPP = new MLEJEHPJFID();
						}
						NJLELAOLJLP.ReadMessage(AAKDFMJOGPP);
						break;
					case 90u:
						if (DHKFEAIOMCG == null)
						{
							ABCEKOGCODG = new NHAEKDIHIDA();
						}
						NJLELAOLJLP.ReadMessage(ABCEKOGCODG);
						break;
					case 98u:
						if (CELEGGBNEGO == null)
						{
							PDEDIOGAIFD = new DCFKKPLKKBH();
						}
						NJLELAOLJLP.ReadMessage(PDEDIOGAIFD);
						break;
					case 106u:
						if (FCJHEHIAMOO == null)
						{
							CENPEDNLFMG = new JIGLFIMEOEF();
						}
						NJLELAOLJLP.ReadMessage(CENPEDNLFMG);
						break;
					case 114u:
						if (DMGCOCCGHDG == null)
						{
							LGABGNCLEBF = new NDALIIOONOD();
						}
						NJLELAOLJLP.ReadMessage(LGABGNCLEBF);
						break;
					case 122u:
						if (KHPEFIKGJGI == null)
						{
							EMFNNDNKJDA = new BEGFPLLLFBN();
						}
						NJLELAOLJLP.ReadMessage(EMFNNDNKJDA);
						break;
					case 128u:
						CEAMKDOBBCD = NJLELAOLJLP.ReadUInt32();
						break;
					case 138u:
						if (BNPFECJGOCG == null)
						{
							BNMIMODLHDJ = new DNGBGMJCCEB();
						}
						NJLELAOLJLP.ReadMessage(BNMIMODLHDJ);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= CABJNAKKGCD.GetHashCode();
				num ^= LDJBBOBCAPM.GetHashCode();
				num ^= BGNOFFFHIBB.GetHashCode();
				if (GCIBEMFJJKI != 0)
				{
					num ^= GCIBEMFJJKI.GetHashCode();
				}
				if (FEEJPOONKEC != 0)
				{
					num ^= FEEJPOONKEC.GetHashCode();
				}
				if (OOPCDMFNNIE != 0)
				{
					num ^= OOPCDMFNNIE.GetHashCode();
				}
				if (HEOOJPLCFJB)
				{
					num ^= HEOOJPLCFJB.GetHashCode();
				}
				if (HCCEKGHIDPL != 0)
				{
					num ^= HCCEKGHIDPL.GetHashCode();
				}
				if (IJOIAHECPJF != null)
				{
					num ^= AAKDFMJOGPP.GetHashCode();
				}
				if (DHKFEAIOMCG != null)
				{
					num ^= ABCEKOGCODG.GetHashCode();
				}
				if (CELEGGBNEGO != null)
				{
					num ^= PDEDIOGAIFD.GetHashCode();
				}
				if (FCJHEHIAMOO != null)
				{
					num ^= CENPEDNLFMG.GetHashCode();
				}
				if (DMGCOCCGHDG != null)
				{
					num ^= LGABGNCLEBF.GetHashCode();
				}
				if (KHPEFIKGJGI != null)
				{
					num ^= EMFNNDNKJDA.GetHashCode();
				}
				if (CEAMKDOBBCD != 0)
				{
					num ^= CEAMKDOBBCD.GetHashCode();
				}
				if (BNPFECJGOCG != null)
				{
					num ^= BNMIMODLHDJ.GetHashCode();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(HFEONDBAKJL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!CABJNAKKGCD.Equals(FAGMGGJEEDO.CABJNAKKGCD))
				{
					return false;
				}
				if (!LDJBBOBCAPM.Equals(FAGMGGJEEDO.LDJBBOBCAPM))
				{
					return false;
				}
				if (!BGNOFFFHIBB.Equals(FAGMGGJEEDO.BGNOFFFHIBB))
				{
					return false;
				}
				if (GCIBEMFJJKI != FAGMGGJEEDO.GCIBEMFJJKI)
				{
					return false;
				}
				if (FEEJPOONKEC != FAGMGGJEEDO.FEEJPOONKEC)
				{
					return false;
				}
				if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
				{
					return false;
				}
				if (HEOOJPLCFJB != FAGMGGJEEDO.HEOOJPLCFJB)
				{
					return false;
				}
				if (HCCEKGHIDPL != FAGMGGJEEDO.HCCEKGHIDPL)
				{
					return false;
				}
				if (!object.Equals(AAKDFMJOGPP, FAGMGGJEEDO.AAKDFMJOGPP))
				{
					return false;
				}
				if (!object.Equals(ABCEKOGCODG, FAGMGGJEEDO.ABCEKOGCODG))
				{
					return false;
				}
				if (!object.Equals(PDEDIOGAIFD, FAGMGGJEEDO.PDEDIOGAIFD))
				{
					return false;
				}
				if (!object.Equals(CENPEDNLFMG, FAGMGGJEEDO.CENPEDNLFMG))
				{
					return false;
				}
				if (!object.Equals(LGABGNCLEBF, FAGMGGJEEDO.LGABGNCLEBF))
				{
					return false;
				}
				if (!object.Equals(EMFNNDNKJDA, FAGMGGJEEDO.EMFNNDNKJDA))
				{
					return false;
				}
				if (CEAMKDOBBCD != FAGMGGJEEDO.CEAMKDOBBCD)
				{
					return false;
				}
				if (!object.Equals(BNMIMODLHDJ, FAGMGGJEEDO.BNMIMODLHDJ))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				CABJNAKKGCD.WriteTo(ref PIDKCNDGKEF, GJNNOHOPGGH);
				LDJBBOBCAPM.WriteTo(ref PIDKCNDGKEF, PIFGGAPLBCN);
				BGNOFFFHIBB.WriteTo(ref PIDKCNDGKEF, EPFNBHGMIGA);
				if (GCIBEMFJJKI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(GCIBEMFJJKI);
				}
				if (FEEJPOONKEC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteInt32(FEEJPOONKEC);
				}
				if (OOPCDMFNNIE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteInt32(OOPCDMFNNIE);
				}
				if (HEOOJPLCFJB)
				{
					PIDKCNDGKEF.WriteRawTag(64);
					PIDKCNDGKEF.WriteBool(HEOOJPLCFJB);
				}
				if (HCCEKGHIDPL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(72);
					PIDKCNDGKEF.WriteUInt32(HCCEKGHIDPL);
				}
				if (IJOIAHECPJF != null)
				{
					PIDKCNDGKEF.WriteRawTag(82);
					PIDKCNDGKEF.WriteMessage(AAKDFMJOGPP);
				}
				if (DHKFEAIOMCG != null)
				{
					PIDKCNDGKEF.WriteRawTag(90);
					PIDKCNDGKEF.WriteMessage(ABCEKOGCODG);
				}
				if (CELEGGBNEGO != null)
				{
					PIDKCNDGKEF.WriteRawTag(98);
					PIDKCNDGKEF.WriteMessage(PDEDIOGAIFD);
				}
				if (FCJHEHIAMOO != null)
				{
					PIDKCNDGKEF.WriteRawTag(106);
					PIDKCNDGKEF.WriteMessage(CENPEDNLFMG);
				}
				if (DMGCOCCGHDG != null)
				{
					PIDKCNDGKEF.WriteRawTag(114);
					PIDKCNDGKEF.WriteMessage(LGABGNCLEBF);
				}
				if (KHPEFIKGJGI != null)
				{
					PIDKCNDGKEF.WriteRawTag(122);
					PIDKCNDGKEF.WriteMessage(EMFNNDNKJDA);
				}
				if (CEAMKDOBBCD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(128, 1);
					PIDKCNDGKEF.WriteUInt32(CEAMKDOBBCD);
				}
				if (BNPFECJGOCG != null)
				{
					PIDKCNDGKEF.WriteRawTag(138, 1);
					PIDKCNDGKEF.WriteMessage(BNMIMODLHDJ);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HFEONDBAKJL(HFEONDBAKJL FAGMGGJEEDO)
				: this()
			{
				CABJNAKKGCD = FAGMGGJEEDO.CABJNAKKGCD.Clone();
				LDJBBOBCAPM = FAGMGGJEEDO.LDJBBOBCAPM.Clone();
				BGNOFFFHIBB = FAGMGGJEEDO.BGNOFFFHIBB.Clone();
				HDNFIKAOHFH = FAGMGGJEEDO.HDNFIKAOHFH;
				BPJMLFLHJJI = FAGMGGJEEDO.BPJMLFLHJJI;
				JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
				AOPLHCKKDNH = FAGMGGJEEDO.AOPLHCKKDNH;
				OFCGCOIMKEG = FAGMGGJEEDO.OFCGCOIMKEG;
				IJOIAHECPJF = ((FAGMGGJEEDO.IJOIAHECPJF != null) ? FAGMGGJEEDO.IJOIAHECPJF.Clone() : null);
				DHKFEAIOMCG = ((FAGMGGJEEDO.DHKFEAIOMCG != null) ? FAGMGGJEEDO.DHKFEAIOMCG.Clone() : null);
				CELEGGBNEGO = ((FAGMGGJEEDO.CELEGGBNEGO != null) ? FAGMGGJEEDO.CELEGGBNEGO.Clone() : null);
				FCJHEHIAMOO = ((FAGMGGJEEDO.FCJHEHIAMOO != null) ? FAGMGGJEEDO.FCJHEHIAMOO.Clone() : null);
				DMGCOCCGHDG = ((FAGMGGJEEDO.DMGCOCCGHDG != null) ? FAGMGGJEEDO.DMGCOCCGHDG.Clone() : null);
				KHPEFIKGJGI = ((FAGMGGJEEDO.KHPEFIKGJGI != null) ? FAGMGGJEEDO.KHPEFIKGJGI.Clone() : null);
				NEGEGNCFEHN = FAGMGGJEEDO.NEGEGNCFEHN;
				BNPFECJGOCG = ((FAGMGGJEEDO.BNPFECJGOCG != null) ? FAGMGGJEEDO.BNPFECJGOCG.Clone() : null);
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
			public HFEONDBAKJL Clone()
			{
				return new HFEONDBAKJL(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HFEONDBAKJL);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += CABJNAKKGCD.CalculateSize(GJNNOHOPGGH);
				num += LDJBBOBCAPM.CalculateSize(PIFGGAPLBCN);
				num += BGNOFFFHIBB.CalculateSize(EPFNBHGMIGA);
				if (GCIBEMFJJKI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GCIBEMFJJKI);
				}
				if (FEEJPOONKEC != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(FEEJPOONKEC);
				}
				if (OOPCDMFNNIE != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(OOPCDMFNNIE);
				}
				if (HEOOJPLCFJB)
				{
					num += 2;
				}
				if (HCCEKGHIDPL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HCCEKGHIDPL);
				}
				if (IJOIAHECPJF != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(AAKDFMJOGPP);
				}
				if (DHKFEAIOMCG != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(ABCEKOGCODG);
				}
				if (CELEGGBNEGO != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(PDEDIOGAIFD);
				}
				if (FCJHEHIAMOO != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CENPEDNLFMG);
				}
				if (DMGCOCCGHDG != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LGABGNCLEBF);
				}
				if (KHPEFIKGJGI != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(EMFNNDNKJDA);
				}
				if (CEAMKDOBBCD != 0)
				{
					num += 2 + CodedOutputStream.ComputeUInt32Size(CEAMKDOBBCD);
				}
				if (BNPFECJGOCG != null)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(BNMIMODLHDJ);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class IKLHJJEHJDE : IMessage<IKLHJJEHJDE>, IMessage, IEquatable<IKLHJJEHJDE>, IDeepCloneable<IKLHJJEHJDE>, IBufferMessage
		{
			private static readonly MessageParser<IKLHJJEHJDE> MMNJJHHIGGP = new MessageParser<IKLHJJEHJDE>(() => new IKLHJJEHJDE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BJDGGEFLBFF = 1;

			private uint AMNPIGBKFCJ;

			public const int MIEOHHEGMIH = 2;

			private uint NAJBBPEDLOM;

			public const int FPBFEMEAENC = 3;

			private int FFBDCNBGFPM;

			public const int FKLKIJGCJOL = 4;

			private static readonly FieldCodec<uint> PCMJMJEOOIN = FieldCodec.ForUInt32(34u);

			private readonly RepeatedField<uint> HODGPJMHFCG = new RepeatedField<uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<IKLHJJEHJDE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(20);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BHHDFGNPJGE
			{
				get
				{
					return AMNPIGBKFCJ;
				}
				set
				{
					AMNPIGBKFCJ = value;
				}
			}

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
			public int GIHKAGKCKEL
			{
				get
				{
					return FFBDCNBGFPM;
				}
				set
				{
					FFBDCNBGFPM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> BDLBLCAEKGM => HODGPJMHFCG;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IKLHJJEHJDE);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BHHDFGNPJGE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BHHDFGNPJGE);
				}
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (GIHKAGKCKEL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt32(GIHKAGKCKEL);
				}
				HODGPJMHFCG.WriteTo(ref PIDKCNDGKEF, PCMJMJEOOIN);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(IKLHJJEHJDE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BHHDFGNPJGE != 0)
					{
						BHHDFGNPJGE = FAGMGGJEEDO.BHHDFGNPJGE;
					}
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.GIHKAGKCKEL != 0)
					{
						GIHKAGKCKEL = FAGMGGJEEDO.GIHKAGKCKEL;
					}
					HODGPJMHFCG.Add(FAGMGGJEEDO.HODGPJMHFCG);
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
			public IKLHJJEHJDE()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IKLHJJEHJDE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BHHDFGNPJGE != FAGMGGJEEDO.BHHDFGNPJGE)
				{
					return false;
				}
				if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
				{
					return false;
				}
				if (GIHKAGKCKEL != FAGMGGJEEDO.GIHKAGKCKEL)
				{
					return false;
				}
				if (!HODGPJMHFCG.Equals(FAGMGGJEEDO.HODGPJMHFCG))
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
						BHHDFGNPJGE = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						GIHKAGKCKEL = NJLELAOLJLP.ReadInt32();
						break;
					case 32u:
					case 34u:
						HODGPJMHFCG.AddEntriesFrom(ref NJLELAOLJLP, PCMJMJEOOIN);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BHHDFGNPJGE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BHHDFGNPJGE);
				}
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (GIHKAGKCKEL != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(GIHKAGKCKEL);
				}
				num += HODGPJMHFCG.CalculateSize(PCMJMJEOOIN);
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
				if (BHHDFGNPJGE != 0)
				{
					num ^= BHHDFGNPJGE.GetHashCode();
				}
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (GIHKAGKCKEL != 0)
				{
					num ^= GIHKAGKCKEL.GetHashCode();
				}
				num ^= HODGPJMHFCG.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IKLHJJEHJDE Clone()
			{
				return new IKLHJJEHJDE(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IKLHJJEHJDE(IKLHJJEHJDE FAGMGGJEEDO)
				: this()
			{
				AMNPIGBKFCJ = FAGMGGJEEDO.AMNPIGBKFCJ;
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				FFBDCNBGFPM = FAGMGGJEEDO.FFBDCNBGFPM;
				HODGPJMHFCG = FAGMGGJEEDO.HODGPJMHFCG.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		public sealed class DNGBGMJCCEB : IMessage<DNGBGMJCCEB>, IMessage, IEquatable<DNGBGMJCCEB>, IDeepCloneable<DNGBGMJCCEB>, IBufferMessage
		{
			private static readonly MessageParser<DNGBGMJCCEB> MMNJJHHIGGP = new MessageParser<DNGBGMJCCEB>(() => new DNGBGMJCCEB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GOGLKOOFGGF = 1;

			private uint HDNFIKAOHFH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<DNGBGMJCCEB> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(21);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint GCIBEMFJJKI
			{
				get
				{
					return HDNFIKAOHFH;
				}
				set
				{
					HDNFIKAOHFH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (GCIBEMFJJKI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GCIBEMFJJKI);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DNGBGMJCCEB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.GCIBEMFJJKI != 0)
					{
						GCIBEMFJJKI = FAGMGGJEEDO.GCIBEMFJJKI;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DNGBGMJCCEB(DNGBGMJCCEB FAGMGGJEEDO)
				: this()
			{
				HDNFIKAOHFH = FAGMGGJEEDO.HDNFIKAOHFH;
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
				return Equals(FAGMGGJEEDO as DNGBGMJCCEB);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DNGBGMJCCEB()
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
				if (GCIBEMFJJKI != 0)
				{
					num ^= GCIBEMFJJKI.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DNGBGMJCCEB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (GCIBEMFJJKI != FAGMGGJEEDO.GCIBEMFJJKI)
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (GCIBEMFJJKI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(GCIBEMFJJKI);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DNGBGMJCCEB Clone()
			{
				return new DNGBGMJCCEB(this);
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
						GCIBEMFJJKI = NJLELAOLJLP.ReadUInt32();
					}
				}
			}
		}

		public sealed class ENENDJDIENG : IMessage<ENENDJDIENG>, IMessage, IEquatable<ENENDJDIENG>, IDeepCloneable<ENENDJDIENG>, IBufferMessage
		{
			private static readonly MessageParser<ENENDJDIENG> MMNJJHHIGGP = new MessageParser<ENENDJDIENG>(() => new ENENDJDIENG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MNPENAALIHL = 1;

			private static readonly MapField<uint, IKLHJJEHJDE>.Codec FADAECCACIA = new MapField<uint, IKLHJJEHJDE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, IKLHJJEHJDE.IDHIIDONIOL), 10u);

			private readonly MapField<uint, IKLHJJEHJDE> NPKOIOAEPJM = new MapField<uint, IKLHJJEHJDE>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ENENDJDIENG> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(22);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, IKLHJJEHJDE> KGCDLFIHNCC => NPKOIOAEPJM;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(ENENDJDIENG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!KGCDLFIHNCC.Equals(FAGMGGJEEDO.KGCDLFIHNCC))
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
			public ENENDJDIENG(ENENDJDIENG FAGMGGJEEDO)
				: this()
			{
				NPKOIOAEPJM = FAGMGGJEEDO.NPKOIOAEPJM.Clone();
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
			public override int GetHashCode()
			{
				int num = 1;
				num ^= KGCDLFIHNCC.GetHashCode();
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
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						NPKOIOAEPJM.AddEntriesFrom(ref NJLELAOLJLP, FADAECCACIA);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(ENENDJDIENG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					NPKOIOAEPJM.Add(FAGMGGJEEDO.NPKOIOAEPJM);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += NPKOIOAEPJM.CalculateSize(FADAECCACIA);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ENENDJDIENG()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as ENENDJDIENG);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				NPKOIOAEPJM.WriteTo(ref PIDKCNDGKEF, FADAECCACIA);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ENENDJDIENG Clone()
			{
				return new ENENDJDIENG(this);
			}
		}

		public sealed class NMHOENPEMLB : IMessage<NMHOENPEMLB>, IMessage, IEquatable<NMHOENPEMLB>, IDeepCloneable<NMHOENPEMLB>, IBufferMessage
		{
			private static readonly MessageParser<NMHOENPEMLB> MMNJJHHIGGP = new MessageParser<NMHOENPEMLB>(() => new NMHOENPEMLB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LKMFBFFEDAK = 3;

			private uint JIBLHLBHOCC;

			public const int PONOKGEPKOG = 4;

			private uint ANKENFMPIKA;

			public const int ANNJPEPIAIF = 10;

			private MLEJEHPJFID IJOIAHECPJF;

			public const int NGIOFDEEFMJ = 11;

			private NHAEKDIHIDA DHKFEAIOMCG;

			public const int ELDHKENNKOB = 12;

			private DCFKKPLKKBH CELEGGBNEGO;

			public const int PFOLMBFLKDL = 13;

			private JIGLFIMEOEF FCJHEHIAMOO;

			public const int CJAPAIHEHKK = 15;

			private NDALIIOONOD DMGCOCCGHDG;

			public const int DPAACFHMKBJ = 16;

			private HNAFMFPLIFC AGHKOBLOJJO;

			public const int HAGLBAKGCFK = 17;

			private MEICBKILDEM JENIEICNGEE;

			public const int LGGHMEGCALN = 18;

			private uint MJLALMLBKDN;

			public const int FHJLGAMGKCH = 19;

			private uint OLPPBGKIJIO;

			public const int NHPLPHHFBGN = 20;

			private static readonly FieldCodec<HFEONDBAKJL> IPJNPCEMHLA = FieldCodec.ForMessage(162u, HFEONDBAKJL.IDHIIDONIOL);

			private readonly RepeatedField<HFEONDBAKJL> EPJEIMAJLHM = new RepeatedField<HFEONDBAKJL>();

			public const int MNPENAALIHL = 21;

			private static readonly MapField<uint, IKLHJJEHJDE>.Codec FADAECCACIA = new MapField<uint, IKLHJJEHJDE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, IKLHJJEHJDE.IDHIIDONIOL), 170u);

			private readonly MapField<uint, IKLHJJEHJDE> NPKOIOAEPJM = new MapField<uint, IKLHJJEHJDE>();

			public const int KNPLGCJIAMO = 22;

			private long FNBDIEJNGMI;

			public const int INDNNHNPIAI = 23;

			private static readonly MapField<uint, EAPPPOANJFB>.Codec KKMMKOBEFGO = new MapField<uint, EAPPPOANJFB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EAPPPOANJFB.IDHIIDONIOL), 186u);

			private readonly MapField<uint, EAPPPOANJFB> PDLPLEHHBNM = new MapField<uint, EAPPPOANJFB>();

			public const int LJELOEFONGG = 24;

			private BEGFPLLLFBN KHPEFIKGJGI;

			public const int KIGIIHGLEEP = 25;

			private static readonly FieldCodec<uint> MOODPOODOKP = FieldCodec.ForUInt32(202u);

			private readonly RepeatedField<uint> BJPKBPIAHOK = new RepeatedField<uint>();

			public const int IJPHHHFONLD = 26;

			private ENENDJDIENG BNPFECJGOCG;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NMHOENPEMLB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(23);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint GICFPAGICGE
			{
				get
				{
					return JIBLHLBHOCC;
				}
				set
				{
					JIBLHLBHOCC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint KKKCENBMFKI
			{
				get
				{
					return ANKENFMPIKA;
				}
				set
				{
					ANKENFMPIKA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MLEJEHPJFID AAKDFMJOGPP
			{
				get
				{
					return IJOIAHECPJF;
				}
				set
				{
					IJOIAHECPJF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NHAEKDIHIDA ABCEKOGCODG
			{
				get
				{
					return DHKFEAIOMCG;
				}
				set
				{
					DHKFEAIOMCG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DCFKKPLKKBH PDEDIOGAIFD
			{
				get
				{
					return CELEGGBNEGO;
				}
				set
				{
					CELEGGBNEGO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JIGLFIMEOEF CENPEDNLFMG
			{
				get
				{
					return FCJHEHIAMOO;
				}
				set
				{
					FCJHEHIAMOO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NDALIIOONOD LGABGNCLEBF
			{
				get
				{
					return DMGCOCCGHDG;
				}
				set
				{
					DMGCOCCGHDG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HNAFMFPLIFC EEILNLOJNIB
			{
				get
				{
					return AGHKOBLOJJO;
				}
				set
				{
					AGHKOBLOJJO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MEICBKILDEM ELBNPLJHEPB
			{
				get
				{
					return JENIEICNGEE;
				}
				set
				{
					JENIEICNGEE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OBABGIKACIM
			{
				get
				{
					return MJLALMLBKDN;
				}
				set
				{
					MJLALMLBKDN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint DKHBOGAMFFE
			{
				get
				{
					return OLPPBGKIJIO;
				}
				set
				{
					OLPPBGKIJIO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<HFEONDBAKJL> DPCNIDBNKFH => EPJEIMAJLHM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, IKLHJJEHJDE> KGCDLFIHNCC => NPKOIOAEPJM;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public long IDCDOBMGOKG
			{
				get
				{
					return FNBDIEJNGMI;
				}
				set
				{
					FNBDIEJNGMI = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, EAPPPOANJFB> MBNFBPMPMDP => PDLPLEHHBNM;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BEGFPLLLFBN EMFNNDNKJDA
			{
				get
				{
					return KHPEFIKGJGI;
				}
				set
				{
					KHPEFIKGJGI = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> HCFAGDCIOPN => BJPKBPIAHOK;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ENENDJDIENG BNMIMODLHDJ
			{
				get
				{
					return BNPFECJGOCG;
				}
				set
				{
					BNPFECJGOCG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(NMHOENPEMLB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.GICFPAGICGE != 0)
				{
					GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
				}
				if (FAGMGGJEEDO.KKKCENBMFKI != 0)
				{
					KKKCENBMFKI = FAGMGGJEEDO.KKKCENBMFKI;
				}
				if (FAGMGGJEEDO.IJOIAHECPJF != null)
				{
					if (IJOIAHECPJF == null)
					{
						AAKDFMJOGPP = new MLEJEHPJFID();
					}
					AAKDFMJOGPP.MergeFrom(FAGMGGJEEDO.AAKDFMJOGPP);
				}
				if (FAGMGGJEEDO.DHKFEAIOMCG != null)
				{
					if (DHKFEAIOMCG == null)
					{
						ABCEKOGCODG = new NHAEKDIHIDA();
					}
					ABCEKOGCODG.MergeFrom(FAGMGGJEEDO.ABCEKOGCODG);
				}
				if (FAGMGGJEEDO.CELEGGBNEGO != null)
				{
					if (CELEGGBNEGO == null)
					{
						PDEDIOGAIFD = new DCFKKPLKKBH();
					}
					PDEDIOGAIFD.MergeFrom(FAGMGGJEEDO.PDEDIOGAIFD);
				}
				if (FAGMGGJEEDO.FCJHEHIAMOO != null)
				{
					if (FCJHEHIAMOO == null)
					{
						CENPEDNLFMG = new JIGLFIMEOEF();
					}
					CENPEDNLFMG.MergeFrom(FAGMGGJEEDO.CENPEDNLFMG);
				}
				if (FAGMGGJEEDO.DMGCOCCGHDG != null)
				{
					if (DMGCOCCGHDG == null)
					{
						LGABGNCLEBF = new NDALIIOONOD();
					}
					LGABGNCLEBF.MergeFrom(FAGMGGJEEDO.LGABGNCLEBF);
				}
				if (FAGMGGJEEDO.AGHKOBLOJJO != null)
				{
					if (AGHKOBLOJJO == null)
					{
						EEILNLOJNIB = new HNAFMFPLIFC();
					}
					EEILNLOJNIB.MergeFrom(FAGMGGJEEDO.EEILNLOJNIB);
				}
				if (FAGMGGJEEDO.ELBNPLJHEPB != MEICBKILDEM.Normal)
				{
					ELBNPLJHEPB = FAGMGGJEEDO.ELBNPLJHEPB;
				}
				if (FAGMGGJEEDO.OBABGIKACIM != 0)
				{
					OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
				}
				if (FAGMGGJEEDO.DKHBOGAMFFE != 0)
				{
					DKHBOGAMFFE = FAGMGGJEEDO.DKHBOGAMFFE;
				}
				EPJEIMAJLHM.Add(FAGMGGJEEDO.EPJEIMAJLHM);
				NPKOIOAEPJM.Add(FAGMGGJEEDO.NPKOIOAEPJM);
				if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
				{
					IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
				}
				PDLPLEHHBNM.Add(FAGMGGJEEDO.PDLPLEHHBNM);
				if (FAGMGGJEEDO.KHPEFIKGJGI != null)
				{
					if (KHPEFIKGJGI == null)
					{
						EMFNNDNKJDA = new BEGFPLLLFBN();
					}
					EMFNNDNKJDA.MergeFrom(FAGMGGJEEDO.EMFNNDNKJDA);
				}
				BJPKBPIAHOK.Add(FAGMGGJEEDO.BJPKBPIAHOK);
				if (FAGMGGJEEDO.BNPFECJGOCG != null)
				{
					if (BNPFECJGOCG == null)
					{
						BNMIMODLHDJ = new ENENDJDIENG();
					}
					BNMIMODLHDJ.MergeFrom(FAGMGGJEEDO.BNMIMODLHDJ);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NMHOENPEMLB()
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NMHOENPEMLB Clone()
			{
				return new NMHOENPEMLB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (GICFPAGICGE != 0)
				{
					num ^= GICFPAGICGE.GetHashCode();
				}
				if (KKKCENBMFKI != 0)
				{
					num ^= KKKCENBMFKI.GetHashCode();
				}
				if (IJOIAHECPJF != null)
				{
					num ^= AAKDFMJOGPP.GetHashCode();
				}
				if (DHKFEAIOMCG != null)
				{
					num ^= ABCEKOGCODG.GetHashCode();
				}
				if (CELEGGBNEGO != null)
				{
					num ^= PDEDIOGAIFD.GetHashCode();
				}
				if (FCJHEHIAMOO != null)
				{
					num ^= CENPEDNLFMG.GetHashCode();
				}
				if (DMGCOCCGHDG != null)
				{
					num ^= LGABGNCLEBF.GetHashCode();
				}
				if (AGHKOBLOJJO != null)
				{
					num ^= EEILNLOJNIB.GetHashCode();
				}
				if (ELBNPLJHEPB != MEICBKILDEM.Normal)
				{
					num ^= ELBNPLJHEPB.GetHashCode();
				}
				if (OBABGIKACIM != 0)
				{
					num ^= OBABGIKACIM.GetHashCode();
				}
				if (DKHBOGAMFFE != 0)
				{
					num ^= DKHBOGAMFFE.GetHashCode();
				}
				num ^= EPJEIMAJLHM.GetHashCode();
				num ^= KGCDLFIHNCC.GetHashCode();
				if (IDCDOBMGOKG != 0L)
				{
					num ^= IDCDOBMGOKG.GetHashCode();
				}
				num ^= MBNFBPMPMDP.GetHashCode();
				if (KHPEFIKGJGI != null)
				{
					num ^= EMFNNDNKJDA.GetHashCode();
				}
				num ^= BJPKBPIAHOK.GetHashCode();
				if (BNPFECJGOCG != null)
				{
					num ^= BNMIMODLHDJ.GetHashCode();
				}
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
					case 24u:
						GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						KKKCENBMFKI = NJLELAOLJLP.ReadUInt32();
						break;
					case 82u:
						if (IJOIAHECPJF == null)
						{
							AAKDFMJOGPP = new MLEJEHPJFID();
						}
						NJLELAOLJLP.ReadMessage(AAKDFMJOGPP);
						break;
					case 90u:
						if (DHKFEAIOMCG == null)
						{
							ABCEKOGCODG = new NHAEKDIHIDA();
						}
						NJLELAOLJLP.ReadMessage(ABCEKOGCODG);
						break;
					case 98u:
						if (CELEGGBNEGO == null)
						{
							PDEDIOGAIFD = new DCFKKPLKKBH();
						}
						NJLELAOLJLP.ReadMessage(PDEDIOGAIFD);
						break;
					case 106u:
						if (FCJHEHIAMOO == null)
						{
							CENPEDNLFMG = new JIGLFIMEOEF();
						}
						NJLELAOLJLP.ReadMessage(CENPEDNLFMG);
						break;
					case 122u:
						if (DMGCOCCGHDG == null)
						{
							LGABGNCLEBF = new NDALIIOONOD();
						}
						NJLELAOLJLP.ReadMessage(LGABGNCLEBF);
						break;
					case 130u:
						if (AGHKOBLOJJO == null)
						{
							EEILNLOJNIB = new HNAFMFPLIFC();
						}
						NJLELAOLJLP.ReadMessage(EEILNLOJNIB);
						break;
					case 136u:
						ELBNPLJHEPB = (MEICBKILDEM)NJLELAOLJLP.ReadEnum();
						break;
					case 144u:
						OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
						break;
					case 152u:
						DKHBOGAMFFE = NJLELAOLJLP.ReadUInt32();
						break;
					case 162u:
						EPJEIMAJLHM.AddEntriesFrom(ref NJLELAOLJLP, IPJNPCEMHLA);
						break;
					case 170u:
						NPKOIOAEPJM.AddEntriesFrom(ref NJLELAOLJLP, FADAECCACIA);
						break;
					case 176u:
						IDCDOBMGOKG = NJLELAOLJLP.ReadInt64();
						break;
					case 186u:
						PDLPLEHHBNM.AddEntriesFrom(ref NJLELAOLJLP, KKMMKOBEFGO);
						break;
					case 194u:
						if (KHPEFIKGJGI == null)
						{
							EMFNNDNKJDA = new BEGFPLLLFBN();
						}
						NJLELAOLJLP.ReadMessage(EMFNNDNKJDA);
						break;
					case 200u:
					case 202u:
						BJPKBPIAHOK.AddEntriesFrom(ref NJLELAOLJLP, MOODPOODOKP);
						break;
					case 210u:
						if (BNPFECJGOCG == null)
						{
							BNMIMODLHDJ = new ENENDJDIENG();
						}
						NJLELAOLJLP.ReadMessage(BNMIMODLHDJ);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NMHOENPEMLB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
				{
					return false;
				}
				if (KKKCENBMFKI != FAGMGGJEEDO.KKKCENBMFKI)
				{
					return false;
				}
				if (!object.Equals(AAKDFMJOGPP, FAGMGGJEEDO.AAKDFMJOGPP))
				{
					return false;
				}
				if (!object.Equals(ABCEKOGCODG, FAGMGGJEEDO.ABCEKOGCODG))
				{
					return false;
				}
				if (!object.Equals(PDEDIOGAIFD, FAGMGGJEEDO.PDEDIOGAIFD))
				{
					return false;
				}
				if (!object.Equals(CENPEDNLFMG, FAGMGGJEEDO.CENPEDNLFMG))
				{
					return false;
				}
				if (!object.Equals(LGABGNCLEBF, FAGMGGJEEDO.LGABGNCLEBF))
				{
					return false;
				}
				if (!object.Equals(EEILNLOJNIB, FAGMGGJEEDO.EEILNLOJNIB))
				{
					return false;
				}
				if (ELBNPLJHEPB != FAGMGGJEEDO.ELBNPLJHEPB)
				{
					return false;
				}
				if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
				{
					return false;
				}
				if (DKHBOGAMFFE != FAGMGGJEEDO.DKHBOGAMFFE)
				{
					return false;
				}
				if (!EPJEIMAJLHM.Equals(FAGMGGJEEDO.EPJEIMAJLHM))
				{
					return false;
				}
				if (!KGCDLFIHNCC.Equals(FAGMGGJEEDO.KGCDLFIHNCC))
				{
					return false;
				}
				if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
				{
					return false;
				}
				if (!MBNFBPMPMDP.Equals(FAGMGGJEEDO.MBNFBPMPMDP))
				{
					return false;
				}
				if (!object.Equals(EMFNNDNKJDA, FAGMGGJEEDO.EMFNNDNKJDA))
				{
					return false;
				}
				if (!BJPKBPIAHOK.Equals(FAGMGGJEEDO.BJPKBPIAHOK))
				{
					return false;
				}
				if (!object.Equals(BNMIMODLHDJ, FAGMGGJEEDO.BNMIMODLHDJ))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NMHOENPEMLB);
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
				if (GICFPAGICGE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
				}
				if (KKKCENBMFKI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KKKCENBMFKI);
				}
				if (IJOIAHECPJF != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(AAKDFMJOGPP);
				}
				if (DHKFEAIOMCG != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(ABCEKOGCODG);
				}
				if (CELEGGBNEGO != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(PDEDIOGAIFD);
				}
				if (FCJHEHIAMOO != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CENPEDNLFMG);
				}
				if (DMGCOCCGHDG != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LGABGNCLEBF);
				}
				if (AGHKOBLOJJO != null)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(EEILNLOJNIB);
				}
				if (ELBNPLJHEPB != MEICBKILDEM.Normal)
				{
					num += 2 + CodedOutputStream.ComputeEnumSize((int)ELBNPLJHEPB);
				}
				if (OBABGIKACIM != 0)
				{
					num += 2 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
				}
				if (DKHBOGAMFFE != 0)
				{
					num += 2 + CodedOutputStream.ComputeUInt32Size(DKHBOGAMFFE);
				}
				num += EPJEIMAJLHM.CalculateSize(IPJNPCEMHLA);
				num += NPKOIOAEPJM.CalculateSize(FADAECCACIA);
				if (IDCDOBMGOKG != 0L)
				{
					num += 2 + CodedOutputStream.ComputeInt64Size(IDCDOBMGOKG);
				}
				num += PDLPLEHHBNM.CalculateSize(KKMMKOBEFGO);
				if (KHPEFIKGJGI != null)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(EMFNNDNKJDA);
				}
				num += BJPKBPIAHOK.CalculateSize(MOODPOODOKP);
				if (BNPFECJGOCG != null)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(BNMIMODLHDJ);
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
				if (GICFPAGICGE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
				}
				if (KKKCENBMFKI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(KKKCENBMFKI);
				}
				if (IJOIAHECPJF != null)
				{
					PIDKCNDGKEF.WriteRawTag(82);
					PIDKCNDGKEF.WriteMessage(AAKDFMJOGPP);
				}
				if (DHKFEAIOMCG != null)
				{
					PIDKCNDGKEF.WriteRawTag(90);
					PIDKCNDGKEF.WriteMessage(ABCEKOGCODG);
				}
				if (CELEGGBNEGO != null)
				{
					PIDKCNDGKEF.WriteRawTag(98);
					PIDKCNDGKEF.WriteMessage(PDEDIOGAIFD);
				}
				if (FCJHEHIAMOO != null)
				{
					PIDKCNDGKEF.WriteRawTag(106);
					PIDKCNDGKEF.WriteMessage(CENPEDNLFMG);
				}
				if (DMGCOCCGHDG != null)
				{
					PIDKCNDGKEF.WriteRawTag(122);
					PIDKCNDGKEF.WriteMessage(LGABGNCLEBF);
				}
				if (AGHKOBLOJJO != null)
				{
					PIDKCNDGKEF.WriteRawTag(130, 1);
					PIDKCNDGKEF.WriteMessage(EEILNLOJNIB);
				}
				if (ELBNPLJHEPB != MEICBKILDEM.Normal)
				{
					PIDKCNDGKEF.WriteRawTag(136, 1);
					PIDKCNDGKEF.WriteEnum((int)ELBNPLJHEPB);
				}
				if (OBABGIKACIM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(144, 1);
					PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
				}
				if (DKHBOGAMFFE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(152, 1);
					PIDKCNDGKEF.WriteUInt32(DKHBOGAMFFE);
				}
				EPJEIMAJLHM.WriteTo(ref PIDKCNDGKEF, IPJNPCEMHLA);
				NPKOIOAEPJM.WriteTo(ref PIDKCNDGKEF, FADAECCACIA);
				if (IDCDOBMGOKG != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(176, 1);
					PIDKCNDGKEF.WriteInt64(IDCDOBMGOKG);
				}
				PDLPLEHHBNM.WriteTo(ref PIDKCNDGKEF, KKMMKOBEFGO);
				if (KHPEFIKGJGI != null)
				{
					PIDKCNDGKEF.WriteRawTag(194, 1);
					PIDKCNDGKEF.WriteMessage(EMFNNDNKJDA);
				}
				BJPKBPIAHOK.WriteTo(ref PIDKCNDGKEF, MOODPOODOKP);
				if (BNPFECJGOCG != null)
				{
					PIDKCNDGKEF.WriteRawTag(210, 1);
					PIDKCNDGKEF.WriteMessage(BNMIMODLHDJ);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NMHOENPEMLB(NMHOENPEMLB FAGMGGJEEDO)
				: this()
			{
				JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
				ANKENFMPIKA = FAGMGGJEEDO.ANKENFMPIKA;
				IJOIAHECPJF = ((FAGMGGJEEDO.IJOIAHECPJF != null) ? FAGMGGJEEDO.IJOIAHECPJF.Clone() : null);
				DHKFEAIOMCG = ((FAGMGGJEEDO.DHKFEAIOMCG != null) ? FAGMGGJEEDO.DHKFEAIOMCG.Clone() : null);
				CELEGGBNEGO = ((FAGMGGJEEDO.CELEGGBNEGO != null) ? FAGMGGJEEDO.CELEGGBNEGO.Clone() : null);
				FCJHEHIAMOO = ((FAGMGGJEEDO.FCJHEHIAMOO != null) ? FAGMGGJEEDO.FCJHEHIAMOO.Clone() : null);
				DMGCOCCGHDG = ((FAGMGGJEEDO.DMGCOCCGHDG != null) ? FAGMGGJEEDO.DMGCOCCGHDG.Clone() : null);
				AGHKOBLOJJO = ((FAGMGGJEEDO.AGHKOBLOJJO != null) ? FAGMGGJEEDO.AGHKOBLOJJO.Clone() : null);
				JENIEICNGEE = FAGMGGJEEDO.JENIEICNGEE;
				MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
				OLPPBGKIJIO = FAGMGGJEEDO.OLPPBGKIJIO;
				EPJEIMAJLHM = FAGMGGJEEDO.EPJEIMAJLHM.Clone();
				NPKOIOAEPJM = FAGMGGJEEDO.NPKOIOAEPJM.Clone();
				FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
				PDLPLEHHBNM = FAGMGGJEEDO.PDLPLEHHBNM.Clone();
				KHPEFIKGJGI = ((FAGMGGJEEDO.KHPEFIKGJGI != null) ? FAGMGGJEEDO.KHPEFIKGJGI.Clone() : null);
				BJPKBPIAHOK = FAGMGGJEEDO.BJPKBPIAHOK.Clone();
				BNPFECJGOCG = ((FAGMGGJEEDO.BNPFECJGOCG != null) ? FAGMGGJEEDO.BNPFECJGOCG.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class PFENPHKGALJ : IMessage<PFENPHKGALJ>, IMessage, IEquatable<PFENPHKGALJ>, IDeepCloneable<PFENPHKGALJ>, IBufferMessage
		{
			public enum MFHMDBMBFDJ
			{
				None = 0,
				Roll = 1,
				UseCard = 3,
				Comfirm = 4,
				Purchase = 5,
				RefreshShop = 6,
				Direction = 8,
				Building = 9,
				Loot = 10
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class ADANJEEHGKB
			{
				public sealed class GHAOBJNBCPB : IMessage<GHAOBJNBCPB>, IMessage, IEquatable<GHAOBJNBCPB>, IDeepCloneable<GHAOBJNBCPB>, IBufferMessage
				{
					private static readonly MessageParser<GHAOBJNBCPB> MMNJJHHIGGP = new MessageParser<GHAOBJNBCPB>(() => new GHAOBJNBCPB());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int NPOLMBBJKFJ = 1;

					private MEICBKILDEM JCMECPJCHDF;

					public const int CGNMLAIKJAJ = 2;

					private int POJLCCODJIH;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<GHAOBJNBCPB> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => PFENPHKGALJ.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public MEICBKILDEM NLKCEHGPKIG
					{
						get
						{
							return JCMECPJCHDF;
						}
						set
						{
							JCMECPJCHDF = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int MOLNBGJGIPN
					{
						get
						{
							return POJLCCODJIH;
						}
						set
						{
							POJLCCODJIH = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public GHAOBJNBCPB(GHAOBJNBCPB FAGMGGJEEDO)
						: this()
					{
						JCMECPJCHDF = FAGMGGJEEDO.JCMECPJCHDF;
						POJLCCODJIH = FAGMGGJEEDO.POJLCCODJIH;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						if (NLKCEHGPKIG != MEICBKILDEM.Normal)
						{
							num += 1 + CodedOutputStream.ComputeEnumSize((int)NLKCEHGPKIG);
						}
						if (MOLNBGJGIPN != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(MOLNBGJGIPN);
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
						if (NLKCEHGPKIG != MEICBKILDEM.Normal)
						{
							num ^= NLKCEHGPKIG.GetHashCode();
						}
						if (MOLNBGJGIPN != 0)
						{
							num ^= MOLNBGJGIPN.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public GHAOBJNBCPB()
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
					public bool Equals(GHAOBJNBCPB FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (NLKCEHGPKIG != FAGMGGJEEDO.NLKCEHGPKIG)
						{
							return false;
						}
						if (MOLNBGJGIPN != FAGMGGJEEDO.MOLNBGJGIPN)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (NLKCEHGPKIG != MEICBKILDEM.Normal)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteEnum((int)NLKCEHGPKIG);
						}
						if (MOLNBGJGIPN != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteInt32(MOLNBGJGIPN);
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
							switch (num)
							{
							default:
								KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
								break;
							case 8u:
								NLKCEHGPKIG = (MEICBKILDEM)NJLELAOLJLP.ReadEnum();
								break;
							case 16u:
								MOLNBGJGIPN = NJLELAOLJLP.ReadInt32();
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
					public GHAOBJNBCPB Clone()
					{
						return new GHAOBJNBCPB(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as GHAOBJNBCPB);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(GHAOBJNBCPB FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.NLKCEHGPKIG != MEICBKILDEM.Normal)
							{
								NLKCEHGPKIG = FAGMGGJEEDO.NLKCEHGPKIG;
							}
							if (FAGMGGJEEDO.MOLNBGJGIPN != 0)
							{
								MOLNBGJGIPN = FAGMGGJEEDO.MOLNBGJGIPN;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}
				}

				public sealed class BNOIFHPKJLE : IMessage<BNOIFHPKJLE>, IMessage, IEquatable<BNOIFHPKJLE>, IDeepCloneable<BNOIFHPKJLE>, IBufferMessage
				{
					private static readonly MessageParser<BNOIFHPKJLE> MMNJJHHIGGP = new MessageParser<BNOIFHPKJLE>(() => new BNOIFHPKJLE());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int IHOEGNKMLMB = 1;

					private uint OFCCPMCKMOP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<BNOIFHPKJLE> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => PFENPHKGALJ.AJBGJDMNCDO.NestedTypes.get_Item(1);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint JHEEICOJKIN
					{
						get
						{
							return OFCCPMCKMOP;
						}
						set
						{
							OFCCPMCKMOP = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(BNOIFHPKJLE FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.JHEEICOJKIN != 0)
							{
								JHEEICOJKIN = FAGMGGJEEDO.JHEEICOJKIN;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BNOIFHPKJLE Clone()
					{
						return new BNOIFHPKJLE(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as BNOIFHPKJLE);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (JHEEICOJKIN != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(JHEEICOJKIN);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(BNOIFHPKJLE FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (JHEEICOJKIN != FAGMGGJEEDO.JHEEICOJKIN)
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
						if (JHEEICOJKIN != 0)
						{
							num ^= JHEEICOJKIN.GetHashCode();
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
								JHEEICOJKIN = NJLELAOLJLP.ReadUInt32();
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
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public BNOIFHPKJLE()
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
						if (JHEEICOJKIN != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(JHEEICOJKIN);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public BNOIFHPKJLE(BNOIFHPKJLE FAGMGGJEEDO)
						: this()
					{
						OFCCPMCKMOP = FAGMGGJEEDO.OFCCPMCKMOP;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}
				}

				public sealed class NIPCGLNGMDF : IMessage<NIPCGLNGMDF>, IMessage, IEquatable<NIPCGLNGMDF>, IDeepCloneable<NIPCGLNGMDF>, IBufferMessage
				{
					private static readonly MessageParser<NIPCGLNGMDF> MMNJJHHIGGP = new MessageParser<NIPCGLNGMDF>(() => new NIPCGLNGMDF());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int FBHJFMPKFJI = 1;

					private PMBOGKDFDJP LECGHCBBJJC;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<NIPCGLNGMDF> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => PFENPHKGALJ.AJBGJDMNCDO.NestedTypes.get_Item(2);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public PMBOGKDFDJP JJEIJPAPPME
					{
						get
						{
							return LECGHCBBJJC;
						}
						set
						{
							LECGHCBBJJC = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(NIPCGLNGMDF FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.JJEIJPAPPME != PMBOGKDFDJP.None)
							{
								JJEIJPAPPME = FAGMGGJEEDO.JJEIJPAPPME;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as NIPCGLNGMDF);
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
								JJEIJPAPPME = (PMBOGKDFDJP)NJLELAOLJLP.ReadEnum();
							}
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
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(NIPCGLNGMDF FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (JJEIJPAPPME != FAGMGGJEEDO.JJEIJPAPPME)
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
						if (JJEIJPAPPME != PMBOGKDFDJP.None)
						{
							num += 1 + CodedOutputStream.ComputeEnumSize((int)JJEIJPAPPME);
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
					public override int GetHashCode()
					{
						int num = 1;
						if (JJEIJPAPPME != PMBOGKDFDJP.None)
						{
							num ^= JJEIJPAPPME.GetHashCode();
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
						if (JJEIJPAPPME != PMBOGKDFDJP.None)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteEnum((int)JJEIJPAPPME);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public NIPCGLNGMDF(NIPCGLNGMDF FAGMGGJEEDO)
						: this()
					{
						LECGHCBBJJC = FAGMGGJEEDO.LECGHCBBJJC;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public NIPCGLNGMDF()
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
					public NIPCGLNGMDF Clone()
					{
						return new NIPCGLNGMDF(this);
					}
				}

				public sealed class OKDFOKDCHMD : IMessage<OKDFOKDCHMD>, IMessage, IEquatable<OKDFOKDCHMD>, IDeepCloneable<OKDFOKDCHMD>, IBufferMessage
				{
					private static readonly MessageParser<OKDFOKDCHMD> MMNJJHHIGGP = new MessageParser<OKDFOKDCHMD>(() => new OKDFOKDCHMD());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int OCKGNFDNJHP = 1;

					private uint KMEPBMOJCCM;

					public const int BGOOFFBANPG = 2;

					private uint NIBHLBCHMEJ;

					public const int OBGIGJFKJFK = 3;

					private bool MNEEJJCPHGG;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<OKDFOKDCHMD> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => PFENPHKGALJ.AJBGJDMNCDO.NestedTypes.get_Item(3);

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
					public uint DCPKOHGAGFB
					{
						get
						{
							return NIBHLBCHMEJ;
						}
						set
						{
							NIBHLBCHMEJ = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool GIMLNLPPEGE
					{
						get
						{
							return MNEEJJCPHGG;
						}
						set
						{
							MNEEJJCPHGG = value;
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
					public int CalculateSize()
					{
						int num = 0;
						if (JGHOMMNALCB != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(JGHOMMNALCB);
						}
						if (DCPKOHGAGFB != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(DCPKOHGAGFB);
						}
						if (GIMLNLPPEGE)
						{
							num += 2;
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public OKDFOKDCHMD(OKDFOKDCHMD FAGMGGJEEDO)
						: this()
					{
						KMEPBMOJCCM = FAGMGGJEEDO.KMEPBMOJCCM;
						NIBHLBCHMEJ = FAGMGGJEEDO.NIBHLBCHMEJ;
						MNEEJJCPHGG = FAGMGGJEEDO.MNEEJJCPHGG;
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
								DCPKOHGAGFB = NJLELAOLJLP.ReadUInt32();
								break;
							case 24u:
								GIMLNLPPEGE = NJLELAOLJLP.ReadBool();
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(OKDFOKDCHMD FAGMGGJEEDO)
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
						if (DCPKOHGAGFB != FAGMGGJEEDO.DCPKOHGAGFB)
						{
							return false;
						}
						if (GIMLNLPPEGE != FAGMGGJEEDO.GIMLNLPPEGE)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
						if (DCPKOHGAGFB != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(DCPKOHGAGFB);
						}
						if (GIMLNLPPEGE)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteBool(GIMLNLPPEGE);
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
						if (JGHOMMNALCB != 0)
						{
							num ^= JGHOMMNALCB.GetHashCode();
						}
						if (DCPKOHGAGFB != 0)
						{
							num ^= DCPKOHGAGFB.GetHashCode();
						}
						if (GIMLNLPPEGE)
						{
							num ^= GIMLNLPPEGE.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public OKDFOKDCHMD()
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
					public void MergeFrom(OKDFOKDCHMD FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.JGHOMMNALCB != 0)
							{
								JGHOMMNALCB = FAGMGGJEEDO.JGHOMMNALCB;
							}
							if (FAGMGGJEEDO.DCPKOHGAGFB != 0)
							{
								DCPKOHGAGFB = FAGMGGJEEDO.DCPKOHGAGFB;
							}
							if (FAGMGGJEEDO.GIMLNLPPEGE)
							{
								GIMLNLPPEGE = FAGMGGJEEDO.GIMLNLPPEGE;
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as OKDFOKDCHMD);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public OKDFOKDCHMD Clone()
					{
						return new OKDFOKDCHMD(this);
					}
				}

				public sealed class JOPBBPBPPJL : IMessage<JOPBBPBPPJL>, IMessage, IEquatable<JOPBBPBPPJL>, IDeepCloneable<JOPBBPBPPJL>, IBufferMessage
				{
					private static readonly MessageParser<JOPBBPBPPJL> MMNJJHHIGGP = new MessageParser<JOPBBPBPPJL>(() => new JOPBBPBPPJL());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int AEIOBEGFBCD = 1;

					private uint OFEAOGLMDAI;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<JOPBBPBPPJL> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => PFENPHKGALJ.AJBGJDMNCDO.NestedTypes.get_Item(4);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint MBBJNBMDGAO
					{
						get
						{
							return OFEAOGLMDAI;
						}
						set
						{
							OFEAOGLMDAI = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as JOPBBPBPPJL);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (MBBJNBMDGAO != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(MBBJNBMDGAO);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public JOPBBPBPPJL(JOPBBPBPPJL FAGMGGJEEDO)
						: this()
					{
						OFEAOGLMDAI = FAGMGGJEEDO.OFEAOGLMDAI;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public JOPBBPBPPJL Clone()
					{
						return new JOPBBPBPPJL(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(JOPBBPBPPJL FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.MBBJNBMDGAO != 0)
							{
								MBBJNBMDGAO = FAGMGGJEEDO.MBBJNBMDGAO;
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
							if (num != 8)
							{
								KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
							}
							else
							{
								MBBJNBMDGAO = NJLELAOLJLP.ReadUInt32();
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						if (MBBJNBMDGAO != 0)
						{
							num ^= MBBJNBMDGAO.GetHashCode();
						}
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
						if (MBBJNBMDGAO != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(MBBJNBMDGAO);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(JOPBBPBPPJL FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (MBBJNBMDGAO != FAGMGGJEEDO.MBBJNBMDGAO)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public JOPBBPBPPJL()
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

				public sealed class AFEHNFALONG : IMessage<AFEHNFALONG>, IMessage, IEquatable<AFEHNFALONG>, IDeepCloneable<AFEHNFALONG>, IBufferMessage
				{
					private static readonly MessageParser<AFEHNFALONG> MMNJJHHIGGP = new MessageParser<AFEHNFALONG>(() => new AFEHNFALONG());

					private UnknownFieldSet KJKHBLOGOJI;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<AFEHNFALONG> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => PFENPHKGALJ.AJBGJDMNCDO.NestedTypes.get_Item(5);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(AFEHNFALONG FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public AFEHNFALONG Clone()
					{
						return new AFEHNFALONG(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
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
							KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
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
					public bool Equals(AFEHNFALONG FAGMGGJEEDO)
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
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as AFEHNFALONG);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public AFEHNFALONG()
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
					public AFEHNFALONG(AFEHNFALONG FAGMGGJEEDO)
						: this()
					{
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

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

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}
				}

				public sealed class BONFJOALIGC : IMessage<BONFJOALIGC>, IMessage, IEquatable<BONFJOALIGC>, IDeepCloneable<BONFJOALIGC>, IBufferMessage
				{
					private static readonly MessageParser<BONFJOALIGC> MMNJJHHIGGP = new MessageParser<BONFJOALIGC>(() => new BONFJOALIGC());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int OBGIGJFKJFK = 1;

					private bool MNEEJJCPHGG;

					public const int DKMFGIJAKHC = 2;

					private uint FHOEANJCLLG;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<BONFJOALIGC> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => PFENPHKGALJ.AJBGJDMNCDO.NestedTypes.get_Item(6);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool GIMLNLPPEGE
					{
						get
						{
							return MNEEJJCPHGG;
						}
						set
						{
							MNEEJJCPHGG = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint LODIOEFIEEP
					{
						get
						{
							return FHOEANJCLLG;
						}
						set
						{
							FHOEANJCLLG = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						if (GIMLNLPPEGE)
						{
							num += 2;
						}
						if (LODIOEFIEEP != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(LODIOEFIEEP);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BONFJOALIGC(BONFJOALIGC FAGMGGJEEDO)
						: this()
					{
						MNEEJJCPHGG = FAGMGGJEEDO.MNEEJJCPHGG;
						FHOEANJCLLG = FAGMGGJEEDO.FHOEANJCLLG;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BONFJOALIGC()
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
						return Equals(FAGMGGJEEDO as BONFJOALIGC);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (GIMLNLPPEGE)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteBool(GIMLNLPPEGE);
						}
						if (LODIOEFIEEP != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(LODIOEFIEEP);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(BONFJOALIGC FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (GIMLNLPPEGE != FAGMGGJEEDO.GIMLNLPPEGE)
						{
							return false;
						}
						if (LODIOEFIEEP != FAGMGGJEEDO.LODIOEFIEEP)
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public BONFJOALIGC Clone()
					{
						return new BONFJOALIGC(this);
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
								GIMLNLPPEGE = NJLELAOLJLP.ReadBool();
								break;
							case 16u:
								LODIOEFIEEP = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(BONFJOALIGC FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.GIMLNLPPEGE)
							{
								GIMLNLPPEGE = FAGMGGJEEDO.GIMLNLPPEGE;
							}
							if (FAGMGGJEEDO.LODIOEFIEEP != 0)
							{
								LODIOEFIEEP = FAGMGGJEEDO.LODIOEFIEEP;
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
					public override int GetHashCode()
					{
						int num = 1;
						if (GIMLNLPPEGE)
						{
							num ^= GIMLNLPPEGE.GetHashCode();
						}
						if (LODIOEFIEEP != 0)
						{
							num ^= LODIOEFIEEP.GetHashCode();
						}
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
				}

				public sealed class HFIPNKOHKFD : IMessage<HFIPNKOHKFD>, IMessage, IEquatable<HFIPNKOHKFD>, IDeepCloneable<HFIPNKOHKFD>, IBufferMessage
				{
					private static readonly MessageParser<HFIPNKOHKFD> MMNJJHHIGGP = new MessageParser<HFIPNKOHKFD>(() => new HFIPNKOHKFD());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int MHMKHLLBLAG = 1;

					private uint BBFMEGMPIEK;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<HFIPNKOHKFD> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => PFENPHKGALJ.AJBGJDMNCDO.NestedTypes.get_Item(7);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint KKGEHCPMFDC
					{
						get
						{
							return BBFMEGMPIEK;
						}
						set
						{
							BBFMEGMPIEK = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as HFIPNKOHKFD);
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
								KKGEHCPMFDC = NJLELAOLJLP.ReadUInt32();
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
					public bool Equals(HFIPNKOHKFD FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (KKGEHCPMFDC != FAGMGGJEEDO.KKGEHCPMFDC)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public HFIPNKOHKFD Clone()
					{
						return new HFIPNKOHKFD(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public HFIPNKOHKFD()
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
					public void MergeFrom(HFIPNKOHKFD FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.KKGEHCPMFDC != 0)
							{
								KKGEHCPMFDC = FAGMGGJEEDO.KKGEHCPMFDC;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (KKGEHCPMFDC != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(KKGEHCPMFDC);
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
					public override int GetHashCode()
					{
						int num = 1;
						if (KKGEHCPMFDC != 0)
						{
							num ^= KKGEHCPMFDC.GetHashCode();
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
						if (KKGEHCPMFDC != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(KKGEHCPMFDC);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public HFIPNKOHKFD(HFIPNKOHKFD FAGMGGJEEDO)
						: this()
					{
						BBFMEGMPIEK = FAGMGGJEEDO.BBFMEGMPIEK;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}
				}
			}

			private static readonly MessageParser<PFENPHKGALJ> MMNJJHHIGGP = new MessageParser<PFENPHKGALJ>(() => new PFENPHKGALJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CGNMLAIKJAJ = 1;

			public const int KFCAKIHMGIC = 3;

			public const int OIBDBLJHMKC = 4;

			public const int MDEGDDFAFKA = 5;

			public const int OBNMFFINNPO = 6;

			public const int CLMGOGLDOIJ = 8;

			public const int PPFFKHEMNHK = 9;

			public const int CICIIECENEC = 10;

			private object ADCPJPLDBEE;

			private MFHMDBMBFDJ FMJKOJJGBMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<PFENPHKGALJ> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(24);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ADANJEEHGKB.GHAOBJNBCPB MOLNBGJGIPN
			{
				get
				{
					if (FMJKOJJGBMA != MFHMDBMBFDJ.Roll)
					{
						return null;
					}
					return (ADANJEEHGKB.GHAOBJNBCPB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MFHMDBMBFDJ.Roll : MFHMDBMBFDJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ADANJEEHGKB.BNOIFHPKJLE AMKIHJLBOKG
			{
				get
				{
					if (FMJKOJJGBMA != MFHMDBMBFDJ.UseCard)
					{
						return null;
					}
					return (ADANJEEHGKB.BNOIFHPKJLE)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MFHMDBMBFDJ.UseCard : MFHMDBMBFDJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ADANJEEHGKB.NIPCGLNGMDF NIGNNGKMHKH
			{
				get
				{
					if (FMJKOJJGBMA != MFHMDBMBFDJ.Comfirm)
					{
						return null;
					}
					return (ADANJEEHGKB.NIPCGLNGMDF)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MFHMDBMBFDJ.Comfirm : MFHMDBMBFDJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ADANJEEHGKB.OKDFOKDCHMD FACAPLJJGKO
			{
				get
				{
					if (FMJKOJJGBMA != MFHMDBMBFDJ.Purchase)
					{
						return null;
					}
					return (ADANJEEHGKB.OKDFOKDCHMD)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MFHMDBMBFDJ.Purchase : MFHMDBMBFDJ.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ADANJEEHGKB.AFEHNFALONG KCLKDHOFCPD
			{
				get
				{
					if (FMJKOJJGBMA != MFHMDBMBFDJ.RefreshShop)
					{
						return null;
					}
					return (ADANJEEHGKB.AFEHNFALONG)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MFHMDBMBFDJ.RefreshShop : MFHMDBMBFDJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ADANJEEHGKB.JOPBBPBPPJL NLNIOFKGBOH
			{
				get
				{
					if (FMJKOJJGBMA != MFHMDBMBFDJ.Direction)
					{
						return null;
					}
					return (ADANJEEHGKB.JOPBBPBPPJL)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MFHMDBMBFDJ.Direction : MFHMDBMBFDJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ADANJEEHGKB.BONFJOALIGC DBDIEAPNOIE
			{
				get
				{
					if (FMJKOJJGBMA != MFHMDBMBFDJ.Building)
					{
						return null;
					}
					return (ADANJEEHGKB.BONFJOALIGC)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MFHMDBMBFDJ.Building : MFHMDBMBFDJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ADANJEEHGKB.HFIPNKOHKFD CODCJHIPCNN
			{
				get
				{
					if (FMJKOJJGBMA != MFHMDBMBFDJ.Loot)
					{
						return null;
					}
					return (ADANJEEHGKB.HFIPNKOHKFD)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MFHMDBMBFDJ.Loot : MFHMDBMBFDJ.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MFHMDBMBFDJ OCBKOKIHDOB => FMJKOJJGBMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PFENPHKGALJ);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(PFENPHKGALJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case MFHMDBMBFDJ.Roll:
					if (MOLNBGJGIPN == null)
					{
						MOLNBGJGIPN = new ADANJEEHGKB.GHAOBJNBCPB();
					}
					MOLNBGJGIPN.MergeFrom(FAGMGGJEEDO.MOLNBGJGIPN);
					break;
				case MFHMDBMBFDJ.UseCard:
					if (AMKIHJLBOKG == null)
					{
						AMKIHJLBOKG = new ADANJEEHGKB.BNOIFHPKJLE();
					}
					AMKIHJLBOKG.MergeFrom(FAGMGGJEEDO.AMKIHJLBOKG);
					break;
				case MFHMDBMBFDJ.Comfirm:
					if (NIGNNGKMHKH == null)
					{
						NIGNNGKMHKH = new ADANJEEHGKB.NIPCGLNGMDF();
					}
					NIGNNGKMHKH.MergeFrom(FAGMGGJEEDO.NIGNNGKMHKH);
					break;
				case MFHMDBMBFDJ.Purchase:
					if (FACAPLJJGKO == null)
					{
						FACAPLJJGKO = new ADANJEEHGKB.OKDFOKDCHMD();
					}
					FACAPLJJGKO.MergeFrom(FAGMGGJEEDO.FACAPLJJGKO);
					break;
				case MFHMDBMBFDJ.RefreshShop:
					if (KCLKDHOFCPD == null)
					{
						KCLKDHOFCPD = new ADANJEEHGKB.AFEHNFALONG();
					}
					KCLKDHOFCPD.MergeFrom(FAGMGGJEEDO.KCLKDHOFCPD);
					break;
				case MFHMDBMBFDJ.Direction:
					if (NLNIOFKGBOH == null)
					{
						NLNIOFKGBOH = new ADANJEEHGKB.JOPBBPBPPJL();
					}
					NLNIOFKGBOH.MergeFrom(FAGMGGJEEDO.NLNIOFKGBOH);
					break;
				case MFHMDBMBFDJ.Building:
					if (DBDIEAPNOIE == null)
					{
						DBDIEAPNOIE = new ADANJEEHGKB.BONFJOALIGC();
					}
					DBDIEAPNOIE.MergeFrom(FAGMGGJEEDO.DBDIEAPNOIE);
					break;
				case MFHMDBMBFDJ.Loot:
					if (CODCJHIPCNN == null)
					{
						CODCJHIPCNN = new ADANJEEHGKB.HFIPNKOHKFD();
					}
					CODCJHIPCNN.MergeFrom(FAGMGGJEEDO.CODCJHIPCNN);
					break;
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
			public PFENPHKGALJ Clone()
			{
				return new PFENPHKGALJ(this);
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
						ADANJEEHGKB.GHAOBJNBCPB gHAOBJNBCPB = new ADANJEEHGKB.GHAOBJNBCPB();
						if (FMJKOJJGBMA == MFHMDBMBFDJ.Roll)
						{
							gHAOBJNBCPB.MergeFrom(MOLNBGJGIPN);
						}
						NJLELAOLJLP.ReadMessage(gHAOBJNBCPB);
						MOLNBGJGIPN = gHAOBJNBCPB;
						break;
					}
					case 26u:
					{
						ADANJEEHGKB.BNOIFHPKJLE bNOIFHPKJLE = new ADANJEEHGKB.BNOIFHPKJLE();
						if (FMJKOJJGBMA == MFHMDBMBFDJ.UseCard)
						{
							bNOIFHPKJLE.MergeFrom(AMKIHJLBOKG);
						}
						NJLELAOLJLP.ReadMessage(bNOIFHPKJLE);
						AMKIHJLBOKG = bNOIFHPKJLE;
						break;
					}
					case 34u:
					{
						ADANJEEHGKB.NIPCGLNGMDF nIPCGLNGMDF = new ADANJEEHGKB.NIPCGLNGMDF();
						if (FMJKOJJGBMA == MFHMDBMBFDJ.Comfirm)
						{
							nIPCGLNGMDF.MergeFrom(NIGNNGKMHKH);
						}
						NJLELAOLJLP.ReadMessage(nIPCGLNGMDF);
						NIGNNGKMHKH = nIPCGLNGMDF;
						break;
					}
					case 42u:
					{
						ADANJEEHGKB.OKDFOKDCHMD oKDFOKDCHMD = new ADANJEEHGKB.OKDFOKDCHMD();
						if (FMJKOJJGBMA == MFHMDBMBFDJ.Purchase)
						{
							oKDFOKDCHMD.MergeFrom(FACAPLJJGKO);
						}
						NJLELAOLJLP.ReadMessage(oKDFOKDCHMD);
						FACAPLJJGKO = oKDFOKDCHMD;
						break;
					}
					case 50u:
					{
						ADANJEEHGKB.AFEHNFALONG aFEHNFALONG = new ADANJEEHGKB.AFEHNFALONG();
						if (FMJKOJJGBMA == MFHMDBMBFDJ.RefreshShop)
						{
							aFEHNFALONG.MergeFrom(KCLKDHOFCPD);
						}
						NJLELAOLJLP.ReadMessage(aFEHNFALONG);
						KCLKDHOFCPD = aFEHNFALONG;
						break;
					}
					case 66u:
					{
						ADANJEEHGKB.JOPBBPBPPJL jOPBBPBPPJL = new ADANJEEHGKB.JOPBBPBPPJL();
						if (FMJKOJJGBMA == MFHMDBMBFDJ.Direction)
						{
							jOPBBPBPPJL.MergeFrom(NLNIOFKGBOH);
						}
						NJLELAOLJLP.ReadMessage(jOPBBPBPPJL);
						NLNIOFKGBOH = jOPBBPBPPJL;
						break;
					}
					case 74u:
					{
						ADANJEEHGKB.BONFJOALIGC bONFJOALIGC = new ADANJEEHGKB.BONFJOALIGC();
						if (FMJKOJJGBMA == MFHMDBMBFDJ.Building)
						{
							bONFJOALIGC.MergeFrom(DBDIEAPNOIE);
						}
						NJLELAOLJLP.ReadMessage(bONFJOALIGC);
						DBDIEAPNOIE = bONFJOALIGC;
						break;
					}
					case 82u:
					{
						ADANJEEHGKB.HFIPNKOHKFD hFIPNKOHKFD = new ADANJEEHGKB.HFIPNKOHKFD();
						if (FMJKOJJGBMA == MFHMDBMBFDJ.Loot)
						{
							hFIPNKOHKFD.MergeFrom(CODCJHIPCNN);
						}
						NJLELAOLJLP.ReadMessage(hFIPNKOHKFD);
						CODCJHIPCNN = hFIPNKOHKFD;
						break;
					}
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = MFHMDBMBFDJ.None;
				ADCPJPLDBEE = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(PFENPHKGALJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(MOLNBGJGIPN, FAGMGGJEEDO.MOLNBGJGIPN))
				{
					return false;
				}
				if (!object.Equals(AMKIHJLBOKG, FAGMGGJEEDO.AMKIHJLBOKG))
				{
					return false;
				}
				if (!object.Equals(NIGNNGKMHKH, FAGMGGJEEDO.NIGNNGKMHKH))
				{
					return false;
				}
				if (!object.Equals(FACAPLJJGKO, FAGMGGJEEDO.FACAPLJJGKO))
				{
					return false;
				}
				if (!object.Equals(KCLKDHOFCPD, FAGMGGJEEDO.KCLKDHOFCPD))
				{
					return false;
				}
				if (!object.Equals(NLNIOFKGBOH, FAGMGGJEEDO.NLNIOFKGBOH))
				{
					return false;
				}
				if (!object.Equals(DBDIEAPNOIE, FAGMGGJEEDO.DBDIEAPNOIE))
				{
					return false;
				}
				if (!object.Equals(CODCJHIPCNN, FAGMGGJEEDO.CODCJHIPCNN))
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
			public PFENPHKGALJ(PFENPHKGALJ FAGMGGJEEDO)
				: this()
			{
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case MFHMDBMBFDJ.Roll:
					MOLNBGJGIPN = FAGMGGJEEDO.MOLNBGJGIPN.Clone();
					break;
				case MFHMDBMBFDJ.UseCard:
					AMKIHJLBOKG = FAGMGGJEEDO.AMKIHJLBOKG.Clone();
					break;
				case MFHMDBMBFDJ.Comfirm:
					NIGNNGKMHKH = FAGMGGJEEDO.NIGNNGKMHKH.Clone();
					break;
				case MFHMDBMBFDJ.Purchase:
					FACAPLJJGKO = FAGMGGJEEDO.FACAPLJJGKO.Clone();
					break;
				case MFHMDBMBFDJ.RefreshShop:
					KCLKDHOFCPD = FAGMGGJEEDO.KCLKDHOFCPD.Clone();
					break;
				case MFHMDBMBFDJ.Direction:
					NLNIOFKGBOH = FAGMGGJEEDO.NLNIOFKGBOH.Clone();
					break;
				case MFHMDBMBFDJ.Building:
					DBDIEAPNOIE = FAGMGGJEEDO.DBDIEAPNOIE.Clone();
					break;
				case MFHMDBMBFDJ.Loot:
					CODCJHIPCNN = FAGMGGJEEDO.CODCJHIPCNN.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (FMJKOJJGBMA == MFHMDBMBFDJ.Roll)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(MOLNBGJGIPN);
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.UseCard)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(AMKIHJLBOKG);
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.Comfirm)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NIGNNGKMHKH);
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.Purchase)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FACAPLJJGKO);
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.RefreshShop)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(KCLKDHOFCPD);
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.Direction)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NLNIOFKGBOH);
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.Building)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(DBDIEAPNOIE);
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.Loot)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CODCJHIPCNN);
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
			public PFENPHKGALJ()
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
				if (FMJKOJJGBMA == MFHMDBMBFDJ.Roll)
				{
					num ^= MOLNBGJGIPN.GetHashCode();
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.UseCard)
				{
					num ^= AMKIHJLBOKG.GetHashCode();
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.Comfirm)
				{
					num ^= NIGNNGKMHKH.GetHashCode();
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.Purchase)
				{
					num ^= FACAPLJJGKO.GetHashCode();
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.RefreshShop)
				{
					num ^= KCLKDHOFCPD.GetHashCode();
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.Direction)
				{
					num ^= NLNIOFKGBOH.GetHashCode();
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.Building)
				{
					num ^= DBDIEAPNOIE.GetHashCode();
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.Loot)
				{
					num ^= CODCJHIPCNN.GetHashCode();
				}
				num ^= (int)FMJKOJJGBMA;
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
				if (FMJKOJJGBMA == MFHMDBMBFDJ.Roll)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(MOLNBGJGIPN);
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.UseCard)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(AMKIHJLBOKG);
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.Comfirm)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(NIGNNGKMHKH);
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.Purchase)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(FACAPLJJGKO);
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.RefreshShop)
				{
					PIDKCNDGKEF.WriteRawTag(50);
					PIDKCNDGKEF.WriteMessage(KCLKDHOFCPD);
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.Direction)
				{
					PIDKCNDGKEF.WriteRawTag(66);
					PIDKCNDGKEF.WriteMessage(NLNIOFKGBOH);
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.Building)
				{
					PIDKCNDGKEF.WriteRawTag(74);
					PIDKCNDGKEF.WriteMessage(DBDIEAPNOIE);
				}
				if (FMJKOJJGBMA == MFHMDBMBFDJ.Loot)
				{
					PIDKCNDGKEF.WriteRawTag(82);
					PIDKCNDGKEF.WriteMessage(CODCJHIPCNN);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class HNAFMFPLIFC : IMessage<HNAFMFPLIFC>, IMessage, IEquatable<HNAFMFPLIFC>, IDeepCloneable<HNAFMFPLIFC>, IBufferMessage
		{
			public enum OKGJFEPLFNP
			{
				None = 0,
				EventResult = 1,
				BuffTrigger = 2,
				Shop = 4,
				Round = 7,
				Roll = 9,
				Path = 11,
				Move = 12,
				Dice = 13,
				BuildingBuild = 15,
				Build = 16,
				Penalty = 17,
				Out = 18,
				GridScore = 19,
				BuildingScore = 20,
				EventScore = 21,
				LuckyScore = 22,
				LootScore = 23,
				ExtraScore = 24,
				RoundTax = 25,
				PayGood = 26,
				PayBuild = 27,
				PawnAction = 28,
				AutoCard = 31,
				PlayerActionEnd = 32,
				TransMove = 33,
				HideMove = 34,
				PassStart = 35
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class NEGJIGMKIEN
			{
				public sealed class KEMIPLBBEKO : IMessage<KEMIPLBBEKO>, IMessage, IEquatable<KEMIPLBBEKO>, IDeepCloneable<KEMIPLBBEKO>, IBufferMessage
				{
					private static readonly MessageParser<KEMIPLBBEKO> MMNJJHHIGGP = new MessageParser<KEMIPLBBEKO>(() => new KEMIPLBBEKO());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int LKOGKOHIKOL = 1;

					private static readonly FieldCodec<uint> LAMGBLKFCIE = FieldCodec.ForUInt32(10u);

					private readonly RepeatedField<uint> AAMBJCCDHAK = new RepeatedField<uint>();

					public const int BJGMBKNHGMA = 2;

					private uint DPGBOBOLFMH;

					public const int GPCKEIMCGEI = 3;

					private bool EBPEMOCGENK;

					public const int IBEBHKHJGKA = 5;

					private static readonly FieldCodec<uint> GDOBEJJNEGC = FieldCodec.ForUInt32(42u);

					private readonly RepeatedField<uint> AOPOLCPPPBC = new RepeatedField<uint>();

					public const int IJMDMDEFJDJ = 6;

					private uint KIIFJHMHHON;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<KEMIPLBBEKO> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public RepeatedField<uint> AHAJGMLIJFK => AAMBJCCDHAK;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint FGGEABAEABB
					{
						get
						{
							return DPGBOBOLFMH;
						}
						set
						{
							DPGBOBOLFMH = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool MMIDJDLDKCM
					{
						get
						{
							return EBPEMOCGENK;
						}
						set
						{
							EBPEMOCGENK = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public RepeatedField<uint> APILFIADOAO => AOPOLCPPPBC;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint AAMJMDEBHMH
					{
						get
						{
							return KIIFJHMHHON;
						}
						set
						{
							KIIFJHMHHON = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						num ^= AAMBJCCDHAK.GetHashCode();
						if (FGGEABAEABB != 0)
						{
							num ^= FGGEABAEABB.GetHashCode();
						}
						if (MMIDJDLDKCM)
						{
							num ^= MMIDJDLDKCM.GetHashCode();
						}
						num ^= AOPOLCPPPBC.GetHashCode();
						if (AAMJMDEBHMH != 0)
						{
							num ^= AAMJMDEBHMH.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(KEMIPLBBEKO FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!AAMBJCCDHAK.Equals(FAGMGGJEEDO.AAMBJCCDHAK))
						{
							return false;
						}
						if (FGGEABAEABB != FAGMGGJEEDO.FGGEABAEABB)
						{
							return false;
						}
						if (MMIDJDLDKCM != FAGMGGJEEDO.MMIDJDLDKCM)
						{
							return false;
						}
						if (!AOPOLCPPPBC.Equals(FAGMGGJEEDO.AOPOLCPPPBC))
						{
							return false;
						}
						if (AAMJMDEBHMH != FAGMGGJEEDO.AAMJMDEBHMH)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(KEMIPLBBEKO FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							AAMBJCCDHAK.Add(FAGMGGJEEDO.AAMBJCCDHAK);
							if (FAGMGGJEEDO.FGGEABAEABB != 0)
							{
								FGGEABAEABB = FAGMGGJEEDO.FGGEABAEABB;
							}
							if (FAGMGGJEEDO.MMIDJDLDKCM)
							{
								MMIDJDLDKCM = FAGMGGJEEDO.MMIDJDLDKCM;
							}
							AOPOLCPPPBC.Add(FAGMGGJEEDO.AOPOLCPPPBC);
							if (FAGMGGJEEDO.AAMJMDEBHMH != 0)
							{
								AAMJMDEBHMH = FAGMGGJEEDO.AAMJMDEBHMH;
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

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KEMIPLBBEKO()
					{
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public KEMIPLBBEKO Clone()
					{
						return new KEMIPLBBEKO(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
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
							switch (num)
							{
							default:
								KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
								break;
							case 8u:
							case 10u:
								AAMBJCCDHAK.AddEntriesFrom(ref NJLELAOLJLP, LAMGBLKFCIE);
								break;
							case 16u:
								FGGEABAEABB = NJLELAOLJLP.ReadUInt32();
								break;
							case 24u:
								MMIDJDLDKCM = NJLELAOLJLP.ReadBool();
								break;
							case 40u:
							case 42u:
								AOPOLCPPPBC.AddEntriesFrom(ref NJLELAOLJLP, GDOBEJJNEGC);
								break;
							case 48u:
								AAMJMDEBHMH = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as KEMIPLBBEKO);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						num += AAMBJCCDHAK.CalculateSize(LAMGBLKFCIE);
						if (FGGEABAEABB != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(FGGEABAEABB);
						}
						if (MMIDJDLDKCM)
						{
							num += 2;
						}
						num += AOPOLCPPPBC.CalculateSize(GDOBEJJNEGC);
						if (AAMJMDEBHMH != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(AAMJMDEBHMH);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public KEMIPLBBEKO(KEMIPLBBEKO FAGMGGJEEDO)
						: this()
					{
						AAMBJCCDHAK = FAGMGGJEEDO.AAMBJCCDHAK.Clone();
						DPGBOBOLFMH = FAGMGGJEEDO.DPGBOBOLFMH;
						EBPEMOCGENK = FAGMGGJEEDO.EBPEMOCGENK;
						AOPOLCPPPBC = FAGMGGJEEDO.AOPOLCPPPBC.Clone();
						KIIFJHMHHON = FAGMGGJEEDO.KIIFJHMHHON;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						AAMBJCCDHAK.WriteTo(ref PIDKCNDGKEF, LAMGBLKFCIE);
						if (FGGEABAEABB != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(FGGEABAEABB);
						}
						if (MMIDJDLDKCM)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteBool(MMIDJDLDKCM);
						}
						AOPOLCPPPBC.WriteTo(ref PIDKCNDGKEF, GDOBEJJNEGC);
						if (AAMJMDEBHMH != 0)
						{
							PIDKCNDGKEF.WriteRawTag(48);
							PIDKCNDGKEF.WriteUInt32(AAMJMDEBHMH);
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
				}

				public sealed class BDPECOEMICL : IMessage<BDPECOEMICL>, IMessage, IEquatable<BDPECOEMICL>, IDeepCloneable<BDPECOEMICL>, IBufferMessage
				{
					private static readonly MessageParser<BDPECOEMICL> MMNJJHHIGGP = new MessageParser<BDPECOEMICL>(() => new BDPECOEMICL());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int BJDGGEFLBFF = 1;

					private uint AMNPIGBKFCJ;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<BDPECOEMICL> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(1);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint BHHDFGNPJGE
					{
						get
						{
							return AMNPIGBKFCJ;
						}
						set
						{
							AMNPIGBKFCJ = value;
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
								BHHDFGNPJGE = NJLELAOLJLP.ReadUInt32();
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(BDPECOEMICL FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (BHHDFGNPJGE != FAGMGGJEEDO.BHHDFGNPJGE)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (BHHDFGNPJGE != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(BHHDFGNPJGE);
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
						if (BHHDFGNPJGE != 0)
						{
							num ^= BHHDFGNPJGE.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(BDPECOEMICL FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.BHHDFGNPJGE != 0)
							{
								BHHDFGNPJGE = FAGMGGJEEDO.BHHDFGNPJGE;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BDPECOEMICL(BDPECOEMICL FAGMGGJEEDO)
						: this()
					{
						AMNPIGBKFCJ = FAGMGGJEEDO.AMNPIGBKFCJ;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BDPECOEMICL Clone()
					{
						return new BDPECOEMICL(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BDPECOEMICL()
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						if (BHHDFGNPJGE != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(BHHDFGNPJGE);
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

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as BDPECOEMICL);
					}
				}

				public sealed class LNHNDBCPMMC : IMessage<LNHNDBCPMMC>, IMessage, IEquatable<LNHNDBCPMMC>, IDeepCloneable<LNHNDBCPMMC>, IBufferMessage
				{
					private static readonly MessageParser<LNHNDBCPMMC> MMNJJHHIGGP = new MessageParser<LNHNDBCPMMC>(() => new LNHNDBCPMMC());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int BJDGGEFLBFF = 1;

					private uint AMNPIGBKFCJ;

					public const int IKLHCABPFDM = 2;

					private uint GHLNBMEMMDB;

					public const int MHMKHLLBLAG = 3;

					private uint BBFMEGMPIEK;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<LNHNDBCPMMC> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(2);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint BHHDFGNPJGE
					{
						get
						{
							return AMNPIGBKFCJ;
						}
						set
						{
							AMNPIGBKFCJ = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint LJEOANJKIHD
					{
						get
						{
							return GHLNBMEMMDB;
						}
						set
						{
							GHLNBMEMMDB = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint KKGEHCPMFDC
					{
						get
						{
							return BBFMEGMPIEK;
						}
						set
						{
							BBFMEGMPIEK = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public LNHNDBCPMMC Clone()
					{
						return new LNHNDBCPMMC(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(LNHNDBCPMMC FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.BHHDFGNPJGE != 0)
							{
								BHHDFGNPJGE = FAGMGGJEEDO.BHHDFGNPJGE;
							}
							if (FAGMGGJEEDO.LJEOANJKIHD != 0)
							{
								LJEOANJKIHD = FAGMGGJEEDO.LJEOANJKIHD;
							}
							if (FAGMGGJEEDO.KKGEHCPMFDC != 0)
							{
								KKGEHCPMFDC = FAGMGGJEEDO.KKGEHCPMFDC;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public LNHNDBCPMMC(LNHNDBCPMMC FAGMGGJEEDO)
						: this()
					{
						AMNPIGBKFCJ = FAGMGGJEEDO.AMNPIGBKFCJ;
						GHLNBMEMMDB = FAGMGGJEEDO.GHLNBMEMMDB;
						BBFMEGMPIEK = FAGMGGJEEDO.BBFMEGMPIEK;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						if (BHHDFGNPJGE != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(BHHDFGNPJGE);
						}
						if (LJEOANJKIHD != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(LJEOANJKIHD);
						}
						if (KKGEHCPMFDC != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(KKGEHCPMFDC);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public LNHNDBCPMMC()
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
						if (BHHDFGNPJGE != 0)
						{
							num ^= BHHDFGNPJGE.GetHashCode();
						}
						if (LJEOANJKIHD != 0)
						{
							num ^= LJEOANJKIHD.GetHashCode();
						}
						if (KKGEHCPMFDC != 0)
						{
							num ^= KKGEHCPMFDC.GetHashCode();
						}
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
								BHHDFGNPJGE = NJLELAOLJLP.ReadUInt32();
								break;
							case 16u:
								LJEOANJKIHD = NJLELAOLJLP.ReadUInt32();
								break;
							case 24u:
								KKGEHCPMFDC = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (BHHDFGNPJGE != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(BHHDFGNPJGE);
						}
						if (LJEOANJKIHD != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(LJEOANJKIHD);
						}
						if (KKGEHCPMFDC != 0)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteUInt32(KKGEHCPMFDC);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
					public bool Equals(LNHNDBCPMMC FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (BHHDFGNPJGE != FAGMGGJEEDO.BHHDFGNPJGE)
						{
							return false;
						}
						if (LJEOANJKIHD != FAGMGGJEEDO.LJEOANJKIHD)
						{
							return false;
						}
						if (KKGEHCPMFDC != FAGMGGJEEDO.KKGEHCPMFDC)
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
						return Equals(FAGMGGJEEDO as LNHNDBCPMMC);
					}
				}

				public sealed class ODCMNCKNOGI : IMessage<ODCMNCKNOGI>, IMessage, IEquatable<ODCMNCKNOGI>, IDeepCloneable<ODCMNCKNOGI>, IBufferMessage
				{
					private static readonly MessageParser<ODCMNCKNOGI> MMNJJHHIGGP = new MessageParser<ODCMNCKNOGI>(() => new ODCMNCKNOGI());

					private UnknownFieldSet KJKHBLOGOJI;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<ODCMNCKNOGI> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(3);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(ODCMNCKNOGI FAGMGGJEEDO)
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
					public ODCMNCKNOGI Clone()
					{
						return new ODCMNCKNOGI(this);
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
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as ODCMNCKNOGI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public ODCMNCKNOGI()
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
					public ODCMNCKNOGI(ODCMNCKNOGI FAGMGGJEEDO)
						: this()
					{
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(ODCMNCKNOGI FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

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
					void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
					{
						uint num;
						while ((num = NJLELAOLJLP.ReadTag()) != 0)
						{
							KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						}
					}
				}

				public sealed class KHGCNHOFBHM : IMessage<KHGCNHOFBHM>, IMessage, IEquatable<KHGCNHOFBHM>, IDeepCloneable<KHGCNHOFBHM>, IBufferMessage
				{
					private static readonly MessageParser<KHGCNHOFBHM> MMNJJHHIGGP = new MessageParser<KHGCNHOFBHM>(() => new KHGCNHOFBHM());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int BJDGGEFLBFF = 1;

					private uint AMNPIGBKFCJ;

					public const int DCDJLKHJAGD = 2;

					private uint OFCGCOIMKEG;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<KHGCNHOFBHM> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(4);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint BHHDFGNPJGE
					{
						get
						{
							return AMNPIGBKFCJ;
						}
						set
						{
							AMNPIGBKFCJ = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint HCCEKGHIDPL
					{
						get
						{
							return OFCGCOIMKEG;
						}
						set
						{
							OFCGCOIMKEG = value;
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
						if (BHHDFGNPJGE != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(BHHDFGNPJGE);
						}
						if (HCCEKGHIDPL != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(HCCEKGHIDPL);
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
					public void MergeFrom(KHGCNHOFBHM FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.BHHDFGNPJGE != 0)
							{
								BHHDFGNPJGE = FAGMGGJEEDO.BHHDFGNPJGE;
							}
							if (FAGMGGJEEDO.HCCEKGHIDPL != 0)
							{
								HCCEKGHIDPL = FAGMGGJEEDO.HCCEKGHIDPL;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KHGCNHOFBHM()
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
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as KHGCNHOFBHM);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(KHGCNHOFBHM FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (BHHDFGNPJGE != FAGMGGJEEDO.BHHDFGNPJGE)
						{
							return false;
						}
						if (HCCEKGHIDPL != FAGMGGJEEDO.HCCEKGHIDPL)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KHGCNHOFBHM Clone()
					{
						return new KHGCNHOFBHM(this);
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
								BHHDFGNPJGE = NJLELAOLJLP.ReadUInt32();
								break;
							case 16u:
								HCCEKGHIDPL = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						if (BHHDFGNPJGE != 0)
						{
							num ^= BHHDFGNPJGE.GetHashCode();
						}
						if (HCCEKGHIDPL != 0)
						{
							num ^= HCCEKGHIDPL.GetHashCode();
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
						if (BHHDFGNPJGE != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(BHHDFGNPJGE);
						}
						if (HCCEKGHIDPL != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(HCCEKGHIDPL);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KHGCNHOFBHM(KHGCNHOFBHM FAGMGGJEEDO)
						: this()
					{
						AMNPIGBKFCJ = FAGMGGJEEDO.AMNPIGBKFCJ;
						OFCGCOIMKEG = FAGMGGJEEDO.OFCGCOIMKEG;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}
				}

				public sealed class BHLGCOLJBMP : IMessage<BHLGCOLJBMP>, IMessage, IEquatable<BHLGCOLJBMP>, IDeepCloneable<BHLGCOLJBMP>, IBufferMessage
				{
					private static readonly MessageParser<BHLGCOLJBMP> MMNJJHHIGGP = new MessageParser<BHLGCOLJBMP>(() => new BHLGCOLJBMP());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int LHPKFLBLGMC = 1;

					private HNNFJDEABKH IDFJHDEDKOM;

					public const int BJDGGEFLBFF = 2;

					private uint AMNPIGBKFCJ;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<BHLGCOLJBMP> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(5);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public HNNFJDEABKH LLPAGCDGMIK
					{
						get
						{
							return IDFJHDEDKOM;
						}
						set
						{
							IDFJHDEDKOM = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint BHHDFGNPJGE
					{
						get
						{
							return AMNPIGBKFCJ;
						}
						set
						{
							AMNPIGBKFCJ = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(BHLGCOLJBMP FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (LLPAGCDGMIK != FAGMGGJEEDO.LLPAGCDGMIK)
						{
							return false;
						}
						if (BHHDFGNPJGE != FAGMGGJEEDO.BHHDFGNPJGE)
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
					public override int GetHashCode()
					{
						int num = 1;
						if (LLPAGCDGMIK != HNNFJDEABKH.None)
						{
							num ^= LLPAGCDGMIK.GetHashCode();
						}
						if (BHHDFGNPJGE != 0)
						{
							num ^= BHHDFGNPJGE.GetHashCode();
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
					public BHLGCOLJBMP(BHLGCOLJBMP FAGMGGJEEDO)
						: this()
					{
						IDFJHDEDKOM = FAGMGGJEEDO.IDFJHDEDKOM;
						AMNPIGBKFCJ = FAGMGGJEEDO.AMNPIGBKFCJ;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (LLPAGCDGMIK != HNNFJDEABKH.None)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteEnum((int)LLPAGCDGMIK);
						}
						if (BHHDFGNPJGE != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(BHHDFGNPJGE);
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
						return Equals(FAGMGGJEEDO as BHLGCOLJBMP);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public BHLGCOLJBMP Clone()
					{
						return new BHLGCOLJBMP(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						if (LLPAGCDGMIK != HNNFJDEABKH.None)
						{
							num += 1 + CodedOutputStream.ComputeEnumSize((int)LLPAGCDGMIK);
						}
						if (BHHDFGNPJGE != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(BHHDFGNPJGE);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(BHLGCOLJBMP FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.LLPAGCDGMIK != HNNFJDEABKH.None)
							{
								LLPAGCDGMIK = FAGMGGJEEDO.LLPAGCDGMIK;
							}
							if (FAGMGGJEEDO.BHHDFGNPJGE != 0)
							{
								BHHDFGNPJGE = FAGMGGJEEDO.BHHDFGNPJGE;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BHLGCOLJBMP()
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
								LLPAGCDGMIK = (HNNFJDEABKH)NJLELAOLJLP.ReadEnum();
								break;
							case 16u:
								BHHDFGNPJGE = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}
				}

				public sealed class BEPFMHLBBOM : IMessage<BEPFMHLBBOM>, IMessage, IEquatable<BEPFMHLBBOM>, IDeepCloneable<BEPFMHLBBOM>, IBufferMessage
				{
					private static readonly MessageParser<BEPFMHLBBOM> MMNJJHHIGGP = new MessageParser<BEPFMHLBBOM>(() => new BEPFMHLBBOM());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int FBHJFMPKFJI = 1;

					private PMBOGKDFDJP LECGHCBBJJC;

					public const int OHDLDDKACKN = 2;

					private uint OHEKKFEFIIN;

					public const int HBIKFFKJFEP = 3;

					private int DLHKMDJDKIN;

					public const int ANHEJGGPGEF = 5;

					private static readonly FieldCodec<uint> LMFOAAEPIJH = FieldCodec.ForUInt32(42u);

					private readonly RepeatedField<uint> NJLOIHHEDON = new RepeatedField<uint>();

					public const int DANHPEKLFOC = 6;

					private uint LKIFIAKKKEP;

					public const int MHMKHLLBLAG = 7;

					private uint BBFMEGMPIEK;

					public const int MIJEGGNCJKM = 8;

					private uint OEKFBGDMKIP;

					public const int HKLJCCNEILC = 9;

					private int MAJDIEICGOJ;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<BEPFMHLBBOM> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(6);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public PMBOGKDFDJP JJEIJPAPPME
					{
						get
						{
							return LECGHCBBJJC;
						}
						set
						{
							LECGHCBBJJC = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint KMJFHKHIHJC
					{
						get
						{
							return OHEKKFEFIIN;
						}
						set
						{
							OHEKKFEFIIN = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int EKBDOEHHIKL
					{
						get
						{
							return DLHKMDJDKIN;
						}
						set
						{
							DLHKMDJDKIN = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public RepeatedField<uint> KPKKJEPOBKD => NJLOIHHEDON;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint KNJOBLKPBAO
					{
						get
						{
							return LKIFIAKKKEP;
						}
						set
						{
							LKIFIAKKKEP = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint KKGEHCPMFDC
					{
						get
						{
							return BBFMEGMPIEK;
						}
						set
						{
							BBFMEGMPIEK = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint HJMAHGFAMDE
					{
						get
						{
							return OEKFBGDMKIP;
						}
						set
						{
							OEKFBGDMKIP = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int PGNNCENKBHL
					{
						get
						{
							return MAJDIEICGOJ;
						}
						set
						{
							MAJDIEICGOJ = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BEPFMHLBBOM Clone()
					{
						return new BEPFMHLBBOM(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						if (JJEIJPAPPME != PMBOGKDFDJP.None)
						{
							num ^= JJEIJPAPPME.GetHashCode();
						}
						if (KMJFHKHIHJC != 0)
						{
							num ^= KMJFHKHIHJC.GetHashCode();
						}
						if (EKBDOEHHIKL != 0)
						{
							num ^= EKBDOEHHIKL.GetHashCode();
						}
						num ^= NJLOIHHEDON.GetHashCode();
						if (KNJOBLKPBAO != 0)
						{
							num ^= KNJOBLKPBAO.GetHashCode();
						}
						if (KKGEHCPMFDC != 0)
						{
							num ^= KKGEHCPMFDC.GetHashCode();
						}
						if (HJMAHGFAMDE != 0)
						{
							num ^= HJMAHGFAMDE.GetHashCode();
						}
						if (PGNNCENKBHL != 0)
						{
							num ^= PGNNCENKBHL.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(BEPFMHLBBOM FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.JJEIJPAPPME != PMBOGKDFDJP.None)
							{
								JJEIJPAPPME = FAGMGGJEEDO.JJEIJPAPPME;
							}
							if (FAGMGGJEEDO.KMJFHKHIHJC != 0)
							{
								KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
							}
							if (FAGMGGJEEDO.EKBDOEHHIKL != 0)
							{
								EKBDOEHHIKL = FAGMGGJEEDO.EKBDOEHHIKL;
							}
							NJLOIHHEDON.Add(FAGMGGJEEDO.NJLOIHHEDON);
							if (FAGMGGJEEDO.KNJOBLKPBAO != 0)
							{
								KNJOBLKPBAO = FAGMGGJEEDO.KNJOBLKPBAO;
							}
							if (FAGMGGJEEDO.KKGEHCPMFDC != 0)
							{
								KKGEHCPMFDC = FAGMGGJEEDO.KKGEHCPMFDC;
							}
							if (FAGMGGJEEDO.HJMAHGFAMDE != 0)
							{
								HJMAHGFAMDE = FAGMGGJEEDO.HJMAHGFAMDE;
							}
							if (FAGMGGJEEDO.PGNNCENKBHL != 0)
							{
								PGNNCENKBHL = FAGMGGJEEDO.PGNNCENKBHL;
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
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as BEPFMHLBBOM);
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
								JJEIJPAPPME = (PMBOGKDFDJP)NJLELAOLJLP.ReadEnum();
								break;
							case 16u:
								KMJFHKHIHJC = NJLELAOLJLP.ReadUInt32();
								break;
							case 24u:
								EKBDOEHHIKL = NJLELAOLJLP.ReadInt32();
								break;
							case 40u:
							case 42u:
								NJLOIHHEDON.AddEntriesFrom(ref NJLELAOLJLP, LMFOAAEPIJH);
								break;
							case 48u:
								KNJOBLKPBAO = NJLELAOLJLP.ReadUInt32();
								break;
							case 56u:
								KKGEHCPMFDC = NJLELAOLJLP.ReadUInt32();
								break;
							case 64u:
								HJMAHGFAMDE = NJLELAOLJLP.ReadUInt32();
								break;
							case 72u:
								PGNNCENKBHL = NJLELAOLJLP.ReadInt32();
								break;
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public BEPFMHLBBOM(BEPFMHLBBOM FAGMGGJEEDO)
						: this()
					{
						LECGHCBBJJC = FAGMGGJEEDO.LECGHCBBJJC;
						OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
						DLHKMDJDKIN = FAGMGGJEEDO.DLHKMDJDKIN;
						NJLOIHHEDON = FAGMGGJEEDO.NJLOIHHEDON.Clone();
						LKIFIAKKKEP = FAGMGGJEEDO.LKIFIAKKKEP;
						BBFMEGMPIEK = FAGMGGJEEDO.BBFMEGMPIEK;
						OEKFBGDMKIP = FAGMGGJEEDO.OEKFBGDMKIP;
						MAJDIEICGOJ = FAGMGGJEEDO.MAJDIEICGOJ;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						if (JJEIJPAPPME != PMBOGKDFDJP.None)
						{
							num += 1 + CodedOutputStream.ComputeEnumSize((int)JJEIJPAPPME);
						}
						if (KMJFHKHIHJC != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(KMJFHKHIHJC);
						}
						if (EKBDOEHHIKL != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(EKBDOEHHIKL);
						}
						num += NJLOIHHEDON.CalculateSize(LMFOAAEPIJH);
						if (KNJOBLKPBAO != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(KNJOBLKPBAO);
						}
						if (KKGEHCPMFDC != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(KKGEHCPMFDC);
						}
						if (HJMAHGFAMDE != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(HJMAHGFAMDE);
						}
						if (PGNNCENKBHL != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(PGNNCENKBHL);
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
						if (JJEIJPAPPME != PMBOGKDFDJP.None)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteEnum((int)JJEIJPAPPME);
						}
						if (KMJFHKHIHJC != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(KMJFHKHIHJC);
						}
						if (EKBDOEHHIKL != 0)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteInt32(EKBDOEHHIKL);
						}
						NJLOIHHEDON.WriteTo(ref PIDKCNDGKEF, LMFOAAEPIJH);
						if (KNJOBLKPBAO != 0)
						{
							PIDKCNDGKEF.WriteRawTag(48);
							PIDKCNDGKEF.WriteUInt32(KNJOBLKPBAO);
						}
						if (KKGEHCPMFDC != 0)
						{
							PIDKCNDGKEF.WriteRawTag(56);
							PIDKCNDGKEF.WriteUInt32(KKGEHCPMFDC);
						}
						if (HJMAHGFAMDE != 0)
						{
							PIDKCNDGKEF.WriteRawTag(64);
							PIDKCNDGKEF.WriteUInt32(HJMAHGFAMDE);
						}
						if (PGNNCENKBHL != 0)
						{
							PIDKCNDGKEF.WriteRawTag(72);
							PIDKCNDGKEF.WriteInt32(PGNNCENKBHL);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(BEPFMHLBBOM FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (JJEIJPAPPME != FAGMGGJEEDO.JJEIJPAPPME)
						{
							return false;
						}
						if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
						{
							return false;
						}
						if (EKBDOEHHIKL != FAGMGGJEEDO.EKBDOEHHIKL)
						{
							return false;
						}
						if (!NJLOIHHEDON.Equals(FAGMGGJEEDO.NJLOIHHEDON))
						{
							return false;
						}
						if (KNJOBLKPBAO != FAGMGGJEEDO.KNJOBLKPBAO)
						{
							return false;
						}
						if (KKGEHCPMFDC != FAGMGGJEEDO.KKGEHCPMFDC)
						{
							return false;
						}
						if (HJMAHGFAMDE != FAGMGGJEEDO.HJMAHGFAMDE)
						{
							return false;
						}
						if (PGNNCENKBHL != FAGMGGJEEDO.PGNNCENKBHL)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BEPFMHLBBOM()
					{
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
				}

				public sealed class GNECHPIFPNI : IMessage<GNECHPIFPNI>, IMessage, IEquatable<GNECHPIFPNI>, IDeepCloneable<GNECHPIFPNI>, IBufferMessage
				{
					private static readonly MessageParser<GNECHPIFPNI> MMNJJHHIGGP = new MessageParser<GNECHPIFPNI>(() => new GNECHPIFPNI());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int LGGHMEGCALN = 1;

					private uint MJLALMLBKDN;

					public const int DJHJNCEHEKD = 2;

					private uint AONJAPBFNOC;

					public const int BHPKEFCGCLK = 3;

					private uint BPJMLFLHJJI;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<GNECHPIFPNI> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(7);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint OBABGIKACIM
					{
						get
						{
							return MJLALMLBKDN;
						}
						set
						{
							MJLALMLBKDN = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint GHPGKMBLNGA
					{
						get
						{
							return AONJAPBFNOC;
						}
						set
						{
							AONJAPBFNOC = value;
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
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (OBABGIKACIM != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
						}
						if (GHPGKMBLNGA != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(GHPGKMBLNGA);
						}
						if (FEEJPOONKEC != 0)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteUInt32(FEEJPOONKEC);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public GNECHPIFPNI()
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
						return Equals(FAGMGGJEEDO as GNECHPIFPNI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public GNECHPIFPNI(GNECHPIFPNI FAGMGGJEEDO)
						: this()
					{
						MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
						AONJAPBFNOC = FAGMGGJEEDO.AONJAPBFNOC;
						BPJMLFLHJJI = FAGMGGJEEDO.BPJMLFLHJJI;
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
					public bool Equals(GNECHPIFPNI FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
						{
							return false;
						}
						if (GHPGKMBLNGA != FAGMGGJEEDO.GHPGKMBLNGA)
						{
							return false;
						}
						if (FEEJPOONKEC != FAGMGGJEEDO.FEEJPOONKEC)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public GNECHPIFPNI Clone()
					{
						return new GNECHPIFPNI(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						if (OBABGIKACIM != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
						}
						if (GHPGKMBLNGA != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(GHPGKMBLNGA);
						}
						if (FEEJPOONKEC != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(FEEJPOONKEC);
						}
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
						if (OBABGIKACIM != 0)
						{
							num ^= OBABGIKACIM.GetHashCode();
						}
						if (GHPGKMBLNGA != 0)
						{
							num ^= GHPGKMBLNGA.GetHashCode();
						}
						if (FEEJPOONKEC != 0)
						{
							num ^= FEEJPOONKEC.GetHashCode();
						}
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
					public void MergeFrom(GNECHPIFPNI FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.OBABGIKACIM != 0)
							{
								OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
							}
							if (FAGMGGJEEDO.GHPGKMBLNGA != 0)
							{
								GHPGKMBLNGA = FAGMGGJEEDO.GHPGKMBLNGA;
							}
							if (FAGMGGJEEDO.FEEJPOONKEC != 0)
							{
								FEEJPOONKEC = FAGMGGJEEDO.FEEJPOONKEC;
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
								OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
								break;
							case 16u:
								GHPGKMBLNGA = NJLELAOLJLP.ReadUInt32();
								break;
							case 24u:
								FEEJPOONKEC = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}
				}

				public sealed class MNMMMDKODCD : IMessage<MNMMMDKODCD>, IMessage, IEquatable<MNMMMDKODCD>, IDeepCloneable<MNMMMDKODCD>, IBufferMessage
				{
					public enum EGNFDLLLPHM
					{
						None = 0,
						DiceAdd = 2,
						DiceChange = 3,
						RollModify = 4,
						BuffRound = 6,
						GoodDiscount = 17,
						BuyDiscount = 18,
						Position = 20,
						BuffWithTagRound = 21,
						Score = 22,
						BuildingTypeChange = 23,
						BuildingOwnerChange = 24,
						BuildPrice = 25,
						BuyPrice = 26,
						OtherBuyPrice = 27,
						Penalty = 28,
						BuildingValue = 29,
						LuckyMaxMultiply = 30
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static class LKOLGLBLJMO
					{
						public enum PCKKLDONGAI
						{
							[OriginalName("SysTypeGrid")]
							Grid,
							[OriginalName("SysTypeLand")]
							Land,
							[OriginalName("SysTypeEvent")]
							Event,
							[OriginalName("SysTypeLandCost")]
							LandCost
						}

						public sealed class BEIMNCDLKIC : IMessage<BEIMNCDLKIC>, IMessage, IEquatable<BEIMNCDLKIC>, IDeepCloneable<BEIMNCDLKIC>, IBufferMessage
						{
							private static readonly MessageParser<BEIMNCDLKIC> MMNJJHHIGGP = new MessageParser<BEIMNCDLKIC>(() => new BEIMNCDLKIC());

							private UnknownFieldSet KJKHBLOGOJI;

							public const int OPHDBCIJJHM = 1;

							private PCKKLDONGAI FHPMAEELFMO;

							public const int MMCABONCJLH = 2;

							private int LCFNDCBLCGL;

							public const int JNLMBFCNNLI = 3;

							private CLGIEBDGBND IEJINBIPDOP;

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public static MessageParser<BEIMNCDLKIC> IDHIIDONIOL => MMNJJHHIGGP;

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public static MessageDescriptor AJBGJDMNCDO => MNMMMDKODCD.AJBGJDMNCDO.NestedTypes.get_Item(0);

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public PCKKLDONGAI JGOBFFOHCHL
							{
								get
								{
									return FHPMAEELFMO;
								}
								set
								{
									FHPMAEELFMO = value;
								}
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public int GPKFJNBHPEA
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
							public CLGIEBDGBND FLPJGEBEKOJ
							{
								get
								{
									return IEJINBIPDOP;
								}
								set
								{
									IEJINBIPDOP = value;
								}
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public override bool Equals(object FAGMGGJEEDO)
							{
								return Equals(FAGMGGJEEDO as BEIMNCDLKIC);
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public override int GetHashCode()
							{
								int num = 1;
								if (JGOBFFOHCHL != PCKKLDONGAI.Grid)
								{
									num ^= JGOBFFOHCHL.GetHashCode();
								}
								if (GPKFJNBHPEA != 0)
								{
									num ^= GPKFJNBHPEA.GetHashCode();
								}
								if (IEJINBIPDOP != null)
								{
									num ^= FLPJGEBEKOJ.GetHashCode();
								}
								if (KJKHBLOGOJI != null)
								{
									num ^= KJKHBLOGOJI.GetHashCode();
								}
								return num;
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public BEIMNCDLKIC(BEIMNCDLKIC FAGMGGJEEDO)
								: this()
							{
								FHPMAEELFMO = FAGMGGJEEDO.FHPMAEELFMO;
								LCFNDCBLCGL = FAGMGGJEEDO.LCFNDCBLCGL;
								IEJINBIPDOP = ((FAGMGGJEEDO.IEJINBIPDOP != null) ? FAGMGGJEEDO.IEJINBIPDOP.Clone() : null);
								KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public bool Equals(BEIMNCDLKIC FAGMGGJEEDO)
							{
								if (FAGMGGJEEDO == null)
								{
									return false;
								}
								if (FAGMGGJEEDO == this)
								{
									return true;
								}
								if (JGOBFFOHCHL != FAGMGGJEEDO.JGOBFFOHCHL)
								{
									return false;
								}
								if (GPKFJNBHPEA != FAGMGGJEEDO.GPKFJNBHPEA)
								{
									return false;
								}
								if (!object.Equals(FLPJGEBEKOJ, FAGMGGJEEDO.FLPJGEBEKOJ))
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

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public BEIMNCDLKIC()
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
								if (JGOBFFOHCHL != PCKKLDONGAI.Grid)
								{
									PIDKCNDGKEF.WriteRawTag(8);
									PIDKCNDGKEF.WriteEnum((int)JGOBFFOHCHL);
								}
								if (GPKFJNBHPEA != 0)
								{
									PIDKCNDGKEF.WriteRawTag(16);
									PIDKCNDGKEF.WriteInt32(GPKFJNBHPEA);
								}
								if (IEJINBIPDOP != null)
								{
									PIDKCNDGKEF.WriteRawTag(26);
									PIDKCNDGKEF.WriteMessage(FLPJGEBEKOJ);
								}
								if (KJKHBLOGOJI != null)
								{
									KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
								}
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public BEIMNCDLKIC Clone()
							{
								return new BEIMNCDLKIC(this);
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
										JGOBFFOHCHL = (PCKKLDONGAI)NJLELAOLJLP.ReadEnum();
										break;
									case 16u:
										GPKFJNBHPEA = NJLELAOLJLP.ReadInt32();
										break;
									case 26u:
										if (IEJINBIPDOP == null)
										{
											FLPJGEBEKOJ = new CLGIEBDGBND();
										}
										NJLELAOLJLP.ReadMessage(FLPJGEBEKOJ);
										break;
									}
								}
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public int CalculateSize()
							{
								int num = 0;
								if (JGOBFFOHCHL != PCKKLDONGAI.Grid)
								{
									num += 1 + CodedOutputStream.ComputeEnumSize((int)JGOBFFOHCHL);
								}
								if (GPKFJNBHPEA != 0)
								{
									num += 1 + CodedOutputStream.ComputeInt32Size(GPKFJNBHPEA);
								}
								if (IEJINBIPDOP != null)
								{
									num += 1 + CodedOutputStream.ComputeMessageSize(FLPJGEBEKOJ);
								}
								if (KJKHBLOGOJI != null)
								{
									num += KJKHBLOGOJI.CalculateSize();
								}
								return num;
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public void MergeFrom(BEIMNCDLKIC FAGMGGJEEDO)
							{
								if (FAGMGGJEEDO == null)
								{
									return;
								}
								if (FAGMGGJEEDO.JGOBFFOHCHL != PCKKLDONGAI.Grid)
								{
									JGOBFFOHCHL = FAGMGGJEEDO.JGOBFFOHCHL;
								}
								if (FAGMGGJEEDO.GPKFJNBHPEA != 0)
								{
									GPKFJNBHPEA = FAGMGGJEEDO.GPKFJNBHPEA;
								}
								if (FAGMGGJEEDO.IEJINBIPDOP != null)
								{
									if (IEJINBIPDOP == null)
									{
										FLPJGEBEKOJ = new CLGIEBDGBND();
									}
									FLPJGEBEKOJ.MergeFrom(FAGMGGJEEDO.FLPJGEBEKOJ);
								}
								KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public override string ToString()
							{
								return JsonFormatter.ToDiagnosticString(this);
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public void WriteTo(CodedOutputStream PIDKCNDGKEF)
							{
								PIDKCNDGKEF.WriteRawMessage(this);
							}
						}

						public sealed class IJKAFMJPPIM : IMessage<IJKAFMJPPIM>, IMessage, IEquatable<IJKAFMJPPIM>, IDeepCloneable<IJKAFMJPPIM>, IBufferMessage
						{
							private static readonly MessageParser<IJKAFMJPPIM> MMNJJHHIGGP = new MessageParser<IJKAFMJPPIM>(() => new IJKAFMJPPIM());

							private UnknownFieldSet KJKHBLOGOJI;

							public const int ABAFNKLDHBA = 1;

							private static readonly MapField<int, int>.Codec NLGFPNCEHFG = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 10u);

							private readonly MapField<int, int> NOINJAEKDNP = new MapField<int, int>();

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public static MessageParser<IJKAFMJPPIM> IDHIIDONIOL => MMNJJHHIGGP;

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public static MessageDescriptor AJBGJDMNCDO => MNMMMDKODCD.AJBGJDMNCDO.NestedTypes.get_Item(1);

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public MapField<int, int> LIHAIAPLGMA => NOINJAEKDNP;

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public IJKAFMJPPIM()
							{
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public bool Equals(IJKAFMJPPIM FAGMGGJEEDO)
							{
								if (FAGMGGJEEDO == null)
								{
									return false;
								}
								if (FAGMGGJEEDO == this)
								{
									return true;
								}
								if (!LIHAIAPLGMA.Equals(FAGMGGJEEDO.LIHAIAPLGMA))
								{
									return false;
								}
								return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public override bool Equals(object FAGMGGJEEDO)
							{
								return Equals(FAGMGGJEEDO as IJKAFMJPPIM);
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public IJKAFMJPPIM(IJKAFMJPPIM FAGMGGJEEDO)
								: this()
							{
								NOINJAEKDNP = FAGMGGJEEDO.NOINJAEKDNP.Clone();
								KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public int CalculateSize()
							{
								int num = 0;
								num += NOINJAEKDNP.CalculateSize(NLGFPNCEHFG);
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
								NOINJAEKDNP.WriteTo(ref PIDKCNDGKEF, NLGFPNCEHFG);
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
								num ^= LIHAIAPLGMA.GetHashCode();
								if (KJKHBLOGOJI != null)
								{
									num ^= KJKHBLOGOJI.GetHashCode();
								}
								return num;
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public IJKAFMJPPIM Clone()
							{
								return new IJKAFMJPPIM(this);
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
									if (num != 10)
									{
										KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
									}
									else
									{
										NOINJAEKDNP.AddEntriesFrom(ref NJLELAOLJLP, NLGFPNCEHFG);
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
							public void MergeFrom(IJKAFMJPPIM FAGMGGJEEDO)
							{
								if (FAGMGGJEEDO != null)
								{
									NOINJAEKDNP.Add(FAGMGGJEEDO.NOINJAEKDNP);
									KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
								}
							}
						}

						public sealed class PCPFKLOEDNN : IMessage<PCPFKLOEDNN>, IMessage, IEquatable<PCPFKLOEDNN>, IDeepCloneable<PCPFKLOEDNN>, IBufferMessage
						{
							private static readonly MessageParser<PCPFKLOEDNN> MMNJJHHIGGP = new MessageParser<PCPFKLOEDNN>(() => new PCPFKLOEDNN());

							private UnknownFieldSet KJKHBLOGOJI;

							public const int HLIIALOLGHF = 1;

							private static readonly MapField<int, int>.Codec OPDNNMHOLAH = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 10u);

							private readonly MapField<int, int> CABJNAKKGCD = new MapField<int, int>();

							public const int HAGLBAKGCFK = 2;

							private MEICBKILDEM JENIEICNGEE;

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public static MessageParser<PCPFKLOEDNN> IDHIIDONIOL => MMNJJHHIGGP;

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public static MessageDescriptor AJBGJDMNCDO => MNMMMDKODCD.AJBGJDMNCDO.NestedTypes.get_Item(2);

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public MapField<int, int> CBDDJEKDDMO => CABJNAKKGCD;

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public MEICBKILDEM ELBNPLJHEPB
							{
								get
								{
									return JENIEICNGEE;
								}
								set
								{
									JENIEICNGEE = value;
								}
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public PCPFKLOEDNN()
							{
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
								CABJNAKKGCD.WriteTo(ref PIDKCNDGKEF, OPDNNMHOLAH);
								if (ELBNPLJHEPB != MEICBKILDEM.Normal)
								{
									PIDKCNDGKEF.WriteRawTag(16);
									PIDKCNDGKEF.WriteEnum((int)ELBNPLJHEPB);
								}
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
								num ^= CBDDJEKDDMO.GetHashCode();
								if (ELBNPLJHEPB != MEICBKILDEM.Normal)
								{
									num ^= ELBNPLJHEPB.GetHashCode();
								}
								if (KJKHBLOGOJI != null)
								{
									num ^= KJKHBLOGOJI.GetHashCode();
								}
								return num;
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public PCPFKLOEDNN Clone()
							{
								return new PCPFKLOEDNN(this);
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public bool Equals(PCPFKLOEDNN FAGMGGJEEDO)
							{
								if (FAGMGGJEEDO == null)
								{
									return false;
								}
								if (FAGMGGJEEDO == this)
								{
									return true;
								}
								if (!CBDDJEKDDMO.Equals(FAGMGGJEEDO.CBDDJEKDDMO))
								{
									return false;
								}
								if (ELBNPLJHEPB != FAGMGGJEEDO.ELBNPLJHEPB)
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
								num += CABJNAKKGCD.CalculateSize(OPDNNMHOLAH);
								if (ELBNPLJHEPB != MEICBKILDEM.Normal)
								{
									num += 1 + CodedOutputStream.ComputeEnumSize((int)ELBNPLJHEPB);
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
								return Equals(FAGMGGJEEDO as PCPFKLOEDNN);
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public PCPFKLOEDNN(PCPFKLOEDNN FAGMGGJEEDO)
								: this()
							{
								CABJNAKKGCD = FAGMGGJEEDO.CABJNAKKGCD.Clone();
								JENIEICNGEE = FAGMGGJEEDO.JENIEICNGEE;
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
							public override string ToString()
							{
								return JsonFormatter.ToDiagnosticString(this);
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public void MergeFrom(PCPFKLOEDNN FAGMGGJEEDO)
							{
								if (FAGMGGJEEDO != null)
								{
									CABJNAKKGCD.Add(FAGMGGJEEDO.CABJNAKKGCD);
									if (FAGMGGJEEDO.ELBNPLJHEPB != MEICBKILDEM.Normal)
									{
										ELBNPLJHEPB = FAGMGGJEEDO.ELBNPLJHEPB;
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
									case 10u:
										CABJNAKKGCD.AddEntriesFrom(ref NJLELAOLJLP, OPDNNMHOLAH);
										break;
									case 16u:
										ELBNPLJHEPB = (MEICBKILDEM)NJLELAOLJLP.ReadEnum();
										break;
									}
								}
							}
						}

						public sealed class ODFALHDFGIB : IMessage<ODFALHDFGIB>, IMessage, IEquatable<ODFALHDFGIB>, IDeepCloneable<ODFALHDFGIB>, IBufferMessage
						{
							private static readonly MessageParser<ODFALHDFGIB> MMNJJHHIGGP = new MessageParser<ODFALHDFGIB>(() => new ODFALHDFGIB());

							private UnknownFieldSet KJKHBLOGOJI;

							public const int HCNEMJJANAL = 1;

							private static readonly MapField<int, int>.Codec PBMKFLMGJOL = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 10u);

							private readonly MapField<int, int> PEDPPOAKGLE = new MapField<int, int>();

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public static MessageParser<ODFALHDFGIB> IDHIIDONIOL => MMNJJHHIGGP;

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public static MessageDescriptor AJBGJDMNCDO => MNMMMDKODCD.AJBGJDMNCDO.NestedTypes.get_Item(3);

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public MapField<int, int> IDLEKIGAIJD => PEDPPOAKGLE;

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public void MergeFrom(ODFALHDFGIB FAGMGGJEEDO)
							{
								if (FAGMGGJEEDO != null)
								{
									PEDPPOAKGLE.Add(FAGMGGJEEDO.PEDPPOAKGLE);
									KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
								}
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public int CalculateSize()
							{
								int num = 0;
								num += PEDPPOAKGLE.CalculateSize(PBMKFLMGJOL);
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
								num ^= IDLEKIGAIJD.GetHashCode();
								if (KJKHBLOGOJI != null)
								{
									num ^= KJKHBLOGOJI.GetHashCode();
								}
								return num;
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public ODFALHDFGIB(ODFALHDFGIB FAGMGGJEEDO)
								: this()
							{
								PEDPPOAKGLE = FAGMGGJEEDO.PEDPPOAKGLE.Clone();
								KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public ODFALHDFGIB()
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
								PEDPPOAKGLE.WriteTo(ref PIDKCNDGKEF, PBMKFLMGJOL);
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

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public bool Equals(ODFALHDFGIB FAGMGGJEEDO)
							{
								if (FAGMGGJEEDO == null)
								{
									return false;
								}
								if (FAGMGGJEEDO == this)
								{
									return true;
								}
								if (!IDLEKIGAIJD.Equals(FAGMGGJEEDO.IDLEKIGAIJD))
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

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public override bool Equals(object FAGMGGJEEDO)
							{
								return Equals(FAGMGGJEEDO as ODFALHDFGIB);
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
										PEDPPOAKGLE.AddEntriesFrom(ref NJLELAOLJLP, PBMKFLMGJOL);
									}
								}
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public ODFALHDFGIB Clone()
							{
								return new ODFALHDFGIB(this);
							}
						}

						public sealed class PJDKIJLJLCI : IMessage<PJDKIJLJLCI>, IMessage, IEquatable<PJDKIJLJLCI>, IDeepCloneable<PJDKIJLJLCI>, IBufferMessage
						{
							private static readonly MessageParser<PJDKIJLJLCI> MMNJJHHIGGP = new MessageParser<PJDKIJLJLCI>(() => new PJDKIJLJLCI());

							private UnknownFieldSet KJKHBLOGOJI;

							public const int COGOCPEFKDN = 1;

							private uint MJCHPMFCACE;

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public static MessageParser<PJDKIJLJLCI> IDHIIDONIOL => MMNJJHHIGGP;

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public static MessageDescriptor AJBGJDMNCDO => MNMMMDKODCD.AJBGJDMNCDO.NestedTypes.get_Item(4);

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public uint MBIIDNOKBFM
							{
								get
								{
									return MJCHPMFCACE;
								}
								set
								{
									MJCHPMFCACE = value;
								}
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public int CalculateSize()
							{
								int num = 0;
								if (MBIIDNOKBFM != 0)
								{
									num += 1 + CodedOutputStream.ComputeUInt32Size(MBIIDNOKBFM);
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
									if (num != 8)
									{
										KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
									}
									else
									{
										MBIIDNOKBFM = NJLELAOLJLP.ReadUInt32();
									}
								}
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
							{
								if (MBIIDNOKBFM != 0)
								{
									PIDKCNDGKEF.WriteRawTag(8);
									PIDKCNDGKEF.WriteUInt32(MBIIDNOKBFM);
								}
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
								if (MBIIDNOKBFM != 0)
								{
									num ^= MBIIDNOKBFM.GetHashCode();
								}
								if (KJKHBLOGOJI != null)
								{
									num ^= KJKHBLOGOJI.GetHashCode();
								}
								return num;
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public void MergeFrom(PJDKIJLJLCI FAGMGGJEEDO)
							{
								if (FAGMGGJEEDO != null)
								{
									if (FAGMGGJEEDO.MBIIDNOKBFM != 0)
									{
										MBIIDNOKBFM = FAGMGGJEEDO.MBIIDNOKBFM;
									}
									KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
								}
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public PJDKIJLJLCI Clone()
							{
								return new PJDKIJLJLCI(this);
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public override bool Equals(object FAGMGGJEEDO)
							{
								return Equals(FAGMGGJEEDO as PJDKIJLJLCI);
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public PJDKIJLJLCI()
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
							public bool Equals(PJDKIJLJLCI FAGMGGJEEDO)
							{
								if (FAGMGGJEEDO == null)
								{
									return false;
								}
								if (FAGMGGJEEDO == this)
								{
									return true;
								}
								if (MBIIDNOKBFM != FAGMGGJEEDO.MBIIDNOKBFM)
								{
									return false;
								}
								return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public PJDKIJLJLCI(PJDKIJLJLCI FAGMGGJEEDO)
								: this()
							{
								MJCHPMFCACE = FAGMGGJEEDO.MJCHPMFCACE;
								KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public void MergeFrom(CodedInputStream NJLELAOLJLP)
							{
								NJLELAOLJLP.ReadRawMessage(this);
							}
						}

						public sealed class EOEHIKDEHGJ : IMessage<EOEHIKDEHGJ>, IMessage, IEquatable<EOEHIKDEHGJ>, IDeepCloneable<EOEHIKDEHGJ>, IBufferMessage
						{
							private static readonly MessageParser<EOEHIKDEHGJ> MMNJJHHIGGP = new MessageParser<EOEHIKDEHGJ>(() => new EOEHIKDEHGJ());

							private UnknownFieldSet KJKHBLOGOJI;

							public const int OAGMJJIGLHF = 1;

							private int EMPOALIKOMG;

							public const int LMDDDPMPCOL = 2;

							private int AGDGGJDHJGL;

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public static MessageParser<EOEHIKDEHGJ> IDHIIDONIOL => MMNJJHHIGGP;

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public static MessageDescriptor AJBGJDMNCDO => MNMMMDKODCD.AJBGJDMNCDO.NestedTypes.get_Item(5);

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public int MCECGOJNAPA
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

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public int JEFIOIDJCMD
							{
								get
								{
									return AGDGGJDHJGL;
								}
								set
								{
									AGDGGJDHJGL = value;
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
							public int CalculateSize()
							{
								int num = 0;
								if (MCECGOJNAPA != 0)
								{
									num += 1 + CodedOutputStream.ComputeInt32Size(MCECGOJNAPA);
								}
								if (JEFIOIDJCMD != 0)
								{
									num += 1 + CodedOutputStream.ComputeInt32Size(JEFIOIDJCMD);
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
								if (MCECGOJNAPA != 0)
								{
									PIDKCNDGKEF.WriteRawTag(8);
									PIDKCNDGKEF.WriteInt32(MCECGOJNAPA);
								}
								if (JEFIOIDJCMD != 0)
								{
									PIDKCNDGKEF.WriteRawTag(16);
									PIDKCNDGKEF.WriteInt32(JEFIOIDJCMD);
								}
								if (KJKHBLOGOJI != null)
								{
									KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
								}
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public EOEHIKDEHGJ()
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
							public void MergeFrom(EOEHIKDEHGJ FAGMGGJEEDO)
							{
								if (FAGMGGJEEDO != null)
								{
									if (FAGMGGJEEDO.MCECGOJNAPA != 0)
									{
										MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
									}
									if (FAGMGGJEEDO.JEFIOIDJCMD != 0)
									{
										JEFIOIDJCMD = FAGMGGJEEDO.JEFIOIDJCMD;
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
							public EOEHIKDEHGJ(EOEHIKDEHGJ FAGMGGJEEDO)
								: this()
							{
								EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
								AGDGGJDHJGL = FAGMGGJEEDO.AGDGGJDHJGL;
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
										MCECGOJNAPA = NJLELAOLJLP.ReadInt32();
										break;
									case 16u:
										JEFIOIDJCMD = NJLELAOLJLP.ReadInt32();
										break;
									}
								}
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public EOEHIKDEHGJ Clone()
							{
								return new EOEHIKDEHGJ(this);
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
								return Equals(FAGMGGJEEDO as EOEHIKDEHGJ);
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public override int GetHashCode()
							{
								int num = 1;
								if (MCECGOJNAPA != 0)
								{
									num ^= MCECGOJNAPA.GetHashCode();
								}
								if (JEFIOIDJCMD != 0)
								{
									num ^= JEFIOIDJCMD.GetHashCode();
								}
								if (KJKHBLOGOJI != null)
								{
									num ^= KJKHBLOGOJI.GetHashCode();
								}
								return num;
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public bool Equals(EOEHIKDEHGJ FAGMGGJEEDO)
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
								if (JEFIOIDJCMD != FAGMGGJEEDO.JEFIOIDJCMD)
								{
									return false;
								}
								return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
							}
						}

						public sealed class KPDHMNKFDOE : IMessage<KPDHMNKFDOE>, IMessage, IEquatable<KPDHMNKFDOE>, IDeepCloneable<KPDHMNKFDOE>, IBufferMessage
						{
							private static readonly MessageParser<KPDHMNKFDOE> MMNJJHHIGGP = new MessageParser<KPDHMNKFDOE>(() => new KPDHMNKFDOE());

							private UnknownFieldSet KJKHBLOGOJI;

							public const int FMGNKAJDPBA = 1;

							private int OCIPLJODEJI;

							public const int LMDDDPMPCOL = 2;

							private int AGDGGJDHJGL;

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public static MessageParser<KPDHMNKFDOE> IDHIIDONIOL => MMNJJHHIGGP;

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public static MessageDescriptor AJBGJDMNCDO => MNMMMDKODCD.AJBGJDMNCDO.NestedTypes.get_Item(6);

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public int DIODKDCNOPM
							{
								get
								{
									return OCIPLJODEJI;
								}
								set
								{
									OCIPLJODEJI = value;
								}
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public int JEFIOIDJCMD
							{
								get
								{
									return AGDGGJDHJGL;
								}
								set
								{
									AGDGGJDHJGL = value;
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
							public KPDHMNKFDOE(KPDHMNKFDOE FAGMGGJEEDO)
								: this()
							{
								OCIPLJODEJI = FAGMGGJEEDO.OCIPLJODEJI;
								AGDGGJDHJGL = FAGMGGJEEDO.AGDGGJDHJGL;
								KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public override string ToString()
							{
								return JsonFormatter.ToDiagnosticString(this);
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public void MergeFrom(KPDHMNKFDOE FAGMGGJEEDO)
							{
								if (FAGMGGJEEDO != null)
								{
									if (FAGMGGJEEDO.DIODKDCNOPM != 0)
									{
										DIODKDCNOPM = FAGMGGJEEDO.DIODKDCNOPM;
									}
									if (FAGMGGJEEDO.JEFIOIDJCMD != 0)
									{
										JEFIOIDJCMD = FAGMGGJEEDO.JEFIOIDJCMD;
									}
									KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
								}
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public int CalculateSize()
							{
								int num = 0;
								if (DIODKDCNOPM != 0)
								{
									num += 1 + CodedOutputStream.ComputeInt32Size(DIODKDCNOPM);
								}
								if (JEFIOIDJCMD != 0)
								{
									num += 1 + CodedOutputStream.ComputeInt32Size(JEFIOIDJCMD);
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
								return Equals(FAGMGGJEEDO as KPDHMNKFDOE);
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public bool Equals(KPDHMNKFDOE FAGMGGJEEDO)
							{
								if (FAGMGGJEEDO == null)
								{
									return false;
								}
								if (FAGMGGJEEDO == this)
								{
									return true;
								}
								if (DIODKDCNOPM != FAGMGGJEEDO.DIODKDCNOPM)
								{
									return false;
								}
								if (JEFIOIDJCMD != FAGMGGJEEDO.JEFIOIDJCMD)
								{
									return false;
								}
								return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public KPDHMNKFDOE Clone()
							{
								return new KPDHMNKFDOE(this);
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public override int GetHashCode()
							{
								int num = 1;
								if (DIODKDCNOPM != 0)
								{
									num ^= DIODKDCNOPM.GetHashCode();
								}
								if (JEFIOIDJCMD != 0)
								{
									num ^= JEFIOIDJCMD.GetHashCode();
								}
								if (KJKHBLOGOJI != null)
								{
									num ^= KJKHBLOGOJI.GetHashCode();
								}
								return num;
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public KPDHMNKFDOE()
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
										DIODKDCNOPM = NJLELAOLJLP.ReadInt32();
										break;
									case 16u:
										JEFIOIDJCMD = NJLELAOLJLP.ReadInt32();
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

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
							{
								if (DIODKDCNOPM != 0)
								{
									PIDKCNDGKEF.WriteRawTag(8);
									PIDKCNDGKEF.WriteInt32(DIODKDCNOPM);
								}
								if (JEFIOIDJCMD != 0)
								{
									PIDKCNDGKEF.WriteRawTag(16);
									PIDKCNDGKEF.WriteInt32(JEFIOIDJCMD);
								}
								if (KJKHBLOGOJI != null)
								{
									KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
								}
							}
						}

						public sealed class IPIMFPJHGLO : IMessage<IPIMFPJHGLO>, IMessage, IEquatable<IPIMFPJHGLO>, IDeepCloneable<IPIMFPJHGLO>, IBufferMessage
						{
							private static readonly MessageParser<IPIMFPJHGLO> MMNJJHHIGGP = new MessageParser<IPIMFPJHGLO>(() => new IPIMFPJHGLO());

							private UnknownFieldSet KJKHBLOGOJI;

							public const int DKMFGIJAKHC = 1;

							private uint FHOEANJCLLG;

							public const int JNLMBFCNNLI = 2;

							private CLGIEBDGBND IEJINBIPDOP;

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public static MessageParser<IPIMFPJHGLO> IDHIIDONIOL => MMNJJHHIGGP;

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public static MessageDescriptor AJBGJDMNCDO => MNMMMDKODCD.AJBGJDMNCDO.NestedTypes.get_Item(7);

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public uint LODIOEFIEEP
							{
								get
								{
									return FHOEANJCLLG;
								}
								set
								{
									FHOEANJCLLG = value;
								}
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public CLGIEBDGBND FLPJGEBEKOJ
							{
								get
								{
									return IEJINBIPDOP;
								}
								set
								{
									IEJINBIPDOP = value;
								}
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public override int GetHashCode()
							{
								int num = 1;
								if (LODIOEFIEEP != 0)
								{
									num ^= LODIOEFIEEP.GetHashCode();
								}
								if (IEJINBIPDOP != null)
								{
									num ^= FLPJGEBEKOJ.GetHashCode();
								}
								if (KJKHBLOGOJI != null)
								{
									num ^= KJKHBLOGOJI.GetHashCode();
								}
								return num;
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public IPIMFPJHGLO()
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
							public void MergeFrom(IPIMFPJHGLO FAGMGGJEEDO)
							{
								if (FAGMGGJEEDO == null)
								{
									return;
								}
								if (FAGMGGJEEDO.LODIOEFIEEP != 0)
								{
									LODIOEFIEEP = FAGMGGJEEDO.LODIOEFIEEP;
								}
								if (FAGMGGJEEDO.IEJINBIPDOP != null)
								{
									if (IEJINBIPDOP == null)
									{
										FLPJGEBEKOJ = new CLGIEBDGBND();
									}
									FLPJGEBEKOJ.MergeFrom(FAGMGGJEEDO.FLPJGEBEKOJ);
								}
								KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public override bool Equals(object FAGMGGJEEDO)
							{
								return Equals(FAGMGGJEEDO as IPIMFPJHGLO);
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public void MergeFrom(CodedInputStream NJLELAOLJLP)
							{
								NJLELAOLJLP.ReadRawMessage(this);
							}

							[GeneratedCode("protoc", null)]
							[DebuggerNonUserCode]
							public IPIMFPJHGLO Clone()
							{
								return new IPIMFPJHGLO(this);
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public override string ToString()
							{
								return JsonFormatter.ToDiagnosticString(this);
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public bool Equals(IPIMFPJHGLO FAGMGGJEEDO)
							{
								if (FAGMGGJEEDO == null)
								{
									return false;
								}
								if (FAGMGGJEEDO == this)
								{
									return true;
								}
								if (LODIOEFIEEP != FAGMGGJEEDO.LODIOEFIEEP)
								{
									return false;
								}
								if (!object.Equals(FLPJGEBEKOJ, FAGMGGJEEDO.FLPJGEBEKOJ))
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
										LODIOEFIEEP = NJLELAOLJLP.ReadUInt32();
										break;
									case 18u:
										if (IEJINBIPDOP == null)
										{
											FLPJGEBEKOJ = new CLGIEBDGBND();
										}
										NJLELAOLJLP.ReadMessage(FLPJGEBEKOJ);
										break;
									}
								}
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							public int CalculateSize()
							{
								int num = 0;
								if (LODIOEFIEEP != 0)
								{
									num += 1 + CodedOutputStream.ComputeUInt32Size(LODIOEFIEEP);
								}
								if (IEJINBIPDOP != null)
								{
									num += 1 + CodedOutputStream.ComputeMessageSize(FLPJGEBEKOJ);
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
							public IPIMFPJHGLO(IPIMFPJHGLO FAGMGGJEEDO)
								: this()
							{
								FHOEANJCLLG = FAGMGGJEEDO.FHOEANJCLLG;
								IEJINBIPDOP = ((FAGMGGJEEDO.IEJINBIPDOP != null) ? FAGMGGJEEDO.IEJINBIPDOP.Clone() : null);
								KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
							}

							[DebuggerNonUserCode]
							[GeneratedCode("protoc", null)]
							void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
							{
								if (LODIOEFIEEP != 0)
								{
									PIDKCNDGKEF.WriteRawTag(8);
									PIDKCNDGKEF.WriteUInt32(LODIOEFIEEP);
								}
								if (IEJINBIPDOP != null)
								{
									PIDKCNDGKEF.WriteRawTag(18);
									PIDKCNDGKEF.WriteMessage(FLPJGEBEKOJ);
								}
								if (KJKHBLOGOJI != null)
								{
									KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
								}
							}
						}
					}

					private static readonly MessageParser<MNMMMDKODCD> MMNJJHHIGGP = new MessageParser<MNMMMDKODCD>(() => new MNMMMDKODCD());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int DNPFIEENGNM = 2;

					public const int AONKNGEINMJ = 3;

					public const int JOKEJDIHBFA = 4;

					public const int HNBALCCGGIO = 6;

					public const int MDECKECEHCC = 17;

					public const int NLDPDKAENKB = 18;

					public const int NCINFPFKICI = 20;

					public const int GMADCIALPKL = 21;

					public const int LGJGEALGIBK = 22;

					public const int BPILKMBHJNM = 23;

					public const int BHHKHBKFJCA = 24;

					public const int HHPCBOILAJP = 25;

					public const int LFLCAENDAOA = 26;

					public const int FHDDELJHELO = 27;

					public const int DJBJALJEPNJ = 28;

					public const int AHJOAJPDFDI = 29;

					public const int CPJEJBFDPIO = 30;

					private object ADCPJPLDBEE;

					private EGNFDLLLPHM FMJKOJJGBMA;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<MNMMMDKODCD> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(8);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public LKOLGLBLJMO.PCPFKLOEDNN IEIPGHFPGHJ
					{
						get
						{
							if (FMJKOJJGBMA != EGNFDLLLPHM.DiceAdd)
							{
								return null;
							}
							return (LKOLGLBLJMO.PCPFKLOEDNN)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? EGNFDLLLPHM.DiceAdd : EGNFDLLLPHM.None);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public LKOLGLBLJMO.PCPFKLOEDNN GKMEINAFGAI
					{
						get
						{
							if (FMJKOJJGBMA != EGNFDLLLPHM.DiceChange)
							{
								return null;
							}
							return (LKOLGLBLJMO.PCPFKLOEDNN)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? EGNFDLLLPHM.DiceChange : EGNFDLLLPHM.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public LKOLGLBLJMO.ODFALHDFGIB APNMCDPJICJ
					{
						get
						{
							if (FMJKOJJGBMA != EGNFDLLLPHM.RollModify)
							{
								return null;
							}
							return (LKOLGLBLJMO.ODFALHDFGIB)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? EGNFDLLLPHM.RollModify : EGNFDLLLPHM.None);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public LKOLGLBLJMO.EOEHIKDEHGJ HDOEBIELMCO
					{
						get
						{
							if (FMJKOJJGBMA != EGNFDLLLPHM.BuffRound)
							{
								return null;
							}
							return (LKOLGLBLJMO.EOEHIKDEHGJ)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? EGNFDLLLPHM.BuffRound : EGNFDLLLPHM.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public LKOLGLBLJMO.IJKAFMJPPIM ANOMHPADIHN
					{
						get
						{
							if (FMJKOJJGBMA != EGNFDLLLPHM.GoodDiscount)
							{
								return null;
							}
							return (LKOLGLBLJMO.IJKAFMJPPIM)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? EGNFDLLLPHM.GoodDiscount : EGNFDLLLPHM.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public LKOLGLBLJMO.IJKAFMJPPIM ECNCIAIADFA
					{
						get
						{
							if (FMJKOJJGBMA != EGNFDLLLPHM.BuyDiscount)
							{
								return null;
							}
							return (LKOLGLBLJMO.IJKAFMJPPIM)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? EGNFDLLLPHM.BuyDiscount : EGNFDLLLPHM.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public LKOLGLBLJMO.PJDKIJLJLCI BMPKMJAHGJB
					{
						get
						{
							if (FMJKOJJGBMA != EGNFDLLLPHM.Position)
							{
								return null;
							}
							return (LKOLGLBLJMO.PJDKIJLJLCI)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? EGNFDLLLPHM.Position : EGNFDLLLPHM.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public LKOLGLBLJMO.KPDHMNKFDOE CFCODDAKHHG
					{
						get
						{
							if (FMJKOJJGBMA != EGNFDLLLPHM.BuffWithTagRound)
							{
								return null;
							}
							return (LKOLGLBLJMO.KPDHMNKFDOE)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? EGNFDLLLPHM.BuffWithTagRound : EGNFDLLLPHM.None);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int OOPCDMFNNIE
					{
						get
						{
							if (FMJKOJJGBMA != EGNFDLLLPHM.Score)
							{
								return 0;
							}
							return (int)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = EGNFDLLLPHM.Score;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public IKLHJJEHJDE JFICMJEMEIE
					{
						get
						{
							if (FMJKOJJGBMA != EGNFDLLLPHM.BuildingTypeChange)
							{
								return null;
							}
							return (IKLHJJEHJDE)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? EGNFDLLLPHM.BuildingTypeChange : EGNFDLLLPHM.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public IKLHJJEHJDE HJAKNEMJOKH
					{
						get
						{
							if (FMJKOJJGBMA != EGNFDLLLPHM.BuildingOwnerChange)
							{
								return null;
							}
							return (IKLHJJEHJDE)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? EGNFDLLLPHM.BuildingOwnerChange : EGNFDLLLPHM.None);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public LKOLGLBLJMO.IPIMFPJHGLO HKDNBGACOAH
					{
						get
						{
							if (FMJKOJJGBMA != EGNFDLLLPHM.BuildPrice)
							{
								return null;
							}
							return (LKOLGLBLJMO.IPIMFPJHGLO)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? EGNFDLLLPHM.BuildPrice : EGNFDLLLPHM.None);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public LKOLGLBLJMO.IPIMFPJHGLO LMPEJGMJBDK
					{
						get
						{
							if (FMJKOJJGBMA != EGNFDLLLPHM.BuyPrice)
							{
								return null;
							}
							return (LKOLGLBLJMO.IPIMFPJHGLO)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? EGNFDLLLPHM.BuyPrice : EGNFDLLLPHM.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public LKOLGLBLJMO.IPIMFPJHGLO GEBOBBBMKMO
					{
						get
						{
							if (FMJKOJJGBMA != EGNFDLLLPHM.OtherBuyPrice)
							{
								return null;
							}
							return (LKOLGLBLJMO.IPIMFPJHGLO)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? EGNFDLLLPHM.OtherBuyPrice : EGNFDLLLPHM.None);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public LKOLGLBLJMO.IPIMFPJHGLO POONMCGHBBA
					{
						get
						{
							if (FMJKOJJGBMA != EGNFDLLLPHM.Penalty)
							{
								return null;
							}
							return (LKOLGLBLJMO.IPIMFPJHGLO)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? EGNFDLLLPHM.Penalty : EGNFDLLLPHM.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public LKOLGLBLJMO.IPIMFPJHGLO HOODAKOLJEO
					{
						get
						{
							if (FMJKOJJGBMA != EGNFDLLLPHM.BuildingValue)
							{
								return null;
							}
							return (LKOLGLBLJMO.IPIMFPJHGLO)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? EGNFDLLLPHM.BuildingValue : EGNFDLLLPHM.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint CEAMKDOBBCD
					{
						get
						{
							if (FMJKOJJGBMA != EGNFDLLLPHM.LuckyMaxMultiply)
							{
								return 0u;
							}
							return (uint)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = EGNFDLLLPHM.LuckyMaxMultiply;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public EGNFDLLLPHM OCBKOKIHDOB => FMJKOJJGBMA;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (FMJKOJJGBMA == EGNFDLLLPHM.DiceAdd)
						{
							PIDKCNDGKEF.WriteRawTag(18);
							PIDKCNDGKEF.WriteMessage(IEIPGHFPGHJ);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.DiceChange)
						{
							PIDKCNDGKEF.WriteRawTag(26);
							PIDKCNDGKEF.WriteMessage(GKMEINAFGAI);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.RollModify)
						{
							PIDKCNDGKEF.WriteRawTag(34);
							PIDKCNDGKEF.WriteMessage(APNMCDPJICJ);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuffRound)
						{
							PIDKCNDGKEF.WriteRawTag(50);
							PIDKCNDGKEF.WriteMessage(HDOEBIELMCO);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.GoodDiscount)
						{
							PIDKCNDGKEF.WriteRawTag(138, 1);
							PIDKCNDGKEF.WriteMessage(ANOMHPADIHN);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuyDiscount)
						{
							PIDKCNDGKEF.WriteRawTag(146, 1);
							PIDKCNDGKEF.WriteMessage(ECNCIAIADFA);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.Position)
						{
							PIDKCNDGKEF.WriteRawTag(162, 1);
							PIDKCNDGKEF.WriteMessage(BMPKMJAHGJB);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuffWithTagRound)
						{
							PIDKCNDGKEF.WriteRawTag(170, 1);
							PIDKCNDGKEF.WriteMessage(CFCODDAKHHG);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.Score)
						{
							PIDKCNDGKEF.WriteRawTag(176, 1);
							PIDKCNDGKEF.WriteInt32(OOPCDMFNNIE);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuildingTypeChange)
						{
							PIDKCNDGKEF.WriteRawTag(186, 1);
							PIDKCNDGKEF.WriteMessage(JFICMJEMEIE);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuildingOwnerChange)
						{
							PIDKCNDGKEF.WriteRawTag(194, 1);
							PIDKCNDGKEF.WriteMessage(HJAKNEMJOKH);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuildPrice)
						{
							PIDKCNDGKEF.WriteRawTag(202, 1);
							PIDKCNDGKEF.WriteMessage(HKDNBGACOAH);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuyPrice)
						{
							PIDKCNDGKEF.WriteRawTag(210, 1);
							PIDKCNDGKEF.WriteMessage(LMPEJGMJBDK);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.OtherBuyPrice)
						{
							PIDKCNDGKEF.WriteRawTag(218, 1);
							PIDKCNDGKEF.WriteMessage(GEBOBBBMKMO);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.Penalty)
						{
							PIDKCNDGKEF.WriteRawTag(226, 1);
							PIDKCNDGKEF.WriteMessage(POONMCGHBBA);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuildingValue)
						{
							PIDKCNDGKEF.WriteRawTag(234, 1);
							PIDKCNDGKEF.WriteMessage(HOODAKOLJEO);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.LuckyMaxMultiply)
						{
							PIDKCNDGKEF.WriteRawTag(240, 1);
							PIDKCNDGKEF.WriteUInt32(CEAMKDOBBCD);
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
						return Equals(FAGMGGJEEDO as MNMMMDKODCD);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(MNMMMDKODCD FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return;
						}
						switch (FAGMGGJEEDO.OCBKOKIHDOB)
						{
						case EGNFDLLLPHM.DiceAdd:
							if (IEIPGHFPGHJ == null)
							{
								IEIPGHFPGHJ = new LKOLGLBLJMO.PCPFKLOEDNN();
							}
							IEIPGHFPGHJ.MergeFrom(FAGMGGJEEDO.IEIPGHFPGHJ);
							break;
						case EGNFDLLLPHM.DiceChange:
							if (GKMEINAFGAI == null)
							{
								GKMEINAFGAI = new LKOLGLBLJMO.PCPFKLOEDNN();
							}
							GKMEINAFGAI.MergeFrom(FAGMGGJEEDO.GKMEINAFGAI);
							break;
						case EGNFDLLLPHM.RollModify:
							if (APNMCDPJICJ == null)
							{
								APNMCDPJICJ = new LKOLGLBLJMO.ODFALHDFGIB();
							}
							APNMCDPJICJ.MergeFrom(FAGMGGJEEDO.APNMCDPJICJ);
							break;
						case EGNFDLLLPHM.BuffRound:
							if (HDOEBIELMCO == null)
							{
								HDOEBIELMCO = new LKOLGLBLJMO.EOEHIKDEHGJ();
							}
							HDOEBIELMCO.MergeFrom(FAGMGGJEEDO.HDOEBIELMCO);
							break;
						case EGNFDLLLPHM.GoodDiscount:
							if (ANOMHPADIHN == null)
							{
								ANOMHPADIHN = new LKOLGLBLJMO.IJKAFMJPPIM();
							}
							ANOMHPADIHN.MergeFrom(FAGMGGJEEDO.ANOMHPADIHN);
							break;
						case EGNFDLLLPHM.BuyDiscount:
							if (ECNCIAIADFA == null)
							{
								ECNCIAIADFA = new LKOLGLBLJMO.IJKAFMJPPIM();
							}
							ECNCIAIADFA.MergeFrom(FAGMGGJEEDO.ECNCIAIADFA);
							break;
						case EGNFDLLLPHM.Position:
							if (BMPKMJAHGJB == null)
							{
								BMPKMJAHGJB = new LKOLGLBLJMO.PJDKIJLJLCI();
							}
							BMPKMJAHGJB.MergeFrom(FAGMGGJEEDO.BMPKMJAHGJB);
							break;
						case EGNFDLLLPHM.BuffWithTagRound:
							if (CFCODDAKHHG == null)
							{
								CFCODDAKHHG = new LKOLGLBLJMO.KPDHMNKFDOE();
							}
							CFCODDAKHHG.MergeFrom(FAGMGGJEEDO.CFCODDAKHHG);
							break;
						case EGNFDLLLPHM.Score:
							OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
							break;
						case EGNFDLLLPHM.BuildingTypeChange:
							if (JFICMJEMEIE == null)
							{
								JFICMJEMEIE = new IKLHJJEHJDE();
							}
							JFICMJEMEIE.MergeFrom(FAGMGGJEEDO.JFICMJEMEIE);
							break;
						case EGNFDLLLPHM.BuildingOwnerChange:
							if (HJAKNEMJOKH == null)
							{
								HJAKNEMJOKH = new IKLHJJEHJDE();
							}
							HJAKNEMJOKH.MergeFrom(FAGMGGJEEDO.HJAKNEMJOKH);
							break;
						case EGNFDLLLPHM.BuildPrice:
							if (HKDNBGACOAH == null)
							{
								HKDNBGACOAH = new LKOLGLBLJMO.IPIMFPJHGLO();
							}
							HKDNBGACOAH.MergeFrom(FAGMGGJEEDO.HKDNBGACOAH);
							break;
						case EGNFDLLLPHM.BuyPrice:
							if (LMPEJGMJBDK == null)
							{
								LMPEJGMJBDK = new LKOLGLBLJMO.IPIMFPJHGLO();
							}
							LMPEJGMJBDK.MergeFrom(FAGMGGJEEDO.LMPEJGMJBDK);
							break;
						case EGNFDLLLPHM.OtherBuyPrice:
							if (GEBOBBBMKMO == null)
							{
								GEBOBBBMKMO = new LKOLGLBLJMO.IPIMFPJHGLO();
							}
							GEBOBBBMKMO.MergeFrom(FAGMGGJEEDO.GEBOBBBMKMO);
							break;
						case EGNFDLLLPHM.Penalty:
							if (POONMCGHBBA == null)
							{
								POONMCGHBBA = new LKOLGLBLJMO.IPIMFPJHGLO();
							}
							POONMCGHBBA.MergeFrom(FAGMGGJEEDO.POONMCGHBBA);
							break;
						case EGNFDLLLPHM.BuildingValue:
							if (HOODAKOLJEO == null)
							{
								HOODAKOLJEO = new LKOLGLBLJMO.IPIMFPJHGLO();
							}
							HOODAKOLJEO.MergeFrom(FAGMGGJEEDO.HOODAKOLJEO);
							break;
						case EGNFDLLLPHM.LuckyMaxMultiply:
							CEAMKDOBBCD = FAGMGGJEEDO.CEAMKDOBBCD;
							break;
						}
						KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public MNMMMDKODCD(MNMMMDKODCD FAGMGGJEEDO)
						: this()
					{
						switch (FAGMGGJEEDO.OCBKOKIHDOB)
						{
						case EGNFDLLLPHM.DiceAdd:
							IEIPGHFPGHJ = FAGMGGJEEDO.IEIPGHFPGHJ.Clone();
							break;
						case EGNFDLLLPHM.DiceChange:
							GKMEINAFGAI = FAGMGGJEEDO.GKMEINAFGAI.Clone();
							break;
						case EGNFDLLLPHM.RollModify:
							APNMCDPJICJ = FAGMGGJEEDO.APNMCDPJICJ.Clone();
							break;
						case EGNFDLLLPHM.BuffRound:
							HDOEBIELMCO = FAGMGGJEEDO.HDOEBIELMCO.Clone();
							break;
						case EGNFDLLLPHM.GoodDiscount:
							ANOMHPADIHN = FAGMGGJEEDO.ANOMHPADIHN.Clone();
							break;
						case EGNFDLLLPHM.BuyDiscount:
							ECNCIAIADFA = FAGMGGJEEDO.ECNCIAIADFA.Clone();
							break;
						case EGNFDLLLPHM.Position:
							BMPKMJAHGJB = FAGMGGJEEDO.BMPKMJAHGJB.Clone();
							break;
						case EGNFDLLLPHM.BuffWithTagRound:
							CFCODDAKHHG = FAGMGGJEEDO.CFCODDAKHHG.Clone();
							break;
						case EGNFDLLLPHM.Score:
							OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
							break;
						case EGNFDLLLPHM.BuildingTypeChange:
							JFICMJEMEIE = FAGMGGJEEDO.JFICMJEMEIE.Clone();
							break;
						case EGNFDLLLPHM.BuildingOwnerChange:
							HJAKNEMJOKH = FAGMGGJEEDO.HJAKNEMJOKH.Clone();
							break;
						case EGNFDLLLPHM.BuildPrice:
							HKDNBGACOAH = FAGMGGJEEDO.HKDNBGACOAH.Clone();
							break;
						case EGNFDLLLPHM.BuyPrice:
							LMPEJGMJBDK = FAGMGGJEEDO.LMPEJGMJBDK.Clone();
							break;
						case EGNFDLLLPHM.OtherBuyPrice:
							GEBOBBBMKMO = FAGMGGJEEDO.GEBOBBBMKMO.Clone();
							break;
						case EGNFDLLLPHM.Penalty:
							POONMCGHBBA = FAGMGGJEEDO.POONMCGHBBA.Clone();
							break;
						case EGNFDLLLPHM.BuildingValue:
							HOODAKOLJEO = FAGMGGJEEDO.HOODAKOLJEO.Clone();
							break;
						case EGNFDLLLPHM.LuckyMaxMultiply:
							CEAMKDOBBCD = FAGMGGJEEDO.CEAMKDOBBCD;
							break;
						}
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(MNMMMDKODCD FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!object.Equals(IEIPGHFPGHJ, FAGMGGJEEDO.IEIPGHFPGHJ))
						{
							return false;
						}
						if (!object.Equals(GKMEINAFGAI, FAGMGGJEEDO.GKMEINAFGAI))
						{
							return false;
						}
						if (!object.Equals(APNMCDPJICJ, FAGMGGJEEDO.APNMCDPJICJ))
						{
							return false;
						}
						if (!object.Equals(HDOEBIELMCO, FAGMGGJEEDO.HDOEBIELMCO))
						{
							return false;
						}
						if (!object.Equals(ANOMHPADIHN, FAGMGGJEEDO.ANOMHPADIHN))
						{
							return false;
						}
						if (!object.Equals(ECNCIAIADFA, FAGMGGJEEDO.ECNCIAIADFA))
						{
							return false;
						}
						if (!object.Equals(BMPKMJAHGJB, FAGMGGJEEDO.BMPKMJAHGJB))
						{
							return false;
						}
						if (!object.Equals(CFCODDAKHHG, FAGMGGJEEDO.CFCODDAKHHG))
						{
							return false;
						}
						if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
						{
							return false;
						}
						if (!object.Equals(JFICMJEMEIE, FAGMGGJEEDO.JFICMJEMEIE))
						{
							return false;
						}
						if (!object.Equals(HJAKNEMJOKH, FAGMGGJEEDO.HJAKNEMJOKH))
						{
							return false;
						}
						if (!object.Equals(HKDNBGACOAH, FAGMGGJEEDO.HKDNBGACOAH))
						{
							return false;
						}
						if (!object.Equals(LMPEJGMJBDK, FAGMGGJEEDO.LMPEJGMJBDK))
						{
							return false;
						}
						if (!object.Equals(GEBOBBBMKMO, FAGMGGJEEDO.GEBOBBBMKMO))
						{
							return false;
						}
						if (!object.Equals(POONMCGHBBA, FAGMGGJEEDO.POONMCGHBBA))
						{
							return false;
						}
						if (!object.Equals(HOODAKOLJEO, FAGMGGJEEDO.HOODAKOLJEO))
						{
							return false;
						}
						if (CEAMKDOBBCD != FAGMGGJEEDO.CEAMKDOBBCD)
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
					public int CalculateSize()
					{
						int num = 0;
						if (FMJKOJJGBMA == EGNFDLLLPHM.DiceAdd)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(IEIPGHFPGHJ);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.DiceChange)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(GKMEINAFGAI);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.RollModify)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(APNMCDPJICJ);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuffRound)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(HDOEBIELMCO);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.GoodDiscount)
						{
							num += 2 + CodedOutputStream.ComputeMessageSize(ANOMHPADIHN);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuyDiscount)
						{
							num += 2 + CodedOutputStream.ComputeMessageSize(ECNCIAIADFA);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.Position)
						{
							num += 2 + CodedOutputStream.ComputeMessageSize(BMPKMJAHGJB);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuffWithTagRound)
						{
							num += 2 + CodedOutputStream.ComputeMessageSize(CFCODDAKHHG);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.Score)
						{
							num += 2 + CodedOutputStream.ComputeInt32Size(OOPCDMFNNIE);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuildingTypeChange)
						{
							num += 2 + CodedOutputStream.ComputeMessageSize(JFICMJEMEIE);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuildingOwnerChange)
						{
							num += 2 + CodedOutputStream.ComputeMessageSize(HJAKNEMJOKH);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuildPrice)
						{
							num += 2 + CodedOutputStream.ComputeMessageSize(HKDNBGACOAH);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuyPrice)
						{
							num += 2 + CodedOutputStream.ComputeMessageSize(LMPEJGMJBDK);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.OtherBuyPrice)
						{
							num += 2 + CodedOutputStream.ComputeMessageSize(GEBOBBBMKMO);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.Penalty)
						{
							num += 2 + CodedOutputStream.ComputeMessageSize(POONMCGHBBA);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuildingValue)
						{
							num += 2 + CodedOutputStream.ComputeMessageSize(HOODAKOLJEO);
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.LuckyMaxMultiply)
						{
							num += 2 + CodedOutputStream.ComputeUInt32Size(CEAMKDOBBCD);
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
							case 18u:
							{
								LKOLGLBLJMO.PCPFKLOEDNN pCPFKLOEDNN2 = new LKOLGLBLJMO.PCPFKLOEDNN();
								if (FMJKOJJGBMA == EGNFDLLLPHM.DiceAdd)
								{
									pCPFKLOEDNN2.MergeFrom(IEIPGHFPGHJ);
								}
								NJLELAOLJLP.ReadMessage(pCPFKLOEDNN2);
								IEIPGHFPGHJ = pCPFKLOEDNN2;
								break;
							}
							case 26u:
							{
								LKOLGLBLJMO.PCPFKLOEDNN pCPFKLOEDNN = new LKOLGLBLJMO.PCPFKLOEDNN();
								if (FMJKOJJGBMA == EGNFDLLLPHM.DiceChange)
								{
									pCPFKLOEDNN.MergeFrom(GKMEINAFGAI);
								}
								NJLELAOLJLP.ReadMessage(pCPFKLOEDNN);
								GKMEINAFGAI = pCPFKLOEDNN;
								break;
							}
							case 34u:
							{
								LKOLGLBLJMO.ODFALHDFGIB oDFALHDFGIB = new LKOLGLBLJMO.ODFALHDFGIB();
								if (FMJKOJJGBMA == EGNFDLLLPHM.RollModify)
								{
									oDFALHDFGIB.MergeFrom(APNMCDPJICJ);
								}
								NJLELAOLJLP.ReadMessage(oDFALHDFGIB);
								APNMCDPJICJ = oDFALHDFGIB;
								break;
							}
							case 50u:
							{
								LKOLGLBLJMO.EOEHIKDEHGJ eOEHIKDEHGJ = new LKOLGLBLJMO.EOEHIKDEHGJ();
								if (FMJKOJJGBMA == EGNFDLLLPHM.BuffRound)
								{
									eOEHIKDEHGJ.MergeFrom(HDOEBIELMCO);
								}
								NJLELAOLJLP.ReadMessage(eOEHIKDEHGJ);
								HDOEBIELMCO = eOEHIKDEHGJ;
								break;
							}
							case 138u:
							{
								LKOLGLBLJMO.IJKAFMJPPIM iJKAFMJPPIM = new LKOLGLBLJMO.IJKAFMJPPIM();
								if (FMJKOJJGBMA == EGNFDLLLPHM.GoodDiscount)
								{
									iJKAFMJPPIM.MergeFrom(ANOMHPADIHN);
								}
								NJLELAOLJLP.ReadMessage(iJKAFMJPPIM);
								ANOMHPADIHN = iJKAFMJPPIM;
								break;
							}
							case 146u:
							{
								LKOLGLBLJMO.IJKAFMJPPIM iJKAFMJPPIM2 = new LKOLGLBLJMO.IJKAFMJPPIM();
								if (FMJKOJJGBMA == EGNFDLLLPHM.BuyDiscount)
								{
									iJKAFMJPPIM2.MergeFrom(ECNCIAIADFA);
								}
								NJLELAOLJLP.ReadMessage(iJKAFMJPPIM2);
								ECNCIAIADFA = iJKAFMJPPIM2;
								break;
							}
							case 162u:
							{
								LKOLGLBLJMO.PJDKIJLJLCI pJDKIJLJLCI = new LKOLGLBLJMO.PJDKIJLJLCI();
								if (FMJKOJJGBMA == EGNFDLLLPHM.Position)
								{
									pJDKIJLJLCI.MergeFrom(BMPKMJAHGJB);
								}
								NJLELAOLJLP.ReadMessage(pJDKIJLJLCI);
								BMPKMJAHGJB = pJDKIJLJLCI;
								break;
							}
							case 170u:
							{
								LKOLGLBLJMO.KPDHMNKFDOE kPDHMNKFDOE = new LKOLGLBLJMO.KPDHMNKFDOE();
								if (FMJKOJJGBMA == EGNFDLLLPHM.BuffWithTagRound)
								{
									kPDHMNKFDOE.MergeFrom(CFCODDAKHHG);
								}
								NJLELAOLJLP.ReadMessage(kPDHMNKFDOE);
								CFCODDAKHHG = kPDHMNKFDOE;
								break;
							}
							case 176u:
								OOPCDMFNNIE = NJLELAOLJLP.ReadInt32();
								break;
							case 186u:
							{
								IKLHJJEHJDE iKLHJJEHJDE = new IKLHJJEHJDE();
								if (FMJKOJJGBMA == EGNFDLLLPHM.BuildingTypeChange)
								{
									iKLHJJEHJDE.MergeFrom(JFICMJEMEIE);
								}
								NJLELAOLJLP.ReadMessage(iKLHJJEHJDE);
								JFICMJEMEIE = iKLHJJEHJDE;
								break;
							}
							case 194u:
							{
								IKLHJJEHJDE iKLHJJEHJDE2 = new IKLHJJEHJDE();
								if (FMJKOJJGBMA == EGNFDLLLPHM.BuildingOwnerChange)
								{
									iKLHJJEHJDE2.MergeFrom(HJAKNEMJOKH);
								}
								NJLELAOLJLP.ReadMessage(iKLHJJEHJDE2);
								HJAKNEMJOKH = iKLHJJEHJDE2;
								break;
							}
							case 202u:
							{
								LKOLGLBLJMO.IPIMFPJHGLO iPIMFPJHGLO5 = new LKOLGLBLJMO.IPIMFPJHGLO();
								if (FMJKOJJGBMA == EGNFDLLLPHM.BuildPrice)
								{
									iPIMFPJHGLO5.MergeFrom(HKDNBGACOAH);
								}
								NJLELAOLJLP.ReadMessage(iPIMFPJHGLO5);
								HKDNBGACOAH = iPIMFPJHGLO5;
								break;
							}
							case 210u:
							{
								LKOLGLBLJMO.IPIMFPJHGLO iPIMFPJHGLO4 = new LKOLGLBLJMO.IPIMFPJHGLO();
								if (FMJKOJJGBMA == EGNFDLLLPHM.BuyPrice)
								{
									iPIMFPJHGLO4.MergeFrom(LMPEJGMJBDK);
								}
								NJLELAOLJLP.ReadMessage(iPIMFPJHGLO4);
								LMPEJGMJBDK = iPIMFPJHGLO4;
								break;
							}
							case 218u:
							{
								LKOLGLBLJMO.IPIMFPJHGLO iPIMFPJHGLO3 = new LKOLGLBLJMO.IPIMFPJHGLO();
								if (FMJKOJJGBMA == EGNFDLLLPHM.OtherBuyPrice)
								{
									iPIMFPJHGLO3.MergeFrom(GEBOBBBMKMO);
								}
								NJLELAOLJLP.ReadMessage(iPIMFPJHGLO3);
								GEBOBBBMKMO = iPIMFPJHGLO3;
								break;
							}
							case 226u:
							{
								LKOLGLBLJMO.IPIMFPJHGLO iPIMFPJHGLO2 = new LKOLGLBLJMO.IPIMFPJHGLO();
								if (FMJKOJJGBMA == EGNFDLLLPHM.Penalty)
								{
									iPIMFPJHGLO2.MergeFrom(POONMCGHBBA);
								}
								NJLELAOLJLP.ReadMessage(iPIMFPJHGLO2);
								POONMCGHBBA = iPIMFPJHGLO2;
								break;
							}
							case 234u:
							{
								LKOLGLBLJMO.IPIMFPJHGLO iPIMFPJHGLO = new LKOLGLBLJMO.IPIMFPJHGLO();
								if (FMJKOJJGBMA == EGNFDLLLPHM.BuildingValue)
								{
									iPIMFPJHGLO.MergeFrom(HOODAKOLJEO);
								}
								NJLELAOLJLP.ReadMessage(iPIMFPJHGLO);
								HOODAKOLJEO = iPIMFPJHGLO;
								break;
							}
							case 240u:
								CEAMKDOBBCD = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public MNMMMDKODCD Clone()
					{
						return new MNMMMDKODCD(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public MNMMMDKODCD()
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
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						if (FMJKOJJGBMA == EGNFDLLLPHM.DiceAdd)
						{
							num ^= IEIPGHFPGHJ.GetHashCode();
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.DiceChange)
						{
							num ^= GKMEINAFGAI.GetHashCode();
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.RollModify)
						{
							num ^= APNMCDPJICJ.GetHashCode();
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuffRound)
						{
							num ^= HDOEBIELMCO.GetHashCode();
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.GoodDiscount)
						{
							num ^= ANOMHPADIHN.GetHashCode();
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuyDiscount)
						{
							num ^= ECNCIAIADFA.GetHashCode();
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.Position)
						{
							num ^= BMPKMJAHGJB.GetHashCode();
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuffWithTagRound)
						{
							num ^= CFCODDAKHHG.GetHashCode();
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.Score)
						{
							num ^= OOPCDMFNNIE.GetHashCode();
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuildingTypeChange)
						{
							num ^= JFICMJEMEIE.GetHashCode();
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuildingOwnerChange)
						{
							num ^= HJAKNEMJOKH.GetHashCode();
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuildPrice)
						{
							num ^= HKDNBGACOAH.GetHashCode();
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuyPrice)
						{
							num ^= LMPEJGMJBDK.GetHashCode();
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.OtherBuyPrice)
						{
							num ^= GEBOBBBMKMO.GetHashCode();
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.Penalty)
						{
							num ^= POONMCGHBBA.GetHashCode();
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.BuildingValue)
						{
							num ^= HOODAKOLJEO.GetHashCode();
						}
						if (FMJKOJJGBMA == EGNFDLLLPHM.LuckyMaxMultiply)
						{
							num ^= CEAMKDOBBCD.GetHashCode();
						}
						num ^= (int)FMJKOJJGBMA;
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void IDIJPEEMDAB()
					{
						FMJKOJJGBMA = EGNFDLLLPHM.None;
						ADCPJPLDBEE = null;
					}
				}

				public sealed class JCMCDAOBHEB : IMessage<JCMCDAOBHEB>, IMessage, IEquatable<JCMCDAOBHEB>, IDeepCloneable<JCMCDAOBHEB>, IBufferMessage
				{
					private static readonly MessageParser<JCMCDAOBHEB> MMNJJHHIGGP = new MessageParser<JCMCDAOBHEB>(() => new JCMCDAOBHEB());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int FKLKIJGCJOL = 1;

					private uint HODGPJMHFCG;

					public const int POHLJIENEIB = 2;

					private bool JHDAIPAIKIK;

					public const int GPEDALLFKNJ = 3;

					private static readonly FieldCodec<MNMMMDKODCD> MFHPGKJLCMD = FieldCodec.ForMessage(26u, MNMMMDKODCD.IDHIIDONIOL);

					private readonly RepeatedField<MNMMMDKODCD> FDEMHHMBGCE = new RepeatedField<MNMMMDKODCD>();

					public const int DCDJLKHJAGD = 4;

					private int OFCGCOIMKEG;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<JCMCDAOBHEB> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(9);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint BDLBLCAEKGM
					{
						get
						{
							return HODGPJMHFCG;
						}
						set
						{
							HODGPJMHFCG = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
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

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public RepeatedField<MNMMMDKODCD> ENBEBEFIOGL => FDEMHHMBGCE;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int HCCEKGHIDPL
					{
						get
						{
							return OFCGCOIMKEG;
						}
						set
						{
							OFCGCOIMKEG = value;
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
								BDLBLCAEKGM = NJLELAOLJLP.ReadUInt32();
								break;
							case 16u:
								KKPCLJBFNJI = NJLELAOLJLP.ReadBool();
								break;
							case 26u:
								FDEMHHMBGCE.AddEntriesFrom(ref NJLELAOLJLP, MFHPGKJLCMD);
								break;
							case 32u:
								HCCEKGHIDPL = NJLELAOLJLP.ReadInt32();
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						if (BDLBLCAEKGM != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(BDLBLCAEKGM);
						}
						if (KKPCLJBFNJI)
						{
							num += 2;
						}
						num += FDEMHHMBGCE.CalculateSize(MFHPGKJLCMD);
						if (HCCEKGHIDPL != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(HCCEKGHIDPL);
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
					public override int GetHashCode()
					{
						int num = 1;
						if (BDLBLCAEKGM != 0)
						{
							num ^= BDLBLCAEKGM.GetHashCode();
						}
						if (KKPCLJBFNJI)
						{
							num ^= KKPCLJBFNJI.GetHashCode();
						}
						num ^= FDEMHHMBGCE.GetHashCode();
						if (HCCEKGHIDPL != 0)
						{
							num ^= HCCEKGHIDPL.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(JCMCDAOBHEB FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.BDLBLCAEKGM != 0)
							{
								BDLBLCAEKGM = FAGMGGJEEDO.BDLBLCAEKGM;
							}
							if (FAGMGGJEEDO.KKPCLJBFNJI)
							{
								KKPCLJBFNJI = FAGMGGJEEDO.KKPCLJBFNJI;
							}
							FDEMHHMBGCE.Add(FAGMGGJEEDO.FDEMHHMBGCE);
							if (FAGMGGJEEDO.HCCEKGHIDPL != 0)
							{
								HCCEKGHIDPL = FAGMGGJEEDO.HCCEKGHIDPL;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(JCMCDAOBHEB FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (BDLBLCAEKGM != FAGMGGJEEDO.BDLBLCAEKGM)
						{
							return false;
						}
						if (KKPCLJBFNJI != FAGMGGJEEDO.KKPCLJBFNJI)
						{
							return false;
						}
						if (!FDEMHHMBGCE.Equals(FAGMGGJEEDO.FDEMHHMBGCE))
						{
							return false;
						}
						if (HCCEKGHIDPL != FAGMGGJEEDO.HCCEKGHIDPL)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as JCMCDAOBHEB);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public JCMCDAOBHEB()
					{
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (BDLBLCAEKGM != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(BDLBLCAEKGM);
						}
						if (KKPCLJBFNJI)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteBool(KKPCLJBFNJI);
						}
						FDEMHHMBGCE.WriteTo(ref PIDKCNDGKEF, MFHPGKJLCMD);
						if (HCCEKGHIDPL != 0)
						{
							PIDKCNDGKEF.WriteRawTag(32);
							PIDKCNDGKEF.WriteInt32(HCCEKGHIDPL);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
					public JCMCDAOBHEB(JCMCDAOBHEB FAGMGGJEEDO)
						: this()
					{
						HODGPJMHFCG = FAGMGGJEEDO.HODGPJMHFCG;
						JHDAIPAIKIK = FAGMGGJEEDO.JHDAIPAIKIK;
						FDEMHHMBGCE = FAGMGGJEEDO.FDEMHHMBGCE.Clone();
						OFCGCOIMKEG = FAGMGGJEEDO.OFCGCOIMKEG;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public JCMCDAOBHEB Clone()
					{
						return new JCMCDAOBHEB(this);
					}
				}

				public sealed class OLBEMLBAADN : IMessage<OLBEMLBAADN>, IMessage, IEquatable<OLBEMLBAADN>, IDeepCloneable<OLBEMLBAADN>, IBufferMessage
				{
					private static readonly MessageParser<OLBEMLBAADN> MMNJJHHIGGP = new MessageParser<OLBEMLBAADN>(() => new OLBEMLBAADN());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int CGNMLAIKJAJ = 1;

					private int POJLCCODJIH;

					public const int NPOLMBBJKFJ = 2;

					private MEICBKILDEM JCMECPJCHDF;

					public const int MALIMNILOMJ = 3;

					private int OIBFJEHNBEM;

					public const int JJLMDDNPIKG = 4;

					private uint IGPBMCCLFOI;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<OLBEMLBAADN> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(10);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int MOLNBGJGIPN
					{
						get
						{
							return POJLCCODJIH;
						}
						set
						{
							POJLCCODJIH = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public MEICBKILDEM NLKCEHGPKIG
					{
						get
						{
							return JCMECPJCHDF;
						}
						set
						{
							JCMECPJCHDF = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int FGBJJOCFBKP
					{
						get
						{
							return OIBFJEHNBEM;
						}
						set
						{
							OIBFJEHNBEM = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint BHJJHABHLIL
					{
						get
						{
							return IGPBMCCLFOI;
						}
						set
						{
							IGPBMCCLFOI = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (MOLNBGJGIPN != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteInt32(MOLNBGJGIPN);
						}
						if (NLKCEHGPKIG != MEICBKILDEM.Normal)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteEnum((int)NLKCEHGPKIG);
						}
						if (FGBJJOCFBKP != 0)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteInt32(FGBJJOCFBKP);
						}
						if (BHJJHABHLIL != 0)
						{
							PIDKCNDGKEF.WriteRawTag(32);
							PIDKCNDGKEF.WriteUInt32(BHJJHABHLIL);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(OLBEMLBAADN FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.MOLNBGJGIPN != 0)
							{
								MOLNBGJGIPN = FAGMGGJEEDO.MOLNBGJGIPN;
							}
							if (FAGMGGJEEDO.NLKCEHGPKIG != MEICBKILDEM.Normal)
							{
								NLKCEHGPKIG = FAGMGGJEEDO.NLKCEHGPKIG;
							}
							if (FAGMGGJEEDO.FGBJJOCFBKP != 0)
							{
								FGBJJOCFBKP = FAGMGGJEEDO.FGBJJOCFBKP;
							}
							if (FAGMGGJEEDO.BHJJHABHLIL != 0)
							{
								BHJJHABHLIL = FAGMGGJEEDO.BHJJHABHLIL;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						if (MOLNBGJGIPN != 0)
						{
							num ^= MOLNBGJGIPN.GetHashCode();
						}
						if (NLKCEHGPKIG != MEICBKILDEM.Normal)
						{
							num ^= NLKCEHGPKIG.GetHashCode();
						}
						if (FGBJJOCFBKP != 0)
						{
							num ^= FGBJJOCFBKP.GetHashCode();
						}
						if (BHJJHABHLIL != 0)
						{
							num ^= BHJJHABHLIL.GetHashCode();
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
						if (MOLNBGJGIPN != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(MOLNBGJGIPN);
						}
						if (NLKCEHGPKIG != MEICBKILDEM.Normal)
						{
							num += 1 + CodedOutputStream.ComputeEnumSize((int)NLKCEHGPKIG);
						}
						if (FGBJJOCFBKP != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(FGBJJOCFBKP);
						}
						if (BHJJHABHLIL != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(BHJJHABHLIL);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(OLBEMLBAADN FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (MOLNBGJGIPN != FAGMGGJEEDO.MOLNBGJGIPN)
						{
							return false;
						}
						if (NLKCEHGPKIG != FAGMGGJEEDO.NLKCEHGPKIG)
						{
							return false;
						}
						if (FGBJJOCFBKP != FAGMGGJEEDO.FGBJJOCFBKP)
						{
							return false;
						}
						if (BHJJHABHLIL != FAGMGGJEEDO.BHJJHABHLIL)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as OLBEMLBAADN);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public OLBEMLBAADN()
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public OLBEMLBAADN(OLBEMLBAADN FAGMGGJEEDO)
						: this()
					{
						POJLCCODJIH = FAGMGGJEEDO.POJLCCODJIH;
						JCMECPJCHDF = FAGMGGJEEDO.JCMECPJCHDF;
						OIBFJEHNBEM = FAGMGGJEEDO.OIBFJEHNBEM;
						IGPBMCCLFOI = FAGMGGJEEDO.IGPBMCCLFOI;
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
								MOLNBGJGIPN = NJLELAOLJLP.ReadInt32();
								break;
							case 16u:
								NLKCEHGPKIG = (MEICBKILDEM)NJLELAOLJLP.ReadEnum();
								break;
							case 24u:
								FGBJJOCFBKP = NJLELAOLJLP.ReadInt32();
								break;
							case 32u:
								BHJJHABHLIL = NJLELAOLJLP.ReadUInt32();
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
					public OLBEMLBAADN Clone()
					{
						return new OLBEMLBAADN(this);
					}
				}

				public sealed class IMGCDIKKHMH : IMessage<IMGCDIKKHMH>, IMessage, IEquatable<IMGCDIKKHMH>, IDeepCloneable<IMGCDIKKHMH>, IBufferMessage
				{
					private static readonly MessageParser<IMGCDIKKHMH> MMNJJHHIGGP = new MessageParser<IMGCDIKKHMH>(() => new IMGCDIKKHMH());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int PONOKGEPKOG = 1;

					private uint ANKENFMPIKA;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<IMGCDIKKHMH> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(11);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint KKKCENBMFKI
					{
						get
						{
							return ANKENFMPIKA;
						}
						set
						{
							ANKENFMPIKA = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as IMGCDIKKHMH);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						if (KKKCENBMFKI != 0)
						{
							num ^= KKKCENBMFKI.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public IMGCDIKKHMH Clone()
					{
						return new IMGCDIKKHMH(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public IMGCDIKKHMH()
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
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (KKKCENBMFKI != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(KKKCENBMFKI);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						if (KKKCENBMFKI != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(KKKCENBMFKI);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(IMGCDIKKHMH FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.KKKCENBMFKI != 0)
							{
								KKKCENBMFKI = FAGMGGJEEDO.KKKCENBMFKI;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(IMGCDIKKHMH FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (KKKCENBMFKI != FAGMGGJEEDO.KKKCENBMFKI)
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
								KKKCENBMFKI = NJLELAOLJLP.ReadUInt32();
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public IMGCDIKKHMH(IMGCDIKKHMH FAGMGGJEEDO)
						: this()
					{
						ANKENFMPIKA = FAGMGGJEEDO.ANKENFMPIKA;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}
				}

				public sealed class BMNKJFPECGK : IMessage<BMNKJFPECGK>, IMessage, IEquatable<BMNKJFPECGK>, IDeepCloneable<BMNKJFPECGK>, IBufferMessage
				{
					private static readonly MessageParser<BMNKJFPECGK> MMNJJHHIGGP = new MessageParser<BMNKJFPECGK>(() => new BMNKJFPECGK());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int DCDJLKHJAGD = 1;

					private uint OFCGCOIMKEG;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<BMNKJFPECGK> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(12);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint HCCEKGHIDPL
					{
						get
						{
							return OFCGCOIMKEG;
						}
						set
						{
							OFCGCOIMKEG = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as BMNKJFPECGK);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public BMNKJFPECGK(BMNKJFPECGK FAGMGGJEEDO)
						: this()
					{
						OFCGCOIMKEG = FAGMGGJEEDO.OFCGCOIMKEG;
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
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (HCCEKGHIDPL != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(HCCEKGHIDPL);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(BMNKJFPECGK FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (HCCEKGHIDPL != FAGMGGJEEDO.HCCEKGHIDPL)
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
						if (HCCEKGHIDPL != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(HCCEKGHIDPL);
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
								HCCEKGHIDPL = NJLELAOLJLP.ReadUInt32();
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						if (HCCEKGHIDPL != 0)
						{
							num ^= HCCEKGHIDPL.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public BMNKJFPECGK()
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
					public BMNKJFPECGK Clone()
					{
						return new BMNKJFPECGK(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(BMNKJFPECGK FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.HCCEKGHIDPL != 0)
							{
								HCCEKGHIDPL = FAGMGGJEEDO.HCCEKGHIDPL;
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
				}

				public sealed class KDKMKIKIJFK : IMessage<KDKMKIKIJFK>, IMessage, IEquatable<KDKMKIKIJFK>, IDeepCloneable<KDKMKIKIJFK>, IBufferMessage
				{
					private static readonly MessageParser<KDKMKIKIJFK> MMNJJHHIGGP = new MessageParser<KDKMKIKIJFK>(() => new KDKMKIKIJFK());

					private UnknownFieldSet KJKHBLOGOJI;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<KDKMKIKIJFK> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(13);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KDKMKIKIJFK(KDKMKIKIJFK FAGMGGJEEDO)
						: this()
					{
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as KDKMKIKIJFK);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(KDKMKIKIJFK FAGMGGJEEDO)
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
					public KDKMKIKIJFK Clone()
					{
						return new KDKMKIKIJFK(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(KDKMKIKIJFK FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KDKMKIKIJFK()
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
							KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						}
					}
				}

				public sealed class BFGMPOCLOOM : IMessage<BFGMPOCLOOM>, IMessage, IEquatable<BFGMPOCLOOM>, IDeepCloneable<BFGMPOCLOOM>, IBufferMessage
				{
					private static readonly MessageParser<BFGMPOCLOOM> MMNJJHHIGGP = new MessageParser<BFGMPOCLOOM>(() => new BFGMPOCLOOM());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int HLIIALOLGHF = 1;

					private static readonly MapField<int, int>.Codec OPDNNMHOLAH = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 10u);

					private readonly MapField<int, int> CABJNAKKGCD = new MapField<int, int>();

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<BFGMPOCLOOM> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(14);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public MapField<int, int> CBDDJEKDDMO => CABJNAKKGCD;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						num += CABJNAKKGCD.CalculateSize(OPDNNMHOLAH);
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
						return Equals(FAGMGGJEEDO as BFGMPOCLOOM);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BFGMPOCLOOM(BFGMPOCLOOM FAGMGGJEEDO)
						: this()
					{
						CABJNAKKGCD = FAGMGGJEEDO.CABJNAKKGCD.Clone();
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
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
							if (num != 10)
							{
								KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
							}
							else
							{
								CABJNAKKGCD.AddEntriesFrom(ref NJLELAOLJLP, OPDNNMHOLAH);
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
					public bool Equals(BFGMPOCLOOM FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!CBDDJEKDDMO.Equals(FAGMGGJEEDO.CBDDJEKDDMO))
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public BFGMPOCLOOM()
					{
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(BFGMPOCLOOM FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							CABJNAKKGCD.Add(FAGMGGJEEDO.CABJNAKKGCD);
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						num ^= CBDDJEKDDMO.GetHashCode();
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
						CABJNAKKGCD.WriteTo(ref PIDKCNDGKEF, OPDNNMHOLAH);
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
					public BFGMPOCLOOM Clone()
					{
						return new BFGMPOCLOOM(this);
					}
				}

				public sealed class GCNKLFAOIPO : IMessage<GCNKLFAOIPO>, IMessage, IEquatable<GCNKLFAOIPO>, IDeepCloneable<GCNKLFAOIPO>, IBufferMessage
				{
					private static readonly MessageParser<GCNKLFAOIPO> MMNJJHHIGGP = new MessageParser<GCNKLFAOIPO>(() => new GCNKLFAOIPO());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int BJDGGEFLBFF = 1;

					private uint AMNPIGBKFCJ;

					public const int OCLKPAKMIAF = 2;

					private uint GKKEAOBAPMF;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<GCNKLFAOIPO> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(15);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint BHHDFGNPJGE
					{
						get
						{
							return AMNPIGBKFCJ;
						}
						set
						{
							AMNPIGBKFCJ = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint GNPGPJNIHPO
					{
						get
						{
							return GKKEAOBAPMF;
						}
						set
						{
							GKKEAOBAPMF = value;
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
								BHHDFGNPJGE = NJLELAOLJLP.ReadUInt32();
								break;
							case 16u:
								GNPGPJNIHPO = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as GCNKLFAOIPO);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(GCNKLFAOIPO FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.BHHDFGNPJGE != 0)
							{
								BHHDFGNPJGE = FAGMGGJEEDO.BHHDFGNPJGE;
							}
							if (FAGMGGJEEDO.GNPGPJNIHPO != 0)
							{
								GNPGPJNIHPO = FAGMGGJEEDO.GNPGPJNIHPO;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						if (BHHDFGNPJGE != 0)
						{
							num ^= BHHDFGNPJGE.GetHashCode();
						}
						if (GNPGPJNIHPO != 0)
						{
							num ^= GNPGPJNIHPO.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public GCNKLFAOIPO()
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
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (BHHDFGNPJGE != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(BHHDFGNPJGE);
						}
						if (GNPGPJNIHPO != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(GNPGPJNIHPO);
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public GCNKLFAOIPO Clone()
					{
						return new GCNKLFAOIPO(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public GCNKLFAOIPO(GCNKLFAOIPO FAGMGGJEEDO)
						: this()
					{
						AMNPIGBKFCJ = FAGMGGJEEDO.AMNPIGBKFCJ;
						GKKEAOBAPMF = FAGMGGJEEDO.GKKEAOBAPMF;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						if (BHHDFGNPJGE != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(BHHDFGNPJGE);
						}
						if (GNPGPJNIHPO != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(GNPGPJNIHPO);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(GCNKLFAOIPO FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (BHHDFGNPJGE != FAGMGGJEEDO.BHHDFGNPJGE)
						{
							return false;
						}
						if (GNPGPJNIHPO != FAGMGGJEEDO.GNPGPJNIHPO)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}
				}

				public sealed class PMHGNOCPGDE : IMessage<PMHGNOCPGDE>, IMessage, IEquatable<PMHGNOCPGDE>, IDeepCloneable<PMHGNOCPGDE>, IBufferMessage
				{
					private static readonly MessageParser<PMHGNOCPGDE> MMNJJHHIGGP = new MessageParser<PMHGNOCPGDE>(() => new PMHGNOCPGDE());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int PPFFKHEMNHK = 1;

					private IKLHJJEHJDE LLCBPIHHKBD;

					public const int EFMIIMBDKLM = 2;

					private IKIMEJJMKFK FACFNNJHDAG;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<PMHGNOCPGDE> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(16);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public IKLHJJEHJDE DBDIEAPNOIE
					{
						get
						{
							return LLCBPIHHKBD;
						}
						set
						{
							LLCBPIHHKBD = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public IKIMEJJMKFK IKKFIHEJIJM
					{
						get
						{
							return FACFNNJHDAG;
						}
						set
						{
							FACFNNJHDAG = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (LLCBPIHHKBD != null)
						{
							PIDKCNDGKEF.WriteRawTag(10);
							PIDKCNDGKEF.WriteMessage(DBDIEAPNOIE);
						}
						if (IKKFIHEJIJM != IKIMEJJMKFK.None)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteEnum((int)IKKFIHEJIJM);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(PMHGNOCPGDE FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!object.Equals(DBDIEAPNOIE, FAGMGGJEEDO.DBDIEAPNOIE))
						{
							return false;
						}
						if (IKKFIHEJIJM != FAGMGGJEEDO.IKKFIHEJIJM)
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
								if (LLCBPIHHKBD == null)
								{
									DBDIEAPNOIE = new IKLHJJEHJDE();
								}
								NJLELAOLJLP.ReadMessage(DBDIEAPNOIE);
								break;
							case 16u:
								IKKFIHEJIJM = (IKIMEJJMKFK)NJLELAOLJLP.ReadEnum();
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						if (LLCBPIHHKBD != null)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(DBDIEAPNOIE);
						}
						if (IKKFIHEJIJM != IKIMEJJMKFK.None)
						{
							num += 1 + CodedOutputStream.ComputeEnumSize((int)IKKFIHEJIJM);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(PMHGNOCPGDE FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return;
						}
						if (FAGMGGJEEDO.LLCBPIHHKBD != null)
						{
							if (LLCBPIHHKBD == null)
							{
								DBDIEAPNOIE = new IKLHJJEHJDE();
							}
							DBDIEAPNOIE.MergeFrom(FAGMGGJEEDO.DBDIEAPNOIE);
						}
						if (FAGMGGJEEDO.IKKFIHEJIJM != IKIMEJJMKFK.None)
						{
							IKKFIHEJIJM = FAGMGGJEEDO.IKKFIHEJIJM;
						}
						KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public PMHGNOCPGDE()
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
					public override int GetHashCode()
					{
						int num = 1;
						if (LLCBPIHHKBD != null)
						{
							num ^= DBDIEAPNOIE.GetHashCode();
						}
						if (IKKFIHEJIJM != IKIMEJJMKFK.None)
						{
							num ^= IKKFIHEJIJM.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public PMHGNOCPGDE(PMHGNOCPGDE FAGMGGJEEDO)
						: this()
					{
						LLCBPIHHKBD = ((FAGMGGJEEDO.LLCBPIHHKBD != null) ? FAGMGGJEEDO.LLCBPIHHKBD.Clone() : null);
						FACFNNJHDAG = FAGMGGJEEDO.FACFNNJHDAG;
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
					public PMHGNOCPGDE Clone()
					{
						return new PMHGNOCPGDE(this);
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
						return Equals(FAGMGGJEEDO as PMHGNOCPGDE);
					}
				}

				public sealed class KKAHIPMLFKA : IMessage<KKAHIPMLFKA>, IMessage, IEquatable<KKAHIPMLFKA>, IDeepCloneable<KKAHIPMLFKA>, IBufferMessage
				{
					private static readonly MessageParser<KKAHIPMLFKA> MMNJJHHIGGP = new MessageParser<KKAHIPMLFKA>(() => new KKAHIPMLFKA());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int BJDGGEFLBFF = 1;

					private uint AMNPIGBKFCJ;

					public const int KMBMFAAKIOC = 2;

					private uint FFHCAGKNOJE;

					public const int DJBJALJEPNJ = 3;

					private uint FLMJLKCEMHH;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<KKAHIPMLFKA> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(17);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint BHHDFGNPJGE
					{
						get
						{
							return AMNPIGBKFCJ;
						}
						set
						{
							AMNPIGBKFCJ = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint JFCAGCJJEED
					{
						get
						{
							return FFHCAGKNOJE;
						}
						set
						{
							FFHCAGKNOJE = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint POONMCGHBBA
					{
						get
						{
							return FLMJLKCEMHH;
						}
						set
						{
							FLMJLKCEMHH = value;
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
								BHHDFGNPJGE = NJLELAOLJLP.ReadUInt32();
								break;
							case 16u:
								JFCAGCJJEED = NJLELAOLJLP.ReadUInt32();
								break;
							case 24u:
								POONMCGHBBA = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (BHHDFGNPJGE != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(BHHDFGNPJGE);
						}
						if (JFCAGCJJEED != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(JFCAGCJJEED);
						}
						if (POONMCGHBBA != 0)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteUInt32(POONMCGHBBA);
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
						if (BHHDFGNPJGE != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(BHHDFGNPJGE);
						}
						if (JFCAGCJJEED != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(JFCAGCJJEED);
						}
						if (POONMCGHBBA != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(POONMCGHBBA);
						}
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
						if (BHHDFGNPJGE != 0)
						{
							num ^= BHHDFGNPJGE.GetHashCode();
						}
						if (JFCAGCJJEED != 0)
						{
							num ^= JFCAGCJJEED.GetHashCode();
						}
						if (POONMCGHBBA != 0)
						{
							num ^= POONMCGHBBA.GetHashCode();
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
					public KKAHIPMLFKA(KKAHIPMLFKA FAGMGGJEEDO)
						: this()
					{
						AMNPIGBKFCJ = FAGMGGJEEDO.AMNPIGBKFCJ;
						FFHCAGKNOJE = FAGMGGJEEDO.FFHCAGKNOJE;
						FLMJLKCEMHH = FAGMGGJEEDO.FLMJLKCEMHH;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as KKAHIPMLFKA);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KKAHIPMLFKA()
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
					public KKAHIPMLFKA Clone()
					{
						return new KKAHIPMLFKA(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(KKAHIPMLFKA FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (BHHDFGNPJGE != FAGMGGJEEDO.BHHDFGNPJGE)
						{
							return false;
						}
						if (JFCAGCJJEED != FAGMGGJEEDO.JFCAGCJJEED)
						{
							return false;
						}
						if (POONMCGHBBA != FAGMGGJEEDO.POONMCGHBBA)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(KKAHIPMLFKA FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.BHHDFGNPJGE != 0)
							{
								BHHDFGNPJGE = FAGMGGJEEDO.BHHDFGNPJGE;
							}
							if (FAGMGGJEEDO.JFCAGCJJEED != 0)
							{
								JFCAGCJJEED = FAGMGGJEEDO.JFCAGCJJEED;
							}
							if (FAGMGGJEEDO.POONMCGHBBA != 0)
							{
								POONMCGHBBA = FAGMGGJEEDO.POONMCGHBBA;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}
				}

				public sealed class KNFGNBIFANG : IMessage<KNFGNBIFANG>, IMessage, IEquatable<KNFGNBIFANG>, IDeepCloneable<KNFGNBIFANG>, IBufferMessage
				{
					private static readonly MessageParser<KNFGNBIFANG> MMNJJHHIGGP = new MessageParser<KNFGNBIFANG>(() => new KNFGNBIFANG());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int DCDJLKHJAGD = 1;

					private uint OFCGCOIMKEG;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<KNFGNBIFANG> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(18);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint HCCEKGHIDPL
					{
						get
						{
							return OFCGCOIMKEG;
						}
						set
						{
							OFCGCOIMKEG = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(KNFGNBIFANG FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (HCCEKGHIDPL != FAGMGGJEEDO.HCCEKGHIDPL)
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
							if (num != 8)
							{
								KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
							}
							else
							{
								HCCEKGHIDPL = NJLELAOLJLP.ReadUInt32();
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						if (HCCEKGHIDPL != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(HCCEKGHIDPL);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KNFGNBIFANG(KNFGNBIFANG FAGMGGJEEDO)
						: this()
					{
						OFCGCOIMKEG = FAGMGGJEEDO.OFCGCOIMKEG;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						if (HCCEKGHIDPL != 0)
						{
							num ^= HCCEKGHIDPL.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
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
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (HCCEKGHIDPL != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(HCCEKGHIDPL);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(KNFGNBIFANG FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.HCCEKGHIDPL != 0)
							{
								HCCEKGHIDPL = FAGMGGJEEDO.HCCEKGHIDPL;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KNFGNBIFANG()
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
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as KNFGNBIFANG);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public KNFGNBIFANG Clone()
					{
						return new KNFGNBIFANG(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}
				}

				public sealed class PJJKPHKOJIC : IMessage<PJJKPHKOJIC>, IMessage, IEquatable<PJJKPHKOJIC>, IDeepCloneable<PJJKPHKOJIC>, IBufferMessage
				{
					private static readonly MessageParser<PJJKPHKOJIC> MMNJJHHIGGP = new MessageParser<PJJKPHKOJIC>(() => new PJJKPHKOJIC());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int OMMJIOLNMKM = 1;

					private int JMBJMCKPJHP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<PJJKPHKOJIC> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(19);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CFOOAMCFCLI
					{
						get
						{
							return JMBJMCKPJHP;
						}
						set
						{
							JMBJMCKPJHP = value;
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
								CFOOAMCFCLI = NJLELAOLJLP.ReadInt32();
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(PJJKPHKOJIC FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.CFOOAMCFCLI != 0)
							{
								CFOOAMCFCLI = FAGMGGJEEDO.CFOOAMCFCLI;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						if (CFOOAMCFCLI != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(CFOOAMCFCLI);
						}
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
						if (CFOOAMCFCLI != 0)
						{
							num ^= CFOOAMCFCLI.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public PJJKPHKOJIC(PJJKPHKOJIC FAGMGGJEEDO)
						: this()
					{
						JMBJMCKPJHP = FAGMGGJEEDO.JMBJMCKPJHP;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public PJJKPHKOJIC Clone()
					{
						return new PJJKPHKOJIC(this);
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
						if (CFOOAMCFCLI != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteInt32(CFOOAMCFCLI);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public PJJKPHKOJIC()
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
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as PJJKPHKOJIC);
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(PJJKPHKOJIC FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (CFOOAMCFCLI != FAGMGGJEEDO.CFOOAMCFCLI)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}
				}

				public sealed class KLCCDLFLHPJ : IMessage<KLCCDLFLHPJ>, IMessage, IEquatable<KLCCDLFLHPJ>, IDeepCloneable<KLCCDLFLHPJ>, IBufferMessage
				{
					private static readonly MessageParser<KLCCDLFLHPJ> MMNJJHHIGGP = new MessageParser<KLCCDLFLHPJ>(() => new KLCCDLFLHPJ());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int DKMFGIJAKHC = 1;

					private uint FHOEANJCLLG;

					public const int EMNPOPPKLDO = 2;

					private int NLJJJNNBHKP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<KLCCDLFLHPJ> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(20);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint LODIOEFIEEP
					{
						get
						{
							return FHOEANJCLLG;
						}
						set
						{
							FHOEANJCLLG = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int IIMJMCCLMKN
					{
						get
						{
							return NLJJJNNBHKP;
						}
						set
						{
							NLJJJNNBHKP = value;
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
								LODIOEFIEEP = NJLELAOLJLP.ReadUInt32();
								break;
							case 16u:
								IIMJMCCLMKN = NJLELAOLJLP.ReadInt32();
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
					public KLCCDLFLHPJ()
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
					public int CalculateSize()
					{
						int num = 0;
						if (LODIOEFIEEP != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(LODIOEFIEEP);
						}
						if (IIMJMCCLMKN != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(IIMJMCCLMKN);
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
						if (LODIOEFIEEP != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(LODIOEFIEEP);
						}
						if (IIMJMCCLMKN != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteInt32(IIMJMCCLMKN);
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
					public void MergeFrom(KLCCDLFLHPJ FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.LODIOEFIEEP != 0)
							{
								LODIOEFIEEP = FAGMGGJEEDO.LODIOEFIEEP;
							}
							if (FAGMGGJEEDO.IIMJMCCLMKN != 0)
							{
								IIMJMCCLMKN = FAGMGGJEEDO.IIMJMCCLMKN;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as KLCCDLFLHPJ);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KLCCDLFLHPJ(KLCCDLFLHPJ FAGMGGJEEDO)
						: this()
					{
						FHOEANJCLLG = FAGMGGJEEDO.FHOEANJCLLG;
						NLJJJNNBHKP = FAGMGGJEEDO.NLJJJNNBHKP;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(KLCCDLFLHPJ FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (LODIOEFIEEP != FAGMGGJEEDO.LODIOEFIEEP)
						{
							return false;
						}
						if (IIMJMCCLMKN != FAGMGGJEEDO.IIMJMCCLMKN)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KLCCDLFLHPJ Clone()
					{
						return new KLCCDLFLHPJ(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						if (LODIOEFIEEP != 0)
						{
							num ^= LODIOEFIEEP.GetHashCode();
						}
						if (IIMJMCCLMKN != 0)
						{
							num ^= IIMJMCCLMKN.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}
				}

				public sealed class BGPFHNOJGKH : IMessage<BGPFHNOJGKH>, IMessage, IEquatable<BGPFHNOJGKH>, IDeepCloneable<BGPFHNOJGKH>, IBufferMessage
				{
					private static readonly MessageParser<BGPFHNOJGKH> MMNJJHHIGGP = new MessageParser<BGPFHNOJGKH>(() => new BGPFHNOJGKH());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int FBHJFMPKFJI = 1;

					private PMBOGKDFDJP LECGHCBBJJC;

					public const int FPGKLGMLECF = 2;

					private int AEGABJEHDAA;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<BGPFHNOJGKH> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(21);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public PMBOGKDFDJP JJEIJPAPPME
					{
						get
						{
							return LECGHCBBJJC;
						}
						set
						{
							LECGHCBBJJC = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int LPPOMJINJMB
					{
						get
						{
							return AEGABJEHDAA;
						}
						set
						{
							AEGABJEHDAA = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(BGPFHNOJGKH FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (JJEIJPAPPME != FAGMGGJEEDO.JJEIJPAPPME)
						{
							return false;
						}
						if (LPPOMJINJMB != FAGMGGJEEDO.LPPOMJINJMB)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as BGPFHNOJGKH);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public BGPFHNOJGKH Clone()
					{
						return new BGPFHNOJGKH(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BGPFHNOJGKH()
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
					public void MergeFrom(BGPFHNOJGKH FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.JJEIJPAPPME != PMBOGKDFDJP.None)
							{
								JJEIJPAPPME = FAGMGGJEEDO.JJEIJPAPPME;
							}
							if (FAGMGGJEEDO.LPPOMJINJMB != 0)
							{
								LPPOMJINJMB = FAGMGGJEEDO.LPPOMJINJMB;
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
						if (JJEIJPAPPME != PMBOGKDFDJP.None)
						{
							num ^= JJEIJPAPPME.GetHashCode();
						}
						if (LPPOMJINJMB != 0)
						{
							num ^= LPPOMJINJMB.GetHashCode();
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
						if (JJEIJPAPPME != PMBOGKDFDJP.None)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteEnum((int)JJEIJPAPPME);
						}
						if (LPPOMJINJMB != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteInt32(LPPOMJINJMB);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public BGPFHNOJGKH(BGPFHNOJGKH FAGMGGJEEDO)
						: this()
					{
						LECGHCBBJJC = FAGMGGJEEDO.LECGHCBBJJC;
						AEGABJEHDAA = FAGMGGJEEDO.AEGABJEHDAA;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						if (JJEIJPAPPME != PMBOGKDFDJP.None)
						{
							num += 1 + CodedOutputStream.ComputeEnumSize((int)JJEIJPAPPME);
						}
						if (LPPOMJINJMB != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(LPPOMJINJMB);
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
								JJEIJPAPPME = (PMBOGKDFDJP)NJLELAOLJLP.ReadEnum();
								break;
							case 16u:
								LPPOMJINJMB = NJLELAOLJLP.ReadInt32();
								break;
							}
						}
					}
				}

				public sealed class BENKFPJKPON : IMessage<BENKFPJKPON>, IMessage, IEquatable<BENKFPJKPON>, IDeepCloneable<BENKFPJKPON>, IBufferMessage
				{
					private static readonly MessageParser<BENKFPJKPON> MMNJJHHIGGP = new MessageParser<BENKFPJKPON>(() => new BENKFPJKPON());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int OLPGJCCKJID = 1;

					private uint FIJBFNEJIKC;

					public const int NHIODEIMMGG = 2;

					private int NIOPHLNJEIH;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<BENKFPJKPON> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(22);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint DPGEMINPLOE
					{
						get
						{
							return FIJBFNEJIKC;
						}
						set
						{
							FIJBFNEJIKC = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int ICMAFHAANPI
					{
						get
						{
							return NIOPHLNJEIH;
						}
						set
						{
							NIOPHLNJEIH = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						if (DPGEMINPLOE != 0)
						{
							num ^= DPGEMINPLOE.GetHashCode();
						}
						if (ICMAFHAANPI != 0)
						{
							num ^= ICMAFHAANPI.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BENKFPJKPON()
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
								DPGEMINPLOE = NJLELAOLJLP.ReadUInt32();
								break;
							case 16u:
								ICMAFHAANPI = NJLELAOLJLP.ReadInt32();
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
					public BENKFPJKPON Clone()
					{
						return new BENKFPJKPON(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(BENKFPJKPON FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.DPGEMINPLOE != 0)
							{
								DPGEMINPLOE = FAGMGGJEEDO.DPGEMINPLOE;
							}
							if (FAGMGGJEEDO.ICMAFHAANPI != 0)
							{
								ICMAFHAANPI = FAGMGGJEEDO.ICMAFHAANPI;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as BENKFPJKPON);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(BENKFPJKPON FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (DPGEMINPLOE != FAGMGGJEEDO.DPGEMINPLOE)
						{
							return false;
						}
						if (ICMAFHAANPI != FAGMGGJEEDO.ICMAFHAANPI)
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
						if (DPGEMINPLOE != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(DPGEMINPLOE);
						}
						if (ICMAFHAANPI != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(ICMAFHAANPI);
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
						if (DPGEMINPLOE != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(DPGEMINPLOE);
						}
						if (ICMAFHAANPI != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteInt32(ICMAFHAANPI);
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

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BENKFPJKPON(BENKFPJKPON FAGMGGJEEDO)
						: this()
					{
						FIJBFNEJIKC = FAGMGGJEEDO.FIJBFNEJIKC;
						NIOPHLNJEIH = FAGMGGJEEDO.NIOPHLNJEIH;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}
				}

				public sealed class CNMHIOFAKMD : IMessage<CNMHIOFAKMD>, IMessage, IEquatable<CNMHIOFAKMD>, IDeepCloneable<CNMHIOFAKMD>, IBufferMessage
				{
					private static readonly MessageParser<CNMHIOFAKMD> MMNJJHHIGGP = new MessageParser<CNMHIOFAKMD>(() => new CNMHIOFAKMD());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int DCDJLKHJAGD = 1;

					private uint OFCGCOIMKEG;

					public const int HKLJCCNEILC = 2;

					private uint MAJDIEICGOJ;

					public const int KIPICOGFHNL = 3;

					private int JOGENOPGECL;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<CNMHIOFAKMD> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(23);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint HCCEKGHIDPL
					{
						get
						{
							return OFCGCOIMKEG;
						}
						set
						{
							OFCGCOIMKEG = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint PGNNCENKBHL
					{
						get
						{
							return MAJDIEICGOJ;
						}
						set
						{
							MAJDIEICGOJ = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int BEAGHHLKCMH
					{
						get
						{
							return JOGENOPGECL;
						}
						set
						{
							JOGENOPGECL = value;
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

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(CNMHIOFAKMD FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.HCCEKGHIDPL != 0)
							{
								HCCEKGHIDPL = FAGMGGJEEDO.HCCEKGHIDPL;
							}
							if (FAGMGGJEEDO.PGNNCENKBHL != 0)
							{
								PGNNCENKBHL = FAGMGGJEEDO.PGNNCENKBHL;
							}
							if (FAGMGGJEEDO.BEAGHHLKCMH != 0)
							{
								BEAGHHLKCMH = FAGMGGJEEDO.BEAGHHLKCMH;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as CNMHIOFAKMD);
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
								HCCEKGHIDPL = NJLELAOLJLP.ReadUInt32();
								break;
							case 16u:
								PGNNCENKBHL = NJLELAOLJLP.ReadUInt32();
								break;
							case 24u:
								BEAGHHLKCMH = NJLELAOLJLP.ReadInt32();
								break;
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (HCCEKGHIDPL != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(HCCEKGHIDPL);
						}
						if (PGNNCENKBHL != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(PGNNCENKBHL);
						}
						if (BEAGHHLKCMH != 0)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteInt32(BEAGHHLKCMH);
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
					public override int GetHashCode()
					{
						int num = 1;
						if (HCCEKGHIDPL != 0)
						{
							num ^= HCCEKGHIDPL.GetHashCode();
						}
						if (PGNNCENKBHL != 0)
						{
							num ^= PGNNCENKBHL.GetHashCode();
						}
						if (BEAGHHLKCMH != 0)
						{
							num ^= BEAGHHLKCMH.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(CNMHIOFAKMD FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (HCCEKGHIDPL != FAGMGGJEEDO.HCCEKGHIDPL)
						{
							return false;
						}
						if (PGNNCENKBHL != FAGMGGJEEDO.PGNNCENKBHL)
						{
							return false;
						}
						if (BEAGHHLKCMH != FAGMGGJEEDO.BEAGHHLKCMH)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public CNMHIOFAKMD()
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
						if (HCCEKGHIDPL != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(HCCEKGHIDPL);
						}
						if (PGNNCENKBHL != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(PGNNCENKBHL);
						}
						if (BEAGHHLKCMH != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(BEAGHHLKCMH);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public CNMHIOFAKMD(CNMHIOFAKMD FAGMGGJEEDO)
						: this()
					{
						OFCGCOIMKEG = FAGMGGJEEDO.OFCGCOIMKEG;
						MAJDIEICGOJ = FAGMGGJEEDO.MAJDIEICGOJ;
						JOGENOPGECL = FAGMGGJEEDO.JOGENOPGECL;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public CNMHIOFAKMD Clone()
					{
						return new CNMHIOFAKMD(this);
					}
				}

				public sealed class KKICEIJDLJA : IMessage<KKICEIJDLJA>, IMessage, IEquatable<KKICEIJDLJA>, IDeepCloneable<KKICEIJDLJA>, IBufferMessage
				{
					private static readonly MessageParser<KKICEIJDLJA> MMNJJHHIGGP = new MessageParser<KKICEIJDLJA>(() => new KKICEIJDLJA());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int GANJKIFJGNL = 1;

					private uint HMDNPLIMFDN;

					public const int POPOKFJHCIC = 2;

					private int CMLPMBHBAGC;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<KKICEIJDLJA> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(24);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint BMIIGAFHLBN
					{
						get
						{
							return HMDNPLIMFDN;
						}
						set
						{
							HMDNPLIMFDN = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int ODPLJHDFBCG
					{
						get
						{
							return CMLPMBHBAGC;
						}
						set
						{
							CMLPMBHBAGC = value;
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
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (BMIIGAFHLBN != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(BMIIGAFHLBN);
						}
						if (ODPLJHDFBCG != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteInt32(ODPLJHDFBCG);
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
						if (BMIIGAFHLBN != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(BMIIGAFHLBN);
						}
						if (ODPLJHDFBCG != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(ODPLJHDFBCG);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public KKICEIJDLJA()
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
					public bool Equals(KKICEIJDLJA FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
						{
							return false;
						}
						if (ODPLJHDFBCG != FAGMGGJEEDO.ODPLJHDFBCG)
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
					public void MergeFrom(KKICEIJDLJA FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.BMIIGAFHLBN != 0)
							{
								BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
							}
							if (FAGMGGJEEDO.ODPLJHDFBCG != 0)
							{
								ODPLJHDFBCG = FAGMGGJEEDO.ODPLJHDFBCG;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						if (BMIIGAFHLBN != 0)
						{
							num ^= BMIIGAFHLBN.GetHashCode();
						}
						if (ODPLJHDFBCG != 0)
						{
							num ^= ODPLJHDFBCG.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KKICEIJDLJA Clone()
					{
						return new KKICEIJDLJA(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as KKICEIJDLJA);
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
								BMIIGAFHLBN = NJLELAOLJLP.ReadUInt32();
								break;
							case 16u:
								ODPLJHDFBCG = NJLELAOLJLP.ReadInt32();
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
					public KKICEIJDLJA(KKICEIJDLJA FAGMGGJEEDO)
						: this()
					{
						HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
						CMLPMBHBAGC = FAGMGGJEEDO.CMLPMBHBAGC;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}
				}

				public sealed class OPFPKOKKOJK : IMessage<OPFPKOKKOJK>, IMessage, IEquatable<OPFPKOKKOJK>, IDeepCloneable<OPFPKOKKOJK>, IBufferMessage
				{
					private static readonly MessageParser<OPFPKOKKOJK> MMNJJHHIGGP = new MessageParser<OPFPKOKKOJK>(() => new OPFPKOKKOJK());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int IGOBAIMBCDD = 2;

					private int DOFJKFMLNHB;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<OPFPKOKKOJK> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(25);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int PAMBAEMDMJE
					{
						get
						{
							return DOFJKFMLNHB;
						}
						set
						{
							DOFJKFMLNHB = value;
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
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public OPFPKOKKOJK Clone()
					{
						return new OPFPKOKKOJK(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
					{
						uint num;
						while ((num = NJLELAOLJLP.ReadTag()) != 0)
						{
							if (num != 16)
							{
								KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
							}
							else
							{
								PAMBAEMDMJE = NJLELAOLJLP.ReadInt32();
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(OPFPKOKKOJK FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.PAMBAEMDMJE != 0)
							{
								PAMBAEMDMJE = FAGMGGJEEDO.PAMBAEMDMJE;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						if (PAMBAEMDMJE != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(PAMBAEMDMJE);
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
						return Equals(FAGMGGJEEDO as OPFPKOKKOJK);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public OPFPKOKKOJK(OPFPKOKKOJK FAGMGGJEEDO)
						: this()
					{
						DOFJKFMLNHB = FAGMGGJEEDO.DOFJKFMLNHB;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (PAMBAEMDMJE != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteInt32(PAMBAEMDMJE);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(OPFPKOKKOJK FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (PAMBAEMDMJE != FAGMGGJEEDO.PAMBAEMDMJE)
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
						if (PAMBAEMDMJE != 0)
						{
							num ^= PAMBAEMDMJE.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public OPFPKOKKOJK()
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

				public sealed class AOHIMOGFIPA : IMessage<AOHIMOGFIPA>, IMessage, IEquatable<AOHIMOGFIPA>, IDeepCloneable<AOHIMOGFIPA>, IBufferMessage
				{
					private static readonly MessageParser<AOHIMOGFIPA> MMNJJHHIGGP = new MessageParser<AOHIMOGFIPA>(() => new AOHIMOGFIPA());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int HNPGJLBJCIO = 1;

					private int FDFLNENFINM;

					public const int PJONMCCCBBM = 2;

					private uint APJLOOIEFKI;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<AOHIMOGFIPA> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(26);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int FDGIKCFGPLB
					{
						get
						{
							return FDFLNENFINM;
						}
						set
						{
							FDFLNENFINM = value;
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
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (FDGIKCFGPLB != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteInt32(FDGIKCFGPLB);
						}
						if (MFBEFLKHIHE != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(MFBEFLKHIHE);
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
								FDGIKCFGPLB = NJLELAOLJLP.ReadInt32();
								break;
							case 16u:
								MFBEFLKHIHE = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public AOHIMOGFIPA()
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
						if (FDGIKCFGPLB != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(FDGIKCFGPLB);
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
					public bool Equals(AOHIMOGFIPA FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (FDGIKCFGPLB != FAGMGGJEEDO.FDGIKCFGPLB)
						{
							return false;
						}
						if (MFBEFLKHIHE != FAGMGGJEEDO.MFBEFLKHIHE)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(AOHIMOGFIPA FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.FDGIKCFGPLB != 0)
							{
								FDGIKCFGPLB = FAGMGGJEEDO.FDGIKCFGPLB;
							}
							if (FAGMGGJEEDO.MFBEFLKHIHE != 0)
							{
								MFBEFLKHIHE = FAGMGGJEEDO.MFBEFLKHIHE;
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
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as AOHIMOGFIPA);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public AOHIMOGFIPA Clone()
					{
						return new AOHIMOGFIPA(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						if (FDGIKCFGPLB != 0)
						{
							num ^= FDGIKCFGPLB.GetHashCode();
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
					public AOHIMOGFIPA(AOHIMOGFIPA FAGMGGJEEDO)
						: this()
					{
						FDFLNENFINM = FAGMGGJEEDO.FDFLNENFINM;
						APJLOOIEFKI = FAGMGGJEEDO.APJLOOIEFKI;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}
				}

				public sealed class GJLLDOKGADD : IMessage<GJLLDOKGADD>, IMessage, IEquatable<GJLLDOKGADD>, IDeepCloneable<GJLLDOKGADD>, IBufferMessage
				{
					private static readonly MessageParser<GJLLDOKGADD> MMNJJHHIGGP = new MessageParser<GJLLDOKGADD>(() => new GJLLDOKGADD());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int EFMIIMBDKLM = 1;

					private IKIMEJJMKFK FACFNNJHDAG;

					public const int HNPGJLBJCIO = 2;

					private int FDFLNENFINM;

					public const int JOGMALNLBIP = 3;

					private int HDPEKNKOFMH;

					public const int DBPEJLCNEAP = 4;

					private uint ONGCFGBAJHA;

					public const int DKMFGIJAKHC = 5;

					private uint FHOEANJCLLG;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<GJLLDOKGADD> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(27);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public IKIMEJJMKFK IKKFIHEJIJM
					{
						get
						{
							return FACFNNJHDAG;
						}
						set
						{
							FACFNNJHDAG = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int FDGIKCFGPLB
					{
						get
						{
							return FDFLNENFINM;
						}
						set
						{
							FDFLNENFINM = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CGFHJMNIIGK
					{
						get
						{
							return HDPEKNKOFMH;
						}
						set
						{
							HDPEKNKOFMH = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint IELMNOPBBCN
					{
						get
						{
							return ONGCFGBAJHA;
						}
						set
						{
							ONGCFGBAJHA = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint LODIOEFIEEP
					{
						get
						{
							return FHOEANJCLLG;
						}
						set
						{
							FHOEANJCLLG = value;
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
								IKKFIHEJIJM = (IKIMEJJMKFK)NJLELAOLJLP.ReadEnum();
								break;
							case 16u:
								FDGIKCFGPLB = NJLELAOLJLP.ReadInt32();
								break;
							case 24u:
								CGFHJMNIIGK = NJLELAOLJLP.ReadInt32();
								break;
							case 32u:
								IELMNOPBBCN = NJLELAOLJLP.ReadUInt32();
								break;
							case 40u:
								LODIOEFIEEP = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public GJLLDOKGADD Clone()
					{
						return new GJLLDOKGADD(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						if (IKKFIHEJIJM != IKIMEJJMKFK.None)
						{
							num ^= IKKFIHEJIJM.GetHashCode();
						}
						if (FDGIKCFGPLB != 0)
						{
							num ^= FDGIKCFGPLB.GetHashCode();
						}
						if (CGFHJMNIIGK != 0)
						{
							num ^= CGFHJMNIIGK.GetHashCode();
						}
						if (IELMNOPBBCN != 0)
						{
							num ^= IELMNOPBBCN.GetHashCode();
						}
						if (LODIOEFIEEP != 0)
						{
							num ^= LODIOEFIEEP.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public GJLLDOKGADD(GJLLDOKGADD FAGMGGJEEDO)
						: this()
					{
						FACFNNJHDAG = FAGMGGJEEDO.FACFNNJHDAG;
						FDFLNENFINM = FAGMGGJEEDO.FDFLNENFINM;
						HDPEKNKOFMH = FAGMGGJEEDO.HDPEKNKOFMH;
						ONGCFGBAJHA = FAGMGGJEEDO.ONGCFGBAJHA;
						FHOEANJCLLG = FAGMGGJEEDO.FHOEANJCLLG;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						if (IKKFIHEJIJM != IKIMEJJMKFK.None)
						{
							num += 1 + CodedOutputStream.ComputeEnumSize((int)IKKFIHEJIJM);
						}
						if (FDGIKCFGPLB != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(FDGIKCFGPLB);
						}
						if (CGFHJMNIIGK != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(CGFHJMNIIGK);
						}
						if (IELMNOPBBCN != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(IELMNOPBBCN);
						}
						if (LODIOEFIEEP != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(LODIOEFIEEP);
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
					public GJLLDOKGADD()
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
						return Equals(FAGMGGJEEDO as GJLLDOKGADD);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (IKKFIHEJIJM != IKIMEJJMKFK.None)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteEnum((int)IKKFIHEJIJM);
						}
						if (FDGIKCFGPLB != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteInt32(FDGIKCFGPLB);
						}
						if (CGFHJMNIIGK != 0)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteInt32(CGFHJMNIIGK);
						}
						if (IELMNOPBBCN != 0)
						{
							PIDKCNDGKEF.WriteRawTag(32);
							PIDKCNDGKEF.WriteUInt32(IELMNOPBBCN);
						}
						if (LODIOEFIEEP != 0)
						{
							PIDKCNDGKEF.WriteRawTag(40);
							PIDKCNDGKEF.WriteUInt32(LODIOEFIEEP);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(GJLLDOKGADD FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.IKKFIHEJIJM != IKIMEJJMKFK.None)
							{
								IKKFIHEJIJM = FAGMGGJEEDO.IKKFIHEJIJM;
							}
							if (FAGMGGJEEDO.FDGIKCFGPLB != 0)
							{
								FDGIKCFGPLB = FAGMGGJEEDO.FDGIKCFGPLB;
							}
							if (FAGMGGJEEDO.CGFHJMNIIGK != 0)
							{
								CGFHJMNIIGK = FAGMGGJEEDO.CGFHJMNIIGK;
							}
							if (FAGMGGJEEDO.IELMNOPBBCN != 0)
							{
								IELMNOPBBCN = FAGMGGJEEDO.IELMNOPBBCN;
							}
							if (FAGMGGJEEDO.LODIOEFIEEP != 0)
							{
								LODIOEFIEEP = FAGMGGJEEDO.LODIOEFIEEP;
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(GJLLDOKGADD FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (IKKFIHEJIJM != FAGMGGJEEDO.IKKFIHEJIJM)
						{
							return false;
						}
						if (FDGIKCFGPLB != FAGMGGJEEDO.FDGIKCFGPLB)
						{
							return false;
						}
						if (CGFHJMNIIGK != FAGMGGJEEDO.CGFHJMNIIGK)
						{
							return false;
						}
						if (IELMNOPBBCN != FAGMGGJEEDO.IELMNOPBBCN)
						{
							return false;
						}
						if (LODIOEFIEEP != FAGMGGJEEDO.LODIOEFIEEP)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}
				}

				public sealed class BIFBPFDKPMH : IMessage<BIFBPFDKPMH>, IMessage, IEquatable<BIFBPFDKPMH>, IDeepCloneable<BIFBPFDKPMH>, IBufferMessage
				{
					private static readonly MessageParser<BIFBPFDKPMH> MMNJJHHIGGP = new MessageParser<BIFBPFDKPMH>(() => new BIFBPFDKPMH());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int ANHEJGGPGEF = 1;

					private uint NJLOIHHEDON;

					public const int OAGMJJIGLHF = 2;

					private uint EMPOALIKOMG;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<BIFBPFDKPMH> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => HNAFMFPLIFC.AJBGJDMNCDO.NestedTypes.get_Item(28);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint KPKKJEPOBKD
					{
						get
						{
							return NJLOIHHEDON;
						}
						set
						{
							NJLOIHHEDON = value;
						}
					}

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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as BIFBPFDKPMH);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(BIFBPFDKPMH FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.KPKKJEPOBKD != 0)
							{
								KPKKJEPOBKD = FAGMGGJEEDO.KPKKJEPOBKD;
							}
							if (FAGMGGJEEDO.MCECGOJNAPA != 0)
							{
								MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(BIFBPFDKPMH FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (KPKKJEPOBKD != FAGMGGJEEDO.KPKKJEPOBKD)
						{
							return false;
						}
						if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public BIFBPFDKPMH Clone()
					{
						return new BIFBPFDKPMH(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						if (KPKKJEPOBKD != 0)
						{
							num ^= KPKKJEPOBKD.GetHashCode();
						}
						if (MCECGOJNAPA != 0)
						{
							num ^= MCECGOJNAPA.GetHashCode();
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
								KPKKJEPOBKD = NJLELAOLJLP.ReadUInt32();
								break;
							case 16u:
								MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (KPKKJEPOBKD != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(KPKKJEPOBKD);
						}
						if (MCECGOJNAPA != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BIFBPFDKPMH()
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
					public BIFBPFDKPMH(BIFBPFDKPMH FAGMGGJEEDO)
						: this()
					{
						NJLOIHHEDON = FAGMGGJEEDO.NJLOIHHEDON;
						EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						if (KPKKJEPOBKD != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(KPKKJEPOBKD);
						}
						if (MCECGOJNAPA != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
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
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}
				}
			}

			private static readonly MessageParser<HNAFMFPLIFC> MMNJJHHIGGP = new MessageParser<HNAFMFPLIFC>(() => new HNAFMFPLIFC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EKACFOGIHII = 1;

			public const int OJECHPMHACE = 2;

			public const int FKEALLLPKMK = 4;

			public const int PONOKGEPKOG = 7;

			public const int CGNMLAIKJAJ = 9;

			public const int PBHEIAHKNJD = 11;

			public const int BHPKEFCGCLK = 12;

			public const int IBMCLOKOGNM = 13;

			public const int KMOMBGHCJCN = 15;

			public const int AGILFKKEPGG = 16;

			public const int DJBJALJEPNJ = 17;

			public const int OKJONKNELJE = 18;

			public const int OMMJIOLNMKM = 19;

			public const int EMNPOPPKLDO = 20;

			public const int GCOMLKLPEFM = 21;

			public const int PJLKFIKCLHD = 22;

			public const int NEEFNIPBPFH = 23;

			public const int POPOKFJHCIC = 24;

			public const int KFDAOEMNHFN = 25;

			public const int MGNFJEKCNNO = 26;

			public const int OLPJICFEMBO = 27;

			public const int AJKJNOABJGG = 28;

			public const int ILLMCJMCFOE = 31;

			public const int FCAFEJJDAHP = 32;

			public const int CPMBLGLCPGI = 33;

			public const int NMHOOJNMKHM = 34;

			public const int OMGEDIBMLLF = 35;

			private object NPGHHNKHHAA;

			private OKGJFEPLFNP LBDKLDODMKB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<HNAFMFPLIFC> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(25);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NEGJIGMKIEN.BEPFMHLBBOM PHNLJJOKODG
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.EventResult)
					{
						return null;
					}
					return (NEGJIGMKIEN.BEPFMHLBBOM)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.EventResult : OKGJFEPLFNP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEGJIGMKIEN.JCMCDAOBHEB NDMLNFIJCLI
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.BuffTrigger)
					{
						return null;
					}
					return (NEGJIGMKIEN.JCMCDAOBHEB)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.BuffTrigger : OKGJFEPLFNP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEGJIGMKIEN.KEMIPLBBEKO FLJMCLFIJNB
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.Shop)
					{
						return null;
					}
					return (NEGJIGMKIEN.KEMIPLBBEKO)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.Shop : OKGJFEPLFNP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEGJIGMKIEN.IMGCDIKKHMH KKKCENBMFKI
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.Round)
					{
						return null;
					}
					return (NEGJIGMKIEN.IMGCDIKKHMH)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.Round : OKGJFEPLFNP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEGJIGMKIEN.OLBEMLBAADN MOLNBGJGIPN
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.Roll)
					{
						return null;
					}
					return (NEGJIGMKIEN.OLBEMLBAADN)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.Roll : OKGJFEPLFNP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEGJIGMKIEN.GNECHPIFPNI LPKNPCOLKDJ
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.Path)
					{
						return null;
					}
					return (NEGJIGMKIEN.GNECHPIFPNI)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.Path : OKGJFEPLFNP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEGJIGMKIEN.LNHNDBCPMMC FEEJPOONKEC
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.Move)
					{
						return null;
					}
					return (NEGJIGMKIEN.LNHNDBCPMMC)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.Move : OKGJFEPLFNP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEGJIGMKIEN.BFGMPOCLOOM LKENHKLMKFG
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.Dice)
					{
						return null;
					}
					return (NEGJIGMKIEN.BFGMPOCLOOM)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.Dice : OKGJFEPLFNP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEGJIGMKIEN.PMHGNOCPGDE ALKONFGBACL
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.BuildingBuild)
					{
						return null;
					}
					return (NEGJIGMKIEN.PMHGNOCPGDE)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.BuildingBuild : OKGJFEPLFNP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEGJIGMKIEN.GCNKLFAOIPO LCDPGLOIAGK
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.Build)
					{
						return null;
					}
					return (NEGJIGMKIEN.GCNKLFAOIPO)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.Build : OKGJFEPLFNP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEGJIGMKIEN.KKAHIPMLFKA POONMCGHBBA
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.Penalty)
					{
						return null;
					}
					return (NEGJIGMKIEN.KKAHIPMLFKA)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.Penalty : OKGJFEPLFNP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NEGJIGMKIEN.KNFGNBIFANG HEOOJPLCFJB
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.Out)
					{
						return null;
					}
					return (NEGJIGMKIEN.KNFGNBIFANG)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.Out : OKGJFEPLFNP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEGJIGMKIEN.PJJKPHKOJIC CFOOAMCFCLI
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.GridScore)
					{
						return null;
					}
					return (NEGJIGMKIEN.PJJKPHKOJIC)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.GridScore : OKGJFEPLFNP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEGJIGMKIEN.KLCCDLFLHPJ IIMJMCCLMKN
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.BuildingScore)
					{
						return null;
					}
					return (NEGJIGMKIEN.KLCCDLFLHPJ)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.BuildingScore : OKGJFEPLFNP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEGJIGMKIEN.BGPFHNOJGKH BPGJFFLHHDP
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.EventScore)
					{
						return null;
					}
					return (NEGJIGMKIEN.BGPFHNOJGKH)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.EventScore : OKGJFEPLFNP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEGJIGMKIEN.BENKFPJKPON ELCCPJFKNJO
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.LuckyScore)
					{
						return null;
					}
					return (NEGJIGMKIEN.BENKFPJKPON)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.LuckyScore : OKGJFEPLFNP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NEGJIGMKIEN.CNMHIOFAKMD BBMENBBONEO
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.LootScore)
					{
						return null;
					}
					return (NEGJIGMKIEN.CNMHIOFAKMD)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.LootScore : OKGJFEPLFNP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEGJIGMKIEN.KKICEIJDLJA ODPLJHDFBCG
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.ExtraScore)
					{
						return null;
					}
					return (NEGJIGMKIEN.KKICEIJDLJA)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.ExtraScore : OKGJFEPLFNP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEGJIGMKIEN.OPFPKOKKOJK ELJHPFFCPHC
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.RoundTax)
					{
						return null;
					}
					return (NEGJIGMKIEN.OPFPKOKKOJK)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.RoundTax : OKGJFEPLFNP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEGJIGMKIEN.AOHIMOGFIPA NFCJAIFIBCO
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.PayGood)
					{
						return null;
					}
					return (NEGJIGMKIEN.AOHIMOGFIPA)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.PayGood : OKGJFEPLFNP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NEGJIGMKIEN.GJLLDOKGADD BACHCHMANHB
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.PayBuild)
					{
						return null;
					}
					return (NEGJIGMKIEN.GJLLDOKGADD)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.PayBuild : OKGJFEPLFNP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NEGJIGMKIEN.BMNKJFPECGK FGPPMAOCOHB
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.PawnAction)
					{
						return null;
					}
					return (NEGJIGMKIEN.BMNKJFPECGK)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.PawnAction : OKGJFEPLFNP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEGJIGMKIEN.BIFBPFDKPMH OHDOFNNDCFA
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.AutoCard)
					{
						return null;
					}
					return (NEGJIGMKIEN.BIFBPFDKPMH)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.AutoCard : OKGJFEPLFNP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NEGJIGMKIEN.KDKMKIKIJFK GFGPEIPBHCE
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.PlayerActionEnd)
					{
						return null;
					}
					return (NEGJIGMKIEN.KDKMKIKIJFK)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.PlayerActionEnd : OKGJFEPLFNP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NEGJIGMKIEN.KHGCNHOFBHM HIDCGGNOIOM
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.TransMove)
					{
						return null;
					}
					return (NEGJIGMKIEN.KHGCNHOFBHM)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.TransMove : OKGJFEPLFNP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NEGJIGMKIEN.BHLGCOLJBMP LOPFHKAOPHB
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.HideMove)
					{
						return null;
					}
					return (NEGJIGMKIEN.BHLGCOLJBMP)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.HideMove : OKGJFEPLFNP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NEGJIGMKIEN.ODCMNCKNOGI AFOCAIPELKL
			{
				get
				{
					if (LBDKLDODMKB != OKGJFEPLFNP.PassStart)
					{
						return null;
					}
					return (NEGJIGMKIEN.ODCMNCKNOGI)NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
					LBDKLDODMKB = ((value != null) ? OKGJFEPLFNP.PassStart : OKGJFEPLFNP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OKGJFEPLFNP GKIFNKEDLOB => LBDKLDODMKB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void KEIDKHGDNMP()
			{
				LBDKLDODMKB = OKGJFEPLFNP.None;
				NPGHHNKHHAA = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HNAFMFPLIFC);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (LBDKLDODMKB == OKGJFEPLFNP.EventResult)
				{
					num ^= PHNLJJOKODG.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.BuffTrigger)
				{
					num ^= NDMLNFIJCLI.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Shop)
				{
					num ^= FLJMCLFIJNB.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Round)
				{
					num ^= KKKCENBMFKI.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Roll)
				{
					num ^= MOLNBGJGIPN.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Path)
				{
					num ^= LPKNPCOLKDJ.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Move)
				{
					num ^= FEEJPOONKEC.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Dice)
				{
					num ^= LKENHKLMKFG.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.BuildingBuild)
				{
					num ^= ALKONFGBACL.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Build)
				{
					num ^= LCDPGLOIAGK.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Penalty)
				{
					num ^= POONMCGHBBA.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Out)
				{
					num ^= HEOOJPLCFJB.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.GridScore)
				{
					num ^= CFOOAMCFCLI.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.BuildingScore)
				{
					num ^= IIMJMCCLMKN.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.EventScore)
				{
					num ^= BPGJFFLHHDP.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.LuckyScore)
				{
					num ^= ELCCPJFKNJO.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.LootScore)
				{
					num ^= BBMENBBONEO.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.ExtraScore)
				{
					num ^= ODPLJHDFBCG.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.RoundTax)
				{
					num ^= ELJHPFFCPHC.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.PayGood)
				{
					num ^= NFCJAIFIBCO.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.PayBuild)
				{
					num ^= BACHCHMANHB.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.PawnAction)
				{
					num ^= FGPPMAOCOHB.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.AutoCard)
				{
					num ^= OHDOFNNDCFA.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.PlayerActionEnd)
				{
					num ^= GFGPEIPBHCE.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.TransMove)
				{
					num ^= HIDCGGNOIOM.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.HideMove)
				{
					num ^= LOPFHKAOPHB.GetHashCode();
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.PassStart)
				{
					num ^= AFOCAIPELKL.GetHashCode();
				}
				num ^= (int)LBDKLDODMKB;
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (LBDKLDODMKB == OKGJFEPLFNP.EventResult)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(PHNLJJOKODG);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.BuffTrigger)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(NDMLNFIJCLI);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Shop)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(FLJMCLFIJNB);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Round)
				{
					PIDKCNDGKEF.WriteRawTag(58);
					PIDKCNDGKEF.WriteMessage(KKKCENBMFKI);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Roll)
				{
					PIDKCNDGKEF.WriteRawTag(74);
					PIDKCNDGKEF.WriteMessage(MOLNBGJGIPN);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Path)
				{
					PIDKCNDGKEF.WriteRawTag(90);
					PIDKCNDGKEF.WriteMessage(LPKNPCOLKDJ);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Move)
				{
					PIDKCNDGKEF.WriteRawTag(98);
					PIDKCNDGKEF.WriteMessage(FEEJPOONKEC);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Dice)
				{
					PIDKCNDGKEF.WriteRawTag(106);
					PIDKCNDGKEF.WriteMessage(LKENHKLMKFG);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.BuildingBuild)
				{
					PIDKCNDGKEF.WriteRawTag(122);
					PIDKCNDGKEF.WriteMessage(ALKONFGBACL);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Build)
				{
					PIDKCNDGKEF.WriteRawTag(130, 1);
					PIDKCNDGKEF.WriteMessage(LCDPGLOIAGK);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Penalty)
				{
					PIDKCNDGKEF.WriteRawTag(138, 1);
					PIDKCNDGKEF.WriteMessage(POONMCGHBBA);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Out)
				{
					PIDKCNDGKEF.WriteRawTag(146, 1);
					PIDKCNDGKEF.WriteMessage(HEOOJPLCFJB);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.GridScore)
				{
					PIDKCNDGKEF.WriteRawTag(154, 1);
					PIDKCNDGKEF.WriteMessage(CFOOAMCFCLI);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.BuildingScore)
				{
					PIDKCNDGKEF.WriteRawTag(162, 1);
					PIDKCNDGKEF.WriteMessage(IIMJMCCLMKN);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.EventScore)
				{
					PIDKCNDGKEF.WriteRawTag(170, 1);
					PIDKCNDGKEF.WriteMessage(BPGJFFLHHDP);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.LuckyScore)
				{
					PIDKCNDGKEF.WriteRawTag(178, 1);
					PIDKCNDGKEF.WriteMessage(ELCCPJFKNJO);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.LootScore)
				{
					PIDKCNDGKEF.WriteRawTag(186, 1);
					PIDKCNDGKEF.WriteMessage(BBMENBBONEO);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.ExtraScore)
				{
					PIDKCNDGKEF.WriteRawTag(194, 1);
					PIDKCNDGKEF.WriteMessage(ODPLJHDFBCG);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.RoundTax)
				{
					PIDKCNDGKEF.WriteRawTag(202, 1);
					PIDKCNDGKEF.WriteMessage(ELJHPFFCPHC);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.PayGood)
				{
					PIDKCNDGKEF.WriteRawTag(210, 1);
					PIDKCNDGKEF.WriteMessage(NFCJAIFIBCO);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.PayBuild)
				{
					PIDKCNDGKEF.WriteRawTag(218, 1);
					PIDKCNDGKEF.WriteMessage(BACHCHMANHB);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.PawnAction)
				{
					PIDKCNDGKEF.WriteRawTag(226, 1);
					PIDKCNDGKEF.WriteMessage(FGPPMAOCOHB);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.AutoCard)
				{
					PIDKCNDGKEF.WriteRawTag(250, 1);
					PIDKCNDGKEF.WriteMessage(OHDOFNNDCFA);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.PlayerActionEnd)
				{
					PIDKCNDGKEF.WriteRawTag(130, 2);
					PIDKCNDGKEF.WriteMessage(GFGPEIPBHCE);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.TransMove)
				{
					PIDKCNDGKEF.WriteRawTag(138, 2);
					PIDKCNDGKEF.WriteMessage(HIDCGGNOIOM);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.HideMove)
				{
					PIDKCNDGKEF.WriteRawTag(146, 2);
					PIDKCNDGKEF.WriteMessage(LOPFHKAOPHB);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.PassStart)
				{
					PIDKCNDGKEF.WriteRawTag(154, 2);
					PIDKCNDGKEF.WriteMessage(AFOCAIPELKL);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(HNAFMFPLIFC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(PHNLJJOKODG, FAGMGGJEEDO.PHNLJJOKODG))
				{
					return false;
				}
				if (!object.Equals(NDMLNFIJCLI, FAGMGGJEEDO.NDMLNFIJCLI))
				{
					return false;
				}
				if (!object.Equals(FLJMCLFIJNB, FAGMGGJEEDO.FLJMCLFIJNB))
				{
					return false;
				}
				if (!object.Equals(KKKCENBMFKI, FAGMGGJEEDO.KKKCENBMFKI))
				{
					return false;
				}
				if (!object.Equals(MOLNBGJGIPN, FAGMGGJEEDO.MOLNBGJGIPN))
				{
					return false;
				}
				if (!object.Equals(LPKNPCOLKDJ, FAGMGGJEEDO.LPKNPCOLKDJ))
				{
					return false;
				}
				if (!object.Equals(FEEJPOONKEC, FAGMGGJEEDO.FEEJPOONKEC))
				{
					return false;
				}
				if (!object.Equals(LKENHKLMKFG, FAGMGGJEEDO.LKENHKLMKFG))
				{
					return false;
				}
				if (!object.Equals(ALKONFGBACL, FAGMGGJEEDO.ALKONFGBACL))
				{
					return false;
				}
				if (!object.Equals(LCDPGLOIAGK, FAGMGGJEEDO.LCDPGLOIAGK))
				{
					return false;
				}
				if (!object.Equals(POONMCGHBBA, FAGMGGJEEDO.POONMCGHBBA))
				{
					return false;
				}
				if (!object.Equals(HEOOJPLCFJB, FAGMGGJEEDO.HEOOJPLCFJB))
				{
					return false;
				}
				if (!object.Equals(CFOOAMCFCLI, FAGMGGJEEDO.CFOOAMCFCLI))
				{
					return false;
				}
				if (!object.Equals(IIMJMCCLMKN, FAGMGGJEEDO.IIMJMCCLMKN))
				{
					return false;
				}
				if (!object.Equals(BPGJFFLHHDP, FAGMGGJEEDO.BPGJFFLHHDP))
				{
					return false;
				}
				if (!object.Equals(ELCCPJFKNJO, FAGMGGJEEDO.ELCCPJFKNJO))
				{
					return false;
				}
				if (!object.Equals(BBMENBBONEO, FAGMGGJEEDO.BBMENBBONEO))
				{
					return false;
				}
				if (!object.Equals(ODPLJHDFBCG, FAGMGGJEEDO.ODPLJHDFBCG))
				{
					return false;
				}
				if (!object.Equals(ELJHPFFCPHC, FAGMGGJEEDO.ELJHPFFCPHC))
				{
					return false;
				}
				if (!object.Equals(NFCJAIFIBCO, FAGMGGJEEDO.NFCJAIFIBCO))
				{
					return false;
				}
				if (!object.Equals(BACHCHMANHB, FAGMGGJEEDO.BACHCHMANHB))
				{
					return false;
				}
				if (!object.Equals(FGPPMAOCOHB, FAGMGGJEEDO.FGPPMAOCOHB))
				{
					return false;
				}
				if (!object.Equals(OHDOFNNDCFA, FAGMGGJEEDO.OHDOFNNDCFA))
				{
					return false;
				}
				if (!object.Equals(GFGPEIPBHCE, FAGMGGJEEDO.GFGPEIPBHCE))
				{
					return false;
				}
				if (!object.Equals(HIDCGGNOIOM, FAGMGGJEEDO.HIDCGGNOIOM))
				{
					return false;
				}
				if (!object.Equals(LOPFHKAOPHB, FAGMGGJEEDO.LOPFHKAOPHB))
				{
					return false;
				}
				if (!object.Equals(AFOCAIPELKL, FAGMGGJEEDO.AFOCAIPELKL))
				{
					return false;
				}
				if (GKIFNKEDLOB != FAGMGGJEEDO.GKIFNKEDLOB)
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
			public HNAFMFPLIFC(HNAFMFPLIFC FAGMGGJEEDO)
				: this()
			{
				switch (FAGMGGJEEDO.GKIFNKEDLOB)
				{
				case OKGJFEPLFNP.EventResult:
					PHNLJJOKODG = FAGMGGJEEDO.PHNLJJOKODG.Clone();
					break;
				case OKGJFEPLFNP.BuffTrigger:
					NDMLNFIJCLI = FAGMGGJEEDO.NDMLNFIJCLI.Clone();
					break;
				case OKGJFEPLFNP.Shop:
					FLJMCLFIJNB = FAGMGGJEEDO.FLJMCLFIJNB.Clone();
					break;
				case OKGJFEPLFNP.Round:
					KKKCENBMFKI = FAGMGGJEEDO.KKKCENBMFKI.Clone();
					break;
				case OKGJFEPLFNP.Roll:
					MOLNBGJGIPN = FAGMGGJEEDO.MOLNBGJGIPN.Clone();
					break;
				case OKGJFEPLFNP.Path:
					LPKNPCOLKDJ = FAGMGGJEEDO.LPKNPCOLKDJ.Clone();
					break;
				case OKGJFEPLFNP.Move:
					FEEJPOONKEC = FAGMGGJEEDO.FEEJPOONKEC.Clone();
					break;
				case OKGJFEPLFNP.Dice:
					LKENHKLMKFG = FAGMGGJEEDO.LKENHKLMKFG.Clone();
					break;
				case OKGJFEPLFNP.BuildingBuild:
					ALKONFGBACL = FAGMGGJEEDO.ALKONFGBACL.Clone();
					break;
				case OKGJFEPLFNP.Build:
					LCDPGLOIAGK = FAGMGGJEEDO.LCDPGLOIAGK.Clone();
					break;
				case OKGJFEPLFNP.Penalty:
					POONMCGHBBA = FAGMGGJEEDO.POONMCGHBBA.Clone();
					break;
				case OKGJFEPLFNP.Out:
					HEOOJPLCFJB = FAGMGGJEEDO.HEOOJPLCFJB.Clone();
					break;
				case OKGJFEPLFNP.GridScore:
					CFOOAMCFCLI = FAGMGGJEEDO.CFOOAMCFCLI.Clone();
					break;
				case OKGJFEPLFNP.BuildingScore:
					IIMJMCCLMKN = FAGMGGJEEDO.IIMJMCCLMKN.Clone();
					break;
				case OKGJFEPLFNP.EventScore:
					BPGJFFLHHDP = FAGMGGJEEDO.BPGJFFLHHDP.Clone();
					break;
				case OKGJFEPLFNP.LuckyScore:
					ELCCPJFKNJO = FAGMGGJEEDO.ELCCPJFKNJO.Clone();
					break;
				case OKGJFEPLFNP.LootScore:
					BBMENBBONEO = FAGMGGJEEDO.BBMENBBONEO.Clone();
					break;
				case OKGJFEPLFNP.ExtraScore:
					ODPLJHDFBCG = FAGMGGJEEDO.ODPLJHDFBCG.Clone();
					break;
				case OKGJFEPLFNP.RoundTax:
					ELJHPFFCPHC = FAGMGGJEEDO.ELJHPFFCPHC.Clone();
					break;
				case OKGJFEPLFNP.PayGood:
					NFCJAIFIBCO = FAGMGGJEEDO.NFCJAIFIBCO.Clone();
					break;
				case OKGJFEPLFNP.PayBuild:
					BACHCHMANHB = FAGMGGJEEDO.BACHCHMANHB.Clone();
					break;
				case OKGJFEPLFNP.PawnAction:
					FGPPMAOCOHB = FAGMGGJEEDO.FGPPMAOCOHB.Clone();
					break;
				case OKGJFEPLFNP.AutoCard:
					OHDOFNNDCFA = FAGMGGJEEDO.OHDOFNNDCFA.Clone();
					break;
				case OKGJFEPLFNP.PlayerActionEnd:
					GFGPEIPBHCE = FAGMGGJEEDO.GFGPEIPBHCE.Clone();
					break;
				case OKGJFEPLFNP.TransMove:
					HIDCGGNOIOM = FAGMGGJEEDO.HIDCGGNOIOM.Clone();
					break;
				case OKGJFEPLFNP.HideMove:
					LOPFHKAOPHB = FAGMGGJEEDO.LOPFHKAOPHB.Clone();
					break;
				case OKGJFEPLFNP.PassStart:
					AFOCAIPELKL = FAGMGGJEEDO.AFOCAIPELKL.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HNAFMFPLIFC Clone()
			{
				return new HNAFMFPLIFC(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HNAFMFPLIFC()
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
			public void MergeFrom(HNAFMFPLIFC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				switch (FAGMGGJEEDO.GKIFNKEDLOB)
				{
				case OKGJFEPLFNP.EventResult:
					if (PHNLJJOKODG == null)
					{
						PHNLJJOKODG = new NEGJIGMKIEN.BEPFMHLBBOM();
					}
					PHNLJJOKODG.MergeFrom(FAGMGGJEEDO.PHNLJJOKODG);
					break;
				case OKGJFEPLFNP.BuffTrigger:
					if (NDMLNFIJCLI == null)
					{
						NDMLNFIJCLI = new NEGJIGMKIEN.JCMCDAOBHEB();
					}
					NDMLNFIJCLI.MergeFrom(FAGMGGJEEDO.NDMLNFIJCLI);
					break;
				case OKGJFEPLFNP.Shop:
					if (FLJMCLFIJNB == null)
					{
						FLJMCLFIJNB = new NEGJIGMKIEN.KEMIPLBBEKO();
					}
					FLJMCLFIJNB.MergeFrom(FAGMGGJEEDO.FLJMCLFIJNB);
					break;
				case OKGJFEPLFNP.Round:
					if (KKKCENBMFKI == null)
					{
						KKKCENBMFKI = new NEGJIGMKIEN.IMGCDIKKHMH();
					}
					KKKCENBMFKI.MergeFrom(FAGMGGJEEDO.KKKCENBMFKI);
					break;
				case OKGJFEPLFNP.Roll:
					if (MOLNBGJGIPN == null)
					{
						MOLNBGJGIPN = new NEGJIGMKIEN.OLBEMLBAADN();
					}
					MOLNBGJGIPN.MergeFrom(FAGMGGJEEDO.MOLNBGJGIPN);
					break;
				case OKGJFEPLFNP.Path:
					if (LPKNPCOLKDJ == null)
					{
						LPKNPCOLKDJ = new NEGJIGMKIEN.GNECHPIFPNI();
					}
					LPKNPCOLKDJ.MergeFrom(FAGMGGJEEDO.LPKNPCOLKDJ);
					break;
				case OKGJFEPLFNP.Move:
					if (FEEJPOONKEC == null)
					{
						FEEJPOONKEC = new NEGJIGMKIEN.LNHNDBCPMMC();
					}
					FEEJPOONKEC.MergeFrom(FAGMGGJEEDO.FEEJPOONKEC);
					break;
				case OKGJFEPLFNP.Dice:
					if (LKENHKLMKFG == null)
					{
						LKENHKLMKFG = new NEGJIGMKIEN.BFGMPOCLOOM();
					}
					LKENHKLMKFG.MergeFrom(FAGMGGJEEDO.LKENHKLMKFG);
					break;
				case OKGJFEPLFNP.BuildingBuild:
					if (ALKONFGBACL == null)
					{
						ALKONFGBACL = new NEGJIGMKIEN.PMHGNOCPGDE();
					}
					ALKONFGBACL.MergeFrom(FAGMGGJEEDO.ALKONFGBACL);
					break;
				case OKGJFEPLFNP.Build:
					if (LCDPGLOIAGK == null)
					{
						LCDPGLOIAGK = new NEGJIGMKIEN.GCNKLFAOIPO();
					}
					LCDPGLOIAGK.MergeFrom(FAGMGGJEEDO.LCDPGLOIAGK);
					break;
				case OKGJFEPLFNP.Penalty:
					if (POONMCGHBBA == null)
					{
						POONMCGHBBA = new NEGJIGMKIEN.KKAHIPMLFKA();
					}
					POONMCGHBBA.MergeFrom(FAGMGGJEEDO.POONMCGHBBA);
					break;
				case OKGJFEPLFNP.Out:
					if (HEOOJPLCFJB == null)
					{
						HEOOJPLCFJB = new NEGJIGMKIEN.KNFGNBIFANG();
					}
					HEOOJPLCFJB.MergeFrom(FAGMGGJEEDO.HEOOJPLCFJB);
					break;
				case OKGJFEPLFNP.GridScore:
					if (CFOOAMCFCLI == null)
					{
						CFOOAMCFCLI = new NEGJIGMKIEN.PJJKPHKOJIC();
					}
					CFOOAMCFCLI.MergeFrom(FAGMGGJEEDO.CFOOAMCFCLI);
					break;
				case OKGJFEPLFNP.BuildingScore:
					if (IIMJMCCLMKN == null)
					{
						IIMJMCCLMKN = new NEGJIGMKIEN.KLCCDLFLHPJ();
					}
					IIMJMCCLMKN.MergeFrom(FAGMGGJEEDO.IIMJMCCLMKN);
					break;
				case OKGJFEPLFNP.EventScore:
					if (BPGJFFLHHDP == null)
					{
						BPGJFFLHHDP = new NEGJIGMKIEN.BGPFHNOJGKH();
					}
					BPGJFFLHHDP.MergeFrom(FAGMGGJEEDO.BPGJFFLHHDP);
					break;
				case OKGJFEPLFNP.LuckyScore:
					if (ELCCPJFKNJO == null)
					{
						ELCCPJFKNJO = new NEGJIGMKIEN.BENKFPJKPON();
					}
					ELCCPJFKNJO.MergeFrom(FAGMGGJEEDO.ELCCPJFKNJO);
					break;
				case OKGJFEPLFNP.LootScore:
					if (BBMENBBONEO == null)
					{
						BBMENBBONEO = new NEGJIGMKIEN.CNMHIOFAKMD();
					}
					BBMENBBONEO.MergeFrom(FAGMGGJEEDO.BBMENBBONEO);
					break;
				case OKGJFEPLFNP.ExtraScore:
					if (ODPLJHDFBCG == null)
					{
						ODPLJHDFBCG = new NEGJIGMKIEN.KKICEIJDLJA();
					}
					ODPLJHDFBCG.MergeFrom(FAGMGGJEEDO.ODPLJHDFBCG);
					break;
				case OKGJFEPLFNP.RoundTax:
					if (ELJHPFFCPHC == null)
					{
						ELJHPFFCPHC = new NEGJIGMKIEN.OPFPKOKKOJK();
					}
					ELJHPFFCPHC.MergeFrom(FAGMGGJEEDO.ELJHPFFCPHC);
					break;
				case OKGJFEPLFNP.PayGood:
					if (NFCJAIFIBCO == null)
					{
						NFCJAIFIBCO = new NEGJIGMKIEN.AOHIMOGFIPA();
					}
					NFCJAIFIBCO.MergeFrom(FAGMGGJEEDO.NFCJAIFIBCO);
					break;
				case OKGJFEPLFNP.PayBuild:
					if (BACHCHMANHB == null)
					{
						BACHCHMANHB = new NEGJIGMKIEN.GJLLDOKGADD();
					}
					BACHCHMANHB.MergeFrom(FAGMGGJEEDO.BACHCHMANHB);
					break;
				case OKGJFEPLFNP.PawnAction:
					if (FGPPMAOCOHB == null)
					{
						FGPPMAOCOHB = new NEGJIGMKIEN.BMNKJFPECGK();
					}
					FGPPMAOCOHB.MergeFrom(FAGMGGJEEDO.FGPPMAOCOHB);
					break;
				case OKGJFEPLFNP.AutoCard:
					if (OHDOFNNDCFA == null)
					{
						OHDOFNNDCFA = new NEGJIGMKIEN.BIFBPFDKPMH();
					}
					OHDOFNNDCFA.MergeFrom(FAGMGGJEEDO.OHDOFNNDCFA);
					break;
				case OKGJFEPLFNP.PlayerActionEnd:
					if (GFGPEIPBHCE == null)
					{
						GFGPEIPBHCE = new NEGJIGMKIEN.KDKMKIKIJFK();
					}
					GFGPEIPBHCE.MergeFrom(FAGMGGJEEDO.GFGPEIPBHCE);
					break;
				case OKGJFEPLFNP.TransMove:
					if (HIDCGGNOIOM == null)
					{
						HIDCGGNOIOM = new NEGJIGMKIEN.KHGCNHOFBHM();
					}
					HIDCGGNOIOM.MergeFrom(FAGMGGJEEDO.HIDCGGNOIOM);
					break;
				case OKGJFEPLFNP.HideMove:
					if (LOPFHKAOPHB == null)
					{
						LOPFHKAOPHB = new NEGJIGMKIEN.BHLGCOLJBMP();
					}
					LOPFHKAOPHB.MergeFrom(FAGMGGJEEDO.LOPFHKAOPHB);
					break;
				case OKGJFEPLFNP.PassStart:
					if (AFOCAIPELKL == null)
					{
						AFOCAIPELKL = new NEGJIGMKIEN.ODCMNCKNOGI();
					}
					AFOCAIPELKL.MergeFrom(FAGMGGJEEDO.AFOCAIPELKL);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
						NEGJIGMKIEN.BEPFMHLBBOM bEPFMHLBBOM = new NEGJIGMKIEN.BEPFMHLBBOM();
						if (LBDKLDODMKB == OKGJFEPLFNP.EventResult)
						{
							bEPFMHLBBOM.MergeFrom(PHNLJJOKODG);
						}
						NJLELAOLJLP.ReadMessage(bEPFMHLBBOM);
						PHNLJJOKODG = bEPFMHLBBOM;
						break;
					}
					case 18u:
					{
						NEGJIGMKIEN.JCMCDAOBHEB jCMCDAOBHEB = new NEGJIGMKIEN.JCMCDAOBHEB();
						if (LBDKLDODMKB == OKGJFEPLFNP.BuffTrigger)
						{
							jCMCDAOBHEB.MergeFrom(NDMLNFIJCLI);
						}
						NJLELAOLJLP.ReadMessage(jCMCDAOBHEB);
						NDMLNFIJCLI = jCMCDAOBHEB;
						break;
					}
					case 34u:
					{
						NEGJIGMKIEN.KEMIPLBBEKO kEMIPLBBEKO = new NEGJIGMKIEN.KEMIPLBBEKO();
						if (LBDKLDODMKB == OKGJFEPLFNP.Shop)
						{
							kEMIPLBBEKO.MergeFrom(FLJMCLFIJNB);
						}
						NJLELAOLJLP.ReadMessage(kEMIPLBBEKO);
						FLJMCLFIJNB = kEMIPLBBEKO;
						break;
					}
					case 58u:
					{
						NEGJIGMKIEN.IMGCDIKKHMH iMGCDIKKHMH = new NEGJIGMKIEN.IMGCDIKKHMH();
						if (LBDKLDODMKB == OKGJFEPLFNP.Round)
						{
							iMGCDIKKHMH.MergeFrom(KKKCENBMFKI);
						}
						NJLELAOLJLP.ReadMessage(iMGCDIKKHMH);
						KKKCENBMFKI = iMGCDIKKHMH;
						break;
					}
					case 74u:
					{
						NEGJIGMKIEN.OLBEMLBAADN oLBEMLBAADN = new NEGJIGMKIEN.OLBEMLBAADN();
						if (LBDKLDODMKB == OKGJFEPLFNP.Roll)
						{
							oLBEMLBAADN.MergeFrom(MOLNBGJGIPN);
						}
						NJLELAOLJLP.ReadMessage(oLBEMLBAADN);
						MOLNBGJGIPN = oLBEMLBAADN;
						break;
					}
					case 90u:
					{
						NEGJIGMKIEN.GNECHPIFPNI gNECHPIFPNI = new NEGJIGMKIEN.GNECHPIFPNI();
						if (LBDKLDODMKB == OKGJFEPLFNP.Path)
						{
							gNECHPIFPNI.MergeFrom(LPKNPCOLKDJ);
						}
						NJLELAOLJLP.ReadMessage(gNECHPIFPNI);
						LPKNPCOLKDJ = gNECHPIFPNI;
						break;
					}
					case 98u:
					{
						NEGJIGMKIEN.LNHNDBCPMMC lNHNDBCPMMC = new NEGJIGMKIEN.LNHNDBCPMMC();
						if (LBDKLDODMKB == OKGJFEPLFNP.Move)
						{
							lNHNDBCPMMC.MergeFrom(FEEJPOONKEC);
						}
						NJLELAOLJLP.ReadMessage(lNHNDBCPMMC);
						FEEJPOONKEC = lNHNDBCPMMC;
						break;
					}
					case 106u:
					{
						NEGJIGMKIEN.BFGMPOCLOOM bFGMPOCLOOM = new NEGJIGMKIEN.BFGMPOCLOOM();
						if (LBDKLDODMKB == OKGJFEPLFNP.Dice)
						{
							bFGMPOCLOOM.MergeFrom(LKENHKLMKFG);
						}
						NJLELAOLJLP.ReadMessage(bFGMPOCLOOM);
						LKENHKLMKFG = bFGMPOCLOOM;
						break;
					}
					case 122u:
					{
						NEGJIGMKIEN.PMHGNOCPGDE pMHGNOCPGDE = new NEGJIGMKIEN.PMHGNOCPGDE();
						if (LBDKLDODMKB == OKGJFEPLFNP.BuildingBuild)
						{
							pMHGNOCPGDE.MergeFrom(ALKONFGBACL);
						}
						NJLELAOLJLP.ReadMessage(pMHGNOCPGDE);
						ALKONFGBACL = pMHGNOCPGDE;
						break;
					}
					case 130u:
					{
						NEGJIGMKIEN.GCNKLFAOIPO gCNKLFAOIPO = new NEGJIGMKIEN.GCNKLFAOIPO();
						if (LBDKLDODMKB == OKGJFEPLFNP.Build)
						{
							gCNKLFAOIPO.MergeFrom(LCDPGLOIAGK);
						}
						NJLELAOLJLP.ReadMessage(gCNKLFAOIPO);
						LCDPGLOIAGK = gCNKLFAOIPO;
						break;
					}
					case 138u:
					{
						NEGJIGMKIEN.KKAHIPMLFKA kKAHIPMLFKA = new NEGJIGMKIEN.KKAHIPMLFKA();
						if (LBDKLDODMKB == OKGJFEPLFNP.Penalty)
						{
							kKAHIPMLFKA.MergeFrom(POONMCGHBBA);
						}
						NJLELAOLJLP.ReadMessage(kKAHIPMLFKA);
						POONMCGHBBA = kKAHIPMLFKA;
						break;
					}
					case 146u:
					{
						NEGJIGMKIEN.KNFGNBIFANG kNFGNBIFANG = new NEGJIGMKIEN.KNFGNBIFANG();
						if (LBDKLDODMKB == OKGJFEPLFNP.Out)
						{
							kNFGNBIFANG.MergeFrom(HEOOJPLCFJB);
						}
						NJLELAOLJLP.ReadMessage(kNFGNBIFANG);
						HEOOJPLCFJB = kNFGNBIFANG;
						break;
					}
					case 154u:
					{
						NEGJIGMKIEN.PJJKPHKOJIC pJJKPHKOJIC = new NEGJIGMKIEN.PJJKPHKOJIC();
						if (LBDKLDODMKB == OKGJFEPLFNP.GridScore)
						{
							pJJKPHKOJIC.MergeFrom(CFOOAMCFCLI);
						}
						NJLELAOLJLP.ReadMessage(pJJKPHKOJIC);
						CFOOAMCFCLI = pJJKPHKOJIC;
						break;
					}
					case 162u:
					{
						NEGJIGMKIEN.KLCCDLFLHPJ kLCCDLFLHPJ = new NEGJIGMKIEN.KLCCDLFLHPJ();
						if (LBDKLDODMKB == OKGJFEPLFNP.BuildingScore)
						{
							kLCCDLFLHPJ.MergeFrom(IIMJMCCLMKN);
						}
						NJLELAOLJLP.ReadMessage(kLCCDLFLHPJ);
						IIMJMCCLMKN = kLCCDLFLHPJ;
						break;
					}
					case 170u:
					{
						NEGJIGMKIEN.BGPFHNOJGKH bGPFHNOJGKH = new NEGJIGMKIEN.BGPFHNOJGKH();
						if (LBDKLDODMKB == OKGJFEPLFNP.EventScore)
						{
							bGPFHNOJGKH.MergeFrom(BPGJFFLHHDP);
						}
						NJLELAOLJLP.ReadMessage(bGPFHNOJGKH);
						BPGJFFLHHDP = bGPFHNOJGKH;
						break;
					}
					case 178u:
					{
						NEGJIGMKIEN.BENKFPJKPON bENKFPJKPON = new NEGJIGMKIEN.BENKFPJKPON();
						if (LBDKLDODMKB == OKGJFEPLFNP.LuckyScore)
						{
							bENKFPJKPON.MergeFrom(ELCCPJFKNJO);
						}
						NJLELAOLJLP.ReadMessage(bENKFPJKPON);
						ELCCPJFKNJO = bENKFPJKPON;
						break;
					}
					case 186u:
					{
						NEGJIGMKIEN.CNMHIOFAKMD cNMHIOFAKMD = new NEGJIGMKIEN.CNMHIOFAKMD();
						if (LBDKLDODMKB == OKGJFEPLFNP.LootScore)
						{
							cNMHIOFAKMD.MergeFrom(BBMENBBONEO);
						}
						NJLELAOLJLP.ReadMessage(cNMHIOFAKMD);
						BBMENBBONEO = cNMHIOFAKMD;
						break;
					}
					case 194u:
					{
						NEGJIGMKIEN.KKICEIJDLJA kKICEIJDLJA = new NEGJIGMKIEN.KKICEIJDLJA();
						if (LBDKLDODMKB == OKGJFEPLFNP.ExtraScore)
						{
							kKICEIJDLJA.MergeFrom(ODPLJHDFBCG);
						}
						NJLELAOLJLP.ReadMessage(kKICEIJDLJA);
						ODPLJHDFBCG = kKICEIJDLJA;
						break;
					}
					case 202u:
					{
						NEGJIGMKIEN.OPFPKOKKOJK oPFPKOKKOJK = new NEGJIGMKIEN.OPFPKOKKOJK();
						if (LBDKLDODMKB == OKGJFEPLFNP.RoundTax)
						{
							oPFPKOKKOJK.MergeFrom(ELJHPFFCPHC);
						}
						NJLELAOLJLP.ReadMessage(oPFPKOKKOJK);
						ELJHPFFCPHC = oPFPKOKKOJK;
						break;
					}
					case 210u:
					{
						NEGJIGMKIEN.AOHIMOGFIPA aOHIMOGFIPA = new NEGJIGMKIEN.AOHIMOGFIPA();
						if (LBDKLDODMKB == OKGJFEPLFNP.PayGood)
						{
							aOHIMOGFIPA.MergeFrom(NFCJAIFIBCO);
						}
						NJLELAOLJLP.ReadMessage(aOHIMOGFIPA);
						NFCJAIFIBCO = aOHIMOGFIPA;
						break;
					}
					case 218u:
					{
						NEGJIGMKIEN.GJLLDOKGADD gJLLDOKGADD = new NEGJIGMKIEN.GJLLDOKGADD();
						if (LBDKLDODMKB == OKGJFEPLFNP.PayBuild)
						{
							gJLLDOKGADD.MergeFrom(BACHCHMANHB);
						}
						NJLELAOLJLP.ReadMessage(gJLLDOKGADD);
						BACHCHMANHB = gJLLDOKGADD;
						break;
					}
					case 226u:
					{
						NEGJIGMKIEN.BMNKJFPECGK bMNKJFPECGK = new NEGJIGMKIEN.BMNKJFPECGK();
						if (LBDKLDODMKB == OKGJFEPLFNP.PawnAction)
						{
							bMNKJFPECGK.MergeFrom(FGPPMAOCOHB);
						}
						NJLELAOLJLP.ReadMessage(bMNKJFPECGK);
						FGPPMAOCOHB = bMNKJFPECGK;
						break;
					}
					case 250u:
					{
						NEGJIGMKIEN.BIFBPFDKPMH bIFBPFDKPMH = new NEGJIGMKIEN.BIFBPFDKPMH();
						if (LBDKLDODMKB == OKGJFEPLFNP.AutoCard)
						{
							bIFBPFDKPMH.MergeFrom(OHDOFNNDCFA);
						}
						NJLELAOLJLP.ReadMessage(bIFBPFDKPMH);
						OHDOFNNDCFA = bIFBPFDKPMH;
						break;
					}
					case 258u:
					{
						NEGJIGMKIEN.KDKMKIKIJFK kDKMKIKIJFK = new NEGJIGMKIEN.KDKMKIKIJFK();
						if (LBDKLDODMKB == OKGJFEPLFNP.PlayerActionEnd)
						{
							kDKMKIKIJFK.MergeFrom(GFGPEIPBHCE);
						}
						NJLELAOLJLP.ReadMessage(kDKMKIKIJFK);
						GFGPEIPBHCE = kDKMKIKIJFK;
						break;
					}
					case 266u:
					{
						NEGJIGMKIEN.KHGCNHOFBHM kHGCNHOFBHM = new NEGJIGMKIEN.KHGCNHOFBHM();
						if (LBDKLDODMKB == OKGJFEPLFNP.TransMove)
						{
							kHGCNHOFBHM.MergeFrom(HIDCGGNOIOM);
						}
						NJLELAOLJLP.ReadMessage(kHGCNHOFBHM);
						HIDCGGNOIOM = kHGCNHOFBHM;
						break;
					}
					case 274u:
					{
						NEGJIGMKIEN.BHLGCOLJBMP bHLGCOLJBMP = new NEGJIGMKIEN.BHLGCOLJBMP();
						if (LBDKLDODMKB == OKGJFEPLFNP.HideMove)
						{
							bHLGCOLJBMP.MergeFrom(LOPFHKAOPHB);
						}
						NJLELAOLJLP.ReadMessage(bHLGCOLJBMP);
						LOPFHKAOPHB = bHLGCOLJBMP;
						break;
					}
					case 282u:
					{
						NEGJIGMKIEN.ODCMNCKNOGI oDCMNCKNOGI = new NEGJIGMKIEN.ODCMNCKNOGI();
						if (LBDKLDODMKB == OKGJFEPLFNP.PassStart)
						{
							oDCMNCKNOGI.MergeFrom(AFOCAIPELKL);
						}
						NJLELAOLJLP.ReadMessage(oDCMNCKNOGI);
						AFOCAIPELKL = oDCMNCKNOGI;
						break;
					}
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (LBDKLDODMKB == OKGJFEPLFNP.EventResult)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(PHNLJJOKODG);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.BuffTrigger)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NDMLNFIJCLI);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Shop)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FLJMCLFIJNB);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Round)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(KKKCENBMFKI);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Roll)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(MOLNBGJGIPN);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Path)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LPKNPCOLKDJ);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Move)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FEEJPOONKEC);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Dice)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LKENHKLMKFG);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.BuildingBuild)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(ALKONFGBACL);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Build)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(LCDPGLOIAGK);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Penalty)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(POONMCGHBBA);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.Out)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(HEOOJPLCFJB);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.GridScore)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(CFOOAMCFCLI);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.BuildingScore)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(IIMJMCCLMKN);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.EventScore)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(BPGJFFLHHDP);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.LuckyScore)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(ELCCPJFKNJO);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.LootScore)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(BBMENBBONEO);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.ExtraScore)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(ODPLJHDFBCG);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.RoundTax)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(ELJHPFFCPHC);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.PayGood)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(NFCJAIFIBCO);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.PayBuild)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(BACHCHMANHB);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.PawnAction)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(FGPPMAOCOHB);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.AutoCard)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(OHDOFNNDCFA);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.PlayerActionEnd)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(GFGPEIPBHCE);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.TransMove)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(HIDCGGNOIOM);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.HideMove)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(LOPFHKAOPHB);
				}
				if (LBDKLDODMKB == OKGJFEPLFNP.PassStart)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(AFOCAIPELKL);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class JKLEEFFGAGM : IMessage<JKLEEFFGAGM>, IMessage, IEquatable<JKLEEFFGAGM>, IDeepCloneable<JKLEEFFGAGM>, IBufferMessage
		{
			public enum BBFDOJAIBDH
			{
				None = 0,
				Card = 1,
				Score = 3,
				Buff = 5,
				Dice = 7
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class MEPMNFGHBDP
			{
				public sealed class MEFHPNFPDCD : IMessage<MEFHPNFPDCD>, IMessage, IEquatable<MEFHPNFPDCD>, IDeepCloneable<MEFHPNFPDCD>, IBufferMessage
				{
					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static class PHKLHCCBAGM
					{
						public enum AJHIPLFHLAJ
						{
							[OriginalName("Add")]
							Add,
							[OriginalName("Remove")]
							Remove
						}
					}

					private static readonly MessageParser<MEFHPNFPDCD> MMNJJHHIGGP = new MessageParser<MEFHPNFPDCD>(() => new MEFHPNFPDCD());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int GGFLONMNMFC = 1;

					private PHKLHCCBAGM.AJHIPLFHLAJ CKODECENGKI;

					public const int ANHEJGGPGEF = 2;

					private uint NJLOIHHEDON;

					public const int OCKGNFDNJHP = 3;

					private uint KMEPBMOJCCM;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<MEFHPNFPDCD> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => JKLEEFFGAGM.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public PHKLHCCBAGM.AJHIPLFHLAJ ILHJJCKDBCP
					{
						get
						{
							return CKODECENGKI;
						}
						set
						{
							CKODECENGKI = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint KPKKJEPOBKD
					{
						get
						{
							return NJLOIHHEDON;
						}
						set
						{
							NJLOIHHEDON = value;
						}
					}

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
					public MEFHPNFPDCD Clone()
					{
						return new MEFHPNFPDCD(this);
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
						if (ILHJJCKDBCP != PHKLHCCBAGM.AJHIPLFHLAJ.Add)
						{
							num ^= ILHJJCKDBCP.GetHashCode();
						}
						if (KPKKJEPOBKD != 0)
						{
							num ^= KPKKJEPOBKD.GetHashCode();
						}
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						if (ILHJJCKDBCP != PHKLHCCBAGM.AJHIPLFHLAJ.Add)
						{
							num += 1 + CodedOutputStream.ComputeEnumSize((int)ILHJJCKDBCP);
						}
						if (KPKKJEPOBKD != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(KPKKJEPOBKD);
						}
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
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(MEFHPNFPDCD FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (ILHJJCKDBCP != FAGMGGJEEDO.ILHJJCKDBCP)
						{
							return false;
						}
						if (KPKKJEPOBKD != FAGMGGJEEDO.KPKKJEPOBKD)
						{
							return false;
						}
						if (JGHOMMNALCB != FAGMGGJEEDO.JGHOMMNALCB)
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
					public MEFHPNFPDCD()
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
						if (ILHJJCKDBCP != PHKLHCCBAGM.AJHIPLFHLAJ.Add)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteEnum((int)ILHJJCKDBCP);
						}
						if (KPKKJEPOBKD != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(KPKKJEPOBKD);
						}
						if (JGHOMMNALCB != 0)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteUInt32(JGHOMMNALCB);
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
						return Equals(FAGMGGJEEDO as MEFHPNFPDCD);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public MEFHPNFPDCD(MEFHPNFPDCD FAGMGGJEEDO)
						: this()
					{
						CKODECENGKI = FAGMGGJEEDO.CKODECENGKI;
						NJLOIHHEDON = FAGMGGJEEDO.NJLOIHHEDON;
						KMEPBMOJCCM = FAGMGGJEEDO.KMEPBMOJCCM;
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
								ILHJJCKDBCP = (PHKLHCCBAGM.AJHIPLFHLAJ)NJLELAOLJLP.ReadEnum();
								break;
							case 16u:
								KPKKJEPOBKD = NJLELAOLJLP.ReadUInt32();
								break;
							case 24u:
								JGHOMMNALCB = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(MEFHPNFPDCD FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.ILHJJCKDBCP != PHKLHCCBAGM.AJHIPLFHLAJ.Add)
							{
								ILHJJCKDBCP = FAGMGGJEEDO.ILHJJCKDBCP;
							}
							if (FAGMGGJEEDO.KPKKJEPOBKD != 0)
							{
								KPKKJEPOBKD = FAGMGGJEEDO.KPKKJEPOBKD;
							}
							if (FAGMGGJEEDO.JGHOMMNALCB != 0)
							{
								JGHOMMNALCB = FAGMGGJEEDO.JGHOMMNALCB;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}
				}

				public sealed class KKACPKMEOJC : IMessage<KKACPKMEOJC>, IMessage, IEquatable<KKACPKMEOJC>, IDeepCloneable<KKACPKMEOJC>, IBufferMessage
				{
					private static readonly MessageParser<KKACPKMEOJC> MMNJJHHIGGP = new MessageParser<KKACPKMEOJC>(() => new KKACPKMEOJC());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int JNLMBFCNNLI = 1;

					private int IEJINBIPDOP;

					public const int GEEFBNHAMAE = 2;

					private int OAADBNKJJGA;

					public const int DCDJLKHJAGD = 4;

					private uint OFCGCOIMKEG;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<KKACPKMEOJC> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => JKLEEFFGAGM.AJBGJDMNCDO.NestedTypes.get_Item(1);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int FLPJGEBEKOJ
					{
						get
						{
							return IEJINBIPDOP;
						}
						set
						{
							IEJINBIPDOP = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int GPHDMMAGAFF
					{
						get
						{
							return OAADBNKJJGA;
						}
						set
						{
							OAADBNKJJGA = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint HCCEKGHIDPL
					{
						get
						{
							return OFCGCOIMKEG;
						}
						set
						{
							OFCGCOIMKEG = value;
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
						return JsonFormatter.ToDiagnosticString(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (FLPJGEBEKOJ != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteInt32(FLPJGEBEKOJ);
						}
						if (GPHDMMAGAFF != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteInt32(GPHDMMAGAFF);
						}
						if (HCCEKGHIDPL != 0)
						{
							PIDKCNDGKEF.WriteRawTag(32);
							PIDKCNDGKEF.WriteUInt32(HCCEKGHIDPL);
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
								FLPJGEBEKOJ = NJLELAOLJLP.ReadInt32();
								break;
							case 16u:
								GPHDMMAGAFF = NJLELAOLJLP.ReadInt32();
								break;
							case 32u:
								HCCEKGHIDPL = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as KKACPKMEOJC);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						if (FLPJGEBEKOJ != 0)
						{
							num ^= FLPJGEBEKOJ.GetHashCode();
						}
						if (GPHDMMAGAFF != 0)
						{
							num ^= GPHDMMAGAFF.GetHashCode();
						}
						if (HCCEKGHIDPL != 0)
						{
							num ^= HCCEKGHIDPL.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public KKACPKMEOJC Clone()
					{
						return new KKACPKMEOJC(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(KKACPKMEOJC FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.FLPJGEBEKOJ != 0)
							{
								FLPJGEBEKOJ = FAGMGGJEEDO.FLPJGEBEKOJ;
							}
							if (FAGMGGJEEDO.GPHDMMAGAFF != 0)
							{
								GPHDMMAGAFF = FAGMGGJEEDO.GPHDMMAGAFF;
							}
							if (FAGMGGJEEDO.HCCEKGHIDPL != 0)
							{
								HCCEKGHIDPL = FAGMGGJEEDO.HCCEKGHIDPL;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						if (FLPJGEBEKOJ != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(FLPJGEBEKOJ);
						}
						if (GPHDMMAGAFF != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(GPHDMMAGAFF);
						}
						if (HCCEKGHIDPL != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(HCCEKGHIDPL);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KKACPKMEOJC()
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
					public KKACPKMEOJC(KKACPKMEOJC FAGMGGJEEDO)
						: this()
					{
						IEJINBIPDOP = FAGMGGJEEDO.IEJINBIPDOP;
						OAADBNKJJGA = FAGMGGJEEDO.OAADBNKJJGA;
						OFCGCOIMKEG = FAGMGGJEEDO.OFCGCOIMKEG;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(KKACPKMEOJC FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (FLPJGEBEKOJ != FAGMGGJEEDO.FLPJGEBEKOJ)
						{
							return false;
						}
						if (GPHDMMAGAFF != FAGMGGJEEDO.GPHDMMAGAFF)
						{
							return false;
						}
						if (HCCEKGHIDPL != FAGMGGJEEDO.HCCEKGHIDPL)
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
				}

				public sealed class KGCEMIHFLDK : IMessage<KGCEMIHFLDK>, IMessage, IEquatable<KGCEMIHFLDK>, IDeepCloneable<KGCEMIHFLDK>, IBufferMessage
				{
					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static class FPLOCEIIJBB
					{
						public enum OMAIINOMKGP
						{
							[OriginalName("Add")]
							Add,
							[OriginalName("Remove")]
							Remove,
							[OriginalName("Update")]
							Update
						}
					}

					private static readonly MessageParser<KGCEMIHFLDK> MMNJJHHIGGP = new MessageParser<KGCEMIHFLDK>(() => new KGCEMIHFLDK());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int GGFLONMNMFC = 1;

					private FPLOCEIIJBB.OMAIINOMKGP CKODECENGKI;

					public const int AFDLJKJACPF = 2;

					private static readonly FieldCodec<EAPPPOANJFB> PBPPEPAPFCC = FieldCodec.ForMessage(18u, EAPPPOANJFB.IDHIIDONIOL);

					private readonly RepeatedField<EAPPPOANJFB> ENKHHFMNEDH = new RepeatedField<EAPPPOANJFB>();

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<KGCEMIHFLDK> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => JKLEEFFGAGM.AJBGJDMNCDO.NestedTypes.get_Item(2);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public FPLOCEIIJBB.OMAIINOMKGP ILHJJCKDBCP
					{
						get
						{
							return CKODECENGKI;
						}
						set
						{
							CKODECENGKI = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public RepeatedField<EAPPPOANJFB> JECALPKCGAH => ENKHHFMNEDH;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KGCEMIHFLDK Clone()
					{
						return new KGCEMIHFLDK(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(KGCEMIHFLDK FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.ILHJJCKDBCP != FPLOCEIIJBB.OMAIINOMKGP.Add)
							{
								ILHJJCKDBCP = FAGMGGJEEDO.ILHJJCKDBCP;
							}
							ENKHHFMNEDH.Add(FAGMGGJEEDO.ENKHHFMNEDH);
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (ILHJJCKDBCP != FPLOCEIIJBB.OMAIINOMKGP.Add)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteEnum((int)ILHJJCKDBCP);
						}
						ENKHHFMNEDH.WriteTo(ref PIDKCNDGKEF, PBPPEPAPFCC);
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public KGCEMIHFLDK()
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
					public int CalculateSize()
					{
						int num = 0;
						if (ILHJJCKDBCP != FPLOCEIIJBB.OMAIINOMKGP.Add)
						{
							num += 1 + CodedOutputStream.ComputeEnumSize((int)ILHJJCKDBCP);
						}
						num += ENKHHFMNEDH.CalculateSize(PBPPEPAPFCC);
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
						return Equals(FAGMGGJEEDO as KGCEMIHFLDK);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KGCEMIHFLDK(KGCEMIHFLDK FAGMGGJEEDO)
						: this()
					{
						CKODECENGKI = FAGMGGJEEDO.CKODECENGKI;
						ENKHHFMNEDH = FAGMGGJEEDO.ENKHHFMNEDH.Clone();
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						if (ILHJJCKDBCP != FPLOCEIIJBB.OMAIINOMKGP.Add)
						{
							num ^= ILHJJCKDBCP.GetHashCode();
						}
						num ^= ENKHHFMNEDH.GetHashCode();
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
								ILHJJCKDBCP = (FPLOCEIIJBB.OMAIINOMKGP)NJLELAOLJLP.ReadEnum();
								break;
							case 18u:
								ENKHHFMNEDH.AddEntriesFrom(ref NJLELAOLJLP, PBPPEPAPFCC);
								break;
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(KGCEMIHFLDK FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (ILHJJCKDBCP != FAGMGGJEEDO.ILHJJCKDBCP)
						{
							return false;
						}
						if (!ENKHHFMNEDH.Equals(FAGMGGJEEDO.ENKHHFMNEDH))
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}
				}

				public sealed class DAGHAPIKCDN : IMessage<DAGHAPIKCDN>, IMessage, IEquatable<DAGHAPIKCDN>, IDeepCloneable<DAGHAPIKCDN>, IBufferMessage
				{
					private static readonly MessageParser<DAGHAPIKCDN> MMNJJHHIGGP = new MessageParser<DAGHAPIKCDN>(() => new DAGHAPIKCDN());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int HLIIALOLGHF = 1;

					private static readonly MapField<int, int>.Codec OPDNNMHOLAH = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 10u);

					private readonly MapField<int, int> CABJNAKKGCD = new MapField<int, int>();

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<DAGHAPIKCDN> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => JKLEEFFGAGM.AJBGJDMNCDO.NestedTypes.get_Item(3);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public MapField<int, int> CBDDJEKDDMO => CABJNAKKGCD;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public DAGHAPIKCDN()
					{
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public DAGHAPIKCDN(DAGHAPIKCDN FAGMGGJEEDO)
						: this()
					{
						CABJNAKKGCD = FAGMGGJEEDO.CABJNAKKGCD.Clone();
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
								CABJNAKKGCD.AddEntriesFrom(ref NJLELAOLJLP, OPDNNMHOLAH);
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						num ^= CBDDJEKDDMO.GetHashCode();
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(DAGHAPIKCDN FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							CABJNAKKGCD.Add(FAGMGGJEEDO.CABJNAKKGCD);
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public DAGHAPIKCDN Clone()
					{
						return new DAGHAPIKCDN(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(DAGHAPIKCDN FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!CBDDJEKDDMO.Equals(FAGMGGJEEDO.CBDDJEKDDMO))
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as DAGHAPIKCDN);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						num += CABJNAKKGCD.CalculateSize(OPDNNMHOLAH);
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
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						CABJNAKKGCD.WriteTo(ref PIDKCNDGKEF, OPDNNMHOLAH);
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
				}
			}

			private static readonly MessageParser<JKLEEFFGAGM> MMNJJHHIGGP = new MessageParser<JKLEEFFGAGM>(() => new JKLEEFFGAGM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LLCOKIABKGI = 1;

			public const int LGJGEALGIBK = 3;

			public const int AFDLJKJACPF = 5;

			public const int IBMCLOKOGNM = 7;

			private object ADCPJPLDBEE;

			private BBFDOJAIBDH FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JKLEEFFGAGM> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JBMCOJOIJKO.AJBGJDMNCDO.NestedTypes.get_Item(26);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MEPMNFGHBDP.MEFHPNFPDCD NEJFFKHNOIK
			{
				get
				{
					if (FMJKOJJGBMA != BBFDOJAIBDH.Card)
					{
						return null;
					}
					return (MEPMNFGHBDP.MEFHPNFPDCD)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BBFDOJAIBDH.Card : BBFDOJAIBDH.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MEPMNFGHBDP.KKACPKMEOJC OOPCDMFNNIE
			{
				get
				{
					if (FMJKOJJGBMA != BBFDOJAIBDH.Score)
					{
						return null;
					}
					return (MEPMNFGHBDP.KKACPKMEOJC)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BBFDOJAIBDH.Score : BBFDOJAIBDH.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MEPMNFGHBDP.KGCEMIHFLDK JECALPKCGAH
			{
				get
				{
					if (FMJKOJJGBMA != BBFDOJAIBDH.Buff)
					{
						return null;
					}
					return (MEPMNFGHBDP.KGCEMIHFLDK)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BBFDOJAIBDH.Buff : BBFDOJAIBDH.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MEPMNFGHBDP.DAGHAPIKCDN LKENHKLMKFG
			{
				get
				{
					if (FMJKOJJGBMA != BBFDOJAIBDH.Dice)
					{
						return null;
					}
					return (MEPMNFGHBDP.DAGHAPIKCDN)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? BBFDOJAIBDH.Dice : BBFDOJAIBDH.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BBFDOJAIBDH OCBKOKIHDOB => FMJKOJJGBMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(JKLEEFFGAGM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(NEJFFKHNOIK, FAGMGGJEEDO.NEJFFKHNOIK))
				{
					return false;
				}
				if (!object.Equals(OOPCDMFNNIE, FAGMGGJEEDO.OOPCDMFNNIE))
				{
					return false;
				}
				if (!object.Equals(JECALPKCGAH, FAGMGGJEEDO.JECALPKCGAH))
				{
					return false;
				}
				if (!object.Equals(LKENHKLMKFG, FAGMGGJEEDO.LKENHKLMKFG))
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
			public override int GetHashCode()
			{
				int num = 1;
				if (FMJKOJJGBMA == BBFDOJAIBDH.Card)
				{
					num ^= NEJFFKHNOIK.GetHashCode();
				}
				if (FMJKOJJGBMA == BBFDOJAIBDH.Score)
				{
					num ^= OOPCDMFNNIE.GetHashCode();
				}
				if (FMJKOJJGBMA == BBFDOJAIBDH.Buff)
				{
					num ^= JECALPKCGAH.GetHashCode();
				}
				if (FMJKOJJGBMA == BBFDOJAIBDH.Dice)
				{
					num ^= LKENHKLMKFG.GetHashCode();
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
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = BBFDOJAIBDH.None;
				ADCPJPLDBEE = null;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(JKLEEFFGAGM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case BBFDOJAIBDH.Card:
					if (NEJFFKHNOIK == null)
					{
						NEJFFKHNOIK = new MEPMNFGHBDP.MEFHPNFPDCD();
					}
					NEJFFKHNOIK.MergeFrom(FAGMGGJEEDO.NEJFFKHNOIK);
					break;
				case BBFDOJAIBDH.Score:
					if (OOPCDMFNNIE == null)
					{
						OOPCDMFNNIE = new MEPMNFGHBDP.KKACPKMEOJC();
					}
					OOPCDMFNNIE.MergeFrom(FAGMGGJEEDO.OOPCDMFNNIE);
					break;
				case BBFDOJAIBDH.Buff:
					if (JECALPKCGAH == null)
					{
						JECALPKCGAH = new MEPMNFGHBDP.KGCEMIHFLDK();
					}
					JECALPKCGAH.MergeFrom(FAGMGGJEEDO.JECALPKCGAH);
					break;
				case BBFDOJAIBDH.Dice:
					if (LKENHKLMKFG == null)
					{
						LKENHKLMKFG = new MEPMNFGHBDP.DAGHAPIKCDN();
					}
					LKENHKLMKFG.MergeFrom(FAGMGGJEEDO.LKENHKLMKFG);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JKLEEFFGAGM(JKLEEFFGAGM FAGMGGJEEDO)
				: this()
			{
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case BBFDOJAIBDH.Card:
					NEJFFKHNOIK = FAGMGGJEEDO.NEJFFKHNOIK.Clone();
					break;
				case BBFDOJAIBDH.Score:
					OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE.Clone();
					break;
				case BBFDOJAIBDH.Buff:
					JECALPKCGAH = FAGMGGJEEDO.JECALPKCGAH.Clone();
					break;
				case BBFDOJAIBDH.Dice:
					LKENHKLMKFG = FAGMGGJEEDO.LKENHKLMKFG.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (FMJKOJJGBMA == BBFDOJAIBDH.Card)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NEJFFKHNOIK);
				}
				if (FMJKOJJGBMA == BBFDOJAIBDH.Score)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(OOPCDMFNNIE);
				}
				if (FMJKOJJGBMA == BBFDOJAIBDH.Buff)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JECALPKCGAH);
				}
				if (FMJKOJJGBMA == BBFDOJAIBDH.Dice)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LKENHKLMKFG);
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
				if (FMJKOJJGBMA == BBFDOJAIBDH.Card)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(NEJFFKHNOIK);
				}
				if (FMJKOJJGBMA == BBFDOJAIBDH.Score)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(OOPCDMFNNIE);
				}
				if (FMJKOJJGBMA == BBFDOJAIBDH.Buff)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(JECALPKCGAH);
				}
				if (FMJKOJJGBMA == BBFDOJAIBDH.Dice)
				{
					PIDKCNDGKEF.WriteRawTag(58);
					PIDKCNDGKEF.WriteMessage(LKENHKLMKFG);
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JKLEEFFGAGM);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JKLEEFFGAGM()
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
			public JKLEEFFGAGM Clone()
			{
				return new JKLEEFFGAGM(this);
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
						MEPMNFGHBDP.MEFHPNFPDCD mEFHPNFPDCD = new MEPMNFGHBDP.MEFHPNFPDCD();
						if (FMJKOJJGBMA == BBFDOJAIBDH.Card)
						{
							mEFHPNFPDCD.MergeFrom(NEJFFKHNOIK);
						}
						NJLELAOLJLP.ReadMessage(mEFHPNFPDCD);
						NEJFFKHNOIK = mEFHPNFPDCD;
						break;
					}
					case 26u:
					{
						MEPMNFGHBDP.KKACPKMEOJC kKACPKMEOJC = new MEPMNFGHBDP.KKACPKMEOJC();
						if (FMJKOJJGBMA == BBFDOJAIBDH.Score)
						{
							kKACPKMEOJC.MergeFrom(OOPCDMFNNIE);
						}
						NJLELAOLJLP.ReadMessage(kKACPKMEOJC);
						OOPCDMFNNIE = kKACPKMEOJC;
						break;
					}
					case 42u:
					{
						MEPMNFGHBDP.KGCEMIHFLDK kGCEMIHFLDK = new MEPMNFGHBDP.KGCEMIHFLDK();
						if (FMJKOJJGBMA == BBFDOJAIBDH.Buff)
						{
							kGCEMIHFLDK.MergeFrom(JECALPKCGAH);
						}
						NJLELAOLJLP.ReadMessage(kGCEMIHFLDK);
						JECALPKCGAH = kGCEMIHFLDK;
						break;
					}
					case 58u:
					{
						MEPMNFGHBDP.DAGHAPIKCDN dAGHAPIKCDN = new MEPMNFGHBDP.DAGHAPIKCDN();
						if (FMJKOJJGBMA == BBFDOJAIBDH.Dice)
						{
							dAGHAPIKCDN.MergeFrom(LKENHKLMKFG);
						}
						NJLELAOLJLP.ReadMessage(dAGHAPIKCDN);
						LKENHKLMKFG = dAGHAPIKCDN;
						break;
					}
					}
				}
			}
		}
	}

	private static readonly MessageParser<JBMCOJOIJKO> MMNJJHHIGGP = new MessageParser<JBMCOJOIJKO>(() => new JBMCOJOIJKO());

	private UnknownFieldSet KJKHBLOGOJI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JBMCOJOIJKO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JBMCOJOIJKO Clone()
	{
		return new JBMCOJOIJKO(this);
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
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
	public bool Equals(JBMCOJOIJKO FAGMGGJEEDO)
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JBMCOJOIJKO()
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
	public JBMCOJOIJKO(JBMCOJOIJKO FAGMGGJEEDO)
		: this()
	{
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBMCOJOIJKO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JBMCOJOIJKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
