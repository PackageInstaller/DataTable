using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AEDMJPKBIEE : FNJFJGIKAEC, IMessage<AEDMJPKBIEE>, IMessage, IEquatable<AEDMJPKBIEE>, IDeepCloneable<AEDMJPKBIEE>
{
	private static readonly MessageParser<AEDMJPKBIEE> MMNJJHHIGGP = new MessageParser<AEDMJPKBIEE>(() => new AEDMJPKBIEE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HGDPAEDOMCG = 2;

	private uint NPLJLMHKGDE;

	public const int NEFNFDJALIN = 3;

	private string KJPNKEBDNPE = "";

	public const int ILOHFOLFBHK = 4;

	private uint GBOJAKFIAAA;

	public const int IKDKFBLKHAA = 5;

	private uint JEPCJIMBDGO;

	public const int IEGIPBFMOKN = 6;

	private uint AEOLGDFHHBL;

	[DebuggerNonUserCode]
	public static MessageParser<AEDMJPKBIEE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarAreaTemplateReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	[DebuggerNonUserCode]
	public string IENFAKKIPEM
	{
		get
		{
			return KJPNKEBDNPE;
		}
		set
		{
			KJPNKEBDNPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint AOLDENAHFEN
	{
		get
		{
			return GBOJAKFIAAA;
		}
		set
		{
			GBOJAKFIAAA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IGILCCCMFCN
	{
		get
		{
			return JEPCJIMBDGO;
		}
		set
		{
			JEPCJIMBDGO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NHNLKJHAMAJ
	{
		get
		{
			return AEOLGDFHHBL;
		}
		set
		{
			AEOLGDFHHBL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public string GMMOMGEMNBG => IENFAKKIPEM;

	public uint ALLLHLNOJPB => AOLDENAHFEN;

	public uint MGOGJBCDJNP => IGILCCCMFCN;

	public uint CMAKBCHNNDJ => NHNLKJHAMAJ;

	[DebuggerNonUserCode]
	public bool Equals(AEDMJPKBIEE FAGMGGJEEDO)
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
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (IENFAKKIPEM != FAGMGGJEEDO.IENFAKKIPEM)
		{
			return false;
		}
		if (AOLDENAHFEN != FAGMGGJEEDO.AOLDENAHFEN)
		{
			return false;
		}
		if (IGILCCCMFCN != FAGMGGJEEDO.IGILCCCMFCN)
		{
			return false;
		}
		if (NHNLKJHAMAJ != FAGMGGJEEDO.NHNLKJHAMAJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public AEDMJPKBIEE(AEDMJPKBIEE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		KJPNKEBDNPE = FAGMGGJEEDO.KJPNKEBDNPE;
		GBOJAKFIAAA = FAGMGGJEEDO.GBOJAKFIAAA;
		JEPCJIMBDGO = FAGMGGJEEDO.JEPCJIMBDGO;
		AEOLGDFHHBL = FAGMGGJEEDO.AEOLGDFHHBL;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (IENFAKKIPEM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IENFAKKIPEM);
		}
		if (AOLDENAHFEN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AOLDENAHFEN);
		}
		if (IGILCCCMFCN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGILCCCMFCN);
		}
		if (NHNLKJHAMAJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHNLKJHAMAJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (IENFAKKIPEM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(IENFAKKIPEM);
		}
		if (AOLDENAHFEN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AOLDENAHFEN);
		}
		if (IGILCCCMFCN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IGILCCCMFCN);
		}
		if (NHNLKJHAMAJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NHNLKJHAMAJ);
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
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (IENFAKKIPEM.Length != 0)
		{
			num ^= IENFAKKIPEM.GetHashCode();
		}
		if (AOLDENAHFEN != 0)
		{
			num ^= AOLDENAHFEN.GetHashCode();
		}
		if (IGILCCCMFCN != 0)
		{
			num ^= IGILCCCMFCN.GetHashCode();
		}
		if (NHNLKJHAMAJ != 0)
		{
			num ^= NHNLKJHAMAJ.GetHashCode();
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
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				IENFAKKIPEM = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				AOLDENAHFEN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IGILCCCMFCN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NHNLKJHAMAJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AEDMJPKBIEE()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AEDMJPKBIEE);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AEDMJPKBIEE Clone()
	{
		return new AEDMJPKBIEE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AEDMJPKBIEE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
			if (FAGMGGJEEDO.IENFAKKIPEM.Length != 0)
			{
				IENFAKKIPEM = FAGMGGJEEDO.IENFAKKIPEM;
			}
			if (FAGMGGJEEDO.AOLDENAHFEN != 0)
			{
				AOLDENAHFEN = FAGMGGJEEDO.AOLDENAHFEN;
			}
			if (FAGMGGJEEDO.IGILCCCMFCN != 0)
			{
				IGILCCCMFCN = FAGMGGJEEDO.IGILCCCMFCN;
			}
			if (FAGMGGJEEDO.NHNLKJHAMAJ != 0)
			{
				NHNLKJHAMAJ = FAGMGGJEEDO.NHNLKJHAMAJ;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
