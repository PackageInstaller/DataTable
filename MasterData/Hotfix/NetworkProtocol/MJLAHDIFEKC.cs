using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MJLAHDIFEKC : IMessage<MJLAHDIFEKC>, IMessage, IEquatable<MJLAHDIFEKC>, IDeepCloneable<MJLAHDIFEKC>, IBufferMessage
{
	private static readonly MessageParser<MJLAHDIFEKC> MMNJJHHIGGP = new MessageParser<MJLAHDIFEKC>(() => new MJLAHDIFEKC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GBDHDCOKKAH = 1;

	private uint HCOJDKJBFPP;

	public const int MGAMEICDGJL = 2;

	private uint IFPEMKOCIBB;

	public const int LAILNFCBIII = 3;

	private uint JGLGLMIEOHK;

	public const int NJCPNKMECEF = 4;

	private static readonly MapField<uint, uint>.Codec KDIBBFKCCHH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> LAHNBOONPMH = new MapField<uint, uint>();

	public const int DKAMLGPCAON = 5;

	private bool DFOPBLMJJKN;

	public const int BPILHLNCMIF = 6;

	private uint PLNMGDOJHEG;

	public const int CINDGJALCGM = 7;

	private uint HIABLBEIJCJ;

	public const int BJEGLJHIOMN = 8;

	private bool HBDGFCMFLCF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MJLAHDIFEKC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EGMMPPMFOHG
	{
		get
		{
			return HCOJDKJBFPP;
		}
		set
		{
			HCOJDKJBFPP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CIBBNOEGKFJ
	{
		get
		{
			return IFPEMKOCIBB;
		}
		set
		{
			IFPEMKOCIBB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PPBPOPLFPAC
	{
		get
		{
			return JGLGLMIEOHK;
		}
		set
		{
			JGLGLMIEOHK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> OMIPGHEOPJI => LAHNBOONPMH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HGOLLIJAOMA
	{
		get
		{
			return DFOPBLMJJKN;
		}
		set
		{
			DFOPBLMJJKN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KKPKINCIAPI
	{
		get
		{
			return PLNMGDOJHEG;
		}
		set
		{
			PLNMGDOJHEG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CAKPFPAIJKE
	{
		get
		{
			return HIABLBEIJCJ;
		}
		set
		{
			HIABLBEIJCJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FGBJHHKGMPM
	{
		get
		{
			return HBDGFCMFLCF;
		}
		set
		{
			HBDGFCMFLCF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MJLAHDIFEKC(MJLAHDIFEKC FAGMGGJEEDO)
		: this()
	{
		HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
		IFPEMKOCIBB = FAGMGGJEEDO.IFPEMKOCIBB;
		JGLGLMIEOHK = FAGMGGJEEDO.JGLGLMIEOHK;
		LAHNBOONPMH = FAGMGGJEEDO.LAHNBOONPMH.Clone();
		DFOPBLMJJKN = FAGMGGJEEDO.DFOPBLMJJKN;
		PLNMGDOJHEG = FAGMGGJEEDO.PLNMGDOJHEG;
		HIABLBEIJCJ = FAGMGGJEEDO.HIABLBEIJCJ;
		HBDGFCMFLCF = FAGMGGJEEDO.HBDGFCMFLCF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (EGMMPPMFOHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
		}
		if (CIBBNOEGKFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CIBBNOEGKFJ);
		}
		if (PPBPOPLFPAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PPBPOPLFPAC);
		}
		LAHNBOONPMH.WriteTo(ref PIDKCNDGKEF, KDIBBFKCCHH);
		if (HGOLLIJAOMA)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(HGOLLIJAOMA);
		}
		if (KKPKINCIAPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KKPKINCIAPI);
		}
		if (CAKPFPAIJKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CAKPFPAIJKE);
		}
		if (FGBJHHKGMPM)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(FGBJHHKGMPM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MJLAHDIFEKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
		{
			return false;
		}
		if (CIBBNOEGKFJ != FAGMGGJEEDO.CIBBNOEGKFJ)
		{
			return false;
		}
		if (PPBPOPLFPAC != FAGMGGJEEDO.PPBPOPLFPAC)
		{
			return false;
		}
		if (!OMIPGHEOPJI.Equals(FAGMGGJEEDO.OMIPGHEOPJI))
		{
			return false;
		}
		if (HGOLLIJAOMA != FAGMGGJEEDO.HGOLLIJAOMA)
		{
			return false;
		}
		if (KKPKINCIAPI != FAGMGGJEEDO.KKPKINCIAPI)
		{
			return false;
		}
		if (CAKPFPAIJKE != FAGMGGJEEDO.CAKPFPAIJKE)
		{
			return false;
		}
		if (FGBJHHKGMPM != FAGMGGJEEDO.FGBJHHKGMPM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MJLAHDIFEKC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EGMMPPMFOHG != 0)
		{
			num ^= EGMMPPMFOHG.GetHashCode();
		}
		if (CIBBNOEGKFJ != 0)
		{
			num ^= CIBBNOEGKFJ.GetHashCode();
		}
		if (PPBPOPLFPAC != 0)
		{
			num ^= PPBPOPLFPAC.GetHashCode();
		}
		num ^= OMIPGHEOPJI.GetHashCode();
		if (HGOLLIJAOMA)
		{
			num ^= HGOLLIJAOMA.GetHashCode();
		}
		if (KKPKINCIAPI != 0)
		{
			num ^= KKPKINCIAPI.GetHashCode();
		}
		if (CAKPFPAIJKE != 0)
		{
			num ^= CAKPFPAIJKE.GetHashCode();
		}
		if (FGBJHHKGMPM)
		{
			num ^= FGBJHHKGMPM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MJLAHDIFEKC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MJLAHDIFEKC Clone()
	{
		return new MJLAHDIFEKC(this);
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
	public int CalculateSize()
	{
		int num = 0;
		if (EGMMPPMFOHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
		}
		if (CIBBNOEGKFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIBBNOEGKFJ);
		}
		if (PPBPOPLFPAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPBPOPLFPAC);
		}
		num += LAHNBOONPMH.CalculateSize(KDIBBFKCCHH);
		if (HGOLLIJAOMA)
		{
			num += 2;
		}
		if (KKPKINCIAPI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKPKINCIAPI);
		}
		if (CAKPFPAIJKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CAKPFPAIJKE);
		}
		if (FGBJHHKGMPM)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
				EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CIBBNOEGKFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PPBPOPLFPAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				LAHNBOONPMH.AddEntriesFrom(ref NJLELAOLJLP, KDIBBFKCCHH);
				break;
			case 40u:
				HGOLLIJAOMA = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				KKPKINCIAPI = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				CAKPFPAIJKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				FGBJHHKGMPM = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MJLAHDIFEKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
			{
				EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
			}
			if (FAGMGGJEEDO.CIBBNOEGKFJ != 0)
			{
				CIBBNOEGKFJ = FAGMGGJEEDO.CIBBNOEGKFJ;
			}
			if (FAGMGGJEEDO.PPBPOPLFPAC != 0)
			{
				PPBPOPLFPAC = FAGMGGJEEDO.PPBPOPLFPAC;
			}
			LAHNBOONPMH.Add(FAGMGGJEEDO.LAHNBOONPMH);
			if (FAGMGGJEEDO.HGOLLIJAOMA)
			{
				HGOLLIJAOMA = FAGMGGJEEDO.HGOLLIJAOMA;
			}
			if (FAGMGGJEEDO.KKPKINCIAPI != 0)
			{
				KKPKINCIAPI = FAGMGGJEEDO.KKPKINCIAPI;
			}
			if (FAGMGGJEEDO.CAKPFPAIJKE != 0)
			{
				CAKPFPAIJKE = FAGMGGJEEDO.CAKPFPAIJKE;
			}
			if (FAGMGGJEEDO.FGBJHHKGMPM)
			{
				FGBJHHKGMPM = FAGMGGJEEDO.FGBJHHKGMPM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
