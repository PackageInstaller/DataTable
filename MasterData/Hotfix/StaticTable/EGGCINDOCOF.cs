using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EGGCINDOCOF : FNJFJGIKAEC, IMessage<EGGCINDOCOF>, IMessage, IEquatable<EGGCINDOCOF>, IDeepCloneable<EGGCINDOCOF>
{
	private static readonly MessageParser<EGGCINDOCOF> MMNJJHHIGGP = new MessageParser<EGGCINDOCOF>(() => new EGGCINDOCOF());

	public const int EMFMHFIADPA = 1;

	private uint PHIBPCPKPEL;

	public const int EAIJONDMMMN = 2;

	private string MKMKHGNMMOL = "";

	public const int NOIEGMFCINI = 3;

	private string LHGNOBPGIEG = "";

	[DebuggerNonUserCode]
	public static MessageParser<EGGCINDOCOF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BarracksBackgroundReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint DOJIEONIPMG
	{
		get
		{
			return PHIBPCPKPEL;
		}
		set
		{
			PHIBPCPKPEL = value;
		}
	}

	[DebuggerNonUserCode]
	public string FDJJEEJPAAC
	{
		get
		{
			return MKMKHGNMMOL;
		}
		set
		{
			MKMKHGNMMOL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NAPNNMPCOGG
	{
		get
		{
			return LHGNOBPGIEG;
		}
		set
		{
			LHGNOBPGIEG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint CKFDKLHAKGN => DOJIEONIPMG;

	public string HAOMBGKLOAB => FDJJEEJPAAC;

	public string BJCLADBEJFO => NAPNNMPCOGG;

	[DebuggerNonUserCode]
	public void MergeFrom(EGGCINDOCOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DOJIEONIPMG != 0)
			{
				DOJIEONIPMG = FAGMGGJEEDO.DOJIEONIPMG;
			}
			if (FAGMGGJEEDO.FDJJEEJPAAC.Length != 0)
			{
				FDJJEEJPAAC = FAGMGGJEEDO.FDJJEEJPAAC;
			}
			if (FAGMGGJEEDO.NAPNNMPCOGG.Length != 0)
			{
				NAPNNMPCOGG = FAGMGGJEEDO.NAPNNMPCOGG;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DOJIEONIPMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOJIEONIPMG);
		}
		if (FDJJEEJPAAC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FDJJEEJPAAC);
		}
		if (NAPNNMPCOGG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NAPNNMPCOGG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EGGCINDOCOF);
	}

	[DebuggerNonUserCode]
	public bool Equals(EGGCINDOCOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DOJIEONIPMG != FAGMGGJEEDO.DOJIEONIPMG)
		{
			return false;
		}
		if (FDJJEEJPAAC != FAGMGGJEEDO.FDJJEEJPAAC)
		{
			return false;
		}
		if (NAPNNMPCOGG != FAGMGGJEEDO.NAPNNMPCOGG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EGGCINDOCOF(EGGCINDOCOF FAGMGGJEEDO)
		: this()
	{
		PHIBPCPKPEL = FAGMGGJEEDO.PHIBPCPKPEL;
		MKMKHGNMMOL = FAGMGGJEEDO.MKMKHGNMMOL;
		LHGNOBPGIEG = FAGMGGJEEDO.LHGNOBPGIEG;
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
				DOJIEONIPMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				FDJJEEJPAAC = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				NAPNNMPCOGG = NJLELAOLJLP.ReadString();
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
	public EGGCINDOCOF()
	{
	}

	[DebuggerNonUserCode]
	public EGGCINDOCOF Clone()
	{
		return new EGGCINDOCOF(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (DOJIEONIPMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DOJIEONIPMG);
		}
		if (FDJJEEJPAAC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(FDJJEEJPAAC);
		}
		if (NAPNNMPCOGG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NAPNNMPCOGG);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DOJIEONIPMG != 0)
		{
			num ^= DOJIEONIPMG.GetHashCode();
		}
		if (FDJJEEJPAAC.Length != 0)
		{
			num ^= FDJJEEJPAAC.GetHashCode();
		}
		if (NAPNNMPCOGG.Length != 0)
		{
			num ^= NAPNNMPCOGG.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return DOJIEONIPMG;
	}
}
