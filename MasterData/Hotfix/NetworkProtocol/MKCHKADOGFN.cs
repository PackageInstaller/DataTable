using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MKCHKADOGFN : IMessage<MKCHKADOGFN>, IMessage, IEquatable<MKCHKADOGFN>, IDeepCloneable<MKCHKADOGFN>, IBufferMessage
{
	private static readonly MessageParser<MKCHKADOGFN> MMNJJHHIGGP = new MessageParser<MKCHKADOGFN>(() => new MKCHKADOGFN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OIOIAIJKDPD = 1;

	private ulong PBIAOLFIJOP;

	public const int PPPEKPHBDLP = 2;

	private BNDOBNBJFBP CIOPJLCOOAK;

	public const int LNIIJEKDCPC = 3;

	private int LAMJDMCLNGG;

	public const int FBFKJFEFFEM = 4;

	private static readonly FieldCodec<DLOFIDEBDKI> CBLONKBOOGN = FieldCodec.ForMessage(34u, DLOFIDEBDKI.IDHIIDONIOL);

	private readonly RepeatedField<DLOFIDEBDKI> PKFJNHBIKOI = new RepeatedField<DLOFIDEBDKI>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MKCHKADOGFN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCombatReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNDOBNBJFBP ONOLMKNAOJE
	{
		get
		{
			return CIOPJLCOOAK;
		}
		set
		{
			CIOPJLCOOAK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int EAEOCKOMKAO
	{
		get
		{
			return LAMJDMCLNGG;
		}
		set
		{
			LAMJDMCLNGG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DLOFIDEBDKI> LGFMDEONNHI => PKFJNHBIKOI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MKCHKADOGFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HFECNFHCGGM != 0L)
		{
			HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
		}
		if (FAGMGGJEEDO.CIOPJLCOOAK != null)
		{
			if (CIOPJLCOOAK == null)
			{
				ONOLMKNAOJE = new BNDOBNBJFBP();
			}
			ONOLMKNAOJE.MergeFrom(FAGMGGJEEDO.ONOLMKNAOJE);
		}
		if (FAGMGGJEEDO.EAEOCKOMKAO != 0)
		{
			EAEOCKOMKAO = FAGMGGJEEDO.EAEOCKOMKAO;
		}
		PKFJNHBIKOI.Add(FAGMGGJEEDO.PKFJNHBIKOI);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFECNFHCGGM != 0L)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (CIOPJLCOOAK != null)
		{
			num ^= ONOLMKNAOJE.GetHashCode();
		}
		if (EAEOCKOMKAO != 0)
		{
			num ^= EAEOCKOMKAO.GetHashCode();
		}
		num ^= PKFJNHBIKOI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public MKCHKADOGFN()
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
	public MKCHKADOGFN(MKCHKADOGFN FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		CIOPJLCOOAK = ((FAGMGGJEEDO.CIOPJLCOOAK != null) ? FAGMGGJEEDO.CIOPJLCOOAK.Clone() : null);
		LAMJDMCLNGG = FAGMGGJEEDO.LAMJDMCLNGG;
		PKFJNHBIKOI = FAGMGGJEEDO.PKFJNHBIKOI.Clone();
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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				if (CIOPJLCOOAK == null)
				{
					ONOLMKNAOJE = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(ONOLMKNAOJE);
				break;
			case 24u:
				EAEOCKOMKAO = NJLELAOLJLP.ReadInt32();
				break;
			case 34u:
				PKFJNHBIKOI.AddEntriesFrom(ref NJLELAOLJLP, CBLONKBOOGN);
				break;
			}
		}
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
		return Equals(FAGMGGJEEDO as MKCHKADOGFN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MKCHKADOGFN Clone()
	{
		return new MKCHKADOGFN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HFECNFHCGGM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(HFECNFHCGGM);
		}
		if (CIOPJLCOOAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ONOLMKNAOJE);
		}
		if (EAEOCKOMKAO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EAEOCKOMKAO);
		}
		num += PKFJNHBIKOI.CalculateSize(CBLONKBOOGN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MKCHKADOGFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (!object.Equals(ONOLMKNAOJE, FAGMGGJEEDO.ONOLMKNAOJE))
		{
			return false;
		}
		if (EAEOCKOMKAO != FAGMGGJEEDO.EAEOCKOMKAO)
		{
			return false;
		}
		if (!PKFJNHBIKOI.Equals(FAGMGGJEEDO.PKFJNHBIKOI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HFECNFHCGGM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(HFECNFHCGGM);
		}
		if (CIOPJLCOOAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ONOLMKNAOJE);
		}
		if (EAEOCKOMKAO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(EAEOCKOMKAO);
		}
		PKFJNHBIKOI.WriteTo(ref PIDKCNDGKEF, CBLONKBOOGN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
