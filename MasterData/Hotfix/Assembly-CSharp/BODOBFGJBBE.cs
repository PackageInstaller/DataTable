using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BODOBFGJBBE
{
	[CompilerGenerated]
	private sealed class AANPLMFGCIN
	{
		public BODOBFGJBBE _003C_003E4__this;

		public uint questId;

		public KeyValuePair<uint, uint> cost;

		public INLKJLMALAA task;

		internal void BIIIFDNKFFI()
		{
			DFBAKNLLCIK CS_0024_003C_003E8__locals9 = new DFBAKNLLCIK();
			CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1 = this;
			if (_003C_003E4__this.IIOABMACGMK == null || _003C_003E4__this.OGMDBINHMJD)
			{
				return;
			}
			if (!Singleton<MHJIIPMGNOD>.Instance.LLPAOHPIEGN(questId, out var HJIEKEMOAPE) || !HJIEKEMOAPE.Equals(cost))
			{
				_003C_003E4__this.OOBMAFNFHCM();
			}
			else if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(cost.Key, 0L) < cost.Value)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(597080));
			}
			else
			{
				if (!_003C_003E4__this.CEGFPILBFGD(task))
				{
					return;
				}
				CS_0024_003C_003E8__locals9.bonusWeaponId = 0u;
				foreach (KeyValuePair<uint, uint> item in task.CDIPBPPNEAA)
				{
					if (item.Value != 0)
					{
						OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item.Key, ignoreEmpty: true);
						if (dataById != null && dataById.NLCEOGLCJCH == 323)
						{
							CS_0024_003C_003E8__locals9.bonusWeaponId = item.Key;
							break;
						}
					}
				}
				_003C_003E4__this.OGMDBINHMJD = true;
				Singleton<MHJIIPMGNOD>.Instance.LMGJCOBOKPB(questId, (int errorCode) =>
				{
					EKPCPPCEINA CS_0024_003C_003E8__locals14 = new EKPCPPCEINA();
					CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals2 = CS_0024_003C_003E8__locals9;
					if (errorCode != -1000001)
					{
						CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.OGMDBINHMJD = false;
					}
					else
					{
						CS_0024_003C_003E8__locals14.actualDrops = Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ().Clone();
						Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
						Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkovSeason, CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.questId, (int code) =>
						{
							CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.OGMDBINHMJD = false;
							if (code == -1000001)
							{
								CS_0024_003C_003E8__locals14.actualDrops.Add(Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ().Clone());
							}
							PBAGCMJFFDJ pBAGCMJFFDJ = new PBAGCMJFFDJ(() =>
							{
								LNGELBAOJON(CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals2.bonusWeaponId);
							}, CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.OOBMAFNFHCM)
							{
								NBGJBKAKGMN = new List<CPCHHGOFGPK.DFADGOHHMJC>(),
								AIHNOHMJAKL = new List<PGCEMCDNEJI>()
							};
							pBAGCMJFFDJ.CEKCHDFLCKG(CS_0024_003C_003E8__locals14.actualDrops);
							Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(pBAGCMJFFDJ);
						});
					}
				});
			}
		}

		public AANPLMFGCIN()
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

	[CompilerGenerated]
	private sealed class DFBAKNLLCIK
	{
		public uint bonusWeaponId;

		public AANPLMFGCIN CS_0024_003C_003E8__locals1;

		public Action _003C_003E9__3;

		internal void MFMGBHJCELI(int errorCode)
		{
			EKPCPPCEINA CS_0024_003C_003E8__locals7 = new EKPCPPCEINA();
			CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals2 = this;
			if (errorCode != -1000001)
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.OGMDBINHMJD = false;
				return;
			}
			CS_0024_003C_003E8__locals7.actualDrops = Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ().Clone();
			Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
			Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkovSeason, CS_0024_003C_003E8__locals1.questId, (int code) =>
			{
				CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.OGMDBINHMJD = false;
				if (code == -1000001)
				{
					CS_0024_003C_003E8__locals7.actualDrops.Add(Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ().Clone());
				}
				PBAGCMJFFDJ pBAGCMJFFDJ = new PBAGCMJFFDJ(() =>
				{
					LNGELBAOJON(CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals2.bonusWeaponId);
				}, CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.OOBMAFNFHCM)
				{
					NBGJBKAKGMN = new List<CPCHHGOFGPK.DFADGOHHMJC>(),
					AIHNOHMJAKL = new List<PGCEMCDNEJI>()
				};
				pBAGCMJFFDJ.CEKCHDFLCKG(CS_0024_003C_003E8__locals7.actualDrops);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(pBAGCMJFFDJ);
			});
		}

		public DFBAKNLLCIK()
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

		internal void DOGCEODKEDM()
		{
			LNGELBAOJON(bonusWeaponId);
		}
	}

	[CompilerGenerated]
	private sealed class EKPCPPCEINA
	{
		public RepeatedField<PGCEMCDNEJI> actualDrops;

		public DFBAKNLLCIK CS_0024_003C_003E8__locals2;

		internal void OHKHAOFOJBI(int code)
		{
			CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.OGMDBINHMJD = false;
			if (code == -1000001)
			{
				actualDrops.Add(Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ().Clone());
			}
			PBAGCMJFFDJ pBAGCMJFFDJ = new PBAGCMJFFDJ(() =>
			{
				LNGELBAOJON(CS_0024_003C_003E8__locals2.bonusWeaponId);
			}, CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.OOBMAFNFHCM)
			{
				NBGJBKAKGMN = new List<CPCHHGOFGPK.DFADGOHHMJC>(),
				AIHNOHMJAKL = new List<PGCEMCDNEJI>()
			};
			pBAGCMJFFDJ.CEKCHDFLCKG(actualDrops);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(pBAGCMJFFDJ);
		}

		public EKPCPPCEINA()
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

	private int GLFIEOPNJEI;

	private bool OGMDBINHMJD;

	private List<BIEMLFCIAGI> LOAGGDOCDCM = new List<BIEMLFCIAGI>();

	private List<OEFPEGAGHMF> NPKKHFDJMJP = new List<OEFPEGAGHMF>();

	private List<MHIKHJDDFOL> DGIPDFLDFIL = new List<MHIKHJDDFOL>();

	private List<GPBNCJOPLCL> PMPNCCDLPIH = new List<GPBNCJOPLCL>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton NDHJMEADGPD;

	private RectTransform NNDBJLHDKLG;

	private GFButton NMLPJKFKOEG;

	private RectTransform HFKJCFGNNGM;

	private Image DFPALKFMADL;

	private Text ALECGJNLLNK;

	private RectTransform DABFGMJMKBB;

	private Text DOLBNBCIPMB;

	private Text AJDHMOKLNOE;

	private ScrollListChild EJBAFIEOODL;

	private GFButton NMLEDDFACCG;

	private RectTransform HEPOHJFLPAH;

	private RectTransform GNMDEMAPHGN;

	private RectTransform EKKPFJKFGAH;

	private ScrollListChild PEIILENPDNF;

	private ScrollListChild BJMPPGHEMLC;

	private Button FCAHHKIECIO;

	private ScrollListChild CEIPFGDAMAD;

	private RectTransform CPGCFLLBDBD;

	private UICountdown IEDAMBOBOGE;

	private Text MDPHBEDHNFI;

	private Animator KNLOEPNJDIK;

	private RectTransform ODDJIOCKPGJ;

	private RectTransform OKEAEHLKOJF;

	private RectTransform DJONOLCFIBG;

	private RectTransform PFFIJMGJFGA;

	private bool CEGFPILBFGD(INLKJLMALAA CALAGKJPPDG)
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (uint item in CALAGKJPPDG.JEKCCGCNJBD)
		{
			if (hashSet.Add(item) && !Singleton<FOPPEEBGHKL>.Instance.ONFNJBPPOMK(item))
			{
				HADMJIALLOH dataById = LKPKEOCIFAI.KJPEADEJLAH.GetDataById(item, ignoreEmpty: true);
				if (dataById == null || dataById.EBCBACLDIMF == null || dataById.EBCBACLDIMF.OMLJOLDNBOE.Count != dataById.EBCBACLDIMF.DNKINNAGKKE.Count)
				{
					LoggerHelper.Error($"[SeasonQuestSkip] Invalid associated quest reward config, seasonTaskId={CALAGKJPPDG.BJHIGAPDGBP}, questId={item}");
					return false;
				}
				for (int i = 0; i < dataById.EBCBACLDIMF.OMLJOLDNBOE.Count; i++)
				{
					uint key = dataById.EBCBACLDIMF.OMLJOLDNBOE[i];
					dictionary.TryGetValue(key, out var value);
					dictionary.set_Item(key, value + dataById.EBCBACLDIMF.DNKINNAGKKE[i]);
				}
			}
		}
		if (dictionary.Count > 0 && !Singleton<MHJIIPMGNOD>.Instance.HFMECIPLIPH(dictionary))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018049));
			return false;
		}
		return true;
	}

	private void HJJKCCOILLL(MHJIIPMGNOD.OOLIBLJFHCB JBMFNALODFH)
	{
		if (JBMFNALODFH.DCNCKLOKFJM != PNJFNFMIEAA.CanReceive || CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkovSeason, JBMFNALODFH.JIIPEPEMJPO, (int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, OOBMAFNFHCM);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	private void HOFFNJMBMKN()
	{
		List<MHJIIPMGNOD.BGLFKCHOBNP> list = Singleton<MHJIIPMGNOD>.Instance.HPEKGLGNNMO();
		for (int i = list.Count; i < PMPNCCDLPIH.Count; i++)
		{
			PMPNCCDLPIH.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int j = 0; j < list.Count; j++)
		{
			GPBNCJOPLCL gPBNCJOPLCL;
			if (j < PMPNCCDLPIH.Count)
			{
				gPBNCJOPLCL = PMPNCCDLPIH.get_Item(j);
			}
			else
			{
				gPBNCJOPLCL = new GPBNCJOPLCL(CEIPFGDAMAD.GHHMGPGKEBD());
				PMPNCCDLPIH.Add(gPBNCJOPLCL);
			}
			gPBNCJOPLCL.AGHHMENBCAK(IDJOLHPECMD: true);
			gPBNCJOPLCL.PKBKGFGNFBL(j, j == GLFIEOPNJEI);
		}
	}

	private void IICDMMIPMPG()
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		List<MHJIIPMGNOD.BGLFKCHOBNP> list = Singleton<MHJIIPMGNOD>.Instance.HPEKGLGNNMO();
		if (GLFIEOPNJEI < 0 || GLFIEOPNJEI >= list.Count)
		{
			return;
		}
		MHJIIPMGNOD.BGLFKCHOBNP bGLFKCHOBNP = list.get_Item(GLFIEOPNJEI);
		List<uint> list2 = new List<uint>();
		foreach (MHJIIPMGNOD.OOLIBLJFHCB item in bGLFKCHOBNP.BPHFDIEDIIO)
		{
			if (item.DCNCKLOKFJM == PNJFNFMIEAA.CanReceive)
			{
				list2.Add(item.JIIPEPEMJPO);
			}
		}
		foreach (MHJIIPMGNOD.OOLIBLJFHCB item2 in bGLFKCHOBNP.OCEDEIMFGKC)
		{
			if (item2.DCNCKLOKFJM == PNJFNFMIEAA.CanReceive)
			{
				list2.Add(item2.JIIPEPEMJPO);
			}
		}
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkovSeason, list2.ToArray(), (int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, OOBMAFNFHCM);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	[CompilerGenerated]
	private void IGPALILHEHJ(GameObject PJIBLJBPEAO)
	{
		IICDMMIPMPG();
	}

	private void DENANBPPPLJ()
	{
		List<MHJIIPMGNOD.BGLFKCHOBNP> list = Singleton<MHJIIPMGNOD>.Instance.HPEKGLGNNMO();
		if (GLFIEOPNJEI < 0 || GLFIEOPNJEI >= list.Count)
		{
			return;
		}
		MHJIIPMGNOD.BGLFKCHOBNP bGLFKCHOBNP = list.get_Item(GLFIEOPNJEI);
		bool jLDANEKNAAH = false;
		foreach (MHJIIPMGNOD.OOLIBLJFHCB item in bGLFKCHOBNP.BPHFDIEDIIO)
		{
			if (item.DCNCKLOKFJM == PNJFNFMIEAA.CanReceive)
			{
				jLDANEKNAAH = true;
				break;
			}
		}
		foreach (MHJIIPMGNOD.OOLIBLJFHCB item2 in bGLFKCHOBNP.OCEDEIMFGKC)
		{
			if (item2.DCNCKLOKFJM == PNJFNFMIEAA.CanReceive)
			{
				jLDANEKNAAH = true;
				break;
			}
		}
		FCAHHKIECIO.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void BAIKEIJMDCG()
	{
		List<MHJIIPMGNOD.BGLFKCHOBNP> list = Singleton<MHJIIPMGNOD>.Instance.HPEKGLGNNMO();
		bool jLDANEKNAAH = false;
		for (int i = 0; i < GLFIEOPNJEI && i < list.Count; i++)
		{
			if (Singleton<MHJIIPMGNOD>.Instance.JEPFKIDAJAB(list.get_Item(i)))
			{
				jLDANEKNAAH = true;
				break;
			}
		}
		bool jLDANEKNAAH2 = false;
		for (int j = GLFIEOPNJEI + 1; j < list.Count; j++)
		{
			if (Singleton<MHJIIPMGNOD>.Instance.JEPFKIDAJAB(list.get_Item(j)))
			{
				jLDANEKNAAH2 = true;
				break;
			}
		}
		NNDBJLHDKLG.KJKHOEOBEPE(jLDANEKNAAH);
		HFKJCFGNNGM.KJKHOEOBEPE(jLDANEKNAAH2);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NNDBJLHDKLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointLeft");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		HFKJCFGNNGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointRight");
		DFPALKFMADL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBar");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DABFGMJMKBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Fx");
		DOLBNBCIPMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MustQuestNum");
		AJDHMOKLNOE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChooseQuestNum");
		EJBAFIEOODL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Reward");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnReceive");
		HEPOHJFLPAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotReceive");
		GNMDEMAPHGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Received");
		EKKPFJKFGAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCondition");
		PEIILENPDNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Condition");
		BJMPPGHEMLC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_QuestList");
		FCAHHKIECIO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnAllReceive");
		CEIPFGDAMAD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDot");
		CPGCFLLBDBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTime");
		IEDAMBOBOGE = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_Text_Time");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ODDJIOCKPGJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSpeed");
		OKEAEHLKOJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTaskMust");
		DJONOLCFIBG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTaskChoose");
		PFFIJMGJFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTask");
	}

	[CompilerGenerated]
	private void HFBCNHJIGFP(GameObject PJIBLJBPEAO)
	{
		OJCCDAKGFGH();
	}

	[CompilerGenerated]
	private void CCEKFAOOJBJ(bool NAPOICNDPCB)
	{
		OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void OHPPPLICPGB(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, OOBMAFNFHCM);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	private void BDNPLLDNCED()
	{
		List<MHJIIPMGNOD.BGLFKCHOBNP> list = Singleton<MHJIIPMGNOD>.Instance.HPEKGLGNNMO();
		if (GLFIEOPNJEI < 0 || GLFIEOPNJEI >= list.Count)
		{
			return;
		}
		MHJIIPMGNOD.BGLFKCHOBNP bGLFKCHOBNP = list.get_Item(GLFIEOPNJEI);
		List<MHJIIPMGNOD.OOLIBLJFHCB> list2 = new List<MHJIIPMGNOD.OOLIBLJFHCB>();
		foreach (MHJIIPMGNOD.OOLIBLJFHCB item in bGLFKCHOBNP.BPHFDIEDIIO)
		{
			list2.Add(item);
		}
		foreach (MHJIIPMGNOD.OOLIBLJFHCB item2 in bGLFKCHOBNP.OCEDEIMFGKC)
		{
			list2.Add(item2);
		}
		list2.Sort((MHJIIPMGNOD.OOLIBLJFHCB ACCGGGPIHAM, MHJIIPMGNOD.OOLIBLJFHCB FMDHHEJLPML) =>
		{
			int num4 = ANNOFMLGMOD(ACCGGGPIHAM.DCNCKLOKFJM);
			int num5 = ANNOFMLGMOD(FMDHHEJLPML.DCNCKLOKFJM);
			if (num4 != num5)
			{
				return num4.CompareTo(num5);
			}
			int num6 = ((!ACCGGGPIHAM.PKIFBJAAECL) ? 1 : 0);
			int num7 = ((!FMDHHEJLPML.PKIFBJAAECL) ? 1 : 0);
			return (num6 != num7) ? num6.CompareTo(num7) : ACCGGGPIHAM.JIIPEPEMJPO.CompareTo(FMDHHEJLPML.JIIPEPEMJPO);
		});
		bool num = bGLFKCHOBNP.OONONEFFMKM == 0L || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= bGLFKCHOBNP.OONONEFFMKM;
		bool flag = bGLFKCHOBNP.IAJFGBNONCO.Count == 0 || bGLFKCHOBNP.IAJFGBNONCO.TrueForAll((MHJIIPMGNOD.OIFKBPHABII c) => c.PIOLGGEOKDC);
		bool flag2 = !num || !flag;
		for (int num2 = list2.Count; num2 < LOAGGDOCDCM.Count; num2++)
		{
			LOAGGDOCDCM.get_Item(num2).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int num3 = 0; num3 < list2.Count; num3++)
		{
			BIEMLFCIAGI bIEMLFCIAGI;
			if (num3 < LOAGGDOCDCM.Count)
			{
				bIEMLFCIAGI = LOAGGDOCDCM.get_Item(num3);
			}
			else
			{
				bIEMLFCIAGI = new BIEMLFCIAGI(BJMPPGHEMLC.GHHMGPGKEBD());
				LOAGGDOCDCM.Add(bIEMLFCIAGI);
			}
			bIEMLFCIAGI.PKBKGFGNFBL(list2.get_Item(num3), HJJKCCOILLL, null, ADMOGICKOKK, bGLFKCHOBNP.OCEDEIMFGKC.Count > 0);
			bIEMLFCIAGI.AGHHMENBCAK(IDJOLHPECMD: true);
			if (flag2)
			{
				bIEMLFCIAGI.EMIGAJGBGLH(3);
			}
		}
	}

	private void HPEDFOGKOID()
	{
		NDHJMEADGPD.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			EPOPCFGMODG();
		});
		NMLPJKFKOEG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			ILMMGEBFOMP();
		});
		NMLEDDFACCG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			OJCCDAKGFGH();
		});
		FCAHHKIECIO.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			IICDMMIPMPG();
		});
	}

	[CompilerGenerated]
	private void CMAALGFGPEK(GameObject PJIBLJBPEAO)
	{
		ILMMGEBFOMP();
	}

	private void MKDPDNKBCNM()
	{
		List<MHJIIPMGNOD.BGLFKCHOBNP> list = Singleton<MHJIIPMGNOD>.Instance.HPEKGLGNNMO();
		if (GLFIEOPNJEI >= 0 && GLFIEOPNJEI < list.Count)
		{
			MHJIIPMGNOD.BGLFKCHOBNP bGLFKCHOBNP = list.get_Item(GLFIEOPNJEI);
			NMLEDDFACCG.KJKHOEOBEPE(bGLFKCHOBNP.DCNCKLOKFJM == PNJFNFMIEAA.CanReceive);
			HEPOHJFLPAH.KJKHOEOBEPE(JLDANEKNAAH: false);
			GNMDEMAPHGN.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void CHCKBAJECHM(GameObject PJIBLJBPEAO)
	{
		EPOPCFGMODG();
	}

	public BODOBFGJBBE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		HPEDFOGKOID();
	}

	public void MHEEICBDOEE()
	{
		IEDAMBOBOGE.OEFAIECECGB();
		LOAGGDOCDCM.Clear();
		NPKKHFDJMJP.Clear();
		DGIPDFLDFIL.Clear();
		PMPNCCDLPIH.Clear();
	}

	private void EPOPCFGMODG()
	{
		if (GLFIEOPNJEI > 0)
		{
			Singleton<MHJIIPMGNOD>.Instance.HAMICPGNMGA(GLFIEOPNJEI - 1);
			OOBMAFNFHCM();
			KNLOEPNJDIK.SetTrigger("Switch");
		}
	}

	private void LHAELDOGBHL()
	{
		List<MHJIIPMGNOD.BGLFKCHOBNP> list = Singleton<MHJIIPMGNOD>.Instance.HPEKGLGNNMO();
		GLFIEOPNJEI = Singleton<MHJIIPMGNOD>.Instance.MOGFKNMFFIL();
		NDHJMEADGPD.KJKHOEOBEPE(GLFIEOPNJEI > 0);
		NMLPJKFKOEG.KJKHOEOBEPE(GLFIEOPNJEI < list.Count - 1);
		if (GLFIEOPNJEI >= 0 && GLFIEOPNJEI < list.Count)
		{
			MDPHBEDHNFI.text = list.get_Item(GLFIEOPNJEI).LOFOELMBDBM;
		}
	}

	private void APAIOCPGEJI()
	{
		List<MHJIIPMGNOD.BGLFKCHOBNP> list = Singleton<MHJIIPMGNOD>.Instance.HPEKGLGNNMO();
		if (GLFIEOPNJEI < 0 || GLFIEOPNJEI >= list.Count)
		{
			return;
		}
		MHJIIPMGNOD.BGLFKCHOBNP bGLFKCHOBNP = list.get_Item(GLFIEOPNJEI);
		List<Tuple<uint, uint>> mCLEHHIPLCP = bGLFKCHOBNP.MCLEHHIPLCP;
		List<Tuple<uint, uint>> dFLOOHBBPLP = bGLFKCHOBNP.DFLOOHBBPLP;
		for (int i = mCLEHHIPLCP.Count + dFLOOHBBPLP.Count; i < NPKKHFDJMJP.Count; i++)
		{
			NPKKHFDJMJP.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		int num = 0;
		for (int j = 0; j < mCLEHHIPLCP.Count; j++)
		{
			OEFPEGAGHMF oEFPEGAGHMF;
			if (num < NPKKHFDJMJP.Count)
			{
				oEFPEGAGHMF = NPKKHFDJMJP.get_Item(num);
			}
			else
			{
				oEFPEGAGHMF = new OEFPEGAGHMF(EJBAFIEOODL.GHHMGPGKEBD());
				NPKKHFDJMJP.Add(oEFPEGAGHMF);
			}
			oEFPEGAGHMF.AGHHMENBCAK(IDJOLHPECMD: true);
			oEFPEGAGHMF.IBNHLGCDEBO(mCLEHHIPLCP.get_Item(j).Item1, mCLEHHIPLCP.get_Item(j).Item2, list.get_Item(GLFIEOPNJEI).DCNCKLOKFJM == PNJFNFMIEAA.Received);
			num++;
		}
		for (int k = 0; k < dFLOOHBBPLP.Count; k++)
		{
			OEFPEGAGHMF oEFPEGAGHMF2;
			if (num < NPKKHFDJMJP.Count)
			{
				oEFPEGAGHMF2 = NPKKHFDJMJP.get_Item(num);
			}
			else
			{
				oEFPEGAGHMF2 = new OEFPEGAGHMF(EJBAFIEOODL.GHHMGPGKEBD());
				NPKKHFDJMJP.Add(oEFPEGAGHMF2);
			}
			oEFPEGAGHMF2.AGHHMENBCAK(IDJOLHPECMD: true);
			oEFPEGAGHMF2.HIFJHEGMBHF(dFLOOHBBPLP.get_Item(k).Item1, dFLOOHBBPLP.get_Item(k).Item2, list.get_Item(GLFIEOPNJEI).DCNCKLOKFJM == PNJFNFMIEAA.Received);
			num++;
		}
	}

	public void OOBMAFNFHCM()
	{
		if (!(IIOABMACGMK == null))
		{
			ODDJIOCKPGJ.KJKHOEOBEPE(Singleton<MHJIIPMGNOD>.Instance.KGDONFEDDCM);
			LHAELDOGBHL();
			BAIKEIJMDCG();
			IENHJLMKDOE();
			APAIOCPGEJI();
			MKDPDNKBCNM();
			APCNEBKAKFO();
			BDNPLLDNCED();
			DENANBPPPLJ();
			HOFFNJMBMKN();
			Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESMainPanelRedRoot/ESSeasonQuestRedRoot/ESSeasonQuestSeasonTab");
		}
	}

	private void OJCCDAKGFGH()
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		List<MHJIIPMGNOD.BGLFKCHOBNP> list = Singleton<MHJIIPMGNOD>.Instance.HPEKGLGNNMO();
		if (GLFIEOPNJEI < 0 || GLFIEOPNJEI >= list.Count)
		{
			return;
		}
		MHJIIPMGNOD.BGLFKCHOBNP bGLFKCHOBNP = list.get_Item(GLFIEOPNJEI);
		if (bGLFKCHOBNP.DCNCKLOKFJM != PNJFNFMIEAA.CanReceive)
		{
			return;
		}
		Singleton<JIOGEJPBIEP>.Instance.IGLNNJHPFNJ(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkovSeason, bGLFKCHOBNP.PAPNJOHELJJ, (int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, OOBMAFNFHCM);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	private void IENHJLMKDOE()
	{
		List<MHJIIPMGNOD.BGLFKCHOBNP> list = Singleton<MHJIIPMGNOD>.Instance.HPEKGLGNNMO();
		if (GLFIEOPNJEI < 0 || GLFIEOPNJEI >= list.Count)
		{
			return;
		}
		MHJIIPMGNOD.BGLFKCHOBNP bGLFKCHOBNP = list.get_Item(GLFIEOPNJEI);
		bool jLDANEKNAAH = bGLFKCHOBNP.OCEDEIMFGKC.Count > 0;
		DJONOLCFIBG.KJKHOEOBEPE(jLDANEKNAAH);
		PFFIJMGJFGA.KJKHOEOBEPE(jLDANEKNAAH);
		int num = 0;
		int count = bGLFKCHOBNP.BPHFDIEDIIO.Count;
		foreach (MHJIIPMGNOD.OOLIBLJFHCB item in bGLFKCHOBNP.BPHFDIEDIIO)
		{
			if (item.DCNCKLOKFJM == PNJFNFMIEAA.Received)
			{
				num++;
			}
		}
		int num2 = 0;
		int count2 = bGLFKCHOBNP.OCEDEIMFGKC.Count;
		foreach (MHJIIPMGNOD.OOLIBLJFHCB item2 in bGLFKCHOBNP.OCEDEIMFGKC)
		{
			if (item2.DCNCKLOKFJM == PNJFNFMIEAA.Received)
			{
				num2++;
			}
		}
		int num3 = num + num2;
		uint iBOKCCLBOHD = bGLFKCHOBNP.IBOKCCLBOHD;
		float value = ((iBOKCCLBOHD != 0) ? ((float)num3 / (float)iBOKCCLBOHD) : 0f);
		value = Mathf.Clamp01(value);
		DFPALKFMADL.fillAmount = value;
		ALECGJNLLNK.text = $"{num3}/{iBOKCCLBOHD}";
		DOLBNBCIPMB.text = $"{num}/{count}";
		AJDHMOKLNOE.text = $"{num2}/{count2}";
	}

	[CompilerGenerated]
	private int EPINLEEOJGH(MHJIIPMGNOD.OOLIBLJFHCB ACCGGGPIHAM, MHJIIPMGNOD.OOLIBLJFHCB FMDHHEJLPML)
	{
		int num = ANNOFMLGMOD(ACCGGGPIHAM.DCNCKLOKFJM);
		int num2 = ANNOFMLGMOD(FMDHHEJLPML.DCNCKLOKFJM);
		if (num != num2)
		{
			return num.CompareTo(num2);
		}
		int num3 = ((!ACCGGGPIHAM.PKIFBJAAECL) ? 1 : 0);
		int num4 = ((!FMDHHEJLPML.PKIFBJAAECL) ? 1 : 0);
		if (num3 != num4)
		{
			return num3.CompareTo(num4);
		}
		return ACCGGGPIHAM.JIIPEPEMJPO.CompareTo(FMDHHEJLPML.JIIPEPEMJPO);
	}

	private void ADMOGICKOKK(MHJIIPMGNOD.OOLIBLJFHCB JBMFNALODFH)
	{
		AANPLMFGCIN CS_0024_003C_003E8__locals27 = new AANPLMFGCIN();
		CS_0024_003C_003E8__locals27._003C_003E4__this = this;
		if (IIOABMACGMK == null || JBMFNALODFH == null || JBMFNALODFH.JDHFDOCGBMJ != 2 || OGMDBINHMJD)
		{
			return;
		}
		if (!Singleton<MHJIIPMGNOD>.Instance.LLPAOHPIEGN(JBMFNALODFH.JIIPEPEMJPO, out CS_0024_003C_003E8__locals27.cost))
		{
			OOBMAFNFHCM();
		}
		else
		{
			if (CPCHHGOFGPK.NADKMOPHAHO())
			{
				return;
			}
			CPCHHGOFGPK.HLOBHDPCLOL();
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals27.cost.Key);
			if (dataById == null)
			{
				return;
			}
			CS_0024_003C_003E8__locals27.questId = JBMFNALODFH.JIIPEPEMJPO;
			CS_0024_003C_003E8__locals27.task = LKPKEOCIFAI.IGLIPDPOIAO.GetDataById(CS_0024_003C_003E8__locals27.questId, ignoreEmpty: true);
			if (CS_0024_003C_003E8__locals27.task == null)
			{
				LoggerHelper.Error($"[SeasonQuestSkip] Missing season task config, questId={CS_0024_003C_003E8__locals27.questId}");
				return;
			}
			string item = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2019077), CS_0024_003C_003E8__locals27.cost.Value, dataById.LOFOELMBDBM.EFBNCCHMFCE);
			List<string> list = new List<string> { item };
			if (CS_0024_003C_003E8__locals27.task.JEKCCGCNJBD.Count > 0)
			{
				list.Add(HOMJKCMHFCE.OEFJKLGKDEC(2019078));
			}
			IJNNIDGNELI lCHDHKPOFMB = new IJNNIDGNELI
			{
				BBINMNFNICE = list,
				DMMDHLCMGFG = () =>
				{
					DFBAKNLLCIK CS_0024_003C_003E8__locals33 = new DFBAKNLLCIK();
					CS_0024_003C_003E8__locals33.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals27;
					if (!(CS_0024_003C_003E8__locals27._003C_003E4__this.IIOABMACGMK == null) && !CS_0024_003C_003E8__locals27._003C_003E4__this.OGMDBINHMJD)
					{
						if (!Singleton<MHJIIPMGNOD>.Instance.LLPAOHPIEGN(CS_0024_003C_003E8__locals27.questId, out var HJIEKEMOAPE) || !HJIEKEMOAPE.Equals(CS_0024_003C_003E8__locals27.cost))
						{
							CS_0024_003C_003E8__locals27._003C_003E4__this.OOBMAFNFHCM();
						}
						else if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(CS_0024_003C_003E8__locals27.cost.Key, 0L) < CS_0024_003C_003E8__locals27.cost.Value)
						{
							PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(597080));
						}
						else if (CS_0024_003C_003E8__locals27._003C_003E4__this.CEGFPILBFGD(CS_0024_003C_003E8__locals27.task))
						{
							CS_0024_003C_003E8__locals33.bonusWeaponId = 0u;
							foreach (KeyValuePair<uint, uint> item2 in CS_0024_003C_003E8__locals27.task.CDIPBPPNEAA)
							{
								if (item2.Value != 0)
								{
									OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item2.Key, ignoreEmpty: true);
									if (dataById2 != null && dataById2.NLCEOGLCJCH == 323)
									{
										CS_0024_003C_003E8__locals33.bonusWeaponId = item2.Key;
										break;
									}
								}
							}
							CS_0024_003C_003E8__locals27._003C_003E4__this.OGMDBINHMJD = true;
							Singleton<MHJIIPMGNOD>.Instance.LMGJCOBOKPB(CS_0024_003C_003E8__locals27.questId, (int errorCode) =>
							{
								EKPCPPCEINA CS_0024_003C_003E8__locals38 = new EKPCPPCEINA();
								CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals2 = CS_0024_003C_003E8__locals33;
								if (errorCode != -1000001)
								{
									CS_0024_003C_003E8__locals33.CS_0024_003C_003E8__locals1._003C_003E4__this.OGMDBINHMJD = false;
								}
								else
								{
									CS_0024_003C_003E8__locals38.actualDrops = Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ().Clone();
									Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
									Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkovSeason, CS_0024_003C_003E8__locals33.CS_0024_003C_003E8__locals1.questId, (int code) =>
									{
										CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.OGMDBINHMJD = false;
										if (code == -1000001)
										{
											CS_0024_003C_003E8__locals38.actualDrops.Add(Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ().Clone());
										}
										PBAGCMJFFDJ pBAGCMJFFDJ = new PBAGCMJFFDJ(() =>
										{
											LNGELBAOJON(CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals2.bonusWeaponId);
										}, CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.OOBMAFNFHCM)
										{
											NBGJBKAKGMN = new List<CPCHHGOFGPK.DFADGOHHMJC>(),
											AIHNOHMJAKL = new List<PGCEMCDNEJI>()
										};
										pBAGCMJFFDJ.CEKCHDFLCKG(CS_0024_003C_003E8__locals38.actualDrops);
										Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(pBAGCMJFFDJ);
									});
								}
							});
						}
					}
				},
				PJOHABMIJEH = false
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESComRefreshHintDialog, lCHDHKPOFMB);
		}
	}

	private int ANNOFMLGMOD(PNJFNFMIEAA DCNCKLOKFJM)
	{
		return DCNCKLOKFJM switch
		{
			PNJFNFMIEAA.CanReceive => 0, 
			PNJFNFMIEAA.NotComplete => 1, 
			PNJFNFMIEAA.Received => 2, 
			_ => 1, 
		};
	}

	[CompilerGenerated]
	private void GMELFNJAIEE(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, OOBMAFNFHCM);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	private void APCNEBKAKFO()
	{
		List<MHJIIPMGNOD.BGLFKCHOBNP> list = Singleton<MHJIIPMGNOD>.Instance.HPEKGLGNNMO();
		if (GLFIEOPNJEI < 0 || GLFIEOPNJEI >= list.Count)
		{
			return;
		}
		MHJIIPMGNOD.BGLFKCHOBNP bGLFKCHOBNP = list.get_Item(GLFIEOPNJEI);
		IEDAMBOBOGE.OEFAIECECGB();
		bool num = bGLFKCHOBNP.OONONEFFMKM == 0L || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= bGLFKCHOBNP.OONONEFFMKM;
		bool flag = bGLFKCHOBNP.IAJFGBNONCO.Count == 0 || bGLFKCHOBNP.IAJFGBNONCO.TrueForAll((MHJIIPMGNOD.OIFKBPHABII c) => c.PIOLGGEOKDC);
		if (!num)
		{
			CPGCFLLBDBD.KJKHOEOBEPE(JLDANEKNAAH: true);
			IEDAMBOBOGE.ONOAKCNHNOI(2019061);
			IEDAMBOBOGE.GMBABDPHHIL(bGLFKCHOBNP.OONONEFFMKM);
			IEDAMBOBOGE.LANABCFKEAD((bool NAPOICNDPCB) =>
			{
				OOBMAFNFHCM();
			});
			EKKPFJKFGAH.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		CPGCFLLBDBD.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (flag)
		{
			EKKPFJKFGAH.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		EKKPFJKFGAH.KJKHOEOBEPE(JLDANEKNAAH: true);
		List<MHJIIPMGNOD.OIFKBPHABII> iAJFGBNONCO = bGLFKCHOBNP.IAJFGBNONCO;
		for (int num2 = iAJFGBNONCO.Count; num2 < DGIPDFLDFIL.Count; num2++)
		{
			DGIPDFLDFIL.get_Item(num2).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int num3 = 0; num3 < iAJFGBNONCO.Count; num3++)
		{
			MHIKHJDDFOL mHIKHJDDFOL;
			if (num3 < DGIPDFLDFIL.Count)
			{
				mHIKHJDDFOL = DGIPDFLDFIL.get_Item(num3);
			}
			else
			{
				mHIKHJDDFOL = new MHIKHJDDFOL(PEIILENPDNF.GHHMGPGKEBD());
				DGIPDFLDFIL.Add(mHIKHJDDFOL);
			}
			mHIKHJDDFOL.AGHHMENBCAK(IDJOLHPECMD: true);
			mHIKHJDDFOL.IIOABMACGMK.SetAsFirstSibling();
			mHIKHJDDFOL.PKBKGFGNFBL(iAJFGBNONCO.get_Item(num3));
		}
	}

	public void GPCKJLMLJMF(RectTransform ODKMBEEDKME)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	private void ILMMGEBFOMP()
	{
		List<MHJIIPMGNOD.BGLFKCHOBNP> list = Singleton<MHJIIPMGNOD>.Instance.HPEKGLGNNMO();
		if (GLFIEOPNJEI < list.Count - 1)
		{
			Singleton<MHJIIPMGNOD>.Instance.HAMICPGNMGA(GLFIEOPNJEI + 1);
			OOBMAFNFHCM();
			KNLOEPNJDIK.SetTrigger("Switch");
		}
	}

	[CompilerGenerated]
	private void MEBCMJAFNGP(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, OOBMAFNFHCM);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	private static void LNGELBAOJON(uint EICKOKPLAJM)
	{
		if (EICKOKPLAJM != 0)
		{
			if (EICKOKPLAJM == Singleton<MHJIIPMGNOD>.Instance.EHOLMGBGPDD())
			{
				Singleton<MHJIIPMGNOD>.Instance.LIBEKIPLHKN();
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponReceiveDialog, new FDAFJEAFFIK.NIEAPBIJIMH
			{
				EICKOKPLAJM = EICKOKPLAJM,
				KLIFOPLIIPH = true
			});
		}
	}
}
