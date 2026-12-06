using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EPJBJKIBECE : FNJFJGIKAEC, IMessage<EPJBJKIBECE>, IMessage, IEquatable<EPJBJKIBECE>, IDeepCloneable<EPJBJKIBECE>
{
	private static readonly MessageParser<EPJBJKIBECE> MMNJJHHIGGP = new MessageParser<EPJBJKIBECE>(() => new EPJBJKIBECE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OHANCGINIIJ = 2;

	private uint ECEDMPNIKGA;

	public const int KPKNHBOFNKJ = 3;

	private JHCFGJPMEPJ ICBMAKDANBF;

	public const int HNPGJLBJCIO = 4;

	private uint FDFLNENFINM;

	public const int KKOMPCNADMC = 5;

	private uint GBMIEMFFMLF;

	public const int NLGJPHIMPHP = 6;

	private uint PLJJJJADHDK;

	public const int OMALMDOAFHD = 7;

	private uint EFILJMDHDIG;

	[DebuggerNonUserCode]
	public static MessageParser<EPJBJKIBECE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RubyShopReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HMMNLNCAAOB
	{
		get
		{
			return ECEDMPNIKGA;
		}
		set
		{
			ECEDMPNIKGA = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ JJJJFNFNCAI
	{
		get
		{
			return ICBMAKDANBF;
		}
		set
		{
			ICBMAKDANBF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FDGIKCFGPLB
	{
		get
		{
			return FDFLNENFINM;
		}
		set
		{
			FDFLNENFINM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JEOOIECEMAO
	{
		get
		{
			return GBMIEMFFMLF;
		}
		set
		{
			GBMIEMFFMLF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PKCIPGPMNMJ
	{
		get
		{
			return PLJJJJADHDK;
		}
		set
		{
			PLJJJJADHDK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NIBFIAPHPKH
	{
		get
		{
			return EFILJMDHDIG;
		}
		set
		{
			EFILJMDHDIG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IOCFGHHEOEM => HMMNLNCAAOB;

	public JHCFGJPMEPJ FJOHFBDLKDH => JJJJFNFNCAI;

	public uint LJIKGLFJAPD => FDGIKCFGPLB;

	public uint ADMFKLMEHJJ => JEOOIECEMAO;

	public uint DEAFDGMOMCO => PKCIPGPMNMJ;

	public uint MBBHEEJFLKE => NIBFIAPHPKH;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HMMNLNCAAOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMMNLNCAAOB);
		}
		if (ICBMAKDANBF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JJJJFNFNCAI);
		}
		if (FDGIKCFGPLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FDGIKCFGPLB);
		}
		if (JEOOIECEMAO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JEOOIECEMAO);
		}
		if (PKCIPGPMNMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PKCIPGPMNMJ);
		}
		if (NIBFIAPHPKH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIBFIAPHPKH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public EPJBJKIBECE Clone()
	{
		return new EPJBJKIBECE(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HMMNLNCAAOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HMMNLNCAAOB);
		}
		if (ICBMAKDANBF != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(JJJJFNFNCAI);
		}
		if (FDGIKCFGPLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FDGIKCFGPLB);
		}
		if (JEOOIECEMAO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JEOOIECEMAO);
		}
		if (PKCIPGPMNMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PKCIPGPMNMJ);
		}
		if (NIBFIAPHPKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NIBFIAPHPKH);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EPJBJKIBECE FAGMGGJEEDO)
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
		if (HMMNLNCAAOB != FAGMGGJEEDO.HMMNLNCAAOB)
		{
			return false;
		}
		if (!object.Equals(JJJJFNFNCAI, FAGMGGJEEDO.JJJJFNFNCAI))
		{
			return false;
		}
		if (FDGIKCFGPLB != FAGMGGJEEDO.FDGIKCFGPLB)
		{
			return false;
		}
		if (JEOOIECEMAO != FAGMGGJEEDO.JEOOIECEMAO)
		{
			return false;
		}
		if (PKCIPGPMNMJ != FAGMGGJEEDO.PKCIPGPMNMJ)
		{
			return false;
		}
		if (NIBFIAPHPKH != FAGMGGJEEDO.NIBFIAPHPKH)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPJBJKIBECE);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EPJBJKIBECE(EPJBJKIBECE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ECEDMPNIKGA = FAGMGGJEEDO.ECEDMPNIKGA;
		JJJJFNFNCAI = ((FAGMGGJEEDO.ICBMAKDANBF != null) ? FAGMGGJEEDO.JJJJFNFNCAI.Clone() : null);
		FDFLNENFINM = FAGMGGJEEDO.FDFLNENFINM;
		GBMIEMFFMLF = FAGMGGJEEDO.GBMIEMFFMLF;
		PLJJJJADHDK = FAGMGGJEEDO.PLJJJJADHDK;
		EFILJMDHDIG = FAGMGGJEEDO.EFILJMDHDIG;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HMMNLNCAAOB != 0)
		{
			num ^= HMMNLNCAAOB.GetHashCode();
		}
		if (ICBMAKDANBF != null)
		{
			num ^= JJJJFNFNCAI.GetHashCode();
		}
		if (FDGIKCFGPLB != 0)
		{
			num ^= FDGIKCFGPLB.GetHashCode();
		}
		if (JEOOIECEMAO != 0)
		{
			num ^= JEOOIECEMAO.GetHashCode();
		}
		if (PKCIPGPMNMJ != 0)
		{
			num ^= PKCIPGPMNMJ.GetHashCode();
		}
		if (NIBFIAPHPKH != 0)
		{
			num ^= NIBFIAPHPKH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public EPJBJKIBECE()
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HMMNLNCAAOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (ICBMAKDANBF == null)
				{
					ICBMAKDANBF = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(ICBMAKDANBF);
				break;
			case 32u:
				FDGIKCFGPLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JEOOIECEMAO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				PKCIPGPMNMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				NIBFIAPHPKH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EPJBJKIBECE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HMMNLNCAAOB != 0)
		{
			HMMNLNCAAOB = FAGMGGJEEDO.HMMNLNCAAOB;
		}
		if (FAGMGGJEEDO.ICBMAKDANBF != null)
		{
			if (ICBMAKDANBF == null)
			{
				ICBMAKDANBF = new JHCFGJPMEPJ();
			}
			JJJJFNFNCAI.MergeFrom(FAGMGGJEEDO.JJJJFNFNCAI);
		}
		if (FAGMGGJEEDO.FDGIKCFGPLB != 0)
		{
			FDGIKCFGPLB = FAGMGGJEEDO.FDGIKCFGPLB;
		}
		if (FAGMGGJEEDO.JEOOIECEMAO != 0)
		{
			JEOOIECEMAO = FAGMGGJEEDO.JEOOIECEMAO;
		}
		if (FAGMGGJEEDO.PKCIPGPMNMJ != 0)
		{
			PKCIPGPMNMJ = FAGMGGJEEDO.PKCIPGPMNMJ;
		}
		if (FAGMGGJEEDO.NIBFIAPHPKH != 0)
		{
			NIBFIAPHPKH = FAGMGGJEEDO.NIBFIAPHPKH;
		}
	}
}
