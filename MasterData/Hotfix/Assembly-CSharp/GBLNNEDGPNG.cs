using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GBLNNEDGPNG
{
	private bool DNJKHODJANO;

	private LIDBLMAGPEI HFHJCPJDJGB;

	private PKHHCCFIGGL NEEBPPIPBBP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private GFButton CPKPIBFMIGO;

	private RectTransform OKDDFIBONLK;

	private RectTransform BJBMLPGCAHJ;

	private Animator GCBLHHKNEFA;

	public GBLNNEDGPNG(Transform IIHMKDNGOAA, bool ECPOKAPOICN)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DNJKHODJANO = ECPOKAPOICN;
		ButtonEventTriggerListener.GMBACJEEACH(CPKPIBFMIGO).onClick = (GameObject BPHHALPPCME) =>
		{
			if (HFHJCPJDJGB == LIDBLMAGPEI.Locked)
			{
				LoggerHelper.Info("[GuildWar] 当前事件节点上锁中");
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarEventDetailsDialog, new AFNHDHGBDFO.GEGHPENBINN
				{
					NLCEOGLCJCH = AFNHDHGBDFO.DJPFHICCKCH.SingleStory,
					ADIKDFEAKNF = new List<uint> { NEEBPPIPBBP.BJHIGAPDGBP },
					HHDHJNNDNHM = DNJKHODJANO
				});
			}
		};
		GCBLHHKNEFA.keepAnimatorControllerStateOnDisable = true;
	}

	[CompilerGenerated]
	private void OGAPKIAGEHM(GameObject BPHHALPPCME)
	{
		if (HFHJCPJDJGB == LIDBLMAGPEI.Locked)
		{
			LoggerHelper.Info("[GuildWar] 当前事件节点上锁中");
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarEventDetailsDialog, new AFNHDHGBDFO.GEGHPENBINN
		{
			NLCEOGLCJCH = AFNHDHGBDFO.DJPFHICCKCH.SingleStory,
			ADIKDFEAKNF = new List<uint> { NEEBPPIPBBP.BJHIGAPDGBP },
			HHDHJNNDNHM = DNJKHODJANO
		});
	}

	public void OOBMAFNFHCM()
	{
		int num = Singleton<DJPFBGFCPHG>.Instance.PPJGBEINDKE(NEEBPPIPBBP.BJHIGAPDGBP);
		int num2 = Singleton<DJPFBGFCPHG>.Instance.BMBMOFINJCL(NEEBPPIPBBP.BJHIGAPDGBP);
		bool flag = Singleton<DJPFBGFCPHG>.Instance.KDOMFABEJCI(NEEBPPIPBBP.BJHIGAPDGBP);
		DJPFBGFCPHG.IHPBLDMPKBK iHPBLDMPKBK = Singleton<DJPFBGFCPHG>.Instance.JAKKFBNGEGD(NEEBPPIPBBP.BJHIGAPDGBP);
		ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399407), $"{num}-{num2:D2}");
		OKDDFIBONLK.KJKHOEOBEPE((!DNJKHODJANO & flag) && iHPBLDMPKBK == DJPFBGFCPHG.IHPBLDMPKBK.Tip);
		BJBMLPGCAHJ.KJKHOEOBEPE((!DNJKHODJANO & flag) && iHPBLDMPKBK == DJPFBGFCPHG.IHPBLDMPKBK.Completed);
		DILHFGKLEHM(!flag);
	}

	public void MHEEICBDOEE()
	{
		if ((bool)IIOABMACGMK)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void DILHFGKLEHM(bool MDGMOALONOI)
	{
		GCBLHHKNEFA.SetBool("Locked", MDGMOALONOI);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		CPKPIBFMIGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GuildWarChapterChronicleItemS");
		OKDDFIBONLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNew");
		BJBMLPGCAHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFinished");
		GCBLHHKNEFA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GuildWarChapterChronicleItemS");
	}

	public void PKBKGFGNFBL(PKHHCCFIGGL DMLAAAJAFLL)
	{
		NEEBPPIPBBP = DMLAAAJAFLL;
		OOBMAFNFHCM();
	}
}
