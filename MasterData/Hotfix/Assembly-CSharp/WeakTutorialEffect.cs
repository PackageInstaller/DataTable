using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class WeakTutorialEffect : MonoBehaviour
{
	private GameObject IEELGIJIDAL;

	private CanvasGroup[] GKFHNHFFBHI;

	private bool JOGMOKEHHCG()
	{
		if (IEELGIJIDAL == null)
		{
			LoggerHelper.Info("[Tutorial] WeakTutorialEffect Hide: target为空!");
			return false;
		}
		if (!IEELGIJIDAL.activeInHierarchy)
		{
			LoggerHelper.Info("[Tutorial] WeakTutorialEffect Hide: target未激活状态activeInHierarchy");
			return false;
		}
		RectTransform component = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.GetComponent<RectTransform>();
		Vector3 vector = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.worldCamera.WorldToScreenPoint(IEELGIJIDAL.transform.position);
		if (!RectTransformUtility.RectangleContainsScreenPoint(component, vector, Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.worldCamera))
		{
			LoggerHelper.Info("[Tutorial] WeakTutorialEffect Hide: target不在屏幕内");
			return false;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
		string text = ENGMGLPAKGK.LFABLBHJIIM(IEELGIJIDAL);
		if (mCCHHLJGDBF == null || !text.Contains(mCCHHLJGDBF.MLLNNPOCEDM.name))
		{
			LoggerHelper.Info("[Tutorial] WeakTutorialEffect Hide: target不在TopUI");
			return false;
		}
		return true;
	}

	private void Awake()
	{
		Singleton<POIKMNKBCAF>.Instance.PBENEFPBAGL(this);
	}

	private void OnDisable()
	{
		LoggerHelper.Info("[Tutorial] WeakTutorialEffect Hide: OnDisable");
		HAPIHHEIADM();
	}

	private void HAPIHHEIADM()
	{
		Singleton<POIKMNKBCAF>.Instance.EKOHDOHBJMC(this);
		Object.Destroy(gameObject);
	}

	public WeakTutorialEffect()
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

	public void MLCBIPNBJLE(GameObject PJIBLJBPEAO)
	{
		IEELGIJIDAL = PJIBLJBPEAO;
		GKFHNHFFBHI = IEELGIJIDAL.GetComponentsInParent<CanvasGroup>();
	}

	private void Update()
	{
		_ = IEELGIJIDAL != null;
		if (!JOGMOKEHHCG())
		{
			HAPIHHEIADM();
		}
	}
}
