using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JCLDELJBGOK : FNJFJGIKAEC, IMessage<JCLDELJBGOK>, IMessage, IEquatable<JCLDELJBGOK>, IDeepCloneable<JCLDELJBGOK>
{
	private static readonly MessageParser<JCLDELJBGOK> MMNJJHHIGGP = new MessageParser<JCLDELJBGOK>(() => new JCLDELJBGOK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OOBJMNGFJAO = 2;

	private static readonly FieldCodec<uint> ABCALDJHLLA = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> EHENKOPCJMB = new RepeatedField<uint>();

	public const int GINLGPHCJLM = 3;

	private uint OEKAMIJFMFJ;

	public const int MJBBNMIIDAF = 4;

	private static readonly FieldCodec<uint> JKJOAGHLJIE = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> NMGAHCHAJOB = new RepeatedField<uint>();

	public const int OBCACOIFIML = 5;

	private uint ELJPKPONEMA;

	public const int INKLHNEKGJF = 6;

	private string OJLBHDPDCIH = "";

	public const int OAFNOLGAEHE = 7;

	private static readonly FieldCodec<uint> MCOJNHBNEPH = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> IPNCNPFPCGL = new RepeatedField<uint>();

	public const int CKKJNFPOIEF = 8;

	private string DEMNKNDBLGH = "";

	[DebuggerNonUserCode]
	public static MessageParser<JCLDELJBGOK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlotDormParagraphReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GDCIKCPBCDL => EHENKOPCJMB;

	[DebuggerNonUserCode]
	public uint NAHBGDBECCK
	{
		get
		{
			return OEKAMIJFMFJ;
		}
		set
		{
			OEKAMIJFMFJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FCENCAKNEGK => NMGAHCHAJOB;

	[DebuggerNonUserCode]
	public uint IPGJFMJCEBE
	{
		get
		{
			return ELJPKPONEMA;
		}
		set
		{
			ELJPKPONEMA = value;
		}
	}

	[DebuggerNonUserCode]
	public string DGDHLPECLNN
	{
		get
		{
			return OJLBHDPDCIH;
		}
		set
		{
			OJLBHDPDCIH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BIJGAIHNIEM => IPNCNPFPCGL;

	[DebuggerNonUserCode]
	public string AMAINBNGKAK
	{
		get
		{
			return DEMNKNDBLGH;
		}
		set
		{
			DEMNKNDBLGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> NBLHJDLOIOB => GDCIKCPBCDL;

	public uint PGGIMANOEIO => NAHBGDBECCK;

	public RepeatedField<uint> HCDDMEPCEOL => FCENCAKNEGK;

	public uint NNHHKDOOGGM => IPGJFMJCEBE;

	public string AKAHFJHHCML => DGDHLPECLNN;

	public RepeatedField<uint> IKNHJFEDNFN => BIJGAIHNIEM;

	public string FJPEDDJOIPP => AMAINBNGKAK;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		EHENKOPCJMB.WriteTo(PIDKCNDGKEF, ABCALDJHLLA);
		if (NAHBGDBECCK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NAHBGDBECCK);
		}
		NMGAHCHAJOB.WriteTo(PIDKCNDGKEF, JKJOAGHLJIE);
		if (IPGJFMJCEBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IPGJFMJCEBE);
		}
		if (DGDHLPECLNN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(DGDHLPECLNN);
		}
		IPNCNPFPCGL.WriteTo(PIDKCNDGKEF, MCOJNHBNEPH);
		if (AMAINBNGKAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(AMAINBNGKAK);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JCLDELJBGOK()
	{
	}

	[DebuggerNonUserCode]
	public JCLDELJBGOK Clone()
	{
		return new JCLDELJBGOK(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JCLDELJBGOK);
	}

	[DebuggerNonUserCode]
	public bool Equals(JCLDELJBGOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!EHENKOPCJMB.Equals(FAGMGGJEEDO.EHENKOPCJMB))
		{
			return false;
		}
		if (NAHBGDBECCK != FAGMGGJEEDO.NAHBGDBECCK)
		{
			return false;
		}
		if (!NMGAHCHAJOB.Equals(FAGMGGJEEDO.NMGAHCHAJOB))
		{
			return false;
		}
		if (IPGJFMJCEBE != FAGMGGJEEDO.IPGJFMJCEBE)
		{
			return false;
		}
		if (DGDHLPECLNN != FAGMGGJEEDO.DGDHLPECLNN)
		{
			return false;
		}
		if (!IPNCNPFPCGL.Equals(FAGMGGJEEDO.IPNCNPFPCGL))
		{
			return false;
		}
		if (AMAINBNGKAK != FAGMGGJEEDO.AMAINBNGKAK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= EHENKOPCJMB.GetHashCode();
		if (NAHBGDBECCK != 0)
		{
			num ^= NAHBGDBECCK.GetHashCode();
		}
		num ^= NMGAHCHAJOB.GetHashCode();
		if (IPGJFMJCEBE != 0)
		{
			num ^= IPGJFMJCEBE.GetHashCode();
		}
		if (DGDHLPECLNN.Length != 0)
		{
			num ^= DGDHLPECLNN.GetHashCode();
		}
		num ^= IPNCNPFPCGL.GetHashCode();
		if (AMAINBNGKAK.Length != 0)
		{
			num ^= AMAINBNGKAK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += EHENKOPCJMB.CalculateSize(ABCALDJHLLA);
		if (NAHBGDBECCK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NAHBGDBECCK);
		}
		num += NMGAHCHAJOB.CalculateSize(JKJOAGHLJIE);
		if (IPGJFMJCEBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPGJFMJCEBE);
		}
		if (DGDHLPECLNN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DGDHLPECLNN);
		}
		num += IPNCNPFPCGL.CalculateSize(MCOJNHBNEPH);
		if (AMAINBNGKAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AMAINBNGKAK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JCLDELJBGOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			EHENKOPCJMB.Add(FAGMGGJEEDO.EHENKOPCJMB);
			if (FAGMGGJEEDO.NAHBGDBECCK != 0)
			{
				NAHBGDBECCK = FAGMGGJEEDO.NAHBGDBECCK;
			}
			NMGAHCHAJOB.Add(FAGMGGJEEDO.NMGAHCHAJOB);
			if (FAGMGGJEEDO.IPGJFMJCEBE != 0)
			{
				IPGJFMJCEBE = FAGMGGJEEDO.IPGJFMJCEBE;
			}
			if (FAGMGGJEEDO.DGDHLPECLNN.Length != 0)
			{
				DGDHLPECLNN = FAGMGGJEEDO.DGDHLPECLNN;
			}
			IPNCNPFPCGL.Add(FAGMGGJEEDO.IPNCNPFPCGL);
			if (FAGMGGJEEDO.AMAINBNGKAK.Length != 0)
			{
				AMAINBNGKAK = FAGMGGJEEDO.AMAINBNGKAK;
			}
		}
	}

	[DebuggerNonUserCode]
	public JCLDELJBGOK(JCLDELJBGOK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EHENKOPCJMB = FAGMGGJEEDO.EHENKOPCJMB.Clone();
		OEKAMIJFMFJ = FAGMGGJEEDO.OEKAMIJFMFJ;
		NMGAHCHAJOB = FAGMGGJEEDO.NMGAHCHAJOB.Clone();
		ELJPKPONEMA = FAGMGGJEEDO.ELJPKPONEMA;
		OJLBHDPDCIH = FAGMGGJEEDO.OJLBHDPDCIH;
		IPNCNPFPCGL = FAGMGGJEEDO.IPNCNPFPCGL.Clone();
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				EHENKOPCJMB.AddEntriesFrom(NJLELAOLJLP, ABCALDJHLLA);
				break;
			case 24u:
				NAHBGDBECCK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				NMGAHCHAJOB.AddEntriesFrom(NJLELAOLJLP, JKJOAGHLJIE);
				break;
			case 40u:
				IPGJFMJCEBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				DGDHLPECLNN = NJLELAOLJLP.ReadString();
				break;
			case 56u:
			case 58u:
				IPNCNPFPCGL.AddEntriesFrom(NJLELAOLJLP, MCOJNHBNEPH);
				break;
			case 66u:
				AMAINBNGKAK = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
