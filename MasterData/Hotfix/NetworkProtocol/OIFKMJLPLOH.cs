using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OIFKMJLPLOH : IMessage<OIFKMJLPLOH>, IMessage, IEquatable<OIFKMJLPLOH>, IDeepCloneable<OIFKMJLPLOH>, IBufferMessage
{
	private static readonly MessageParser<OIFKMJLPLOH> MMNJJHHIGGP = new MessageParser<OIFKMJLPLOH>(() => new OIFKMJLPLOH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PCNEDOENKHE = 1;

	private uint GCMBJGNLBAE;

	public const int AGKACFFOMEG = 2;

	private uint INNCKILGHPN;

	public const int HNFHKOHJFBG = 3;

	private uint AIKMKNPKJPE;

	public const int JMJABNLHMHK = 4;

	private uint KOKJCEFFHLA;

	public const int CFCKFKEIHOK = 5;

	private static readonly FieldCodec<uint> PGGOPPFGELH = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> DBCIAABINIP = new RepeatedField<uint>();

	public const int HLBLJLDKKCB = 6;

	private static readonly FieldCodec<uint> CNPLNADNGCM = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> JLIDCACBHGL = new RepeatedField<uint>();

	public const int CJIELLHMMFI = 7;

	private static readonly FieldCodec<uint> FFEIIJIJKFA = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> HIMPMMDHNJF = new RepeatedField<uint>();

	public const int MKHPLBCKBCH = 8;

	private static readonly FieldCodec<uint> EKMKMCLCEJM = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> HMAMOOHEFLO = new RepeatedField<uint>();

	public const int AKOGLANENGG = 9;

	private static readonly FieldCodec<uint> OLHEHDAENGI = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> PHNKOIGLLGI = new RepeatedField<uint>();

	public const int COCEGHHNKPH = 10;

	private static readonly FieldCodec<uint> JKJCJOICNJP = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> IGGHOLOFPNO = new RepeatedField<uint>();

	public const int IBBIHMDJMON = 11;

	private static readonly FieldCodec<uint> AOKJGMGCINI = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> PCFPMIJGFPO = new RepeatedField<uint>();

	public const int DNOFFIMNANN = 12;

	private uint LDDAJOANOFE;

	public const int JFNLIODOAEF = 13;

	private uint KEOONEDFCNF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OIFKMJLPLOH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(162);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GONIKGJDNIG
	{
		get
		{
			return GCMBJGNLBAE;
		}
		set
		{
			GCMBJGNLBAE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BOFNDDFNGMD
	{
		get
		{
			return INNCKILGHPN;
		}
		set
		{
			INNCKILGHPN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EAFKCKMGCMH
	{
		get
		{
			return AIKMKNPKJPE;
		}
		set
		{
			AIKMKNPKJPE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ECCAGBJEMGF
	{
		get
		{
			return KOKJCEFFHLA;
		}
		set
		{
			KOKJCEFFHLA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> EJDJJAOGPIC => DBCIAABINIP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> CJDJLKPBDKB => JLIDCACBHGL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> MPCMGGJACCL => HIMPMMDHNJF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> GDAOBGDLIDL => HMAMOOHEFLO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> PJDDHKEIKNC => PHNKOIGLLGI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FIMALECJHKA => IGGHOLOFPNO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> NJAPFKJDJBP => PCFPMIJGFPO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ANDJIDGGKCO
	{
		get
		{
			return LDDAJOANOFE;
		}
		set
		{
			LDDAJOANOFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KNHDKDIJIIN
	{
		get
		{
			return KEOONEDFCNF;
		}
		set
		{
			KEOONEDFCNF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OIFKMJLPLOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GONIKGJDNIG != FAGMGGJEEDO.GONIKGJDNIG)
		{
			return false;
		}
		if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
		{
			return false;
		}
		if (EAFKCKMGCMH != FAGMGGJEEDO.EAFKCKMGCMH)
		{
			return false;
		}
		if (ECCAGBJEMGF != FAGMGGJEEDO.ECCAGBJEMGF)
		{
			return false;
		}
		if (!DBCIAABINIP.Equals(FAGMGGJEEDO.DBCIAABINIP))
		{
			return false;
		}
		if (!JLIDCACBHGL.Equals(FAGMGGJEEDO.JLIDCACBHGL))
		{
			return false;
		}
		if (!HIMPMMDHNJF.Equals(FAGMGGJEEDO.HIMPMMDHNJF))
		{
			return false;
		}
		if (!HMAMOOHEFLO.Equals(FAGMGGJEEDO.HMAMOOHEFLO))
		{
			return false;
		}
		if (!PHNKOIGLLGI.Equals(FAGMGGJEEDO.PHNKOIGLLGI))
		{
			return false;
		}
		if (!IGGHOLOFPNO.Equals(FAGMGGJEEDO.IGGHOLOFPNO))
		{
			return false;
		}
		if (!PCFPMIJGFPO.Equals(FAGMGGJEEDO.PCFPMIJGFPO))
		{
			return false;
		}
		if (ANDJIDGGKCO != FAGMGGJEEDO.ANDJIDGGKCO)
		{
			return false;
		}
		if (KNHDKDIJIIN != FAGMGGJEEDO.KNHDKDIJIIN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OIFKMJLPLOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GONIKGJDNIG != 0)
			{
				GONIKGJDNIG = FAGMGGJEEDO.GONIKGJDNIG;
			}
			if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
			{
				BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
			}
			if (FAGMGGJEEDO.EAFKCKMGCMH != 0)
			{
				EAFKCKMGCMH = FAGMGGJEEDO.EAFKCKMGCMH;
			}
			if (FAGMGGJEEDO.ECCAGBJEMGF != 0)
			{
				ECCAGBJEMGF = FAGMGGJEEDO.ECCAGBJEMGF;
			}
			DBCIAABINIP.Add(FAGMGGJEEDO.DBCIAABINIP);
			JLIDCACBHGL.Add(FAGMGGJEEDO.JLIDCACBHGL);
			HIMPMMDHNJF.Add(FAGMGGJEEDO.HIMPMMDHNJF);
			HMAMOOHEFLO.Add(FAGMGGJEEDO.HMAMOOHEFLO);
			PHNKOIGLLGI.Add(FAGMGGJEEDO.PHNKOIGLLGI);
			IGGHOLOFPNO.Add(FAGMGGJEEDO.IGGHOLOFPNO);
			PCFPMIJGFPO.Add(FAGMGGJEEDO.PCFPMIJGFPO);
			if (FAGMGGJEEDO.ANDJIDGGKCO != 0)
			{
				ANDJIDGGKCO = FAGMGGJEEDO.ANDJIDGGKCO;
			}
			if (FAGMGGJEEDO.KNHDKDIJIIN != 0)
			{
				KNHDKDIJIIN = FAGMGGJEEDO.KNHDKDIJIIN;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIFKMJLPLOH Clone()
	{
		return new OIFKMJLPLOH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OIFKMJLPLOH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIFKMJLPLOH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIFKMJLPLOH(OIFKMJLPLOH FAGMGGJEEDO)
		: this()
	{
		GCMBJGNLBAE = FAGMGGJEEDO.GCMBJGNLBAE;
		INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
		AIKMKNPKJPE = FAGMGGJEEDO.AIKMKNPKJPE;
		KOKJCEFFHLA = FAGMGGJEEDO.KOKJCEFFHLA;
		DBCIAABINIP = FAGMGGJEEDO.DBCIAABINIP.Clone();
		JLIDCACBHGL = FAGMGGJEEDO.JLIDCACBHGL.Clone();
		HIMPMMDHNJF = FAGMGGJEEDO.HIMPMMDHNJF.Clone();
		HMAMOOHEFLO = FAGMGGJEEDO.HMAMOOHEFLO.Clone();
		PHNKOIGLLGI = FAGMGGJEEDO.PHNKOIGLLGI.Clone();
		IGGHOLOFPNO = FAGMGGJEEDO.IGGHOLOFPNO.Clone();
		PCFPMIJGFPO = FAGMGGJEEDO.PCFPMIJGFPO.Clone();
		LDDAJOANOFE = FAGMGGJEEDO.LDDAJOANOFE;
		KEOONEDFCNF = FAGMGGJEEDO.KEOONEDFCNF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GONIKGJDNIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GONIKGJDNIG);
		}
		if (BOFNDDFNGMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
		}
		if (EAFKCKMGCMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EAFKCKMGCMH);
		}
		if (ECCAGBJEMGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ECCAGBJEMGF);
		}
		DBCIAABINIP.WriteTo(ref PIDKCNDGKEF, PGGOPPFGELH);
		JLIDCACBHGL.WriteTo(ref PIDKCNDGKEF, CNPLNADNGCM);
		HIMPMMDHNJF.WriteTo(ref PIDKCNDGKEF, FFEIIJIJKFA);
		HMAMOOHEFLO.WriteTo(ref PIDKCNDGKEF, EKMKMCLCEJM);
		PHNKOIGLLGI.WriteTo(ref PIDKCNDGKEF, OLHEHDAENGI);
		IGGHOLOFPNO.WriteTo(ref PIDKCNDGKEF, JKJCJOICNJP);
		PCFPMIJGFPO.WriteTo(ref PIDKCNDGKEF, AOKJGMGCINI);
		if (ANDJIDGGKCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(ANDJIDGGKCO);
		}
		if (KNHDKDIJIIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(KNHDKDIJIIN);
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
		if (GONIKGJDNIG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GONIKGJDNIG);
		}
		if (BOFNDDFNGMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
		}
		if (EAFKCKMGCMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAFKCKMGCMH);
		}
		if (ECCAGBJEMGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ECCAGBJEMGF);
		}
		num += DBCIAABINIP.CalculateSize(PGGOPPFGELH);
		num += JLIDCACBHGL.CalculateSize(CNPLNADNGCM);
		num += HIMPMMDHNJF.CalculateSize(FFEIIJIJKFA);
		num += HMAMOOHEFLO.CalculateSize(EKMKMCLCEJM);
		num += PHNKOIGLLGI.CalculateSize(OLHEHDAENGI);
		num += IGGHOLOFPNO.CalculateSize(JKJCJOICNJP);
		num += PCFPMIJGFPO.CalculateSize(AOKJGMGCINI);
		if (ANDJIDGGKCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ANDJIDGGKCO);
		}
		if (KNHDKDIJIIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNHDKDIJIIN);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				GONIKGJDNIG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EAFKCKMGCMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				ECCAGBJEMGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				DBCIAABINIP.AddEntriesFrom(ref NJLELAOLJLP, PGGOPPFGELH);
				break;
			case 48u:
			case 50u:
				JLIDCACBHGL.AddEntriesFrom(ref NJLELAOLJLP, CNPLNADNGCM);
				break;
			case 56u:
			case 58u:
				HIMPMMDHNJF.AddEntriesFrom(ref NJLELAOLJLP, FFEIIJIJKFA);
				break;
			case 64u:
			case 66u:
				HMAMOOHEFLO.AddEntriesFrom(ref NJLELAOLJLP, EKMKMCLCEJM);
				break;
			case 72u:
			case 74u:
				PHNKOIGLLGI.AddEntriesFrom(ref NJLELAOLJLP, OLHEHDAENGI);
				break;
			case 80u:
			case 82u:
				IGGHOLOFPNO.AddEntriesFrom(ref NJLELAOLJLP, JKJCJOICNJP);
				break;
			case 88u:
			case 90u:
				PCFPMIJGFPO.AddEntriesFrom(ref NJLELAOLJLP, AOKJGMGCINI);
				break;
			case 96u:
				ANDJIDGGKCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				KNHDKDIJIIN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GONIKGJDNIG != 0)
		{
			num ^= GONIKGJDNIG.GetHashCode();
		}
		if (BOFNDDFNGMD != 0)
		{
			num ^= BOFNDDFNGMD.GetHashCode();
		}
		if (EAFKCKMGCMH != 0)
		{
			num ^= EAFKCKMGCMH.GetHashCode();
		}
		if (ECCAGBJEMGF != 0)
		{
			num ^= ECCAGBJEMGF.GetHashCode();
		}
		num ^= DBCIAABINIP.GetHashCode();
		num ^= JLIDCACBHGL.GetHashCode();
		num ^= HIMPMMDHNJF.GetHashCode();
		num ^= HMAMOOHEFLO.GetHashCode();
		num ^= PHNKOIGLLGI.GetHashCode();
		num ^= IGGHOLOFPNO.GetHashCode();
		num ^= PCFPMIJGFPO.GetHashCode();
		if (ANDJIDGGKCO != 0)
		{
			num ^= ANDJIDGGKCO.GetHashCode();
		}
		if (KNHDKDIJIIN != 0)
		{
			num ^= KNHDKDIJIIN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
