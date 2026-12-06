using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HDCKIEBNKKB : FNJFJGIKAEC, IMessage<HDCKIEBNKKB>, IMessage, IEquatable<HDCKIEBNKKB>, IDeepCloneable<HDCKIEBNKKB>
{
	private static readonly MessageParser<HDCKIEBNKKB> MMNJJHHIGGP = new MessageParser<HDCKIEBNKKB>(() => new HDCKIEBNKKB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AKIKOIJLKDM = 2;

	private uint HKPNHKPDALJ;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int GBICMMOKGKL = 4;

	private static readonly MapField<string, string>.Codec IEJNNPHGJOE = new MapField<string, string>.Codec(FieldCodec.ForString(10u), FieldCodec.ForString(18u), 34u);

	private readonly MapField<string, string> NOIKBMKNGPH = new MapField<string, string>();

	public const int PCOHKLDAGIG = 5;

	private uint MNJKIFFDCGF;

	[DebuggerNonUserCode]
	public static MessageParser<HDCKIEBNKKB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityPlatformConditionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MAGGIFBPLNC
	{
		get
		{
			return HKPNHKPDALJ;
		}
		set
		{
			HKPNHKPDALJ = value;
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
	public MapField<string, string> NEMCFNGIKKB => NOIKBMKNGPH;

	[DebuggerNonUserCode]
	public uint IAFJDOGNNLM
	{
		get
		{
			return MNJKIFFDCGF;
		}
		set
		{
			MNJKIFFDCGF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LPMIOKGKPDM => MAGGIFBPLNC;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public MapField<string, string> KADMGCKFHND => NEMCFNGIKKB;

	public uint CIKJEHLNBCI => IAFJDOGNNLM;

	[DebuggerNonUserCode]
	public HDCKIEBNKKB(HDCKIEBNKKB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HKPNHKPDALJ = FAGMGGJEEDO.HKPNHKPDALJ;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		NOIKBMKNGPH = FAGMGGJEEDO.NOIKBMKNGPH.Clone();
		MNJKIFFDCGF = FAGMGGJEEDO.MNJKIFFDCGF;
	}

	[DebuggerNonUserCode]
	public bool Equals(HDCKIEBNKKB FAGMGGJEEDO)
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
		if (MAGGIFBPLNC != FAGMGGJEEDO.MAGGIFBPLNC)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!NEMCFNGIKKB.Equals(FAGMGGJEEDO.NEMCFNGIKKB))
		{
			return false;
		}
		if (IAFJDOGNNLM != FAGMGGJEEDO.IAFJDOGNNLM)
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

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HDCKIEBNKKB);
	}

	[DebuggerNonUserCode]
	public HDCKIEBNKKB Clone()
	{
		return new HDCKIEBNKKB(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MAGGIFBPLNC != 0)
		{
			num ^= MAGGIFBPLNC.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= NEMCFNGIKKB.GetHashCode();
		if (IAFJDOGNNLM != 0)
		{
			num ^= IAFJDOGNNLM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HDCKIEBNKKB()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HDCKIEBNKKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MAGGIFBPLNC != 0)
			{
				MAGGIFBPLNC = FAGMGGJEEDO.MAGGIFBPLNC;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			NOIKBMKNGPH.Add(FAGMGGJEEDO.NOIKBMKNGPH);
			if (FAGMGGJEEDO.IAFJDOGNNLM != 0)
			{
				IAFJDOGNNLM = FAGMGGJEEDO.IAFJDOGNNLM;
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
		if (MAGGIFBPLNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAGGIFBPLNC);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += NOIKBMKNGPH.CalculateSize(IEJNNPHGJOE);
		if (IAFJDOGNNLM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAFJDOGNNLM);
		}
		return num;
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
				MAGGIFBPLNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				NOIKBMKNGPH.AddEntriesFrom(NJLELAOLJLP, IEJNNPHGJOE);
				break;
			case 40u:
				IAFJDOGNNLM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MAGGIFBPLNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MAGGIFBPLNC);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		NOIKBMKNGPH.WriteTo(PIDKCNDGKEF, IEJNNPHGJOE);
		if (IAFJDOGNNLM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IAFJDOGNNLM);
		}
	}
}
