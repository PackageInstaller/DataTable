using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class DNMJJIELKON : PLDJEJPNAMB
{
	private const uint DHNJLMNDPOP = 1017u;

	private GameObject CLPNFIDPPBP;

	private RuntimeCharacterTimelineTestCameraManager KALKOCPNEMK;

	private RuntimeCharacterTimelineTestOriginManager CFAHCAMEPCL;

	private RuntimeCharacterTimelineTestBackgroundManager FHDECPOKMJL;

	private RuntimeCharacterTimelineTestActorManager HFPJBEJBCLB;

	private RuntimeCharacterTimelineTestInputManager OACHMJIDOIM;

	private RuntimeCharacterTimelineTestUIManager NNLOFDCPOJJ;

	private bool KCBFEMGHMPN;

	private void FKLHDLHIPOK()
	{
		if (KCBFEMGHMPN)
		{
			KCBFEMGHMPN = false;
			Singleton<KOOODOBOGBA>.Instance?.NDAENNBGIOH(NMBFAHLNFFF: true);
		}
	}

	private void FGKCBHPGIPP()
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(1017L);
		if (eOICOPLMKAL == null)
		{
			LoggerHelper.Error($"[CharacterTimelineTest] 找不到人形 {1017u}，换一个人形 id");
			return;
		}
		BarrackHelper.JNODPEICECO.CDODJDILIDJ(eOICOPLMKAL, (PAKFDMOIIFN o) =>
		{
			o.FJCKNDEFDKB(KGLHBNLBMMA: true);
		});
	}

	private void AIFEDANLAMF()
	{
		KOOODOBOGBA kOOODOBOGBA = Singleton<KOOODOBOGBA>.Instance;
		TouchPad touchPad = kOOODOBOGBA?.BANBOOHPDGP;
		if (touchPad == null)
		{
			LoggerHelper.Info("[CharacterTimelineTest] 没找到全局 TouchPad，跳过");
			return;
		}
		KCBFEMGHMPN = touchPad.gameObject.activeSelf;
		if (KCBFEMGHMPN)
		{
			kOOODOBOGBA.NDAENNBGIOH(NMBFAHLNFFF: false);
			LoggerHelper.Info("[CharacterTimelineTest] 已关闭全局 TouchPad（否则指针恒被判定压在 UI 上）");
		}
	}

	protected override void GDFIIIIBNKO()
	{
		Singleton<DAKEBNIBNDP>.Instance.EEDOHLAAKJD.Add(this);
		base.GDFIIIIBNKO();
		AIFEDANLAMF();
		KALKOCPNEMK = new GameObject("[CharacterTestCameraManager]").AddComponent<RuntimeCharacterTimelineTestCameraManager>();
		KALKOCPNEMK.NKNEIOMHCII();
		CFAHCAMEPCL = new GameObject("[CharacterTestOriginManager]").AddComponent<RuntimeCharacterTimelineTestOriginManager>();
		FHDECPOKMJL = new GameObject("[CharacterTestBackgroundManager]").AddComponent<RuntimeCharacterTimelineTestBackgroundManager>();
		CLPNFIDPPBP = new GameObject("[CharacterTimelineTestManager]");
		Object.DontDestroyOnLoad(CLPNFIDPPBP);
		CLPNFIDPPBP.AddComponent<RuntimeCharacterTimelineTestManager>();
		HFPJBEJBCLB = new GameObject("[CharacterTestActorManager]").AddComponent<RuntimeCharacterTimelineTestActorManager>();
		NNLOFDCPOJJ = new GameObject("[CharacterTestUIManager]").AddComponent<RuntimeCharacterTimelineTestUIManager>();
		NNLOFDCPOJJ.NKNEIOMHCII(new HCODDFMHLJO(), NNLOFDCPOJJ.transform);
		OACHMJIDOIM = new GameObject("[CharacterTestInputManager]").AddComponent<RuntimeCharacterTimelineTestInputManager>();
		OACHMJIDOIM.NKNEIOMHCII();
	}

	protected override void MHEEICBDOEE()
	{
		FKLHDLHIPOK();
		if (CLPNFIDPPBP != null)
		{
			Object.Destroy(CLPNFIDPPBP);
			CLPNFIDPPBP = null;
		}
		KALKOCPNEMK = null;
		CFAHCAMEPCL = null;
		FHDECPOKMJL = null;
		OACHMJIDOIM = null;
		base.MHEEICBDOEE();
	}
}
