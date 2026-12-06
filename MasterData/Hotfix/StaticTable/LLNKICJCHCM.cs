using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LLNKICJCHCM : FNJFJGIKAEC, IMessage<LLNKICJCHCM>, IMessage, IEquatable<LLNKICJCHCM>, IDeepCloneable<LLNKICJCHCM>
{
	private static readonly MessageParser<LLNKICJCHCM> MMNJJHHIGGP = new MessageParser<LLNKICJCHCM>(() => new LLNKICJCHCM());

	public const int MBKDANLEPDK = 1;

	private uint GCMIOPOCHGH;

	public const int IICKFJMAJPL = 2;

	private string LBCLLGCEHPF = "";

	public const int JKEBGMIDKAB = 3;

	private JPKBLHJDOAI DOAMBMNLJKG;

	[DebuggerNonUserCode]
	public static MessageParser<LLNKICJCHCM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMagnetTypeCReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI OPBKGMABMDP
	{
		get
		{
			return DOAMBMNLJKG;
		}
		set
		{
			DOAMBMNLJKG = value;
		}
	}

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public string KDOFGHLOOCC => IIGFHPBHOCL;

	public JPKBLHJDOAI NBEKPDPHAOP => OPBKGMABMDP;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IIGFHPBHOCL);
		}
		if (DOAMBMNLJKG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OPBKGMABMDP);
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
				IIGFHPBHOCL = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (DOAMBMNLJKG == null)
				{
					DOAMBMNLJKG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DOAMBMNLJKG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LLNKICJCHCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.IIGFHPBHOCL.Length != 0)
		{
			IIGFHPBHOCL = FAGMGGJEEDO.IIGFHPBHOCL;
		}
		if (FAGMGGJEEDO.DOAMBMNLJKG != null)
		{
			if (DOAMBMNLJKG == null)
			{
				DOAMBMNLJKG = new JPKBLHJDOAI();
			}
			OPBKGMABMDP.MergeFrom(FAGMGGJEEDO.OPBKGMABMDP);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(IIGFHPBHOCL);
		}
		if (DOAMBMNLJKG != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OPBKGMABMDP);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLNKICJCHCM);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num ^= IIGFHPBHOCL.GetHashCode();
		}
		if (DOAMBMNLJKG != null)
		{
			num ^= OPBKGMABMDP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LLNKICJCHCM()
	{
	}

	[DebuggerNonUserCode]
	public LLNKICJCHCM(LLNKICJCHCM FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		LBCLLGCEHPF = FAGMGGJEEDO.LBCLLGCEHPF;
		OPBKGMABMDP = ((FAGMGGJEEDO.DOAMBMNLJKG != null) ? FAGMGGJEEDO.OPBKGMABMDP.Clone() : null);
	}

	[DebuggerNonUserCode]
	public LLNKICJCHCM Clone()
	{
		return new LLNKICJCHCM(this);
	}

	public override long GetID()
	{
		return NLCEOGLCJCH;
	}

	[DebuggerNonUserCode]
	public bool Equals(LLNKICJCHCM FAGMGGJEEDO)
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
		if (IIGFHPBHOCL != FAGMGGJEEDO.IIGFHPBHOCL)
		{
			return false;
		}
		if (!object.Equals(OPBKGMABMDP, FAGMGGJEEDO.OPBKGMABMDP))
		{
			return false;
		}
		return true;
	}
}
