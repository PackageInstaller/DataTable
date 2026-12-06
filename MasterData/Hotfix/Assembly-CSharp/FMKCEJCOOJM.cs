using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DefaultNamespace.Timeline.DarkSpace;
using GF2.Message;
using SkillTimeline;
using UnityEngine;

public abstract class FMKCEJCOOJM : PDGBPOHCJPD
{
	[CompilerGenerated]
	private sealed class CBCKCGANFBO
	{
		public BOKIHGAIAGG skillTimelineInstance;

		internal void KCJKFNJFBEJ()
		{
			Singleton<KOOODOBOGBA>.Instance.ADODIJECHID(FMDHHEJLPML: true);
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KOGKHLGEGIB(1f);
			skillTimelineInstance.EPMGGJIIBHF.Resume();
		}

		public CBCKCGANFBO()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	protected DMPJIOODMKO OFIEADIHNOC;

	protected BOKIHGAIAGG HMHHCMCGGAI;

	public DMPJIOODMKO IEDPHCGHNPO => OFIEADIHNOC;

	public virtual void GFFJIJJOLBK(CriWareVideoMarker PGHDANNMLNB, BOKIHGAIAGG ENHHDNEJIAF)
	{
		CBCKCGANFBO CS_0024_003C_003E8__locals3 = new CBCKCGANFBO();
		CS_0024_003C_003E8__locals3.skillTimelineInstance = ENHHDNEJIAF;
		CS_0024_003C_003E8__locals3.skillTimelineInstance.EPMGGJIIBHF.Pause();
		LMCMNDEGCAB dataById = LKPKEOCIFAI.KFEEGJIEEDO.GetDataById(PGHDANNMLNB.Id);
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KOGKHLGEGIB(0f);
		Singleton<KOOODOBOGBA>.Instance.ADODIJECHID(FMDHHEJLPML: false);
		PBFFJGGCJIH.LLCFHNLCHIG(dataById.LJOKKHADJFE, DMOMGLOICFB.eBattlePath, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.ADODIJECHID(FMDHHEJLPML: true);
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KOGKHLGEGIB(1f);
			CS_0024_003C_003E8__locals3.skillTimelineInstance.EPMGGJIIBHF.Resume();
		}, KDENJOBHODO: true, DOIAAKIFOEE.EKFEFNHELMJ, IJNGEGFKAHO: true, dataById.IIHOOPNILOB / 2);
	}

