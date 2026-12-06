using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SuperScrollView;

public class ClickEventListener : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
{
	private Action<GameObject> ONJAKFFLEIC;

	private Action<GameObject> PFANFJEHDCJ;

	private Action<GameObject> EJCAJCKBBKJ;

	private Action<GameObject> ACHCAHHJAPP;

	private bool FCMNIMOBKHC;

	public bool AOIGGMGMOLK => FCMNIMOBKHC;

	public void DDFHHAPKALE(Action<GameObject> BKAAJALFCPE)
	{
		ACHCAHHJAPP = BKAAJALFCPE;
	}

	public void MBMEOLAIAAD(Action<GameObject> BKAAJALFCPE)
	{
		PFANFJEHDCJ = BKAAJALFCPE;
	}

	public void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		FCMNIMOBKHC = false;
		if (ACHCAHHJAPP != null)
		{
			ACHCAHHJAPP(gameObject);
		}
	}

	public static ClickEventListener GMBACJEEACH(GameObject BPNAMLNEDMJ)
	{
		ClickEventListener clickEventListener = BPNAMLNEDMJ.GetComponent<ClickEventListener>();
		if (clickEventListener == null)
		{
			clickEventListener = BPNAMLNEDMJ.AddComponent<ClickEventListener>();
		}
		return clickEventListener;
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		FCMNIMOBKHC = true;
		if (EJCAJCKBBKJ != null)
		{
			EJCAJCKBBKJ(gameObject);
		}
	}

	public void LNFNHNPBBBN(Action<GameObject> BKAAJALFCPE)
	{
		EJCAJCKBBKJ = BKAAJALFCPE;
	}

	public void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.clickCount == 2)
		{
			if (PFANFJEHDCJ != null)
			{
				PFANFJEHDCJ(gameObject);
			}
		}
		else if (ONJAKFFLEIC != null)
		{
			ONJAKFFLEIC(gameObject);
		}
	}

	public void OLLIFGMIINN(Action<GameObject> BKAAJALFCPE)
	{
		ONJAKFFLEIC = BKAAJALFCPE;
	}
}
