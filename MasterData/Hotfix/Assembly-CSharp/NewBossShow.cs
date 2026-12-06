using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NewBossShow : MonoBehaviour
{
	[SerializeField]
	private Text EnemyNameText;

	[SerializeField]
	private Text CampNameText;

	[SerializeField]
	private Transform root;

	[SerializeField]
	private CanvasGroup mCanvasGroup;

	[SerializeField]
	private KeyframeEventEmitter EventEmitter;

	[SerializeField]
	public int hintId;

	[NonSerialized]
	public KIGIFPPMDJM enemyData;

	[NonSerialized]
	public MODJOHAABAE enemyParentData;

	private const string AJJCOILMHAJ = "BossUIShow";

	private HIDInputBindPage CLJNEAHOMMO;

	private LuaBindingNew NEAEMHLNFBI;

	private void Awake()
	{
		CLJNEAHOMMO = gameObject.GGIKAPJFCNL<HIDInputBindPage>();
		NEAEMHLNFBI = gameObject.GetComponent<LuaBindingNew>();
		root.gameObject.SetActive(value: false);
		if (EventEmitter != null)
		{
			EventEmitter.BJMHHKALLOJ += CFJOGLCOHPD;
		}
	}

	private void CFJOGLCOHPD(string JJHIEGJDPCP)
	{
		if (!(JJHIEGJDPCP == "BossUIShow"))
		{
			return;
		}
		root.gameObject.SetActive(value: true);
		BECGLGNGOJH();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			if (mCanvasGroup != null)
			{
				mCanvasGroup.alpha = 1f;
			}
		});
	}

	private void BECGLGNGOJH()
	{
		if (hintId != 0)
		{
			string text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(hintId).NHIJNFCHPLL);
			EnemyNameText.text = text;
		}
		else if (enemyData != null)
		{
			EnemyNameText.text = JPKBLHJDOAI.MEKONCAOKFG(enemyData.LOFOELMBDBM);
		}
		else if (enemyParentData != null)
		{
			EnemyNameText.text = JPKBLHJDOAI.MEKONCAOKFG(enemyParentData.LOFOELMBDBM);
		}
		if (enemyData != null)
		{
			GBNIEFMANKP dataById = LKPKEOCIFAI.ODBJKFBKPHF.GetDataById(enemyData.KCOMKDFAKMH);
			if (dataById != null)
			{
				CampNameText.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			}
			else
			{
				Debug.LogError($"UINewBossShowPanel >> enemy_camp:{enemyData.KCOMKDFAKMH} can't find CampData!");
			}
		}
		else if (enemyParentData != null)
		{
			GBNIEFMANKP dataById2 = LKPKEOCIFAI.ODBJKFBKPHF.GetDataById(enemyParentData.KCOMKDFAKMH);
			if (dataById2 != null)
			{
				CampNameText.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
			}
			else
			{
				Debug.LogError($"UINewBossShowPanel >> enemy_camp:{enemyParentData.KCOMKDFAKMH} can't find CampData!");
			}
		}
	}

	[CompilerGenerated]
	private void NBFOLLDCCHP(object BPHHALPPCME)
	{
		if (mCanvasGroup != null)
		{
			mCanvasGroup.alpha = 1f;
		}
	}

	private void OnDestroy()
	{
		if (EventEmitter != null)
		{
			EventEmitter.BJMHHKALLOJ -= CFJOGLCOHPD;
		}
	}

	public NewBossShow()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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
