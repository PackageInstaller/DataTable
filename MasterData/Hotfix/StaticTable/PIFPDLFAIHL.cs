using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PIFPDLFAIHL : FNJFJGIKAEC, IMessage<PIFPDLFAIHL>, IMessage, IEquatable<PIFPDLFAIHL>, IDeepCloneable<PIFPDLFAIHL>
{
	private static readonly MessageParser<PIFPDLFAIHL> MMNJJHHIGGP = new MessageParser<PIFPDLFAIHL>(() => new PIFPDLFAIHL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int DOGCGOEHEJP = 3;

	private uint AMHGHDNFHPJ;

	public const int CPMDCCDGEOE = 4;

	private static readonly FieldCodec<uint> GCDKDPPICFI = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> GMFDFEDADGB = new RepeatedField<uint>();

	public const int LOANFIFKPLG = 5;

	private static readonly MapField<int, int>.Codec KJGIBOHPMDM = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 42u);

	private readonly MapField<int, int> PCEFBFAJEKP = new MapField<int, int>();

	public const int GBCCFHCGAHM = 6;

	private BNCGODHBJKK APDBHPJMKLA;

	[DebuggerNonUserCode]
	public static MessageParser<PIFPDLFAIHL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEquipAttachmentReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NCOHJEOJKMJ
	{
		get
		{
			return AMHGHDNFHPJ;
		}
		set
		{
			AMHGHDNFHPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JECGNLBOHDK => GMFDFEDADGB;

	[DebuggerNonUserCode]
	public MapField<int, int> NAJLNENMCAA => PCEFBFAJEKP;

	[DebuggerNonUserCode]
	public BNCGODHBJKK OAPNGCJLFBJ
	{
		get
		{
			return APDBHPJMKLA;
		}
		set
		{
			APDBHPJMKLA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint FMJHIGHOPMK => NCOHJEOJKMJ;

	public RepeatedField<uint> GGPDMOCONEJ => JECGNLBOHDK;

	public MapField<int, int> FIOLKIMJMCH => NAJLNENMCAA;

	public BNCGODHBJKK AEAIPJMGEFN => OAPNGCJLFBJ;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (NCOHJEOJKMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCOHJEOJKMJ);
		}
		num += GMFDFEDADGB.CalculateSize(GCDKDPPICFI);
		num += PCEFBFAJEKP.CalculateSize(KJGIBOHPMDM);
		if (APDBHPJMKLA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OAPNGCJLFBJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(PIFPDLFAIHL FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (NCOHJEOJKMJ != FAGMGGJEEDO.NCOHJEOJKMJ)
		{
			return false;
		}
		if (!GMFDFEDADGB.Equals(FAGMGGJEEDO.GMFDFEDADGB))
		{
			return false;
		}
		if (!NAJLNENMCAA.Equals(FAGMGGJEEDO.NAJLNENMCAA))
		{
			return false;
		}
		if (!object.Equals(OAPNGCJLFBJ, FAGMGGJEEDO.OAPNGCJLFBJ))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PIFPDLFAIHL);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (NCOHJEOJKMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NCOHJEOJKMJ);
		}
		GMFDFEDADGB.WriteTo(PIDKCNDGKEF, GCDKDPPICFI);
		PCEFBFAJEKP.WriteTo(PIDKCNDGKEF, KJGIBOHPMDM);
		if (APDBHPJMKLA != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(OAPNGCJLFBJ);
		}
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NCOHJEOJKMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				GMFDFEDADGB.AddEntriesFrom(NJLELAOLJLP, GCDKDPPICFI);
				break;
			case 42u:
				PCEFBFAJEKP.AddEntriesFrom(NJLELAOLJLP, KJGIBOHPMDM);
				break;
			case 50u:
				if (APDBHPJMKLA == null)
				{
					APDBHPJMKLA = new BNCGODHBJKK();
				}
				NJLELAOLJLP.ReadMessage(APDBHPJMKLA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (NCOHJEOJKMJ != 0)
		{
			num ^= NCOHJEOJKMJ.GetHashCode();
		}
		num ^= GMFDFEDADGB.GetHashCode();
		num ^= NAJLNENMCAA.GetHashCode();
		if (APDBHPJMKLA != null)
		{
			num ^= OAPNGCJLFBJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PIFPDLFAIHL Clone()
	{
		return new PIFPDLFAIHL(this);
	}

	[DebuggerNonUserCode]
	public PIFPDLFAIHL()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PIFPDLFAIHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.NCOHJEOJKMJ != 0)
		{
			NCOHJEOJKMJ = FAGMGGJEEDO.NCOHJEOJKMJ;
		}
		GMFDFEDADGB.Add(FAGMGGJEEDO.GMFDFEDADGB);
		PCEFBFAJEKP.Add(FAGMGGJEEDO.PCEFBFAJEKP);
		if (FAGMGGJEEDO.APDBHPJMKLA != null)
		{
			if (APDBHPJMKLA == null)
			{
				APDBHPJMKLA = new BNCGODHBJKK();
			}
			OAPNGCJLFBJ.MergeFrom(FAGMGGJEEDO.OAPNGCJLFBJ);
		}
	}

	[DebuggerNonUserCode]
	public PIFPDLFAIHL(PIFPDLFAIHL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		AMHGHDNFHPJ = FAGMGGJEEDO.AMHGHDNFHPJ;
		GMFDFEDADGB = FAGMGGJEEDO.GMFDFEDADGB.Clone();
		PCEFBFAJEKP = FAGMGGJEEDO.PCEFBFAJEKP.Clone();
		OAPNGCJLFBJ = ((FAGMGGJEEDO.APDBHPJMKLA != null) ? FAGMGGJEEDO.OAPNGCJLFBJ.Clone() : null);
	}
}
