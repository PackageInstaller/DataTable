using UnityEngine;
using UnityEngine.UI;

public class AutoScrollTextComponent : MonoBehaviour
{
	public string _txt;

	private Text[] IFCLGFFBENA = new Text[2];

	private RectTransform ADGLLHEKEJD;

	private RectTransform EPDIEEMJAML;

	private float FBBLAJKLKKP;

	private float CKIMDIAEOPF;

	private float HDHLLONIKIJ;

	private float BDMEJIPLJLI;

	public float _speed = 0.8f;

	private bool GGPCNLGBNII;

	private bool DDEJHIAABPM = true;

	public bool _scroll;

	private float DGEFNBIEAGE;

	private float DCAPNIDPBNK;

	public string EFAOABPGIJN
	{
		set
		{
			_txt = value;
			DDEJHIAABPM = true;
			MEGBENKDIPG();
		}
	}

	private void Awake()
	{
		DDEJHIAABPM = true;
		EPDIEEMJAML = GetComponent<RectTransform>();
		ADGLLHEKEJD = transform.GetChild(0).GetComponent<RectTransform>();
		CKIMDIAEOPF = EPDIEEMJAML.rect.width - FBBLAJKLKKP;
		IFCLGFFBENA[0] = ADGLLHEKEJD.GetChild(0).GetComponent<Text>();
		IFCLGFFBENA[1] = ADGLLHEKEJD.GetChild(1).GetComponent<Text>();
		ADGLLHEKEJD.pivot = new Vector2(0f, 0.5f);
		IFCLGFFBENA[0].rectTransform.pivot = new Vector2(0f, 0.5f);
		IFCLGFFBENA[1].rectTransform.pivot = new Vector2(0f, 0.5f);
		IFCLGFFBENA[0].gameObject.GetComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
		IFCLGFFBENA[1].gameObject.GetComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
		GGPCNLGBNII = true;
	}

	private void MEGBENKDIPG()
	{
		if (GGPCNLGBNII && DDEJHIAABPM)
		{
			IFCLGFFBENA[0].text = _txt;
			IFCLGFFBENA[1].text = _txt;
			JFLGOFCBAEE();
			DDEJHIAABPM = false;
		}
	}

	private void Update()
	{
		if (!_scroll || !(Time.time > DCAPNIDPBNK))
		{
			return;
		}
		if (ADGLLHEKEJD.localPosition.x < -100000f)
		{
			JFLGOFCBAEE();
		}
		ADGLLHEKEJD.localPosition += Vector3.left * _speed;
		for (int i = 0; i < IFCLGFFBENA.Length; i++)
		{
			if (IFCLGFFBENA[i].rectTransform.localPosition.x + ADGLLHEKEJD.localPosition.x < DGEFNBIEAGE)
			{
				NJDLLHAENBB(i);
			}
		}
	}

	private void JFLGOFCBAEE()
	{
		DCAPNIDPBNK = Time.time + 0.5f;
		ADGLLHEKEJD.localPosition = new Vector2(EPDIEEMJAML.rect.xMin + 5f, ADGLLHEKEJD.localPosition.y);
		IFCLGFFBENA[0].rectTransform.localPosition = new Vector2(0f, IFCLGFFBENA[0].rectTransform.localPosition.y);
		LayoutRebuilder.ForceRebuildLayoutImmediate(IFCLGFFBENA[0].rectTransform);
		if (IFCLGFFBENA[0].rectTransform.rect.width > EPDIEEMJAML.rect.width)
		{
			Vector2 vector = new Vector2(0f - IFCLGFFBENA[0].rectTransform.rect.width + EPDIEEMJAML.rect.min.x, EPDIEEMJAML.rect.min.y);
			DGEFNBIEAGE = vector.x;
			HDHLLONIKIJ = IFCLGFFBENA[0].rectTransform.rect.width;
			BDMEJIPLJLI = HDHLLONIKIJ * 2f;
			IFCLGFFBENA[1].rectTransform.localPosition = IFCLGFFBENA[0].rectTransform.localPosition + Vector3.right * HDHLLONIKIJ;
			_scroll = true;
			IFCLGFFBENA[1].gameObject.SetActive(value: true);
		}
		else
		{
			IFCLGFFBENA[1].gameObject.SetActive(value: false);
			_scroll = false;
		}
	}

	private void Start()
	{
		MEGBENKDIPG();
	}

	private void NJDLLHAENBB(int JFDBEBMJNEE)
	{
		int num = Mathf.FloorToInt((0f - ADGLLHEKEJD.localPosition.x) / BDMEJIPLJLI);
		float num2 = (((0f - ADGLLHEKEJD.localPosition.x) % BDMEJIPLJLI > HDHLLONIKIJ) ? (BDMEJIPLJLI * (float)(num + 1)) : (BDMEJIPLJLI * (float)num));
		num2 += (float)JFDBEBMJNEE * HDHLLONIKIJ;
		IFCLGFFBENA[JFDBEBMJNEE].rectTransform.localPosition = new Vector2(num2, IFCLGFFBENA[JFDBEBMJNEE].rectTransform.localPosition.y);
	}
}
