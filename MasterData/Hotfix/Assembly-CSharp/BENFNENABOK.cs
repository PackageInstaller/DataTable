using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF.DarKov.OutsideMap;
using UnityEngine;
using UnityEngine.UI;

internal sealed class BENFNENABOK : IDisposable
{
	private readonly AIKLLLOGGOI KNBFCIFPLDD;

	private readonly OutsideMapInput EMHHAGBGEJE;

	private readonly ScrollRect CFHNCMNJMGE;

	private readonly Dictionary<uint, float> OOLFJAPHHDK = new Dictionary<uint, float>();

	private readonly Vector3[] FCALHPLEJPK = new Vector3[4];

	private string JLCGABGBLLM;

	private float GNHFPOEJGHD = 1f;

	private float PBELNIOCOKO;

	private float BIAKADFHLGG;

	private BKGIAHOFACG KLACBCEDCCH;

	private readonly Action<float> CLFEAFOLDCN;

	private readonly Func<Vector3?> NEABHGFPLOO;

	private int OKCDOBJGFPB;

	private int MJAPFHMEDJB;

	private float HILPFIJKBOA;

	private string LLFGPGFHHHD;

	private bool OGJKFKBIPGI;

	[CompilerGenerated]
	private bool DHEODBMEOKD__BackingField;

	public NNGHJAJIFFM LNODJAJCKKC
	{
		get
		{
			if (KLACBCEDCCH != null)
			{
				return ONADOHNODHD.LNODJAJCKKC(GNHFPOEJGHD, KLACBCEDCCH.FFAHJOPCPBL.HILCOLJHMNG, KLACBCEDCCH.FFAHJOPCPBL.DOLOKNHEMDK);
			}
			return NNGHJAJIFFM.Level3;
		}
	}

	public bool GHBBPPICJHA
	{
		[CompilerGenerated]
		get
		{
			return DHEODBMEOKD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHEODBMEOKD__BackingField = value;
		}
	}

	private void LAJGMNINCHK()
	{
		OKCDOBJGFPB = 0;
		MJAPFHMEDJB = 0;
	}

	public BENFNENABOK(AIKLLLOGGOI BBMNEBPFMPL, Action<float> CNOGNGAFNCC, Func<Vector3?> LOJMOMILEDD)
	{
		KNBFCIFPLDD = BBMNEBPFMPL;
		CLFEAFOLDCN = CNOGNGAFNCC;
		NEABHGFPLOO = LOJMOMILEDD;
		CFHNCMNJMGE = BBMNEBPFMPL.IBMBJBBKDIA.GetComponent<ScrollRect>();
		CFHNCMNJMGE?.StopMovement();
		EMHHAGBGEJE = BBMNEBPFMPL.IBMBJBBKDIA.gameObject.AddComponent<OutsideMapInput>();
		EMHHAGBGEJE.ABBPJDGKBJH = ABBPJDGKBJH;
		EMHHAGBGEJE.CPKMPFHDBDO = CPKMPFHDBDO;
		EMHHAGBGEJE.HKECNELAPPM = HKECNELAPPM;
		EMHHAGBGEJE.OKLKJLAPMGP = OCPJLFBLCPN;
		EMHHAGBGEJE.GKJPMNAEEOP = LAJGMNINCHK;
		BBMNEBPFMPL.LPBELJFFCCI.onClick.AddListener(LPBELJFFCCI);
		BBMNEBPFMPL.BKADHEHNIML.onClick.AddListener(BKADHEHNIML);
		BBMNEBPFMPL.CJNELGOOCBB.onValueChanged.AddListener(FKGILGIAGAD);
		BBMNEBPFMPL.LPBELJFFCCI.FEKHJKFFPAE.AddListener(PAKBCPLADAG);
		BBMNEBPFMPL.LPBELJFFCCI.HGLPLLCIFCM.AddListener(BLBBCNKIGGP);
		BBMNEBPFMPL.LPBELJFFCCI.JMEGNLBOCJG.AddListener(BLBBCNKIGGP);
		BBMNEBPFMPL.BKADHEHNIML.FEKHJKFFPAE.AddListener(BFHLCOJIMBL);
		BBMNEBPFMPL.BKADHEHNIML.HGLPLLCIFCM.AddListener(CJELOBEMCJG);
		BBMNEBPFMPL.BKADHEHNIML.JMEGNLBOCJG.AddListener(CJELOBEMCJG);
	}

