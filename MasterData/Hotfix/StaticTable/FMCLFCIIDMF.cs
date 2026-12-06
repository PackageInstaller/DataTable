using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FMCLFCIIDMF : FNJFJGIKAEC, IMessage<FMCLFCIIDMF>, IMessage, IEquatable<FMCLFCIIDMF>, IDeepCloneable<FMCLFCIIDMF>
{
	private static readonly MessageParser<FMCLFCIIDMF> MMNJJHHIGGP = new MessageParser<FMCLFCIIDMF>(() => new FMCLFCIIDMF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BJFCOHODOKL = 2;

	private uint HKKBNFFAOLK;

	public const int NKJEIJBACAE = 3;

	private JPKBLHJDOAI HAIEMELNNIL;

	public const int KLOBFGNJJIO = 4;

	private static readonly MapField<uint, uint>.Codec JGNDGGDPCOB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> PHBKMAHPADM = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FMCLFCIIDMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPlantGunAvgReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PFGHFLAOLOB
	{
		get
		{
			return HKKBNFFAOLK;
		}
		set
		{
			HKKBNFFAOLK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JCDKJBGJIEE
	{
		get
		{
			return HAIEMELNNIL;
		}
		set
		{
			HAIEMELNNIL = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> LAMAFAJGLMC => PHBKMAHPADM;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OBBENMOKKDI => PFGHFLAOLOB;

	public JPKBLHJDOAI MNPAKNCAOCJ => JCDKJBGJIEE;

	public MapField<uint, uint> FDAEGMHEKFB => LAMAFAJGLMC;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FMCLFCIIDMF(FMCLFCIIDMF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HKKBNFFAOLK = FAGMGGJEEDO.HKKBNFFAOLK;
		JCDKJBGJIEE = ((FAGMGGJEEDO.HAIEMELNNIL != null) ? FAGMGGJEEDO.JCDKJBGJIEE.Clone() : null);
		PHBKMAHPADM = FAGMGGJEEDO.PHBKMAHPADM.Clone();
	}

	[DebuggerNonUserCode]
	public FMCLFCIIDMF()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FMCLFCIIDMF FAGMGGJEEDO)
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
		if (PFGHFLAOLOB != FAGMGGJEEDO.PFGHFLAOLOB)
		{
			return false;
		}
		if (!object.Equals(JCDKJBGJIEE, FAGMGGJEEDO.JCDKJBGJIEE))
		{
			return false;
		}
		if (!LAMAFAJGLMC.Equals(FAGMGGJEEDO.LAMAFAJGLMC))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FMCLFCIIDMF Clone()
	{
		return new FMCLFCIIDMF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FMCLFCIIDMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.PFGHFLAOLOB != 0)
		{
			PFGHFLAOLOB = FAGMGGJEEDO.PFGHFLAOLOB;
		}
		if (FAGMGGJEEDO.HAIEMELNNIL != null)
		{
			if (HAIEMELNNIL == null)
			{
				HAIEMELNNIL = new JPKBLHJDOAI();
			}
			JCDKJBGJIEE.MergeFrom(FAGMGGJEEDO.JCDKJBGJIEE);
		}
		PHBKMAHPADM.Add(FAGMGGJEEDO.PHBKMAHPADM);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FMCLFCIIDMF);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PFGHFLAOLOB != 0)
		{
			num ^= PFGHFLAOLOB.GetHashCode();
		}
		if (HAIEMELNNIL != null)
		{
			num ^= JCDKJBGJIEE.GetHashCode();
		}
		return num ^ LAMAFAJGLMC.GetHashCode();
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
				PFGHFLAOLOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (HAIEMELNNIL == null)
				{
					HAIEMELNNIL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HAIEMELNNIL);
				break;
			case 34u:
				PHBKMAHPADM.AddEntriesFrom(NJLELAOLJLP, JGNDGGDPCOB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PFGHFLAOLOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFGHFLAOLOB);
		}
		if (HAIEMELNNIL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JCDKJBGJIEE);
		}
		return num + PHBKMAHPADM.CalculateSize(JGNDGGDPCOB);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PFGHFLAOLOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PFGHFLAOLOB);
		}
		if (HAIEMELNNIL != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(JCDKJBGJIEE);
		}
		PHBKMAHPADM.WriteTo(PIDKCNDGKEF, JGNDGGDPCOB);
	}
}
