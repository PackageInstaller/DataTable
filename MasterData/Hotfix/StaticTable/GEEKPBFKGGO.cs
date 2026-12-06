using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GEEKPBFKGGO : FNJFJGIKAEC, IMessage<GEEKPBFKGGO>, IMessage, IEquatable<GEEKPBFKGGO>, IDeepCloneable<GEEKPBFKGGO>
{
	private static readonly MessageParser<GEEKPBFKGGO> MMNJJHHIGGP = new MessageParser<GEEKPBFKGGO>(() => new GEEKPBFKGGO());

	public const int LNNLAAPHOLI = 1;

	private uint LGCELKFBHHD;

	public const int JDLILKNEOHF = 2;

	private JPKBLHJDOAI PGHNFAHBOHD;

	public const int BBDDMCGENEO = 3;

	private string IGBGJMDIBFB = "";

	[DebuggerNonUserCode]
	public static MessageParser<GEEKPBFKGGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbySignReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NFLMOCECOIL
	{
		get
		{
			return LGCELKFBHHD;
		}
		set
		{
			LGCELKFBHHD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LHEHOIJBKHK
	{
		get
		{
			return PGHNFAHBOHD;
		}
		set
		{
			PGHNFAHBOHD = value;
		}
	}

	[DebuggerNonUserCode]
	public string NALNKEOPGDH
	{
		get
		{
			return IGBGJMDIBFB;
		}
		set
		{
			IGBGJMDIBFB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint AHBFDGMKLCL => NFLMOCECOIL;

	public JPKBLHJDOAI FNKJKEODKKP => LHEHOIJBKHK;

	public string MKKMBADFMAG => NALNKEOPGDH;

	[DebuggerNonUserCode]
	public bool Equals(GEEKPBFKGGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NFLMOCECOIL != FAGMGGJEEDO.NFLMOCECOIL)
		{
			return false;
		}
		if (!object.Equals(LHEHOIJBKHK, FAGMGGJEEDO.LHEHOIJBKHK))
		{
			return false;
		}
		if (NALNKEOPGDH != FAGMGGJEEDO.NALNKEOPGDH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NFLMOCECOIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFLMOCECOIL);
		}
		if (PGHNFAHBOHD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LHEHOIJBKHK);
		}
		if (NALNKEOPGDH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NALNKEOPGDH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GEEKPBFKGGO(GEEKPBFKGGO FAGMGGJEEDO)
		: this()
	{
		LGCELKFBHHD = FAGMGGJEEDO.LGCELKFBHHD;
		LHEHOIJBKHK = ((FAGMGGJEEDO.PGHNFAHBOHD != null) ? FAGMGGJEEDO.LHEHOIJBKHK.Clone() : null);
		IGBGJMDIBFB = FAGMGGJEEDO.IGBGJMDIBFB;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GEEKPBFKGGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NFLMOCECOIL != 0)
		{
			NFLMOCECOIL = FAGMGGJEEDO.NFLMOCECOIL;
		}
		if (FAGMGGJEEDO.PGHNFAHBOHD != null)
		{
			if (PGHNFAHBOHD == null)
			{
				PGHNFAHBOHD = new JPKBLHJDOAI();
			}
			LHEHOIJBKHK.MergeFrom(FAGMGGJEEDO.LHEHOIJBKHK);
		}
		if (FAGMGGJEEDO.NALNKEOPGDH.Length != 0)
		{
			NALNKEOPGDH = FAGMGGJEEDO.NALNKEOPGDH;
		}
	}

	[DebuggerNonUserCode]
	public GEEKPBFKGGO Clone()
	{
		return new GEEKPBFKGGO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GEEKPBFKGGO);
	}

	public override long GetID()
	{
		return NFLMOCECOIL;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NFLMOCECOIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NFLMOCECOIL);
		}
		if (PGHNFAHBOHD != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LHEHOIJBKHK);
		}
		if (NALNKEOPGDH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NALNKEOPGDH);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NFLMOCECOIL != 0)
		{
			num ^= NFLMOCECOIL.GetHashCode();
		}
		if (PGHNFAHBOHD != null)
		{
			num ^= LHEHOIJBKHK.GetHashCode();
		}
		if (NALNKEOPGDH.Length != 0)
		{
			num ^= NALNKEOPGDH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GEEKPBFKGGO()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				NFLMOCECOIL = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (PGHNFAHBOHD == null)
				{
					PGHNFAHBOHD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PGHNFAHBOHD);
				break;
			case 26u:
				NALNKEOPGDH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
