using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NMCJPGLPINM : IMessage<NMCJPGLPINM>, IMessage, IEquatable<NMCJPGLPINM>, IDeepCloneable<NMCJPGLPINM>, IBufferMessage, DJNHOCIIBMF
{
	public enum OLELOIGLLFL
	{
		None = 0,
		CandyCatch = 7,
		CardFlip = 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class HHBMFGHOILH
	{
		public sealed class FBBCLIKKOKG : IMessage<FBBCLIKKOKG>, IMessage, IEquatable<FBBCLIKKOKG>, IDeepCloneable<FBBCLIKKOKG>, IBufferMessage
		{
			private static readonly MessageParser<FBBCLIKKOKG> MMNJJHHIGGP = new MessageParser<FBBCLIKKOKG>(() => new FBBCLIKKOKG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EAJAAJCJIPE = 1;

			private uint JAGCAKOHMGF;

			public const int OKMLHDAHKMB = 2;

			private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

			private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FBBCLIKKOKG> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => NMCJPGLPINM.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public FBBCLIKKOKG()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FBBCLIKKOKG FAGMGGJEEDO)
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FBBCLIKKOKG);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FBBCLIKKOKG Clone()
			{
				return new FBBCLIKKOKG(this);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(FBBCLIKKOKG FAGMGGJEEDO)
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FBBCLIKKOKG(FBBCLIKKOKG FAGMGGJEEDO)
				: this()
			{
				JAGCAKOHMGF = FAGMGGJEEDO.JAGCAKOHMGF;
				NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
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
		}

		public sealed class NDCAPAHNHEL : IMessage<NDCAPAHNHEL>, IMessage, IEquatable<NDCAPAHNHEL>, IDeepCloneable<NDCAPAHNHEL>, IBufferMessage
		{
			private static readonly MessageParser<NDCAPAHNHEL> MMNJJHHIGGP = new MessageParser<NDCAPAHNHEL>(() => new NDCAPAHNHEL());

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
			public static MessageParser<NDCAPAHNHEL> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => NMCJPGLPINM.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public NDCAPAHNHEL Clone()
			{
				return new NDCAPAHNHEL(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NDCAPAHNHEL);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NDCAPAHNHEL FAGMGGJEEDO)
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
			public NDCAPAHNHEL(NDCAPAHNHEL FAGMGGJEEDO)
				: this()
			{
				CKAJPHFPLLA = FAGMGGJEEDO.CKAJPHFPLLA;
				EPKMKKOFDOF = FAGMGGJEEDO.EPKMKKOFDOF;
				JAGCAKOHMGF = FAGMGGJEEDO.JAGCAKOHMGF;
				NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
				PNKCCNFENPH = FAGMGGJEEDO.PNKCCNFENPH;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NDCAPAHNHEL()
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
			public bool Equals(NDCAPAHNHEL FAGMGGJEEDO)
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
		}
	}

	private static readonly MessageParser<NMCJPGLPINM> MMNJJHHIGGP = new MessageParser<NMCJPGLPINM>(() => new NMCJPGLPINM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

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

	private object IPBAMDFKMMK;

	private OLELOIGLLFL MGHIEIPIEPH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NMCJPGLPINM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(145);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CLNNKKGPLNE => IMLDNLIBBHC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HHBMFGHOILH.FBBCLIKKOKG OILFOMOCDLP
	{
		get
		{
			if (MGHIEIPIEPH != OLELOIGLLFL.CandyCatch)
			{
				return null;
			}
			return (HHBMFGHOILH.FBBCLIKKOKG)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? OLELOIGLLFL.CandyCatch : OLELOIGLLFL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HHBMFGHOILH.NDCAPAHNHEL DDOLBPDKLFN
	{
		get
		{
			if (MGHIEIPIEPH != OLELOIGLLFL.CardFlip)
			{
				return null;
			}
			return (HHBMFGHOILH.NDCAPAHNHEL)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? OLELOIGLLFL.CardFlip : OLELOIGLLFL.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OLELOIGLLFL IEFGLJHAPNI => MGHIEIPIEPH;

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
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 22327u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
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
		if (MGHIEIPIEPH == OLELOIGLLFL.CandyCatch)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(OILFOMOCDLP);
		}
		if (MGHIEIPIEPH == OLELOIGLLFL.CardFlip)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(DDOLBPDKLFN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMCJPGLPINM(NMCJPGLPINM FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		PHGIBNINHOG = FAGMGGJEEDO.PHGIBNINHOG;
		IMLDNLIBBHC = FAGMGGJEEDO.IMLDNLIBBHC.Clone();
		switch (FAGMGGJEEDO.IEFGLJHAPNI)
		{
		case OLELOIGLLFL.CandyCatch:
			OILFOMOCDLP = FAGMGGJEEDO.OILFOMOCDLP.Clone();
			break;
		case OLELOIGLLFL.CardFlip:
			DDOLBPDKLFN = FAGMGGJEEDO.DDOLBPDKLFN.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMCJPGLPINM Clone()
	{
		return new NMCJPGLPINM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void AKOKLCPIBAD()
	{
		MGHIEIPIEPH = OLELOIGLLFL.None;
		IPBAMDFKMMK = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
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
		if (MGHIEIPIEPH == OLELOIGLLFL.CandyCatch)
		{
			num ^= OILFOMOCDLP.GetHashCode();
		}
		if (MGHIEIPIEPH == OLELOIGLLFL.CardFlip)
		{
			num ^= DDOLBPDKLFN.GetHashCode();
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NMCJPGLPINM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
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
		if (IEFGLJHAPNI != FAGMGGJEEDO.IEFGLJHAPNI)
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
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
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
				HHBMFGHOILH.FBBCLIKKOKG fBBCLIKKOKG = new HHBMFGHOILH.FBBCLIKKOKG();
				if (MGHIEIPIEPH == OLELOIGLLFL.CandyCatch)
				{
					fBBCLIKKOKG.MergeFrom(OILFOMOCDLP);
				}
				NJLELAOLJLP.ReadMessage(fBBCLIKKOKG);
				OILFOMOCDLP = fBBCLIKKOKG;
				break;
			}
			case 66u:
			{
				HHBMFGHOILH.NDCAPAHNHEL nDCAPAHNHEL = new HHBMFGHOILH.NDCAPAHNHEL();
				if (MGHIEIPIEPH == OLELOIGLLFL.CardFlip)
				{
					nDCAPAHNHEL.MergeFrom(DDOLBPDKLFN);
				}
				NJLELAOLJLP.ReadMessage(nDCAPAHNHEL);
				DDOLBPDKLFN = nDCAPAHNHEL;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NMCJPGLPINM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
		{
			KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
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
		case OLELOIGLLFL.CandyCatch:
			if (OILFOMOCDLP == null)
			{
				OILFOMOCDLP = new HHBMFGHOILH.FBBCLIKKOKG();
			}
			OILFOMOCDLP.MergeFrom(FAGMGGJEEDO.OILFOMOCDLP);
			break;
		case OLELOIGLLFL.CardFlip:
			if (DDOLBPDKLFN == null)
			{
				DDOLBPDKLFN = new HHBMFGHOILH.NDCAPAHNHEL();
			}
			DDOLBPDKLFN.MergeFrom(FAGMGGJEEDO.DDOLBPDKLFN);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMCJPGLPINM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMCJPGLPINM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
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
		if (MGHIEIPIEPH == OLELOIGLLFL.CandyCatch)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OILFOMOCDLP);
		}
		if (MGHIEIPIEPH == OLELOIGLLFL.CardFlip)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DDOLBPDKLFN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
