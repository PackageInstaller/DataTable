using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KKJJEMLFHDJ : IMessage<KKJJEMLFHDJ>, IMessage, IEquatable<KKJJEMLFHDJ>, IDeepCloneable<KKJJEMLFHDJ>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class FKEIIOAGIOB
	{
		public enum GOBLANCAJHP
		{
			[OriginalName("Default")]
			Default,
			[OriginalName("Easy")]
			Easy,
			[OriginalName("Normal")]
			Normal,
			[OriginalName("Hard")]
			Hard
		}
	}

	private static readonly MessageParser<KKJJEMLFHDJ> MMNJJHHIGGP = new MessageParser<KKJJEMLFHDJ>(() => new KKJJEMLFHDJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MINENHPEAEA = 1;

	private uint CBJCEKMGAIJ;

	public const int HJBJNINBLDH = 2;

	private static readonly FieldCodec<uint> AIOIFJNIHEM = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> CKJADDOFCEI = new RepeatedField<uint>();

	public const int DLGLBLBPFNP = 4;

	private FKEIIOAGIOB.GOBLANCAJHP HLOHLCDGMDN;

	public const int HKGBIMMJFME = 5;

	private static readonly FieldCodec<GFIFOILKABH> JPGGFCGHLMJ = FieldCodec.ForMessage(42u, GFIFOILKABH.IDHIIDONIOL);

	private readonly RepeatedField<GFIFOILKABH> EJLBNPGPJAF = new RepeatedField<GFIFOILKABH>();

	public const int HPGEMLICBKA = 6;

	private long PHFOHHDLABG;

	public const int KOEKFGCFMFB = 7;

	private static readonly MapField<uint, int>.Codec NHACKFPHKKN = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 58u);

	private readonly MapField<uint, int> GPAMNPOPFPL = new MapField<uint, int>();

	public const int POEPFEDCIPA = 8;

	private static readonly FieldCodec<CACGJCOJEBI> CONOCGNDNAL = FieldCodec.ForMessage(66u, CACGJCOJEBI.IDHIIDONIOL);

	private readonly RepeatedField<CACGJCOJEBI> ANLIMOLPMAO = new RepeatedField<CACGJCOJEBI>();

	public const int PFAPMCAOFLB = 9;

	private AFMCFBKAKGL KOJJFLDFGHM;

	public const int DPNFEIHNGFD = 10;

	private static readonly MapField<uint, long>.Codec PPEOBBBKNHB = new MapField<uint, long>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt64(16u, 0L), 82u);

	private readonly MapField<uint, long> MAFJFJODKCC = new MapField<uint, long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KKJJEMLFHDJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FFEKGHBPMJC => CKJADDOFCEI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FKEIIOAGIOB.GOBLANCAJHP MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GFIFOILKABH> BKBOJJGDJMC => EJLBNPGPJAF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IAPGEFJKMMO
	{
		get
		{
			return PHFOHHDLABG;
		}
		set
		{
			PHFOHHDLABG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, int> GCJPJIEABIH => GPAMNPOPFPL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<CACGJCOJEBI> MIILBLCEIFN => ANLIMOLPMAO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFMCFBKAKGL EFFJFPMKDOL
	{
		get
		{
			return KOJJFLDFGHM;
		}
		set
		{
			KOJJFLDFGHM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, long> NJENCMOHHJK => MAFJFJODKCC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		CKJADDOFCEI.WriteTo(ref PIDKCNDGKEF, AIOIFJNIHEM);
		if (MMDABBJGEAC != FKEIIOAGIOB.GOBLANCAJHP.Default)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)MMDABBJGEAC);
		}
		EJLBNPGPJAF.WriteTo(ref PIDKCNDGKEF, JPGGFCGHLMJ);
		if (IAPGEFJKMMO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt64(IAPGEFJKMMO);
		}
		GPAMNPOPFPL.WriteTo(ref PIDKCNDGKEF, NHACKFPHKKN);
		ANLIMOLPMAO.WriteTo(ref PIDKCNDGKEF, CONOCGNDNAL);
		if (KOJJFLDFGHM != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(EFFJFPMKDOL);
		}
		MAFJFJODKCC.WriteTo(ref PIDKCNDGKEF, PPEOBBBKNHB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KKJJEMLFHDJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (!CKJADDOFCEI.Equals(FAGMGGJEEDO.CKJADDOFCEI))
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (!EJLBNPGPJAF.Equals(FAGMGGJEEDO.EJLBNPGPJAF))
		{
			return false;
		}
		if (IAPGEFJKMMO != FAGMGGJEEDO.IAPGEFJKMMO)
		{
			return false;
		}
		if (!GCJPJIEABIH.Equals(FAGMGGJEEDO.GCJPJIEABIH))
		{
			return false;
		}
		if (!ANLIMOLPMAO.Equals(FAGMGGJEEDO.ANLIMOLPMAO))
		{
			return false;
		}
		if (!object.Equals(EFFJFPMKDOL, FAGMGGJEEDO.EFFJFPMKDOL))
		{
			return false;
		}
		if (!NJENCMOHHJK.Equals(FAGMGGJEEDO.NJENCMOHHJK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KKJJEMLFHDJ(KKJJEMLFHDJ FAGMGGJEEDO)
		: this()
	{
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		CKJADDOFCEI = FAGMGGJEEDO.CKJADDOFCEI.Clone();
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		EJLBNPGPJAF = FAGMGGJEEDO.EJLBNPGPJAF.Clone();
		PHFOHHDLABG = FAGMGGJEEDO.PHFOHHDLABG;
		GPAMNPOPFPL = FAGMGGJEEDO.GPAMNPOPFPL.Clone();
		ANLIMOLPMAO = FAGMGGJEEDO.ANLIMOLPMAO.Clone();
		KOJJFLDFGHM = ((FAGMGGJEEDO.KOJJFLDFGHM != null) ? FAGMGGJEEDO.KOJJFLDFGHM.Clone() : null);
		MAFJFJODKCC = FAGMGGJEEDO.MAFJFJODKCC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KKJJEMLFHDJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		num ^= CKJADDOFCEI.GetHashCode();
		if (MMDABBJGEAC != FKEIIOAGIOB.GOBLANCAJHP.Default)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		num ^= EJLBNPGPJAF.GetHashCode();
		if (IAPGEFJKMMO != 0L)
		{
			num ^= IAPGEFJKMMO.GetHashCode();
		}
		num ^= GCJPJIEABIH.GetHashCode();
		num ^= ANLIMOLPMAO.GetHashCode();
		if (KOJJFLDFGHM != null)
		{
			num ^= EFFJFPMKDOL.GetHashCode();
		}
		num ^= NJENCMOHHJK.GetHashCode();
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
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		num += CKJADDOFCEI.CalculateSize(AIOIFJNIHEM);
		if (MMDABBJGEAC != FKEIIOAGIOB.GOBLANCAJHP.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MMDABBJGEAC);
		}
		num += EJLBNPGPJAF.CalculateSize(JPGGFCGHLMJ);
		if (IAPGEFJKMMO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IAPGEFJKMMO);
		}
		num += GPAMNPOPFPL.CalculateSize(NHACKFPHKKN);
		num += ANLIMOLPMAO.CalculateSize(CONOCGNDNAL);
		if (KOJJFLDFGHM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EFFJFPMKDOL);
		}
		num += MAFJFJODKCC.CalculateSize(PPEOBBBKNHB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KKJJEMLFHDJ Clone()
	{
		return new KKJJEMLFHDJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KKJJEMLFHDJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HADLJHNHFNC != 0)
		{
			HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
		}
		CKJADDOFCEI.Add(FAGMGGJEEDO.CKJADDOFCEI);
		if (FAGMGGJEEDO.MMDABBJGEAC != FKEIIOAGIOB.GOBLANCAJHP.Default)
		{
			MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
		}
		EJLBNPGPJAF.Add(FAGMGGJEEDO.EJLBNPGPJAF);
		if (FAGMGGJEEDO.IAPGEFJKMMO != 0L)
		{
			IAPGEFJKMMO = FAGMGGJEEDO.IAPGEFJKMMO;
		}
		GPAMNPOPFPL.Add(FAGMGGJEEDO.GPAMNPOPFPL);
		ANLIMOLPMAO.Add(FAGMGGJEEDO.ANLIMOLPMAO);
		if (FAGMGGJEEDO.KOJJFLDFGHM != null)
		{
			if (KOJJFLDFGHM == null)
			{
				EFFJFPMKDOL = new AFMCFBKAKGL();
			}
			EFFJFPMKDOL.MergeFrom(FAGMGGJEEDO.EFFJFPMKDOL);
		}
		MAFJFJODKCC.Add(FAGMGGJEEDO.MAFJFJODKCC);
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
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				CKJADDOFCEI.AddEntriesFrom(ref NJLELAOLJLP, AIOIFJNIHEM);
				break;
			case 32u:
				MMDABBJGEAC = (FKEIIOAGIOB.GOBLANCAJHP)NJLELAOLJLP.ReadEnum();
				break;
			case 42u:
				EJLBNPGPJAF.AddEntriesFrom(ref NJLELAOLJLP, JPGGFCGHLMJ);
				break;
			case 48u:
				IAPGEFJKMMO = NJLELAOLJLP.ReadInt64();
				break;
			case 58u:
				GPAMNPOPFPL.AddEntriesFrom(ref NJLELAOLJLP, NHACKFPHKKN);
				break;
			case 66u:
				ANLIMOLPMAO.AddEntriesFrom(ref NJLELAOLJLP, CONOCGNDNAL);
				break;
			case 74u:
				if (KOJJFLDFGHM == null)
				{
					EFFJFPMKDOL = new AFMCFBKAKGL();
				}
				NJLELAOLJLP.ReadMessage(EFFJFPMKDOL);
				break;
			case 82u:
				MAFJFJODKCC.AddEntriesFrom(ref NJLELAOLJLP, PPEOBBBKNHB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KKJJEMLFHDJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
