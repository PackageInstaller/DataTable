using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DarKov.UI;

public class DarkovJoystick : JoystickBase, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler, ICancelHandler, ICanvasRaycastFilter
{
	private readonly EventTriggerListener.MKKABAFOKPK GJIGLPJEMGJ = new EventTriggerListener.MKKABAFOKPK();

	private PointerEventData BANEOIFLENH;

	private bool HGPABIMDCEM;

	public int minMovePixel = 4;

	private int BMAKJCOOAEO;

	[CompilerGenerated]
	private Func<Vector2, Camera, bool> DJCOGFOGJNB__BackingField;

	public bool OCIOEKODNBC => GJIGLPJEMGJ.EOAGPJHAOKC;

	public Func<Vector2, Camera, bool> OKGPBAEAKEB
	{
		[CompilerGenerated]
		get
		{
			return DJCOGFOGJNB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DJCOGFOGJNB__BackingField = value;
		}
	}

	public event Action<PointerEventData> GEKEECDGBHE;

	public event Action<PointerEventData> OGPPADOCPNK;

	public event Action<PointerEventData, bool> ANEEKBCOOPH;

	public void MBKGKJIFEKB()
	{
		HBEFJMGGNJM(null, BKMIANIDEKC: true);
	}

	void IPointerUpHandler.OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		if (GJIGLPJEMGJ.DFNBBNLPCJJ(IKDKPBFGCLO))
		{
			HBEFJMGGNJM(IKDKPBFGCLO, GJIGLPJEMGJ.KBDLKCCAOKG());
		}
	}

	private void OnApplicationFocus(bool FACMABGMPMI)
	{
		if (!FACMABGMPMI)
		{
			HBEFJMGGNJM(null, BKMIANIDEKC: true);
		}
	}

	public bool IsRaycastLocationValid(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		if (OKGPBAEAKEB != null)
		{
			return OKGPBAEAKEB(HOCCILHDMBC, PKONBMECNDM);
		}
		return true;
	}

	void IPointerDownHandler.OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO != null && IsRaycastLocationValid(IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera) && GJIGLPJEMGJ.DDIJJIGFKNO(IKDKPBFGCLO))
		{
			BANEOIFLENH = IKDKPBFGCLO;
			HGPABIMDCEM = false;
			BMAKJCOOAEO = minMovePixel * minMovePixel;
			GEKEECDGBHE?.Invoke(IKDKPBFGCLO);
			if (GJIGLPJEMGJ.EOAGPJHAOKC)
			{
				OnPointerDown.Invoke(IKDKPBFGCLO.position);
			}
		}
	}

	void IDragHandler.OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (!GJIGLPJEMGJ.DFNBBNLPCJJ(IKDKPBFGCLO))
		{
			return;
		}
		BANEOIFLENH = IKDKPBFGCLO;
		OGPPADOCPNK?.Invoke(IKDKPBFGCLO);
		if (!GJIGLPJEMGJ.EOAGPJHAOKC)
		{
			return;
		}
		if (!HGPABIMDCEM)
		{
			if (IKDKPBFGCLO.delta.sqrMagnitude < (float)BMAKJCOOAEO)
			{
				return;
			}
			HGPABIMDCEM = true;
		}
		OnValueChanged.Invoke(IKDKPBFGCLO.position);
	}

	private void OnDisable()
	{
		HBEFJMGGNJM(null, BKMIANIDEKC: true);
	}

	private void HBEFJMGGNJM(PointerEventData IKDKPBFGCLO, bool BKMIANIDEKC)
	{
		if (GJIGLPJEMGJ.EOAGPJHAOKC)
		{
			Vector2 arg = GJIGLPJEMGJ.BMPKMJAHGJB;
			PointerEventData arg2 = IKDKPBFGCLO ?? BANEOIFLENH;
			BANEOIFLENH = null;
			GJIGLPJEMGJ.GGMBBFPLMHH();
			HGPABIMDCEM = false;
			ANEEKBCOOPH?.Invoke(arg2, BKMIANIDEKC);
			OnPointerUp.Invoke(arg);
		}
	}

	private void OnApplicationPause(bool KCILNKKMMAA)
	{
		if (KCILNKKMMAA)
		{
			HBEFJMGGNJM(null, BKMIANIDEKC: true);
		}
	}

	public void OnCancel(BaseEventData IKDKPBFGCLO)
	{
		HBEFJMGGNJM(null, BKMIANIDEKC: true);
	}
}
