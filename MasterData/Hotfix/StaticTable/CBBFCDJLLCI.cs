using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CBBFCDJLLCI : FNJFJGIKAEC, IMessage<CBBFCDJLLCI>, IMessage, IEquatable<CBBFCDJLLCI>, IDeepCloneable<CBBFCDJLLCI>
{
	private static readonly MessageParser<CBBFCDJLLCI> MMNJJHHIGGP = new MessageParser<CBBFCDJLLCI>(() => new CBBFCDJLLCI());

	public const int JAPKKNGKEEL = 1;

	private uint HBNEHGDAOLG;

	public const int FOMKANDJMMP = 2;

	private uint GNNKPFDGMKD;

	public const int OOIHNDMGCHO = 3;

	private JPKBLHJDOAI BGONBILAHMG;

	[DebuggerNonUserCode]
	public static MessageParser<CBBFCDJLLCI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InfrastructureAttributeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint DAMAFFHJCHG
	{
		get
		{
			return HBNEHGDAOLG;
		}
		set
		{
			HBNEHGDAOLG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DGMKMLBJDDM
	{
		get
		{
			return GNNKPFDGMKD;
		}
		set
		{
			GNNKPFDGMKD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI AFMEEBEDPMP
	{
		get
		{
			return BGONBILAHMG;
		}
		set
		{
			BGONBILAHMG = value;
		}
	}

	public uint AAIBFNNFLFD => DAMAFFHJCHG;

	public uint FGKNEGPONBC => DGMKMLBJDDM;

	public JPKBLHJDOAI NELMIADMEBD => AFMEEBEDPMP;

	[DebuggerNonUserCode]
	public CBBFCDJLLCI Clone()
	{
		return new CBBFCDJLLCI(this);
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
				DAMAFFHJCHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DGMKMLBJDDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (BGONBILAHMG == null)
				{
					BGONBILAHMG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BGONBILAHMG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (DAMAFFHJCHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DAMAFFHJCHG);
		}
		if (DGMKMLBJDDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DGMKMLBJDDM);
		}
		if (BGONBILAHMG != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(AFMEEBEDPMP);
		}
	}

	public override long GetID()
	{
		return DAMAFFHJCHG;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CBBFCDJLLCI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.DAMAFFHJCHG != 0)
		{
			DAMAFFHJCHG = FAGMGGJEEDO.DAMAFFHJCHG;
		}
		if (FAGMGGJEEDO.DGMKMLBJDDM != 0)
		{
			DGMKMLBJDDM = FAGMGGJEEDO.DGMKMLBJDDM;
		}
		if (FAGMGGJEEDO.BGONBILAHMG != null)
		{
			if (BGONBILAHMG == null)
			{
				BGONBILAHMG = new JPKBLHJDOAI();
			}
			AFMEEBEDPMP.MergeFrom(FAGMGGJEEDO.AFMEEBEDPMP);
		}
	}

	[DebuggerNonUserCode]
	public CBBFCDJLLCI()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CBBFCDJLLCI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DAMAFFHJCHG != FAGMGGJEEDO.DAMAFFHJCHG)
		{
			return false;
		}
		if (DGMKMLBJDDM != FAGMGGJEEDO.DGMKMLBJDDM)
		{
			return false;
		}
		if (!object.Equals(AFMEEBEDPMP, FAGMGGJEEDO.AFMEEBEDPMP))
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
	public override int GetHashCode()
	{
		int num = 1;
		if (DAMAFFHJCHG != 0)
		{
			num ^= DAMAFFHJCHG.GetHashCode();
		}
		if (DGMKMLBJDDM != 0)
		{
			num ^= DGMKMLBJDDM.GetHashCode();
		}
		if (BGONBILAHMG != null)
		{
			num ^= AFMEEBEDPMP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DAMAFFHJCHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DAMAFFHJCHG);
		}
		if (DGMKMLBJDDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DGMKMLBJDDM);
		}
		if (BGONBILAHMG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AFMEEBEDPMP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CBBFCDJLLCI);
	}

	[DebuggerNonUserCode]
	public CBBFCDJLLCI(CBBFCDJLLCI FAGMGGJEEDO)
		: this()
	{
		HBNEHGDAOLG = FAGMGGJEEDO.HBNEHGDAOLG;
		GNNKPFDGMKD = FAGMGGJEEDO.GNNKPFDGMKD;
		AFMEEBEDPMP = ((FAGMGGJEEDO.BGONBILAHMG != null) ? FAGMGGJEEDO.AFMEEBEDPMP.Clone() : null);
	}
}
