using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class ICJGGFDCDGO : IMessage<ICJGGFDCDGO>, IMessage, IEquatable<ICJGGFDCDGO>, IDeepCloneable<ICJGGFDCDGO>, IBufferMessage
{
	private static readonly MessageParser<ICJGGFDCDGO> MMNJJHHIGGP = new MessageParser<ICJGGFDCDGO>(() => new ICJGGFDCDGO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MPPHKMODHPM = 1;

	private uint AICJDDOABMB;

	public const int EGJBEPPDFNO = 2;

	private uint FIPMGOHKOIE;

	public const int KOFEAGGJAGC = 3;

	private static readonly FieldCodec<IOMNALFNFBM> EDJFPCPNBFM = FieldCodec.ForMessage(26u, IOMNALFNFBM.IDHIIDONIOL);

	private readonly RepeatedField<IOMNALFNFBM> PHDDDJENGHA = new RepeatedField<IOMNALFNFBM>();

	public const int FKAOPAAPAIP = 4;

	private static readonly MapField<uint, HDHLMJOKIEC>.Codec OJJJLFJOHLJ = new MapField<uint, HDHLMJOKIEC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HDHLMJOKIEC.IDHIIDONIOL), 34u);

	private readonly MapField<uint, HDHLMJOKIEC> MANFBFNKPMH = new MapField<uint, HDHLMJOKIEC>();

	public const int FJKKGNGKMFM = 5;

	private static readonly MapField<long, LPLLBGALBFH>.Codec JHGMMKOIIDI = new MapField<long, LPLLBGALBFH>.Codec(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForMessage(18u, LPLLBGALBFH.IDHIIDONIOL), 42u);

	private readonly MapField<long, LPLLBGALBFH> EBBEHCJIIBP = new MapField<long, LPLLBGALBFH>();

	public const int PLCGHEALIKF = 6;

	private static readonly MapField<uint, uint>.Codec AEJLGLFIKOC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> MDBILKPMONP = new MapField<uint, uint>();

	public const int FNKPOPEEGAO = 7;

	private uint LMLIONFLFDC;

	public const int BANCFFFDAGG = 8;

	private NAECPFLODJN NAGKGACOAMM;

	public const int ECENFJDKFHK = 9;

	private uint NFCCIIIJHIF;

	public const int DGKFGMBHAKN = 10;

	private long NMODLCLKJMJ;

	public const int BFMFFBGMMNP = 11;

	private long DPFLFIKFIDP;

	public const int ICNOGIEOLKF = 12;

	private static readonly MapField<uint, JHIBJGFPFJL>.Codec GNKLCIDIALF = new MapField<uint, JHIBJGFPFJL>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JHIBJGFPFJL.IDHIIDONIOL), 98u);

	private readonly MapField<uint, JHIBJGFPFJL> IOLMABCKIPM = new MapField<uint, JHIBJGFPFJL>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ICJGGFDCDGO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IJCPDDHKOAK
	{
		get
		{
			return AICJDDOABMB;
		}
		set
		{
			AICJDDOABMB = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FFGLDFHPLLD
	{
		get
		{
			return FIPMGOHKOIE;
		}
		set
		{
			FIPMGOHKOIE = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<IOMNALFNFBM> JLDGJEMAGEL => PHDDDJENGHA;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, HDHLMJOKIEC> FJCFHFDOOOA => MANFBFNKPMH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<long, LPLLBGALBFH> KEHBCCJDEHE => EBBEHCJIIBP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> MGLOOKDDIJG => MDBILKPMONP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DMGOFPOIBOD
	{
		get
		{
			return LMLIONFLFDC;
		}
		set
		{
			LMLIONFLFDC = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NAECPFLODJN HNHDGMPHDOO
	{
		get
		{
			return NAGKGACOAMM;
		}
		set
		{
			NAGKGACOAMM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AMHHCOPHDFD
	{
		get
		{
			return NFCCIIIJHIF;
		}
		set
		{
			NFCCIIIJHIF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LPCLHAAFECG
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long JKOPBEDEBLM
	{
		get
		{
			return DPFLFIKFIDP;
		}
		set
		{
			DPFLFIKFIDP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, JHIBJGFPFJL> FKDPLNPGOKH => IOLMABCKIPM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ICJGGFDCDGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IJCPDDHKOAK != FAGMGGJEEDO.IJCPDDHKOAK)
		{
			return false;
		}
		if (FFGLDFHPLLD != FAGMGGJEEDO.FFGLDFHPLLD)
		{
			return false;
		}
		if (!PHDDDJENGHA.Equals(FAGMGGJEEDO.PHDDDJENGHA))
		{
			return false;
		}
		if (!FJCFHFDOOOA.Equals(FAGMGGJEEDO.FJCFHFDOOOA))
		{
			return false;
		}
		if (!KEHBCCJDEHE.Equals(FAGMGGJEEDO.KEHBCCJDEHE))
		{
			return false;
		}
		if (!MGLOOKDDIJG.Equals(FAGMGGJEEDO.MGLOOKDDIJG))
		{
			return false;
		}
		if (DMGOFPOIBOD != FAGMGGJEEDO.DMGOFPOIBOD)
		{
			return false;
		}
		if (!object.Equals(HNHDGMPHDOO, FAGMGGJEEDO.HNHDGMPHDOO))
		{
			return false;
		}
		if (AMHHCOPHDFD != FAGMGGJEEDO.AMHHCOPHDFD)
		{
			return false;
		}
		if (LPCLHAAFECG != FAGMGGJEEDO.LPCLHAAFECG)
		{
			return false;
		}
		if (JKOPBEDEBLM != FAGMGGJEEDO.JKOPBEDEBLM)
		{
			return false;
		}
		if (!FKDPLNPGOKH.Equals(FAGMGGJEEDO.FKDPLNPGOKH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ICJGGFDCDGO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IJCPDDHKOAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IJCPDDHKOAK);
		}
		if (FFGLDFHPLLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FFGLDFHPLLD);
		}
		PHDDDJENGHA.WriteTo(ref PIDKCNDGKEF, EDJFPCPNBFM);
		MANFBFNKPMH.WriteTo(ref PIDKCNDGKEF, OJJJLFJOHLJ);
		EBBEHCJIIBP.WriteTo(ref PIDKCNDGKEF, JHGMMKOIIDI);
		MDBILKPMONP.WriteTo(ref PIDKCNDGKEF, AEJLGLFIKOC);
		if (DMGOFPOIBOD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(DMGOFPOIBOD);
		}
		if (NAGKGACOAMM != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(HNHDGMPHDOO);
		}
		if (AMHHCOPHDFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(AMHHCOPHDFD);
		}
		if (LPCLHAAFECG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt64(LPCLHAAFECG);
		}
		if (JKOPBEDEBLM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt64(JKOPBEDEBLM);
		}
		IOLMABCKIPM.WriteTo(ref PIDKCNDGKEF, GNKLCIDIALF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IJCPDDHKOAK != 0)
		{
			num ^= IJCPDDHKOAK.GetHashCode();
		}
		if (FFGLDFHPLLD != 0)
		{
			num ^= FFGLDFHPLLD.GetHashCode();
		}
		num ^= PHDDDJENGHA.GetHashCode();
		num ^= FJCFHFDOOOA.GetHashCode();
		num ^= KEHBCCJDEHE.GetHashCode();
		num ^= MGLOOKDDIJG.GetHashCode();
		if (DMGOFPOIBOD != 0)
		{
			num ^= DMGOFPOIBOD.GetHashCode();
		}
		if (NAGKGACOAMM != null)
		{
			num ^= HNHDGMPHDOO.GetHashCode();
		}
		if (AMHHCOPHDFD != 0)
		{
			num ^= AMHHCOPHDFD.GetHashCode();
		}
		if (LPCLHAAFECG != 0L)
		{
			num ^= LPCLHAAFECG.GetHashCode();
		}
		if (JKOPBEDEBLM != 0L)
		{
			num ^= JKOPBEDEBLM.GetHashCode();
		}
		num ^= FKDPLNPGOKH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ICJGGFDCDGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IJCPDDHKOAK != 0)
		{
			IJCPDDHKOAK = FAGMGGJEEDO.IJCPDDHKOAK;
		}
		if (FAGMGGJEEDO.FFGLDFHPLLD != 0)
		{
			FFGLDFHPLLD = FAGMGGJEEDO.FFGLDFHPLLD;
		}
		PHDDDJENGHA.Add(FAGMGGJEEDO.PHDDDJENGHA);
		MANFBFNKPMH.Add(FAGMGGJEEDO.MANFBFNKPMH);
		EBBEHCJIIBP.Add(FAGMGGJEEDO.EBBEHCJIIBP);
		MDBILKPMONP.Add(FAGMGGJEEDO.MDBILKPMONP);
		if (FAGMGGJEEDO.DMGOFPOIBOD != 0)
		{
			DMGOFPOIBOD = FAGMGGJEEDO.DMGOFPOIBOD;
		}
		if (FAGMGGJEEDO.NAGKGACOAMM != null)
		{
			if (NAGKGACOAMM == null)
			{
				HNHDGMPHDOO = new NAECPFLODJN();
			}
			HNHDGMPHDOO.MergeFrom(FAGMGGJEEDO.HNHDGMPHDOO);
		}
		if (FAGMGGJEEDO.AMHHCOPHDFD != 0)
		{
			AMHHCOPHDFD = FAGMGGJEEDO.AMHHCOPHDFD;
		}
		if (FAGMGGJEEDO.LPCLHAAFECG != 0L)
		{
			LPCLHAAFECG = FAGMGGJEEDO.LPCLHAAFECG;
		}
		if (FAGMGGJEEDO.JKOPBEDEBLM != 0L)
		{
			JKOPBEDEBLM = FAGMGGJEEDO.JKOPBEDEBLM;
		}
		IOLMABCKIPM.Add(FAGMGGJEEDO.IOLMABCKIPM);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICJGGFDCDGO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICJGGFDCDGO Clone()
	{
		return new ICJGGFDCDGO(this);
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
		if (IJCPDDHKOAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IJCPDDHKOAK);
		}
		if (FFGLDFHPLLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFGLDFHPLLD);
		}
		num += PHDDDJENGHA.CalculateSize(EDJFPCPNBFM);
		num += MANFBFNKPMH.CalculateSize(OJJJLFJOHLJ);
		num += EBBEHCJIIBP.CalculateSize(JHGMMKOIIDI);
		num += MDBILKPMONP.CalculateSize(AEJLGLFIKOC);
		if (DMGOFPOIBOD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMGOFPOIBOD);
		}
		if (NAGKGACOAMM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HNHDGMPHDOO);
		}
		if (AMHHCOPHDFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMHHCOPHDFD);
		}
		if (LPCLHAAFECG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LPCLHAAFECG);
		}
		if (JKOPBEDEBLM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JKOPBEDEBLM);
		}
		num += IOLMABCKIPM.CalculateSize(GNKLCIDIALF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ICJGGFDCDGO(ICJGGFDCDGO FAGMGGJEEDO)
		: this()
	{
		AICJDDOABMB = FAGMGGJEEDO.AICJDDOABMB;
		FIPMGOHKOIE = FAGMGGJEEDO.FIPMGOHKOIE;
		PHDDDJENGHA = FAGMGGJEEDO.PHDDDJENGHA.Clone();
		MANFBFNKPMH = FAGMGGJEEDO.MANFBFNKPMH.Clone();
		EBBEHCJIIBP = FAGMGGJEEDO.EBBEHCJIIBP.Clone();
		MDBILKPMONP = FAGMGGJEEDO.MDBILKPMONP.Clone();
		LMLIONFLFDC = FAGMGGJEEDO.LMLIONFLFDC;
		NAGKGACOAMM = ((FAGMGGJEEDO.NAGKGACOAMM != null) ? FAGMGGJEEDO.NAGKGACOAMM.Clone() : null);
		NFCCIIIJHIF = FAGMGGJEEDO.NFCCIIIJHIF;
		NMODLCLKJMJ = FAGMGGJEEDO.NMODLCLKJMJ;
		DPFLFIKFIDP = FAGMGGJEEDO.DPFLFIKFIDP;
		IOLMABCKIPM = FAGMGGJEEDO.IOLMABCKIPM.Clone();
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
				IJCPDDHKOAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FFGLDFHPLLD = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				PHDDDJENGHA.AddEntriesFrom(ref NJLELAOLJLP, EDJFPCPNBFM);
				break;
			case 34u:
				MANFBFNKPMH.AddEntriesFrom(ref NJLELAOLJLP, OJJJLFJOHLJ);
				break;
			case 42u:
				EBBEHCJIIBP.AddEntriesFrom(ref NJLELAOLJLP, JHGMMKOIIDI);
				break;
			case 50u:
				MDBILKPMONP.AddEntriesFrom(ref NJLELAOLJLP, AEJLGLFIKOC);
				break;
			case 56u:
				DMGOFPOIBOD = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (NAGKGACOAMM == null)
				{
					HNHDGMPHDOO = new NAECPFLODJN();
				}
				NJLELAOLJLP.ReadMessage(HNHDGMPHDOO);
				break;
			case 72u:
				AMHHCOPHDFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				LPCLHAAFECG = NJLELAOLJLP.ReadInt64();
				break;
			case 88u:
				JKOPBEDEBLM = NJLELAOLJLP.ReadInt64();
				break;
			case 98u:
				IOLMABCKIPM.AddEntriesFrom(ref NJLELAOLJLP, GNKLCIDIALF);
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
