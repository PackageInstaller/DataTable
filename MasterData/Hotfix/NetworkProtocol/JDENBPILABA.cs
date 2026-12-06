using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JDENBPILABA : IMessage<JDENBPILABA>, IMessage, IEquatable<JDENBPILABA>, IDeepCloneable<JDENBPILABA>, IBufferMessage
{
	private static readonly MessageParser<JDENBPILABA> MMNJJHHIGGP = new MessageParser<JDENBPILABA>(() => new JDENBPILABA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ANMHDHEOICH = 1;

	private uint LACDDELCCFI;

	public const int KOOPBAADNLO = 2;

	private uint KKBCLIFEBKF;

	public const int HEKGOGMABBK = 3;

	private uint BMGENHFOKLL;

	public const int FODIHEBMDHD = 4;

	private bool DILOBNOENPK;

	public const int JHFICGHIHNB = 5;

	private static readonly FieldCodec<uint> JGHLCLBONAA = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> IEMACILEAHP = new RepeatedField<uint>();

	public const int FNLJOAOEKNC = 6;

	private uint NFCCAAGAKLF;

	public const int PDMECDLNENM = 7;

	private static readonly FieldCodec<uint> MCIAJKGIODC = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> LAJDIJPDFIL = new RepeatedField<uint>();

	public const int CEBIAMDLOBF = 8;

	private uint MENMOEKIBLJ;

	public const int EBPKCGOHPKD = 9;

	private uint ADIGBNCLOPB;

	public const int CCOCMCNJMOA = 10;

	private uint PAPHFLMADPI;

	public const int CCOCMPEFCKL = 11;

	private static readonly FieldCodec<EGHEMKJJCAM> GIOACIBINHC = FieldCodec.ForMessage(90u, EGHEMKJJCAM.IDHIIDONIOL);

	private readonly RepeatedField<EGHEMKJJCAM> NCHDFFHFDIF = new RepeatedField<EGHEMKJJCAM>();

	public const int EDGKELELGEG = 12;

	private static readonly FieldCodec<MFMNNPAKPGG> FKFDBNOIMCN = FieldCodec.ForMessage(98u, MFMNNPAKPGG.IDHIIDONIOL);

	private readonly RepeatedField<MFMNNPAKPGG> LGDIBOJCGPB = new RepeatedField<MFMNNPAKPGG>();

	public const int LHJBCCHLLHB = 13;

	private AEJILDMIJJK OABFILPBLDD;

	public const int FNPEONAHLME = 14;

	private uint KGNOOPJAEKH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JDENBPILABA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(23);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PHFCPKNENHD
	{
		get
		{
			return LACDDELCCFI;
		}
		set
		{
			LACDDELCCFI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JDKOBKHPMNP
	{
		get
		{
			return KKBCLIFEBKF;
		}
		set
		{
			KKBCLIFEBKF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GKIAGOKLPCG
	{
		get
		{
			return BMGENHFOKLL;
		}
		set
		{
			BMGENHFOKLL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool IKHGOMOBBNC
	{
		get
		{
			return DILOBNOENPK;
		}
		set
		{
			DILOBNOENPK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> PLDIIMJJKNK => IEMACILEAHP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EGMICGKCMMH
	{
		get
		{
			return NFCCAAGAKLF;
		}
		set
		{
			NFCCAAGAKLF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> GALNCKLBBCM => LAJDIJPDFIL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FKJBEHMNAPM
	{
		get
		{
			return MENMOEKIBLJ;
		}
		set
		{
			MENMOEKIBLJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MDDPNHHJHFK
	{
		get
		{
			return PAPHFLMADPI;
		}
		set
		{
			PAPHFLMADPI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<EGHEMKJJCAM> AKPDIFDDPGD => NCHDFFHFDIF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MFMNNPAKPGG> AGLJALFIIIG => LGDIBOJCGPB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AEJILDMIJJK BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GAHPFEDMAMA
	{
		get
		{
			return KGNOOPJAEKH;
		}
		set
		{
			KGNOOPJAEKH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JDENBPILABA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JDENBPILABA(JDENBPILABA FAGMGGJEEDO)
		: this()
	{
		LACDDELCCFI = FAGMGGJEEDO.LACDDELCCFI;
		KKBCLIFEBKF = FAGMGGJEEDO.KKBCLIFEBKF;
		BMGENHFOKLL = FAGMGGJEEDO.BMGENHFOKLL;
		DILOBNOENPK = FAGMGGJEEDO.DILOBNOENPK;
		IEMACILEAHP = FAGMGGJEEDO.IEMACILEAHP.Clone();
		NFCCAAGAKLF = FAGMGGJEEDO.NFCCAAGAKLF;
		LAJDIJPDFIL = FAGMGGJEEDO.LAJDIJPDFIL.Clone();
		MENMOEKIBLJ = FAGMGGJEEDO.MENMOEKIBLJ;
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		PAPHFLMADPI = FAGMGGJEEDO.PAPHFLMADPI;
		NCHDFFHFDIF = FAGMGGJEEDO.NCHDFFHFDIF.Clone();
		LGDIBOJCGPB = FAGMGGJEEDO.LGDIBOJCGPB.Clone();
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		KGNOOPJAEKH = FAGMGGJEEDO.KGNOOPJAEKH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JDENBPILABA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PHFCPKNENHD != 0)
			{
				PHFCPKNENHD = FAGMGGJEEDO.PHFCPKNENHD;
			}
			if (FAGMGGJEEDO.JDKOBKHPMNP != 0)
			{
				JDKOBKHPMNP = FAGMGGJEEDO.JDKOBKHPMNP;
			}
			if (FAGMGGJEEDO.GKIAGOKLPCG != 0)
			{
				GKIAGOKLPCG = FAGMGGJEEDO.GKIAGOKLPCG;
			}
			if (FAGMGGJEEDO.IKHGOMOBBNC)
			{
				IKHGOMOBBNC = FAGMGGJEEDO.IKHGOMOBBNC;
			}
			IEMACILEAHP.Add(FAGMGGJEEDO.IEMACILEAHP);
			if (FAGMGGJEEDO.EGMICGKCMMH != 0)
			{
				EGMICGKCMMH = FAGMGGJEEDO.EGMICGKCMMH;
			}
			LAJDIJPDFIL.Add(FAGMGGJEEDO.LAJDIJPDFIL);
			if (FAGMGGJEEDO.FKJBEHMNAPM != 0)
			{
				FKJBEHMNAPM = FAGMGGJEEDO.FKJBEHMNAPM;
			}
			if (FAGMGGJEEDO.PFINJNBFBFG != 0)
			{
				PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
			}
			if (FAGMGGJEEDO.MDDPNHHJHFK != 0)
			{
				MDDPNHHJHFK = FAGMGGJEEDO.MDDPNHHJHFK;
			}
			NCHDFFHFDIF.Add(FAGMGGJEEDO.NCHDFFHFDIF);
			LGDIBOJCGPB.Add(FAGMGGJEEDO.LGDIBOJCGPB);
			if (FAGMGGJEEDO.BFNMHCFDELN != AEJILDMIJJK.None)
			{
				BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
			}
			if (FAGMGGJEEDO.GAHPFEDMAMA != 0)
			{
				GAHPFEDMAMA = FAGMGGJEEDO.GAHPFEDMAMA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JDENBPILABA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PHFCPKNENHD != FAGMGGJEEDO.PHFCPKNENHD)
		{
			return false;
		}
		if (JDKOBKHPMNP != FAGMGGJEEDO.JDKOBKHPMNP)
		{
			return false;
		}
		if (GKIAGOKLPCG != FAGMGGJEEDO.GKIAGOKLPCG)
		{
			return false;
		}
		if (IKHGOMOBBNC != FAGMGGJEEDO.IKHGOMOBBNC)
		{
			return false;
		}
		if (!IEMACILEAHP.Equals(FAGMGGJEEDO.IEMACILEAHP))
		{
			return false;
		}
		if (EGMICGKCMMH != FAGMGGJEEDO.EGMICGKCMMH)
		{
			return false;
		}
		if (!LAJDIJPDFIL.Equals(FAGMGGJEEDO.LAJDIJPDFIL))
		{
			return false;
		}
		if (FKJBEHMNAPM != FAGMGGJEEDO.FKJBEHMNAPM)
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (MDDPNHHJHFK != FAGMGGJEEDO.MDDPNHHJHFK)
		{
			return false;
		}
		if (!NCHDFFHFDIF.Equals(FAGMGGJEEDO.NCHDFFHFDIF))
		{
			return false;
		}
		if (!LGDIBOJCGPB.Equals(FAGMGGJEEDO.LGDIBOJCGPB))
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (GAHPFEDMAMA != FAGMGGJEEDO.GAHPFEDMAMA)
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
		if (PHFCPKNENHD != 0)
		{
			num ^= PHFCPKNENHD.GetHashCode();
		}
		if (JDKOBKHPMNP != 0)
		{
			num ^= JDKOBKHPMNP.GetHashCode();
		}
		if (GKIAGOKLPCG != 0)
		{
			num ^= GKIAGOKLPCG.GetHashCode();
		}
		if (IKHGOMOBBNC)
		{
			num ^= IKHGOMOBBNC.GetHashCode();
		}
		num ^= IEMACILEAHP.GetHashCode();
		if (EGMICGKCMMH != 0)
		{
			num ^= EGMICGKCMMH.GetHashCode();
		}
		num ^= LAJDIJPDFIL.GetHashCode();
		if (FKJBEHMNAPM != 0)
		{
			num ^= FKJBEHMNAPM.GetHashCode();
		}
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (MDDPNHHJHFK != 0)
		{
			num ^= MDDPNHHJHFK.GetHashCode();
		}
		num ^= NCHDFFHFDIF.GetHashCode();
		num ^= LGDIBOJCGPB.GetHashCode();
		if (BFNMHCFDELN != AEJILDMIJJK.None)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (GAHPFEDMAMA != 0)
		{
			num ^= GAHPFEDMAMA.GetHashCode();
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
				PHFCPKNENHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JDKOBKHPMNP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GKIAGOKLPCG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IKHGOMOBBNC = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
			case 42u:
				IEMACILEAHP.AddEntriesFrom(ref NJLELAOLJLP, JGHLCLBONAA);
				break;
			case 48u:
				EGMICGKCMMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				LAJDIJPDFIL.AddEntriesFrom(ref NJLELAOLJLP, MCIAJKGIODC);
				break;
			case 64u:
				FKJBEHMNAPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				MDDPNHHJHFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				NCHDFFHFDIF.AddEntriesFrom(ref NJLELAOLJLP, GIOACIBINHC);
				break;
			case 98u:
				LGDIBOJCGPB.AddEntriesFrom(ref NJLELAOLJLP, FKFDBNOIMCN);
				break;
			case 104u:
				BFNMHCFDELN = (AEJILDMIJJK)NJLELAOLJLP.ReadEnum();
				break;
			case 112u:
				GAHPFEDMAMA = NJLELAOLJLP.ReadUInt32();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JDENBPILABA Clone()
	{
		return new JDENBPILABA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PHFCPKNENHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHFCPKNENHD);
		}
		if (JDKOBKHPMNP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JDKOBKHPMNP);
		}
		if (GKIAGOKLPCG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKIAGOKLPCG);
		}
		if (IKHGOMOBBNC)
		{
			num += 2;
		}
		num += IEMACILEAHP.CalculateSize(JGHLCLBONAA);
		if (EGMICGKCMMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGMICGKCMMH);
		}
		num += LAJDIJPDFIL.CalculateSize(MCIAJKGIODC);
		if (FKJBEHMNAPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKJBEHMNAPM);
		}
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (MDDPNHHJHFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MDDPNHHJHFK);
		}
		num += NCHDFFHFDIF.CalculateSize(GIOACIBINHC);
		num += LGDIBOJCGPB.CalculateSize(FKFDBNOIMCN);
		if (BFNMHCFDELN != AEJILDMIJJK.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BFNMHCFDELN);
		}
		if (GAHPFEDMAMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GAHPFEDMAMA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JDENBPILABA()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PHFCPKNENHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PHFCPKNENHD);
		}
		if (JDKOBKHPMNP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JDKOBKHPMNP);
		}
		if (GKIAGOKLPCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GKIAGOKLPCG);
		}
		if (IKHGOMOBBNC)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(IKHGOMOBBNC);
		}
		IEMACILEAHP.WriteTo(ref PIDKCNDGKEF, JGHLCLBONAA);
		if (EGMICGKCMMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(EGMICGKCMMH);
		}
		LAJDIJPDFIL.WriteTo(ref PIDKCNDGKEF, MCIAJKGIODC);
		if (FKJBEHMNAPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(FKJBEHMNAPM);
		}
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (MDDPNHHJHFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(MDDPNHHJHFK);
		}
		NCHDFFHFDIF.WriteTo(ref PIDKCNDGKEF, GIOACIBINHC);
		LGDIBOJCGPB.WriteTo(ref PIDKCNDGKEF, FKFDBNOIMCN);
		if (BFNMHCFDELN != AEJILDMIJJK.None)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteEnum((int)BFNMHCFDELN);
		}
		if (GAHPFEDMAMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(GAHPFEDMAMA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
