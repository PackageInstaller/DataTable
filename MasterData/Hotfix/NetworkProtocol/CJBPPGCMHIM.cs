using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CJBPPGCMHIM : IMessage<CJBPPGCMHIM>, IMessage, IEquatable<CJBPPGCMHIM>, IDeepCloneable<CJBPPGCMHIM>, IBufferMessage
{
	private static readonly MessageParser<CJBPPGCMHIM> MMNJJHHIGGP = new MessageParser<CJBPPGCMHIM>(() => new CJBPPGCMHIM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KNPLGCJIAMO = 1;

	private ulong FNBDIEJNGMI;

	public const int AHDANHEDOIG = 2;

	private uint ACHIJLKOEGO;

	public const int LKMFBFFEDAK = 3;

	private uint JIBLHLBHOCC;

	public const int JGGGFLKIDGM = 4;

	private ulong PFILIFOKECD;

	public const int KEOIKNKOFNC = 5;

	private ulong FNPMLEMHJGL;

	public const int DGMBDEIODPA = 6;

	private string LPEPPDACHEG = "";

	public const int DHMBJJFLOEO = 8;

	private static readonly FieldCodec<string> MHFJJIANAEJ = FieldCodec.ForString(66u);

	private readonly RepeatedField<string> PEENMLBCEGL = new RepeatedField<string>();

	public const int IMGJODJIBOE = 9;

	private static readonly FieldCodec<BCLKAAGONMB> PLLDMHLEHHH = FieldCodec.ForMessage(74u, BCLKAAGONMB.IDHIIDONIOL);

	private readonly RepeatedField<BCLKAAGONMB> FBHALNICOCB = new RepeatedField<BCLKAAGONMB>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CJBPPGCMHIM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RoomReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OFDHGCNOHGB
	{
		get
		{
			return ACHIJLKOEGO;
		}
		set
		{
			ACHIJLKOEGO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong GMGEDDECHJL
	{
		get
		{
			return PFILIFOKECD;
		}
		set
		{
			PFILIFOKECD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong IEPCHPLIGJL
	{
		get
		{
			return FNPMLEMHJGL;
		}
		set
		{
			FNPMLEMHJGL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string HLCPBILDFOG
	{
		get
		{
			return LPEPPDACHEG;
		}
		set
		{
			LPEPPDACHEG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<string> OHHIHJIGADE => PEENMLBCEGL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BCLKAAGONMB> DBCOMAOLBOO => FBHALNICOCB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CJBPPGCMHIM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CJBPPGCMHIM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CJBPPGCMHIM(CJBPPGCMHIM FAGMGGJEEDO)
		: this()
	{
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		ACHIJLKOEGO = FAGMGGJEEDO.ACHIJLKOEGO;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		PFILIFOKECD = FAGMGGJEEDO.PFILIFOKECD;
		FNPMLEMHJGL = FAGMGGJEEDO.FNPMLEMHJGL;
		LPEPPDACHEG = FAGMGGJEEDO.LPEPPDACHEG;
		PEENMLBCEGL = FAGMGGJEEDO.PEENMLBCEGL.Clone();
		FBHALNICOCB = FAGMGGJEEDO.FBHALNICOCB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CJBPPGCMHIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.OFDHGCNOHGB != 0)
			{
				OFDHGCNOHGB = FAGMGGJEEDO.OFDHGCNOHGB;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.GMGEDDECHJL != 0L)
			{
				GMGEDDECHJL = FAGMGGJEEDO.GMGEDDECHJL;
			}
			if (FAGMGGJEEDO.IEPCHPLIGJL != 0L)
			{
				IEPCHPLIGJL = FAGMGGJEEDO.IEPCHPLIGJL;
			}
			if (FAGMGGJEEDO.HLCPBILDFOG.Length != 0)
			{
				HLCPBILDFOG = FAGMGGJEEDO.HLCPBILDFOG;
			}
			PEENMLBCEGL.Add(FAGMGGJEEDO.PEENMLBCEGL);
			FBHALNICOCB.Add(FAGMGGJEEDO.FBHALNICOCB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(IDCDOBMGOKG);
		}
		if (OFDHGCNOHGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OFDHGCNOHGB);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (GMGEDDECHJL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(GMGEDDECHJL);
		}
		if (IEPCHPLIGJL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt64(IEPCHPLIGJL);
		}
		if (HLCPBILDFOG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(HLCPBILDFOG);
		}
		PEENMLBCEGL.WriteTo(ref PIDKCNDGKEF, MHFJJIANAEJ);
		FBHALNICOCB.WriteTo(ref PIDKCNDGKEF, PLLDMHLEHHH);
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
		if (IDCDOBMGOKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IDCDOBMGOKG);
		}
		if (OFDHGCNOHGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OFDHGCNOHGB);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (GMGEDDECHJL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GMGEDDECHJL);
		}
		if (IEPCHPLIGJL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IEPCHPLIGJL);
		}
		if (HLCPBILDFOG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HLCPBILDFOG);
		}
		num += PEENMLBCEGL.CalculateSize(MHFJJIANAEJ);
		num += FBHALNICOCB.CalculateSize(PLLDMHLEHHH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CJBPPGCMHIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (OFDHGCNOHGB != FAGMGGJEEDO.OFDHGCNOHGB)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (GMGEDDECHJL != FAGMGGJEEDO.GMGEDDECHJL)
		{
			return false;
		}
		if (IEPCHPLIGJL != FAGMGGJEEDO.IEPCHPLIGJL)
		{
			return false;
		}
		if (HLCPBILDFOG != FAGMGGJEEDO.HLCPBILDFOG)
		{
			return false;
		}
		if (!PEENMLBCEGL.Equals(FAGMGGJEEDO.PEENMLBCEGL))
		{
			return false;
		}
		if (!FBHALNICOCB.Equals(FAGMGGJEEDO.FBHALNICOCB))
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
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (OFDHGCNOHGB != 0)
		{
			num ^= OFDHGCNOHGB.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (GMGEDDECHJL != 0L)
		{
			num ^= GMGEDDECHJL.GetHashCode();
		}
		if (IEPCHPLIGJL != 0L)
		{
			num ^= IEPCHPLIGJL.GetHashCode();
		}
		if (HLCPBILDFOG.Length != 0)
		{
			num ^= HLCPBILDFOG.GetHashCode();
		}
		num ^= PEENMLBCEGL.GetHashCode();
		num ^= FBHALNICOCB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CJBPPGCMHIM Clone()
	{
		return new CJBPPGCMHIM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				OFDHGCNOHGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GMGEDDECHJL = NJLELAOLJLP.ReadUInt64();
				break;
			case 40u:
				IEPCHPLIGJL = NJLELAOLJLP.ReadUInt64();
				break;
			case 50u:
				HLCPBILDFOG = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				PEENMLBCEGL.AddEntriesFrom(ref NJLELAOLJLP, MHFJJIANAEJ);
				break;
			case 74u:
				FBHALNICOCB.AddEntriesFrom(ref NJLELAOLJLP, PLLDMHLEHHH);
				break;
			}
		}
	}
}
