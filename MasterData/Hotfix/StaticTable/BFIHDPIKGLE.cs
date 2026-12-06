using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BFIHDPIKGLE : FNJFJGIKAEC, IMessage<BFIHDPIKGLE>, IMessage, IEquatable<BFIHDPIKGLE>, IDeepCloneable<BFIHDPIKGLE>, OCKHJIPBLAO
{
	private static readonly MessageParser<BFIHDPIKGLE> MMNJJHHIGGP = new MessageParser<BFIHDPIKGLE>(() => new BFIHDPIKGLE());

	public const int MBKDANLEPDK = 1;

	private uint GCMIOPOCHGH;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	private HBLOAILMNIN[] LCENIMHKEMG;

	[DebuggerNonUserCode]
	public static MessageParser<BFIHDPIKGLE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LevelPressReflection.Descriptor.MessageTypes.get_Item(2);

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
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(BFIHDPIKGLE FAGMGGJEEDO)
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
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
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
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	public (uint, uint, uint) GLODDAMNDME(int OCGECEJBNBD)
	{
		HBLOAILMNIN[] lCENIMHKEMG = LCENIMHKEMG;
		for (int i = 0; i < lCENIMHKEMG.Length; i++)
		{
			HBLOAILMNIN hBLOAILMNIN = lCENIMHKEMG[i];
			if (hBLOAILMNIN.KOPODGEALBK(OCGECEJBNBD))
			{
				return (hBLOAILMNIN.BDEADGMPICO, hBLOAILMNIN.JNPGEKAAADO, hBLOAILMNIN.GPBIGNDEKAM);
			}
		}
		return (10000u, 10000u, 1000u);
	}

	[DebuggerNonUserCode]
	public BFIHDPIKGLE()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BFIHDPIKGLE(BFIHDPIKGLE FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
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
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BFIHDPIKGLE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	public void Init()
	{
		LCENIMHKEMG = new HBLOAILMNIN[BJHIGAPDGBP.Count];
		for (int i = 0; i < BJHIGAPDGBP.Count; i++)
		{
			HPLOMHJAPFK dataById = LKPKEOCIFAI.EFLIENKNFHI.GetDataById(BJHIGAPDGBP[i]);
			LCENIMHKEMG[i] = new HBLOAILMNIN(dataById);
		}
	}

	[DebuggerNonUserCode]
	public BFIHDPIKGLE Clone()
	{
		return new BFIHDPIKGLE(this);
	}

	public override long GetID()
	{
		return NLCEOGLCJCH;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BFIHDPIKGLE);
	}
}