	private void CPKMPFHDBDO(float LNMBPJHDCHD)
	{
		float num = ONADOHNODHD.KFECICENIMF(LNMBPJHDCHD);
		if (num != 0f)
		{
			FKGILGIAGAD(GNHFPOEJGHD + num);
		}
	}

	private void OCPJLFBLCPN()
	{
		if (GHBBPPICJHA && !OGJKFKBIPGI && !Mathf.Approximately(BIAKADFHLGG, EMHHAGBGEJE.NNKANAIHFAK))
		{
			KNDNIBJBJDM();
			IDALGJOHECG(Vector3.zero);
		}
		FHJOONNEDNL();
	}

	public void EBKKGGGKCDH(bool KBMCMMKGLBK)
	{
		OGJKFKBIPGI = KBMCMMKGLBK;
		if (KBMCMMKGLBK)
		{
			LAJGMNINCHK();
			CFHNCMNJMGE?.StopMovement();
		}
	}

	private Vector3 ADALEIIFECK()
	{
		Vector3? vector = NEABHGFPLOO?.Invoke();
		if (vector.HasValue && IPLFACELEGI(vector.Value))
		{
			return KNBFCIFPLDD.FPNONOHPDHI.TransformPoint(PNANMBHNGHC(vector.Value));
		}
		return KNBFCIFPLDD.IBMBJBBKDIA.TransformPoint(JIBMBGJINAG());
	}

	private Vector2 JIBMBGJINAG()
	{
		Rect rect = KNBFCIFPLDD.IBMBJBBKDIA.rect;
		KNBFCIFPLDD.HICJNMGJJIB.GetWorldCorners(FCALHPLEJPK);
		float num = Mathf.Clamp(KNBFCIFPLDD.IBMBJBBKDIA.InverseTransformPoint(FCALHPLEJPK[0]).x - 30f, rect.xMin, rect.xMax);
		return new Vector2((rect.xMin + num) * 0.5f, rect.center.y);
	}

	private void BFHLCOJIMBL()
	{
		ECHKJFDMPKF(-1);
	}

	public bool IPLFACELEGI(Vector3 OPADFCOKLIM)
	{
		if (!GHBBPPICJHA)
		{
			return false;
		}
		Vector3 position = KNBFCIFPLDD.FPNONOHPDHI.TransformPoint(PNANMBHNGHC(OPADFCOKLIM));
		Vector2 vector = KNBFCIFPLDD.IBMBJBBKDIA.InverseTransformPoint(position);
		Rect rect = KNBFCIFPLDD.IBMBJBBKDIA.rect;
		float num = JIBMBGJINAG().x * 2f - rect.xMin;
		if (vector.x >= rect.xMin && vector.x <= num && vector.y >= rect.yMin)
		{
			return vector.y <= rect.yMax;
		}
		return false;
	}

	private void KNDNIBJBJDM()
	{
		Vector2 sizeDelta = KNBFCIFPLDD.HKNPMDEDDLE.rectTransform.sizeDelta;
		float f = KNBFCIFPLDD.NGKDJOAJPGD.localEulerAngles.z * ((float)Math.PI / 180f);
		float num = Mathf.Abs(Mathf.Cos(f));
		float num2 = Mathf.Abs(Mathf.Sin(f));
		Vector2 vector = new Vector2(sizeDelta.x * num + sizeDelta.y * num2, sizeDelta.x * num2 + sizeDelta.y * num) * GNHFPOEJGHD;
		Vector2 size = KNBFCIFPLDD.IBMBJBBKDIA.rect.size;
		float num3 = Mathf.Max(0f, Mathf.Max(size.x - vector.x, size.y - vector.y) * 0.5f);
		BIAKADFHLGG = EMHHAGBGEJE.NNKANAIHFAK;
		float num4 = (num3 + BIAKADFHLGG) / (Mathf.Max(GNHFPOEJGHD, 0.01f) * (num + num2));
		GODCMECOLLJ(num4);
		KNBFCIFPLDD.NGKDJOAJPGD.sizeDelta = sizeDelta + Vector2.one * (num4 * 2f);
	}

	private Vector2 DPPMJLCMFLB(Vector2 IMBDBDFDNLH)
	{
		Rect rect = KNBFCIFPLDD.FPNONOHPDHI.rect;
		return new Vector2((IMBDBDFDNLH.x - KNBFCIFPLDD.FPNONOHPDHI.pivot.x) * rect.width, (IMBDBDFDNLH.y - KNBFCIFPLDD.FPNONOHPDHI.pivot.y) * rect.height);
	}

