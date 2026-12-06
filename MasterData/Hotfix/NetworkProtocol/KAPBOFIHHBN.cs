using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KAPBOFIHHBN : IMessage<KAPBOFIHHBN>, IMessage, IEquatable<KAPBOFIHHBN>, IDeepCloneable<KAPBOFIHHBN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KAPBOFIHHBN> MMNJJHHIGGP = new MessageParser<KAPBOFIHHBN>(() => new KAPBOFIHHBN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int FMIPIAKOMCA = 2;

	private uint OOBKPKAPKBJ;

	public const int OGCACODIJDP = 3;

	private JOLHHPKIEIJ KCMMCIAIJLP;

	public const int IEFJDFIPEJE = 4;

	private static readonly FieldCodec<JOLHHPKIEIJ> CAMAIAFEJCJ = FieldCodec.ForMessage(34u, JOLHHPKIEIJ.IDHIIDONIOL);

	private readonly RepeatedField<JOLHHPKIEIJ> MIPHPFNMFPF = new RepeatedField<JOLHHPKIEIJ>();

	public const int FGPCBNNPHIA = 5;

	private uint JHALNLGCLGJ;

	public const int GKJFHEMLJOI = 6;

	private uint IAIBKIHKDID;

	public const int IOOCMHBMJEL = 7;

	private bool FOEGIIEEGDA;

	public const int OHLNKPOGMKD = 8;

	private MFFICAMIAOC HOIHACKLBOJ;

	public const int CIOKIEPMAJH = 9;

	private uint JAAHJDNCLKI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KAPBOFIHHBN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public uint JHAPEDOJHAM
	{
		get
		{
			return OOBKPKAPKBJ;
		}
		set
		{
			OOBKPKAPKBJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public JOLHHPKIEIJ CBCONHANHBF
	{
		get
		{
			return KCMMCIAIJLP;
		}
		set
		{
			KCMMCIAIJLP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JOLHHPKIEIJ> LBPOADKAFHA => MIPHPFNMFPF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KPGNGBOPEAB
	{
		get
		{
			return JHALNLGCLGJ;
		}
		set
		{
			JHALNLGCLGJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BADNHLIGBMF
	{
		get
		{
			return IAIBKIHKDID;
		}
		set
		{
			IAIBKIHKDID = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KOIIOBGODOE
	{
		get
		{
			return FOEGIIEEGDA;
		}
		set
		{
			FOEGIIEEGDA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFFICAMIAOC BEHFOALMCCP
	{
		get
		{
			return HOIHACKLBOJ;
		}
		set
		{
			HOIHACKLBOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MGOOPEMIPCH
	{
		get
		{
			return JAAHJDNCLKI;
		}
		set
		{
			JAAHJDNCLKI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KAPBOFIHHBN(KAPBOFIHHBN FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		OOBKPKAPKBJ = FAGMGGJEEDO.OOBKPKAPKBJ;
		KCMMCIAIJLP = ((FAGMGGJEEDO.KCMMCIAIJLP != null) ? FAGMGGJEEDO.KCMMCIAIJLP.Clone() : null);
		MIPHPFNMFPF = FAGMGGJEEDO.MIPHPFNMFPF.Clone();
		JHALNLGCLGJ = FAGMGGJEEDO.JHALNLGCLGJ;
		IAIBKIHKDID = FAGMGGJEEDO.IAIBKIHKDID;
		FOEGIIEEGDA = FAGMGGJEEDO.FOEGIIEEGDA;
		HOIHACKLBOJ = ((FAGMGGJEEDO.HOIHACKLBOJ != null) ? FAGMGGJEEDO.HOIHACKLBOJ.Clone() : null);
		JAAHJDNCLKI = FAGMGGJEEDO.JAAHJDNCLKI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29601u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KAPBOFIHHBN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KAPBOFIHHBN Clone()
	{
		return new KAPBOFIHHBN(this);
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
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (JHAPEDOJHAM != 0)
		{
			num ^= JHAPEDOJHAM.GetHashCode();
		}
		if (KCMMCIAIJLP != null)
		{
			num ^= CBCONHANHBF.GetHashCode();
		}
		num ^= MIPHPFNMFPF.GetHashCode();
		if (KPGNGBOPEAB != 0)
		{
			num ^= KPGNGBOPEAB.GetHashCode();
		}
		if (BADNHLIGBMF != 0)
		{
			num ^= BADNHLIGBMF.GetHashCode();
		}
		if (KOIIOBGODOE)
		{
			num ^= KOIIOBGODOE.GetHashCode();
		}
		if (HOIHACKLBOJ != null)
		{
			num ^= BEHFOALMCCP.GetHashCode();
		}
		if (MGOOPEMIPCH != 0)
		{
			num ^= MGOOPEMIPCH.GetHashCode();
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
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JHAPEDOJHAM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (KCMMCIAIJLP == null)
				{
					CBCONHANHBF = new JOLHHPKIEIJ();
				}
				NJLELAOLJLP.ReadMessage(CBCONHANHBF);
				break;
			case 34u:
				MIPHPFNMFPF.AddEntriesFrom(ref NJLELAOLJLP, CAMAIAFEJCJ);
				break;
			case 40u:
				KPGNGBOPEAB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BADNHLIGBMF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KOIIOBGODOE = NJLELAOLJLP.ReadBool();
				break;
			case 66u:
				if (HOIHACKLBOJ == null)
				{
					BEHFOALMCCP = new MFFICAMIAOC();
				}
				NJLELAOLJLP.ReadMessage(BEHFOALMCCP);
				break;
			case 72u:
				MGOOPEMIPCH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KAPBOFIHHBN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KAPBOFIHHBN FAGMGGJEEDO)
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
		if (JHAPEDOJHAM != FAGMGGJEEDO.JHAPEDOJHAM)
		{
			return false;
		}
		if (!object.Equals(CBCONHANHBF, FAGMGGJEEDO.CBCONHANHBF))
		{
			return false;
		}
		if (!MIPHPFNMFPF.Equals(FAGMGGJEEDO.MIPHPFNMFPF))
		{
			return false;
		}
		if (KPGNGBOPEAB != FAGMGGJEEDO.KPGNGBOPEAB)
		{
			return false;
		}
		if (BADNHLIGBMF != FAGMGGJEEDO.BADNHLIGBMF)
		{
			return false;
		}
		if (KOIIOBGODOE != FAGMGGJEEDO.KOIIOBGODOE)
		{
			return false;
		}
		if (!object.Equals(BEHFOALMCCP, FAGMGGJEEDO.BEHFOALMCCP))
		{
			return false;
		}
		if (MGOOPEMIPCH != FAGMGGJEEDO.MGOOPEMIPCH)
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
	public void MergeFrom(KAPBOFIHHBN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
		{
			KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
		}
		if (FAGMGGJEEDO.JHAPEDOJHAM != 0)
		{
			JHAPEDOJHAM = FAGMGGJEEDO.JHAPEDOJHAM;
		}
		if (FAGMGGJEEDO.KCMMCIAIJLP != null)
		{
			if (KCMMCIAIJLP == null)
			{
				CBCONHANHBF = new JOLHHPKIEIJ();
			}
			CBCONHANHBF.MergeFrom(FAGMGGJEEDO.CBCONHANHBF);
		}
		MIPHPFNMFPF.Add(FAGMGGJEEDO.MIPHPFNMFPF);
		if (FAGMGGJEEDO.KPGNGBOPEAB != 0)
		{
			KPGNGBOPEAB = FAGMGGJEEDO.KPGNGBOPEAB;
		}
		if (FAGMGGJEEDO.BADNHLIGBMF != 0)
		{
			BADNHLIGBMF = FAGMGGJEEDO.BADNHLIGBMF;
		}
		if (FAGMGGJEEDO.KOIIOBGODOE)
		{
			KOIIOBGODOE = FAGMGGJEEDO.KOIIOBGODOE;
		}
		if (FAGMGGJEEDO.HOIHACKLBOJ != null)
		{
			if (HOIHACKLBOJ == null)
			{
				BEHFOALMCCP = new MFFICAMIAOC();
			}
			BEHFOALMCCP.MergeFrom(FAGMGGJEEDO.BEHFOALMCCP);
		}
		if (FAGMGGJEEDO.MGOOPEMIPCH != 0)
		{
			MGOOPEMIPCH = FAGMGGJEEDO.MGOOPEMIPCH;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (JHAPEDOJHAM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JHAPEDOJHAM);
		}
		if (KCMMCIAIJLP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CBCONHANHBF);
		}
		MIPHPFNMFPF.WriteTo(ref PIDKCNDGKEF, CAMAIAFEJCJ);
		if (KPGNGBOPEAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KPGNGBOPEAB);
		}
		if (BADNHLIGBMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BADNHLIGBMF);
		}
		if (KOIIOBGODOE)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(KOIIOBGODOE);
		}
		if (HOIHACKLBOJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(BEHFOALMCCP);
		}
		if (MGOOPEMIPCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MGOOPEMIPCH);
		}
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
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (JHAPEDOJHAM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHAPEDOJHAM);
		}
		if (KCMMCIAIJLP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBCONHANHBF);
		}
		num += MIPHPFNMFPF.CalculateSize(CAMAIAFEJCJ);
		if (KPGNGBOPEAB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPGNGBOPEAB);
		}
		if (BADNHLIGBMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BADNHLIGBMF);
		}
		if (KOIIOBGODOE)
		{
			num += 2;
		}
		if (HOIHACKLBOJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BEHFOALMCCP);
		}
		if (MGOOPEMIPCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGOOPEMIPCH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
