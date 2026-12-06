using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PPIFEDELPAI : IMessage<PPIFEDELPAI>, IMessage, IEquatable<PPIFEDELPAI>, IDeepCloneable<PPIFEDELPAI>, IBufferMessage, DJNHOCIIBMF
{
	public enum KFCLHLDACMF
	{
		None = 0,
		CandyCatch = 7,
		CardFlip = 8,
		Audition = 9,
		Motorcycle = 10,
		ButtGame = 11,
		Iwanna = 12
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class AAGALHPGGAE
	{
		public sealed class OFENBIIGIDE : IMessage<OFENBIIGIDE>, IMessage, IEquatable<OFENBIIGIDE>, IDeepCloneable<OFENBIIGIDE>, IBufferMessage
		{
			private static readonly MessageParser<OFENBIIGIDE> MMNJJHHIGGP = new MessageParser<OFENBIIGIDE>(() => new OFENBIIGIDE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EAJAAJCJIPE = 1;

			private uint JAGCAKOHMGF;

			public const int OKMLHDAHKMB = 2;

			private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

			private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<OFENBIIGIDE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PPIFEDELPAI.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BMEIDPOBFAE
			{
				get
				{
					return JAGCAKOHMGF;
				}
				set
				{
					JAGCAKOHMGF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as OFENBIIGIDE);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BMEIDPOBFAE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BMEIDPOBFAE);
				}
				NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, JEHNMJICHEL);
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
						BMEIDPOBFAE = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, JEHNMJICHEL);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OFENBIIGIDE()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BMEIDPOBFAE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BMEIDPOBFAE);
				}
				num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OFENBIIGIDE Clone()
			{
				return new OFENBIIGIDE(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(OFENBIIGIDE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BMEIDPOBFAE != 0)
					{
						BMEIDPOBFAE = FAGMGGJEEDO.BMEIDPOBFAE;
					}
					NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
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
			public bool Equals(OFENBIIGIDE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BMEIDPOBFAE != FAGMGGJEEDO.BMEIDPOBFAE)
				{
					return false;
				}
				if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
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
				if (BMEIDPOBFAE != 0)
				{
					num ^= BMEIDPOBFAE.GetHashCode();
				}
				num ^= CDLGLPAMBLK.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OFENBIIGIDE(OFENBIIGIDE FAGMGGJEEDO)
				: this()
			{
				JAGCAKOHMGF = FAGMGGJEEDO.JAGCAKOHMGF;
				NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class KGIHBHKPGKF : IMessage<KGIHBHKPGKF>, IMessage, IEquatable<KGIHBHKPGKF>, IDeepCloneable<KGIHBHKPGKF>, IBufferMessage
		{
			private static readonly MessageParser<KGIHBHKPGKF> MMNJJHHIGGP = new MessageParser<KGIHBHKPGKF>(() => new KGIHBHKPGKF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OGAPKMBIPOM = 1;

			private uint CKAJPHFPLLA;

			public const int PHPCAFFLKJA = 2;

			private uint EPKMKKOFDOF;

			public const int EAJAAJCJIPE = 3;

			private uint JAGCAKOHMGF;

			public const int OKMLHDAHKMB = 4;

			private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

			private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

			public const int DBNCAALCKIH = 5;

			private uint PNKCCNFENPH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<KGIHBHKPGKF> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PPIFEDELPAI.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint DNGKFEIIPPF
			{
				get
				{
					return CKAJPHFPLLA;
				}
				set
				{
					CKAJPHFPLLA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint PLELILHFDON
			{
				get
				{
					return EPKMKKOFDOF;
				}
				set
				{
					EPKMKKOFDOF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BMEIDPOBFAE
			{
				get
				{
					return JAGCAKOHMGF;
				}
				set
				{
					JAGCAKOHMGF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint CNFGGINPKPL
			{
				get
				{
					return PNKCCNFENPH;
				}
				set
				{
					PNKCCNFENPH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KGIHBHKPGKF Clone()
			{
				return new KGIHBHKPGKF(this);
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
				if (DNGKFEIIPPF != 0)
				{
					num ^= DNGKFEIIPPF.GetHashCode();
				}
				if (PLELILHFDON != 0)
				{
					num ^= PLELILHFDON.GetHashCode();
				}
				if (BMEIDPOBFAE != 0)
				{
					num ^= BMEIDPOBFAE.GetHashCode();
				}
				num ^= CDLGLPAMBLK.GetHashCode();
				if (CNFGGINPKPL != 0)
				{
					num ^= CNFGGINPKPL.GetHashCode();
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
				if (DNGKFEIIPPF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(DNGKFEIIPPF);
				}
				if (PLELILHFDON != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PLELILHFDON);
				}
				if (BMEIDPOBFAE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(BMEIDPOBFAE);
				}
				NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, JEHNMJICHEL);
				if (CNFGGINPKPL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(CNFGGINPKPL);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KGIHBHKPGKF(KGIHBHKPGKF FAGMGGJEEDO)
				: this()
			{
				CKAJPHFPLLA = FAGMGGJEEDO.CKAJPHFPLLA;
				EPKMKKOFDOF = FAGMGGJEEDO.EPKMKKOFDOF;
				JAGCAKOHMGF = FAGMGGJEEDO.JAGCAKOHMGF;
				NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
				PNKCCNFENPH = FAGMGGJEEDO.PNKCCNFENPH;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(KGIHBHKPGKF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.DNGKFEIIPPF != 0)
					{
						DNGKFEIIPPF = FAGMGGJEEDO.DNGKFEIIPPF;
					}
					if (FAGMGGJEEDO.PLELILHFDON != 0)
					{
						PLELILHFDON = FAGMGGJEEDO.PLELILHFDON;
					}
					if (FAGMGGJEEDO.BMEIDPOBFAE != 0)
					{
						BMEIDPOBFAE = FAGMGGJEEDO.BMEIDPOBFAE;
					}
					NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
					if (FAGMGGJEEDO.CNFGGINPKPL != 0)
					{
						CNFGGINPKPL = FAGMGGJEEDO.CNFGGINPKPL;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KGIHBHKPGKF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (DNGKFEIIPPF != FAGMGGJEEDO.DNGKFEIIPPF)
				{
					return false;
				}
				if (PLELILHFDON != FAGMGGJEEDO.PLELILHFDON)
				{
					return false;
				}
				if (BMEIDPOBFAE != FAGMGGJEEDO.BMEIDPOBFAE)
				{
					return false;
				}
				if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
				{
					return false;
				}
				if (CNFGGINPKPL != FAGMGGJEEDO.CNFGGINPKPL)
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
				return Equals(FAGMGGJEEDO as KGIHBHKPGKF);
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
				if (DNGKFEIIPPF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DNGKFEIIPPF);
				}
				if (PLELILHFDON != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PLELILHFDON);
				}
				if (BMEIDPOBFAE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BMEIDPOBFAE);
				}
				num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
				if (CNFGGINPKPL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CNFGGINPKPL);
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
						DNGKFEIIPPF = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						PLELILHFDON = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						BMEIDPOBFAE = NJLELAOLJLP.ReadUInt32();
						break;
					case 34u:
						NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, JEHNMJICHEL);
						break;
					case 40u:
						CNFGGINPKPL = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KGIHBHKPGKF()
			{
			}
		}

		public sealed class MOBBPIJDFEA : IMessage<MOBBPIJDFEA>, IMessage, IEquatable<MOBBPIJDFEA>, IDeepCloneable<MOBBPIJDFEA>, IBufferMessage
		{
			private static readonly MessageParser<MOBBPIJDFEA> MMNJJHHIGGP = new MessageParser<MOBBPIJDFEA>(() => new MOBBPIJDFEA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JPJGBDBCEKO = 1;

			private uint NDHGODCKPEF;

			public const int EAJAAJCJIPE = 2;

			private uint JAGCAKOHMGF;

			public const int OKMLHDAHKMB = 3;

			private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

			private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

			public const int FNIKMFHAIFO = 4;

			private uint ALMICNKEINB;

			public const int KILFLOJKIFF = 5;

			private uint CPOMHOBMMML;

			public const int MIFFBILCDDE = 6;

			private uint IAHMDEBMCGO;

			public const int JNOFDMJIFOI = 7;

			private ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB MONCONKOHJH;

			public const int JDAAEICCDFI = 8;

			private ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB JOHKIDNFCNG;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MOBBPIJDFEA> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PPIFEDELPAI.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint LCHOFBGEAPN
			{
				get
				{
					return NDHGODCKPEF;
				}
				set
				{
					NDHGODCKPEF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BMEIDPOBFAE
			{
				get
				{
					return JAGCAKOHMGF;
				}
				set
				{
					JAGCAKOHMGF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint HLFHBDDPINE
			{
				get
				{
					return ALMICNKEINB;
				}
				set
				{
					ALMICNKEINB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint ENKILIOJPPC
			{
				get
				{
					return CPOMHOBMMML;
				}
				set
				{
					CPOMHOBMMML = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OAOIPMFIBMJ
			{
				get
				{
					return IAHMDEBMCGO;
				}
				set
				{
					IAHMDEBMCGO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB ECEMADIAMOP
			{
				get
				{
					return MONCONKOHJH;
				}
				set
				{
					MONCONKOHJH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB FFIPOIFKPHB
			{
				get
				{
					return JOHKIDNFCNG;
				}
				set
				{
					JOHKIDNFCNG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(MOBBPIJDFEA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.LCHOFBGEAPN != 0)
					{
						LCHOFBGEAPN = FAGMGGJEEDO.LCHOFBGEAPN;
					}
					if (FAGMGGJEEDO.BMEIDPOBFAE != 0)
					{
						BMEIDPOBFAE = FAGMGGJEEDO.BMEIDPOBFAE;
					}
					NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
					if (FAGMGGJEEDO.HLFHBDDPINE != 0)
					{
						HLFHBDDPINE = FAGMGGJEEDO.HLFHBDDPINE;
					}
					if (FAGMGGJEEDO.ENKILIOJPPC != 0)
					{
						ENKILIOJPPC = FAGMGGJEEDO.ENKILIOJPPC;
					}
					if (FAGMGGJEEDO.OAOIPMFIBMJ != 0)
					{
						OAOIPMFIBMJ = FAGMGGJEEDO.OAOIPMFIBMJ;
					}
					if (FAGMGGJEEDO.ECEMADIAMOP != ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB.None)
					{
						ECEMADIAMOP = FAGMGGJEEDO.ECEMADIAMOP;
					}
					if (FAGMGGJEEDO.FFIPOIFKPHB != ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB.None)
					{
						FFIPOIFKPHB = FAGMGGJEEDO.FFIPOIFKPHB;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
						LCHOFBGEAPN = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						BMEIDPOBFAE = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
						NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, JEHNMJICHEL);
						break;
					case 32u:
						HLFHBDDPINE = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						ENKILIOJPPC = NJLELAOLJLP.ReadUInt32();
						break;
					case 48u:
						OAOIPMFIBMJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 56u:
						ECEMADIAMOP = (ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB)NJLELAOLJLP.ReadEnum();
						break;
					case 64u:
						FFIPOIFKPHB = (ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MOBBPIJDFEA Clone()
			{
				return new MOBBPIJDFEA(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MOBBPIJDFEA);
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
				if (LCHOFBGEAPN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(LCHOFBGEAPN);
				}
				if (BMEIDPOBFAE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(BMEIDPOBFAE);
				}
				NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, JEHNMJICHEL);
				if (HLFHBDDPINE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(HLFHBDDPINE);
				}
				if (ENKILIOJPPC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(ENKILIOJPPC);
				}
				if (OAOIPMFIBMJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteUInt32(OAOIPMFIBMJ);
				}
				if (ECEMADIAMOP != ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB.None)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteEnum((int)ECEMADIAMOP);
				}
				if (FFIPOIFKPHB != ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB.None)
				{
					PIDKCNDGKEF.WriteRawTag(64);
					PIDKCNDGKEF.WriteEnum((int)FFIPOIFKPHB);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MOBBPIJDFEA()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MOBBPIJDFEA(MOBBPIJDFEA FAGMGGJEEDO)
				: this()
			{
				NDHGODCKPEF = FAGMGGJEEDO.NDHGODCKPEF;
				JAGCAKOHMGF = FAGMGGJEEDO.JAGCAKOHMGF;
				NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
				ALMICNKEINB = FAGMGGJEEDO.ALMICNKEINB;
				CPOMHOBMMML = FAGMGGJEEDO.CPOMHOBMMML;
				IAHMDEBMCGO = FAGMGGJEEDO.IAHMDEBMCGO;
				MONCONKOHJH = FAGMGGJEEDO.MONCONKOHJH;
				JOHKIDNFCNG = FAGMGGJEEDO.JOHKIDNFCNG;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (LCHOFBGEAPN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LCHOFBGEAPN);
				}
				if (BMEIDPOBFAE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BMEIDPOBFAE);
				}
				num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
				if (HLFHBDDPINE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HLFHBDDPINE);
				}
				if (ENKILIOJPPC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ENKILIOJPPC);
				}
				if (OAOIPMFIBMJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OAOIPMFIBMJ);
				}
				if (ECEMADIAMOP != ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)ECEMADIAMOP);
				}
				if (FFIPOIFKPHB != ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)FFIPOIFKPHB);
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
				if (LCHOFBGEAPN != 0)
				{
					num ^= LCHOFBGEAPN.GetHashCode();
				}
				if (BMEIDPOBFAE != 0)
				{
					num ^= BMEIDPOBFAE.GetHashCode();
				}
				num ^= CDLGLPAMBLK.GetHashCode();
				if (HLFHBDDPINE != 0)
				{
					num ^= HLFHBDDPINE.GetHashCode();
				}
				if (ENKILIOJPPC != 0)
				{
					num ^= ENKILIOJPPC.GetHashCode();
				}
				if (OAOIPMFIBMJ != 0)
				{
					num ^= OAOIPMFIBMJ.GetHashCode();
				}
				if (ECEMADIAMOP != ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB.None)
				{
					num ^= ECEMADIAMOP.GetHashCode();
				}
				if (FFIPOIFKPHB != ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB.None)
				{
					num ^= FFIPOIFKPHB.GetHashCode();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(MOBBPIJDFEA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (LCHOFBGEAPN != FAGMGGJEEDO.LCHOFBGEAPN)
				{
					return false;
				}
				if (BMEIDPOBFAE != FAGMGGJEEDO.BMEIDPOBFAE)
				{
					return false;
				}
				if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
				{
					return false;
				}
				if (HLFHBDDPINE != FAGMGGJEEDO.HLFHBDDPINE)
				{
					return false;
				}
				if (ENKILIOJPPC != FAGMGGJEEDO.ENKILIOJPPC)
				{
					return false;
				}
				if (OAOIPMFIBMJ != FAGMGGJEEDO.OAOIPMFIBMJ)
				{
					return false;
				}
				if (ECEMADIAMOP != FAGMGGJEEDO.ECEMADIAMOP)
				{
					return false;
				}
				if (FFIPOIFKPHB != FAGMGGJEEDO.FFIPOIFKPHB)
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

		public sealed class LOAIEFCJNIO : IMessage<LOAIEFCJNIO>, IMessage, IEquatable<LOAIEFCJNIO>, IDeepCloneable<LOAIEFCJNIO>, IBufferMessage
		{
			private static readonly MessageParser<LOAIEFCJNIO> MMNJJHHIGGP = new MessageParser<LOAIEFCJNIO>(() => new LOAIEFCJNIO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JHNFLJGMLJN = 1;

			private uint OCCELBOOKHD;

			public const int PAPBIICMMKG = 2;

			private uint CADDNOKDLNA;

			public const int FGFEOLPOEKA = 3;

			private uint BDIFCOGBKMD;

			public const int BGFAHOJDMCG = 4;

			private uint PELCBABCLJN;

			public const int AGOGJFAJEPL = 5;

			private uint OFILFGFIOOE;

			public const int CGCIEAKHFGJ = 6;

			private uint DBMEBBDEEBI;

			public const int DABEKODAGDH = 7;

			private uint FHMKMPCONGN;

			public const int KGALHFKILGA = 8;

			private uint HHECLFLJADO;

			public const int DBNCAALCKIH = 9;

			private uint PNKCCNFENPH;

			public const int CLBDKGGIIGK = 10;

			private uint CILLLGLGPHK;

			public const int FEMFMMHEPND = 11;

			private static readonly FieldCodec<uint> MLHEIKFAFLH = FieldCodec.ForUInt32(90u);

			private readonly RepeatedField<uint> GPALEMEOPNB = new RepeatedField<uint>();

			public const int MNMHIACHKNG = 12;

			private static readonly FieldCodec<uint> MBDNONNNIFL = FieldCodec.ForUInt32(98u);

			private readonly RepeatedField<uint> GJPENNJNDBA = new RepeatedField<uint>();

			public const int MBPMHKADNLP = 13;

			private uint KKEHMMGGDEB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<LOAIEFCJNIO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PPIFEDELPAI.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint FHGFCABIMMN
			{
				get
				{
					return OCCELBOOKHD;
				}
				set
				{
					OCCELBOOKHD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint HHFAGJINOGO
			{
				get
				{
					return CADDNOKDLNA;
				}
				set
				{
					CADDNOKDLNA = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint LFBGOBBCKDE
			{
				get
				{
					return BDIFCOGBKMD;
				}
				set
				{
					BDIFCOGBKMD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BJCALOFODFC
			{
				get
				{
					return PELCBABCLJN;
				}
				set
				{
					PELCBABCLJN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint CBIMAIIILPB
			{
				get
				{
					return OFILFGFIOOE;
				}
				set
				{
					OFILFGFIOOE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint EMCDIMLELLA
			{
				get
				{
					return DBMEBBDEEBI;
				}
				set
				{
					DBMEBBDEEBI = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint CHFHKLJOIHI
			{
				get
				{
					return FHMKMPCONGN;
				}
				set
				{
					FHMKMPCONGN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint MMCOOLJKKEJ
			{
				get
				{
					return HHECLFLJADO;
				}
				set
				{
					HHECLFLJADO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint CNFGGINPKPL
			{
				get
				{
					return PNKCCNFENPH;
				}
				set
				{
					PNKCCNFENPH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint EMBCIGDFDOG
			{
				get
				{
					return CILLLGLGPHK;
				}
				set
				{
					CILLLGLGPHK = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> IGGMDFIFEJF => GPALEMEOPNB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> OEACFCPECHE => GJPENNJNDBA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint PEKNBPKFMBB
			{
				get
				{
					return KKEHMMGGDEB;
				}
				set
				{
					KKEHMMGGDEB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LOAIEFCJNIO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.FHGFCABIMMN != 0)
					{
						FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
					}
					if (FAGMGGJEEDO.HHFAGJINOGO != 0)
					{
						HHFAGJINOGO = FAGMGGJEEDO.HHFAGJINOGO;
					}
					if (FAGMGGJEEDO.LFBGOBBCKDE != 0)
					{
						LFBGOBBCKDE = FAGMGGJEEDO.LFBGOBBCKDE;
					}
					if (FAGMGGJEEDO.BJCALOFODFC != 0)
					{
						BJCALOFODFC = FAGMGGJEEDO.BJCALOFODFC;
					}
					if (FAGMGGJEEDO.CBIMAIIILPB != 0)
					{
						CBIMAIIILPB = FAGMGGJEEDO.CBIMAIIILPB;
					}
					if (FAGMGGJEEDO.EMCDIMLELLA != 0)
					{
						EMCDIMLELLA = FAGMGGJEEDO.EMCDIMLELLA;
					}
					if (FAGMGGJEEDO.CHFHKLJOIHI != 0)
					{
						CHFHKLJOIHI = FAGMGGJEEDO.CHFHKLJOIHI;
					}
					if (FAGMGGJEEDO.MMCOOLJKKEJ != 0)
					{
						MMCOOLJKKEJ = FAGMGGJEEDO.MMCOOLJKKEJ;
					}
					if (FAGMGGJEEDO.CNFGGINPKPL != 0)
					{
						CNFGGINPKPL = FAGMGGJEEDO.CNFGGINPKPL;
					}
					if (FAGMGGJEEDO.EMBCIGDFDOG != 0)
					{
						EMBCIGDFDOG = FAGMGGJEEDO.EMBCIGDFDOG;
					}
					GPALEMEOPNB.Add(FAGMGGJEEDO.GPALEMEOPNB);
					GJPENNJNDBA.Add(FAGMGGJEEDO.GJPENNJNDBA);
					if (FAGMGGJEEDO.PEKNBPKFMBB != 0)
					{
						PEKNBPKFMBB = FAGMGGJEEDO.PEKNBPKFMBB;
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LOAIEFCJNIO(LOAIEFCJNIO FAGMGGJEEDO)
				: this()
			{
				OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
				CADDNOKDLNA = FAGMGGJEEDO.CADDNOKDLNA;
				BDIFCOGBKMD = FAGMGGJEEDO.BDIFCOGBKMD;
				PELCBABCLJN = FAGMGGJEEDO.PELCBABCLJN;
				OFILFGFIOOE = FAGMGGJEEDO.OFILFGFIOOE;
				DBMEBBDEEBI = FAGMGGJEEDO.DBMEBBDEEBI;
				FHMKMPCONGN = FAGMGGJEEDO.FHMKMPCONGN;
				HHECLFLJADO = FAGMGGJEEDO.HHECLFLJADO;
				PNKCCNFENPH = FAGMGGJEEDO.PNKCCNFENPH;
				CILLLGLGPHK = FAGMGGJEEDO.CILLLGLGPHK;
				GPALEMEOPNB = FAGMGGJEEDO.GPALEMEOPNB.Clone();
				GJPENNJNDBA = FAGMGGJEEDO.GJPENNJNDBA.Clone();
				KKEHMMGGDEB = FAGMGGJEEDO.KKEHMMGGDEB;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (FHGFCABIMMN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
				}
				if (HHFAGJINOGO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HHFAGJINOGO);
				}
				if (LFBGOBBCKDE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LFBGOBBCKDE);
				}
				if (BJCALOFODFC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJCALOFODFC);
				}
				if (CBIMAIIILPB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CBIMAIIILPB);
				}
				if (EMCDIMLELLA != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EMCDIMLELLA);
				}
				if (CHFHKLJOIHI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CHFHKLJOIHI);
				}
				if (MMCOOLJKKEJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MMCOOLJKKEJ);
				}
				if (CNFGGINPKPL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CNFGGINPKPL);
				}
				if (EMBCIGDFDOG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EMBCIGDFDOG);
				}
				num += GPALEMEOPNB.CalculateSize(MLHEIKFAFLH);
				num += GJPENNJNDBA.CalculateSize(MBDNONNNIFL);
				if (PEKNBPKFMBB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PEKNBPKFMBB);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LOAIEFCJNIO Clone()
			{
				return new LOAIEFCJNIO(this);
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
						FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						HHFAGJINOGO = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						LFBGOBBCKDE = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						BJCALOFODFC = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						CBIMAIIILPB = NJLELAOLJLP.ReadUInt32();
						break;
					case 48u:
						EMCDIMLELLA = NJLELAOLJLP.ReadUInt32();
						break;
					case 56u:
						CHFHKLJOIHI = NJLELAOLJLP.ReadUInt32();
						break;
					case 64u:
						MMCOOLJKKEJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 72u:
						CNFGGINPKPL = NJLELAOLJLP.ReadUInt32();
						break;
					case 80u:
						EMBCIGDFDOG = NJLELAOLJLP.ReadUInt32();
						break;
					case 88u:
					case 90u:
						GPALEMEOPNB.AddEntriesFrom(ref NJLELAOLJLP, MLHEIKFAFLH);
						break;
					case 96u:
					case 98u:
						GJPENNJNDBA.AddEntriesFrom(ref NJLELAOLJLP, MBDNONNNIFL);
						break;
					case 104u:
						PEKNBPKFMBB = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (FHGFCABIMMN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
				}
				if (HHFAGJINOGO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(HHFAGJINOGO);
				}
				if (LFBGOBBCKDE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(LFBGOBBCKDE);
				}
				if (BJCALOFODFC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(BJCALOFODFC);
				}
				if (CBIMAIIILPB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(CBIMAIIILPB);
				}
				if (EMCDIMLELLA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteUInt32(EMCDIMLELLA);
				}
				if (CHFHKLJOIHI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteUInt32(CHFHKLJOIHI);
				}
				if (MMCOOLJKKEJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(64);
					PIDKCNDGKEF.WriteUInt32(MMCOOLJKKEJ);
				}
				if (CNFGGINPKPL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(72);
					PIDKCNDGKEF.WriteUInt32(CNFGGINPKPL);
				}
				if (EMBCIGDFDOG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(80);
					PIDKCNDGKEF.WriteUInt32(EMBCIGDFDOG);
				}
				GPALEMEOPNB.WriteTo(ref PIDKCNDGKEF, MLHEIKFAFLH);
				GJPENNJNDBA.WriteTo(ref PIDKCNDGKEF, MBDNONNNIFL);
				if (PEKNBPKFMBB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(104);
					PIDKCNDGKEF.WriteUInt32(PEKNBPKFMBB);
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
				if (FHGFCABIMMN != 0)
				{
					num ^= FHGFCABIMMN.GetHashCode();
				}
				if (HHFAGJINOGO != 0)
				{
					num ^= HHFAGJINOGO.GetHashCode();
				}
				if (LFBGOBBCKDE != 0)
				{
					num ^= LFBGOBBCKDE.GetHashCode();
				}
				if (BJCALOFODFC != 0)
				{
					num ^= BJCALOFODFC.GetHashCode();
				}
				if (CBIMAIIILPB != 0)
				{
					num ^= CBIMAIIILPB.GetHashCode();
				}
				if (EMCDIMLELLA != 0)
				{
					num ^= EMCDIMLELLA.GetHashCode();
				}
				if (CHFHKLJOIHI != 0)
				{
					num ^= CHFHKLJOIHI.GetHashCode();
				}
				if (MMCOOLJKKEJ != 0)
				{
					num ^= MMCOOLJKKEJ.GetHashCode();
				}
				if (CNFGGINPKPL != 0)
				{
					num ^= CNFGGINPKPL.GetHashCode();
				}
				if (EMBCIGDFDOG != 0)
				{
					num ^= EMBCIGDFDOG.GetHashCode();
				}
				num ^= GPALEMEOPNB.GetHashCode();
				num ^= GJPENNJNDBA.GetHashCode();
				if (PEKNBPKFMBB != 0)
				{
					num ^= PEKNBPKFMBB.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LOAIEFCJNIO()
			{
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
				return Equals(FAGMGGJEEDO as LOAIEFCJNIO);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(LOAIEFCJNIO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
				{
					return false;
				}
				if (HHFAGJINOGO != FAGMGGJEEDO.HHFAGJINOGO)
				{
					return false;
				}
				if (LFBGOBBCKDE != FAGMGGJEEDO.LFBGOBBCKDE)
				{
					return false;
				}
				if (BJCALOFODFC != FAGMGGJEEDO.BJCALOFODFC)
				{
					return false;
				}
				if (CBIMAIIILPB != FAGMGGJEEDO.CBIMAIIILPB)
				{
					return false;
				}
				if (EMCDIMLELLA != FAGMGGJEEDO.EMCDIMLELLA)
				{
					return false;
				}
				if (CHFHKLJOIHI != FAGMGGJEEDO.CHFHKLJOIHI)
				{
					return false;
				}
				if (MMCOOLJKKEJ != FAGMGGJEEDO.MMCOOLJKKEJ)
				{
					return false;
				}
				if (CNFGGINPKPL != FAGMGGJEEDO.CNFGGINPKPL)
				{
					return false;
				}
				if (EMBCIGDFDOG != FAGMGGJEEDO.EMBCIGDFDOG)
				{
					return false;
				}
				if (!GPALEMEOPNB.Equals(FAGMGGJEEDO.GPALEMEOPNB))
				{
					return false;
				}
				if (!GJPENNJNDBA.Equals(FAGMGGJEEDO.GJPENNJNDBA))
				{
					return false;
				}
				if (PEKNBPKFMBB != FAGMGGJEEDO.PEKNBPKFMBB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class LIPMOIIICND : IMessage<LIPMOIIICND>, IMessage, IEquatable<LIPMOIIICND>, IDeepCloneable<LIPMOIIICND>, IBufferMessage
		{
			private static readonly MessageParser<LIPMOIIICND> MMNJJHHIGGP = new MessageParser<LIPMOIIICND>(() => new LIPMOIIICND());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OHDLDDKACKN = 1;

			private GLEEELENEEF OHEKKFEFIIN;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<LIPMOIIICND> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PPIFEDELPAI.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GLEEELENEEF KMJFHKHIHJC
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
						KMJFHKHIHJC = (GLEEELENEEF)NJLELAOLJLP.ReadEnum();
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LIPMOIIICND Clone()
			{
				return new LIPMOIIICND(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (KMJFHKHIHJC != GLEEELENEEF.MiniGameNone)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)KMJFHKHIHJC);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LIPMOIIICND()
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
				if (KMJFHKHIHJC != GLEEELENEEF.MiniGameNone)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)KMJFHKHIHJC);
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
				return Equals(FAGMGGJEEDO as LIPMOIIICND);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LIPMOIIICND(LIPMOIIICND FAGMGGJEEDO)
				: this()
			{
				OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (KMJFHKHIHJC != GLEEELENEEF.MiniGameNone)
				{
					num ^= KMJFHKHIHJC.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LIPMOIIICND FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.KMJFHKHIHJC != GLEEELENEEF.MiniGameNone)
					{
						KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LIPMOIIICND FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		public sealed class NOGJCENJLII : IMessage<NOGJCENJLII>, IMessage, IEquatable<NOGJCENJLII>, IDeepCloneable<NOGJCENJLII>, IBufferMessage
		{
			private static readonly MessageParser<NOGJCENJLII> MMNJJHHIGGP = new MessageParser<NOGJCENJLII>(() => new NOGJCENJLII());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OHDLDDKACKN = 1;

			private GLEEELENEEF OHEKKFEFIIN;

			public const int KCHOHIOIEMK = 2;

			private uint JNGMPMPOBIA;

			public const int MIFOLFDEMMN = 3;

			private uint AOGPKDLHNEP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<NOGJCENJLII> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => PPIFEDELPAI.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GLEEELENEEF KMJFHKHIHJC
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
			public uint CPNDFIDKOMJ
			{
				get
				{
					return JNGMPMPOBIA;
				}
				set
				{
					JNGMPMPOBIA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint HCBPPNMEPIP
			{
				get
				{
					return AOGPKDLHNEP;
				}
				set
				{
					AOGPKDLHNEP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (KMJFHKHIHJC != GLEEELENEEF.MiniGameNone)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)KMJFHKHIHJC);
				}
				if (CPNDFIDKOMJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(CPNDFIDKOMJ);
				}
				if (HCBPPNMEPIP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(HCBPPNMEPIP);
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
			public int CalculateSize()
			{
				int num = 0;
				if (KMJFHKHIHJC != GLEEELENEEF.MiniGameNone)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)KMJFHKHIHJC);
				}
				if (CPNDFIDKOMJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CPNDFIDKOMJ);
				}
				if (HCBPPNMEPIP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HCBPPNMEPIP);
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
				if (KMJFHKHIHJC != GLEEELENEEF.MiniGameNone)
				{
					num ^= KMJFHKHIHJC.GetHashCode();
				}
				if (CPNDFIDKOMJ != 0)
				{
					num ^= CPNDFIDKOMJ.GetHashCode();
				}
				if (HCBPPNMEPIP != 0)
				{
					num ^= HCBPPNMEPIP.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NOGJCENJLII FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.KMJFHKHIHJC != GLEEELENEEF.MiniGameNone)
					{
						KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
					}
					if (FAGMGGJEEDO.CPNDFIDKOMJ != 0)
					{
						CPNDFIDKOMJ = FAGMGGJEEDO.CPNDFIDKOMJ;
					}
					if (FAGMGGJEEDO.HCBPPNMEPIP != 0)
					{
						HCBPPNMEPIP = FAGMGGJEEDO.HCBPPNMEPIP;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NOGJCENJLII()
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
				return Equals(FAGMGGJEEDO as NOGJCENJLII);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NOGJCENJLII(NOGJCENJLII FAGMGGJEEDO)
				: this()
			{
				OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
				JNGMPMPOBIA = FAGMGGJEEDO.JNGMPMPOBIA;
				AOGPKDLHNEP = FAGMGGJEEDO.AOGPKDLHNEP;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NOGJCENJLII Clone()
			{
				return new NOGJCENJLII(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NOGJCENJLII FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
				{
					return false;
				}
				if (CPNDFIDKOMJ != FAGMGGJEEDO.CPNDFIDKOMJ)
				{
					return false;
				}
				if (HCBPPNMEPIP != FAGMGGJEEDO.HCBPPNMEPIP)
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
						KMJFHKHIHJC = (GLEEELENEEF)NJLELAOLJLP.ReadEnum();
						break;
					case 16u:
						CPNDFIDKOMJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						HCBPPNMEPIP = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<PPIFEDELPAI> MMNJJHHIGGP = new MessageParser<PPIFEDELPAI>(() => new PPIFEDELPAI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int KKCODGOKNFC = 2;

	private uint MBCKKJCEDDP;

	public const int LKMFBFFEDAK = 3;

	private uint JIBLHLBHOCC;

	public const int LGJGEALGIBK = 4;

	private uint JCGGNJMJEHE;

	public const int LEPEBGPPIHA = 5;

	private uint PHGIBNINHOG;

	public const int BCBLOBGAODH = 6;

	private static readonly FieldCodec<uint> HMAMLFLDOBG = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> IMLDNLIBBHC = new RepeatedField<uint>();

	public const int JCJFCBPGDJN = 7;

	public const int EIJDCLCEACI = 8;

	public const int GAAHJDPBDCH = 9;

	public const int PEMDBFOMAEL = 10;

	public const int MNNNLINJILI = 11;

	public const int GHFBLBNOOGE = 12;

	private object IPBAMDFKMMK;

	private KFCLHLDACMF MGHIEIPIEPH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PPIFEDELPAI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(107);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HGECGHMPGJA
	{
		get
		{
			return MBCKKJCEDDP;
		}
		set
		{
			MBCKKJCEDDP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public uint OOPCDMFNNIE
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
	public uint JPHBINHCMEL
	{
		get
		{
			return PHGIBNINHOG;
		}
		set
		{
			PHGIBNINHOG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> CLNNKKGPLNE => IMLDNLIBBHC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AAGALHPGGAE.OFENBIIGIDE OILFOMOCDLP
	{
		get
		{
			if (MGHIEIPIEPH != KFCLHLDACMF.CandyCatch)
			{
				return null;
			}
			return (AAGALHPGGAE.OFENBIIGIDE)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? KFCLHLDACMF.CandyCatch : KFCLHLDACMF.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AAGALHPGGAE.KGIHBHKPGKF DDOLBPDKLFN
	{
		get
		{
			if (MGHIEIPIEPH != KFCLHLDACMF.CardFlip)
			{
				return null;
			}
			return (AAGALHPGGAE.KGIHBHKPGKF)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? KFCLHLDACMF.CardFlip : KFCLHLDACMF.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AAGALHPGGAE.MOBBPIJDFEA PFHIABDKLIL
	{
		get
		{
			if (MGHIEIPIEPH != KFCLHLDACMF.Audition)
			{
				return null;
			}
			return (AAGALHPGGAE.MOBBPIJDFEA)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? KFCLHLDACMF.Audition : KFCLHLDACMF.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AAGALHPGGAE.LOAIEFCJNIO FFALIINJPKO
	{
		get
		{
			if (MGHIEIPIEPH != KFCLHLDACMF.Motorcycle)
			{
				return null;
			}
			return (AAGALHPGGAE.LOAIEFCJNIO)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? KFCLHLDACMF.Motorcycle : KFCLHLDACMF.None);
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AAGALHPGGAE.LIPMOIIICND NIDJBJPFACB
	{
		get
		{
			if (MGHIEIPIEPH != KFCLHLDACMF.ButtGame)
			{
				return null;
			}
			return (AAGALHPGGAE.LIPMOIIICND)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? KFCLHLDACMF.ButtGame : KFCLHLDACMF.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AAGALHPGGAE.NOGJCENJLII DGIHHMGPIGH
	{
		get
		{
			if (MGHIEIPIEPH != KFCLHLDACMF.Iwanna)
			{
				return null;
			}
			return (AAGALHPGGAE.NOGJCENJLII)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? KFCLHLDACMF.Iwanna : KFCLHLDACMF.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFCLHLDACMF IEFGLJHAPNI => MGHIEIPIEPH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (HGECGHMPGJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HGECGHMPGJA);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (JPHBINHCMEL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JPHBINHCMEL);
		}
		IMLDNLIBBHC.WriteTo(ref PIDKCNDGKEF, HMAMLFLDOBG);
		if (MGHIEIPIEPH == KFCLHLDACMF.CandyCatch)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(OILFOMOCDLP);
		}
		if (MGHIEIPIEPH == KFCLHLDACMF.CardFlip)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(DDOLBPDKLFN);
		}
		if (MGHIEIPIEPH == KFCLHLDACMF.Audition)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(PFHIABDKLIL);
		}
		if (MGHIEIPIEPH == KFCLHLDACMF.Motorcycle)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(FFALIINJPKO);
		}
		if (MGHIEIPIEPH == KFCLHLDACMF.ButtGame)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(NIDJBJPFACB);
		}
		if (MGHIEIPIEPH == KFCLHLDACMF.Iwanna)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(DGIHHMGPIGH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 23255u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (HGECGHMPGJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGECGHMPGJA);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (JPHBINHCMEL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPHBINHCMEL);
		}
		num += IMLDNLIBBHC.CalculateSize(HMAMLFLDOBG);
		if (MGHIEIPIEPH == KFCLHLDACMF.CandyCatch)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OILFOMOCDLP);
		}
		if (MGHIEIPIEPH == KFCLHLDACMF.CardFlip)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DDOLBPDKLFN);
		}
		if (MGHIEIPIEPH == KFCLHLDACMF.Audition)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PFHIABDKLIL);
		}
		if (MGHIEIPIEPH == KFCLHLDACMF.Motorcycle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFALIINJPKO);
		}
		if (MGHIEIPIEPH == KFCLHLDACMF.ButtGame)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NIDJBJPFACB);
		}
		if (MGHIEIPIEPH == KFCLHLDACMF.Iwanna)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DGIHHMGPIGH);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PPIFEDELPAI Clone()
	{
		return new PPIFEDELPAI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PPIFEDELPAI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PPIFEDELPAI(PPIFEDELPAI FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		MBCKKJCEDDP = FAGMGGJEEDO.MBCKKJCEDDP;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		PHGIBNINHOG = FAGMGGJEEDO.PHGIBNINHOG;
		IMLDNLIBBHC = FAGMGGJEEDO.IMLDNLIBBHC.Clone();
		switch (FAGMGGJEEDO.IEFGLJHAPNI)
		{
		case KFCLHLDACMF.CandyCatch:
			OILFOMOCDLP = FAGMGGJEEDO.OILFOMOCDLP.Clone();
			break;
		case KFCLHLDACMF.CardFlip:
			DDOLBPDKLFN = FAGMGGJEEDO.DDOLBPDKLFN.Clone();
			break;
		case KFCLHLDACMF.Audition:
			PFHIABDKLIL = FAGMGGJEEDO.PFHIABDKLIL.Clone();
			break;
		case KFCLHLDACMF.Motorcycle:
			FFALIINJPKO = FAGMGGJEEDO.FFALIINJPKO.Clone();
			break;
		case KFCLHLDACMF.ButtGame:
			NIDJBJPFACB = FAGMGGJEEDO.NIDJBJPFACB.Clone();
			break;
		case KFCLHLDACMF.Iwanna:
			DGIHHMGPIGH = FAGMGGJEEDO.DGIHHMGPIGH.Clone();
			break;
		}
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HGECGHMPGJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JPHBINHCMEL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				IMLDNLIBBHC.AddEntriesFrom(ref NJLELAOLJLP, HMAMLFLDOBG);
				break;
			case 58u:
			{
				AAGALHPGGAE.OFENBIIGIDE oFENBIIGIDE = new AAGALHPGGAE.OFENBIIGIDE();
				if (MGHIEIPIEPH == KFCLHLDACMF.CandyCatch)
				{
					oFENBIIGIDE.MergeFrom(OILFOMOCDLP);
				}
				NJLELAOLJLP.ReadMessage(oFENBIIGIDE);
				OILFOMOCDLP = oFENBIIGIDE;
				break;
			}
			case 66u:
			{
				AAGALHPGGAE.KGIHBHKPGKF kGIHBHKPGKF = new AAGALHPGGAE.KGIHBHKPGKF();
				if (MGHIEIPIEPH == KFCLHLDACMF.CardFlip)
				{
					kGIHBHKPGKF.MergeFrom(DDOLBPDKLFN);
				}
				NJLELAOLJLP.ReadMessage(kGIHBHKPGKF);
				DDOLBPDKLFN = kGIHBHKPGKF;
				break;
			}
			case 74u:
			{
				AAGALHPGGAE.MOBBPIJDFEA mOBBPIJDFEA = new AAGALHPGGAE.MOBBPIJDFEA();
				if (MGHIEIPIEPH == KFCLHLDACMF.Audition)
				{
					mOBBPIJDFEA.MergeFrom(PFHIABDKLIL);
				}
				NJLELAOLJLP.ReadMessage(mOBBPIJDFEA);
				PFHIABDKLIL = mOBBPIJDFEA;
				break;
			}
			case 82u:
			{
				AAGALHPGGAE.LOAIEFCJNIO lOAIEFCJNIO = new AAGALHPGGAE.LOAIEFCJNIO();
				if (MGHIEIPIEPH == KFCLHLDACMF.Motorcycle)
				{
					lOAIEFCJNIO.MergeFrom(FFALIINJPKO);
				}
				NJLELAOLJLP.ReadMessage(lOAIEFCJNIO);
				FFALIINJPKO = lOAIEFCJNIO;
				break;
			}
			case 90u:
			{
				AAGALHPGGAE.LIPMOIIICND lIPMOIIICND = new AAGALHPGGAE.LIPMOIIICND();
				if (MGHIEIPIEPH == KFCLHLDACMF.ButtGame)
				{
					lIPMOIIICND.MergeFrom(NIDJBJPFACB);
				}
				NJLELAOLJLP.ReadMessage(lIPMOIIICND);
				NIDJBJPFACB = lIPMOIIICND;
				break;
			}
			case 98u:
			{
				AAGALHPGGAE.NOGJCENJLII nOGJCENJLII = new AAGALHPGGAE.NOGJCENJLII();
				if (MGHIEIPIEPH == KFCLHLDACMF.Iwanna)
				{
					nOGJCENJLII.MergeFrom(DGIHHMGPIGH);
				}
				NJLELAOLJLP.ReadMessage(nOGJCENJLII);
				DGIHHMGPIGH = nOGJCENJLII;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (HGECGHMPGJA != 0)
		{
			num ^= HGECGHMPGJA.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (JPHBINHCMEL != 0)
		{
			num ^= JPHBINHCMEL.GetHashCode();
		}
		num ^= IMLDNLIBBHC.GetHashCode();
		if (MGHIEIPIEPH == KFCLHLDACMF.CandyCatch)
		{
			num ^= OILFOMOCDLP.GetHashCode();
		}
		if (MGHIEIPIEPH == KFCLHLDACMF.CardFlip)
		{
			num ^= DDOLBPDKLFN.GetHashCode();
		}
		if (MGHIEIPIEPH == KFCLHLDACMF.Audition)
		{
			num ^= PFHIABDKLIL.GetHashCode();
		}
		if (MGHIEIPIEPH == KFCLHLDACMF.Motorcycle)
		{
			num ^= FFALIINJPKO.GetHashCode();
		}
		if (MGHIEIPIEPH == KFCLHLDACMF.ButtGame)
		{
			num ^= NIDJBJPFACB.GetHashCode();
		}
		if (MGHIEIPIEPH == KFCLHLDACMF.Iwanna)
		{
			num ^= DGIHHMGPIGH.GetHashCode();
		}
		num ^= (int)MGHIEIPIEPH;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PPIFEDELPAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (HGECGHMPGJA != FAGMGGJEEDO.HGECGHMPGJA)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (JPHBINHCMEL != FAGMGGJEEDO.JPHBINHCMEL)
		{
			return false;
		}
		if (!IMLDNLIBBHC.Equals(FAGMGGJEEDO.IMLDNLIBBHC))
		{
			return false;
		}
		if (!object.Equals(OILFOMOCDLP, FAGMGGJEEDO.OILFOMOCDLP))
		{
			return false;
		}
		if (!object.Equals(DDOLBPDKLFN, FAGMGGJEEDO.DDOLBPDKLFN))
		{
			return false;
		}
		if (!object.Equals(PFHIABDKLIL, FAGMGGJEEDO.PFHIABDKLIL))
		{
			return false;
		}
		if (!object.Equals(FFALIINJPKO, FAGMGGJEEDO.FFALIINJPKO))
		{
			return false;
		}
		if (!object.Equals(NIDJBJPFACB, FAGMGGJEEDO.NIDJBJPFACB))
		{
			return false;
		}
		if (!object.Equals(DGIHHMGPIGH, FAGMGGJEEDO.DGIHHMGPIGH))
		{
			return false;
		}
		if (IEFGLJHAPNI != FAGMGGJEEDO.IEFGLJHAPNI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PPIFEDELPAI()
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
	public void AKOKLCPIBAD()
	{
		MGHIEIPIEPH = KFCLHLDACMF.None;
		IPBAMDFKMMK = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PPIFEDELPAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
		{
			FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
		}
		if (FAGMGGJEEDO.HGECGHMPGJA != 0)
		{
			HGECGHMPGJA = FAGMGGJEEDO.HGECGHMPGJA;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
		{
			OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
		}
		if (FAGMGGJEEDO.JPHBINHCMEL != 0)
		{
			JPHBINHCMEL = FAGMGGJEEDO.JPHBINHCMEL;
		}
		IMLDNLIBBHC.Add(FAGMGGJEEDO.IMLDNLIBBHC);
		switch (FAGMGGJEEDO.IEFGLJHAPNI)
		{
		case KFCLHLDACMF.CandyCatch:
			if (OILFOMOCDLP == null)
			{
				OILFOMOCDLP = new AAGALHPGGAE.OFENBIIGIDE();
			}
			OILFOMOCDLP.MergeFrom(FAGMGGJEEDO.OILFOMOCDLP);
			break;
		case KFCLHLDACMF.CardFlip:
			if (DDOLBPDKLFN == null)
			{
				DDOLBPDKLFN = new AAGALHPGGAE.KGIHBHKPGKF();
			}
			DDOLBPDKLFN.MergeFrom(FAGMGGJEEDO.DDOLBPDKLFN);
			break;
		case KFCLHLDACMF.Audition:
			if (PFHIABDKLIL == null)
			{
				PFHIABDKLIL = new AAGALHPGGAE.MOBBPIJDFEA();
			}
			PFHIABDKLIL.MergeFrom(FAGMGGJEEDO.PFHIABDKLIL);
			break;
		case KFCLHLDACMF.Motorcycle:
			if (FFALIINJPKO == null)
			{
				FFALIINJPKO = new AAGALHPGGAE.LOAIEFCJNIO();
			}
			FFALIINJPKO.MergeFrom(FAGMGGJEEDO.FFALIINJPKO);
			break;
		case KFCLHLDACMF.ButtGame:
			if (NIDJBJPFACB == null)
			{
				NIDJBJPFACB = new AAGALHPGGAE.LIPMOIIICND();
			}
			NIDJBJPFACB.MergeFrom(FAGMGGJEEDO.NIDJBJPFACB);
			break;
		case KFCLHLDACMF.Iwanna:
			if (DGIHHMGPIGH == null)
			{
				DGIHHMGPIGH = new AAGALHPGGAE.NOGJCENJLII();
			}
			DGIHHMGPIGH.MergeFrom(FAGMGGJEEDO.DGIHHMGPIGH);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
