using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NJMGPBBOCHA : IMessage<NJMGPBBOCHA>, IMessage, IEquatable<NJMGPBBOCHA>, IDeepCloneable<NJMGPBBOCHA>, IBufferMessage
{
	private static readonly MessageParser<NJMGPBBOCHA> MMNJJHHIGGP = new MessageParser<NJMGPBBOCHA>(() => new NJMGPBBOCHA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int PFOABDGCICB = 2;

	private uint HDOLADPABEB;

	public const int CFGHCIIPFNJ = 3;

	private int LHDAJFJDNGB;

	public const int IMKHJDLJJOA = 4;

	private int AMHDGPMMEFH;

	public const int GGKFBHKANLA = 6;

	private int ANIGEPFCIAD;

	public const int LLMJCBECOLP = 7;

	private uint EMCFGGHMOND;

	public const int DOOLONOEODJ = 8;

	private bool IPDMFMHBKIK;

	public const int OHNLOECODIA = 9;

	private int LEMBNNGJGJJ;

	public const int PCKLJFINPFC = 10;

	private static readonly MapField<int, int>.Codec CGKIMGNOCFA = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 82u);

	private readonly MapField<int, int> CFCBCIHMGJO = new MapField<int, int>();

	public const int NMANDOIEMHM = 11;

	private static readonly MapField<int, int>.Codec MCIMEDFMBJP = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 90u);

	private readonly MapField<int, int> GPCICEAINLC = new MapField<int, int>();

	public const int KGLNHDHAKLB = 13;

	private static readonly MapField<int, int>.Codec LEMEGLBCDCA = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 106u);

	private readonly MapField<int, int> EEGOJGMOICN = new MapField<int, int>();

	public const int JFGHFGDMAJE = 14;

	private static readonly FieldCodec<LIMLDNFCIPA> APMOFGBNJMA = FieldCodec.ForMessage(114u, LIMLDNFCIPA.IDHIIDONIOL);

	private readonly RepeatedField<LIMLDNFCIPA> CCCMILMDPLG = new RepeatedField<LIMLDNFCIPA>();

	public const int CLMGOGLDOIJ = 15;

	private LOFHGBGKOJO LDJKFJGCFPK;

	public const int BBADENAHGPK = 16;

	private int EOIHPKKPCAO;

	public const int KDLBMIGDLOL = 17;

	private static readonly MapField<int, int>.Codec JOEOLFELKHJ = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 138u);

	private readonly MapField<int, int> JJMGNNAPAPP = new MapField<int, int>();

	public const int PFLIPFABLDI = 18;

	private int HBGHKEBOOFB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NJMGPBBOCHA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GPNEDNDNELJ
	{
		get
		{
			return OJBCMJOEKIJ;
		}
		set
		{
			OJBCMJOEKIJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JEPIDDBKLIN
	{
		get
		{
			return HDOLADPABEB;
		}
		set
		{
			HDOLADPABEB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FDGBMNHFJAL
	{
		get
		{
			return LHDAJFJDNGB;
		}
		set
		{
			LHDAJFJDNGB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HPMLIOLJFFH
	{
		get
		{
			return AMHDGPMMEFH;
		}
		set
		{
			AMHDGPMMEFH = value;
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
	public uint BGNGHDPGLFL
	{
		get
		{
			return EMCFGGHMOND;
		}
		set
		{
			EMCFGGHMOND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ABNKINHJJGO
	{
		get
		{
			return IPDMFMHBKIK;
		}
		set
		{
			IPDMFMHBKIK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int KGBBPAOIJAE
	{
		get
		{
			return LEMBNNGJGJJ;
		}
		set
		{
			LEMBNNGJGJJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<int, int> POBKJLPPEFL => CFCBCIHMGJO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> NNFMABEJNEC => GPCICEAINLC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> DBIMOKCMKLN => EEGOJGMOICN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<LIMLDNFCIPA> CFHEFFFFADK => CCCMILMDPLG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LOFHGBGKOJO NLNIOFKGBOH
	{
		get
		{
			return LDJKFJGCFPK;
		}
		set
		{
			LDJKFJGCFPK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PGFHGNNBODG
	{
		get
		{
			return EOIHPKKPCAO;
		}
		set
		{
			EOIHPKKPCAO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<int, int> LNBAKJLCIDE => JJMGNNAPAPP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OFIBNACJNFH
	{
		get
		{
			return HBGHKEBOOFB;
		}
		set
		{
			HBGHKEBOOFB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNEDNDNELJ != 0L)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		if (JEPIDDBKLIN != 0)
		{
			num ^= JEPIDDBKLIN.GetHashCode();
		}
		if (FDGBMNHFJAL != 0)
		{
			num ^= FDGBMNHFJAL.GetHashCode();
		}
		if (HPMLIOLJFFH != 0)
		{
			num ^= HPMLIOLJFFH.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (BGNGHDPGLFL != 0)
		{
			num ^= BGNGHDPGLFL.GetHashCode();
		}
		if (ABNKINHJJGO)
		{
			num ^= ABNKINHJJGO.GetHashCode();
		}
		if (KGBBPAOIJAE != 0)
		{
			num ^= KGBBPAOIJAE.GetHashCode();
		}
		num ^= POBKJLPPEFL.GetHashCode();
		num ^= NNFMABEJNEC.GetHashCode();
		num ^= DBIMOKCMKLN.GetHashCode();
		num ^= CCCMILMDPLG.GetHashCode();
		if (LDJKFJGCFPK != null)
		{
			num ^= NLNIOFKGBOH.GetHashCode();
		}
		if (PGFHGNNBODG != 0)
		{
			num ^= PGFHGNNBODG.GetHashCode();
		}
		num ^= LNBAKJLCIDE.GetHashCode();
		if (OFIBNACJNFH != 0)
		{
			num ^= OFIBNACJNFH.GetHashCode();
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				JEPIDDBKLIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FDGBMNHFJAL = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				HPMLIOLJFFH = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				BGNGHDPGLFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				ABNKINHJJGO = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
				KGBBPAOIJAE = NJLELAOLJLP.ReadInt32();
				break;
			case 82u:
				CFCBCIHMGJO.AddEntriesFrom(ref NJLELAOLJLP, CGKIMGNOCFA);
				break;
			case 90u:
				GPCICEAINLC.AddEntriesFrom(ref NJLELAOLJLP, MCIMEDFMBJP);
				break;
			case 106u:
				EEGOJGMOICN.AddEntriesFrom(ref NJLELAOLJLP, LEMEGLBCDCA);
				break;
			case 114u:
				CCCMILMDPLG.AddEntriesFrom(ref NJLELAOLJLP, APMOFGBNJMA);
				break;
			case 122u:
				if (LDJKFJGCFPK == null)
				{
					NLNIOFKGBOH = new LOFHGBGKOJO();
				}
				NJLELAOLJLP.ReadMessage(NLNIOFKGBOH);
				break;
			case 128u:
				PGFHGNNBODG = NJLELAOLJLP.ReadInt32();
				break;
			case 138u:
				JJMGNNAPAPP.AddEntriesFrom(ref NJLELAOLJLP, JOEOLFELKHJ);
				break;
			case 144u:
				OFIBNACJNFH = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NJMGPBBOCHA()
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
	public NJMGPBBOCHA(NJMGPBBOCHA FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		HDOLADPABEB = FAGMGGJEEDO.HDOLADPABEB;
		LHDAJFJDNGB = FAGMGGJEEDO.LHDAJFJDNGB;
		AMHDGPMMEFH = FAGMGGJEEDO.AMHDGPMMEFH;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		EMCFGGHMOND = FAGMGGJEEDO.EMCFGGHMOND;
		IPDMFMHBKIK = FAGMGGJEEDO.IPDMFMHBKIK;
		LEMBNNGJGJJ = FAGMGGJEEDO.LEMBNNGJGJJ;
		CFCBCIHMGJO = FAGMGGJEEDO.CFCBCIHMGJO.Clone();
		GPCICEAINLC = FAGMGGJEEDO.GPCICEAINLC.Clone();
		EEGOJGMOICN = FAGMGGJEEDO.EEGOJGMOICN.Clone();
		CCCMILMDPLG = FAGMGGJEEDO.CCCMILMDPLG.Clone();
		LDJKFJGCFPK = ((FAGMGGJEEDO.LDJKFJGCFPK != null) ? FAGMGGJEEDO.LDJKFJGCFPK.Clone() : null);
		EOIHPKKPCAO = FAGMGGJEEDO.EOIHPKKPCAO;
		JJMGNNAPAPP = FAGMGGJEEDO.JJMGNNAPAPP.Clone();
		HBGHKEBOOFB = FAGMGGJEEDO.HBGHKEBOOFB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NJMGPBBOCHA Clone()
	{
		return new NJMGPBBOCHA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NJMGPBBOCHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
		{
			GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
		}
		if (FAGMGGJEEDO.JEPIDDBKLIN != 0)
		{
			JEPIDDBKLIN = FAGMGGJEEDO.JEPIDDBKLIN;
		}
		if (FAGMGGJEEDO.FDGBMNHFJAL != 0)
		{
			FDGBMNHFJAL = FAGMGGJEEDO.FDGBMNHFJAL;
		}
		if (FAGMGGJEEDO.HPMLIOLJFFH != 0)
		{
			HPMLIOLJFFH = FAGMGGJEEDO.HPMLIOLJFFH;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.BGNGHDPGLFL != 0)
		{
			BGNGHDPGLFL = FAGMGGJEEDO.BGNGHDPGLFL;
		}
		if (FAGMGGJEEDO.ABNKINHJJGO)
		{
			ABNKINHJJGO = FAGMGGJEEDO.ABNKINHJJGO;
		}
		if (FAGMGGJEEDO.KGBBPAOIJAE != 0)
		{
			KGBBPAOIJAE = FAGMGGJEEDO.KGBBPAOIJAE;
		}
		CFCBCIHMGJO.Add(FAGMGGJEEDO.CFCBCIHMGJO);
		GPCICEAINLC.Add(FAGMGGJEEDO.GPCICEAINLC);
		EEGOJGMOICN.Add(FAGMGGJEEDO.EEGOJGMOICN);
		CCCMILMDPLG.Add(FAGMGGJEEDO.CCCMILMDPLG);
		if (FAGMGGJEEDO.LDJKFJGCFPK != null)
		{
			if (LDJKFJGCFPK == null)
			{
				NLNIOFKGBOH = new LOFHGBGKOJO();
			}
			NLNIOFKGBOH.MergeFrom(FAGMGGJEEDO.NLNIOFKGBOH);
		}
		if (FAGMGGJEEDO.PGFHGNNBODG != 0)
		{
			PGFHGNNBODG = FAGMGGJEEDO.PGFHGNNBODG;
		}
		JJMGNNAPAPP.Add(FAGMGGJEEDO.JJMGNNAPAPP);
		if (FAGMGGJEEDO.OFIBNACJNFH != 0)
		{
			OFIBNACJNFH = FAGMGGJEEDO.OFIBNACJNFH;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNEDNDNELJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GPNEDNDNELJ);
		}
		if (JEPIDDBKLIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JEPIDDBKLIN);
		}
		if (FDGBMNHFJAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FDGBMNHFJAL);
		}
		if (HPMLIOLJFFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HPMLIOLJFFH);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CBLHHMLLKCE);
		}
		if (BGNGHDPGLFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BGNGHDPGLFL);
		}
		if (ABNKINHJJGO)
		{
			num += 2;
		}
		if (KGBBPAOIJAE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KGBBPAOIJAE);
		}
		num += CFCBCIHMGJO.CalculateSize(CGKIMGNOCFA);
		num += GPCICEAINLC.CalculateSize(MCIMEDFMBJP);
		num += EEGOJGMOICN.CalculateSize(LEMEGLBCDCA);
		num += CCCMILMDPLG.CalculateSize(APMOFGBNJMA);
		if (LDJKFJGCFPK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLNIOFKGBOH);
		}
		if (PGFHGNNBODG != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PGFHGNNBODG);
		}
		num += JJMGNNAPAPP.CalculateSize(JOEOLFELKHJ);
		if (OFIBNACJNFH != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OFIBNACJNFH);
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
		return Equals(FAGMGGJEEDO as NJMGPBBOCHA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NJMGPBBOCHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPNEDNDNELJ != FAGMGGJEEDO.GPNEDNDNELJ)
		{
			return false;
		}
		if (JEPIDDBKLIN != FAGMGGJEEDO.JEPIDDBKLIN)
		{
			return false;
		}
		if (FDGBMNHFJAL != FAGMGGJEEDO.FDGBMNHFJAL)
		{
			return false;
		}
		if (HPMLIOLJFFH != FAGMGGJEEDO.HPMLIOLJFFH)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (BGNGHDPGLFL != FAGMGGJEEDO.BGNGHDPGLFL)
		{
			return false;
		}
		if (ABNKINHJJGO != FAGMGGJEEDO.ABNKINHJJGO)
		{
			return false;
		}
		if (KGBBPAOIJAE != FAGMGGJEEDO.KGBBPAOIJAE)
		{
			return false;
		}
		if (!POBKJLPPEFL.Equals(FAGMGGJEEDO.POBKJLPPEFL))
		{
			return false;
		}
		if (!NNFMABEJNEC.Equals(FAGMGGJEEDO.NNFMABEJNEC))
		{
			return false;
		}
		if (!DBIMOKCMKLN.Equals(FAGMGGJEEDO.DBIMOKCMKLN))
		{
			return false;
		}
		if (!CCCMILMDPLG.Equals(FAGMGGJEEDO.CCCMILMDPLG))
		{
			return false;
		}
		if (!object.Equals(NLNIOFKGBOH, FAGMGGJEEDO.NLNIOFKGBOH))
		{
			return false;
		}
		if (PGFHGNNBODG != FAGMGGJEEDO.PGFHGNNBODG)
		{
			return false;
		}
		if (!LNBAKJLCIDE.Equals(FAGMGGJEEDO.LNBAKJLCIDE))
		{
			return false;
		}
		if (OFIBNACJNFH != FAGMGGJEEDO.OFIBNACJNFH)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPNEDNDNELJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GPNEDNDNELJ);
		}
		if (JEPIDDBKLIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JEPIDDBKLIN);
		}
		if (FDGBMNHFJAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(FDGBMNHFJAL);
		}
		if (HPMLIOLJFFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(HPMLIOLJFFH);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(CBLHHMLLKCE);
		}
		if (BGNGHDPGLFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BGNGHDPGLFL);
		}
		if (ABNKINHJJGO)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(ABNKINHJJGO);
		}
		if (KGBBPAOIJAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(KGBBPAOIJAE);
		}
		CFCBCIHMGJO.WriteTo(ref PIDKCNDGKEF, CGKIMGNOCFA);
		GPCICEAINLC.WriteTo(ref PIDKCNDGKEF, MCIMEDFMBJP);
		EEGOJGMOICN.WriteTo(ref PIDKCNDGKEF, LEMEGLBCDCA);
		CCCMILMDPLG.WriteTo(ref PIDKCNDGKEF, APMOFGBNJMA);
		if (LDJKFJGCFPK != null)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(NLNIOFKGBOH);
		}
		if (PGFHGNNBODG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteInt32(PGFHGNNBODG);
		}
		JJMGNNAPAPP.WriteTo(ref PIDKCNDGKEF, JOEOLFELKHJ);
		if (OFIBNACJNFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteInt32(OFIBNACJNFH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
