using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class APNFFNDDIIK : FNJFJGIKAEC, IMessage<APNFFNDDIIK>, IMessage, IEquatable<APNFFNDDIIK>, IDeepCloneable<APNFFNDDIIK>
{
	private static readonly MessageParser<APNFFNDDIIK> MMNJJHHIGGP = new MessageParser<APNFFNDDIIK>(() => new APNFFNDDIIK());

	public const int FDKHLMIMDFN = 1;

	private uint KNMOEHPGIFE;

	public const int OEMNBEAJAHI = 2;

	private static readonly FieldCodec<uint> HDCKNOOEDKJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JIBDBINBDPO = new RepeatedField<uint>();

	public const int DDDIBKOKHKK = 3;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int OHBHIAJKCJB = 4;

	private JPKBLHJDOAI AIGNLOILEBG;

	[DebuggerNonUserCode]
	public static MessageParser<APNFFNDDIIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaCumulativeGroupReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BCHKCJMBCJF => JIBDBINBDPO;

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
	public JPKBLHJDOAI JIFEBAJMEEG
	{
		get
		{
			return AIGNLOILEBG;
		}
		set
		{
			AIGNLOILEBG = value;
		}
	}

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public RepeatedField<uint> MMDPLJAANBI => BCHKCJMBCJF;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public JPKBLHJDOAI DGHIOOJCBNJ => JIFEBAJMEEG;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APNFFNDDIIK);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		num ^= JIBDBINBDPO.GetHashCode();
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (AIGNLOILEBG != null)
		{
			num ^= JIFEBAJMEEG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(APNFFNDDIIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (!JIBDBINBDPO.Equals(FAGMGGJEEDO.JIBDBINBDPO))
		{
			return false;
		}
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (!object.Equals(JIFEBAJMEEG, FAGMGGJEEDO.JIFEBAJMEEG))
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
	public APNFFNDDIIK Clone()
	{
		return new APNFFNDDIIK(this);
	}

	public override long GetID()
	{
		return NIGNAOPNOIE;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(APNFFNDDIIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		JIBDBINBDPO.Add(FAGMGGJEEDO.JIBDBINBDPO);
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.AIGNLOILEBG != null)
		{
			if (AIGNLOILEBG == null)
			{
				AIGNLOILEBG = new JPKBLHJDOAI();
			}
			JIFEBAJMEEG.MergeFrom(FAGMGGJEEDO.JIFEBAJMEEG);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		JIBDBINBDPO.WriteTo(PIDKCNDGKEF, HDCKNOOEDKJ);
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (AIGNLOILEBG != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(JIFEBAJMEEG);
		}
	}

	[DebuggerNonUserCode]
	public APNFFNDDIIK()
	{
	}

	[DebuggerNonUserCode]
	public APNFFNDDIIK(APNFFNDDIIK FAGMGGJEEDO)
		: this()
	{
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		JIBDBINBDPO = FAGMGGJEEDO.JIBDBINBDPO.Clone();
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		JIFEBAJMEEG = ((FAGMGGJEEDO.AIGNLOILEBG != null) ? FAGMGGJEEDO.JIFEBAJMEEG.Clone() : null);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		num += JIBDBINBDPO.CalculateSize(HDCKNOOEDKJ);
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (AIGNLOILEBG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JIFEBAJMEEG);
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				JIBDBINBDPO.AddEntriesFrom(NJLELAOLJLP, HDCKNOOEDKJ);
				break;
			case 26u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 34u:
				if (AIGNLOILEBG == null)
				{
					AIGNLOILEBG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AIGNLOILEBG);
				break;
			}
		}
	}
}
