using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JFGJJFOPMKM : FNJFJGIKAEC, IMessage<JFGJJFOPMKM>, IMessage, IEquatable<JFGJJFOPMKM>, IDeepCloneable<JFGJJFOPMKM>
{
	private static readonly MessageParser<JFGJJFOPMKM> MMNJJHHIGGP = new MessageParser<JFGJJFOPMKM>(() => new JFGJJFOPMKM());

	public const int IODOHNLLMJJ = 1;

	private uint CKDLMJBJKHC;

	public const int BPEAIOLOEHK = 2;

	private string LDFNKBJCKPI = "";

	public const int JMKPAOEGOJK = 3;

	private JPKBLHJDOAI ILIACPKIDDG;

	[DebuggerNonUserCode]
	public static MessageParser<JFGJJFOPMKM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackActivityNavigationDefineReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GAGKJCMBJHJ
	{
		get
		{
			return CKDLMJBJKHC;
		}
		set
		{
			CKDLMJBJKHC = value;
		}
	}

	[DebuggerNonUserCode]
	public string CKBFEOHKHCM
	{
		get
		{
			return LDFNKBJCKPI;
		}
		set
		{
			LDFNKBJCKPI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI AIICCLJIELP
	{
		get
		{
			return ILIACPKIDDG;
		}
		set
		{
			ILIACPKIDDG = value;
		}
	}

	public uint MMPBBFEFAJN => GAGKJCMBJHJ;

	public string NJOAAONGEJA => CKBFEOHKHCM;

	public JPKBLHJDOAI IGHOOGIMNNI => AIICCLJIELP;

	public override long GetID()
	{
		return GAGKJCMBJHJ;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JFGJJFOPMKM(JFGJJFOPMKM FAGMGGJEEDO)
		: this()
	{
		CKDLMJBJKHC = FAGMGGJEEDO.CKDLMJBJKHC;
		LDFNKBJCKPI = FAGMGGJEEDO.LDFNKBJCKPI;
		AIICCLJIELP = ((FAGMGGJEEDO.ILIACPKIDDG != null) ? FAGMGGJEEDO.AIICCLJIELP.Clone() : null);
	}

	[DebuggerNonUserCode]
	public JFGJJFOPMKM()
	{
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
				GAGKJCMBJHJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				CKBFEOHKHCM = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (ILIACPKIDDG == null)
				{
					ILIACPKIDDG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ILIACPKIDDG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JFGJJFOPMKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GAGKJCMBJHJ != 0)
		{
			GAGKJCMBJHJ = FAGMGGJEEDO.GAGKJCMBJHJ;
		}
		if (FAGMGGJEEDO.CKBFEOHKHCM.Length != 0)
		{
			CKBFEOHKHCM = FAGMGGJEEDO.CKBFEOHKHCM;
		}
		if (FAGMGGJEEDO.ILIACPKIDDG != null)
		{
			if (ILIACPKIDDG == null)
			{
				ILIACPKIDDG = new JPKBLHJDOAI();
			}
			AIICCLJIELP.MergeFrom(FAGMGGJEEDO.AIICCLJIELP);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JFGJJFOPMKM);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GAGKJCMBJHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GAGKJCMBJHJ);
		}
		if (CKBFEOHKHCM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(CKBFEOHKHCM);
		}
		if (ILIACPKIDDG != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(AIICCLJIELP);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JFGJJFOPMKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GAGKJCMBJHJ != FAGMGGJEEDO.GAGKJCMBJHJ)
		{
			return false;
		}
		if (CKBFEOHKHCM != FAGMGGJEEDO.CKBFEOHKHCM)
		{
			return false;
		}
		if (!object.Equals(AIICCLJIELP, FAGMGGJEEDO.AIICCLJIELP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public JFGJJFOPMKM Clone()
	{
		return new JFGJJFOPMKM(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GAGKJCMBJHJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GAGKJCMBJHJ);
		}
		if (CKBFEOHKHCM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CKBFEOHKHCM);
		}
		if (ILIACPKIDDG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AIICCLJIELP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GAGKJCMBJHJ != 0)
		{
			num ^= GAGKJCMBJHJ.GetHashCode();
		}
		if (CKBFEOHKHCM.Length != 0)
		{
			num ^= CKBFEOHKHCM.GetHashCode();
		}
		if (ILIACPKIDDG != null)
		{
			num ^= AIICCLJIELP.GetHashCode();
		}
		return num;
	}
}
