using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EANDHFGGIIC : IMessage<EANDHFGGIIC>, IMessage, IEquatable<EANDHFGGIIC>, IDeepCloneable<EANDHFGGIIC>, IBufferMessage
{
	private static readonly MessageParser<EANDHFGGIIC> MMNJJHHIGGP = new MessageParser<EANDHFGGIIC>(() => new EANDHFGGIIC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FIDMBNOIMHC = 1;

	private long IINDFOOCILK;

	public const int OHDLDDKACKN = 2;

	private KPENIFIEPCP OHEKKFEFIIN;

	public const int JOGMAEHJEGE = 3;

	private static readonly FieldCodec<GCENHIFKCIF> BCCCIJFPODM = FieldCodec.ForMessage(26u, GCENHIFKCIF.IDHIIDONIOL);

	private readonly RepeatedField<GCENHIFKCIF> FMKGOLCJMLO = new RepeatedField<GCENHIFKCIF>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EANDHFGGIIC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(42);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LMFLKLGDPKG
	{
		get
		{
			return IINDFOOCILK;
		}
		set
		{
			IINDFOOCILK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KPENIFIEPCP KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GCENHIFKCIF> DGHIFOILNPO => FMKGOLCJMLO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EANDHFGGIIC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LMFLKLGDPKG != 0L)
		{
			LMFLKLGDPKG = FAGMGGJEEDO.LMFLKLGDPKG;
		}
		if (FAGMGGJEEDO.OHEKKFEFIIN != null)
		{
			if (OHEKKFEFIIN == null)
			{
				KMJFHKHIHJC = new KPENIFIEPCP();
			}
			KMJFHKHIHJC.MergeFrom(FAGMGGJEEDO.KMJFHKHIHJC);
		}
		FMKGOLCJMLO.Add(FAGMGGJEEDO.FMKGOLCJMLO);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EANDHFGGIIC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				LMFLKLGDPKG = NJLELAOLJLP.ReadInt64();
				break;
			case 18u:
				if (OHEKKFEFIIN == null)
				{
					KMJFHKHIHJC = new KPENIFIEPCP();
				}
				NJLELAOLJLP.ReadMessage(KMJFHKHIHJC);
				break;
			case 26u:
				FMKGOLCJMLO.AddEntriesFrom(ref NJLELAOLJLP, BCCCIJFPODM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EANDHFGGIIC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMFLKLGDPKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(LMFLKLGDPKG);
		}
		if (OHEKKFEFIIN != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(KMJFHKHIHJC);
		}
		FMKGOLCJMLO.WriteTo(ref PIDKCNDGKEF, BCCCIJFPODM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EANDHFGGIIC(EANDHFGGIIC FAGMGGJEEDO)
		: this()
	{
		IINDFOOCILK = FAGMGGJEEDO.IINDFOOCILK;
		OHEKKFEFIIN = ((FAGMGGJEEDO.OHEKKFEFIIN != null) ? FAGMGGJEEDO.OHEKKFEFIIN.Clone() : null);
		FMKGOLCJMLO = FAGMGGJEEDO.FMKGOLCJMLO.Clone();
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
	public override int GetHashCode()
	{
		int num = 1;
		if (LMFLKLGDPKG != 0L)
		{
			num ^= LMFLKLGDPKG.GetHashCode();
		}
		if (OHEKKFEFIIN != null)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		num ^= FMKGOLCJMLO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EANDHFGGIIC Clone()
	{
		return new EANDHFGGIIC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LMFLKLGDPKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LMFLKLGDPKG);
		}
		if (OHEKKFEFIIN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KMJFHKHIHJC);
		}
		num += FMKGOLCJMLO.CalculateSize(BCCCIJFPODM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EANDHFGGIIC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMFLKLGDPKG != FAGMGGJEEDO.LMFLKLGDPKG)
		{
			return false;
		}
		if (!object.Equals(KMJFHKHIHJC, FAGMGGJEEDO.KMJFHKHIHJC))
		{
			return false;
		}
		if (!FMKGOLCJMLO.Equals(FAGMGGJEEDO.FMKGOLCJMLO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
