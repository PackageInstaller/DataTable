using System;
using System.Text;
using GF2.SDK;
using MICASDK;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace WXB;

[RequireComponent(typeof(SymbolText))]
public class SymbolTextEvent : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
	[Serializable]
	public class OnClickEvent : UnityEvent<IIHFENCJAGM>
	{
	}

	private SymbolText EFMKFCOOEDN;

	private bool LNMLLAKEBCG;

	private bool BPJBEKLAMDD;

	private DFFIGFFNPIC.DFFIIHKLOJI AKGCDHMEJNK;

	public OnClickEvent OnClick = new OnClickEvent();

	private bool PBGNLEHEPMN;

	private DFFIGFFNPIC.DFFIIHKLOJI CDJHDCDKPDB;

	private Vector2 ANDDEMIPBPJ;

	public void PFMOFIBAPNO(bool IMBDBDFDNLH)
	{
		LNMLLAKEBCG = IMBDBDFDNLH;
	}

	public void BBBGLCLJLNI(IIHFENCJAGM NMHIDLMLBHE)
	{
		Debug.LogFormat("type:{0}", NMHIDLMLBHE.GetType().Name);
		if (!(NMHIDLMLBHE is CPHJAFAIBON))
		{
			return;
		}
		CPHJAFAIBON cPHJAFAIBON = (CPHJAFAIBON)NMHIDLMLBHE;
		if (LNMLLAKEBCG)
		{
			bool flag = false;
			string iBFKGAPNGGN = cPHJAFAIBON.IBFKGAPNGGN;
			for (int i = 0; i < iBFKGAPNGGN.Length; i++)
			{
				if (iBFKGAPNGGN.get_Chars(i).Equals('?'))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				HELGKFALMAF.FJCKNDEFDKB(cPHJAFAIBON.IBFKGAPNGGN + "&token=" + PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token), (!LOPMFJMEELF.LABKLALAFLF(cPHJAFAIBON.IBFKGAPNGGN)) ? DBCBNIIACHO.OutSourceURL : DBCBNIIACHO.Normal);
			}
			else
			{
				HELGKFALMAF.FJCKNDEFDKB(cPHJAFAIBON.IBFKGAPNGGN + "?token=" + PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token), (!LOPMFJMEELF.LABKLALAFLF(cPHJAFAIBON.IBFKGAPNGGN)) ? DBCBNIIACHO.OutSourceURL : DBCBNIIACHO.Normal);
			}
		}
		else if (BPJBEKLAMDD)
		{
			HELGKFALMAF.FJCKNDEFDKB(LOPMFJMEELF.JEDJFHCAEMB(cPHJAFAIBON.IBFKGAPNGGN), DBCBNIIACHO.OutSourceURL);
		}
		else
		{
			HELGKFALMAF.FJCKNDEFDKB(cPHJAFAIBON.IBFKGAPNGGN, (!LOPMFJMEELF.LABKLALAFLF(cPHJAFAIBON.IBFKGAPNGGN)) ? DBCBNIIACHO.OutSourceURL : DBCBNIIACHO.Normal);
		}
	}

	public void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		if (!IKDKPBFGCLO.dragging && CKPHOEBPNLN.MHGOINBGBPF(EFMKFCOOEDN.rectTransform, IKDKPBFGCLO.position, EFMKFCOOEDN.canvas.worldCamera, out ANDDEMIPBPJ))
		{
			DFFIGFFNPIC.DFFIIHKLOJI dFFIIHKLOJI = EFMKFCOOEDN.JLPMIMFLNNN.GMBACJEEACH(ANDDEMIPBPJ);
			if (CDJHDCDKPDB == dFFIIHKLOJI && CDJHDCDKPDB != null)
			{
				OnClick.Invoke(CDJHDCDKPDB.NMHIDLMLBHE);
			}
		}
	}

	private void OnEnable()
	{
		AKGCDHMEJNK = null;
		if (EFMKFCOOEDN == null)
		{
			EFMKFCOOEDN = GetComponent<SymbolText>();
		}
		OnClick.AddListener(BBBGLCLJLNI);
	}

	private void OnDisable()
	{
		PBGNLEHEPMN = false;
		AKGCDHMEJNK = null;
		CDJHDCDKPDB = null;
		ANDDEMIPBPJ = Vector2.zero;
		OnClick.RemoveListener(BBBGLCLJLNI);
	}

	public void OnPointerExit(PointerEventData IKDKPBFGCLO)
	{
		PBGNLEHEPMN = false;
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		if (CKPHOEBPNLN.MHGOINBGBPF(EFMKFCOOEDN.rectTransform, IKDKPBFGCLO.position, EFMKFCOOEDN.canvas.worldCamera, out ANDDEMIPBPJ))
		{
			CDJHDCDKPDB = EFMKFCOOEDN.JLPMIMFLNNN.GMBACJEEACH(ANDDEMIPBPJ);
		}
	}

	private void Update()
	{
		if (PBGNLEHEPMN)
		{
			CKPHOEBPNLN.MHGOINBGBPF(EFMKFCOOEDN.rectTransform, GFInput.mousePosition, EFMKFCOOEDN.canvas.worldCamera, out ANDDEMIPBPJ);
			ANDDEMIPBPJ *= EFMKFCOOEDN.pixelsPerUnit;
			DFFIGFFNPIC.DFFIIHKLOJI dFFIIHKLOJI = EFMKFCOOEDN.JLPMIMFLNNN.GMBACJEEACH(ANDDEMIPBPJ);
			if (AKGCDHMEJNK != dFFIIHKLOJI)
			{
				if (AKGCDHMEJNK != null)
				{
					AKGCDHMEJNK?.APGHPGJBIKC();
				}
				AKGCDHMEJNK = dFFIIHKLOJI;
				if (AKGCDHMEJNK != null)
				{
					AKGCDHMEJNK.KBAIAMOGPAG();
				}
			}
		}
		else if (AKGCDHMEJNK != null)
		{
			AKGCDHMEJNK?.APGHPGJBIKC();
			AKGCDHMEJNK = null;
		}
	}

	public void OnPointerEnter(PointerEventData IKDKPBFGCLO)
	{
		PBGNLEHEPMN = true;
	}

	public static string PMPPMDLOMOA(string EFBNCCHMFCE)
	{
		StringBuilder stringBuilder = new StringBuilder();
		byte[] bytes = Encoding.UTF8.GetBytes(EFBNCCHMFCE);
		for (int i = 0; i < bytes.Length; i++)
		{
			stringBuilder.Append("%" + Convert.ToString(bytes[i], 16));
		}
		return stringBuilder.ToString();
	}

	public void EEOAEHHPBKD(bool IMBDBDFDNLH)
	{
		BPJBEKLAMDD = IMBDBDFDNLH;
	}
}