	private void ABBPJDGKBJH(Vector2 FEJNILNCPEL, Vector2 BHPNAHLMIHE, Camera NBKOHMKKJII)
	{
		if (GHBBPPICJHA && !OGJKFKBIPGI && RectTransformUtility.ScreenPointToLocalPointInRectangle(KNBFCIFPLDD.IBMBJBBKDIA, FEJNILNCPEL, NBKOHMKKJII, out var localPoint) && RectTransformUtility.ScreenPointToLocalPointInRectangle(KNBFCIFPLDD.IBMBJBBKDIA, BHPNAHLMIHE, NBKOHMKKJII, out var localPoint2))
		{
			KNBFCIFPLDD.NGKDJOAJPGD.anchoredPosition += localPoint2 - localPoint;
		}
	}

	private void BKADHEHNIML()
	{
		MDMKCFDEAFA(-1);
	}

	private void KLLDFBDAADE(float IMBDBDFDNLH)
	{
		GNHFPOEJGHD = Mathf.Clamp(IMBDBDFDNLH, KLACBCEDCCH.FFAHJOPCPBL.HILCOLJHMNG, KLACBCEDCCH.FFAHJOPCPBL.DOLOKNHEMDK);
		OOLFJAPHHDK.set_Item(KLACBCEDCCH.DKFNAKMCHAF.regionId, GNHFPOEJGHD);
		KNBFCIFPLDD.NGKDJOAJPGD.localScale = Vector3.one * GNHFPOEJGHD;
		KNDNIBJBJDM();
		KNBFCIFPLDD.CJNELGOOCBB.SetValueWithoutNotify(GNHFPOEJGHD);
		CLFEAFOLDCN?.Invoke(ONADOHNODHD.AEMFKJBMCCO(GNHFPOEJGHD));
	}

	private void FKGILGIAGAD(float IMBDBDFDNLH)
	{
		if (GHBBPPICJHA)
		{
			if (OGJKFKBIPGI)
			{
				KNBFCIFPLDD.CJNELGOOCBB.SetValueWithoutNotify(GNHFPOEJGHD);
				return;
			}
			Vector3 vector = ADALEIIFECK();
			Vector3 position = KNBFCIFPLDD.NGKDJOAJPGD.InverseTransformPoint(vector);
			KLLDFBDAADE(IMBDBDFDNLH);
			IDALGJOHECG(vector - KNBFCIFPLDD.NGKDJOAJPGD.TransformPoint(position));
		}
	}

	private void GODCMECOLLJ(float LIAJHOKAFPH)
	{
		Vector2 vector = Vector2.one * ((LIAJHOKAFPH - PBELNIOCOKO) * 2f);
		foreach (RectTransform item in KNBFCIFPLDD.NGKDJOAJPGD)
		{
			item.sizeDelta -= vector;
		}
		PBELNIOCOKO = LIAJHOKAFPH;
	}

	private void MDMKCFDEAFA(int MAFGBGEHLBJ)
	{
		if (MJAPFHMEDJB == MAFGBGEHLBJ)
		{
			MJAPFHMEDJB = 0;
		}
		else
		{
			FKGILGIAGAD(GNHFPOEJGHD + 0.1f * (float)MAFGBGEHLBJ);
		}
	}

