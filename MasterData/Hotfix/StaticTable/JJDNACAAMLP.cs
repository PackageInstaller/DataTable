using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JJDNACAAMLP : FNJFJGIKAEC, IMessage<JJDNACAAMLP>, IMessage, IEquatable<JJDNACAAMLP>, IDeepCloneable<JJDNACAAMLP>
{
	private static readonly MessageParser<JJDNACAAMLP> MMNJJHHIGGP = new MessageParser<JJDNACAAMLP>(() => new JJDNACAAMLP());

	public const int MBKDANLEPDK = 1;

	private uint GCMIOPOCHGH;

	public const int ACGNEHJCJPF = 2;

	private JPKBLHJDOAI JMLGOAAJGFP;

	[DebuggerNonUserCode]
	public static MessageParser<JJDNACAAMLP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsQuestTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public JPKBLHJDOAI LNCOPPOEFLL
	{
		get
		{
			return JMLGOAAJGFP;
		}
		set
		{
			JMLGOAAJGFP = value;
		}
	}

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI NALBOGJHKLA => LNCOPPOEFLL;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJDNACAAMLP);
	}

	[DebuggerNonUserCode]
	public bool Equals(JJDNACAAMLP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(LNCOPPOEFLL, FAGMGGJEEDO.LNCOPPOEFLL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (JMLGOAAJGFP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LNCOPPOEFLL);
		}
		return num;
	}

	public override long GetID()
	{
		return NLCEOGLCJCH;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (JMLGOAAJGFP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LNCOPPOEFLL);
		}
	}

	[DebuggerNonUserCode]
	public JJDNACAAMLP()
	{
	}

	[DebuggerNonUserCode]
	public JJDNACAAMLP Clone()
	{
		return new JJDNACAAMLP(this);
	}

	[DebuggerNonUserCode]
	public JJDNACAAMLP(JJDNACAAMLP FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		LNCOPPOEFLL = ((FAGMGGJEEDO.JMLGOAAJGFP != null) ? FAGMGGJEEDO.LNCOPPOEFLL.Clone() : null);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JJDNACAAMLP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.JMLGOAAJGFP != null)
		{
			if (JMLGOAAJGFP == null)
			{
				JMLGOAAJGFP = new JPKBLHJDOAI();
			}
			LNCOPPOEFLL.MergeFrom(FAGMGGJEEDO.LNCOPPOEFLL);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (JMLGOAAJGFP != null)
		{
			num ^= LNCOPPOEFLL.GetHashCode();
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (JMLGOAAJGFP == null)
				{
					JMLGOAAJGFP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JMLGOAAJGFP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
