using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NJEDNGHNLKB : IMessage<NJEDNGHNLKB>, IMessage, IEquatable<NJEDNGHNLKB>, IDeepCloneable<NJEDNGHNLKB>, IBufferMessage
{
	public enum AKKNLMLJNLD
	{
		None = 0,
		CommonUseExtra = 9,
		CommonExtra = 10,
		EquipExtra = 11,
		WeaponExtra = 12,
		WeaponAttachment = 13
	}

	private static readonly MessageParser<NJEDNGHNLKB> MMNJJHHIGGP = new MessageParser<NJEDNGHNLKB>(() => new NJEDNGHNLKB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JBEJHFCMLMN = 1;

	private ulong MJCDHJFGGIO;

	public const int GDDHAGFDNEG = 2;

	private uint IJFHMODNJJJ;

	public const int FBMELGGHDHA = 3;

	private int FLFOEKPLICD;

	public const int ACJGJJDIDJE = 9;

	public const int HNEOAFCMJMD = 10;

	public const int FOIEFCILOBI = 11;

	public const int ALOJIIMBIFD = 12;

	public const int NOFDKIKDHDC = 13;

	private object EJAAPEFDGPF;

	private AKKNLMLJNLD LLFLPKCBCOF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NJEDNGHNLKB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovItemReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong MEGFONCMLPG
	{
		get
		{
			return MJCDHJFGGIO;
		}
		set
		{
			MJCDHJFGGIO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LPPNHNIELOA
	{
		get
		{
			return IJFHMODNJJJ;
		}
		set
		{
			IJFHMODNJJJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int PLOJGEPEHHL
	{
		get
		{
			return FLFOEKPLICD;
		}
		set
		{
			FLFOEKPLICD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JEHNPJJNCFH NJDLDFPBDAJ
	{
		get
		{
			if (LLFLPKCBCOF != AKKNLMLJNLD.CommonUseExtra)
			{
				return null;
			}
			return (JEHNPJJNCFH)EJAAPEFDGPF;
		}
		set
		{
			EJAAPEFDGPF = value;
			LLFLPKCBCOF = ((value != null) ? AKKNLMLJNLD.CommonUseExtra : AKKNLMLJNLD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NLFFOLNPMHP CGAPMPDELHE
	{
		get
		{
			if (LLFLPKCBCOF != AKKNLMLJNLD.CommonExtra)
			{
				return null;
			}
			return (NLFFOLNPMHP)EJAAPEFDGPF;
		}
		set
		{
			EJAAPEFDGPF = value;
			LLFLPKCBCOF = ((value != null) ? AKKNLMLJNLD.CommonExtra : AKKNLMLJNLD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MBOFAAMLEDF NMKNFHAPBBA
	{
		get
		{
			if (LLFLPKCBCOF != AKKNLMLJNLD.EquipExtra)
			{
				return null;
			}
			return (MBOFAAMLEDF)EJAAPEFDGPF;
		}
		set
		{
			EJAAPEFDGPF = value;
			LLFLPKCBCOF = ((value != null) ? AKKNLMLJNLD.EquipExtra : AKKNLMLJNLD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HEKAMPMHNIM PEHCALJNMGF
	{
		get
		{
			if (LLFLPKCBCOF != AKKNLMLJNLD.WeaponExtra)
			{
				return null;
			}
			return (HEKAMPMHNIM)EJAAPEFDGPF;
		}
		set
		{
			EJAAPEFDGPF = value;
			LLFLPKCBCOF = ((value != null) ? AKKNLMLJNLD.WeaponExtra : AKKNLMLJNLD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NHJCFLGKPOG ABDIEBIMDKP
	{
		get
		{
			if (LLFLPKCBCOF != AKKNLMLJNLD.WeaponAttachment)
			{
				return null;
			}
			return (NHJCFLGKPOG)EJAAPEFDGPF;
		}
		set
		{
			EJAAPEFDGPF = value;
			LLFLPKCBCOF = ((value != null) ? AKKNLMLJNLD.WeaponAttachment : AKKNLMLJNLD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKKNLMLJNLD NKPBLBNDFCH => LLFLPKCBCOF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MEGFONCMLPG != 0L)
		{
			num ^= MEGFONCMLPG.GetHashCode();
		}
		if (LPPNHNIELOA != 0)
		{
			num ^= LPPNHNIELOA.GetHashCode();
		}
		if (PLOJGEPEHHL != 0)
		{
			num ^= PLOJGEPEHHL.GetHashCode();
		}
		if (LLFLPKCBCOF == AKKNLMLJNLD.CommonUseExtra)
		{
			num ^= NJDLDFPBDAJ.GetHashCode();
		}
		if (LLFLPKCBCOF == AKKNLMLJNLD.CommonExtra)
		{
			num ^= CGAPMPDELHE.GetHashCode();
		}
		if (LLFLPKCBCOF == AKKNLMLJNLD.EquipExtra)
		{
			num ^= NMKNFHAPBBA.GetHashCode();
		}
		if (LLFLPKCBCOF == AKKNLMLJNLD.WeaponExtra)
		{
			num ^= PEHCALJNMGF.GetHashCode();
		}
		if (LLFLPKCBCOF == AKKNLMLJNLD.WeaponAttachment)
		{
			num ^= ABDIEBIMDKP.GetHashCode();
		}
		num ^= (int)LLFLPKCBCOF;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void FMFCHAEMEBE()
	{
		LLFLPKCBCOF = AKKNLMLJNLD.None;
		EJAAPEFDGPF = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				MEGFONCMLPG = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				LPPNHNIELOA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PLOJGEPEHHL = NJLELAOLJLP.ReadInt32();
				break;
			case 74u:
			{
				JEHNPJJNCFH jEHNPJJNCFH = new JEHNPJJNCFH();
				if (LLFLPKCBCOF == AKKNLMLJNLD.CommonUseExtra)
				{
					jEHNPJJNCFH.MergeFrom(NJDLDFPBDAJ);
				}
				NJLELAOLJLP.ReadMessage(jEHNPJJNCFH);
				NJDLDFPBDAJ = jEHNPJJNCFH;
				break;
			}
			case 82u:
			{
				NLFFOLNPMHP nLFFOLNPMHP = new NLFFOLNPMHP();
				if (LLFLPKCBCOF == AKKNLMLJNLD.CommonExtra)
				{
					nLFFOLNPMHP.MergeFrom(CGAPMPDELHE);
				}
				NJLELAOLJLP.ReadMessage(nLFFOLNPMHP);
				CGAPMPDELHE = nLFFOLNPMHP;
				break;
			}
			case 90u:
			{
				MBOFAAMLEDF mBOFAAMLEDF = new MBOFAAMLEDF();
				if (LLFLPKCBCOF == AKKNLMLJNLD.EquipExtra)
				{
					mBOFAAMLEDF.MergeFrom(NMKNFHAPBBA);
				}
				NJLELAOLJLP.ReadMessage(mBOFAAMLEDF);
				NMKNFHAPBBA = mBOFAAMLEDF;
				break;
			}
			case 98u:
			{
				HEKAMPMHNIM hEKAMPMHNIM = new HEKAMPMHNIM();
				if (LLFLPKCBCOF == AKKNLMLJNLD.WeaponExtra)
				{
					hEKAMPMHNIM.MergeFrom(PEHCALJNMGF);
				}
				NJLELAOLJLP.ReadMessage(hEKAMPMHNIM);
				PEHCALJNMGF = hEKAMPMHNIM;
				break;
			}
			case 106u:
			{
				NHJCFLGKPOG nHJCFLGKPOG = new NHJCFLGKPOG();
				if (LLFLPKCBCOF == AKKNLMLJNLD.WeaponAttachment)
				{
					nHJCFLGKPOG.MergeFrom(ABDIEBIMDKP);
				}
				NJLELAOLJLP.ReadMessage(nHJCFLGKPOG);
				ABDIEBIMDKP = nHJCFLGKPOG;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NJEDNGHNLKB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NJEDNGHNLKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MEGFONCMLPG != 0L)
		{
			MEGFONCMLPG = FAGMGGJEEDO.MEGFONCMLPG;
		}
		if (FAGMGGJEEDO.LPPNHNIELOA != 0)
		{
			LPPNHNIELOA = FAGMGGJEEDO.LPPNHNIELOA;
		}
		if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
		{
			PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
		}
		switch (FAGMGGJEEDO.NKPBLBNDFCH)
		{
		case AKKNLMLJNLD.CommonUseExtra:
			if (NJDLDFPBDAJ == null)
			{
				NJDLDFPBDAJ = new JEHNPJJNCFH();
			}
			NJDLDFPBDAJ.MergeFrom(FAGMGGJEEDO.NJDLDFPBDAJ);
			break;
		case AKKNLMLJNLD.CommonExtra:
			if (CGAPMPDELHE == null)
			{
				CGAPMPDELHE = new NLFFOLNPMHP();
			}
			CGAPMPDELHE.MergeFrom(FAGMGGJEEDO.CGAPMPDELHE);
			break;
		case AKKNLMLJNLD.EquipExtra:
			if (NMKNFHAPBBA == null)
			{
				NMKNFHAPBBA = new MBOFAAMLEDF();
			}
			NMKNFHAPBBA.MergeFrom(FAGMGGJEEDO.NMKNFHAPBBA);
			break;
		case AKKNLMLJNLD.WeaponExtra:
			if (PEHCALJNMGF == null)
			{
				PEHCALJNMGF = new HEKAMPMHNIM();
			}
			PEHCALJNMGF.MergeFrom(FAGMGGJEEDO.PEHCALJNMGF);
			break;
		case AKKNLMLJNLD.WeaponAttachment:
			if (ABDIEBIMDKP == null)
			{
				ABDIEBIMDKP = new NHJCFLGKPOG();
			}
			ABDIEBIMDKP.MergeFrom(FAGMGGJEEDO.ABDIEBIMDKP);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MEGFONCMLPG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MEGFONCMLPG);
		}
		if (LPPNHNIELOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPPNHNIELOA);
		}
		if (PLOJGEPEHHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PLOJGEPEHHL);
		}
		if (LLFLPKCBCOF == AKKNLMLJNLD.CommonUseExtra)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NJDLDFPBDAJ);
		}
		if (LLFLPKCBCOF == AKKNLMLJNLD.CommonExtra)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CGAPMPDELHE);
		}
		if (LLFLPKCBCOF == AKKNLMLJNLD.EquipExtra)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NMKNFHAPBBA);
		}
		if (LLFLPKCBCOF == AKKNLMLJNLD.WeaponExtra)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PEHCALJNMGF);
		}
		if (LLFLPKCBCOF == AKKNLMLJNLD.WeaponAttachment)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ABDIEBIMDKP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NJEDNGHNLKB Clone()
	{
		return new NJEDNGHNLKB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MEGFONCMLPG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(MEGFONCMLPG);
		}
		if (LPPNHNIELOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LPPNHNIELOA);
		}
		if (PLOJGEPEHHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(PLOJGEPEHHL);
		}
		if (LLFLPKCBCOF == AKKNLMLJNLD.CommonUseExtra)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(NJDLDFPBDAJ);
		}
		if (LLFLPKCBCOF == AKKNLMLJNLD.CommonExtra)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(CGAPMPDELHE);
		}
		if (LLFLPKCBCOF == AKKNLMLJNLD.EquipExtra)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(NMKNFHAPBBA);
		}
		if (LLFLPKCBCOF == AKKNLMLJNLD.WeaponExtra)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(PEHCALJNMGF);
		}
		if (LLFLPKCBCOF == AKKNLMLJNLD.WeaponAttachment)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(ABDIEBIMDKP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NJEDNGHNLKB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NJEDNGHNLKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MEGFONCMLPG != FAGMGGJEEDO.MEGFONCMLPG)
		{
			return false;
		}
		if (LPPNHNIELOA != FAGMGGJEEDO.LPPNHNIELOA)
		{
			return false;
		}
		if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
		{
			return false;
		}
		if (!object.Equals(NJDLDFPBDAJ, FAGMGGJEEDO.NJDLDFPBDAJ))
		{
			return false;
		}
		if (!object.Equals(CGAPMPDELHE, FAGMGGJEEDO.CGAPMPDELHE))
		{
			return false;
		}
		if (!object.Equals(NMKNFHAPBBA, FAGMGGJEEDO.NMKNFHAPBBA))
		{
			return false;
		}
		if (!object.Equals(PEHCALJNMGF, FAGMGGJEEDO.PEHCALJNMGF))
		{
			return false;
		}
		if (!object.Equals(ABDIEBIMDKP, FAGMGGJEEDO.ABDIEBIMDKP))
		{
			return false;
		}
		if (NKPBLBNDFCH != FAGMGGJEEDO.NKPBLBNDFCH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NJEDNGHNLKB(NJEDNGHNLKB FAGMGGJEEDO)
		: this()
	{
		MJCDHJFGGIO = FAGMGGJEEDO.MJCDHJFGGIO;
		IJFHMODNJJJ = FAGMGGJEEDO.IJFHMODNJJJ;
		FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
		switch (FAGMGGJEEDO.NKPBLBNDFCH)
		{
		case AKKNLMLJNLD.CommonUseExtra:
			NJDLDFPBDAJ = FAGMGGJEEDO.NJDLDFPBDAJ.Clone();
			break;
		case AKKNLMLJNLD.CommonExtra:
			CGAPMPDELHE = FAGMGGJEEDO.CGAPMPDELHE.Clone();
			break;
		case AKKNLMLJNLD.EquipExtra:
			NMKNFHAPBBA = FAGMGGJEEDO.NMKNFHAPBBA.Clone();
			break;
		case AKKNLMLJNLD.WeaponExtra:
			PEHCALJNMGF = FAGMGGJEEDO.PEHCALJNMGF.Clone();
			break;
		case AKKNLMLJNLD.WeaponAttachment:
			ABDIEBIMDKP = FAGMGGJEEDO.ABDIEBIMDKP.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
