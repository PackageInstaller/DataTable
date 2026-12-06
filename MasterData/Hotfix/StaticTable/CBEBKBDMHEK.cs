using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CBEBKBDMHEK : FNJFJGIKAEC, IMessage<CBEBKBDMHEK>, IMessage, IEquatable<CBEBKBDMHEK>, IDeepCloneable<CBEBKBDMHEK>
{
	private static readonly MessageParser<CBEBKBDMHEK> MMNJJHHIGGP = new MessageParser<CBEBKBDMHEK>(() => new CBEBKBDMHEK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NMLGFNEBPFF = 2;

	private JHCFGJPMEPJ EMMLLOCIKGP;

	[DebuggerNonUserCode]
	public static MessageParser<CBEBKBDMHEK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeeklyShopBaseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JHCFGJPMEPJ LJLEEBPNCJF
	{
		get
		{
			return EMMLLOCIKGP;
		}
		set
		{
			EMMLLOCIKGP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JHCFGJPMEPJ FEHPNFMGNLD => LJLEEBPNCJF;

	[DebuggerNonUserCode]
	public bool Equals(CBEBKBDMHEK FAGMGGJEEDO)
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
		if (!object.Equals(LJLEEBPNCJF, FAGMGGJEEDO.LJLEEBPNCJF))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CBEBKBDMHEK);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CBEBKBDMHEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.EMMLLOCIKGP != null)
		{
			if (EMMLLOCIKGP == null)
			{
				EMMLLOCIKGP = new JHCFGJPMEPJ();
			}
			LJLEEBPNCJF.MergeFrom(FAGMGGJEEDO.LJLEEBPNCJF);
		}
	}

	[DebuggerNonUserCode]
	public CBEBKBDMHEK()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EMMLLOCIKGP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LJLEEBPNCJF);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EMMLLOCIKGP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LJLEEBPNCJF);
		}
	}

	[DebuggerNonUserCode]
	public CBEBKBDMHEK(CBEBKBDMHEK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LJLEEBPNCJF = ((FAGMGGJEEDO.EMMLLOCIKGP != null) ? FAGMGGJEEDO.LJLEEBPNCJF.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (EMMLLOCIKGP != null)
		{
			num ^= LJLEEBPNCJF.GetHashCode();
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
			case 18u:
				if (EMMLLOCIKGP == null)
				{
					EMMLLOCIKGP = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(EMMLLOCIKGP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CBEBKBDMHEK Clone()
	{
		return new CBEBKBDMHEK(this);
	}
}
