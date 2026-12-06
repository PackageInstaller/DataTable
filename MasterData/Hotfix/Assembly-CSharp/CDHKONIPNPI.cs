using System;
using CommonFrameWork;
using Lobby.World;
using LogEngine;
using UnityEngine;
using XLua.LuaUiBind;

public class CDHKONIPNPI
{
	private AEHEKFDGHAJ.JHGHNGJDPKJ KGMKMDHGCCH;

	private int GBFDGLCHEBG;

	private float JCOECHGEDCI = 0.1f;

	private Camera AOJLJCHBIJM;

	private bool JJIIPPKCJPM;

	private Action<int, bool> BHOLDOHPGHE;

	private BNKEEHLFDMK JCMNNPNGPBK;

	private RectTransform ABLKBBELIBG;

	private RectTransform ACBFGIHBNNI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator PKOCNDCJLMJ;

	public void EGEBJJFPHPE()
	{
		if (JCMNNPNGPBK.MGOHKNMMNDN() == null)
		{
			return;
		}
		switch (KGMKMDHGCCH.PLFCGHGANNE)
		{
		case AEHEKFDGHAJ.EOEBEOAGBKO.Item:
		{
			AADILEOKBAK aADILEOKBAK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.OMOJADDIPLE(JCMNNPNGPBK.MGOHKNMMNDN().OMLLHNECHED + KGMKMDHGCCH.OEIGBOHBJPL);
			if (aADILEOKBAK != null && aADILEOKBAK.AMGEEMKONGM != null)
			{
				bool flag5 = GENHMNKEKID(aADILEOKBAK.AMGEEMKONGM.transform.position);
				LoggerHelper.Info($"shendaxia [DotUpDate] idx={GBFDGLCHEBG} type=Item onScreen={flag5} _lastIsFinish={JJIIPPKCJPM}");
				if (flag5)
				{
					AGHHMENBCAK(IDJOLHPECMD: true);
					if (!JJIIPPKCJPM)
					{
						BECDIDEDCHO(IDHNLKIIHLM: true);
					}
				}
				else
				{
					AGHHMENBCAK(IDJOLHPECMD: false);
					BECDIDEDCHO(IDHNLKIIHLM: false);
				}
			}
			else
			{
				AGHHMENBCAK(IDJOLHPECMD: false);
				BECDIDEDCHO(IDHNLKIIHLM: false);
			}
			break;
		}
		case AEHEKFDGHAJ.EOEBEOAGBKO.Gun:
		{
			GPDCPOHFKPD gPDCPOHFKPD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.ILFCCCHKGHN(KGMKMDHGCCH.LNNPFEIBGOF);
			if (gPDCPOHFKPD != null && gPDCPOHFKPD.LLJMDMEOLKJ != null && !AEHEKFDGHAJ.PGFCAPOLKPN)
			{
				bool flag3 = GENHMNKEKID(gPDCPOHFKPD.BLHBGEOOKFB());
				if (flag3)
				{
					AGHHMENBCAK(IDJOLHPECMD: true);
					bool flag4 = true;
					if (KGMKMDHGCCH.LIBEDPMDEPG != 0)
					{
						PNNGEHPGCCC pNNGEHPGCCC2 = JCMNNPNGPBK.NHHGLKDJGNA(KGMKMDHGCCH.LNNPFEIBGOF);
						flag4 = KGMKMDHGCCH.LIBEDPMDEPG == (uint)pNNGEHPGCCC2;
					}
					else if (KGMKMDHGCCH.DFFLDLFDINE != 0)
					{
						DJFCOPFGBLA dJFCOPFGBLA2 = JCMNNPNGPBK.BFHFJBFFLJF(KGMKMDHGCCH.LNNPFEIBGOF);
						flag4 = KGMKMDHGCCH.DFFLDLFDINE == (uint)dJFCOPFGBLA2;
					}
					LoggerHelper.Info($"shendaxia [DotUpDate] idx={GBFDGLCHEBG} type=Gun onScreen={flag3} TargetActionEnum={KGMKMDHGCCH.LIBEDPMDEPG} TargetFaceEnum={KGMKMDHGCCH.DFFLDLFDINE} isFinish={flag4} _lastIsFinish={JJIIPPKCJPM} IsHideGuns={AEHEKFDGHAJ.PGFCAPOLKPN}");
					if (flag4 && !JJIIPPKCJPM)
					{
						BECDIDEDCHO(IDHNLKIIHLM: true);
					}
					else if (!flag4 && JJIIPPKCJPM)
					{
						BECDIDEDCHO(IDHNLKIIHLM: false);
					}
				}
				else
				{
					AGHHMENBCAK(IDJOLHPECMD: false);
					BECDIDEDCHO(IDHNLKIIHLM: false);
				}
			}
			else
			{
				AGHHMENBCAK(IDJOLHPECMD: false);
				BECDIDEDCHO(IDHNLKIIHLM: false);
			}
			break;
		}
		case AEHEKFDGHAJ.EOEBEOAGBKO.Commander:
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ() != null && !AEHEKFDGHAJ.IEOKHJPFLCO)
			{
				bool flag = GENHMNKEKID(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.BLHBGEOOKFB());
				if (flag)
				{
					AGHHMENBCAK(IDJOLHPECMD: true);
					uint gLMHFKJLMDP = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HAOCDJKOFDL() + AEHEKFDGHAJ.CGKPJCMCJLN;
					bool flag2 = true;
					if (KGMKMDHGCCH.PLCJHLMJBMK != 0)
					{
						PNNGEHPGCCC pNNGEHPGCCC = JCMNNPNGPBK.NHHGLKDJGNA(gLMHFKJLMDP);
						flag2 = KGMKMDHGCCH.PLCJHLMJBMK == (uint)pNNGEHPGCCC;
					}
					else if (KGMKMDHGCCH.POIKBBHINKK != 0)
					{
						DJFCOPFGBLA dJFCOPFGBLA = JCMNNPNGPBK.BFHFJBFFLJF(gLMHFKJLMDP);
						flag2 = KGMKMDHGCCH.POIKBBHINKK == (uint)dJFCOPFGBLA;
					}
					LoggerHelper.Info($"shendaxia [DotUpDate] idx={GBFDGLCHEBG} type=Commander onScreen={flag} CommanderActionEnum={KGMKMDHGCCH.PLCJHLMJBMK} CommanderFaceEnum={KGMKMDHGCCH.POIKBBHINKK} isFinish={flag2} _lastIsFinish={JJIIPPKCJPM} IsHideCommander={AEHEKFDGHAJ.IEOKHJPFLCO}");
					if (flag2 && !JJIIPPKCJPM)
					{
						BECDIDEDCHO(IDHNLKIIHLM: true);
					}
					else if (!flag2 && JJIIPPKCJPM)
					{
						BECDIDEDCHO(IDHNLKIIHLM: false);
					}
				}
				else
				{
					AGHHMENBCAK(IDJOLHPECMD: false);
					BECDIDEDCHO(IDHNLKIIHLM: false);
				}
			}
			else
			{
				AGHHMENBCAK(IDJOLHPECMD: false);
				BECDIDEDCHO(IDHNLKIIHLM: false);
			}
			break;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PKOCNDCJLMJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_LobbyPhotoDotItem");
	}

