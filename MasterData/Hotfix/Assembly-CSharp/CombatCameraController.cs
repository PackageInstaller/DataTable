using System;
using CommonFrameWork;
using UnityEngine;

public class CombatCameraController : MonoBehaviour
{
	private Camera NKAPEHMHMDB;

	private BAFJNBBPOKE JOCLPKEJGPM;

	private GameObject ANOGIKIKOBN;

	private Vector3 HEGBDKGFMGJ = Vector3.zero;

	private bool ICIMEGEECII;

	private void Start()
	{
		NKAPEHMHMDB = GameObject.FindWithTag("MainCamera").GetComponent<Camera>();
	}

	private void Update()
	{
		if (!ICIMEGEECII || Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD)
		{
			return;
		}
		Vector3 mousePosition = GFInput.mousePosition;
		if (!HOOBAJOKEHC(mousePosition))
		{
			return;
		}
		HEGBDKGFMGJ = mousePosition;
		if (Physics.Raycast(NKAPEHMHMDB.ScreenPointToRay(HEGBDKGFMGJ), out var hitInfo, 10000f, 1 << KBEBLHEANKM.HAPHCEENDBO))
		{
			if (hitInfo.transform.GetComponent<BAFJNBBPOKE>() != null)
			{
				if (JOCLPKEJGPM == null)
				{
					JOCLPKEJGPM = hitInfo.transform.GetComponent<BAFJNBBPOKE>();
					ANOGIKIKOBN = hitInfo.transform.gameObject;
					JOCLPKEJGPM.CMIDFJNIFCI();
				}
				else if (hitInfo.transform.GetComponent<BAFJNBBPOKE>() != JOCLPKEJGPM)
				{
					if (ANOGIKIKOBN != null && JOCLPKEJGPM != null)
					{
						JOCLPKEJGPM.DFGAHFKOMDE();
					}
					JOCLPKEJGPM = hitInfo.transform.GetComponent<BAFJNBBPOKE>();
					ANOGIKIKOBN = hitInfo.transform.gameObject;
					JOCLPKEJGPM.CMIDFJNIFCI();
				}
			}
			else if (JOCLPKEJGPM != null && ANOGIKIKOBN != null)
			{
				JOCLPKEJGPM.DFGAHFKOMDE();
				JOCLPKEJGPM = null;
				ANOGIKIKOBN = null;
			}
		}
		else if (JOCLPKEJGPM != null && ANOGIKIKOBN != null)
		{
			JOCLPKEJGPM.DFGAHFKOMDE();
			JOCLPKEJGPM = null;
			ANOGIKIKOBN = null;
		}
	}

	private bool HOOBAJOKEHC(Vector3 HENACIEJGML)
	{
		if (Math.Abs(HENACIEJGML.x - HEGBDKGFMGJ.x) < 0.01f && Math.Abs(HENACIEJGML.y - HEGBDKGFMGJ.y) < 0.01f && Math.Abs(HENACIEJGML.z - HEGBDKGFMGJ.z) < 0.01f)
		{
			return false;
		}
		return true;
	}

	public void ABDJHMBFMBN(bool NMBFAHLNFFF)
	{
		ICIMEGEECII = NMBFAHLNFFF;
		if (!NMBFAHLNFFF && JOCLPKEJGPM != null)
		{
			if (ANOGIKIKOBN != null)
			{
				JOCLPKEJGPM.DFGAHFKOMDE();
				ANOGIKIKOBN = null;
			}
			JOCLPKEJGPM = null;
		}
	}
}
