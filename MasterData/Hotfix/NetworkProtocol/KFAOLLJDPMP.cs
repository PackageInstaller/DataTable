using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KFAOLLJDPMP : IMessage<KFAOLLJDPMP>, IMessage, IEquatable<KFAOLLJDPMP>, IDeepCloneable<KFAOLLJDPMP>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class DPPDHGNAPIL
	{
		public sealed class LECAJFCCOIN : IMessage<LECAJFCCOIN>, IMessage, IEquatable<LECAJFCCOIN>, IDeepCloneable<LECAJFCCOIN>, IBufferMessage
		{
			public enum GNPBNHGOBHO
			{
				None = 0,
				Status = 2,
				Progress = 5,
				WaveInfo = 6
			}

			private static readonly MessageParser<LECAJFCCOIN> MMNJJHHIGGP = new MessageParser<LECAJFCCOIN>(() => new LECAJFCCOIN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PDNCFHFHLNN = 1;

			private uint KFKFPLKEGOJ;

			public const int CJFKEEEFFJI = 3;

			private long FCHIAIFPNMP;

			public const int EKIKLBIANNJ = 4;

			private uint COILFEHKBLF;

			public const int PNOFBLHLOIM = 2;

			public const int CFIKHIBCKCI = 5;

			public const int CKEPJMJILHJ = 6;

			private object ADCPJPLDBEE;

			private GNPBNHGOBHO FMJKOJJGBMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<LECAJFCCOIN> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => KFAOLLJDPMP.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint IEEGAOKKMNE
			{
				get
				{
					return KFKFPLKEGOJ;
				}
				set
				{
					KFKFPLKEGOJ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long AEBPPLKJFOO
			{
				get
				{
					return FCHIAIFPNMP;
				}
				set
				{
					FCHIAIFPNMP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint HDCOOJCBMDD
			{
				get
				{
					return COILFEHKBLF;
				}
				set
				{
					COILFEHKBLF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int OFCHBADIANN
			{
				get
				{
					if (FMJKOJJGBMA != GNPBNHGOBHO.Status)
					{
						return 0;
					}
					return (int)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = GNPBNHGOBHO.Status;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint NAEJIDJEDKH
			{
				get
				{
					if (FMJKOJJGBMA != GNPBNHGOBHO.Progress)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = GNPBNHGOBHO.Progress;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MHHIIDBFNBJ EDBNKICOBAN
			{
				get
				{
					if (FMJKOJJGBMA != GNPBNHGOBHO.WaveInfo)
					{
						return null;
					}
					return (MHHIIDBFNBJ)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? GNPBNHGOBHO.WaveInfo : GNPBNHGOBHO.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GNPBNHGOBHO OCBKOKIHDOB => FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = GNPBNHGOBHO.None;
				ADCPJPLDBEE = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LECAJFCCOIN(LECAJFCCOIN FAGMGGJEEDO)
				: this()
			{
				KFKFPLKEGOJ = FAGMGGJEEDO.KFKFPLKEGOJ;
				FCHIAIFPNMP = FAGMGGJEEDO.FCHIAIFPNMP;
				COILFEHKBLF = FAGMGGJEEDO.COILFEHKBLF;
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case GNPBNHGOBHO.Status:
					OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
					break;
				case GNPBNHGOBHO.Progress:
					NAEJIDJEDKH = FAGMGGJEEDO.NAEJIDJEDKH;
					break;
				case GNPBNHGOBHO.WaveInfo:
					EDBNKICOBAN = FAGMGGJEEDO.EDBNKICOBAN.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (IEEGAOKKMNE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IEEGAOKKMNE);
				}
				if (AEBPPLKJFOO != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(AEBPPLKJFOO);
				}
				if (HDCOOJCBMDD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HDCOOJCBMDD);
				}
				if (FMJKOJJGBMA == GNPBNHGOBHO.Status)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(OFCHBADIANN);
				}
				if (FMJKOJJGBMA == GNPBNHGOBHO.Progress)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NAEJIDJEDKH);
				}
				if (FMJKOJJGBMA == GNPBNHGOBHO.WaveInfo)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(EDBNKICOBAN);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LECAJFCCOIN Clone()
			{
				return new LECAJFCCOIN(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LECAJFCCOIN()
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
			public void MergeFrom(LECAJFCCOIN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.IEEGAOKKMNE != 0)
				{
					IEEGAOKKMNE = FAGMGGJEEDO.IEEGAOKKMNE;
				}
				if (FAGMGGJEEDO.AEBPPLKJFOO != 0L)
				{
					AEBPPLKJFOO = FAGMGGJEEDO.AEBPPLKJFOO;
				}
				if (FAGMGGJEEDO.HDCOOJCBMDD != 0)
				{
					HDCOOJCBMDD = FAGMGGJEEDO.HDCOOJCBMDD;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case GNPBNHGOBHO.Status:
					OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
					break;
				case GNPBNHGOBHO.Progress:
					NAEJIDJEDKH = FAGMGGJEEDO.NAEJIDJEDKH;
					break;
				case GNPBNHGOBHO.WaveInfo:
					if (EDBNKICOBAN == null)
					{
						EDBNKICOBAN = new MHHIIDBFNBJ();
					}
					EDBNKICOBAN.MergeFrom(FAGMGGJEEDO.EDBNKICOBAN);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (IEEGAOKKMNE != 0)
				{
					num ^= IEEGAOKKMNE.GetHashCode();
				}
				if (AEBPPLKJFOO != 0L)
				{
					num ^= AEBPPLKJFOO.GetHashCode();
				}
				if (HDCOOJCBMDD != 0)
				{
					num ^= HDCOOJCBMDD.GetHashCode();
				}
				if (FMJKOJJGBMA == GNPBNHGOBHO.Status)
				{
					num ^= OFCHBADIANN.GetHashCode();
				}
				if (FMJKOJJGBMA == GNPBNHGOBHO.Progress)
				{
					num ^= NAEJIDJEDKH.GetHashCode();
				}
				if (FMJKOJJGBMA == GNPBNHGOBHO.WaveInfo)
				{
					num ^= EDBNKICOBAN.GetHashCode();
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LECAJFCCOIN);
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
				if (IEEGAOKKMNE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(IEEGAOKKMNE);
				}
				if (FMJKOJJGBMA == GNPBNHGOBHO.Status)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(OFCHBADIANN);
				}
				if (AEBPPLKJFOO != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt64(AEBPPLKJFOO);
				}
				if (HDCOOJCBMDD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(HDCOOJCBMDD);
				}
				if (FMJKOJJGBMA == GNPBNHGOBHO.Progress)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(NAEJIDJEDKH);
				}
				if (FMJKOJJGBMA == GNPBNHGOBHO.WaveInfo)
				{
					PIDKCNDGKEF.WriteRawTag(50);
					PIDKCNDGKEF.WriteMessage(EDBNKICOBAN);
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
						IEEGAOKKMNE = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						OFCHBADIANN = NJLELAOLJLP.ReadInt32();
						break;
					case 24u:
						AEBPPLKJFOO = NJLELAOLJLP.ReadInt64();
						break;
					case 32u:
						HDCOOJCBMDD = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						NAEJIDJEDKH = NJLELAOLJLP.ReadUInt32();
						break;
					case 50u:
					{
						MHHIIDBFNBJ mHHIIDBFNBJ = new MHHIIDBFNBJ();
						if (FMJKOJJGBMA == GNPBNHGOBHO.WaveInfo)
						{
							mHHIIDBFNBJ.MergeFrom(EDBNKICOBAN);
						}
						NJLELAOLJLP.ReadMessage(mHHIIDBFNBJ);
						EDBNKICOBAN = mHHIIDBFNBJ;
						break;
					}
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(LECAJFCCOIN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (IEEGAOKKMNE != FAGMGGJEEDO.IEEGAOKKMNE)
				{
					return false;
				}
				if (AEBPPLKJFOO != FAGMGGJEEDO.AEBPPLKJFOO)
				{
					return false;
				}
				if (HDCOOJCBMDD != FAGMGGJEEDO.HDCOOJCBMDD)
				{
					return false;
				}
				if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
				{
					return false;
				}
				if (NAEJIDJEDKH != FAGMGGJEEDO.NAEJIDJEDKH)
				{
					return false;
				}
				if (!object.Equals(EDBNKICOBAN, FAGMGGJEEDO.EDBNKICOBAN))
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

		public sealed class MHHIIDBFNBJ : IMessage<MHHIIDBFNBJ>, IMessage, IEquatable<MHHIIDBFNBJ>, IDeepCloneable<MHHIIDBFNBJ>, IBufferMessage
		{
			private static readonly MessageParser<MHHIIDBFNBJ> MMNJJHHIGGP = new MessageParser<MHHIIDBFNBJ>(() => new MHHIIDBFNBJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GNJPCFOHOEJ = 1;

			private uint GNJLBFAEMPH;

			public const int CNHMHILOHDE = 2;

			private uint KHNOIMPMLLF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<MHHIIDBFNBJ> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => KFAOLLJDPMP.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint CCBLIPHEAOC
			{
				get
				{
					return GNJLBFAEMPH;
				}
				set
				{
					GNJLBFAEMPH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint PJJOABGLNBL
			{
				get
				{
					return KHNOIMPMLLF;
				}
				set
				{
					KHNOIMPMLLF = value;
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
			public MHHIIDBFNBJ(MHHIIDBFNBJ FAGMGGJEEDO)
				: this()
			{
				GNJLBFAEMPH = FAGMGGJEEDO.GNJLBFAEMPH;
				KHNOIMPMLLF = FAGMGGJEEDO.KHNOIMPMLLF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MHHIIDBFNBJ()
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
				if (CCBLIPHEAOC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(CCBLIPHEAOC);
				}
				if (PJJOABGLNBL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PJJOABGLNBL);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(MHHIIDBFNBJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.CCBLIPHEAOC != 0)
					{
						CCBLIPHEAOC = FAGMGGJEEDO.CCBLIPHEAOC;
					}
					if (FAGMGGJEEDO.PJJOABGLNBL != 0)
					{
						PJJOABGLNBL = FAGMGGJEEDO.PJJOABGLNBL;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MHHIIDBFNBJ Clone()
			{
				return new MHHIIDBFNBJ(this);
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
				if (CCBLIPHEAOC != 0)
				{
					num ^= CCBLIPHEAOC.GetHashCode();
				}
				if (PJJOABGLNBL != 0)
				{
					num ^= PJJOABGLNBL.GetHashCode();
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
				if (CCBLIPHEAOC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CCBLIPHEAOC);
				}
				if (PJJOABGLNBL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PJJOABGLNBL);
				}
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
						CCBLIPHEAOC = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						PJJOABGLNBL = NJLELAOLJLP.ReadUInt32();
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MHHIIDBFNBJ);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(MHHIIDBFNBJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (CCBLIPHEAOC != FAGMGGJEEDO.CCBLIPHEAOC)
				{
					return false;
				}
				if (PJJOABGLNBL != FAGMGGJEEDO.PJJOABGLNBL)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<KFAOLLJDPMP> MMNJJHHIGGP = new MessageParser<KFAOLLJDPMP>(() => new KFAOLLJDPMP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PDNCFHFHLNN = 1;

	private uint KFKFPLKEGOJ;

	public const int ODIEHIADGMA = 2;

	private uint EAKBONDPAIC;

	public const int CJFKEEEFFJI = 3;

	private long FCHIAIFPNMP;

	public const int PNOFBLHLOIM = 4;

	private int ENGLNJNNAOJ;

	public const int EKIKLBIANNJ = 5;

	private uint COILFEHKBLF;

	public const int CFIKHIBCKCI = 6;

	private uint LOJNGGLGEEC;

	public const int CKEPJMJILHJ = 7;

	private DPPDHGNAPIL.MHHIIDBFNBJ NEMJDIAGAFK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KFAOLLJDPMP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(48);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IEEGAOKKMNE
	{
		get
		{
			return KFKFPLKEGOJ;
		}
		set
		{
			KFKFPLKEGOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CAPFJNDIMAF
	{
		get
		{
			return EAKBONDPAIC;
		}
		set
		{
			EAKBONDPAIC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long AEBPPLKJFOO
	{
		get
		{
			return FCHIAIFPNMP;
		}
		set
		{
			FCHIAIFPNMP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HDCOOJCBMDD
	{
		get
		{
			return COILFEHKBLF;
		}
		set
		{
			COILFEHKBLF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NAEJIDJEDKH
	{
		get
		{
			return LOJNGGLGEEC;
		}
		set
		{
			LOJNGGLGEEC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DPPDHGNAPIL.MHHIIDBFNBJ EDBNKICOBAN
	{
		get
		{
			return NEMJDIAGAFK;
		}
		set
		{
			NEMJDIAGAFK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFAOLLJDPMP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IEEGAOKKMNE != 0)
		{
			num ^= IEEGAOKKMNE.GetHashCode();
		}
		if (CAPFJNDIMAF != 0)
		{
			num ^= CAPFJNDIMAF.GetHashCode();
		}
		if (AEBPPLKJFOO != 0L)
		{
			num ^= AEBPPLKJFOO.GetHashCode();
		}
		if (OFCHBADIANN != 0)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (HDCOOJCBMDD != 0)
		{
			num ^= HDCOOJCBMDD.GetHashCode();
		}
		if (NAEJIDJEDKH != 0)
		{
			num ^= NAEJIDJEDKH.GetHashCode();
		}
		if (NEMJDIAGAFK != null)
		{
			num ^= EDBNKICOBAN.GetHashCode();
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
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KFAOLLJDPMP(KFAOLLJDPMP FAGMGGJEEDO)
		: this()
	{
		KFKFPLKEGOJ = FAGMGGJEEDO.KFKFPLKEGOJ;
		EAKBONDPAIC = FAGMGGJEEDO.EAKBONDPAIC;
		FCHIAIFPNMP = FAGMGGJEEDO.FCHIAIFPNMP;
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		COILFEHKBLF = FAGMGGJEEDO.COILFEHKBLF;
		LOJNGGLGEEC = FAGMGGJEEDO.LOJNGGLGEEC;
		NEMJDIAGAFK = ((FAGMGGJEEDO.NEMJDIAGAFK != null) ? FAGMGGJEEDO.NEMJDIAGAFK.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KFAOLLJDPMP()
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
	public KFAOLLJDPMP Clone()
	{
		return new KFAOLLJDPMP(this);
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
	public int CalculateSize()
	{
		int num = 0;
		if (IEEGAOKKMNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEEGAOKKMNE);
		}
		if (CAPFJNDIMAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CAPFJNDIMAF);
		}
		if (AEBPPLKJFOO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AEBPPLKJFOO);
		}
		if (OFCHBADIANN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OFCHBADIANN);
		}
		if (HDCOOJCBMDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDCOOJCBMDD);
		}
		if (NAEJIDJEDKH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NAEJIDJEDKH);
		}
		if (NEMJDIAGAFK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EDBNKICOBAN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KFAOLLJDPMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IEEGAOKKMNE != FAGMGGJEEDO.IEEGAOKKMNE)
		{
			return false;
		}
		if (CAPFJNDIMAF != FAGMGGJEEDO.CAPFJNDIMAF)
		{
			return false;
		}
		if (AEBPPLKJFOO != FAGMGGJEEDO.AEBPPLKJFOO)
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (HDCOOJCBMDD != FAGMGGJEEDO.HDCOOJCBMDD)
		{
			return false;
		}
		if (NAEJIDJEDKH != FAGMGGJEEDO.NAEJIDJEDKH)
		{
			return false;
		}
		if (!object.Equals(EDBNKICOBAN, FAGMGGJEEDO.EDBNKICOBAN))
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
				IEEGAOKKMNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CAPFJNDIMAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				AEBPPLKJFOO = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				OFCHBADIANN = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				HDCOOJCBMDD = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NAEJIDJEDKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (NEMJDIAGAFK == null)
				{
					EDBNKICOBAN = new DPPDHGNAPIL.MHHIIDBFNBJ();
				}
				NJLELAOLJLP.ReadMessage(EDBNKICOBAN);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KFAOLLJDPMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IEEGAOKKMNE != 0)
		{
			IEEGAOKKMNE = FAGMGGJEEDO.IEEGAOKKMNE;
		}
		if (FAGMGGJEEDO.CAPFJNDIMAF != 0)
		{
			CAPFJNDIMAF = FAGMGGJEEDO.CAPFJNDIMAF;
		}
		if (FAGMGGJEEDO.AEBPPLKJFOO != 0L)
		{
			AEBPPLKJFOO = FAGMGGJEEDO.AEBPPLKJFOO;
		}
		if (FAGMGGJEEDO.OFCHBADIANN != 0)
		{
			OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
		}
		if (FAGMGGJEEDO.HDCOOJCBMDD != 0)
		{
			HDCOOJCBMDD = FAGMGGJEEDO.HDCOOJCBMDD;
		}
		if (FAGMGGJEEDO.NAEJIDJEDKH != 0)
		{
			NAEJIDJEDKH = FAGMGGJEEDO.NAEJIDJEDKH;
		}
		if (FAGMGGJEEDO.NEMJDIAGAFK != null)
		{
			if (NEMJDIAGAFK == null)
			{
				EDBNKICOBAN = new DPPDHGNAPIL.MHHIIDBFNBJ();
			}
			EDBNKICOBAN.MergeFrom(FAGMGGJEEDO.EDBNKICOBAN);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IEEGAOKKMNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IEEGAOKKMNE);
		}
		if (CAPFJNDIMAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CAPFJNDIMAF);
		}
		if (AEBPPLKJFOO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(AEBPPLKJFOO);
		}
		if (OFCHBADIANN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(OFCHBADIANN);
		}
		if (HDCOOJCBMDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HDCOOJCBMDD);
		}
		if (NAEJIDJEDKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NAEJIDJEDKH);
		}
		if (NEMJDIAGAFK != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(EDBNKICOBAN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
