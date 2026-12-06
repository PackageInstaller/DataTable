using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LMPJLHIGJOI : IMessage<LMPJLHIGJOI>, IMessage, IEquatable<LMPJLHIGJOI>, IDeepCloneable<LMPJLHIGJOI>, IBufferMessage, DJNHOCIIBMF
{
	public enum KCNNCIFIPKH
	{
		None = 0,
		Shootspace = 6
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class CFHPJPEGDLI
	{
		public sealed class DJPGNPJPLHJ : IMessage<DJPGNPJPLHJ>, IMessage, IEquatable<DJPGNPJPLHJ>, IDeepCloneable<DJPGNPJPLHJ>, IBufferMessage
		{
			private static readonly MessageParser<DJPGNPJPLHJ> MMNJJHHIGGP = new MessageParser<DJPGNPJPLHJ>(() => new DJPGNPJPLHJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int DGKFGMBHAKN = 1;

			private uint NMODLCLKJMJ;

			public const int KNNJDAMHEAA = 2;

			private static readonly MapField<uint, uint>.Codec KGBFCOGPLPI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

			private readonly MapField<uint, uint> ALCPMOPEMEJ = new MapField<uint, uint>();

			public const int PMNHIOOPOLA = 3;

			private static readonly MapField<uint, uint>.Codec OBMNFIABPEP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

			private readonly MapField<uint, uint> FKPNJIDBMGE = new MapField<uint, uint>();

			public const int NHBMOGAJCNI = 4;

			private uint DANKGOEODED;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<DJPGNPJPLHJ> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => LMPJLHIGJOI.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint LPCLHAAFECG
			{
				get
				{
					return NMODLCLKJMJ;
				}
				set
				{
					NMODLCLKJMJ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, uint> OJBEPKNKBBD => ALCPMOPEMEJ;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> BEOOLDAGABE => FKPNJIDBMGE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint DHJGDEJOFCP
			{
				get
				{
					return DANKGOEODED;
				}
				set
				{
					DANKGOEODED = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DJPGNPJPLHJ(DJPGNPJPLHJ FAGMGGJEEDO)
				: this()
			{
				NMODLCLKJMJ = FAGMGGJEEDO.NMODLCLKJMJ;
				ALCPMOPEMEJ = FAGMGGJEEDO.ALCPMOPEMEJ.Clone();
				FKPNJIDBMGE = FAGMGGJEEDO.FKPNJIDBMGE.Clone();
				DANKGOEODED = FAGMGGJEEDO.DANKGOEODED;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(DJPGNPJPLHJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (LPCLHAAFECG != FAGMGGJEEDO.LPCLHAAFECG)
				{
					return false;
				}
				if (!OJBEPKNKBBD.Equals(FAGMGGJEEDO.OJBEPKNKBBD))
				{
					return false;
				}
				if (!BEOOLDAGABE.Equals(FAGMGGJEEDO.BEOOLDAGABE))
				{
					return false;
				}
				if (DHJGDEJOFCP != FAGMGGJEEDO.DHJGDEJOFCP)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DJPGNPJPLHJ()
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
				if (LPCLHAAFECG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(LPCLHAAFECG);
				}
				ALCPMOPEMEJ.WriteTo(ref PIDKCNDGKEF, KGBFCOGPLPI);
				FKPNJIDBMGE.WriteTo(ref PIDKCNDGKEF, OBMNFIABPEP);
				if (DHJGDEJOFCP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(DHJGDEJOFCP);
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
				if (LPCLHAAFECG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LPCLHAAFECG);
				}
				num += ALCPMOPEMEJ.CalculateSize(KGBFCOGPLPI);
				num += FKPNJIDBMGE.CalculateSize(OBMNFIABPEP);
				if (DHJGDEJOFCP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DHJGDEJOFCP);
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
				if (LPCLHAAFECG != 0)
				{
					num ^= LPCLHAAFECG.GetHashCode();
				}
				num ^= OJBEPKNKBBD.GetHashCode();
				num ^= BEOOLDAGABE.GetHashCode();
				if (DHJGDEJOFCP != 0)
				{
					num ^= DHJGDEJOFCP.GetHashCode();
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
			public DJPGNPJPLHJ Clone()
			{
				return new DJPGNPJPLHJ(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(DJPGNPJPLHJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.LPCLHAAFECG != 0)
					{
						LPCLHAAFECG = FAGMGGJEEDO.LPCLHAAFECG;
					}
					ALCPMOPEMEJ.Add(FAGMGGJEEDO.ALCPMOPEMEJ);
					FKPNJIDBMGE.Add(FAGMGGJEEDO.FKPNJIDBMGE);
					if (FAGMGGJEEDO.DHJGDEJOFCP != 0)
					{
						DHJGDEJOFCP = FAGMGGJEEDO.DHJGDEJOFCP;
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
						LPCLHAAFECG = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						ALCPMOPEMEJ.AddEntriesFrom(ref NJLELAOLJLP, KGBFCOGPLPI);
						break;
					case 26u:
						FKPNJIDBMGE.AddEntriesFrom(ref NJLELAOLJLP, OBMNFIABPEP);
						break;
					case 32u:
						DHJGDEJOFCP = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DJPGNPJPLHJ);
			}
		}
	}

	private static readonly MessageParser<LMPJLHIGJOI> MMNJJHHIGGP = new MessageParser<LMPJLHIGJOI>(() => new LMPJLHIGJOI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OPFMAIHIBBN = 1;

	private uint BKCCNFJGMBC;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int LGJGEALGIBK = 3;

	private uint JCGGNJMJEHE;

	public const int LEPEBGPPIHA = 4;

	private uint PHGIBNINHOG;

	public const int BCBLOBGAODH = 5;

	private static readonly FieldCodec<uint> HMAMLFLDOBG = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> IMLDNLIBBHC = new RepeatedField<uint>();

	public const int JHALAICDEHI = 6;

	private object IPBAMDFKMMK;

	private KCNNCIFIPKH MGHIEIPIEPH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LMPJLHIGJOI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(158);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CNOHJEEMEFI
	{
		get
		{
			return BKCCNFJGMBC;
		}
		set
		{
			BKCCNFJGMBC = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFHPJPEGDLI.DJPGNPJPLHJ PAIPABGKMHI
	{
		get
		{
			if (MGHIEIPIEPH != KCNNCIFIPKH.Shootspace)
			{
				return null;
			}
			return (CFHPJPEGDLI.DJPGNPJPLHJ)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? KCNNCIFIPKH.Shootspace : KCNNCIFIPKH.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KCNNCIFIPKH IEFGLJHAPNI => MGHIEIPIEPH;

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
		if (CNOHJEEMEFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CNOHJEEMEFI);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (JPHBINHCMEL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JPHBINHCMEL);
		}
		IMLDNLIBBHC.WriteTo(ref PIDKCNDGKEF, HMAMLFLDOBG);
		if (MGHIEIPIEPH == KCNNCIFIPKH.Shootspace)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(PAIPABGKMHI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29045u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LMPJLHIGJOI Clone()
	{
		return new LMPJLHIGJOI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void AKOKLCPIBAD()
	{
		MGHIEIPIEPH = KCNNCIFIPKH.None;
		IPBAMDFKMMK = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LMPJLHIGJOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CNOHJEEMEFI != FAGMGGJEEDO.CNOHJEEMEFI)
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
		if (!object.Equals(PAIPABGKMHI, FAGMGGJEEDO.PAIPABGKMHI))
		{
			return false;
		}
		if (IEFGLJHAPNI != FAGMGGJEEDO.IEFGLJHAPNI)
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
	public LMPJLHIGJOI()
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
				CNOHJEEMEFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JPHBINHCMEL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				IMLDNLIBBHC.AddEntriesFrom(ref NJLELAOLJLP, HMAMLFLDOBG);
				break;
			case 50u:
			{
				CFHPJPEGDLI.DJPGNPJPLHJ dJPGNPJPLHJ = new CFHPJPEGDLI.DJPGNPJPLHJ();
				if (MGHIEIPIEPH == KCNNCIFIPKH.Shootspace)
				{
					dJPGNPJPLHJ.MergeFrom(PAIPABGKMHI);
				}
				NJLELAOLJLP.ReadMessage(dJPGNPJPLHJ);
				PAIPABGKMHI = dJPGNPJPLHJ;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMPJLHIGJOI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LMPJLHIGJOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CNOHJEEMEFI != 0)
		{
			CNOHJEEMEFI = FAGMGGJEEDO.CNOHJEEMEFI;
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
		KCNNCIFIPKH kCNNCIFIPKH = FAGMGGJEEDO.IEFGLJHAPNI;
		if (kCNNCIFIPKH == KCNNCIFIPKH.Shootspace)
		{
			if (PAIPABGKMHI == null)
			{
				PAIPABGKMHI = new CFHPJPEGDLI.DJPGNPJPLHJ();
			}
			PAIPABGKMHI.MergeFrom(FAGMGGJEEDO.PAIPABGKMHI);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LMPJLHIGJOI(LMPJLHIGJOI FAGMGGJEEDO)
		: this()
	{
		BKCCNFJGMBC = FAGMGGJEEDO.BKCCNFJGMBC;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		PHGIBNINHOG = FAGMGGJEEDO.PHGIBNINHOG;
		IMLDNLIBBHC = FAGMGGJEEDO.IMLDNLIBBHC.Clone();
		KCNNCIFIPKH kCNNCIFIPKH = FAGMGGJEEDO.IEFGLJHAPNI;
		if (kCNNCIFIPKH == KCNNCIFIPKH.Shootspace)
		{
			PAIPABGKMHI = FAGMGGJEEDO.PAIPABGKMHI.Clone();
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CNOHJEEMEFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNOHJEEMEFI);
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
		if (MGHIEIPIEPH == KCNNCIFIPKH.Shootspace)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PAIPABGKMHI);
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
		if (CNOHJEEMEFI != 0)
		{
			num ^= CNOHJEEMEFI.GetHashCode();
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
		if (MGHIEIPIEPH == KCNNCIFIPKH.Shootspace)
		{
			num ^= PAIPABGKMHI.GetHashCode();
		}
		num ^= (int)MGHIEIPIEPH;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