	public void MCAMCPMBPID(BKGIAHOFACG OFFJPDGKNDL)
	{
		LAJGMNINCHK();
		KLACBCEDCCH = OFFJPDGKNDL;
		GHBBPPICJHA = OFFJPDGKNDL != null && OFFJPDGKNDL.PCPFALMGEFF && OFFJPDGKNDL.FFAHJOPCPBL.HINKHPHGKJN;
		string text = (GHBBPPICJHA ? OFFJPDGKNDL.FFAHJOPCPBL.JEJNADDGAPN : null);
		if (text != JLCGABGBLLM)
		{
			if (KNBFCIFPLDD.HKNPMDEDDLE.sprite != null && JLCGABGBLLM != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(KNBFCIFPLDD.HKNPMDEDDLE.sprite);
			}
			KNBFCIFPLDD.HKNPMDEDDLE.sprite = null;
			JLCGABGBLLM = null;
			if (!string.IsNullOrEmpty(text))
			{
				Sprite sprite = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(text);
				KNBFCIFPLDD.HKNPMDEDDLE.sprite = sprite;
				if (sprite != null)
				{
					JLCGABGBLLM = text;
				}
			}
		}
		GHBBPPICJHA &= KNBFCIFPLDD.HKNPMDEDDLE.sprite != null;
		string text2 = $"OutsidePresentation region={OFFJPDGKNDL?.DKFNAKMCHAF.regionId ?? 0} regionPresent={OFFJPDGKNDL != null} unlocked={OFFJPDGKNDL?.PCPFALMGEFF ?? false} hasMapInfo={OFFJPDGKNDL?.FFAHJOPCPBL.HINKHPHGKJN ?? false} requestedSprite={OFFJPDGKNDL?.FFAHJOPCPBL.JEJNADDGAPN} spriteLoaded={KNBFCIFPLDD.HKNPMDEDDLE.sprite != null} visible={GHBBPPICJHA}";
		if (LLFGPGFHHHD != text2)
		{
			LLFGPGFHHHD = text2;
			NFAIGNKEFFH.CMHFCBLMKEL(text2);
		}
		KNBFCIFPLDD.IBMBJBBKDIA.gameObject.SetActive(GHBBPPICJHA);
		KNBFCIFPLDD.CHCOPDEBMHM.gameObject.SetActive(GHBBPPICJHA);
		KNBFCIFPLDD.ABHGJBEMOIL.gameObject.SetActive(!GHBBPPICJHA);
		if (!GHBBPPICJHA)
		{
			KNBFCIFPLDD.ICGKECHBJBJ.text = ((OFFJPDGKNDL == null || !OFFJPDGKNDL.PCPFALMGEFF) ? "尚未解锁该区域" : "暂无地图信号");
			return;
		}
		KNBFCIFPLDD.NGKDJOAJPGD.sizeDelta = KNBFCIFPLDD.HKNPMDEDDLE.rectTransform.sizeDelta;
		KNBFCIFPLDD.NGKDJOAJPGD.anchoredPosition = Vector2.zero;
		float iMBDBDFDNLH = (OOLFJAPHHDK.TryGetValue(OFFJPDGKNDL.DKFNAKMCHAF.regionId, out var value) ? value : OFFJPDGKNDL.FFAHJOPCPBL.HILCOLJHMNG);
		KNBFCIFPLDD.CJNELGOOCBB.onValueChanged.RemoveListener(FKGILGIAGAD);
		try
		{
			KNBFCIFPLDD.CJNELGOOCBB.minValue = OFFJPDGKNDL.FFAHJOPCPBL.HILCOLJHMNG;
			KNBFCIFPLDD.CJNELGOOCBB.maxValue = OFFJPDGKNDL.FFAHJOPCPBL.DOLOKNHEMDK;
			KNBFCIFPLDD.CJNELGOOCBB.wholeNumbers = false;
			KLLDFBDAADE(iMBDBDFDNLH);
		}
		finally
		{
			KNBFCIFPLDD.CJNELGOOCBB.onValueChanged.AddListener(FKGILGIAGAD);
		}
		JBLDKOBKKOJ(new Vector2(0.5f, 0.5f));
	}

	public void Dispose()
	{
		KNBFCIFPLDD.LPBELJFFCCI.onClick.RemoveListener(LPBELJFFCCI);
		KNBFCIFPLDD.BKADHEHNIML.onClick.RemoveListener(BKADHEHNIML);
		KNBFCIFPLDD.CJNELGOOCBB.onValueChanged.RemoveListener(FKGILGIAGAD);
		KNBFCIFPLDD.LPBELJFFCCI.FEKHJKFFPAE.RemoveListener(PAKBCPLADAG);
		KNBFCIFPLDD.LPBELJFFCCI.HGLPLLCIFCM.RemoveListener(BLBBCNKIGGP);
		KNBFCIFPLDD.LPBELJFFCCI.JMEGNLBOCJG.RemoveListener(BLBBCNKIGGP);
		KNBFCIFPLDD.BKADHEHNIML.FEKHJKFFPAE.RemoveListener(BFHLCOJIMBL);
		KNBFCIFPLDD.BKADHEHNIML.HGLPLLCIFCM.RemoveListener(CJELOBEMCJG);
		KNBFCIFPLDD.BKADHEHNIML.JMEGNLBOCJG.RemoveListener(CJELOBEMCJG);
		LAJGMNINCHK();
		EMHHAGBGEJE.ABBPJDGKBJH = null;
		EMHHAGBGEJE.CPKMPFHDBDO = null;
		EMHHAGBGEJE.HKECNELAPPM = null;
		EMHHAGBGEJE.OKLKJLAPMGP = null;
		EMHHAGBGEJE.GKJPMNAEEOP = null;
		AIKLLLOGGOI.KPIOLAAEAEJ(EMHHAGBGEJE);
		CFHNCMNJMGE?.StopMovement();
		KNBFCIFPLDD.NGKDJOAJPGD.sizeDelta -= Vector2.one * (PBELNIOCOKO * 2f);
		GODCMECOLLJ(0f);
		if (KNBFCIFPLDD.HKNPMDEDDLE.sprite != null && JLCGABGBLLM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(KNBFCIFPLDD.HKNPMDEDDLE.sprite);
		}
		KNBFCIFPLDD.HKNPMDEDDLE.sprite = null;
	}

