using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JMHJIGNADOP : IMessage<JMHJIGNADOP>, IMessage, IEquatable<JMHJIGNADOP>, IDeepCloneable<JMHJIGNADOP>, IBufferMessage
{
	public enum GFMHDBBAGMO
	{
		None = 0,
		SetLeader = 2,
		UseItem = 3,
		Interact = 4,
		ExchangeItem = 5,
		DropItem = 6,
		ReceiveQuest = 7,
		FinishQuest = 8,
		UpdateQuest = 9,
		TpsSyncFrame = 10,
		SetBagLock = 11,
		SortBag = 12,
		FillBullet = 13,
		FinishPoiEvent = 14,
		MultiExchangeItem = 15,
		ChangeFillBullet = 16,
		NpcDialog = 17,
		OpenStore = 18,
		StoreBuy = 19,
		StoreSell = 20,
		StoreRefresh = 21,
		FinishStage = 22,
		Aim = 23,
		StartTimeFreeze = 24,
		StopTimeFreeze = 25,
		Unstuck = 26,
		UnlockRegionId = 27
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class FGKDCDDGFPB
	{
		public enum PFDEDHDHDGC
		{
			[OriginalName("Normal")]
			Normal,
			[OriginalName("ArgsError")]
			ArgsError,
			[OriginalName("BagFull")]
			BagFull
		}

		public sealed class JIOIFEKFMOM : IMessage<JIOIFEKFMOM>, IMessage, IEquatable<JIOIFEKFMOM>, IDeepCloneable<JIOIFEKFMOM>, IBufferMessage
		{
			private static readonly MessageParser<JIOIFEKFMOM> MMNJJHHIGGP = new MessageParser<JIOIFEKFMOM>(() => new JIOIFEKFMOM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<JIOIFEKFMOM> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JMHJIGNADOP.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JIOIFEKFMOM);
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
			public JIOIFEKFMOM(JIOIFEKFMOM FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(JIOIFEKFMOM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(JIOIFEKFMOM FAGMGGJEEDO)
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
			public JIOIFEKFMOM Clone()
			{
				return new JIOIFEKFMOM(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JIOIFEKFMOM()
			{
			}
		}

		public sealed class CGLEEDFGBIK : IMessage<CGLEEDFGBIK>, IMessage, IEquatable<CGLEEDFGBIK>, IDeepCloneable<CGLEEDFGBIK>, IBufferMessage
		{
			public enum EIPPEKFGNLA
			{
				None = 0,
				TargetPos = 3
			}

			private static readonly MessageParser<CGLEEDFGBIK> MMNJJHHIGGP = new MessageParser<CGLEEDFGBIK>(() => new CGLEEDFGBIK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int NANCGCNIJKG = 1;

			private ulong OPKHLNIPBIA;

			public const int DMBLANODMLL = 2;

			private uint AKOBLLEIPPI;

			public const int AFGMHBGNJGJ = 3;

			private object LOMMLHFDEBO;

			private EIPPEKFGNLA DGEAHCNOAON;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<CGLEEDFGBIK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JMHJIGNADOP.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ulong GOFMEHFBAGD
			{
				get
				{
					return OPKHLNIPBIA;
				}
				set
				{
					OPKHLNIPBIA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint MBDABOECGJH
			{
				get
				{
					return AKOBLLEIPPI;
				}
				set
				{
					AKOBLLEIPPI = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BNDOBNBJFBP GPHDCFACILF
			{
				get
				{
					if (DGEAHCNOAON != EIPPEKFGNLA.TargetPos)
					{
						return null;
					}
					return (BNDOBNBJFBP)LOMMLHFDEBO;
				}
				set
				{
					LOMMLHFDEBO = value;
					DGEAHCNOAON = ((value != null) ? EIPPEKFGNLA.TargetPos : EIPPEKFGNLA.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EIPPEKFGNLA MHGAGAFGKIJ => DGEAHCNOAON;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(CGLEEDFGBIK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (GOFMEHFBAGD != FAGMGGJEEDO.GOFMEHFBAGD)
				{
					return false;
				}
				if (MBDABOECGJH != FAGMGGJEEDO.MBDABOECGJH)
				{
					return false;
				}
				if (!object.Equals(GPHDCFACILF, FAGMGGJEEDO.GPHDCFACILF))
				{
					return false;
				}
				if (MHGAGAFGKIJ != FAGMGGJEEDO.MHGAGAFGKIJ)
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
						GOFMEHFBAGD = NJLELAOLJLP.ReadUInt64();
						break;
					case 16u:
						MBDABOECGJH = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
					{
						BNDOBNBJFBP bNDOBNBJFBP = new BNDOBNBJFBP();
						if (DGEAHCNOAON == EIPPEKFGNLA.TargetPos)
						{
							bNDOBNBJFBP.MergeFrom(GPHDCFACILF);
						}
						NJLELAOLJLP.ReadMessage(bNDOBNBJFBP);
						GPHDCFACILF = bNDOBNBJFBP;
						break;
					}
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
			public int CalculateSize()
			{
				int num = 0;
				if (GOFMEHFBAGD != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(GOFMEHFBAGD);
				}
				if (MBDABOECGJH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MBDABOECGJH);
				}
				if (DGEAHCNOAON == EIPPEKFGNLA.TargetPos)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(GPHDCFACILF);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CGLEEDFGBIK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.GOFMEHFBAGD != 0L)
				{
					GOFMEHFBAGD = FAGMGGJEEDO.GOFMEHFBAGD;
				}
				if (FAGMGGJEEDO.MBDABOECGJH != 0)
				{
					MBDABOECGJH = FAGMGGJEEDO.MBDABOECGJH;
				}
				EIPPEKFGNLA eIPPEKFGNLA = FAGMGGJEEDO.MHGAGAFGKIJ;
				if (eIPPEKFGNLA == EIPPEKFGNLA.TargetPos)
				{
					if (GPHDCFACILF == null)
					{
						GPHDCFACILF = new BNDOBNBJFBP();
					}
					GPHDCFACILF.MergeFrom(FAGMGGJEEDO.GPHDCFACILF);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void HIEEPMPIBJD()
			{
				DGEAHCNOAON = EIPPEKFGNLA.None;
				LOMMLHFDEBO = null;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as CGLEEDFGBIK);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (GOFMEHFBAGD != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt64(GOFMEHFBAGD);
				}
				if (MBDABOECGJH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(MBDABOECGJH);
				}
				if (DGEAHCNOAON == EIPPEKFGNLA.TargetPos)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(GPHDCFACILF);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CGLEEDFGBIK(CGLEEDFGBIK FAGMGGJEEDO)
				: this()
			{
				OPKHLNIPBIA = FAGMGGJEEDO.OPKHLNIPBIA;
				AKOBLLEIPPI = FAGMGGJEEDO.AKOBLLEIPPI;
				EIPPEKFGNLA eIPPEKFGNLA = FAGMGGJEEDO.MHGAGAFGKIJ;
				if (eIPPEKFGNLA == EIPPEKFGNLA.TargetPos)
				{
					GPHDCFACILF = FAGMGGJEEDO.GPHDCFACILF.Clone();
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CGLEEDFGBIK()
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
			public CGLEEDFGBIK Clone()
			{
				return new CGLEEDFGBIK(this);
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
				if (GOFMEHFBAGD != 0L)
				{
					num ^= GOFMEHFBAGD.GetHashCode();
				}
				if (MBDABOECGJH != 0)
				{
					num ^= MBDABOECGJH.GetHashCode();
				}
				if (DGEAHCNOAON == EIPPEKFGNLA.TargetPos)
				{
					num ^= GPHDCFACILF.GetHashCode();
				}
				num ^= (int)DGEAHCNOAON;
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class NJPKMOCFDOH : IMessage<NJPKMOCFDOH>, IMessage, IEquatable<NJPKMOCFDOH>, IDeepCloneable<NJPKMOCFDOH>, IBufferMessage
		{
			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class FIPMAFFFCIK
			{
				public enum BOCEMHBPBHO
				{
					[OriginalName("InteractNormal")]
					InteractNormal,
					[OriginalName("InteractRange")]
					InteractRange,
					[OriginalName("InteractAttack")]
					InteractAttack,
					[OriginalName("InteractTransition")]
					InteractTransition
				}
			}

			private static readonly MessageParser<NJPKMOCFDOH> MMNJJHHIGGP = new MessageParser<NJPKMOCFDOH>(() => new NJPKMOCFDOH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CJKNAADOOHC = 1;

			private uint MEOKILPIJBK;

			public const int FOMKANDJMMP = 2;

			private FIPMAFFFCIK.BOCEMHBPBHO GNNKPFDGMKD;

			public const int IPJAMAKFFLG = 3;

			private int DLAJBLDIIMG;

			public const int IGNDGGAJNHM = 4;

			private uint BGNHDCLOGJO;

			public const int EIPJGGOKFMA = 5;

			private int OAACAJIJFDA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<NJPKMOCFDOH> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JMHJIGNADOP.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FIPMAFFFCIK.BOCEMHBPBHO DGMKMLBJDDM
			{
				get
				{
					return GNNKPFDGMKD;
				}
				set
				{
					GNNKPFDGMKD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int BIOGIMPNNFH
			{
				get
				{
					return DLAJBLDIIMG;
				}
				set
				{
					DLAJBLDIIMG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint FPLONALAEPL
			{
				get
				{
					return BGNHDCLOGJO;
				}
				set
				{
					BGNHDCLOGJO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int HBFAEFCEEGG
			{
				get
				{
					return OAACAJIJFDA;
				}
				set
				{
					OAACAJIJFDA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NJPKMOCFDOH()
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
			public void MergeFrom(NJPKMOCFDOH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
					{
						ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
					}
					if (FAGMGGJEEDO.DGMKMLBJDDM != FIPMAFFFCIK.BOCEMHBPBHO.InteractNormal)
					{
						DGMKMLBJDDM = FAGMGGJEEDO.DGMKMLBJDDM;
					}
					if (FAGMGGJEEDO.BIOGIMPNNFH != 0)
					{
						BIOGIMPNNFH = FAGMGGJEEDO.BIOGIMPNNFH;
					}
					if (FAGMGGJEEDO.FPLONALAEPL != 0)
					{
						FPLONALAEPL = FAGMGGJEEDO.FPLONALAEPL;
					}
					if (FAGMGGJEEDO.HBFAEFCEEGG != 0)
					{
						HBFAEFCEEGG = FAGMGGJEEDO.HBFAEFCEEGG;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NJPKMOCFDOH FAGMGGJEEDO)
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
				if (DGMKMLBJDDM != FAGMGGJEEDO.DGMKMLBJDDM)
				{
					return false;
				}
				if (BIOGIMPNNFH != FAGMGGJEEDO.BIOGIMPNNFH)
				{
					return false;
				}
				if (FPLONALAEPL != FAGMGGJEEDO.FPLONALAEPL)
				{
					return false;
				}
				if (HBFAEFCEEGG != FAGMGGJEEDO.HBFAEFCEEGG)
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
						ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						DGMKMLBJDDM = (FIPMAFFFCIK.BOCEMHBPBHO)NJLELAOLJLP.ReadEnum();
						break;
					case 24u:
						BIOGIMPNNFH = NJLELAOLJLP.ReadInt32();
						break;
					case 32u:
						FPLONALAEPL = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						HBFAEFCEEGG = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NJPKMOCFDOH Clone()
			{
				return new NJPKMOCFDOH(this);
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
				if (DGMKMLBJDDM != FIPMAFFFCIK.BOCEMHBPBHO.InteractNormal)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteEnum((int)DGMKMLBJDDM);
				}
				if (BIOGIMPNNFH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt32(BIOGIMPNNFH);
				}
				if (FPLONALAEPL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(FPLONALAEPL);
				}
				if (HBFAEFCEEGG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteInt32(HBFAEFCEEGG);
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
				if (ACIBPBNJPFD != 0)
				{
					num ^= ACIBPBNJPFD.GetHashCode();
				}
				if (DGMKMLBJDDM != FIPMAFFFCIK.BOCEMHBPBHO.InteractNormal)
				{
					num ^= DGMKMLBJDDM.GetHashCode();
				}
				if (BIOGIMPNNFH != 0)
				{
					num ^= BIOGIMPNNFH.GetHashCode();
				}
				if (FPLONALAEPL != 0)
				{
					num ^= FPLONALAEPL.GetHashCode();
				}
				if (HBFAEFCEEGG != 0)
				{
					num ^= HBFAEFCEEGG.GetHashCode();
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
				return Equals(FAGMGGJEEDO as NJPKMOCFDOH);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (ACIBPBNJPFD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
				}
				if (DGMKMLBJDDM != FIPMAFFFCIK.BOCEMHBPBHO.InteractNormal)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)DGMKMLBJDDM);
				}
				if (BIOGIMPNNFH != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(BIOGIMPNNFH);
				}
				if (FPLONALAEPL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FPLONALAEPL);
				}
				if (HBFAEFCEEGG != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(HBFAEFCEEGG);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NJPKMOCFDOH(NJPKMOCFDOH FAGMGGJEEDO)
				: this()
			{
				MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
				GNNKPFDGMKD = FAGMGGJEEDO.GNNKPFDGMKD;
				DLAJBLDIIMG = FAGMGGJEEDO.DLAJBLDIIMG;
				BGNHDCLOGJO = FAGMGGJEEDO.BGNHDCLOGJO;
				OAACAJIJFDA = FAGMGGJEEDO.OAACAJIJFDA;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		public sealed class NHLDMJHKJBA : IMessage<NHLDMJHKJBA>, IMessage, IEquatable<NHLDMJHKJBA>, IDeepCloneable<NHLDMJHKJBA>, IBufferMessage
		{
			private static readonly MessageParser<NHLDMJHKJBA> MMNJJHHIGGP = new MessageParser<NHLDMJHKJBA>(() => new NHLDMJHKJBA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MBKDANLEPDK = 1;

			private IIMIJKPMDCF GCMIOPOCHGH;

			public const int MIEOHHEGMIH = 2;

			private uint NAJBBPEDLOM;

			public const int KOOAGALMHFE = 3;

			private ulong JNOPLALAKED;

			public const int CDMDIOLBCIF = 4;

			private uint BHGCLFCOJDO;

			public const int ADPDJHAPKEB = 6;

			private NJEDNGHNLKB OCFEFLMNFDH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NHLDMJHKJBA> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JMHJIGNADOP.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IIMIJKPMDCF NLCEOGLCJCH
			{
				get
				{
					return GCMIOPOCHGH;
				}
				set
				{
					GCMIOPOCHGH = value;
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
			public ulong ALPBFMIOKNP
			{
				get
				{
					return JNOPLALAKED;
				}
				set
				{
					JNOPLALAKED = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint DMPHBCMIKDG
			{
				get
				{
					return BHGCLFCOJDO;
				}
				set
				{
					BHGCLFCOJDO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NJEDNGHNLKB BBIPLPPPFFN
			{
				get
				{
					return OCFEFLMNFDH;
				}
				set
				{
					OCFEFLMNFDH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NHLDMJHKJBA Clone()
			{
				return new NHLDMJHKJBA(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(NHLDMJHKJBA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
				{
					return false;
				}
				if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
				{
					return false;
				}
				if (ALPBFMIOKNP != FAGMGGJEEDO.ALPBFMIOKNP)
				{
					return false;
				}
				if (DMPHBCMIKDG != FAGMGGJEEDO.DMPHBCMIKDG)
				{
					return false;
				}
				if (!object.Equals(BBIPLPPPFFN, FAGMGGJEEDO.BBIPLPPPFFN))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (NLCEOGLCJCH != IIMIJKPMDCF.PlayerBag)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
				}
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (ALPBFMIOKNP != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt64(ALPBFMIOKNP);
				}
				if (DMPHBCMIKDG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(DMPHBCMIKDG);
				}
				if (OCFEFLMNFDH != null)
				{
					PIDKCNDGKEF.WriteRawTag(50);
					PIDKCNDGKEF.WriteMessage(BBIPLPPPFFN);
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
				if (NLCEOGLCJCH != IIMIJKPMDCF.PlayerBag)
				{
					num ^= NLCEOGLCJCH.GetHashCode();
				}
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (ALPBFMIOKNP != 0L)
				{
					num ^= ALPBFMIOKNP.GetHashCode();
				}
				if (DMPHBCMIKDG != 0)
				{
					num ^= DMPHBCMIKDG.GetHashCode();
				}
				if (OCFEFLMNFDH != null)
				{
					num ^= BBIPLPPPFFN.GetHashCode();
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
				if (NLCEOGLCJCH != IIMIJKPMDCF.PlayerBag)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
				}
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (ALPBFMIOKNP != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(ALPBFMIOKNP);
				}
				if (DMPHBCMIKDG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DMPHBCMIKDG);
				}
				if (OCFEFLMNFDH != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BBIPLPPPFFN);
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
				return Equals(FAGMGGJEEDO as NHLDMJHKJBA);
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
						NLCEOGLCJCH = (IIMIJKPMDCF)NJLELAOLJLP.ReadEnum();
						break;
					case 16u:
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						ALPBFMIOKNP = NJLELAOLJLP.ReadUInt64();
						break;
					case 32u:
						DMPHBCMIKDG = NJLELAOLJLP.ReadUInt32();
						break;
					case 50u:
						if (OCFEFLMNFDH == null)
						{
							BBIPLPPPFFN = new NJEDNGHNLKB();
						}
						NJLELAOLJLP.ReadMessage(BBIPLPPPFFN);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NHLDMJHKJBA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.NLCEOGLCJCH != IIMIJKPMDCF.PlayerBag)
				{
					NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.ALPBFMIOKNP != 0L)
				{
					ALPBFMIOKNP = FAGMGGJEEDO.ALPBFMIOKNP;
				}
				if (FAGMGGJEEDO.DMPHBCMIKDG != 0)
				{
					DMPHBCMIKDG = FAGMGGJEEDO.DMPHBCMIKDG;
				}
				if (FAGMGGJEEDO.OCFEFLMNFDH != null)
				{
					if (OCFEFLMNFDH == null)
					{
						BBIPLPPPFFN = new NJEDNGHNLKB();
					}
					BBIPLPPPFFN.MergeFrom(FAGMGGJEEDO.BBIPLPPPFFN);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NHLDMJHKJBA()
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
			public NHLDMJHKJBA(NHLDMJHKJBA FAGMGGJEEDO)
				: this()
			{
				GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				JNOPLALAKED = FAGMGGJEEDO.JNOPLALAKED;
				BHGCLFCOJDO = FAGMGGJEEDO.BHGCLFCOJDO;
				OCFEFLMNFDH = ((FAGMGGJEEDO.OCFEFLMNFDH != null) ? FAGMGGJEEDO.OCFEFLMNFDH.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		public sealed class ICMJFEEAAKK : IMessage<ICMJFEEAAKK>, IMessage, IEquatable<ICMJFEEAAKK>, IDeepCloneable<ICMJFEEAAKK>, IBufferMessage
		{
			private static readonly MessageParser<ICMJFEEAAKK> MMNJJHHIGGP = new MessageParser<ICMJFEEAAKK>(() => new ICMJFEEAAKK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int POEHEIADFKL = 1;

			private NHLDMJHKJBA EAOJMAAMDBI;

			public const int OKJHJPCJHDL = 2;

			private NHLDMJHKJBA ILGKNBJKBHJ;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ICMJFEEAAKK> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JMHJIGNADOP.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NHLDMJHKJBA JIGEFNHJBBE
			{
				get
				{
					return EAOJMAAMDBI;
				}
				set
				{
					EAOJMAAMDBI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NHLDMJHKJBA KHCFIGIJBHG
			{
				get
				{
					return ILGKNBJKBHJ;
				}
				set
				{
					ILGKNBJKBHJ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ICMJFEEAAKK Clone()
			{
				return new ICMJFEEAAKK(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (EAOJMAAMDBI != null)
				{
					num ^= JIGEFNHJBBE.GetHashCode();
				}
				if (ILGKNBJKBHJ != null)
				{
					num ^= KHCFIGIJBHG.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ICMJFEEAAKK(ICMJFEEAAKK FAGMGGJEEDO)
				: this()
			{
				EAOJMAAMDBI = ((FAGMGGJEEDO.EAOJMAAMDBI != null) ? FAGMGGJEEDO.EAOJMAAMDBI.Clone() : null);
				ILGKNBJKBHJ = ((FAGMGGJEEDO.ILGKNBJKBHJ != null) ? FAGMGGJEEDO.ILGKNBJKBHJ.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(ICMJFEEAAKK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.EAOJMAAMDBI != null)
				{
					if (EAOJMAAMDBI == null)
					{
						JIGEFNHJBBE = new NHLDMJHKJBA();
					}
					JIGEFNHJBBE.MergeFrom(FAGMGGJEEDO.JIGEFNHJBBE);
				}
				if (FAGMGGJEEDO.ILGKNBJKBHJ != null)
				{
					if (ILGKNBJKBHJ == null)
					{
						KHCFIGIJBHG = new NHLDMJHKJBA();
					}
					KHCFIGIJBHG.MergeFrom(FAGMGGJEEDO.KHCFIGIJBHG);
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (EAOJMAAMDBI != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(JIGEFNHJBBE);
				}
				if (ILGKNBJKBHJ != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(KHCFIGIJBHG);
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
				return Equals(FAGMGGJEEDO as ICMJFEEAAKK);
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
				if (EAOJMAAMDBI != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JIGEFNHJBBE);
				}
				if (ILGKNBJKBHJ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(KHCFIGIJBHG);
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
					case 10u:
						if (EAOJMAAMDBI == null)
						{
							JIGEFNHJBBE = new NHLDMJHKJBA();
						}
						NJLELAOLJLP.ReadMessage(JIGEFNHJBBE);
						break;
					case 18u:
						if (ILGKNBJKBHJ == null)
						{
							KHCFIGIJBHG = new NHLDMJHKJBA();
						}
						NJLELAOLJLP.ReadMessage(KHCFIGIJBHG);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ICMJFEEAAKK()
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
			public bool Equals(ICMJFEEAAKK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(JIGEFNHJBBE, FAGMGGJEEDO.JIGEFNHJBBE))
				{
					return false;
				}
				if (!object.Equals(KHCFIGIJBHG, FAGMGGJEEDO.KHCFIGIJBHG))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class NBFEJFFOKLM : IMessage<NBFEJFFOKLM>, IMessage, IEquatable<NBFEJFFOKLM>, IDeepCloneable<NBFEJFFOKLM>, IBufferMessage
		{
			private static readonly MessageParser<NBFEJFFOKLM> MMNJJHHIGGP = new MessageParser<NBFEJFFOKLM>(() => new NBFEJFFOKLM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PHGMNGMMLND = 1;

			private static readonly FieldCodec<ICMJFEEAAKK> EEGMCNJBKPC = FieldCodec.ForMessage(10u, ICMJFEEAAKK.IDHIIDONIOL);

			private readonly RepeatedField<ICMJFEEAAKK> ABFAIPIJKKA = new RepeatedField<ICMJFEEAAKK>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NBFEJFFOKLM> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JMHJIGNADOP.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<ICMJFEEAAKK> GGBBPCMJAKK => ABFAIPIJKKA;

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
						ABFAIPIJKKA.AddEntriesFrom(ref NJLELAOLJLP, EEGMCNJBKPC);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= ABFAIPIJKKA.GetHashCode();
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
				return Equals(FAGMGGJEEDO as NBFEJFFOKLM);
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
			public bool Equals(NBFEJFFOKLM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!ABFAIPIJKKA.Equals(FAGMGGJEEDO.ABFAIPIJKKA))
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
				ABFAIPIJKKA.WriteTo(ref PIDKCNDGKEF, EEGMCNJBKPC);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(NBFEJFFOKLM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					ABFAIPIJKKA.Add(FAGMGGJEEDO.ABFAIPIJKKA);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += ABFAIPIJKKA.CalculateSize(EEGMCNJBKPC);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NBFEJFFOKLM()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NBFEJFFOKLM Clone()
			{
				return new NBFEJFFOKLM(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NBFEJFFOKLM(NBFEJFFOKLM FAGMGGJEEDO)
				: this()
			{
				ABFAIPIJKKA = FAGMGGJEEDO.ABFAIPIJKKA.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class HNEFBKJLFOI : IMessage<HNEFBKJLFOI>, IMessage, IEquatable<HNEFBKJLFOI>, IDeepCloneable<HNEFBKJLFOI>, IBufferMessage
		{
			private static readonly MessageParser<HNEFBKJLFOI> MMNJJHHIGGP = new MessageParser<HNEFBKJLFOI>(() => new HNEFBKJLFOI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KOOAGALMHFE = 1;

			private ulong JNOPLALAKED;

			public const int FBMELGGHDHA = 2;

			private int FLFOEKPLICD;

			public const int CJKNAADOOHC = 3;

			private uint MEOKILPIJBK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<HNEFBKJLFOI> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JMHJIGNADOP.AJBGJDMNCDO.NestedTypes.get_Item(6);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ulong ALPBFMIOKNP
			{
				get
				{
					return JNOPLALAKED;
				}
				set
				{
					JNOPLALAKED = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int PLOJGEPEHHL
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
				if (ALPBFMIOKNP != 0L)
				{
					num ^= ALPBFMIOKNP.GetHashCode();
				}
				if (PLOJGEPEHHL != 0)
				{
					num ^= PLOJGEPEHHL.GetHashCode();
				}
				if (ACIBPBNJPFD != 0)
				{
					num ^= ACIBPBNJPFD.GetHashCode();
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
			public HNEFBKJLFOI()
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
				return Equals(FAGMGGJEEDO as HNEFBKJLFOI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (ALPBFMIOKNP != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt64(ALPBFMIOKNP);
				}
				if (PLOJGEPEHHL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(PLOJGEPEHHL);
				}
				if (ACIBPBNJPFD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(HNEFBKJLFOI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.ALPBFMIOKNP != 0L)
					{
						ALPBFMIOKNP = FAGMGGJEEDO.ALPBFMIOKNP;
					}
					if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
					{
						PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
					}
					if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
					{
						ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HNEFBKJLFOI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (ALPBFMIOKNP != FAGMGGJEEDO.ALPBFMIOKNP)
				{
					return false;
				}
				if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
				{
					return false;
				}
				if (ACIBPBNJPFD != FAGMGGJEEDO.ACIBPBNJPFD)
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
						ALPBFMIOKNP = NJLELAOLJLP.ReadUInt64();
						break;
					case 16u:
						PLOJGEPEHHL = NJLELAOLJLP.ReadInt32();
						break;
					case 24u:
						ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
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
			public HNEFBKJLFOI Clone()
			{
				return new HNEFBKJLFOI(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (ALPBFMIOKNP != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(ALPBFMIOKNP);
				}
				if (PLOJGEPEHHL != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(PLOJGEPEHHL);
				}
				if (ACIBPBNJPFD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HNEFBKJLFOI(HNEFBKJLFOI FAGMGGJEEDO)
				: this()
			{
				JNOPLALAKED = FAGMGGJEEDO.JNOPLALAKED;
				FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
				MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class PDNOENDGIHF : IMessage<PDNOENDGIHF>, IMessage, IEquatable<PDNOENDGIHF>, IDeepCloneable<PDNOENDGIHF>, IBufferMessage
		{
			private static readonly MessageParser<PDNOENDGIHF> MMNJJHHIGGP = new MessageParser<PDNOENDGIHF>(() => new PDNOENDGIHF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CDMDIOLBCIF = 1;

			private static readonly FieldCodec<uint> HEGDLBPMENG = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> BHGCLFCOJDO = new RepeatedField<uint>();

			public const int IEDKFAIIGKH = 2;

			private bool LNJJPEFOBKE;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<PDNOENDGIHF> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JMHJIGNADOP.AJBGJDMNCDO.NestedTypes.get_Item(7);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> DMPHBCMIKDG => BHGCLFCOJDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool AEKKIFDNCHB
			{
				get
				{
					return LNJJPEFOBKE;
				}
				set
				{
					LNJJPEFOBKE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(PDNOENDGIHF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					BHGCLFCOJDO.Add(FAGMGGJEEDO.BHGCLFCOJDO);
					if (FAGMGGJEEDO.AEKKIFDNCHB)
					{
						AEKKIFDNCHB = FAGMGGJEEDO.AEKKIFDNCHB;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PDNOENDGIHF()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PDNOENDGIHF);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PDNOENDGIHF(PDNOENDGIHF FAGMGGJEEDO)
				: this()
			{
				BHGCLFCOJDO = FAGMGGJEEDO.BHGCLFCOJDO.Clone();
				LNJJPEFOBKE = FAGMGGJEEDO.LNJJPEFOBKE;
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
					case 10u:
						BHGCLFCOJDO.AddEntriesFrom(ref NJLELAOLJLP, HEGDLBPMENG);
						break;
					case 16u:
						AEKKIFDNCHB = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				BHGCLFCOJDO.WriteTo(ref PIDKCNDGKEF, HEGDLBPMENG);
				if (AEKKIFDNCHB)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteBool(AEKKIFDNCHB);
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
			public bool Equals(PDNOENDGIHF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!BHGCLFCOJDO.Equals(FAGMGGJEEDO.BHGCLFCOJDO))
				{
					return false;
				}
				if (AEKKIFDNCHB != FAGMGGJEEDO.AEKKIFDNCHB)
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
				num ^= BHGCLFCOJDO.GetHashCode();
				if (AEKKIFDNCHB)
				{
					num ^= AEKKIFDNCHB.GetHashCode();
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
				num += BHGCLFCOJDO.CalculateSize(HEGDLBPMENG);
				if (AEKKIFDNCHB)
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
			public PDNOENDGIHF Clone()
			{
				return new PDNOENDGIHF(this);
			}
		}

		public sealed class DKBEBAFGIMB : IMessage<DKBEBAFGIMB>, IMessage, IEquatable<DKBEBAFGIMB>, IDeepCloneable<DKBEBAFGIMB>, IBufferMessage
		{
			private static readonly MessageParser<DKBEBAFGIMB> MMNJJHHIGGP = new MessageParser<DKBEBAFGIMB>(() => new DKBEBAFGIMB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JJGNCFOENJC = 1;

			private long KFFMFAAPMEB;

			public const int LDEDPMCNDGJ = 2;

			private BNDOBNBJFBP CKOGDKBLCGM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<DKBEBAFGIMB> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JMHJIGNADOP.AJBGJDMNCDO.NestedTypes.get_Item(8);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public long IBNGMANAFFF
			{
				get
				{
					return KFFMFAAPMEB;
				}
				set
				{
					KFFMFAAPMEB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BNDOBNBJFBP BEGGJMADLDC
			{
				get
				{
					return CKOGDKBLCGM;
				}
				set
				{
					CKOGDKBLCGM = value;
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
						IBNGMANAFFF = NJLELAOLJLP.ReadInt64();
						break;
					case 18u:
						if (CKOGDKBLCGM == null)
						{
							BEGGJMADLDC = new BNDOBNBJFBP();
						}
						NJLELAOLJLP.ReadMessage(BEGGJMADLDC);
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
			public DKBEBAFGIMB()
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
				if (IBNGMANAFFF != 0L)
				{
					num ^= IBNGMANAFFF.GetHashCode();
				}
				if (CKOGDKBLCGM != null)
				{
					num ^= BEGGJMADLDC.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DKBEBAFGIMB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (IBNGMANAFFF != FAGMGGJEEDO.IBNGMANAFFF)
				{
					return false;
				}
				if (!object.Equals(BEGGJMADLDC, FAGMGGJEEDO.BEGGJMADLDC))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DKBEBAFGIMB(DKBEBAFGIMB FAGMGGJEEDO)
				: this()
			{
				KFFMFAAPMEB = FAGMGGJEEDO.KFFMFAAPMEB;
				CKOGDKBLCGM = ((FAGMGGJEEDO.CKOGDKBLCGM != null) ? FAGMGGJEEDO.CKOGDKBLCGM.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DKBEBAFGIMB);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (IBNGMANAFFF != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt64(IBNGMANAFFF);
				}
				if (CKOGDKBLCGM != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(BEGGJMADLDC);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DKBEBAFGIMB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.IBNGMANAFFF != 0L)
				{
					IBNGMANAFFF = FAGMGGJEEDO.IBNGMANAFFF;
				}
				if (FAGMGGJEEDO.CKOGDKBLCGM != null)
				{
					if (CKOGDKBLCGM == null)
					{
						BEGGJMADLDC = new BNDOBNBJFBP();
					}
					BEGGJMADLDC.MergeFrom(FAGMGGJEEDO.BEGGJMADLDC);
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
			public int CalculateSize()
			{
				int num = 0;
				if (IBNGMANAFFF != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(IBNGMANAFFF);
				}
				if (CKOGDKBLCGM != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BEGGJMADLDC);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DKBEBAFGIMB Clone()
			{
				return new DKBEBAFGIMB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}

		public sealed class AOJOEDGMOKI : IMessage<AOJOEDGMOKI>, IMessage, IEquatable<AOJOEDGMOKI>, IDeepCloneable<AOJOEDGMOKI>, IBufferMessage
		{
			private static readonly MessageParser<AOJOEDGMOKI> MMNJJHHIGGP = new MessageParser<AOJOEDGMOKI>(() => new AOJOEDGMOKI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CJKNAADOOHC = 1;

			private uint MEOKILPIJBK;

			public const int AGNPGPHKLIE = 2;

			private static readonly MapField<uint, uint>.Codec PEACOKGJPPJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

			private readonly MapField<uint, uint> IMBJECEMFPI = new MapField<uint, uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<AOJOEDGMOKI> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JMHJIGNADOP.AJBGJDMNCDO.NestedTypes.get_Item(9);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public MapField<uint, uint> OLDCFFCHHMK => IMBJECEMFPI;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as AOJOEDGMOKI);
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
				num += IMBJECEMFPI.CalculateSize(PEACOKGJPPJ);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AOJOEDGMOKI()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AOJOEDGMOKI(AOJOEDGMOKI FAGMGGJEEDO)
				: this()
			{
				MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
				IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (ACIBPBNJPFD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
				}
				IMBJECEMFPI.WriteTo(ref PIDKCNDGKEF, PEACOKGJPPJ);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(AOJOEDGMOKI FAGMGGJEEDO)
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
				if (!OLDCFFCHHMK.Equals(FAGMGGJEEDO.OLDCFFCHHMK))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AOJOEDGMOKI Clone()
			{
				return new AOJOEDGMOKI(this);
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
				if (ACIBPBNJPFD != 0)
				{
					num ^= ACIBPBNJPFD.GetHashCode();
				}
				num ^= OLDCFFCHHMK.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(AOJOEDGMOKI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
					{
						ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
					}
					IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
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
						ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						IMBJECEMFPI.AddEntriesFrom(ref NJLELAOLJLP, PEACOKGJPPJ);
						break;
					}
				}
			}
		}

		public sealed class CDFDDKLGBAK : IMessage<CDFDDKLGBAK>, IMessage, IEquatable<CDFDDKLGBAK>, IDeepCloneable<CDFDDKLGBAK>, IBufferMessage
		{
			private static readonly MessageParser<CDFDDKLGBAK> MMNJJHHIGGP = new MessageParser<CDFDDKLGBAK>(() => new CDFDDKLGBAK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CJKNAADOOHC = 1;

			private uint MEOKILPIJBK;

			public const int AGNPGPHKLIE = 2;

			private static readonly FieldCodec<BMJKLEPDHBI> KOHFONKEJBK = FieldCodec.ForMessage(18u, BMJKLEPDHBI.IDHIIDONIOL);

			private readonly RepeatedField<BMJKLEPDHBI> IMBJECEMFPI = new RepeatedField<BMJKLEPDHBI>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<CDFDDKLGBAK> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JMHJIGNADOP.AJBGJDMNCDO.NestedTypes.get_Item(10);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<BMJKLEPDHBI> OLDCFFCHHMK => IMBJECEMFPI;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CDFDDKLGBAK Clone()
			{
				return new CDFDDKLGBAK(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (ACIBPBNJPFD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
				}
				num += IMBJECEMFPI.CalculateSize(KOHFONKEJBK);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CDFDDKLGBAK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
					{
						ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
					}
					IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CDFDDKLGBAK(CDFDDKLGBAK FAGMGGJEEDO)
				: this()
			{
				MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
				IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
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
			public bool Equals(CDFDDKLGBAK FAGMGGJEEDO)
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
				if (!IMBJECEMFPI.Equals(FAGMGGJEEDO.IMBJECEMFPI))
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
						IMBJECEMFPI.AddEntriesFrom(ref NJLELAOLJLP, KOHFONKEJBK);
						break;
					}
				}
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
				IMBJECEMFPI.WriteTo(ref PIDKCNDGKEF, KOHFONKEJBK);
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
				if (ACIBPBNJPFD != 0)
				{
					num ^= ACIBPBNJPFD.GetHashCode();
				}
				num ^= IMBJECEMFPI.GetHashCode();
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
				return Equals(FAGMGGJEEDO as CDFDDKLGBAK);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CDFDDKLGBAK()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}
	}

	private static readonly MessageParser<JMHJIGNADOP> MMNJJHHIGGP = new MessageParser<JMHJIGNADOP>(() => new JMHJIGNADOP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OCKGNFDNJHP = 1;

	private uint KMEPBMOJCCM;

	public const int AGELHGOBGLE = 2;

	public const int EGPMJIECIOF = 3;

	public const int KGLEGDKCDFD = 4;

	public const int OPCPEMCECJK = 5;

	public const int BHODGNOBLDF = 6;

	public const int POELHLBBKCF = 7;

	public const int LCJHADMHILO = 8;

	public const int IBIKLAENNGE = 9;

	public const int EJDNDLLNOPF = 10;

	public const int ADFELALNMBH = 11;

	public const int CNAOBJGNPAN = 12;

	public const int ICIPJMJEOKI = 13;

	public const int ININKCNIOML = 14;

	public const int FNPFOCHCLHL = 15;

	public const int HPNPGIMAHNC = 16;

	public const int IDFIOAMIDCD = 17;

	public const int MHDBILPEMJE = 18;

	public const int EKOEDGMHKOO = 19;

	public const int GMDCEFHFOFC = 20;

	public const int NIDBFGKJEAA = 21;

	public const int AFNPFEGGFAM = 22;

	public const int PAMKHGAFIHO = 23;

	public const int AKJAJNDNPLI = 24;

	public const int EJOBEICDCBL = 25;

	public const int DKEGNMBPDLP = 26;

	public const int EJKMFKDHLFN = 27;

	private object ADCPJPLDBEE;

	private GFMHDBBAGMO FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JMHJIGNADOP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(40);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public FGKDCDDGFPB.JIOIFEKFMOM GKELJHHJBNI
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.SetLeader)
			{
				return null;
			}
			return (FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.SetLeader : GFMHDBBAGMO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGKDCDDGFPB.CGLEEDFGBIK DCKOBNKKBMK
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.UseItem)
			{
				return null;
			}
			return (FGKDCDDGFPB.CGLEEDFGBIK)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.UseItem : GFMHDBBAGMO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGKDCDDGFPB.NJPKMOCFDOH BBGNPLHACDB
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.Interact)
			{
				return null;
			}
			return (FGKDCDDGFPB.NJPKMOCFDOH)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.Interact : GFMHDBBAGMO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGKDCDDGFPB.ICMJFEEAAKK GBNDMKJBCKO
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.ExchangeItem)
			{
				return null;
			}
			return (FGKDCDDGFPB.ICMJFEEAAKK)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.ExchangeItem : GFMHDBBAGMO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGKDCDDGFPB.HNEFBKJLFOI EIDDONDBINN
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.DropItem)
			{
				return null;
			}
			return (FGKDCDDGFPB.HNEFBKJLFOI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.DropItem : GFMHDBBAGMO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OFCJGCLBHCF
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.ReceiveQuest)
			{
				return 0u;
			}
			return (uint)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = GFMHDBBAGMO.ReceiveQuest;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HJLODMHFGIA
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.FinishQuest)
			{
				return 0u;
			}
			return (uint)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = GFMHDBBAGMO.FinishQuest;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGKDCDDGFPB.JIOIFEKFMOM EOCKBMNCOPA
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.UpdateQuest)
			{
				return null;
			}
			return (FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.UpdateQuest : GFMHDBBAGMO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OKIGDJPMENJ LPMBHAJLHEI
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.TpsSyncFrame)
			{
				return null;
			}
			return (OKIGDJPMENJ)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.TpsSyncFrame : GFMHDBBAGMO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FGKDCDDGFPB.PDNOENDGIHF DCAMEHGDALP
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.SetBagLock)
			{
				return null;
			}
			return (FGKDCDDGFPB.PDNOENDGIHF)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.SetBagLock : GFMHDBBAGMO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFMMEHCMHPB CNNAJNOGBDJ
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.SortBag)
			{
				return null;
			}
			return (MFMMEHCMHPB)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.SortBag : GFMHDBBAGMO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGKDCDDGFPB.JIOIFEKFMOM LCMAJCGBNMO
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.FillBullet)
			{
				return null;
			}
			return (FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.FillBullet : GFMHDBBAGMO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGKDCDDGFPB.JIOIFEKFMOM KOOLFDOAGND
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.FinishPoiEvent)
			{
				return null;
			}
			return (FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.FinishPoiEvent : GFMHDBBAGMO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGKDCDDGFPB.NBFEJFFOKLM IIBLDDCKLAF
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.MultiExchangeItem)
			{
				return null;
			}
			return (FGKDCDDGFPB.NBFEJFFOKLM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.MultiExchangeItem : GFMHDBBAGMO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGKDCDDGFPB.JIOIFEKFMOM ONBFFBPCMEJ
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.ChangeFillBullet)
			{
				return null;
			}
			return (FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.ChangeFillBullet : GFMHDBBAGMO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGKDCDDGFPB.JIOIFEKFMOM MAFHBPGHNOE
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.NpcDialog)
			{
				return null;
			}
			return (FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.NpcDialog : GFMHDBBAGMO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGKDCDDGFPB.JIOIFEKFMOM IMMHCFCPLEN
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.OpenStore)
			{
				return null;
			}
			return (FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.OpenStore : GFMHDBBAGMO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGKDCDDGFPB.AOJOEDGMOKI HIBNMMLJGAM
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.StoreBuy)
			{
				return null;
			}
			return (FGKDCDDGFPB.AOJOEDGMOKI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.StoreBuy : GFMHDBBAGMO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FGKDCDDGFPB.CDFDDKLGBAK BMIEDKGODCJ
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.StoreSell)
			{
				return null;
			}
			return (FGKDCDDGFPB.CDFDDKLGBAK)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.StoreSell : GFMHDBBAGMO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGKDCDDGFPB.JIOIFEKFMOM BJMPIBMLOCE
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.StoreRefresh)
			{
				return null;
			}
			return (FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.StoreRefresh : GFMHDBBAGMO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FGKDCDDGFPB.JIOIFEKFMOM MAEKOOAJCCK
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.FinishStage)
			{
				return null;
			}
			return (FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.FinishStage : GFMHDBBAGMO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FGKDCDDGFPB.JIOIFEKFMOM AOECCINBPJE
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.Aim)
			{
				return null;
			}
			return (FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.Aim : GFMHDBBAGMO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FGKDCDDGFPB.JIOIFEKFMOM JFNAHAEDMLN
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.StartTimeFreeze)
			{
				return null;
			}
			return (FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.StartTimeFreeze : GFMHDBBAGMO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGKDCDDGFPB.JIOIFEKFMOM EAGAPJDNMJF
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.StopTimeFreeze)
			{
				return null;
			}
			return (FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.StopTimeFreeze : GFMHDBBAGMO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MFMMEHCMHPB ENAKNOHBLAH
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.Unstuck)
			{
				return null;
			}
			return (MFMMEHCMHPB)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.Unstuck : GFMHDBBAGMO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGKDCDDGFPB.JIOIFEKFMOM CCEIDPCNPDA
	{
		get
		{
			if (FMJKOJJGBMA != GFMHDBBAGMO.UnlockRegionId)
			{
				return null;
			}
			return (FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? GFMHDBBAGMO.UnlockRegionId : GFMHDBBAGMO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GFMHDBBAGMO OCBKOKIHDOB => FMJKOJJGBMA;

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
			case 18u:
			{
				FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM2 = new FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == GFMHDBBAGMO.SetLeader)
				{
					jIOIFEKFMOM2.MergeFrom(GKELJHHJBNI);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM2);
				GKELJHHJBNI = jIOIFEKFMOM2;
				break;
			}
			case 26u:
			{
				FGKDCDDGFPB.CGLEEDFGBIK cGLEEDFGBIK = new FGKDCDDGFPB.CGLEEDFGBIK();
				if (FMJKOJJGBMA == GFMHDBBAGMO.UseItem)
				{
					cGLEEDFGBIK.MergeFrom(DCKOBNKKBMK);
				}
				NJLELAOLJLP.ReadMessage(cGLEEDFGBIK);
				DCKOBNKKBMK = cGLEEDFGBIK;
				break;
			}
			case 34u:
			{
				FGKDCDDGFPB.NJPKMOCFDOH nJPKMOCFDOH = new FGKDCDDGFPB.NJPKMOCFDOH();
				if (FMJKOJJGBMA == GFMHDBBAGMO.Interact)
				{
					nJPKMOCFDOH.MergeFrom(BBGNPLHACDB);
				}
				NJLELAOLJLP.ReadMessage(nJPKMOCFDOH);
				BBGNPLHACDB = nJPKMOCFDOH;
				break;
			}
			case 42u:
			{
				FGKDCDDGFPB.ICMJFEEAAKK iCMJFEEAAKK = new FGKDCDDGFPB.ICMJFEEAAKK();
				if (FMJKOJJGBMA == GFMHDBBAGMO.ExchangeItem)
				{
					iCMJFEEAAKK.MergeFrom(GBNDMKJBCKO);
				}
				NJLELAOLJLP.ReadMessage(iCMJFEEAAKK);
				GBNDMKJBCKO = iCMJFEEAAKK;
				break;
			}
			case 50u:
			{
				FGKDCDDGFPB.HNEFBKJLFOI hNEFBKJLFOI = new FGKDCDDGFPB.HNEFBKJLFOI();
				if (FMJKOJJGBMA == GFMHDBBAGMO.DropItem)
				{
					hNEFBKJLFOI.MergeFrom(EIDDONDBINN);
				}
				NJLELAOLJLP.ReadMessage(hNEFBKJLFOI);
				EIDDONDBINN = hNEFBKJLFOI;
				break;
			}
			case 56u:
				OFCJGCLBHCF = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				HJLODMHFGIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
			{
				FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM11 = new FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == GFMHDBBAGMO.UpdateQuest)
				{
					jIOIFEKFMOM11.MergeFrom(EOCKBMNCOPA);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM11);
				EOCKBMNCOPA = jIOIFEKFMOM11;
				break;
			}
			case 82u:
			{
				OKIGDJPMENJ oKIGDJPMENJ = new OKIGDJPMENJ();
				if (FMJKOJJGBMA == GFMHDBBAGMO.TpsSyncFrame)
				{
					oKIGDJPMENJ.MergeFrom(LPMBHAJLHEI);
				}
				NJLELAOLJLP.ReadMessage(oKIGDJPMENJ);
				LPMBHAJLHEI = oKIGDJPMENJ;
				break;
			}
			case 90u:
			{
				FGKDCDDGFPB.PDNOENDGIHF pDNOENDGIHF = new FGKDCDDGFPB.PDNOENDGIHF();
				if (FMJKOJJGBMA == GFMHDBBAGMO.SetBagLock)
				{
					pDNOENDGIHF.MergeFrom(DCAMEHGDALP);
				}
				NJLELAOLJLP.ReadMessage(pDNOENDGIHF);
				DCAMEHGDALP = pDNOENDGIHF;
				break;
			}
			case 98u:
			{
				MFMMEHCMHPB mFMMEHCMHPB2 = new MFMMEHCMHPB();
				if (FMJKOJJGBMA == GFMHDBBAGMO.SortBag)
				{
					mFMMEHCMHPB2.MergeFrom(CNNAJNOGBDJ);
				}
				NJLELAOLJLP.ReadMessage(mFMMEHCMHPB2);
				CNNAJNOGBDJ = mFMMEHCMHPB2;
				break;
			}
			case 106u:
			{
				FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM12 = new FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == GFMHDBBAGMO.FillBullet)
				{
					jIOIFEKFMOM12.MergeFrom(LCMAJCGBNMO);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM12);
				LCMAJCGBNMO = jIOIFEKFMOM12;
				break;
			}
			case 114u:
			{
				FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM9 = new FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == GFMHDBBAGMO.FinishPoiEvent)
				{
					jIOIFEKFMOM9.MergeFrom(KOOLFDOAGND);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM9);
				KOOLFDOAGND = jIOIFEKFMOM9;
				break;
			}
			case 122u:
			{
				FGKDCDDGFPB.NBFEJFFOKLM nBFEJFFOKLM = new FGKDCDDGFPB.NBFEJFFOKLM();
				if (FMJKOJJGBMA == GFMHDBBAGMO.MultiExchangeItem)
				{
					nBFEJFFOKLM.MergeFrom(IIBLDDCKLAF);
				}
				NJLELAOLJLP.ReadMessage(nBFEJFFOKLM);
				IIBLDDCKLAF = nBFEJFFOKLM;
				break;
			}
			case 130u:
			{
				FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM5 = new FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == GFMHDBBAGMO.ChangeFillBullet)
				{
					jIOIFEKFMOM5.MergeFrom(ONBFFBPCMEJ);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM5);
				ONBFFBPCMEJ = jIOIFEKFMOM5;
				break;
			}
			case 138u:
			{
				FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM3 = new FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == GFMHDBBAGMO.NpcDialog)
				{
					jIOIFEKFMOM3.MergeFrom(MAFHBPGHNOE);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM3);
				MAFHBPGHNOE = jIOIFEKFMOM3;
				break;
			}
			case 146u:
			{
				FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM13 = new FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == GFMHDBBAGMO.OpenStore)
				{
					jIOIFEKFMOM13.MergeFrom(IMMHCFCPLEN);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM13);
				IMMHCFCPLEN = jIOIFEKFMOM13;
				break;
			}
			case 154u:
			{
				FGKDCDDGFPB.AOJOEDGMOKI aOJOEDGMOKI = new FGKDCDDGFPB.AOJOEDGMOKI();
				if (FMJKOJJGBMA == GFMHDBBAGMO.StoreBuy)
				{
					aOJOEDGMOKI.MergeFrom(HIBNMMLJGAM);
				}
				NJLELAOLJLP.ReadMessage(aOJOEDGMOKI);
				HIBNMMLJGAM = aOJOEDGMOKI;
				break;
			}
			case 162u:
			{
				FGKDCDDGFPB.CDFDDKLGBAK cDFDDKLGBAK = new FGKDCDDGFPB.CDFDDKLGBAK();
				if (FMJKOJJGBMA == GFMHDBBAGMO.StoreSell)
				{
					cDFDDKLGBAK.MergeFrom(BMIEDKGODCJ);
				}
				NJLELAOLJLP.ReadMessage(cDFDDKLGBAK);
				BMIEDKGODCJ = cDFDDKLGBAK;
				break;
			}
			case 170u:
			{
				FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM10 = new FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == GFMHDBBAGMO.StoreRefresh)
				{
					jIOIFEKFMOM10.MergeFrom(BJMPIBMLOCE);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM10);
				BJMPIBMLOCE = jIOIFEKFMOM10;
				break;
			}
			case 178u:
			{
				FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM8 = new FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == GFMHDBBAGMO.FinishStage)
				{
					jIOIFEKFMOM8.MergeFrom(MAEKOOAJCCK);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM8);
				MAEKOOAJCCK = jIOIFEKFMOM8;
				break;
			}
			case 186u:
			{
				FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM7 = new FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == GFMHDBBAGMO.Aim)
				{
					jIOIFEKFMOM7.MergeFrom(AOECCINBPJE);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM7);
				AOECCINBPJE = jIOIFEKFMOM7;
				break;
			}
			case 194u:
			{
				FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM6 = new FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == GFMHDBBAGMO.StartTimeFreeze)
				{
					jIOIFEKFMOM6.MergeFrom(JFNAHAEDMLN);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM6);
				JFNAHAEDMLN = jIOIFEKFMOM6;
				break;
			}
			case 202u:
			{
				FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM4 = new FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == GFMHDBBAGMO.StopTimeFreeze)
				{
					jIOIFEKFMOM4.MergeFrom(EAGAPJDNMJF);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM4);
				EAGAPJDNMJF = jIOIFEKFMOM4;
				break;
			}
			case 210u:
			{
				MFMMEHCMHPB mFMMEHCMHPB = new MFMMEHCMHPB();
				if (FMJKOJJGBMA == GFMHDBBAGMO.Unstuck)
				{
					mFMMEHCMHPB.MergeFrom(ENAKNOHBLAH);
				}
				NJLELAOLJLP.ReadMessage(mFMMEHCMHPB);
				ENAKNOHBLAH = mFMMEHCMHPB;
				break;
			}
			case 218u:
			{
				FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM = new FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == GFMHDBBAGMO.UnlockRegionId)
				{
					jIOIFEKFMOM.MergeFrom(CCEIDPCNPDA);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM);
				CCEIDPCNPDA = jIOIFEKFMOM;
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
		if (JGHOMMNALCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JGHOMMNALCB);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.SetLeader)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GKELJHHJBNI);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.UseItem)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DCKOBNKKBMK);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.Interact)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BBGNPLHACDB);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.ExchangeItem)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GBNDMKJBCKO);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.DropItem)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EIDDONDBINN);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.ReceiveQuest)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OFCJGCLBHCF);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.FinishQuest)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJLODMHFGIA);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.UpdateQuest)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EOCKBMNCOPA);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.TpsSyncFrame)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LPMBHAJLHEI);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.SetBagLock)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DCAMEHGDALP);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.SortBag)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CNNAJNOGBDJ);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.FillBullet)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LCMAJCGBNMO);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.FinishPoiEvent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KOOLFDOAGND);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.MultiExchangeItem)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IIBLDDCKLAF);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.ChangeFillBullet)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ONBFFBPCMEJ);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.NpcDialog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MAFHBPGHNOE);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.OpenStore)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IMMHCFCPLEN);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.StoreBuy)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HIBNMMLJGAM);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.StoreSell)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BMIEDKGODCJ);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.StoreRefresh)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BJMPIBMLOCE);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.FinishStage)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MAEKOOAJCCK);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.Aim)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AOECCINBPJE);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.StartTimeFreeze)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JFNAHAEDMLN);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.StopTimeFreeze)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EAGAPJDNMJF);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.Unstuck)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ENAKNOHBLAH);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.UnlockRegionId)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CCEIDPCNPDA);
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
		if (JGHOMMNALCB != 0)
		{
			num ^= JGHOMMNALCB.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.SetLeader)
		{
			num ^= GKELJHHJBNI.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.UseItem)
		{
			num ^= DCKOBNKKBMK.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.Interact)
		{
			num ^= BBGNPLHACDB.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.ExchangeItem)
		{
			num ^= GBNDMKJBCKO.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.DropItem)
		{
			num ^= EIDDONDBINN.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.ReceiveQuest)
		{
			num ^= OFCJGCLBHCF.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.FinishQuest)
		{
			num ^= HJLODMHFGIA.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.UpdateQuest)
		{
			num ^= EOCKBMNCOPA.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.TpsSyncFrame)
		{
			num ^= LPMBHAJLHEI.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.SetBagLock)
		{
			num ^= DCAMEHGDALP.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.SortBag)
		{
			num ^= CNNAJNOGBDJ.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.FillBullet)
		{
			num ^= LCMAJCGBNMO.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.FinishPoiEvent)
		{
			num ^= KOOLFDOAGND.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.MultiExchangeItem)
		{
			num ^= IIBLDDCKLAF.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.ChangeFillBullet)
		{
			num ^= ONBFFBPCMEJ.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.NpcDialog)
		{
			num ^= MAFHBPGHNOE.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.OpenStore)
		{
			num ^= IMMHCFCPLEN.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.StoreBuy)
		{
			num ^= HIBNMMLJGAM.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.StoreSell)
		{
			num ^= BMIEDKGODCJ.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.StoreRefresh)
		{
			num ^= BJMPIBMLOCE.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.FinishStage)
		{
			num ^= MAEKOOAJCCK.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.Aim)
		{
			num ^= AOECCINBPJE.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.StartTimeFreeze)
		{
			num ^= JFNAHAEDMLN.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.StopTimeFreeze)
		{
			num ^= EAGAPJDNMJF.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.Unstuck)
		{
			num ^= ENAKNOHBLAH.GetHashCode();
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.UnlockRegionId)
		{
			num ^= CCEIDPCNPDA.GetHashCode();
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = GFMHDBBAGMO.None;
		ADCPJPLDBEE = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JMHJIGNADOP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JGHOMMNALCB != 0)
		{
			JGHOMMNALCB = FAGMGGJEEDO.JGHOMMNALCB;
		}
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case GFMHDBBAGMO.SetLeader:
			if (GKELJHHJBNI == null)
			{
				GKELJHHJBNI = new FGKDCDDGFPB.JIOIFEKFMOM();
			}
			GKELJHHJBNI.MergeFrom(FAGMGGJEEDO.GKELJHHJBNI);
			break;
		case GFMHDBBAGMO.UseItem:
			if (DCKOBNKKBMK == null)
			{
				DCKOBNKKBMK = new FGKDCDDGFPB.CGLEEDFGBIK();
			}
			DCKOBNKKBMK.MergeFrom(FAGMGGJEEDO.DCKOBNKKBMK);
			break;
		case GFMHDBBAGMO.Interact:
			if (BBGNPLHACDB == null)
			{
				BBGNPLHACDB = new FGKDCDDGFPB.NJPKMOCFDOH();
			}
			BBGNPLHACDB.MergeFrom(FAGMGGJEEDO.BBGNPLHACDB);
			break;
		case GFMHDBBAGMO.ExchangeItem:
			if (GBNDMKJBCKO == null)
			{
				GBNDMKJBCKO = new FGKDCDDGFPB.ICMJFEEAAKK();
			}
			GBNDMKJBCKO.MergeFrom(FAGMGGJEEDO.GBNDMKJBCKO);
			break;
		case GFMHDBBAGMO.DropItem:
			if (EIDDONDBINN == null)
			{
				EIDDONDBINN = new FGKDCDDGFPB.HNEFBKJLFOI();
			}
			EIDDONDBINN.MergeFrom(FAGMGGJEEDO.EIDDONDBINN);
			break;
		case GFMHDBBAGMO.ReceiveQuest:
			OFCJGCLBHCF = FAGMGGJEEDO.OFCJGCLBHCF;
			break;
		case GFMHDBBAGMO.FinishQuest:
			HJLODMHFGIA = FAGMGGJEEDO.HJLODMHFGIA;
			break;
		case GFMHDBBAGMO.UpdateQuest:
			if (EOCKBMNCOPA == null)
			{
				EOCKBMNCOPA = new FGKDCDDGFPB.JIOIFEKFMOM();
			}
			EOCKBMNCOPA.MergeFrom(FAGMGGJEEDO.EOCKBMNCOPA);
			break;
		case GFMHDBBAGMO.TpsSyncFrame:
			if (LPMBHAJLHEI == null)
			{
				LPMBHAJLHEI = new OKIGDJPMENJ();
			}
			LPMBHAJLHEI.MergeFrom(FAGMGGJEEDO.LPMBHAJLHEI);
			break;
		case GFMHDBBAGMO.SetBagLock:
			if (DCAMEHGDALP == null)
			{
				DCAMEHGDALP = new FGKDCDDGFPB.PDNOENDGIHF();
			}
			DCAMEHGDALP.MergeFrom(FAGMGGJEEDO.DCAMEHGDALP);
			break;
		case GFMHDBBAGMO.SortBag:
			if (CNNAJNOGBDJ == null)
			{
				CNNAJNOGBDJ = new MFMMEHCMHPB();
			}
			CNNAJNOGBDJ.MergeFrom(FAGMGGJEEDO.CNNAJNOGBDJ);
			break;
		case GFMHDBBAGMO.FillBullet:
			if (LCMAJCGBNMO == null)
			{
				LCMAJCGBNMO = new FGKDCDDGFPB.JIOIFEKFMOM();
			}
			LCMAJCGBNMO.MergeFrom(FAGMGGJEEDO.LCMAJCGBNMO);
			break;
		case GFMHDBBAGMO.FinishPoiEvent:
			if (KOOLFDOAGND == null)
			{
				KOOLFDOAGND = new FGKDCDDGFPB.JIOIFEKFMOM();
			}
			KOOLFDOAGND.MergeFrom(FAGMGGJEEDO.KOOLFDOAGND);
			break;
		case GFMHDBBAGMO.MultiExchangeItem:
			if (IIBLDDCKLAF == null)
			{
				IIBLDDCKLAF = new FGKDCDDGFPB.NBFEJFFOKLM();
			}
			IIBLDDCKLAF.MergeFrom(FAGMGGJEEDO.IIBLDDCKLAF);
			break;
		case GFMHDBBAGMO.ChangeFillBullet:
			if (ONBFFBPCMEJ == null)
			{
				ONBFFBPCMEJ = new FGKDCDDGFPB.JIOIFEKFMOM();
			}
			ONBFFBPCMEJ.MergeFrom(FAGMGGJEEDO.ONBFFBPCMEJ);
			break;
		case GFMHDBBAGMO.NpcDialog:
			if (MAFHBPGHNOE == null)
			{
				MAFHBPGHNOE = new FGKDCDDGFPB.JIOIFEKFMOM();
			}
			MAFHBPGHNOE.MergeFrom(FAGMGGJEEDO.MAFHBPGHNOE);
			break;
		case GFMHDBBAGMO.OpenStore:
			if (IMMHCFCPLEN == null)
			{
				IMMHCFCPLEN = new FGKDCDDGFPB.JIOIFEKFMOM();
			}
			IMMHCFCPLEN.MergeFrom(FAGMGGJEEDO.IMMHCFCPLEN);
			break;
		case GFMHDBBAGMO.StoreBuy:
			if (HIBNMMLJGAM == null)
			{
				HIBNMMLJGAM = new FGKDCDDGFPB.AOJOEDGMOKI();
			}
			HIBNMMLJGAM.MergeFrom(FAGMGGJEEDO.HIBNMMLJGAM);
			break;
		case GFMHDBBAGMO.StoreSell:
			if (BMIEDKGODCJ == null)
			{
				BMIEDKGODCJ = new FGKDCDDGFPB.CDFDDKLGBAK();
			}
			BMIEDKGODCJ.MergeFrom(FAGMGGJEEDO.BMIEDKGODCJ);
			break;
		case GFMHDBBAGMO.StoreRefresh:
			if (BJMPIBMLOCE == null)
			{
				BJMPIBMLOCE = new FGKDCDDGFPB.JIOIFEKFMOM();
			}
			BJMPIBMLOCE.MergeFrom(FAGMGGJEEDO.BJMPIBMLOCE);
			break;
		case GFMHDBBAGMO.FinishStage:
			if (MAEKOOAJCCK == null)
			{
				MAEKOOAJCCK = new FGKDCDDGFPB.JIOIFEKFMOM();
			}
			MAEKOOAJCCK.MergeFrom(FAGMGGJEEDO.MAEKOOAJCCK);
			break;
		case GFMHDBBAGMO.Aim:
			if (AOECCINBPJE == null)
			{
				AOECCINBPJE = new FGKDCDDGFPB.JIOIFEKFMOM();
			}
			AOECCINBPJE.MergeFrom(FAGMGGJEEDO.AOECCINBPJE);
			break;
		case GFMHDBBAGMO.StartTimeFreeze:
			if (JFNAHAEDMLN == null)
			{
				JFNAHAEDMLN = new FGKDCDDGFPB.JIOIFEKFMOM();
			}
			JFNAHAEDMLN.MergeFrom(FAGMGGJEEDO.JFNAHAEDMLN);
			break;
		case GFMHDBBAGMO.StopTimeFreeze:
			if (EAGAPJDNMJF == null)
			{
				EAGAPJDNMJF = new FGKDCDDGFPB.JIOIFEKFMOM();
			}
			EAGAPJDNMJF.MergeFrom(FAGMGGJEEDO.EAGAPJDNMJF);
			break;
		case GFMHDBBAGMO.Unstuck:
			if (ENAKNOHBLAH == null)
			{
				ENAKNOHBLAH = new MFMMEHCMHPB();
			}
			ENAKNOHBLAH.MergeFrom(FAGMGGJEEDO.ENAKNOHBLAH);
			break;
		case GFMHDBBAGMO.UnlockRegionId:
			if (CCEIDPCNPDA == null)
			{
				CCEIDPCNPDA = new FGKDCDDGFPB.JIOIFEKFMOM();
			}
			CCEIDPCNPDA.MergeFrom(FAGMGGJEEDO.CCEIDPCNPDA);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMHJIGNADOP()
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
		return Equals(FAGMGGJEEDO as JMHJIGNADOP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JMHJIGNADOP FAGMGGJEEDO)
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
		if (!object.Equals(GKELJHHJBNI, FAGMGGJEEDO.GKELJHHJBNI))
		{
			return false;
		}
		if (!object.Equals(DCKOBNKKBMK, FAGMGGJEEDO.DCKOBNKKBMK))
		{
			return false;
		}
		if (!object.Equals(BBGNPLHACDB, FAGMGGJEEDO.BBGNPLHACDB))
		{
			return false;
		}
		if (!object.Equals(GBNDMKJBCKO, FAGMGGJEEDO.GBNDMKJBCKO))
		{
			return false;
		}
		if (!object.Equals(EIDDONDBINN, FAGMGGJEEDO.EIDDONDBINN))
		{
			return false;
		}
		if (OFCJGCLBHCF != FAGMGGJEEDO.OFCJGCLBHCF)
		{
			return false;
		}
		if (HJLODMHFGIA != FAGMGGJEEDO.HJLODMHFGIA)
		{
			return false;
		}
		if (!object.Equals(EOCKBMNCOPA, FAGMGGJEEDO.EOCKBMNCOPA))
		{
			return false;
		}
		if (!object.Equals(LPMBHAJLHEI, FAGMGGJEEDO.LPMBHAJLHEI))
		{
			return false;
		}
		if (!object.Equals(DCAMEHGDALP, FAGMGGJEEDO.DCAMEHGDALP))
		{
			return false;
		}
		if (!object.Equals(CNNAJNOGBDJ, FAGMGGJEEDO.CNNAJNOGBDJ))
		{
			return false;
		}
		if (!object.Equals(LCMAJCGBNMO, FAGMGGJEEDO.LCMAJCGBNMO))
		{
			return false;
		}
		if (!object.Equals(KOOLFDOAGND, FAGMGGJEEDO.KOOLFDOAGND))
		{
			return false;
		}
		if (!object.Equals(IIBLDDCKLAF, FAGMGGJEEDO.IIBLDDCKLAF))
		{
			return false;
		}
		if (!object.Equals(ONBFFBPCMEJ, FAGMGGJEEDO.ONBFFBPCMEJ))
		{
			return false;
		}
		if (!object.Equals(MAFHBPGHNOE, FAGMGGJEEDO.MAFHBPGHNOE))
		{
			return false;
		}
		if (!object.Equals(IMMHCFCPLEN, FAGMGGJEEDO.IMMHCFCPLEN))
		{
			return false;
		}
		if (!object.Equals(HIBNMMLJGAM, FAGMGGJEEDO.HIBNMMLJGAM))
		{
			return false;
		}
		if (!object.Equals(BMIEDKGODCJ, FAGMGGJEEDO.BMIEDKGODCJ))
		{
			return false;
		}
		if (!object.Equals(BJMPIBMLOCE, FAGMGGJEEDO.BJMPIBMLOCE))
		{
			return false;
		}
		if (!object.Equals(MAEKOOAJCCK, FAGMGGJEEDO.MAEKOOAJCCK))
		{
			return false;
		}
		if (!object.Equals(AOECCINBPJE, FAGMGGJEEDO.AOECCINBPJE))
		{
			return false;
		}
		if (!object.Equals(JFNAHAEDMLN, FAGMGGJEEDO.JFNAHAEDMLN))
		{
			return false;
		}
		if (!object.Equals(EAGAPJDNMJF, FAGMGGJEEDO.EAGAPJDNMJF))
		{
			return false;
		}
		if (!object.Equals(ENAKNOHBLAH, FAGMGGJEEDO.ENAKNOHBLAH))
		{
			return false;
		}
		if (!object.Equals(CCEIDPCNPDA, FAGMGGJEEDO.CCEIDPCNPDA))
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JGHOMMNALCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JGHOMMNALCB);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.SetLeader)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GKELJHHJBNI);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.UseItem)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DCKOBNKKBMK);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.Interact)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(BBGNPLHACDB);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.ExchangeItem)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(GBNDMKJBCKO);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.DropItem)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(EIDDONDBINN);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.ReceiveQuest)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OFCJGCLBHCF);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.FinishQuest)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HJLODMHFGIA);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.UpdateQuest)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(EOCKBMNCOPA);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.TpsSyncFrame)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(LPMBHAJLHEI);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.SetBagLock)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(DCAMEHGDALP);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.SortBag)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(CNNAJNOGBDJ);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.FillBullet)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(LCMAJCGBNMO);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.FinishPoiEvent)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(KOOLFDOAGND);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.MultiExchangeItem)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(IIBLDDCKLAF);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.ChangeFillBullet)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteMessage(ONBFFBPCMEJ);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.NpcDialog)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteMessage(MAFHBPGHNOE);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.OpenStore)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteMessage(IMMHCFCPLEN);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.StoreBuy)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteMessage(HIBNMMLJGAM);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.StoreSell)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteMessage(BMIEDKGODCJ);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.StoreRefresh)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteMessage(BJMPIBMLOCE);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.FinishStage)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteMessage(MAEKOOAJCCK);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.Aim)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteMessage(AOECCINBPJE);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.StartTimeFreeze)
		{
			PIDKCNDGKEF.WriteRawTag(194, 1);
			PIDKCNDGKEF.WriteMessage(JFNAHAEDMLN);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.StopTimeFreeze)
		{
			PIDKCNDGKEF.WriteRawTag(202, 1);
			PIDKCNDGKEF.WriteMessage(EAGAPJDNMJF);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.Unstuck)
		{
			PIDKCNDGKEF.WriteRawTag(210, 1);
			PIDKCNDGKEF.WriteMessage(ENAKNOHBLAH);
		}
		if (FMJKOJJGBMA == GFMHDBBAGMO.UnlockRegionId)
		{
			PIDKCNDGKEF.WriteRawTag(218, 1);
			PIDKCNDGKEF.WriteMessage(CCEIDPCNPDA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMHJIGNADOP(JMHJIGNADOP FAGMGGJEEDO)
		: this()
	{
		KMEPBMOJCCM = FAGMGGJEEDO.KMEPBMOJCCM;
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case GFMHDBBAGMO.SetLeader:
			GKELJHHJBNI = FAGMGGJEEDO.GKELJHHJBNI.Clone();
			break;
		case GFMHDBBAGMO.UseItem:
			DCKOBNKKBMK = FAGMGGJEEDO.DCKOBNKKBMK.Clone();
			break;
		case GFMHDBBAGMO.Interact:
			BBGNPLHACDB = FAGMGGJEEDO.BBGNPLHACDB.Clone();
			break;
		case GFMHDBBAGMO.ExchangeItem:
			GBNDMKJBCKO = FAGMGGJEEDO.GBNDMKJBCKO.Clone();
			break;
		case GFMHDBBAGMO.DropItem:
			EIDDONDBINN = FAGMGGJEEDO.EIDDONDBINN.Clone();
			break;
		case GFMHDBBAGMO.ReceiveQuest:
			OFCJGCLBHCF = FAGMGGJEEDO.OFCJGCLBHCF;
			break;
		case GFMHDBBAGMO.FinishQuest:
			HJLODMHFGIA = FAGMGGJEEDO.HJLODMHFGIA;
			break;
		case GFMHDBBAGMO.UpdateQuest:
			EOCKBMNCOPA = FAGMGGJEEDO.EOCKBMNCOPA.Clone();
			break;
		case GFMHDBBAGMO.TpsSyncFrame:
			LPMBHAJLHEI = FAGMGGJEEDO.LPMBHAJLHEI.Clone();
			break;
		case GFMHDBBAGMO.SetBagLock:
			DCAMEHGDALP = FAGMGGJEEDO.DCAMEHGDALP.Clone();
			break;
		case GFMHDBBAGMO.SortBag:
			CNNAJNOGBDJ = FAGMGGJEEDO.CNNAJNOGBDJ.Clone();
			break;
		case GFMHDBBAGMO.FillBullet:
			LCMAJCGBNMO = FAGMGGJEEDO.LCMAJCGBNMO.Clone();
			break;
		case GFMHDBBAGMO.FinishPoiEvent:
			KOOLFDOAGND = FAGMGGJEEDO.KOOLFDOAGND.Clone();
			break;
		case GFMHDBBAGMO.MultiExchangeItem:
			IIBLDDCKLAF = FAGMGGJEEDO.IIBLDDCKLAF.Clone();
			break;
		case GFMHDBBAGMO.ChangeFillBullet:
			ONBFFBPCMEJ = FAGMGGJEEDO.ONBFFBPCMEJ.Clone();
			break;
		case GFMHDBBAGMO.NpcDialog:
			MAFHBPGHNOE = FAGMGGJEEDO.MAFHBPGHNOE.Clone();
			break;
		case GFMHDBBAGMO.OpenStore:
			IMMHCFCPLEN = FAGMGGJEEDO.IMMHCFCPLEN.Clone();
			break;
		case GFMHDBBAGMO.StoreBuy:
			HIBNMMLJGAM = FAGMGGJEEDO.HIBNMMLJGAM.Clone();
			break;
		case GFMHDBBAGMO.StoreSell:
			BMIEDKGODCJ = FAGMGGJEEDO.BMIEDKGODCJ.Clone();
			break;
		case GFMHDBBAGMO.StoreRefresh:
			BJMPIBMLOCE = FAGMGGJEEDO.BJMPIBMLOCE.Clone();
			break;
		case GFMHDBBAGMO.FinishStage:
			MAEKOOAJCCK = FAGMGGJEEDO.MAEKOOAJCCK.Clone();
			break;
		case GFMHDBBAGMO.Aim:
			AOECCINBPJE = FAGMGGJEEDO.AOECCINBPJE.Clone();
			break;
		case GFMHDBBAGMO.StartTimeFreeze:
			JFNAHAEDMLN = FAGMGGJEEDO.JFNAHAEDMLN.Clone();
			break;
		case GFMHDBBAGMO.StopTimeFreeze:
			EAGAPJDNMJF = FAGMGGJEEDO.EAGAPJDNMJF.Clone();
			break;
		case GFMHDBBAGMO.Unstuck:
			ENAKNOHBLAH = FAGMGGJEEDO.ENAKNOHBLAH.Clone();
			break;
		case GFMHDBBAGMO.UnlockRegionId:
			CCEIDPCNPDA = FAGMGGJEEDO.CCEIDPCNPDA.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMHJIGNADOP Clone()
	{
		return new JMHJIGNADOP(this);
	}
}
