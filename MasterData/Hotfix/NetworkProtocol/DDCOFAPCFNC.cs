using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DDCOFAPCFNC : IMessage<DDCOFAPCFNC>, IMessage, IEquatable<DDCOFAPCFNC>, IDeepCloneable<DDCOFAPCFNC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DDCOFAPCFNC> MMNJJHHIGGP = new MessageParser<DDCOFAPCFNC>(() => new DDCOFAPCFNC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int KCHOHIOIEMK = 3;

	private uint JNGMPMPOBIA;

	public const int KIJDKOPBDAI = 4;

	private bool DDLGPKAGHDL;

	public const int NKFAFMFLEEP = 5;

	private static readonly MapField<uint, uint>.Codec EGPLJCGILJC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> CKABFGPNHFF = new MapField<uint, uint>();

	public const int HGFJKGALHEN = 6;

	private static readonly FieldCodec<LHLOIAGEOLL.PIENEKOAFEK.DKFHMMAGIKM> DGDGHMPIHJC = FieldCodec.ForMessage(50u, LHLOIAGEOLL.PIENEKOAFEK.DKFHMMAGIKM.IDHIIDONIOL);

	private readonly RepeatedField<LHLOIAGEOLL.PIENEKOAFEK.DKFHMMAGIKM> PNIEGDFLHHF = new RepeatedField<LHLOIAGEOLL.PIENEKOAFEK.DKFHMMAGIKM>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DDCOFAPCFNC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(139);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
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
	public uint CPNDFIDKOMJ
	{
		get
		{
			return JNGMPMPOBIA;
		}
		set
		{
			JNGMPMPOBIA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool AEGLHKANJBO
	{
		get
		{
			return DDLGPKAGHDL;
		}
		set
		{
			DDLGPKAGHDL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> OLGAJHEJIHC => CKABFGPNHFF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LHLOIAGEOLL.PIENEKOAFEK.DKFHMMAGIKM> GKCKMEJAGEH => PNIEGDFLHHF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DDCOFAPCFNC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (CPNDFIDKOMJ != FAGMGGJEEDO.CPNDFIDKOMJ)
		{
			return false;
		}
		if (AEGLHKANJBO != FAGMGGJEEDO.AEGLHKANJBO)
		{
			return false;
		}
		if (!OLGAJHEJIHC.Equals(FAGMGGJEEDO.OLGAJHEJIHC))
		{
			return false;
		}
		if (!PNIEGDFLHHF.Equals(FAGMGGJEEDO.PNIEGDFLHHF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DDCOFAPCFNC(DDCOFAPCFNC FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		JNGMPMPOBIA = FAGMGGJEEDO.JNGMPMPOBIA;
		DDLGPKAGHDL = FAGMGGJEEDO.DDLGPKAGHDL;
		CKABFGPNHFF = FAGMGGJEEDO.CKABFGPNHFF.Clone();
		PNIEGDFLHHF = FAGMGGJEEDO.PNIEGDFLHHF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CPNDFIDKOMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AEGLHKANJBO = NJLELAOLJLP.ReadBool();
				break;
			case 42u:
				CKABFGPNHFF.AddEntriesFrom(ref NJLELAOLJLP, EGPLJCGILJC);
				break;
			case 50u:
				PNIEGDFLHHF.AddEntriesFrom(ref NJLELAOLJLP, DGDGHMPIHJC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DDCOFAPCFNC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DDCOFAPCFNC Clone()
	{
		return new DDCOFAPCFNC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDCOFAPCFNC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DDCOFAPCFNC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.CPNDFIDKOMJ != 0)
			{
				CPNDFIDKOMJ = FAGMGGJEEDO.CPNDFIDKOMJ;
			}
			if (FAGMGGJEEDO.AEGLHKANJBO)
			{
				AEGLHKANJBO = FAGMGGJEEDO.AEGLHKANJBO;
			}
			CKABFGPNHFF.Add(FAGMGGJEEDO.CKABFGPNHFF);
			PNIEGDFLHHF.Add(FAGMGGJEEDO.PNIEGDFLHHF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (CPNDFIDKOMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPNDFIDKOMJ);
		}
		if (AEGLHKANJBO)
		{
			num += 2;
		}
		num += CKABFGPNHFF.CalculateSize(EGPLJCGILJC);
		num += PNIEGDFLHHF.CalculateSize(DGDGHMPIHJC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (CPNDFIDKOMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CPNDFIDKOMJ);
		}
		if (AEGLHKANJBO)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(AEGLHKANJBO);
		}
		CKABFGPNHFF.WriteTo(ref PIDKCNDGKEF, EGPLJCGILJC);
		PNIEGDFLHHF.WriteTo(ref PIDKCNDGKEF, DGDGHMPIHJC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29222u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (CPNDFIDKOMJ != 0)
		{
			num ^= CPNDFIDKOMJ.GetHashCode();
		}
		if (AEGLHKANJBO)
		{
			num ^= AEGLHKANJBO.GetHashCode();
		}
		num ^= OLGAJHEJIHC.GetHashCode();
		num ^= PNIEGDFLHHF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
