using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace GFUI;

public class GFAudioButton : Button
{
	private bool NOJIDDGECEP;

	public bool isLongPress;

	private bool KINMGBIPKGF;

	public UnityEvent onLongPress;

	private bool BINNLEPMMHP;

	private float PEKNHGKFNFP;

	private bool PMDKIEGFLCM;

	[SerializeField]
	private float m_LongPressDuration = 0.2f;

	public float longPressDuration = 0.2f;

	[FormerlySerializedAs("m_AudioOption")]
	[SerializeField]
	private BtnAudioOption audioOption;

	public BtnAudioOption MPIFEHFLDML => audioOption;

	public override void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		if (!isLongPress)
		{
			base.OnPointerClick(IKDKPBFGCLO);
			LNBIGIABFNH(BKPLNOOAKGM.CLICK);
		}
	}

	private void AFPPCEHHGML()
	{
		CGBMGEDJEOK.OBOBBICCALA(MPIFEHFLDML.AudioId);
	}

	private void LNBIGIABFNH(BKPLNOOAKGM JBPAOBCDJEO)
	{
		if (MPIFEHFLDML.AudioId != 0 && MPIFEHFLDML.PlayType == JBPAOBCDJEO)
		{
			CGBMGEDJEOK.HOJGFFBKCPA(MPIFEHFLDML.AudioId);
		}
	}

	public override void OnPointerEnter(PointerEventData IKDKPBFGCLO)
	{
		base.OnPointerEnter(IKDKPBFGCLO);
		PMDKIEGFLCM = false;
	}

	public override void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		base.OnPointerUp(IKDKPBFGCLO);
		if (isLongPress && KINMGBIPKGF)
		{
			AFPPCEHHGML();
		}
		else if (!PMDKIEGFLCM)
		{
			LNBIGIABFNH(BKPLNOOAKGM.UP);
		}
		NOJIDDGECEP = false;
		KINMGBIPKGF = false;
	}

	private void MBIGAANMPDI()
	{
		KINMGBIPKGF = true;
		onLongPress?.Invoke();
		LNBIGIABFNH(BKPLNOOAKGM.LONGPRESS);
	}

	private void Update()
	{
		if (isLongPress && NOJIDDGECEP && !KINMGBIPKGF && NOJIDDGECEP && Time.realtimeSinceStartup - PEKNHGKFNFP >= longPressDuration)
		{
			MBIGAANMPDI();
		}
	}

	public override void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		base.OnPointerDown(IKDKPBFGCLO);
		LNBIGIABFNH(BKPLNOOAKGM.DOWN);
		NOJIDDGECEP = true;
		KINMGBIPKGF = false;
		PEKNHGKFNFP = Time.realtimeSinceStartup;
	}

	public override void OnPointerExit(PointerEventData IKDKPBFGCLO)
	{
		base.OnPointerExit(IKDKPBFGCLO);
		NOJIDDGECEP = false;
		PMDKIEGFLCM = true;
	}
}
