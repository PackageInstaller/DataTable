using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class ScreenTabFX : MonoBehaviour
{
	private class MDNDBJHCOMO
	{
		public RectTransform AJCPPGBMDJO;

		public float LMPKNNDBFFF;

		public MDNDBJHCOMO()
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

		public void NBLLIFCKPHN(bool NMBFAHLNFFF)
		{
			if (AJCPPGBMDJO != null)
			{
				AJCPPGBMDJO.gameObject.SetActive(NMBFAHLNFFF);
			}
		}
	}

	public GameObject effectGo;

	public float fxLifeTime = 1f;

	private Camera DMJFKEIJFDI;

	private RectTransform NOCOJADENFD;

	private Queue<MDNDBJHCOMO> JEKBCECGHJP = new Queue<MDNDBJHCOMO>(20);

	private List<MDNDBJHCOMO> JCBKHEIJDIB = new List<MDNDBJHCOMO>();

	private static ScreenTabFX BJNGHCLFJAL;

	public static ScreenTabFX MMJKMNHNBLH
	{
		get
		{
			if (BJNGHCLFJAL == null)
			{
				BJNGHCLFJAL = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("UICommonFramework/ScreenTabFX.prefab").GetComponent<ScreenTabFX>();
			}
			return BJNGHCLFJAL;
		}
	}

	public void EMELFMJEOCE(Camera NBKOHMKKJII = null, GameObject IIHMKDNGOAA = null)
	{
		GameObject gameObject = IIHMKDNGOAA;
		if (gameObject == null)
		{
			gameObject = Singleton<KOOODOBOGBA>.Instance.LCLMCDEGNKG.gameObject;
		}
		MHCKECCEIAH.CDGBJPIFIIN(base.gameObject, gameObject, DCDONGBBFKP: true);
		Camera camera = NBKOHMKKJII;
		if (camera == null)
		{
			camera = gameObject.GetComponent<Canvas>().worldCamera;
		}
		DMJFKEIJFDI = camera;
		NOCOJADENFD = base.gameObject.GetComponent<RectTransform>();
	}

	private void PDKPNPHLKDF(Vector2 NMBAOCJJMMJ)
	{
		if (!(effectGo == null) && !(NOCOJADENFD == null))
		{
			MDNDBJHCOMO mDNDBJHCOMO = PBGDNJJMPFC();
			mDNDBJHCOMO.LMPKNNDBFFF = Time.time;
			JCBKHEIJDIB.Add(mDNDBJHCOMO);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(NOCOJADENFD, NMBAOCJJMMJ, DMJFKEIJFDI, out var localPoint);
			mDNDBJHCOMO.AJCPPGBMDJO.anchoredPosition3D = localPoint;
			mDNDBJHCOMO.NBLLIFCKPHN(NMBFAHLNFFF: true);
		}
	}

	private void Update()
	{
		for (int num = JCBKHEIJDIB.Count - 1; num >= 0; num--)
		{
			MDNDBJHCOMO mDNDBJHCOMO = JCBKHEIJDIB.get_Item(num);
			if (Time.time - mDNDBJHCOMO.LMPKNNDBFFF > fxLifeTime)
			{
				OPMIKIPBGJB(mDNDBJHCOMO);
				JCBKHEIJDIB.RemoveAt(num);
			}
		}
		if (Application.isMobilePlatform)
		{
			for (int i = 0; i < GFInput.touchCount; i++)
			{
				Touch touch = GFInput.GetTouch(i);
				if (touch.phase == TouchPhase.Began)
				{
					PDKPNPHLKDF(touch.position);
				}
			}
		}
		else if (GFInput.GetMouseButtonDown(0))
		{
			PDKPNPHLKDF(GFInput.mousePosition);
		}
	}

	private void OnDestroy()
	{
		JEKBCECGHJP.Clear();
		JCBKHEIJDIB.Clear();
		BJNGHCLFJAL = null;
	}

	private void OPMIKIPBGJB(MDNDBJHCOMO LPMJINJEHIA)
	{
		LPMJINJEHIA.NBLLIFCKPHN(NMBFAHLNFFF: false);
		JEKBCECGHJP.Enqueue(LPMJINJEHIA);
	}

	private MDNDBJHCOMO PBGDNJJMPFC()
	{
		MDNDBJHCOMO mDNDBJHCOMO = null;
		if (JEKBCECGHJP.Count > 0)
		{
			mDNDBJHCOMO = JEKBCECGHJP.Dequeue();
		}
		else
		{
			mDNDBJHCOMO = new MDNDBJHCOMO();
			GameObject gameObject = Object.Instantiate(effectGo);
			RectTransform rectTransform = gameObject.GetComponent<RectTransform>();
			if (rectTransform == null)
			{
				rectTransform = gameObject.AddComponent<RectTransform>();
			}
			rectTransform.SetParent(NOCOJADENFD);
			rectTransform.localScale = Vector3.one;
			gameObject.name = "fx";
			mDNDBJHCOMO.AJCPPGBMDJO = rectTransform;
		}
		return mDNDBJHCOMO;
	}
}
