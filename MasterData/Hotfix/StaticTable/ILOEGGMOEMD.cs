using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ILOEGGMOEMD : FNJFJGIKAEC, IMessage<ILOEGGMOEMD>, IMessage, IEquatable<ILOEGGMOEMD>, IDeepCloneable<ILOEGGMOEMD>
{
	private static readonly MessageParser<ILOEGGMOEMD> MMNJJHHIGGP = new MessageParser<ILOEGGMOEMD>(() => new ILOEGGMOEMD());

	public const int JFKGJCPBMON = 1;

	private uint GNDFENFFBPC;

	public const int IICKFJMAJPL = 2;

	private string LBCLLGCEHPF = "";

	public const int MJKOOOBKBDP = 3;

	private JPKBLHJDOAI KCBCLDAGKAK;

	[DebuggerNonUserCode]
	public static MessageParser<ILOEGGMOEMD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsGoodsShowDescReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MIGDOEODOIF
	{
		get
		{
			return GNDFENFFBPC;
		}
		set
		{
			GNDFENFFBPC = value;
		}
	}

	[DebuggerNonUserCode]
	public string IIGFHPBHOCL
	{
		get
		{
			return LBCLLGCEHPF;
		}
		set
		{
			LBCLLGCEHPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
		}
	}

	public uint HAMNNGHALDF => MIGDOEODOIF;

	public string KDOFGHLOOCC => IIGFHPBHOCL;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	[DebuggerNonUserCode]
	public ILOEGGMOEMD()
	{
	}

	public override long GetID()
	{
		return MIGDOEODOIF;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MIGDOEODOIF != 0)
		{
			num ^= MIGDOEODOIF.GetHashCode();
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num ^= IIGFHPBHOCL.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ILOEGGMOEMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MIGDOEODOIF != 0)
		{
			MIGDOEODOIF = FAGMGGJEEDO.MIGDOEODOIF;
		}
		if (FAGMGGJEEDO.IIGFHPBHOCL.Length != 0)
		{
			IIGFHPBHOCL = FAGMGGJEEDO.IIGFHPBHOCL;
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MIGDOEODOIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIGDOEODOIF);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IIGFHPBHOCL);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ILOEGGMOEMD Clone()
	{
		return new ILOEGGMOEMD(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MIGDOEODOIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MIGDOEODOIF);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(IIGFHPBHOCL);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ILOEGGMOEMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MIGDOEODOIF != FAGMGGJEEDO.MIGDOEODOIF)
		{
			return false;
		}
		if (IIGFHPBHOCL != FAGMGGJEEDO.IIGFHPBHOCL)
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public ILOEGGMOEMD(ILOEGGMOEMD FAGMGGJEEDO)
		: this()
	{
		GNDFENFFBPC = FAGMGGJEEDO.GNDFENFFBPC;
		LBCLLGCEHPF = FAGMGGJEEDO.LBCLLGCEHPF;
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILOEGGMOEMD);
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
				MIGDOEODOIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				IIGFHPBHOCL = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			}
		}
	}
}
