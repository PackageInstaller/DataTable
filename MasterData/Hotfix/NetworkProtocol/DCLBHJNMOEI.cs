using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DCLBHJNMOEI : IMessage<DCLBHJNMOEI>, IMessage, IEquatable<DCLBHJNMOEI>, IDeepCloneable<DCLBHJNMOEI>, IBufferMessage
{
	public enum ADABHEFFKFJ
	{
		None,
		ExchangeCard,
		TaskPointSet,
		UnitChangeStrategy,
		UnitMove,
		UnitAttack,
		UnitCall,
		UseTactic,
		OpFinish
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class GAFLIILCJEH
	{
		public enum BGKIFGNEGLL
		{
			[OriginalName("normal")]
			Normal,
			[OriginalName("ArgsInvalid")]
			ArgsInvalid,
			[OriginalName("RoomNotFound")]
			RoomNotFound,
			[OriginalName("PlayerNotFound")]
			PlayerNotFound,
			[OriginalName("NotYourRound")]
			NotYourRound,
			[OriginalName("TaskPointNumInvalid")]
			TaskPointNumInvalid,
			[OriginalName("TaskPointBelongInvalid")]
			TaskPointBelongInvalid,
			[OriginalName("UnitNotFound")]
			UnitNotFound,
			[OriginalName("TargetInvalid")]
			TargetInvalid,
			[OriginalName("UnitBornFailed")]
			UnitBornFailed,
			[OriginalName("CardNotInHand")]
			CardNotInHand,
			[OriginalName("EnergyNotEnough")]
			EnergyNotEnough,
			[OriginalName("WrongStage")]
			WrongStage,
			[OriginalName("CardAlreadyChanged")]
			CardAlreadyChanged,
			[OriginalName("GridNotInSpawnArea")]
			GridNotInSpawnArea,
			[OriginalName("GridAlreadyHasUnit")]
			GridAlreadyHasUnit,
			[OriginalName("PlayerNotSettingTaskPt")]
			PlayerNotSettingTaskPt,
			[OriginalName("TaskPtAlreadySet")]
			TaskPtAlreadySet,
			[OriginalName("GridTypeCannotPutTaskpt")]
			GridTypeCannotPutTaskpt,
			[OriginalName("CardChangeNotExist")]
			CardChangeNotExist,
			[OriginalName("CardIdInvalid")]
			CardIdInvalid
		}

		public sealed class ONOONDJCCGF : IMessage<ONOONDJCCGF>, IMessage, IEquatable<ONOONDJCCGF>, IDeepCloneable<ONOONDJCCGF>, IBufferMessage
		{
			private static readonly MessageParser<ONOONDJCCGF> MMNJJHHIGGP = new MessageParser<ONOONDJCCGF>(() => new ONOONDJCCGF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MILIKOJNICL = 1;

			private static readonly FieldCodec<uint> IANCNHHGBDC = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> HJIAHIIKGCK = new RepeatedField<uint>();

			public const int EOMKKAICBMC = 2;

			private static readonly FieldCodec<long> LANEODPJMLH = FieldCodec.ForInt64(18u);

			private readonly RepeatedField<long> GNGLFMELCGF = new RepeatedField<long>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ONOONDJCCGF> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DCLBHJNMOEI.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[Obsolete]
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> LFEGDACFHAO => HJIAHIIKGCK;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<long> KMPNOADHOGJ => GNGLFMELCGF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(ONOONDJCCGF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					HJIAHIIKGCK.Add(FAGMGGJEEDO.HJIAHIIKGCK);
					GNGLFMELCGF.Add(FAGMGGJEEDO.GNGLFMELCGF);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as ONOONDJCCGF);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ONOONDJCCGF Clone()
			{
				return new ONOONDJCCGF(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ONOONDJCCGF()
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
					case 10u:
						HJIAHIIKGCK.AddEntriesFrom(ref NJLELAOLJLP, IANCNHHGBDC);
						break;
					case 16u:
					case 18u:
						GNGLFMELCGF.AddEntriesFrom(ref NJLELAOLJLP, LANEODPJMLH);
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
				HJIAHIIKGCK.WriteTo(ref PIDKCNDGKEF, IANCNHHGBDC);
				GNGLFMELCGF.WriteTo(ref PIDKCNDGKEF, LANEODPJMLH);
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
				num ^= HJIAHIIKGCK.GetHashCode();
				num ^= GNGLFMELCGF.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(ONOONDJCCGF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!HJIAHIIKGCK.Equals(FAGMGGJEEDO.HJIAHIIKGCK))
				{
					return false;
				}
				if (!GNGLFMELCGF.Equals(FAGMGGJEEDO.GNGLFMELCGF))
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
			public ONOONDJCCGF(ONOONDJCCGF FAGMGGJEEDO)
				: this()
			{
				HJIAHIIKGCK = FAGMGGJEEDO.HJIAHIIKGCK.Clone();
				GNGLFMELCGF = FAGMGGJEEDO.GNGLFMELCGF.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += HJIAHIIKGCK.CalculateSize(IANCNHHGBDC);
				num += GNGLFMELCGF.CalculateSize(LANEODPJMLH);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class IOPBCIJDBCN : IMessage<IOPBCIJDBCN>, IMessage, IEquatable<IOPBCIJDBCN>, IDeepCloneable<IOPBCIJDBCN>, IBufferMessage
		{
			private static readonly MessageParser<IOPBCIJDBCN> MMNJJHHIGGP = new MessageParser<IOPBCIJDBCN>(() => new IOPBCIJDBCN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LPCCANIMBCO = 1;

			private static readonly MapField<uint, uint>.Codec LIFALDDGAPP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

			private readonly MapField<uint, uint> CICCIIPFKHJ = new MapField<uint, uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IOPBCIJDBCN> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => DCLBHJNMOEI.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, uint> LCPFFGDHCPG => CICCIIPFKHJ;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IOPBCIJDBCN(IOPBCIJDBCN FAGMGGJEEDO)
				: this()
			{
				CICCIIPFKHJ = FAGMGGJEEDO.CICCIIPFKHJ.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= LCPFFGDHCPG.GetHashCode();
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
				CICCIIPFKHJ.WriteTo(ref PIDKCNDGKEF, LIFALDDGAPP);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IOPBCIJDBCN Clone()
			{
				return new IOPBCIJDBCN(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(IOPBCIJDBCN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					CICCIIPFKHJ.Add(FAGMGGJEEDO.CICCIIPFKHJ);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IOPBCIJDBCN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!LCPFFGDHCPG.Equals(FAGMGGJEEDO.LCPFFGDHCPG))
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
			public int CalculateSize()
			{
				int num = 0;
				num += CICCIIPFKHJ.CalculateSize(LIFALDDGAPP);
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
				return Equals(FAGMGGJEEDO as IOPBCIJDBCN);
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
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						CICCIIPFKHJ.AddEntriesFrom(ref NJLELAOLJLP, LIFALDDGAPP);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IOPBCIJDBCN()
			{
			}
		}

		public sealed class EOBDEJALMCD : IMessage<EOBDEJALMCD>, IMessage, IEquatable<EOBDEJALMCD>, IDeepCloneable<EOBDEJALMCD>, IBufferMessage
		{
			private static readonly MessageParser<EOBDEJALMCD> MMNJJHHIGGP = new MessageParser<EOBDEJALMCD>(() => new EOBDEJALMCD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int IMCEIPHDDJH = 1;

			private KJIOEDKPMIM NNEKLAFEBKO;

			public const int JBEJHFCMLMN = 2;

			private long MJCDHJFGGIO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<EOBDEJALMCD> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DCLBHJNMOEI.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KJIOEDKPMIM IAJIFMLFDGJ
			{
				get
				{
					return NNEKLAFEBKO;
				}
				set
				{
					NNEKLAFEBKO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long MEGFONCMLPG
			{
				get
				{
					return MJCDHJFGGIO;
				}
				set
				{
					MJCDHJFGGIO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EOBDEJALMCD(EOBDEJALMCD FAGMGGJEEDO)
				: this()
			{
				NNEKLAFEBKO = FAGMGGJEEDO.NNEKLAFEBKO;
				MJCDHJFGGIO = FAGMGGJEEDO.MJCDHJFGGIO;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (IAJIFMLFDGJ != KJIOEDKPMIM.Normal)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)IAJIFMLFDGJ);
				}
				if (MEGFONCMLPG != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt64(MEGFONCMLPG);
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as EOBDEJALMCD);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(EOBDEJALMCD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.IAJIFMLFDGJ != KJIOEDKPMIM.Normal)
					{
						IAJIFMLFDGJ = FAGMGGJEEDO.IAJIFMLFDGJ;
					}
					if (FAGMGGJEEDO.MEGFONCMLPG != 0L)
					{
						MEGFONCMLPG = FAGMGGJEEDO.MEGFONCMLPG;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (IAJIFMLFDGJ != KJIOEDKPMIM.Normal)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)IAJIFMLFDGJ);
				}
				if (MEGFONCMLPG != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(MEGFONCMLPG);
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
						IAJIFMLFDGJ = (KJIOEDKPMIM)NJLELAOLJLP.ReadEnum();
						break;
					case 16u:
						MEGFONCMLPG = NJLELAOLJLP.ReadInt64();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(EOBDEJALMCD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (IAJIFMLFDGJ != FAGMGGJEEDO.IAJIFMLFDGJ)
				{
					return false;
				}
				if (MEGFONCMLPG != FAGMGGJEEDO.MEGFONCMLPG)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EOBDEJALMCD()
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
			public EOBDEJALMCD Clone()
			{
				return new EOBDEJALMCD(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (IAJIFMLFDGJ != KJIOEDKPMIM.Normal)
				{
					num ^= IAJIFMLFDGJ.GetHashCode();
				}
				if (MEGFONCMLPG != 0L)
				{
					num ^= MEGFONCMLPG.GetHashCode();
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
		}

		public sealed class PKOBOLJABFJ : IMessage<PKOBOLJABFJ>, IMessage, IEquatable<PKOBOLJABFJ>, IDeepCloneable<PKOBOLJABFJ>, IBufferMessage
		{
			private static readonly MessageParser<PKOBOLJABFJ> MMNJJHHIGGP = new MessageParser<PKOBOLJABFJ>(() => new PKOBOLJABFJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JBEJHFCMLMN = 1;

			private long MJCDHJFGGIO;

			public const int GANJKIFJGNL = 2;

			private uint HMDNPLIMFDN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<PKOBOLJABFJ> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DCLBHJNMOEI.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long MEGFONCMLPG
			{
				get
				{
					return MJCDHJFGGIO;
				}
				set
				{
					MJCDHJFGGIO = value;
				}
			}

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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PKOBOLJABFJ Clone()
			{
				return new PKOBOLJABFJ(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (MEGFONCMLPG != 0L)
				{
					num ^= MEGFONCMLPG.GetHashCode();
				}
				if (BMIIGAFHLBN != 0)
				{
					num ^= BMIIGAFHLBN.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PKOBOLJABFJ()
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
			public bool Equals(PKOBOLJABFJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MEGFONCMLPG != FAGMGGJEEDO.MEGFONCMLPG)
				{
					return false;
				}
				if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MEGFONCMLPG != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt64(MEGFONCMLPG);
				}
				if (BMIIGAFHLBN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(BMIIGAFHLBN);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PKOBOLJABFJ(PKOBOLJABFJ FAGMGGJEEDO)
				: this()
			{
				MJCDHJFGGIO = FAGMGGJEEDO.MJCDHJFGGIO;
				HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(PKOBOLJABFJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MEGFONCMLPG != 0L)
					{
						MEGFONCMLPG = FAGMGGJEEDO.MEGFONCMLPG;
					}
					if (FAGMGGJEEDO.BMIIGAFHLBN != 0)
					{
						BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (MEGFONCMLPG != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(MEGFONCMLPG);
				}
				if (BMIIGAFHLBN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BMIIGAFHLBN);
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
						MEGFONCMLPG = NJLELAOLJLP.ReadInt64();
						break;
					case 16u:
						BMIIGAFHLBN = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PKOBOLJABFJ);
			}
		}

		public sealed class CCMLMDHABBH : IMessage<CCMLMDHABBH>, IMessage, IEquatable<CCMLMDHABBH>, IDeepCloneable<CCMLMDHABBH>, IBufferMessage
		{
			private static readonly MessageParser<CCMLMDHABBH> MMNJJHHIGGP = new MessageParser<CCMLMDHABBH>(() => new CCMLMDHABBH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JBEJHFCMLMN = 1;

			private long MJCDHJFGGIO;

			public const int MEAENEFMBJF = 2;

			private long OMBCKEHEBIA;

			public const int JGLKLLHACNO = 3;

			private uint NOAIFEPNEMK;

			public const int GOBJMDBJLFH = 4;

			private uint MLPCAFJGDCJ;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<CCMLMDHABBH> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DCLBHJNMOEI.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public long MEGFONCMLPG
			{
				get
				{
					return MJCDHJFGGIO;
				}
				set
				{
					MJCDHJFGGIO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public long KDLJJLLPCEH
			{
				get
				{
					return OMBCKEHEBIA;
				}
				set
				{
					OMBCKEHEBIA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint IOLLFBGCHIK
			{
				get
				{
					return NOAIFEPNEMK;
				}
				set
				{
					NOAIFEPNEMK = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint CBMMNJHIOLH
			{
				get
				{
					return MLPCAFJGDCJ;
				}
				set
				{
					MLPCAFJGDCJ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (MEGFONCMLPG != 0L)
				{
					num ^= MEGFONCMLPG.GetHashCode();
				}
				if (KDLJJLLPCEH != 0L)
				{
					num ^= KDLJJLLPCEH.GetHashCode();
				}
				if (IOLLFBGCHIK != 0)
				{
					num ^= IOLLFBGCHIK.GetHashCode();
				}
				if (CBMMNJHIOLH != 0)
				{
					num ^= CBMMNJHIOLH.GetHashCode();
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
				if (MEGFONCMLPG != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(MEGFONCMLPG);
				}
				if (KDLJJLLPCEH != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(KDLJJLLPCEH);
				}
				if (IOLLFBGCHIK != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IOLLFBGCHIK);
				}
				if (CBMMNJHIOLH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CBMMNJHIOLH);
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
				return Equals(FAGMGGJEEDO as CCMLMDHABBH);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MEGFONCMLPG != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt64(MEGFONCMLPG);
				}
				if (KDLJJLLPCEH != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt64(KDLJJLLPCEH);
				}
				if (IOLLFBGCHIK != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(IOLLFBGCHIK);
				}
				if (CBMMNJHIOLH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(CBMMNJHIOLH);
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
			public void MergeFrom(CCMLMDHABBH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MEGFONCMLPG != 0L)
					{
						MEGFONCMLPG = FAGMGGJEEDO.MEGFONCMLPG;
					}
					if (FAGMGGJEEDO.KDLJJLLPCEH != 0L)
					{
						KDLJJLLPCEH = FAGMGGJEEDO.KDLJJLLPCEH;
					}
					if (FAGMGGJEEDO.IOLLFBGCHIK != 0)
					{
						IOLLFBGCHIK = FAGMGGJEEDO.IOLLFBGCHIK;
					}
					if (FAGMGGJEEDO.CBMMNJHIOLH != 0)
					{
						CBMMNJHIOLH = FAGMGGJEEDO.CBMMNJHIOLH;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CCMLMDHABBH(CCMLMDHABBH FAGMGGJEEDO)
				: this()
			{
				MJCDHJFGGIO = FAGMGGJEEDO.MJCDHJFGGIO;
				OMBCKEHEBIA = FAGMGGJEEDO.OMBCKEHEBIA;
				NOAIFEPNEMK = FAGMGGJEEDO.NOAIFEPNEMK;
				MLPCAFJGDCJ = FAGMGGJEEDO.MLPCAFJGDCJ;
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(CCMLMDHABBH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MEGFONCMLPG != FAGMGGJEEDO.MEGFONCMLPG)
				{
					return false;
				}
				if (KDLJJLLPCEH != FAGMGGJEEDO.KDLJJLLPCEH)
				{
					return false;
				}
				if (IOLLFBGCHIK != FAGMGGJEEDO.IOLLFBGCHIK)
				{
					return false;
				}
				if (CBMMNJHIOLH != FAGMGGJEEDO.CBMMNJHIOLH)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CCMLMDHABBH()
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
						MEGFONCMLPG = NJLELAOLJLP.ReadInt64();
						break;
					case 16u:
						KDLJJLLPCEH = NJLELAOLJLP.ReadInt64();
						break;
					case 24u:
						IOLLFBGCHIK = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						CBMMNJHIOLH = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CCMLMDHABBH Clone()
			{
				return new CCMLMDHABBH(this);
			}
		}

		public sealed class GNJMFFJMGGG : IMessage<GNJMFFJMGGG>, IMessage, IEquatable<GNJMFFJMGGG>, IDeepCloneable<GNJMFFJMGGG>, IBufferMessage
		{
			private static readonly MessageParser<GNJMFFJMGGG> MMNJJHHIGGP = new MessageParser<GNJMFFJMGGG>(() => new GNJMFFJMGGG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int ANHEJGGPGEF = 1;

			private uint NJLOIHHEDON;

			public const int GANJKIFJGNL = 2;

			private uint HMDNPLIMFDN;

			public const int EOMKKAICBMC = 3;

			private long GNGLFMELCGF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<GNJMFFJMGGG> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DCLBHJNMOEI.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			[Obsolete]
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
			public long KMPNOADHOGJ
			{
				get
				{
					return GNGLFMELCGF;
				}
				set
				{
					GNGLFMELCGF = value;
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
						KPKKJEPOBKD = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						BMIIGAFHLBN = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						KMPNOADHOGJ = NJLELAOLJLP.ReadInt64();
						break;
					}
				}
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
				if (BMIIGAFHLBN != 0)
				{
					num ^= BMIIGAFHLBN.GetHashCode();
				}
				if (KMPNOADHOGJ != 0L)
				{
					num ^= KMPNOADHOGJ.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GNJMFFJMGGG Clone()
			{
				return new GNJMFFJMGGG(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(GNJMFFJMGGG FAGMGGJEEDO)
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
				if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
				{
					return false;
				}
				if (KMPNOADHOGJ != FAGMGGJEEDO.KMPNOADHOGJ)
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
			public GNJMFFJMGGG(GNJMFFJMGGG FAGMGGJEEDO)
				: this()
			{
				NJLOIHHEDON = FAGMGGJEEDO.NJLOIHHEDON;
				HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
				GNGLFMELCGF = FAGMGGJEEDO.GNGLFMELCGF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(GNJMFFJMGGG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.KPKKJEPOBKD != 0)
					{
						KPKKJEPOBKD = FAGMGGJEEDO.KPKKJEPOBKD;
					}
					if (FAGMGGJEEDO.BMIIGAFHLBN != 0)
					{
						BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
					}
					if (FAGMGGJEEDO.KMPNOADHOGJ != 0L)
					{
						KMPNOADHOGJ = FAGMGGJEEDO.KMPNOADHOGJ;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (KPKKJEPOBKD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KPKKJEPOBKD);
				}
				if (BMIIGAFHLBN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BMIIGAFHLBN);
				}
				if (KMPNOADHOGJ != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(KMPNOADHOGJ);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GNJMFFJMGGG()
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
				if (KPKKJEPOBKD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(KPKKJEPOBKD);
				}
				if (BMIIGAFHLBN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(BMIIGAFHLBN);
				}
				if (KMPNOADHOGJ != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt64(KMPNOADHOGJ);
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
				return Equals(FAGMGGJEEDO as GNJMFFJMGGG);
			}
		}

		public sealed class PEKINAPLNNI : IMessage<PEKINAPLNNI>, IMessage, IEquatable<PEKINAPLNNI>, IDeepCloneable<PEKINAPLNNI>, IBufferMessage
		{
			private static readonly MessageParser<PEKINAPLNNI> MMNJJHHIGGP = new MessageParser<PEKINAPLNNI>(() => new PEKINAPLNNI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int ANHEJGGPGEF = 1;

			private uint NJLOIHHEDON;

			public const int GANJKIFJGNL = 2;

			private uint HMDNPLIMFDN;

			public const int EOMKKAICBMC = 3;

			private long GNGLFMELCGF;

			public const int GKBCKICFNAH = 4;

			private static readonly FieldCodec<long> EOLKBIOLHOG = FieldCodec.ForInt64(34u);

			private readonly RepeatedField<long> HAIHPNIACGP = new RepeatedField<long>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<PEKINAPLNNI> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => DCLBHJNMOEI.AJBGJDMNCDO.NestedTypes.get_Item(6);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[Obsolete]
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
			public long KMPNOADHOGJ
			{
				get
				{
					return GNGLFMELCGF;
				}
				set
				{
					GNGLFMELCGF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<long> DNBKJMKJMJK => HAIHPNIACGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PEKINAPLNNI);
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
				if (KPKKJEPOBKD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(KPKKJEPOBKD);
				}
				if (BMIIGAFHLBN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(BMIIGAFHLBN);
				}
				if (KMPNOADHOGJ != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt64(KMPNOADHOGJ);
				}
				HAIHPNIACGP.WriteTo(ref PIDKCNDGKEF, EOLKBIOLHOG);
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
				if (KPKKJEPOBKD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KPKKJEPOBKD);
				}
				if (BMIIGAFHLBN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BMIIGAFHLBN);
				}
				if (KMPNOADHOGJ != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(KMPNOADHOGJ);
				}
				num += HAIHPNIACGP.CalculateSize(EOLKBIOLHOG);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PEKINAPLNNI(PEKINAPLNNI FAGMGGJEEDO)
				: this()
			{
				NJLOIHHEDON = FAGMGGJEEDO.NJLOIHHEDON;
				HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
				GNGLFMELCGF = FAGMGGJEEDO.GNGLFMELCGF;
				HAIHPNIACGP = FAGMGGJEEDO.HAIHPNIACGP.Clone();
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
			public PEKINAPLNNI Clone()
			{
				return new PEKINAPLNNI(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(PEKINAPLNNI FAGMGGJEEDO)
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
				if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
				{
					return false;
				}
				if (KMPNOADHOGJ != FAGMGGJEEDO.KMPNOADHOGJ)
				{
					return false;
				}
				if (!HAIHPNIACGP.Equals(FAGMGGJEEDO.HAIHPNIACGP))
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
						KPKKJEPOBKD = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						BMIIGAFHLBN = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						KMPNOADHOGJ = NJLELAOLJLP.ReadInt64();
						break;
					case 32u:
					case 34u:
						HAIHPNIACGP.AddEntriesFrom(ref NJLELAOLJLP, EOLKBIOLHOG);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PEKINAPLNNI()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(PEKINAPLNNI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.KPKKJEPOBKD != 0)
					{
						KPKKJEPOBKD = FAGMGGJEEDO.KPKKJEPOBKD;
					}
					if (FAGMGGJEEDO.BMIIGAFHLBN != 0)
					{
						BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
					}
					if (FAGMGGJEEDO.KMPNOADHOGJ != 0L)
					{
						KMPNOADHOGJ = FAGMGGJEEDO.KMPNOADHOGJ;
					}
					HAIHPNIACGP.Add(FAGMGGJEEDO.HAIHPNIACGP);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (KPKKJEPOBKD != 0)
				{
					num ^= KPKKJEPOBKD.GetHashCode();
				}
				if (BMIIGAFHLBN != 0)
				{
					num ^= BMIIGAFHLBN.GetHashCode();
				}
				if (KMPNOADHOGJ != 0L)
				{
					num ^= KMPNOADHOGJ.GetHashCode();
				}
				num ^= HAIHPNIACGP.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class GKODHCHOKHK : IMessage<GKODHCHOKHK>, IMessage, IEquatable<GKODHCHOKHK>, IDeepCloneable<GKODHCHOKHK>, IBufferMessage
		{
			private static readonly MessageParser<GKODHCHOKHK> MMNJJHHIGGP = new MessageParser<GKODHCHOKHK>(() => new GKODHCHOKHK());

			private UnknownFieldSet KJKHBLOGOJI;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<GKODHCHOKHK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DCLBHJNMOEI.AJBGJDMNCDO.NestedTypes.get_Item(7);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(GKODHCHOKHK FAGMGGJEEDO)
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GKODHCHOKHK Clone()
			{
				return new GKODHCHOKHK(this);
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GKODHCHOKHK()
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
				return Equals(FAGMGGJEEDO as GKODHCHOKHK);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GKODHCHOKHK(GKODHCHOKHK FAGMGGJEEDO)
				: this()
			{
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(GKODHCHOKHK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}
	}

	private static readonly MessageParser<DCLBHJNMOEI> MMNJJHHIGGP = new MessageParser<DCLBHJNMOEI>(() => new DCLBHJNMOEI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GPLNECCCOFI = 1;

	public const int EPABNOELIMF = 2;

	public const int MCBILADJLKH = 3;

	public const int CKCBDMFKNEJ = 4;

	public const int EPNKHCGNDDI = 5;

	public const int KNDGFEBMOJI = 6;

	public const int GGEIJIEGODP = 7;

	public const int PCALFDODMOF = 8;

	private object OHFEHAPNGJM;

	private ADABHEFFKFJ CLNMPJFHLOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DCLBHJNMOEI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GAFLIILCJEH.ONOONDJCCGF PIDMCFFCPMP
	{
		get
		{
			if (CLNMPJFHLOM != ADABHEFFKFJ.ExchangeCard)
			{
				return null;
			}
			return (GAFLIILCJEH.ONOONDJCCGF)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? ADABHEFFKFJ.ExchangeCard : ADABHEFFKFJ.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GAFLIILCJEH.IOPBCIJDBCN PDDJDAAIMJJ
	{
		get
		{
			if (CLNMPJFHLOM != ADABHEFFKFJ.TaskPointSet)
			{
				return null;
			}
			return (GAFLIILCJEH.IOPBCIJDBCN)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? ADABHEFFKFJ.TaskPointSet : ADABHEFFKFJ.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GAFLIILCJEH.EOBDEJALMCD ANBHPBBBKPL
	{
		get
		{
			if (CLNMPJFHLOM != ADABHEFFKFJ.UnitChangeStrategy)
			{
				return null;
			}
			return (GAFLIILCJEH.EOBDEJALMCD)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? ADABHEFFKFJ.UnitChangeStrategy : ADABHEFFKFJ.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GAFLIILCJEH.PKOBOLJABFJ MKKGGAKNMFN
	{
		get
		{
			if (CLNMPJFHLOM != ADABHEFFKFJ.UnitMove)
			{
				return null;
			}
			return (GAFLIILCJEH.PKOBOLJABFJ)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? ADABHEFFKFJ.UnitMove : ADABHEFFKFJ.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GAFLIILCJEH.CCMLMDHABBH OCHMIKJHPHA
	{
		get
		{
			if (CLNMPJFHLOM != ADABHEFFKFJ.UnitAttack)
			{
				return null;
			}
			return (GAFLIILCJEH.CCMLMDHABBH)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? ADABHEFFKFJ.UnitAttack : ADABHEFFKFJ.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GAFLIILCJEH.GNJMFFJMGGG ECIKKKPBCCJ
	{
		get
		{
			if (CLNMPJFHLOM != ADABHEFFKFJ.UnitCall)
			{
				return null;
			}
			return (GAFLIILCJEH.GNJMFFJMGGG)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? ADABHEFFKFJ.UnitCall : ADABHEFFKFJ.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GAFLIILCJEH.PEKINAPLNNI FCEEDPCKBBA
	{
		get
		{
			if (CLNMPJFHLOM != ADABHEFFKFJ.UseTactic)
			{
				return null;
			}
			return (GAFLIILCJEH.PEKINAPLNNI)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? ADABHEFFKFJ.UseTactic : ADABHEFFKFJ.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GAFLIILCJEH.GKODHCHOKHK KLOCBMLFGMG
	{
		get
		{
			if (CLNMPJFHLOM != ADABHEFFKFJ.OpFinish)
			{
				return null;
			}
			return (GAFLIILCJEH.GKODHCHOKHK)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? ADABHEFFKFJ.OpFinish : ADABHEFFKFJ.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ADABHEFFKFJ OPDOCCMGEPB => CLNMPJFHLOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CLNMPJFHLOM == ADABHEFFKFJ.ExchangeCard)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PIDMCFFCPMP);
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.TaskPointSet)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PDDJDAAIMJJ);
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.UnitChangeStrategy)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ANBHPBBBKPL);
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.UnitMove)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MKKGGAKNMFN);
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.UnitAttack)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OCHMIKJHPHA);
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.UnitCall)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ECIKKKPBCCJ);
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.UseTactic)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FCEEDPCKBBA);
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.OpFinish)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KLOCBMLFGMG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void LPPKEJLDFIF()
	{
		CLNMPJFHLOM = ADABHEFFKFJ.None;
		OHFEHAPNGJM = null;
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
		if (CLNMPJFHLOM == ADABHEFFKFJ.ExchangeCard)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(PIDMCFFCPMP);
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.TaskPointSet)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(PDDJDAAIMJJ);
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.UnitChangeStrategy)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(ANBHPBBBKPL);
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.UnitMove)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MKKGGAKNMFN);
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.UnitAttack)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(OCHMIKJHPHA);
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.UnitCall)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(ECIKKKPBCCJ);
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.UseTactic)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(FCEEDPCKBBA);
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.OpFinish)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(KLOCBMLFGMG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DCLBHJNMOEI Clone()
	{
		return new DCLBHJNMOEI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DCLBHJNMOEI()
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
		if (CLNMPJFHLOM == ADABHEFFKFJ.ExchangeCard)
		{
			num ^= PIDMCFFCPMP.GetHashCode();
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.TaskPointSet)
		{
			num ^= PDDJDAAIMJJ.GetHashCode();
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.UnitChangeStrategy)
		{
			num ^= ANBHPBBBKPL.GetHashCode();
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.UnitMove)
		{
			num ^= MKKGGAKNMFN.GetHashCode();
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.UnitAttack)
		{
			num ^= OCHMIKJHPHA.GetHashCode();
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.UnitCall)
		{
			num ^= ECIKKKPBCCJ.GetHashCode();
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.UseTactic)
		{
			num ^= FCEEDPCKBBA.GetHashCode();
		}
		if (CLNMPJFHLOM == ADABHEFFKFJ.OpFinish)
		{
			num ^= KLOCBMLFGMG.GetHashCode();
		}
		num ^= (int)CLNMPJFHLOM;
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
	public DCLBHJNMOEI(DCLBHJNMOEI FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.OPDOCCMGEPB)
		{
		case ADABHEFFKFJ.ExchangeCard:
			PIDMCFFCPMP = FAGMGGJEEDO.PIDMCFFCPMP.Clone();
			break;
		case ADABHEFFKFJ.TaskPointSet:
			PDDJDAAIMJJ = FAGMGGJEEDO.PDDJDAAIMJJ.Clone();
			break;
		case ADABHEFFKFJ.UnitChangeStrategy:
			ANBHPBBBKPL = FAGMGGJEEDO.ANBHPBBBKPL.Clone();
			break;
		case ADABHEFFKFJ.UnitMove:
			MKKGGAKNMFN = FAGMGGJEEDO.MKKGGAKNMFN.Clone();
			break;
		case ADABHEFFKFJ.UnitAttack:
			OCHMIKJHPHA = FAGMGGJEEDO.OCHMIKJHPHA.Clone();
			break;
		case ADABHEFFKFJ.UnitCall:
			ECIKKKPBCCJ = FAGMGGJEEDO.ECIKKKPBCCJ.Clone();
			break;
		case ADABHEFFKFJ.UseTactic:
			FCEEDPCKBBA = FAGMGGJEEDO.FCEEDPCKBBA.Clone();
			break;
		case ADABHEFFKFJ.OpFinish:
			KLOCBMLFGMG = FAGMGGJEEDO.KLOCBMLFGMG.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DCLBHJNMOEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.OPDOCCMGEPB)
		{
		case ADABHEFFKFJ.ExchangeCard:
			if (PIDMCFFCPMP == null)
			{
				PIDMCFFCPMP = new GAFLIILCJEH.ONOONDJCCGF();
			}
			PIDMCFFCPMP.MergeFrom(FAGMGGJEEDO.PIDMCFFCPMP);
			break;
		case ADABHEFFKFJ.TaskPointSet:
			if (PDDJDAAIMJJ == null)
			{
				PDDJDAAIMJJ = new GAFLIILCJEH.IOPBCIJDBCN();
			}
			PDDJDAAIMJJ.MergeFrom(FAGMGGJEEDO.PDDJDAAIMJJ);
			break;
		case ADABHEFFKFJ.UnitChangeStrategy:
			if (ANBHPBBBKPL == null)
			{
				ANBHPBBBKPL = new GAFLIILCJEH.EOBDEJALMCD();
			}
			ANBHPBBBKPL.MergeFrom(FAGMGGJEEDO.ANBHPBBBKPL);
			break;
		case ADABHEFFKFJ.UnitMove:
			if (MKKGGAKNMFN == null)
			{
				MKKGGAKNMFN = new GAFLIILCJEH.PKOBOLJABFJ();
			}
			MKKGGAKNMFN.MergeFrom(FAGMGGJEEDO.MKKGGAKNMFN);
			break;
		case ADABHEFFKFJ.UnitAttack:
			if (OCHMIKJHPHA == null)
			{
				OCHMIKJHPHA = new GAFLIILCJEH.CCMLMDHABBH();
			}
			OCHMIKJHPHA.MergeFrom(FAGMGGJEEDO.OCHMIKJHPHA);
			break;
		case ADABHEFFKFJ.UnitCall:
			if (ECIKKKPBCCJ == null)
			{
				ECIKKKPBCCJ = new GAFLIILCJEH.GNJMFFJMGGG();
			}
			ECIKKKPBCCJ.MergeFrom(FAGMGGJEEDO.ECIKKKPBCCJ);
			break;
		case ADABHEFFKFJ.UseTactic:
			if (FCEEDPCKBBA == null)
			{
				FCEEDPCKBBA = new GAFLIILCJEH.PEKINAPLNNI();
			}
			FCEEDPCKBBA.MergeFrom(FAGMGGJEEDO.FCEEDPCKBBA);
			break;
		case ADABHEFFKFJ.OpFinish:
			if (KLOCBMLFGMG == null)
			{
				KLOCBMLFGMG = new GAFLIILCJEH.GKODHCHOKHK();
			}
			KLOCBMLFGMG.MergeFrom(FAGMGGJEEDO.KLOCBMLFGMG);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DCLBHJNMOEI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DCLBHJNMOEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(PIDMCFFCPMP, FAGMGGJEEDO.PIDMCFFCPMP))
		{
			return false;
		}
		if (!object.Equals(PDDJDAAIMJJ, FAGMGGJEEDO.PDDJDAAIMJJ))
		{
			return false;
		}
		if (!object.Equals(ANBHPBBBKPL, FAGMGGJEEDO.ANBHPBBBKPL))
		{
			return false;
		}
		if (!object.Equals(MKKGGAKNMFN, FAGMGGJEEDO.MKKGGAKNMFN))
		{
			return false;
		}
		if (!object.Equals(OCHMIKJHPHA, FAGMGGJEEDO.OCHMIKJHPHA))
		{
			return false;
		}
		if (!object.Equals(ECIKKKPBCCJ, FAGMGGJEEDO.ECIKKKPBCCJ))
		{
			return false;
		}
		if (!object.Equals(FCEEDPCKBBA, FAGMGGJEEDO.FCEEDPCKBBA))
		{
			return false;
		}
		if (!object.Equals(KLOCBMLFGMG, FAGMGGJEEDO.KLOCBMLFGMG))
		{
			return false;
		}
		if (OPDOCCMGEPB != FAGMGGJEEDO.OPDOCCMGEPB)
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
			{
				GAFLIILCJEH.ONOONDJCCGF oNOONDJCCGF = new GAFLIILCJEH.ONOONDJCCGF();
				if (CLNMPJFHLOM == ADABHEFFKFJ.ExchangeCard)
				{
					oNOONDJCCGF.MergeFrom(PIDMCFFCPMP);
				}
				NJLELAOLJLP.ReadMessage(oNOONDJCCGF);
				PIDMCFFCPMP = oNOONDJCCGF;
				break;
			}
			case 18u:
			{
				GAFLIILCJEH.IOPBCIJDBCN iOPBCIJDBCN = new GAFLIILCJEH.IOPBCIJDBCN();
				if (CLNMPJFHLOM == ADABHEFFKFJ.TaskPointSet)
				{
					iOPBCIJDBCN.MergeFrom(PDDJDAAIMJJ);
				}
				NJLELAOLJLP.ReadMessage(iOPBCIJDBCN);
				PDDJDAAIMJJ = iOPBCIJDBCN;
				break;
			}
			case 26u:
			{
				GAFLIILCJEH.EOBDEJALMCD eOBDEJALMCD = new GAFLIILCJEH.EOBDEJALMCD();
				if (CLNMPJFHLOM == ADABHEFFKFJ.UnitChangeStrategy)
				{
					eOBDEJALMCD.MergeFrom(ANBHPBBBKPL);
				}
				NJLELAOLJLP.ReadMessage(eOBDEJALMCD);
				ANBHPBBBKPL = eOBDEJALMCD;
				break;
			}
			case 34u:
			{
				GAFLIILCJEH.PKOBOLJABFJ pKOBOLJABFJ = new GAFLIILCJEH.PKOBOLJABFJ();
				if (CLNMPJFHLOM == ADABHEFFKFJ.UnitMove)
				{
					pKOBOLJABFJ.MergeFrom(MKKGGAKNMFN);
				}
				NJLELAOLJLP.ReadMessage(pKOBOLJABFJ);
				MKKGGAKNMFN = pKOBOLJABFJ;
				break;
			}
			case 42u:
			{
				GAFLIILCJEH.CCMLMDHABBH cCMLMDHABBH = new GAFLIILCJEH.CCMLMDHABBH();
				if (CLNMPJFHLOM == ADABHEFFKFJ.UnitAttack)
				{
					cCMLMDHABBH.MergeFrom(OCHMIKJHPHA);
				}
				NJLELAOLJLP.ReadMessage(cCMLMDHABBH);
				OCHMIKJHPHA = cCMLMDHABBH;
				break;
			}
			case 50u:
			{
				GAFLIILCJEH.GNJMFFJMGGG gNJMFFJMGGG = new GAFLIILCJEH.GNJMFFJMGGG();
				if (CLNMPJFHLOM == ADABHEFFKFJ.UnitCall)
				{
					gNJMFFJMGGG.MergeFrom(ECIKKKPBCCJ);
				}
				NJLELAOLJLP.ReadMessage(gNJMFFJMGGG);
				ECIKKKPBCCJ = gNJMFFJMGGG;
				break;
			}
			case 58u:
			{
				GAFLIILCJEH.PEKINAPLNNI pEKINAPLNNI = new GAFLIILCJEH.PEKINAPLNNI();
				if (CLNMPJFHLOM == ADABHEFFKFJ.UseTactic)
				{
					pEKINAPLNNI.MergeFrom(FCEEDPCKBBA);
				}
				NJLELAOLJLP.ReadMessage(pEKINAPLNNI);
				FCEEDPCKBBA = pEKINAPLNNI;
				break;
			}
			case 66u:
			{
				GAFLIILCJEH.GKODHCHOKHK gKODHCHOKHK = new GAFLIILCJEH.GKODHCHOKHK();
				if (CLNMPJFHLOM == ADABHEFFKFJ.OpFinish)
				{
					gKODHCHOKHK.MergeFrom(KLOCBMLFGMG);
				}
				NJLELAOLJLP.ReadMessage(gKODHCHOKHK);
				KLOCBMLFGMG = gKODHCHOKHK;
				break;
			}
			}
		}
	}
}