	public void EGFFAEIHEPD(Vector2 OPADFCOKLIM)
	{
		KNBFCIFPLDD.NGKDJOAJPGD.anchoredPosition = OPADFCOKLIM;
		if (GHBBPPICJHA)
		{
			KLLDFBDAADE(GNHFPOEJGHD);
			IDALGJOHECG(Vector3.zero);
		}
	}

	private void JBLDKOBKKOJ(Vector2 OPADFCOKLIM)
	{
		Vector3 vector = KNBFCIFPLDD.FPNONOHPDHI.TransformPoint(DPPMJLCMFLB(OPADFCOKLIM));
		IDALGJOHECG(KNBFCIFPLDD.IBMBJBBKDIA.TransformPoint(JIBMBGJINAG()) - vector);
	}

	private void CJELOBEMCJG()
	{
		if (OKCDOBJGFPB == -1)
		{
			OKCDOBJGFPB = 0;
		}
	}

	private void ECHKJFDMPKF(int MAFGBGEHLBJ)
	{
		if (!OGJKFKBIPGI)
		{
			OKCDOBJGFPB = MAFGBGEHLBJ;
			MJAPFHMEDJB = 0;
			HILPFIJKBOA = Time.unscaledTime + 0.4f;
		}
	}

	private void PAKBCPLADAG()
	{
		ECHKJFDMPKF(1);
	}

	private void IDALGJOHECG(Vector3 JAKIEOLINEF)
	{
		EOBPMBFIDFG.FEEJPOONKEC(CFHNCMNJMGE, KNBFCIFPLDD.NGKDJOAJPGD, JAKIEOLINEF, FCALHPLEJPK);
	}

	private void LPBELJFFCCI()
	{
		MDMKCFDEAFA(1);
	}

	public void BHKOIFOOOLB(Vector3 OPADFCOKLIM)
	{
		if (GHBBPPICJHA)
		{
			Vector3 vector = KNBFCIFPLDD.FPNONOHPDHI.TransformPoint(PNANMBHNGHC(OPADFCOKLIM));
			IDALGJOHECG(KNBFCIFPLDD.IBMBJBBKDIA.TransformPoint(JIBMBGJINAG()) - vector);
		}
	}

	private void HKECNELAPPM(float HIEIONGJBHK)
	{
		if (HIEIONGJBHK > 0f && !Mathf.Approximately(HIEIONGJBHK, 1f))
		{
			FKGILGIAGAD(GNHFPOEJGHD * HIEIONGJBHK);
		}
	}

	private void BLBBCNKIGGP()
	{
		if (OKCDOBJGFPB == 1)
		{
			OKCDOBJGFPB = 0;
		}
	}

	private void FHJOONNEDNL()
	{
		if (GHBBPPICJHA && !OGJKFKBIPGI && OKCDOBJGFPB != 0 && !(Time.unscaledTime < HILPFIJKBOA))
		{
			FKGILGIAGAD(GNHFPOEJGHD + 0.1f * (float)OKCDOBJGFPB);
			MJAPFHMEDJB = OKCDOBJGFPB;
			HILPFIJKBOA = Time.unscaledTime + 0.1f;
		}
	}

	public Vector2 PNANMBHNGHC(Vector3 OPADFCOKLIM)
	{
		if (KLACBCEDCCH == null)
		{
			return Vector2.zero;
		}
		return DPPMJLCMFLB(KLACBCEDCCH.FFAHJOPCPBL.AICHLLLHMPC(OPADFCOKLIM));
	}
}
