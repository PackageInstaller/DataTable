using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ICFBLAMFIDD : IMessage<ICFBLAMFIDD>, IMessage, IEquatable<ICFBLAMFIDD>, IDeepCloneable<ICFBLAMFIDD>, IBufferMessage, DJNHOCIIBMF
{
	public enum KFCIHNCMGOP
	{
		None = 0,
		Gun = 2,
		Chip = 3,
		Precious = 4,
		Buff = 5,
		RefreshGun = 6,
		RefreshChip = 7,
		RefreshPrecious = 8,
		RefreshBuff = 9,
		GiveUp = 10,
		GunUpgrade = 11,
		ExtraEvent = 12,
		BattleOpen = 13
	}

	private static readonly MessageParser<ICFBLAMFIDD> MMNJJHHIGGP = new MessageParser<ICFBLAMFIDD>(() => new ICFBLAMFIDD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EBPKCGOHPKD = 1;

	private uint ADIGBNCLOPB;

	public const int IJCMNFHNIKP = 2;

	public const int IEFOCOABIPB = 3;

	public const int BEDLFONJJDG = 4;

	public const int AFDLJKJACPF = 5;

	public const int HNBGFPPIKIM = 6;

	public const int NGIJLCCNEOE = 7;

	public const int BPHBELGCLKC = 8;

	public const int HMHDGNMBNBI = 9;

	public const int BIHMIDCIFJF = 10;

	public const int GDONJELHAMG = 11;

	public const int KPJOEGPJEEI = 12;

	public const int GINKAJMJGMK = 13;

	private object OHFEHAPNGJM;

	private KFCIHNCMGOP CLNMPJFHLOM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ICFBLAMFIDD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(40);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOBKBGLJFOB.GAGJJIHPMCP.HMFFGAECPOI AFALBEJNOGK
	{
		get
		{
			if (CLNMPJFHLOM != KFCIHNCMGOP.Gun)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.HMFFGAECPOI)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? KFCIHNCMGOP.Gun : KFCIHNCMGOP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOBKBGLJFOB.GAGJJIHPMCP.BJAAHNBMOJC ONOMAMFCGBM
	{
		get
		{
			if (CLNMPJFHLOM != KFCIHNCMGOP.Chip)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.BJAAHNBMOJC)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? KFCIHNCMGOP.Chip : KFCIHNCMGOP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOBKBGLJFOB.GAGJJIHPMCP.MBIOCEBIGBH GDGDELMJCPI
	{
		get
		{
			if (CLNMPJFHLOM != KFCIHNCMGOP.Precious)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.MBIOCEBIGBH)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? KFCIHNCMGOP.Precious : KFCIHNCMGOP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOBKBGLJFOB.GAGJJIHPMCP.GOCNCDEABJE JECALPKCGAH
	{
		get
		{
			if (CLNMPJFHLOM != KFCIHNCMGOP.Buff)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.GOCNCDEABJE)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? KFCIHNCMGOP.Buff : KFCIHNCMGOP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOBKBGLJFOB.GAGJJIHPMCP.COPMMIODFJG MCEBGBJIFBL
	{
		get
		{
			if (CLNMPJFHLOM != KFCIHNCMGOP.RefreshGun)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.COPMMIODFJG)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? KFCIHNCMGOP.RefreshGun : KFCIHNCMGOP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOBKBGLJFOB.GAGJJIHPMCP.CPKBHIKOAPC LJJAMPKNGDD
	{
		get
		{
			if (CLNMPJFHLOM != KFCIHNCMGOP.RefreshChip)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.CPKBHIKOAPC)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? KFCIHNCMGOP.RefreshChip : KFCIHNCMGOP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOBKBGLJFOB.GAGJJIHPMCP.ABPJLMEHBAH DCNKFLPNJOG
	{
		get
		{
			if (CLNMPJFHLOM != KFCIHNCMGOP.RefreshPrecious)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.ABPJLMEHBAH)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? KFCIHNCMGOP.RefreshPrecious : KFCIHNCMGOP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOBKBGLJFOB.GAGJJIHPMCP.AFONMEEMNKI CCDHPLPGNNC
	{
		get
		{
			if (CLNMPJFHLOM != KFCIHNCMGOP.RefreshBuff)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.AFONMEEMNKI)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? KFCIHNCMGOP.RefreshBuff : KFCIHNCMGOP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOBKBGLJFOB.GAGJJIHPMCP.IAJJHPMEAKJ OHENKKNONHP
	{
		get
		{
			if (CLNMPJFHLOM != KFCIHNCMGOP.GiveUp)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.IAJJHPMEAKJ)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? KFCIHNCMGOP.GiveUp : KFCIHNCMGOP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOBKBGLJFOB.GAGJJIHPMCP.COFIIEGBFFL FGDCPBFFMDC
	{
		get
		{
			if (CLNMPJFHLOM != KFCIHNCMGOP.GunUpgrade)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.COFIIEGBFFL)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? KFCIHNCMGOP.GunUpgrade : KFCIHNCMGOP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOBKBGLJFOB.GAGJJIHPMCP.DIIFEELDHCG PKCHJADNMAK
	{
		get
		{
			if (CLNMPJFHLOM != KFCIHNCMGOP.ExtraEvent)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.DIIFEELDHCG)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? KFCIHNCMGOP.ExtraEvent : KFCIHNCMGOP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOBKBGLJFOB.GAGJJIHPMCP.MMEPBGPCEBI GCEJDINPGHH
	{
		get
		{
			if (CLNMPJFHLOM != KFCIHNCMGOP.BattleOpen)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.MMEPBGPCEBI)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? KFCIHNCMGOP.BattleOpen : KFCIHNCMGOP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFCIHNCMGOP OPDOCCMGEPB => CLNMPJFHLOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICFBLAMFIDD Clone()
	{
		return new ICFBLAMFIDD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.Gun)
		{
			num ^= AFALBEJNOGK.GetHashCode();
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.Chip)
		{
			num ^= ONOMAMFCGBM.GetHashCode();
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.Precious)
		{
			num ^= GDGDELMJCPI.GetHashCode();
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.Buff)
		{
			num ^= JECALPKCGAH.GetHashCode();
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.RefreshGun)
		{
			num ^= MCEBGBJIFBL.GetHashCode();
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.RefreshChip)
		{
			num ^= LJJAMPKNGDD.GetHashCode();
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.RefreshPrecious)
		{
			num ^= DCNKFLPNJOG.GetHashCode();
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.RefreshBuff)
		{
			num ^= CCDHPLPGNNC.GetHashCode();
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.GiveUp)
		{
			num ^= OHENKKNONHP.GetHashCode();
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.GunUpgrade)
		{
			num ^= FGDCPBFFMDC.GetHashCode();
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.ExtraEvent)
		{
			num ^= PKCHJADNMAK.GetHashCode();
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.BattleOpen)
		{
			num ^= GCEJDINPGHH.GetHashCode();
		}
		num ^= (int)CLNMPJFHLOM;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ICFBLAMFIDD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (!object.Equals(AFALBEJNOGK, FAGMGGJEEDO.AFALBEJNOGK))
		{
			return false;
		}
		if (!object.Equals(ONOMAMFCGBM, FAGMGGJEEDO.ONOMAMFCGBM))
		{
			return false;
		}
		if (!object.Equals(GDGDELMJCPI, FAGMGGJEEDO.GDGDELMJCPI))
		{
			return false;
		}
		if (!object.Equals(JECALPKCGAH, FAGMGGJEEDO.JECALPKCGAH))
		{
			return false;
		}
		if (!object.Equals(MCEBGBJIFBL, FAGMGGJEEDO.MCEBGBJIFBL))
		{
			return false;
		}
		if (!object.Equals(LJJAMPKNGDD, FAGMGGJEEDO.LJJAMPKNGDD))
		{
			return false;
		}
		if (!object.Equals(DCNKFLPNJOG, FAGMGGJEEDO.DCNKFLPNJOG))
		{
			return false;
		}
		if (!object.Equals(CCDHPLPGNNC, FAGMGGJEEDO.CCDHPLPGNNC))
		{
			return false;
		}
		if (!object.Equals(OHENKKNONHP, FAGMGGJEEDO.OHENKKNONHP))
		{
			return false;
		}
		if (!object.Equals(FGDCPBFFMDC, FAGMGGJEEDO.FGDCPBFFMDC))
		{
			return false;
		}
		if (!object.Equals(PKCHJADNMAK, FAGMGGJEEDO.PKCHJADNMAK))
		{
			return false;
		}
		if (!object.Equals(GCEJDINPGHH, FAGMGGJEEDO.GCEJDINPGHH))
		{
			return false;
		}
		if (OPDOCCMGEPB != FAGMGGJEEDO.OPDOCCMGEPB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.Gun)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(AFALBEJNOGK);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.Chip)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(ONOMAMFCGBM);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.Precious)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(GDGDELMJCPI);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.Buff)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(JECALPKCGAH);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.RefreshGun)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(MCEBGBJIFBL);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.RefreshChip)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(LJJAMPKNGDD);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.RefreshPrecious)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(DCNKFLPNJOG);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.RefreshBuff)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(CCDHPLPGNNC);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.GiveUp)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(OHENKKNONHP);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.GunUpgrade)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(FGDCPBFFMDC);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.ExtraEvent)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(PKCHJADNMAK);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.BattleOpen)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(GCEJDINPGHH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void LPPKEJLDFIF()
	{
		CLNMPJFHLOM = KFCIHNCMGOP.None;
		OHFEHAPNGJM = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICFBLAMFIDD(ICFBLAMFIDD FAGMGGJEEDO)
		: this()
	{
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		switch (FAGMGGJEEDO.OPDOCCMGEPB)
		{
		case KFCIHNCMGOP.Gun:
			AFALBEJNOGK = FAGMGGJEEDO.AFALBEJNOGK.Clone();
			break;
		case KFCIHNCMGOP.Chip:
			ONOMAMFCGBM = FAGMGGJEEDO.ONOMAMFCGBM.Clone();
			break;
		case KFCIHNCMGOP.Precious:
			GDGDELMJCPI = FAGMGGJEEDO.GDGDELMJCPI.Clone();
			break;
		case KFCIHNCMGOP.Buff:
			JECALPKCGAH = FAGMGGJEEDO.JECALPKCGAH.Clone();
			break;
		case KFCIHNCMGOP.RefreshGun:
			MCEBGBJIFBL = FAGMGGJEEDO.MCEBGBJIFBL.Clone();
			break;
		case KFCIHNCMGOP.RefreshChip:
			LJJAMPKNGDD = FAGMGGJEEDO.LJJAMPKNGDD.Clone();
			break;
		case KFCIHNCMGOP.RefreshPrecious:
			DCNKFLPNJOG = FAGMGGJEEDO.DCNKFLPNJOG.Clone();
			break;
		case KFCIHNCMGOP.RefreshBuff:
			CCDHPLPGNNC = FAGMGGJEEDO.CCDHPLPGNNC.Clone();
			break;
		case KFCIHNCMGOP.GiveUp:
			OHENKKNONHP = FAGMGGJEEDO.OHENKKNONHP.Clone();
			break;
		case KFCIHNCMGOP.GunUpgrade:
			FGDCPBFFMDC = FAGMGGJEEDO.FGDCPBFFMDC.Clone();
			break;
		case KFCIHNCMGOP.ExtraEvent:
			PKCHJADNMAK = FAGMGGJEEDO.PKCHJADNMAK.Clone();
			break;
		case KFCIHNCMGOP.BattleOpen:
			GCEJDINPGHH = FAGMGGJEEDO.GCEJDINPGHH.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.Gun)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AFALBEJNOGK);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.Chip)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ONOMAMFCGBM);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.Precious)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GDGDELMJCPI);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.Buff)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JECALPKCGAH);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.RefreshGun)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MCEBGBJIFBL);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.RefreshChip)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LJJAMPKNGDD);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.RefreshPrecious)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DCNKFLPNJOG);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.RefreshBuff)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CCDHPLPGNNC);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.GiveUp)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OHENKKNONHP);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.GunUpgrade)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FGDCPBFFMDC);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.ExtraEvent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PKCHJADNMAK);
		}
		if (CLNMPJFHLOM == KFCIHNCMGOP.BattleOpen)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GCEJDINPGHH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ICFBLAMFIDD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PFINJNBFBFG != 0)
		{
			PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
		}
		switch (FAGMGGJEEDO.OPDOCCMGEPB)
		{
		case KFCIHNCMGOP.Gun:
			if (AFALBEJNOGK == null)
			{
				AFALBEJNOGK = new AOBKBGLJFOB.GAGJJIHPMCP.HMFFGAECPOI();
			}
			AFALBEJNOGK.MergeFrom(FAGMGGJEEDO.AFALBEJNOGK);
			break;
		case KFCIHNCMGOP.Chip:
			if (ONOMAMFCGBM == null)
			{
				ONOMAMFCGBM = new AOBKBGLJFOB.GAGJJIHPMCP.BJAAHNBMOJC();
			}
			ONOMAMFCGBM.MergeFrom(FAGMGGJEEDO.ONOMAMFCGBM);
			break;
		case KFCIHNCMGOP.Precious:
			if (GDGDELMJCPI == null)
			{
				GDGDELMJCPI = new AOBKBGLJFOB.GAGJJIHPMCP.MBIOCEBIGBH();
			}
			GDGDELMJCPI.MergeFrom(FAGMGGJEEDO.GDGDELMJCPI);
			break;
		case KFCIHNCMGOP.Buff:
			if (JECALPKCGAH == null)
			{
				JECALPKCGAH = new AOBKBGLJFOB.GAGJJIHPMCP.GOCNCDEABJE();
			}
			JECALPKCGAH.MergeFrom(FAGMGGJEEDO.JECALPKCGAH);
			break;
		case KFCIHNCMGOP.RefreshGun:
			if (MCEBGBJIFBL == null)
			{
				MCEBGBJIFBL = new AOBKBGLJFOB.GAGJJIHPMCP.COPMMIODFJG();
			}
			MCEBGBJIFBL.MergeFrom(FAGMGGJEEDO.MCEBGBJIFBL);
			break;
		case KFCIHNCMGOP.RefreshChip:
			if (LJJAMPKNGDD == null)
			{
				LJJAMPKNGDD = new AOBKBGLJFOB.GAGJJIHPMCP.CPKBHIKOAPC();
			}
			LJJAMPKNGDD.MergeFrom(FAGMGGJEEDO.LJJAMPKNGDD);
			break;
		case KFCIHNCMGOP.RefreshPrecious:
			if (DCNKFLPNJOG == null)
			{
				DCNKFLPNJOG = new AOBKBGLJFOB.GAGJJIHPMCP.ABPJLMEHBAH();
			}
			DCNKFLPNJOG.MergeFrom(FAGMGGJEEDO.DCNKFLPNJOG);
			break;
		case KFCIHNCMGOP.RefreshBuff:
			if (CCDHPLPGNNC == null)
			{
				CCDHPLPGNNC = new AOBKBGLJFOB.GAGJJIHPMCP.AFONMEEMNKI();
			}
			CCDHPLPGNNC.MergeFrom(FAGMGGJEEDO.CCDHPLPGNNC);
			break;
		case KFCIHNCMGOP.GiveUp:
			if (OHENKKNONHP == null)
			{
				OHENKKNONHP = new AOBKBGLJFOB.GAGJJIHPMCP.IAJJHPMEAKJ();
			}
			OHENKKNONHP.MergeFrom(FAGMGGJEEDO.OHENKKNONHP);
			break;
		case KFCIHNCMGOP.GunUpgrade:
			if (FGDCPBFFMDC == null)
			{
				FGDCPBFFMDC = new AOBKBGLJFOB.GAGJJIHPMCP.COFIIEGBFFL();
			}
			FGDCPBFFMDC.MergeFrom(FAGMGGJEEDO.FGDCPBFFMDC);
			break;
		case KFCIHNCMGOP.ExtraEvent:
			if (PKCHJADNMAK == null)
			{
				PKCHJADNMAK = new AOBKBGLJFOB.GAGJJIHPMCP.DIIFEELDHCG();
			}
			PKCHJADNMAK.MergeFrom(FAGMGGJEEDO.PKCHJADNMAK);
			break;
		case KFCIHNCMGOP.BattleOpen:
			if (GCEJDINPGHH == null)
			{
				GCEJDINPGHH = new AOBKBGLJFOB.GAGJJIHPMCP.MMEPBGPCEBI();
			}
			GCEJDINPGHH.MergeFrom(FAGMGGJEEDO.GCEJDINPGHH);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.HMFFGAECPOI hMFFGAECPOI = new AOBKBGLJFOB.GAGJJIHPMCP.HMFFGAECPOI();
				if (CLNMPJFHLOM == KFCIHNCMGOP.Gun)
				{
					hMFFGAECPOI.MergeFrom(AFALBEJNOGK);
				}
				NJLELAOLJLP.ReadMessage(hMFFGAECPOI);
				AFALBEJNOGK = hMFFGAECPOI;
				break;
			}
			case 26u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.BJAAHNBMOJC bJAAHNBMOJC = new AOBKBGLJFOB.GAGJJIHPMCP.BJAAHNBMOJC();
				if (CLNMPJFHLOM == KFCIHNCMGOP.Chip)
				{
					bJAAHNBMOJC.MergeFrom(ONOMAMFCGBM);
				}
				NJLELAOLJLP.ReadMessage(bJAAHNBMOJC);
				ONOMAMFCGBM = bJAAHNBMOJC;
				break;
			}
			case 34u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.MBIOCEBIGBH mBIOCEBIGBH = new AOBKBGLJFOB.GAGJJIHPMCP.MBIOCEBIGBH();
				if (CLNMPJFHLOM == KFCIHNCMGOP.Precious)
				{
					mBIOCEBIGBH.MergeFrom(GDGDELMJCPI);
				}
				NJLELAOLJLP.ReadMessage(mBIOCEBIGBH);
				GDGDELMJCPI = mBIOCEBIGBH;
				break;
			}
			case 42u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.GOCNCDEABJE gOCNCDEABJE = new AOBKBGLJFOB.GAGJJIHPMCP.GOCNCDEABJE();
				if (CLNMPJFHLOM == KFCIHNCMGOP.Buff)
				{
					gOCNCDEABJE.MergeFrom(JECALPKCGAH);
				}
				NJLELAOLJLP.ReadMessage(gOCNCDEABJE);
				JECALPKCGAH = gOCNCDEABJE;
				break;
			}
			case 50u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.COPMMIODFJG cOPMMIODFJG = new AOBKBGLJFOB.GAGJJIHPMCP.COPMMIODFJG();
				if (CLNMPJFHLOM == KFCIHNCMGOP.RefreshGun)
				{
					cOPMMIODFJG.MergeFrom(MCEBGBJIFBL);
				}
				NJLELAOLJLP.ReadMessage(cOPMMIODFJG);
				MCEBGBJIFBL = cOPMMIODFJG;
				break;
			}
			case 58u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.CPKBHIKOAPC cPKBHIKOAPC = new AOBKBGLJFOB.GAGJJIHPMCP.CPKBHIKOAPC();
				if (CLNMPJFHLOM == KFCIHNCMGOP.RefreshChip)
				{
					cPKBHIKOAPC.MergeFrom(LJJAMPKNGDD);
				}
				NJLELAOLJLP.ReadMessage(cPKBHIKOAPC);
				LJJAMPKNGDD = cPKBHIKOAPC;
				break;
			}
			case 66u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.ABPJLMEHBAH aBPJLMEHBAH = new AOBKBGLJFOB.GAGJJIHPMCP.ABPJLMEHBAH();
				if (CLNMPJFHLOM == KFCIHNCMGOP.RefreshPrecious)
				{
					aBPJLMEHBAH.MergeFrom(DCNKFLPNJOG);
				}
				NJLELAOLJLP.ReadMessage(aBPJLMEHBAH);
				DCNKFLPNJOG = aBPJLMEHBAH;
				break;
			}
			case 74u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.AFONMEEMNKI aFONMEEMNKI = new AOBKBGLJFOB.GAGJJIHPMCP.AFONMEEMNKI();
				if (CLNMPJFHLOM == KFCIHNCMGOP.RefreshBuff)
				{
					aFONMEEMNKI.MergeFrom(CCDHPLPGNNC);
				}
				NJLELAOLJLP.ReadMessage(aFONMEEMNKI);
				CCDHPLPGNNC = aFONMEEMNKI;
				break;
			}
			case 82u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.IAJJHPMEAKJ iAJJHPMEAKJ = new AOBKBGLJFOB.GAGJJIHPMCP.IAJJHPMEAKJ();
				if (CLNMPJFHLOM == KFCIHNCMGOP.GiveUp)
				{
					iAJJHPMEAKJ.MergeFrom(OHENKKNONHP);
				}
				NJLELAOLJLP.ReadMessage(iAJJHPMEAKJ);
				OHENKKNONHP = iAJJHPMEAKJ;
				break;
			}
			case 90u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.COFIIEGBFFL cOFIIEGBFFL = new AOBKBGLJFOB.GAGJJIHPMCP.COFIIEGBFFL();
				if (CLNMPJFHLOM == KFCIHNCMGOP.GunUpgrade)
				{
					cOFIIEGBFFL.MergeFrom(FGDCPBFFMDC);
				}
				NJLELAOLJLP.ReadMessage(cOFIIEGBFFL);
				FGDCPBFFMDC = cOFIIEGBFFL;
				break;
			}
			case 98u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.DIIFEELDHCG dIIFEELDHCG = new AOBKBGLJFOB.GAGJJIHPMCP.DIIFEELDHCG();
				if (CLNMPJFHLOM == KFCIHNCMGOP.ExtraEvent)
				{
					dIIFEELDHCG.MergeFrom(PKCHJADNMAK);
				}
				NJLELAOLJLP.ReadMessage(dIIFEELDHCG);
				PKCHJADNMAK = dIIFEELDHCG;
				break;
			}
			case 106u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.MMEPBGPCEBI mMEPBGPCEBI = new AOBKBGLJFOB.GAGJJIHPMCP.MMEPBGPCEBI();
				if (CLNMPJFHLOM == KFCIHNCMGOP.BattleOpen)
				{
					mMEPBGPCEBI.MergeFrom(GCEJDINPGHH);
				}
				NJLELAOLJLP.ReadMessage(mMEPBGPCEBI);
				GCEJDINPGHH = mMEPBGPCEBI;
				break;
			}
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 24108u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICFBLAMFIDD()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ICFBLAMFIDD);
	}
}
