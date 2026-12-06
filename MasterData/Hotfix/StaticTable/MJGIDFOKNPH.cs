using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MJGIDFOKNPH : IMessage<MJGIDFOKNPH>, IMessage, IEquatable<MJGIDFOKNPH>, IDeepCloneable<MJGIDFOKNPH>
{
	private static readonly MessageParser<MJGIDFOKNPH> MMNJJHHIGGP = new MessageParser<MJGIDFOKNPH>(() => new MJGIDFOKNPH());

	public const int FBMELGGHDHA = 1;

	private int FLFOEKPLICD;

	public const int MCAHFDMEFOD = 2;

	private static readonly FieldCodec<string> GDMKKMBNANF = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> OKGDBAABFGN = new RepeatedField<string>();

	public const int NBPLAKBMFFE = 3;

	private static readonly FieldCodec<int> LNJJDINDMOA = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> KDPGAODFCNH = new RepeatedField<int>();

	public const int PNEDMGPMIGO = 4;

	private static readonly FieldCodec<int> NMHJNLHAOGO = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> BDCEDMMMJGF = new RepeatedField<int>();

	public const int OEIEAAFOHOA = 5;

	private static readonly FieldCodec<int> OPJODJOJMKG = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> FOPBMPPOKEI = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<MJGIDFOKNPH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EffectReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int PLOJGEPEHHL
	{
		get
		{
			return FLFOEKPLICD;
		}
		set
		{
			FLFOEKPLICD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> OKCKFIKGGLN => OKGDBAABFGN;

	[DebuggerNonUserCode]
	public RepeatedField<int> EEJDOMEICDN => KDPGAODFCNH;

	[DebuggerNonUserCode]
	public RepeatedField<int> GMLEIJNCMHN => BDCEDMMMJGF;

	[DebuggerNonUserCode]
	public RepeatedField<int> NHIEFAHCLJH => FOPBMPPOKEI;

	[DebuggerNonUserCode]
	public MJGIDFOKNPH()
	{
	}

	[DebuggerNonUserCode]
	public MJGIDFOKNPH(MJGIDFOKNPH FAGMGGJEEDO)
		: this()
	{
		FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
		OKGDBAABFGN = FAGMGGJEEDO.OKGDBAABFGN.Clone();
		KDPGAODFCNH = FAGMGGJEEDO.KDPGAODFCNH.Clone();
		BDCEDMMMJGF = FAGMGGJEEDO.BDCEDMMMJGF.Clone();
		FOPBMPPOKEI = FAGMGGJEEDO.FOPBMPPOKEI.Clone();
	}

	[DebuggerNonUserCode]
	public MJGIDFOKNPH Clone()
	{
		return new MJGIDFOKNPH(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MJGIDFOKNPH);
	}

	[DebuggerNonUserCode]
	public bool Equals(MJGIDFOKNPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
		{
			return false;
		}
		if (!OKGDBAABFGN.Equals(FAGMGGJEEDO.OKGDBAABFGN))
		{
			return false;
		}
		if (!KDPGAODFCNH.Equals(FAGMGGJEEDO.KDPGAODFCNH))
		{
			return false;
		}
		if (!BDCEDMMMJGF.Equals(FAGMGGJEEDO.BDCEDMMMJGF))
		{
			return false;
		}
		if (!FOPBMPPOKEI.Equals(FAGMGGJEEDO.FOPBMPPOKEI))
		{
			return false;
		}
		return true;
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
				PLOJGEPEHHL = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				OKGDBAABFGN.AddEntriesFrom(NJLELAOLJLP, GDMKKMBNANF);
				break;
			case 24u:
			case 26u:
				KDPGAODFCNH.AddEntriesFrom(NJLELAOLJLP, LNJJDINDMOA);
				break;
			case 32u:
			case 34u:
				BDCEDMMMJGF.AddEntriesFrom(NJLELAOLJLP, NMHJNLHAOGO);
				break;
			case 40u:
			case 42u:
				FOPBMPPOKEI.AddEntriesFrom(NJLELAOLJLP, OPJODJOJMKG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PLOJGEPEHHL != 0)
		{
			num ^= PLOJGEPEHHL.GetHashCode();
		}
		num ^= OKGDBAABFGN.GetHashCode();
		num ^= KDPGAODFCNH.GetHashCode();
		num ^= BDCEDMMMJGF.GetHashCode();
		return num ^ FOPBMPPOKEI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PLOJGEPEHHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(PLOJGEPEHHL);
		}
		OKGDBAABFGN.WriteTo(PIDKCNDGKEF, GDMKKMBNANF);
		KDPGAODFCNH.WriteTo(PIDKCNDGKEF, LNJJDINDMOA);
		BDCEDMMMJGF.WriteTo(PIDKCNDGKEF, NMHJNLHAOGO);
		FOPBMPPOKEI.WriteTo(PIDKCNDGKEF, OPJODJOJMKG);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MJGIDFOKNPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
			{
				PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
			}
			OKGDBAABFGN.Add(FAGMGGJEEDO.OKGDBAABFGN);
			KDPGAODFCNH.Add(FAGMGGJEEDO.KDPGAODFCNH);
			BDCEDMMMJGF.Add(FAGMGGJEEDO.BDCEDMMMJGF);
			FOPBMPPOKEI.Add(FAGMGGJEEDO.FOPBMPPOKEI);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PLOJGEPEHHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PLOJGEPEHHL);
		}
		num += OKGDBAABFGN.CalculateSize(GDMKKMBNANF);
		num += KDPGAODFCNH.CalculateSize(LNJJDINDMOA);
		num += BDCEDMMMJGF.CalculateSize(NMHJNLHAOGO);
		return num + FOPBMPPOKEI.CalculateSize(OPJODJOJMKG);
	}
}
