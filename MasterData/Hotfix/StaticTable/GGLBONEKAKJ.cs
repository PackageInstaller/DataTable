using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GGLBONEKAKJ : FNJFJGIKAEC, IMessage<GGLBONEKAKJ>, IMessage, IEquatable<GGLBONEKAKJ>, IDeepCloneable<GGLBONEKAKJ>
{
	private static readonly MessageParser<GGLBONEKAKJ> MMNJJHHIGGP = new MessageParser<GGLBONEKAKJ>(() => new GGLBONEKAKJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int OKGCNINNEEJ = 3;

	private uint NJHOJEIAMIK;

	public const int BFHEHAPPFBD = 4;

	private static readonly FieldCodec<int> DIEJEANGBAJ = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> DEEJBJOOAKG = new RepeatedField<int>();

	public const int EAINFLLJFMH = 5;

	private static readonly FieldCodec<int> EKOLIKFLDGG = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> OGOBEFGCEPM = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<GGLBONEKAKJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AiChatPushGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OOEBNGNGKPG
	{
		get
		{
			return NJHOJEIAMIK;
		}
		set
		{
			NJHOJEIAMIK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CEGHEPNLEOH => DEEJBJOOAKG;

	[DebuggerNonUserCode]
	public RepeatedField<int> BFNFELOPBMG => OGOBEFGCEPM;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint PPCLGOHPPMH => OOEBNGNGKPG;

	public RepeatedField<int> ILGEAECIMHA => CEGHEPNLEOH;

	public RepeatedField<int> LFLJJJEEBKD => BFNFELOPBMG;

	[DebuggerNonUserCode]
	public GGLBONEKAKJ()
	{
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
		if (OOEBNGNGKPG != 0)
		{
			num ^= OOEBNGNGKPG.GetHashCode();
		}
		num ^= DEEJBJOOAKG.GetHashCode();
		return num ^ OGOBEFGCEPM.GetHashCode();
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
		if (OOEBNGNGKPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOEBNGNGKPG);
		}
		num += DEEJBJOOAKG.CalculateSize(DIEJEANGBAJ);
		return num + OGOBEFGCEPM.CalculateSize(EKOLIKFLDGG);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public GGLBONEKAKJ Clone()
	{
		return new GGLBONEKAKJ(this);
	}

	[DebuggerNonUserCode]
	public GGLBONEKAKJ(GGLBONEKAKJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		NJHOJEIAMIK = FAGMGGJEEDO.NJHOJEIAMIK;
		DEEJBJOOAKG = FAGMGGJEEDO.DEEJBJOOAKG.Clone();
		OGOBEFGCEPM = FAGMGGJEEDO.OGOBEFGCEPM.Clone();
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
		if (OOEBNGNGKPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OOEBNGNGKPG);
		}
		DEEJBJOOAKG.WriteTo(PIDKCNDGKEF, DIEJEANGBAJ);
		OGOBEFGCEPM.WriteTo(PIDKCNDGKEF, EKOLIKFLDGG);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGLBONEKAKJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(GGLBONEKAKJ FAGMGGJEEDO)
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
		if (OOEBNGNGKPG != FAGMGGJEEDO.OOEBNGNGKPG)
		{
			return false;
		}
		if (!DEEJBJOOAKG.Equals(FAGMGGJEEDO.DEEJBJOOAKG))
		{
			return false;
		}
		if (!OGOBEFGCEPM.Equals(FAGMGGJEEDO.OGOBEFGCEPM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				OOEBNGNGKPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				DEEJBJOOAKG.AddEntriesFrom(NJLELAOLJLP, DIEJEANGBAJ);
				break;
			case 40u:
			case 42u:
				OGOBEFGCEPM.AddEntriesFrom(NJLELAOLJLP, EKOLIKFLDGG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GGLBONEKAKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.OOEBNGNGKPG != 0)
			{
				OOEBNGNGKPG = FAGMGGJEEDO.OOEBNGNGKPG;
			}
			DEEJBJOOAKG.Add(FAGMGGJEEDO.DEEJBJOOAKG);
			OGOBEFGCEPM.Add(FAGMGGJEEDO.OGOBEFGCEPM);
		}
	}
}