	public virtual void EOLBEHCADKH(ItemAnimationMarker GKDMIBHGCOH)
	{
		if (OFIEADIHNOC == null)
		{
			return;
		}
		if (GKDMIBHGCOH.SupportMultipleObjectId && GKDMIBHGCOH.MultipleObjectIds != null)
		{
			bool flag = false;
			uint[] multipleObjectIds = GKDMIBHGCOH.MultipleObjectIds;
			foreach (uint kOKKEMABOMA in multipleObjectIds)
			{
				if (OFIEADIHNOC.KNBMPHAHPJA(kOKKEMABOMA, GKDMIBHGCOH.TriggerBuffId))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
		}
		else
		{
			OFIEADIHNOC.MBKJMCHIMMD(GKDMIBHGCOH.ObjectId, GKDMIBHGCOH.TriggerBuffId);
		}
		switch (GKDMIBHGCOH.ParamType)
		{
		case EMNADILLNLD.Trigger:
			OFIEADIHNOC.CIAEDPEJOJI(GKDMIBHGCOH.ParamValueName);
			break;
		case EMNADILLNLD.Bool:
			OFIEADIHNOC.HOFNHGOGACB(GKDMIBHGCOH.ParamValueName, GKDMIBHGCOH.ParamValue == 0);
			break;
		case EMNADILLNLD.Int:
			OFIEADIHNOC.AJCJJBBPHFH(GKDMIBHGCOH.ParamValueName, GKDMIBHGCOH.ParamValue);
			break;
		case EMNADILLNLD.Float:
			OFIEADIHNOC.MGHDDJJGMBG(GKDMIBHGCOH.ParamValueName, (float)GKDMIBHGCOH.ParamValue * 0.001f);
			break;
		}
	}

	public virtual void MBKJGIMFPED(int EKBHLHACOJD, GDEKFHEBPLB DMLAAAJAFLL)
	{
	}

	public virtual void FANEMAJKDGD(NIAEJFHAPLL MEEEPLDGHBJ)
	{
	}

	public virtual void KEGNMDBEALA(int EKBHLHACOJD, Vector3 DHGMFPJDFNG, GDEKFHEBPLB DMLAAAJAFLL)
	{
	}

	public virtual void KBBFNBBGOFC(float HKBKMKOIBMD, float HIAHDOHAHNB, GDEKFHEBPLB DMLAAAJAFLL)
	{
	}

	public virtual void FAGHHFMMNLH(BOKIHGAIAGG OODGHJHLMFL)
	{
		HMHHCMCGGAI = OODGHJHLMFL;
	}

	public virtual void LKOLLIOIEBI(double KHKEMDLALPD, GDEKFHEBPLB DMLAAAJAFLL)
	{
	}

	public virtual void NILJBAPIIHD(GDEKFHEBPLB DMLAAAJAFLL, uint JECCPCFEEHF)
	{
	}

	public abstract string CAGEDEEIJKO(IReadOnlyList<int> EKBAFBDLKFM, string IAAHBOJGJKI, GDEKFHEBPLB OODGHJHLMFL);

	public void EEGOKGIGJPJ(DMPJIOODMKO DMIDFGHKLDL)
	{
		OFIEADIHNOC = DMIDFGHKLDL;
	}

	protected void DEMOGNCILEI(PBFHMIAFLMF KFLOCINDAAA, string JKHGACPNEMP = null, string ELNHEKLHDIE = null)
	{
		if (KFLOCINDAAA != null)
		{
			switch (KFLOCINDAAA.NLCEOGLCJCH)
			{
			case GOOHDNDEOJK.BattleEffect:
				CGBMGEDJEOK.COPHHBFHPJM(KFLOCINDAAA.OALBLBHCHJH, null, null, JKHGACPNEMP, ELNHEKLHDIE);
				break;
			case GOOHDNDEOJK.CharacterVoice:
				CGBMGEDJEOK.BDMJNEDNEBM(KFLOCINDAAA.OALBLBHCHJH);
				break;
			case GOOHDNDEOJK.BattleCharacterEffect:
			case GOOHDNDEOJK.AVGCharacterVoice:
			case GOOHDNDEOJK.EnvironmentVoice:
				break;
			}
		}
	}

	public virtual void LHFMGIIJMGG(BOKIHGAIAGG BJNGHCLFJAL)
	{
	}

	public virtual void MKMDECHECKM(AnimationMarker GKDMIBHGCOH)
	{
		MKMDECHECKM((NLGGKAOFFKF)GKDMIBHGCOH);
	}

	public virtual int LDDEOKJLFDL(IReadOnlyList<long> FCCLKAPJDNH, GDEKFHEBPLB OODGHJHLMFL, out IList<FOLIEOFGDCF> LAOCNDJGLHF, out IList<string> DPNDBEBCAGB)
	{
		LAOCNDJGLHF = Array.Empty<FOLIEOFGDCF>();
		DPNDBEBCAGB = Array.Empty<string>();
		return 0;
	}

	public abstract NCNLJOAEJGK EFNOKNLJFLE(uint ADGAEJOCILH);

	public virtual bool GPKHBCJMCAF(GDEKFHEBPLB DMLAAAJAFLL, BuffTierCondition FJPEDDJOIPP, IKCHAJCEOOO IEELGIJIDAL)
	{
		return true;
	}

	public virtual void FDHKFCHKKOP(NIAEJFHAPLL MEEEPLDGHBJ)
	{
	}

	public virtual void MKMDECHECKM(NLGGKAOFFKF OHONBAIHFMB)
	{
		if (OHONBAIHFMB.FMJENMEEFGB == JGGOAAGLHKF.VolleySummon)
		{
			LBHOMIAKEJH(OHONBAIHFMB);
		}
		else if (OFIEADIHNOC != null)
		{
			switch (OHONBAIHFMB.FMJENMEEFGB)
			{
			case JGGOAAGLHKF.MultiPartBody:
				OFIEADIHNOC.BNODPPLBPMA(OHONBAIHFMB.LPACAMICJDF);
				break;
			default:
				OFIEADIHNOC.BNODPPLBPMA(0u);
				break;
			case JGGOAAGLHKF.Maker:
				break;
			}
			switch (OHONBAIHFMB.FBIKCBDJEKD)
			{
			case EMNADILLNLD.Trigger:
				OFIEADIHNOC.CIAEDPEJOJI(OHONBAIHFMB.HPDKAKJJMEP);
				break;
			case EMNADILLNLD.Bool:
				OFIEADIHNOC.HOFNHGOGACB(OHONBAIHFMB.HPDKAKJJMEP, OHONBAIHFMB.DPMJIECPAEF == 0);
				break;
			case EMNADILLNLD.Int:
				OFIEADIHNOC.AJCJJBBPHFH(OHONBAIHFMB.HPDKAKJJMEP, OHONBAIHFMB.DPMJIECPAEF);
				break;
			case EMNADILLNLD.Float:
				OFIEADIHNOC.MGHDDJJGMBG(OHONBAIHFMB.HPDKAKJJMEP, (float)OHONBAIHFMB.DPMJIECPAEF * 0.001f);
				break;
			}
		}
	}

	public virtual void CLFEDKLDAMH(GDEKFHEBPLB DMLAAAJAFLL, PJMGLJMCBAL DPGPDCIMDHA)
	{
	}

	public virtual void MFDCIMFFAME(double LMPKNNDBFFF, float PHLIBECGKMO)
	{
	}

	public virtual void KBKLCBBMLFE(GDEKFHEBPLB MEDPCNCAIFM)
	{
	}

	public virtual void MPPDGCCHJLM(int EKBHLHACOJD, GDEKFHEBPLB DMLAAAJAFLL)
	{
	}

	public virtual void ADNLJCJMPBK(GDEKFHEBPLB DMLAAAJAFLL, EKBOFEGGCDN APBCDMENDDD)
	{
	}

	public virtual void MEPKOMLMABF(GDEKFHEBPLB DMLAAAJAFLL, long FGPMAENBCIF)
	{
	}

	public virtual void EDEHFJHNFAJ(EKMJIGDKJOE OBLLEGMKPOF, BOKIHGAIAGG BJNGHCLFJAL, bool GPNOLHAILDI = false, bool PGMEGOBINBD = false, float NLEPJEHDPIN = -1f)
	{
	}

	public virtual void GMCLLBHDDGA(GDEKFHEBPLB OODGHJHLMFL)
	{
	}

	public virtual void DMGHADCHOND(AudioMarker ALIJNCEDFFP, GDEKFHEBPLB OODGHJHLMFL)
	{
		if (ALIJNCEDFFP.AudioId != 0)
		{
			PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(ALIJNCEDFFP.AudioId);
			if (dataById != null)
			{
				DEMOGNCILEI(dataById);
			}
		}
		if (ALIJNCEDFFP.RandomAudio.Length != 0)
		{
			int num = UnityEngine.Random.Range(0, ALIJNCEDFFP.RandomAudio.Length);
			DEMOGNCILEI(LKPKEOCIFAI.KFHLCPMNANK.GetDataById(ALIJNCEDFFP.RandomAudio[num].AudioId));
		}
	}

	public virtual void OMOEGAMLLHN(bool ECACABAAFDJ)
	{
	}

	public virtual void GDLHIDCJDCN(HurtInfo LKFLBPMPOEH, LKPBLGBPFFJ LMHECDBDFIA, GDEKFHEBPLB OODGHJHLMFL, bool OEELKNCHMBJ, bool AOHDCNFNILO = false, bool FLFPDHKONLK = false)
	{
	}

	public virtual void GLCLLFJKKEH(GDEKFHEBPLB DMLAAAJAFLL, PJMGLJMCBAL DPGPDCIMDHA)
	{
	}

	public virtual void CFPBJLJNFIJ(GDEKFHEBPLB DMLAAAJAFLL, TierBuffMarker GKDMIBHGCOH)
	{
	}

	public abstract void GCOIBHGFMOC();

	protected FMKCEJCOOJM()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public virtual void LEMKFBEIBAI()
	{
	}

	public virtual void BDDLAOHEOEC(GDEKFHEBPLB MEDPCNCAIFM)
	{
	}

	public virtual void JLCPGLLGKOJ(BOKIHGAIAGG BJNGHCLFJAL)
	{
	}

	public virtual void OEONAJFANMG(DelaySkillMarker PJIFHJNKMCP)
	{
	}

	public virtual void DLPNOBMCNHA(CameraLoadMarker EMKFBOOEKPJ)
	{
	}

	public virtual void DMFIFPFHKCF(LocationMarker.CNEDNKMEINL MKLONOLKPDB, GDEKFHEBPLB DMLAAAJAFLL)
	{
	}

	public virtual void JEOFAEMDEHA(MHBCEFDFAKJ OEHBJHOIKDN)
	{
	}

	public virtual void ADHCODHJCLF(GDEKFHEBPLB OODGHJHLMFL)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101190u, false, OODGHJHLMFL.HDNOFLPMLOE.GPNEDNDNELJ);
	}

	public virtual void PBABPKDMMDF(BOKIHGAIAGG BJNGHCLFJAL)
	{
	}

	public virtual void FBNNLJAGOHF(DzAnimEventMarkerBase GKDMIBHGCOH)
	{
	}

	private void LBHOMIAKEJH(NLGGKAOFFKF OHONBAIHFMB)
	{
		DFGCIEMFOOG dFGCIEMFOOG = DynamicSkillEffectRoute.KLAPECIODPM(HMHHCMCGGAI?.HMCIPCHCCCH)?.JILALONNJLE?.PPLFOJFOEFD;
		if (dFGCIEMFOOG != null)
		{
			switch (OHONBAIHFMB.FBIKCBDJEKD)
			{
			case EMNADILLNLD.Trigger:
				dFGCIEMFOOG.CIAEDPEJOJI(OHONBAIHFMB.HPDKAKJJMEP);
				break;
			case EMNADILLNLD.Bool:
				dFGCIEMFOOG.HOFNHGOGACB(OHONBAIHFMB.HPDKAKJJMEP, OHONBAIHFMB.DPMJIECPAEF == 0);
				break;
			case EMNADILLNLD.Int:
				dFGCIEMFOOG.AJCJJBBPHFH(OHONBAIHFMB.HPDKAKJJMEP, OHONBAIHFMB.DPMJIECPAEF);
				break;
			case EMNADILLNLD.Float:
				dFGCIEMFOOG.MGHDDJJGMBG(OHONBAIHFMB.HPDKAKJJMEP, (float)OHONBAIHFMB.DPMJIECPAEF * 0.001f);
				break;
			}
		}
	}
}
