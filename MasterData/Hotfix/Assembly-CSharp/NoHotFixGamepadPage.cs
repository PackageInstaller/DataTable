using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class NoHotFixGamepadPage : MonoBehaviour
{
	public NHOHAMCHPIJ layer;

	public List<PSGamepadButton> gamepadButtons = new List<PSGamepadButton>();

	public List<PSGamepadNavigable> gamepadNavs = new List<PSGamepadNavigable>();

	public List<Transform> ps5ShowObj = new List<Transform>();

	public List<Transform> ps5HideObj = new List<Transform>();

	private int MCABHKJINNH;

	private void Awake()
	{
		LHOJMEIKEBA();
		MCABHKJINNH = Time.frameCount;
	}

	public void LHOJMEIKEBA()
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			return;
		}
		foreach (Transform item in ps5ShowObj)
		{
			if (item != null)
			{
				item.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
		foreach (Transform item2 in ps5HideObj)
		{
			if (item2 != null)
			{
				item2.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	private void OnDisable()
	{
		NoHotfixGamepadRoot.IMEHFOJFKKB.HOPFIAADMHO(this);
	}

	private void PNJLIFDANML()
	{
		gamepadButtons.Clear();
		gamepadNavs.Clear();
		List<PSGamepadButton> collection = gameObject.GetComponentsInChildren<PSGamepadButton>(includeInactive: true).ToList();
		List<PSGamepadNavigable> collection2 = gameObject.GetComponentsInChildren<PSGamepadNavigable>(includeInactive: true).ToList();
		gamepadButtons.AddRange(collection);
		gamepadNavs.AddRange(collection2);
	}

	private void OnEnable()
	{
		MCABHKJINNH = Time.frameCount;
		NoHotfixGamepadRoot.IMEHFOJFKKB.KCAFJGLDCMK(this);
	}

	public void OKLKJLAPMGP()
	{
		_ = Time.frameCount - MCABHKJINNH;
		_ = 30;
	}
}
