using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LobbyEditCustomizeItemDragHelper : MonoBehaviour, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
	private static readonly Vector2 BLFNMOLBGOF = new Vector2(30f, 30f);

	private static Image OADNFOOAOCE;

	private static RectTransform IBOEJCPHICB;

	private static RectTransform KAIJAOPMGFA;

	private static Camera BPFAJJJIDNP;

	private bool FBKCDNACDGL;

	private ScrollRectDragHelper EBKMNINNNNH;

	private ScrollRect CAIECOMPLCA;

	private Image ABGJDBEBMPA;

	private bool PLCCGOKBIME;

	private bool MOEMKNOLENP;

	private bool CKFLLEKFFJK;

	private int? OPIMDOJIADB;

	public Action onCancelDrag;

	public Func<Vector3, RectTransform, bool> onBeginDrag;

	public Action<Vector3, RectTransform> onDrag;

	public Action<Vector3, RectTransform> onDragEnd;

	private void OnDisable()
	{
		if (MOEMKNOLENP && CKFLLEKFFJK)
		{
			CAIECOMPLCA.OnEndDrag(new PointerEventData(EventSystem.current));
		}
		CKFLLEKFFJK = false;
		OPIMDOJIADB = null;
		if (FBKCDNACDGL)
		{
			CJFFHFJDNJJ();
		}
	}

	void IInitializePotentialDragHandler.OnInitializePotentialDrag(PointerEventData DMLAAAJAFLL)
	{
		if (MOEMKNOLENP)
		{
			CAIECOMPLCA.OnInitializePotentialDrag(DMLAAAJAFLL);
		}
	}

	void IDragHandler.OnDrag(PointerEventData DMLAAAJAFLL)
	{
		if (MOEMKNOLENP && OPIMDOJIADB == DMLAAAJAFLL.pointerId)
		{
			if (CKFLLEKFFJK)
			{
				CAIECOMPLCA.OnDrag(DMLAAAJAFLL);
			}
			else
			{
				OnDrag(DMLAAAJAFLL, DMLAAAJAFLL.position);
			}
		}
	}

	public static void BLDGBEACNPG()
	{
		ANNBJEJJLKM();
	}

	private static void MKLMMLGJFFL(RectTransform KGNMBIOBCLO, Camera CHDILGJOOFN)
	{
		KAIJAOPMGFA = KGNMBIOBCLO;
		BPFAJJJIDNP = CHDILGJOOFN;
		if (!(OADNFOOAOCE != null) && !(KGNMBIOBCLO == null))
		{
			GameObject gameObject = new GameObject("DragIcon");
			gameObject.transform.SetParent(KGNMBIOBCLO, worldPositionStays: false);
			OADNFOOAOCE = gameObject.AddComponent<Image>();
			OADNFOOAOCE.raycastTarget = false;
			IBOEJCPHICB = gameObject.GetComponent<RectTransform>();
			gameObject.SetActive(value: false);
		}
	}

	private void BONEDDNPILJ(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (DMLAAAJAFLL.pointerId < -1 || FBKCDNACDGL)
		{
			return;
		}
		if (PLCCGOKBIME)
		{
			BOHFOCEGEII(ABGJDBEBMPA);
			if (OADNFOOAOCE == null || OADNFOOAOCE.sprite == null)
			{
				return;
			}
		}
		bool flag = true;
		if (onBeginDrag != null)
		{
			flag = onBeginDrag(GPAMMKPMLML, gameObject.GetComponent<RectTransform>());
		}
		if (flag)
		{
			FBKCDNACDGL = true;
			if (PLCCGOKBIME)
			{
				HNLGCIMMPLD((Vector2)GPAMMKPMLML + BLFNMOLBGOF);
			}
		}
	}

	private void CJFFHFJDNJJ()
	{
		bool fBKCDNACDGL = FBKCDNACDGL;
		FBKCDNACDGL = false;
		if (PLCCGOKBIME)
		{
			ANNBJEJJLKM();
		}
		if (fBKCDNACDGL)
		{
			onCancelDrag?.Invoke();
		}
	}

	public static void KMIPNEGHAOF()
	{
		if (IBOEJCPHICB != null)
		{
			UnityEngine.Object.Destroy(IBOEJCPHICB.gameObject);
			IBOEJCPHICB = null;
			OADNFOOAOCE = null;
		}
		KAIJAOPMGFA = null;
		BPFAJJJIDNP = null;
	}

	private void DIHJNMIPNJM(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (FBKCDNACDGL)
		{
			FBKCDNACDGL = false;
			if (PLCCGOKBIME)
			{
				ANNBJEJJLKM();
			}
			onDragEnd?.Invoke(GPAMMKPMLML, gameObject.GetComponent<RectTransform>());
		}
	}

	void IEndDragHandler.OnEndDrag(PointerEventData DMLAAAJAFLL)
	{
		if (MOEMKNOLENP && OPIMDOJIADB == DMLAAAJAFLL.pointerId)
		{
			if (CKFLLEKFFJK)
			{
				CAIECOMPLCA.OnEndDrag(DMLAAAJAFLL);
			}
			CKFLLEKFFJK = false;
			OPIMDOJIADB = null;
			DIHJNMIPNJM(DMLAAAJAFLL, DMLAAAJAFLL.position);
		}
	}

	void IBeginDragHandler.OnBeginDrag(PointerEventData DMLAAAJAFLL)
	{
		if (MOEMKNOLENP && DMLAAAJAFLL.pointerId >= -1 && !OPIMDOJIADB.HasValue)
		{
			OPIMDOJIADB = DMLAAAJAFLL.pointerId;
			Vector2 vector = DMLAAAJAFLL.position - DMLAAAJAFLL.pressPosition;
			CKFLLEKFFJK = Mathf.Abs(vector.x) >= Mathf.Abs(vector.y);
			if (CKFLLEKFFJK)
			{
				CAIECOMPLCA.OnBeginDrag(DMLAAAJAFLL);
				return;
			}
			CAIECOMPLCA.StopMovement();
			BONEDDNPILJ(DMLAAAJAFLL, DMLAAAJAFLL.position);
		}
	}

	public void FKEPMGENHHI(Image BHLENBIEEEM)
	{
		BOHFOCEGEII(BHLENBIEEEM);
	}

	public void FAPNHBHGNOO(Image BHLENBIEEEM, RectTransform NKDNPNHOJFC, Func<Vector3, RectTransform, bool> CAPPHFEBOHM, Action<Vector3, RectTransform> MPFKAOPBENK, Action<Vector3, RectTransform> BOBCDMEKFHH, bool HHAKNPJINAK = false, bool DICPODIAGPI = true)
	{
		if (!(BHLENBIEEEM == null) && !(NKDNPNHOJFC == null))
		{
			onBeginDrag = CAPPHFEBOHM;
			onDrag = MPFKAOPBENK;
			onDragEnd = BOBCDMEKFHH;
			ABGJDBEBMPA = BHLENBIEEEM;
			PLCCGOKBIME = DICPODIAGPI;
			MOEMKNOLENP = HHAKNPJINAK;
			if (HHAKNPJINAK)
			{
				CAIECOMPLCA = GetComponentInParent<ScrollRect>();
			}
			if (PLCCGOKBIME)
			{
				MKLMMLGJFFL(NKDNPNHOJFC, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA);
				BOHFOCEGEII(BHLENBIEEEM);
			}
			EBKMNINNNNH = GetComponent<ScrollRectDragHelper>();
			if (EBKMNINNNNH != null)
			{
				EBKMNINNNNH.enabled = !HHAKNPJINAK;
			}
			if (!HHAKNPJINAK)
			{
				EBKMNINNNNH = ScrollRectDragHelper.GMBACJEEACH(gameObject);
				EBKMNINNNNH.FreeDrag = false;
				EBKMNINNNNH.onBeginDrag = BONEDDNPILJ;
				EBKMNINNNNH.onDrag = OnDrag;
				EBKMNINNNNH.onEndDrag = DIHJNMIPNJM;
				EBKMNINNNNH.onCancelDrag = CJFFHFJDNJJ;
			}
		}
	}

	private static void EPPINACHAGG(Vector2 IGMLPMEPABC)
	{
		if (!(IBOEJCPHICB == null) && !(KAIJAOPMGFA == null))
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(KAIJAOPMGFA, IGMLPMEPABC, BPFAJJJIDNP, out var localPoint);
			IBOEJCPHICB.anchoredPosition = localPoint;
		}
	}

	private static void ANNBJEJJLKM()
	{
		if (IBOEJCPHICB != null)
		{
			EPPINACHAGG(new Vector2(-1000f, -1000f));
			IBOEJCPHICB.gameObject.SetActive(value: false);
		}
	}

	private static void BOHFOCEGEII(Image BHLENBIEEEM)
	{
		if (!(BHLENBIEEEM == null) && !(OADNFOOAOCE == null) && !(IBOEJCPHICB == null))
		{
			if (BHLENBIEEEM.sprite != null)
			{
				OADNFOOAOCE.sprite = BHLENBIEEEM.sprite;
			}
			IBOEJCPHICB.sizeDelta = new Vector2(50f, 50f);
		}
	}

	public static void HNLGCIMMPLD(Vector2 IGMLPMEPABC)
	{
		if (!(IBOEJCPHICB == null))
		{
			IBOEJCPHICB.gameObject.SetActive(value: true);
			EPPINACHAGG(IGMLPMEPABC);
		}
	}

	public LobbyEditCustomizeItemDragHelper()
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

	private void OnDrag(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (FBKCDNACDGL)
		{
			if (PLCCGOKBIME)
			{
				HNLGCIMMPLD((Vector2)GPAMMKPMLML + BLFNMOLBGOF);
			}
			onDrag?.Invoke(GPAMMKPMLML, gameObject.GetComponent<RectTransform>());
		}
	}
}
