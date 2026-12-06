using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BMDHLNPKIDO : FNJFJGIKAEC, IMessage<BMDHLNPKIDO>, IMessage, IEquatable<BMDHLNPKIDO>, IDeepCloneable<BMDHLNPKIDO>
{
	private static readonly MessageParser<BMDHLNPKIDO> MMNJJHHIGGP = new MessageParser<BMDHLNPKIDO>(() => new BMDHLNPKIDO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private string GCMIOPOCHGH = "";

	public const int KMKFAGPEAOA = 3;

	private uint HIDOGMGCCAL;

	public const int HFEJCBEDHHB = 4;

	private static readonly FieldCodec<uint> JBOIBALIAHE = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> OKFPIANHCBL = new RepeatedField<uint>();

	public const int NAMGCHFMNEL = 5;

	private static readonly FieldCodec<uint> MMHHDIKMELJ = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> ACHNJADKPJF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BMDHLNPKIDO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovElementProgressConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint BIJAFHBLELF
	{
		get
		{
			return HIDOGMGCCAL;
		}
		set
		{
			HIDOGMGCCAL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AIGLCIODDCD => OKFPIANHCBL;

	[DebuggerNonUserCode]
	public RepeatedField<uint> MPAOIMDHKHG => ACHNJADKPJF;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string PAPJDGEPNMB => NLCEOGLCJCH;

	public uint EFMOLPFJBLI => BIJAFHBLELF;

	public RepeatedField<uint> IFPOMALGOFF => AIGLCIODDCD;

	public RepeatedField<uint> OCKIONLOJPC => MPAOIMDHKHG;

	[DebuggerNonUserCode]
	public BMDHLNPKIDO()
	{
	}

	[DebuggerNonUserCode]
	public BMDHLNPKIDO Clone()
	{
		return new BMDHLNPKIDO(this);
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
		return Equals(FAGMGGJEEDO as BMDHLNPKIDO);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(NLCEOGLCJCH);
		}
		if (BIJAFHBLELF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BIJAFHBLELF);
		}
		OKFPIANHCBL.WriteTo(PIDKCNDGKEF, JBOIBALIAHE);
		ACHNJADKPJF.WriteTo(PIDKCNDGKEF, MMHHDIKMELJ);
	}

	[DebuggerNonUserCode]
	public BMDHLNPKIDO(BMDHLNPKIDO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		HIDOGMGCCAL = FAGMGGJEEDO.HIDOGMGCCAL;
		OKFPIANHCBL = FAGMGGJEEDO.OKFPIANHCBL.Clone();
		ACHNJADKPJF = FAGMGGJEEDO.ACHNJADKPJF.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BMDHLNPKIDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH.Length != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.BIJAFHBLELF != 0)
			{
				BIJAFHBLELF = FAGMGGJEEDO.BIJAFHBLELF;
			}
			OKFPIANHCBL.Add(FAGMGGJEEDO.OKFPIANHCBL);
			ACHNJADKPJF.Add(FAGMGGJEEDO.ACHNJADKPJF);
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
		if (NLCEOGLCJCH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NLCEOGLCJCH);
		}
		if (BIJAFHBLELF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BIJAFHBLELF);
		}
		num += OKFPIANHCBL.CalculateSize(JBOIBALIAHE);
		return num + ACHNJADKPJF.CalculateSize(MMHHDIKMELJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (BIJAFHBLELF != 0)
		{
			num ^= BIJAFHBLELF.GetHashCode();
		}
		num ^= OKFPIANHCBL.GetHashCode();
		return num ^ ACHNJADKPJF.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(BMDHLNPKIDO FAGMGGJEEDO)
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
		if (BIJAFHBLELF != FAGMGGJEEDO.BIJAFHBLELF)
		{
			return false;
		}
		if (!OKFPIANHCBL.Equals(FAGMGGJEEDO.OKFPIANHCBL))
		{
			return false;
		}
		if (!ACHNJADKPJF.Equals(FAGMGGJEEDO.ACHNJADKPJF))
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				BIJAFHBLELF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				OKFPIANHCBL.AddEntriesFrom(NJLELAOLJLP, JBOIBALIAHE);
				break;
			case 40u:
			case 42u:
				ACHNJADKPJF.AddEntriesFrom(NJLELAOLJLP, MMHHDIKMELJ);
				break;
			}
		}
	}
}
