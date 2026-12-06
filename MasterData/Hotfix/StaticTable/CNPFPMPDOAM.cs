using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CNPFPMPDOAM : FNJFJGIKAEC, IMessage<CNPFPMPDOAM>, IMessage, IEquatable<CNPFPMPDOAM>, IDeepCloneable<CNPFPMPDOAM>
{
	private static readonly MessageParser<CNPFPMPDOAM> MMNJJHHIGGP = new MessageParser<CNPFPMPDOAM>(() => new CNPFPMPDOAM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JKIDPCLDLKK = 2;

	private string PNLCFILIBKO = "";

	public const int DDPBCNLFJEI = 3;

	private static readonly FieldCodec<string> KFKIKGCBOBI = FieldCodec.ForString(26u);

	private readonly RepeatedField<string> KLGHJIAALEF = new RepeatedField<string>();

	public const int NDIFKNACLMG = 4;

	private string HNDCLGBNING = "";

	public const int BLOCEGKAKGJ = 5;

	private static readonly FieldCodec<string> NIIBBIGIAIJ = FieldCodec.ForString(42u);

	private readonly RepeatedField<string> BLNGCLBNJPB = new RepeatedField<string>();

	public const int CKKJNFPOIEF = 6;

	private string DEMNKNDBLGH = "";

	public const int BHGNCBNLAML = 7;

	private string PJPCJBKFMOO = "";

	[DebuggerNonUserCode]
	public static MessageParser<CNPFPMPDOAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageChallengeConditionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string PJEELIDHJJM
	{
		get
		{
			return PNLCFILIBKO;
		}
		set
		{
			PNLCFILIBKO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> JHPDKJJONBK => KLGHJIAALEF;

	[DebuggerNonUserCode]
	public string NGJHKKNDJKO
	{
		get
		{
			return HNDCLGBNING;
		}
		set
		{
			HNDCLGBNING = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> FNGFFCAAIPC => BLNGCLBNJPB;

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

	[DebuggerNonUserCode]
	public string BKIJNPPAFJI
	{
		get
		{
			return PJPCJBKFMOO;
		}
		set
		{
			PJPCJBKFMOO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string CIGEINLGAGO => PJEELIDHJJM;

	public RepeatedField<string> LIJGLGIOGNO => JHPDKJJONBK;

	public string JPBGIGFHCAP => NGJHKKNDJKO;

	public RepeatedField<string> OIOPKKJAHBK => FNGFFCAAIPC;

	public string FJPEDDJOIPP => AMAINBNGKAK;

	public string JKHNAFFGGNJ => BKIJNPPAFJI;

	[DebuggerNonUserCode]
	public CNPFPMPDOAM()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
			case 18u:
				PJEELIDHJJM = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				KLGHJIAALEF.AddEntriesFrom(NJLELAOLJLP, KFKIKGCBOBI);
				break;
			case 34u:
				NGJHKKNDJKO = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				BLNGCLBNJPB.AddEntriesFrom(NJLELAOLJLP, NIIBBIGIAIJ);
				break;
			case 50u:
				AMAINBNGKAK = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				BKIJNPPAFJI = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PJEELIDHJJM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PJEELIDHJJM);
		}
		num += KLGHJIAALEF.CalculateSize(KFKIKGCBOBI);
		if (NGJHKKNDJKO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NGJHKKNDJKO);
		}
		num += BLNGCLBNJPB.CalculateSize(NIIBBIGIAIJ);
		if (AMAINBNGKAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AMAINBNGKAK);
		}
		if (BKIJNPPAFJI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BKIJNPPAFJI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CNPFPMPDOAM Clone()
	{
		return new CNPFPMPDOAM(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNPFPMPDOAM);
	}

	[DebuggerNonUserCode]
	public CNPFPMPDOAM(CNPFPMPDOAM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PNLCFILIBKO = FAGMGGJEEDO.PNLCFILIBKO;
		KLGHJIAALEF = FAGMGGJEEDO.KLGHJIAALEF.Clone();
		HNDCLGBNING = FAGMGGJEEDO.HNDCLGBNING;
		BLNGCLBNJPB = FAGMGGJEEDO.BLNGCLBNJPB.Clone();
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH;
		PJPCJBKFMOO = FAGMGGJEEDO.PJPCJBKFMOO;
	}

	[DebuggerNonUserCode]
	public bool Equals(CNPFPMPDOAM FAGMGGJEEDO)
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
		if (PJEELIDHJJM != FAGMGGJEEDO.PJEELIDHJJM)
		{
			return false;
		}
		if (!KLGHJIAALEF.Equals(FAGMGGJEEDO.KLGHJIAALEF))
		{
			return false;
		}
		if (NGJHKKNDJKO != FAGMGGJEEDO.NGJHKKNDJKO)
		{
			return false;
		}
		if (!BLNGCLBNJPB.Equals(FAGMGGJEEDO.BLNGCLBNJPB))
		{
			return false;
		}
		if (AMAINBNGKAK != FAGMGGJEEDO.AMAINBNGKAK)
		{
			return false;
		}
		if (BKIJNPPAFJI != FAGMGGJEEDO.BKIJNPPAFJI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CNPFPMPDOAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PJEELIDHJJM.Length != 0)
			{
				PJEELIDHJJM = FAGMGGJEEDO.PJEELIDHJJM;
			}
			KLGHJIAALEF.Add(FAGMGGJEEDO.KLGHJIAALEF);
			if (FAGMGGJEEDO.NGJHKKNDJKO.Length != 0)
			{
				NGJHKKNDJKO = FAGMGGJEEDO.NGJHKKNDJKO;
			}
			BLNGCLBNJPB.Add(FAGMGGJEEDO.BLNGCLBNJPB);
			if (FAGMGGJEEDO.AMAINBNGKAK.Length != 0)
			{
				AMAINBNGKAK = FAGMGGJEEDO.AMAINBNGKAK;
			}
			if (FAGMGGJEEDO.BKIJNPPAFJI.Length != 0)
			{
				BKIJNPPAFJI = FAGMGGJEEDO.BKIJNPPAFJI;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PJEELIDHJJM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(PJEELIDHJJM);
		}
		KLGHJIAALEF.WriteTo(PIDKCNDGKEF, KFKIKGCBOBI);
		if (NGJHKKNDJKO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(NGJHKKNDJKO);
		}
		BLNGCLBNJPB.WriteTo(PIDKCNDGKEF, NIIBBIGIAIJ);
		if (AMAINBNGKAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(AMAINBNGKAK);
		}
		if (BKIJNPPAFJI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(BKIJNPPAFJI);
		}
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
		if (PJEELIDHJJM.Length != 0)
		{
			num ^= PJEELIDHJJM.GetHashCode();
		}
		num ^= KLGHJIAALEF.GetHashCode();
		if (NGJHKKNDJKO.Length != 0)
		{
			num ^= NGJHKKNDJKO.GetHashCode();
		}
		num ^= BLNGCLBNJPB.GetHashCode();
		if (AMAINBNGKAK.Length != 0)
		{
			num ^= AMAINBNGKAK.GetHashCode();
		}
		if (BKIJNPPAFJI.Length != 0)
		{
			num ^= BKIJNPPAFJI.GetHashCode();
		}
		return num;
	}
}
