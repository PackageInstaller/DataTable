using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;
using ProtoObject;

public sealed class HGKINLEAPNB : IMessage<HGKINLEAPNB>, IMessage, IEquatable<HGKINLEAPNB>, IDeepCloneable<HGKINLEAPNB>, IBufferMessage
{
	public enum HELBMMJNBIK
	{
		None = 0,
		Timestamp5 = 5,
		Test = 7
	}

	private static readonly MessageParser<HGKINLEAPNB> MMNJJHHIGGP = new MessageParser<HGKINLEAPNB>(() => new HGKINLEAPNB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HLBAODPAFKL = 1;

	private Timestamp BKCOGPJPJMM;

	public const int DIMANAFHPLE = 2;

	private Timestamp FKBIMOEDLFO;

	public const int PLKAMADHNLG = 3;

	private static readonly FieldCodec<Timestamp> GJJBAKCCBKK = FieldCodec.ForMessage(26u, Timestamp.Parser);

	private readonly RepeatedField<Timestamp> GKOJJAHJLKL = new RepeatedField<Timestamp>();

	public const int OGGMPPJLLED = 4;

	private static readonly FieldCodec<Timestamp> OMHOKAPAFAD = FieldCodec.ForMessage(34u, Timestamp.Parser);

	private readonly RepeatedField<Timestamp> HCJIACNIIEO = new RepeatedField<Timestamp>();

	public const int JHNFLJGMLJN = 10;

	private Duration OCCELBOOKHD;

	public const int HIDLFBBHDME = 11;

	private Duration FKFLCEJMJMH;

	public const int DLILBCMFJPB = 12;

	private static readonly FieldCodec<Duration> CHBJOLAJDGG = FieldCodec.ForMessage(98u, Duration.Parser);

	private readonly RepeatedField<Duration> CIAOGMPMAFC = new RepeatedField<Duration>();

	public const int OKLPJOPFKCK = 13;

	private static readonly FieldCodec<Duration> CAEEMLKPAKF = FieldCodec.ForMessage(106u, Duration.Parser);

	private readonly RepeatedField<Duration> PEMFICAIICF = new RepeatedField<Duration>();

	public const int HBPOAEHLOFO = 5;

	public const int AOFJAJIIAPO = 7;

	public const int MIEOHHEGMIH = 6;

	private static readonly MapField<uint, uint>.Codec OPBELAMAOOD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> NAJBBPEDLOM = new MapField<uint, uint>();

	public const int EDEPKCKJCJC = 8;

	private static readonly FieldCodec<uint> HCHCJNCPIOD = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> CJHLLCFFFDP = new RepeatedField<uint>();

	private object ADCPJPLDBEE;

	private HELBMMJNBIK FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HGKINLEAPNB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BaseReflection.Descriptor.MessageTypes.get_Item(19);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp PMBNHFBBLDJ
	{
		get
		{
			return BKCOGPJPJMM;
		}
		set
		{
			BKCOGPJPJMM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Timestamp HCECBGDHKPL
	{
		get
		{
			return FKBIMOEDLFO;
		}
		set
		{
			FKBIMOEDLFO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Timestamp> CAOBPFCOLMK => GKOJJAHJLKL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<Timestamp> FMGPACOMDBI => HCJIACNIIEO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Duration FHGFCABIMMN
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Duration JDBKPNBGPEL
	{
		get
		{
			return FKFLCEJMJMH;
		}
		set
		{
			FKFLCEJMJMH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<Duration> LOPOPEOCGCH => CIAOGMPMAFC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Duration> JDADOJLMNOB => PEMFICAIICF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp MMBIJMKFKDJ
	{
		get
		{
			if (FMJKOJJGBMA != HELBMMJNBIK.Timestamp5)
			{
				return null;
			}
			return (Timestamp)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((!(value == null)) ? HELBMMJNBIK.Timestamp5 : HELBMMJNBIK.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KOPEFMIMJMK
	{
		get
		{
			if (FMJKOJJGBMA != HELBMMJNBIK.Test)
			{
				return 0u;
			}
			return (uint)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = HELBMMJNBIK.Test;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AILLJFKNAEJ => CJHLLCFFFDP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HELBMMJNBIK OCBKOKIHDOB => FMJKOJJGBMA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = HELBMMJNBIK.None;
		ADCPJPLDBEE = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HGKINLEAPNB()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HGKINLEAPNB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(PMBNHFBBLDJ, FAGMGGJEEDO.PMBNHFBBLDJ))
		{
			return false;
		}
		if (!object.Equals(HCECBGDHKPL, FAGMGGJEEDO.HCECBGDHKPL))
		{
			return false;
		}
		if (!GKOJJAHJLKL.Equals(FAGMGGJEEDO.GKOJJAHJLKL))
		{
			return false;
		}
		if (!HCJIACNIIEO.Equals(FAGMGGJEEDO.HCJIACNIIEO))
		{
			return false;
		}
		if (!object.Equals(FHGFCABIMMN, FAGMGGJEEDO.FHGFCABIMMN))
		{
			return false;
		}
		if (!object.Equals(JDBKPNBGPEL, FAGMGGJEEDO.JDBKPNBGPEL))
		{
			return false;
		}
		if (!CIAOGMPMAFC.Equals(FAGMGGJEEDO.CIAOGMPMAFC))
		{
			return false;
		}
		if (!PEMFICAIICF.Equals(FAGMGGJEEDO.PEMFICAIICF))
		{
			return false;
		}
		if (!object.Equals(MMBIJMKFKDJ, FAGMGGJEEDO.MMBIJMKFKDJ))
		{
			return false;
		}
		if (KOPEFMIMJMK != FAGMGGJEEDO.KOPEFMIMJMK)
		{
			return false;
		}
		if (!BJHIGAPDGBP.Equals(FAGMGGJEEDO.BJHIGAPDGBP))
		{
			return false;
		}
		if (!CJHLLCFFFDP.Equals(FAGMGGJEEDO.CJHLLCFFFDP))
		{
			return false;
		}
		if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HGKINLEAPNB(HGKINLEAPNB FAGMGGJEEDO)
		: this()
	{
		BKCOGPJPJMM = ((FAGMGGJEEDO.BKCOGPJPJMM != null) ? FAGMGGJEEDO.BKCOGPJPJMM.Clone() : null);
		FKBIMOEDLFO = ((FAGMGGJEEDO.FKBIMOEDLFO != null) ? FAGMGGJEEDO.FKBIMOEDLFO.Clone() : null);
		GKOJJAHJLKL = FAGMGGJEEDO.GKOJJAHJLKL.Clone();
		HCJIACNIIEO = FAGMGGJEEDO.HCJIACNIIEO.Clone();
		OCCELBOOKHD = ((FAGMGGJEEDO.OCCELBOOKHD != null) ? FAGMGGJEEDO.OCCELBOOKHD.Clone() : null);
		FKFLCEJMJMH = ((FAGMGGJEEDO.FKFLCEJMJMH != null) ? FAGMGGJEEDO.FKFLCEJMJMH.Clone() : null);
		CIAOGMPMAFC = FAGMGGJEEDO.CIAOGMPMAFC.Clone();
		PEMFICAIICF = FAGMGGJEEDO.PEMFICAIICF.Clone();
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
		CJHLLCFFFDP = FAGMGGJEEDO.CJHLLCFFFDP.Clone();
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case HELBMMJNBIK.Timestamp5:
			MMBIJMKFKDJ = FAGMGGJEEDO.MMBIJMKFKDJ.Clone();
			break;
		case HELBMMJNBIK.Test:
			KOPEFMIMJMK = FAGMGGJEEDO.KOPEFMIMJMK;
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
			case 10u:
				if (BKCOGPJPJMM == null)
				{
					PMBNHFBBLDJ = new Timestamp();
				}
				NJLELAOLJLP.ReadMessage(PMBNHFBBLDJ);
				break;
			case 18u:
				if (FKBIMOEDLFO == null)
				{
					HCECBGDHKPL = new Timestamp();
				}
				NJLELAOLJLP.ReadMessage(HCECBGDHKPL);
				break;
			case 26u:
				GKOJJAHJLKL.AddEntriesFrom(ref NJLELAOLJLP, GJJBAKCCBKK);
				break;
			case 34u:
				HCJIACNIIEO.AddEntriesFrom(ref NJLELAOLJLP, OMHOKAPAFAD);
				break;
			case 42u:
			{
				Timestamp timestamp = new Timestamp();
				if (FMJKOJJGBMA == HELBMMJNBIK.Timestamp5)
				{
					timestamp.MergeFrom(MMBIJMKFKDJ);
				}
				NJLELAOLJLP.ReadMessage(timestamp);
				MMBIJMKFKDJ = timestamp;
				break;
			}
			case 50u:
				NAJBBPEDLOM.AddEntriesFrom(ref NJLELAOLJLP, OPBELAMAOOD);
				break;
			case 56u:
				KOPEFMIMJMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				CJHLLCFFFDP.AddEntriesFrom(ref NJLELAOLJLP, HCHCJNCPIOD);
				break;
			case 82u:
				if (OCCELBOOKHD == null)
				{
					FHGFCABIMMN = new Duration();
				}
				NJLELAOLJLP.ReadMessage(FHGFCABIMMN);
				break;
			case 90u:
				if (FKFLCEJMJMH == null)
				{
					JDBKPNBGPEL = new Duration();
				}
				NJLELAOLJLP.ReadMessage(JDBKPNBGPEL);
				break;
			case 98u:
				CIAOGMPMAFC.AddEntriesFrom(ref NJLELAOLJLP, CHBJOLAJDGG);
				break;
			case 106u:
				PEMFICAIICF.AddEntriesFrom(ref NJLELAOLJLP, CAEEMLKPAKF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BKCOGPJPJMM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PMBNHFBBLDJ);
		}
		if (FKBIMOEDLFO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HCECBGDHKPL);
		}
		num += GKOJJAHJLKL.CalculateSize(GJJBAKCCBKK);
		num += HCJIACNIIEO.CalculateSize(OMHOKAPAFAD);
		if (OCCELBOOKHD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FHGFCABIMMN);
		}
		if (FKFLCEJMJMH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JDBKPNBGPEL);
		}
		num += CIAOGMPMAFC.CalculateSize(CHBJOLAJDGG);
		num += PEMFICAIICF.CalculateSize(CAEEMLKPAKF);
		if (FMJKOJJGBMA == HELBMMJNBIK.Timestamp5)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MMBIJMKFKDJ);
		}
		if (FMJKOJJGBMA == HELBMMJNBIK.Test)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KOPEFMIMJMK);
		}
		num += NAJBBPEDLOM.CalculateSize(OPBELAMAOOD);
		num += CJHLLCFFFDP.CalculateSize(HCHCJNCPIOD);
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
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HGKINLEAPNB Clone()
	{
		return new HGKINLEAPNB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HGKINLEAPNB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BKCOGPJPJMM != null)
		{
			if (BKCOGPJPJMM == null)
			{
				PMBNHFBBLDJ = new Timestamp();
			}
			PMBNHFBBLDJ.MergeFrom(FAGMGGJEEDO.PMBNHFBBLDJ);
		}
		if (FAGMGGJEEDO.FKBIMOEDLFO != null)
		{
			if (FKBIMOEDLFO == null)
			{
				HCECBGDHKPL = new Timestamp();
			}
			HCECBGDHKPL.MergeFrom(FAGMGGJEEDO.HCECBGDHKPL);
		}
		GKOJJAHJLKL.Add(FAGMGGJEEDO.GKOJJAHJLKL);
		HCJIACNIIEO.Add(FAGMGGJEEDO.HCJIACNIIEO);
		if (FAGMGGJEEDO.OCCELBOOKHD != null)
		{
			if (OCCELBOOKHD == null)
			{
				FHGFCABIMMN = new Duration();
			}
			FHGFCABIMMN.MergeFrom(FAGMGGJEEDO.FHGFCABIMMN);
		}
		if (FAGMGGJEEDO.FKFLCEJMJMH != null)
		{
			if (FKFLCEJMJMH == null)
			{
				JDBKPNBGPEL = new Duration();
			}
			JDBKPNBGPEL.MergeFrom(FAGMGGJEEDO.JDBKPNBGPEL);
		}
		CIAOGMPMAFC.Add(FAGMGGJEEDO.CIAOGMPMAFC);
		PEMFICAIICF.Add(FAGMGGJEEDO.PEMFICAIICF);
		NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		CJHLLCFFFDP.Add(FAGMGGJEEDO.CJHLLCFFFDP);
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case HELBMMJNBIK.Timestamp5:
			if (MMBIJMKFKDJ == null)
			{
				MMBIJMKFKDJ = new Timestamp();
			}
			MMBIJMKFKDJ.MergeFrom(FAGMGGJEEDO.MMBIJMKFKDJ);
			break;
		case HELBMMJNBIK.Test:
			KOPEFMIMJMK = FAGMGGJEEDO.KOPEFMIMJMK;
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		return Equals(FAGMGGJEEDO as HGKINLEAPNB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BKCOGPJPJMM != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(PMBNHFBBLDJ);
		}
		if (FKBIMOEDLFO != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HCECBGDHKPL);
		}
		GKOJJAHJLKL.WriteTo(ref PIDKCNDGKEF, GJJBAKCCBKK);
		HCJIACNIIEO.WriteTo(ref PIDKCNDGKEF, OMHOKAPAFAD);
		if (FMJKOJJGBMA == HELBMMJNBIK.Timestamp5)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MMBIJMKFKDJ);
		}
		NAJBBPEDLOM.WriteTo(ref PIDKCNDGKEF, OPBELAMAOOD);
		if (FMJKOJJGBMA == HELBMMJNBIK.Test)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KOPEFMIMJMK);
		}
		CJHLLCFFFDP.WriteTo(ref PIDKCNDGKEF, HCHCJNCPIOD);
		if (OCCELBOOKHD != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(FHGFCABIMMN);
		}
		if (FKFLCEJMJMH != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(JDBKPNBGPEL);
		}
		CIAOGMPMAFC.WriteTo(ref PIDKCNDGKEF, CHBJOLAJDGG);
		PEMFICAIICF.WriteTo(ref PIDKCNDGKEF, CAEEMLKPAKF);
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
		if (BKCOGPJPJMM != null)
		{
			num ^= PMBNHFBBLDJ.GetHashCode();
		}
		if (FKBIMOEDLFO != null)
		{
			num ^= HCECBGDHKPL.GetHashCode();
		}
		num ^= GKOJJAHJLKL.GetHashCode();
		num ^= HCJIACNIIEO.GetHashCode();
		if (OCCELBOOKHD != null)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (FKFLCEJMJMH != null)
		{
			num ^= JDBKPNBGPEL.GetHashCode();
		}
		num ^= CIAOGMPMAFC.GetHashCode();
		num ^= PEMFICAIICF.GetHashCode();
		if (FMJKOJJGBMA == HELBMMJNBIK.Timestamp5)
		{
			num ^= MMBIJMKFKDJ.GetHashCode();
		}
		if (FMJKOJJGBMA == HELBMMJNBIK.Test)
		{
			num ^= KOPEFMIMJMK.GetHashCode();
		}
		num ^= BJHIGAPDGBP.GetHashCode();
		num ^= CJHLLCFFFDP.GetHashCode();
		num ^= (int)FMJKOJJGBMA;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
