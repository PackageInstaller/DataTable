using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FJKIKMIMGEN : FNJFJGIKAEC, IMessage<FJKIKMIMGEN>, IMessage, IEquatable<FJKIKMIMGEN>, IDeepCloneable<FJKIKMIMGEN>
{
	private static readonly MessageParser<FJKIKMIMGEN> MMNJJHHIGGP = new MessageParser<FJKIKMIMGEN>(() => new FJKIKMIMGEN());

	public const int LKBJIOKHGDL = 1;

	private uint FEAGPJOMFEL;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int BADHNPBLCED = 3;

	private uint LJCIAGCAIDH;

	public const int JIMBFCLJDJL = 4;

	private JPKBLHJDOAI EGDJAKEFHGL;

	[DebuggerNonUserCode]
	public static MessageParser<FJKIKMIMGEN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMessageboardReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OHNMMOEDKCL
	{
		get
		{
			return FEAGPJOMFEL;
		}
		set
		{
			FEAGPJOMFEL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KCLNHFELMPA
	{
		get
		{
			return LJCIAGCAIDH;
		}
		set
		{
			LJCIAGCAIDH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI AMNGACLIDHG
	{
		get
		{
			return EGDJAKEFHGL;
		}
		set
		{
			EGDJAKEFHGL = value;
		}
	}

	public uint OPMAKEOAIPD => OHNMMOEDKCL;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint OBMOLPPDAGM => KCLNHFELMPA;

	public JPKBLHJDOAI KMCAAFOHALN => AMNGACLIDHG;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OHNMMOEDKCL != 0)
		{
			num ^= OHNMMOEDKCL.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (KCLNHFELMPA != 0)
		{
			num ^= KCLNHFELMPA.GetHashCode();
		}
		if (EGDJAKEFHGL != null)
		{
			num ^= AMNGACLIDHG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FJKIKMIMGEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OHNMMOEDKCL != 0)
		{
			OHNMMOEDKCL = FAGMGGJEEDO.OHNMMOEDKCL;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.KCLNHFELMPA != 0)
		{
			KCLNHFELMPA = FAGMGGJEEDO.KCLNHFELMPA;
		}
		if (FAGMGGJEEDO.EGDJAKEFHGL != null)
		{
			if (EGDJAKEFHGL == null)
			{
				EGDJAKEFHGL = new JPKBLHJDOAI();
			}
			AMNGACLIDHG.MergeFrom(FAGMGGJEEDO.AMNGACLIDHG);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FJKIKMIMGEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OHNMMOEDKCL != FAGMGGJEEDO.OHNMMOEDKCL)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (KCLNHFELMPA != FAGMGGJEEDO.KCLNHFELMPA)
		{
			return false;
		}
		if (!object.Equals(AMNGACLIDHG, FAGMGGJEEDO.AMNGACLIDHG))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FJKIKMIMGEN);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FJKIKMIMGEN Clone()
	{
		return new FJKIKMIMGEN(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OHNMMOEDKCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OHNMMOEDKCL);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (KCLNHFELMPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KCLNHFELMPA);
		}
		if (EGDJAKEFHGL != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(AMNGACLIDHG);
		}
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
				OHNMMOEDKCL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KCLNHFELMPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (EGDJAKEFHGL == null)
				{
					EGDJAKEFHGL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EGDJAKEFHGL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FJKIKMIMGEN()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OHNMMOEDKCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHNMMOEDKCL);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (KCLNHFELMPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KCLNHFELMPA);
		}
		if (EGDJAKEFHGL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AMNGACLIDHG);
		}
		return num;
	}

	public override long GetID()
	{
		return OHNMMOEDKCL;
	}

	[DebuggerNonUserCode]
	public FJKIKMIMGEN(FJKIKMIMGEN FAGMGGJEEDO)
		: this()
	{
		FEAGPJOMFEL = FAGMGGJEEDO.FEAGPJOMFEL;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		LJCIAGCAIDH = FAGMGGJEEDO.LJCIAGCAIDH;
		AMNGACLIDHG = ((FAGMGGJEEDO.EGDJAKEFHGL != null) ? FAGMGGJEEDO.AMNGACLIDHG.Clone() : null);
	}
}