	private void BECDIDEDCHO(bool IDHNLKIIHLM)
	{
		bool flag = JJIIPPKCJPM != IDHNLKIIHLM;
		JJIIPPKCJPM = IDHNLKIIHLM;
		PKOCNDCJLMJ.SetBool("Finish", IDHNLKIIHLM);
		if (flag)
		{
			LoggerHelper.Info($"shendaxia [PlayAnima] idx={GBFDGLCHEBG} 状态翻转 finish={IDHNLKIIHLM} 触发StateChangeCb");
		}
		BHOLDOHPGHE?.Invoke(GBFDGLCHEBG, IDHNLKIIHLM);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, AEHEKFDGHAJ.JHGHNGJDPKJ HHMHPFGICKA, Action<int, bool> GOFKHNDBHIA, BNKEEHLFDMK GFIGDEHFMDK)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		KGMKMDHGCCH = HHMHPFGICKA;
		AOJLJCHBIJM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
		JJIIPPKCJPM = false;
		BHOLDOHPGHE = GOFKHNDBHIA;
		JCMNNPNGPBK = GFIGDEHFMDK;
		ABLKBBELIBG = GFIGDEHFMDK.MLLNNPOCEDM.GetComponent<RectTransform>();
		ACBFGIHBNNI = IIOABMACGMK.GetComponent<RectTransform>();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private bool GENHMNKEKID(Vector3 MJKKFAGFKPA)
	{
		Vector3 vector = AOJLJCHBIJM.WorldToViewportPoint(MJKKFAGFKPA);
		int num;
		if (vector.z > 0f && vector.x > 0f - JCOECHGEDCI && vector.x < 1f + JCOECHGEDCI && vector.y > 0f - JCOECHGEDCI)
		{
			num = ((vector.y < 1f + JCOECHGEDCI) ? 1 : 0);
			if (num != 0)
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle(ABLKBBELIBG, new Vector2(vector.x * (float)Screen.width, vector.y * (float)Screen.height), Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint);
				ACBFGIHBNNI.anchoredPosition = localPoint;
			}
		}
		else
		{
			num = 0;
		}
		return (byte)num != 0;
	}

	public CDHKONIPNPI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}
}
