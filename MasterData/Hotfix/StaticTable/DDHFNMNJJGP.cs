using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DDHFNMNJJGP : FNJFJGIKAEC, IMessage<DDHFNMNJJGP>, IMessage, IEquatable<DDHFNMNJJGP>, IDeepCloneable<DDHFNMNJJGP>
{
	private static readonly MessageParser<DDHFNMNJJGP> MMNJJHHIGGP = new MessageParser<DDHFNMNJJGP>(() => new DDHFNMNJJGP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int KPKNHBOFNKJ = 3;

	private static readonly FieldCodec<string> MDGGMFNOPBC = FieldCodec.ForString(26u);

	private readonly RepeatedField<string> ICBMAKDANBF = new RepeatedField<string>();

	public const int LCPOGFJBFLO = 4;

	private static readonly FieldCodec<string> PLNOMBBFFME = FieldCodec.ForString(34u);

	private readonly RepeatedField<string> LFPKJMNHAHJ = new RepeatedField<string>();

	public const int DDDIBKOKHKK = 5;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int DCNILFMJKJN = 6;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int KDNDIOKOEIB = 7;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DDHFNMNJJGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageChallengeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<string> JJJJFNFNCAI => ICBMAKDANBF;

	[DebuggerNonUserCode]
	public RepeatedField<string> DEMAMHKHAHJ => LFPKJMNHAHJ;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<string> FJOHFBDLKDH => JJJJFNFNCAI;

	public RepeatedField<string> GFACFCJJBML => DEMAMHKHAHJ;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	[DebuggerNonUserCode]
	public DDHFNMNJJGP Clone()
	{
		return new DDHFNMNJJGP(this);
	}

	[DebuggerNonUserCode]
	public DDHFNMNJJGP(DDHFNMNJJGP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF.Clone();
		LFPKJMNHAHJ = FAGMGGJEEDO.LFPKJMNHAHJ.Clone();
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public DDHFNMNJJGP()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DDHFNMNJJGP FAGMGGJEEDO)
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
		ICBMAKDANBF.Add(FAGMGGJEEDO.ICBMAKDANBF);
		LFPKJMNHAHJ.Add(FAGMGGJEEDO.LFPKJMNHAHJ);
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.LBMHDAOMMEB != null)
		{
			if (LBMHDAOMMEB == null)
			{
				LBMHDAOMMEB = new JPKBLHJDOAI();
			}
			CBKAMNBKFLA.MergeFrom(FAGMGGJEEDO.CBKAMNBKFLA);
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
	}

	[DebuggerNonUserCode]
	public bool Equals(DDHFNMNJJGP FAGMGGJEEDO)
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
		if (!ICBMAKDANBF.Equals(FAGMGGJEEDO.ICBMAKDANBF))
		{
			return false;
		}
		if (!LFPKJMNHAHJ.Equals(FAGMGGJEEDO.LFPKJMNHAHJ))
		{
			return false;
		}
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (!object.Equals(CBKAMNBKFLA, FAGMGGJEEDO.CBKAMNBKFLA))
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		return true;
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
		ICBMAKDANBF.WriteTo(PIDKCNDGKEF, MDGGMFNOPBC);
		LFPKJMNHAHJ.WriteTo(PIDKCNDGKEF, PLNOMBBFFME);
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (LBMHDAOMMEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(CBKAMNBKFLA);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
	}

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
		num += ICBMAKDANBF.CalculateSize(MDGGMFNOPBC);
		num += LFPKJMNHAHJ.CalculateSize(PLNOMBBFFME);
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (LBMHDAOMMEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBKAMNBKFLA);
		}
		return num + CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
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
		num ^= ICBMAKDANBF.GetHashCode();
		num ^= LFPKJMNHAHJ.GetHashCode();
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (LBMHDAOMMEB != null)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		return num ^ NLDIEBOKMDP.GetHashCode();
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
			case 26u:
				ICBMAKDANBF.AddEntriesFrom(NJLELAOLJLP, MDGGMFNOPBC);
				break;
			case 34u:
				LFPKJMNHAHJ.AddEntriesFrom(NJLELAOLJLP, PLNOMBBFFME);
				break;
			case 42u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 50u:
				if (LBMHDAOMMEB == null)
				{
					LBMHDAOMMEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBMHDAOMMEB);
				break;
			case 58u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDHFNMNJJGP);
	}
}
