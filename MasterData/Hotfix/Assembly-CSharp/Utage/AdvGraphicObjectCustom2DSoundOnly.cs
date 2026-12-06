using System;
using CommonFrameWork;
using CriWare;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/GraphicObject/AdvGraphicObjectCustom2DSoundOnly")]
public class AdvGraphicObjectCustom2DSoundOnly : AdvGraphicObjectUguiBase
{
	private GameObject currentObject;

	public Transform Wave;

	private GameObject effectObj;

	protected override Material Material { get; set; }

	protected override void AddGraphicComponentOnInit()
	{
	}

	internal override bool CheckFailedCrossFade(AdvGraphicInfo grapic)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Unknown opcode: 0xC7*/;
	}

	internal override void ChangeResourceOnDraw(AdvGraphicInfo grapic, float fadeTime, float delay, Action onComplete, EaseType easeType)
	{
		if (LastResource != grapic)
		{
			currentObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(grapic.File.Path);
			foreach (Transform item in currentObject.transform)
			{
				switch (GameRoot.Instance.AdapterPlatform)
				{
				case JNPNBDMGFKB.JEJPLLIPMBJ.Mobile:
					if (item.name.EndsWith("PC"))
					{
						item.gameObject.SetActive(value: false);
					}
					break;
				case JNPNBDMGFKB.JEJPLLIPMBJ.PC:
					if (item.name.EndsWith("Mobile"))
					{
						item.gameObject.SetActive(value: false);
					}
					break;
				}
			}
			Vector3 localPosition = currentObject.transform.localPosition;
			Vector3 localEulerAngles = currentObject.transform.localEulerAngles;
			Vector3 localScale = currentObject.transform.localScale;
			currentObject.transform.SetParent(transform);
			currentObject.transform.localPosition = localPosition;
			currentObject.transform.localScale = localScale;
			currentObject.transform.localEulerAngles = localEulerAngles;
			Canvas componentInChildren = currentObject.GetComponentInChildren<Canvas>();
			if (componentInChildren != null)
			{
				componentInChildren.gameObject.transform.localPosition = Vector3.zero;
			}
			LHNGKALMHLN.LBANOHBGCPI(currentObject, gameObject.layer);
			ChangeResourceOnDrawSub(grapic);
			Wave = currentObject.transform.Find("Canvas/Wave");
			currentObject.gameObject.SetActive(value: false);
		}
		if (LastResource == null)
		{
			ParentObject.FadeIn(fadeTime, delay, () =>
			{
				currentObject.gameObject.SetActive(value: true);
			}, onComplete, easeType);
		}
		else
		{
			onComplete?.Invoke();
		}
	}

	internal virtual void ChangeResourceOnDrawSub(AdvGraphicInfo graphic)
	{
		IAdvGraphicObjectCustom[] componentsInChildren = GetComponentsInChildren<IAdvGraphicObjectCustom>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].ChangeResourceOnDrawSub(graphic);
		}
	}

	internal override void OnEffectColorsChange(AdvEffectColor color)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and F4
		//IL_0015: Invalid comparison between Unknown and F4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d->IL001d: Incompatible stack heights: 2 vs 0
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_000e: Stack underflow*/ < 0.18659686f)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_0017: Stack underflow*/ >= 4.1497636E-08f)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0019: Stack underflow*/ != /*Error near IL_0019: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001b: Stack underflow*/ > /*Error near IL_001b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_001c: Stack underflow*// /*Error near IL_001c: Stack underflow*/;
			/*Error near IL_001c: ldarg 3 (out-of-bounds)*/;
		}
		checked
		{
			_ = /*Error near IL_001e: Stack underflow*/* /*Error near IL_001e: Stack underflow*/;
			/*Error near IL_001e: Read out of bounds.*/;
		}
	}

	internal override void SetCommandArg(AdvCommand command, Action onComplete)
	{
		if (!bool.TryParse(AdvCharacterInfo.ParsePatternOnly(command), out var result))
		{
			result = true;
		}
		AdvGraphicObjectCustom2DSoundOnly[] componentsInChildren = Engine.GraphicManager.gameObject.GetComponentsInChildren<AdvGraphicObjectCustom2DSoundOnly>();
		foreach (AdvGraphicObjectCustom2DSoundOnly advGraphicObjectCustom2DSoundOnly in componentsInChildren)
		{
			if (!(advGraphicObjectCustom2DSoundOnly.Wave != null))
			{
				continue;
			}
			if (advGraphicObjectCustom2DSoundOnly.Equals(this))
			{
				advGraphicObjectCustom2DSoundOnly.Wave.gameObject.SetActive(result);
				if (result)
				{
					AdvEngineController.IMEHFOJFKKB.OKCDJDLCAGH.GAHCMIAPJCD += OnAtomSourceSet;
				}
				else
				{
					AdvEngineController.IMEHFOJFKKB.OKCDJDLCAGH.GAHCMIAPJCD -= OnAtomSourceSet;
				}
			}
			else
			{
				AdvEngineController.IMEHFOJFKKB.OKCDJDLCAGH.GAHCMIAPJCD -= OnAtomSourceSet;
				advGraphicObjectCustom2DSoundOnly.Wave.gameObject.SetActive(value: false);
			}
		}
		if (!result)
		{
			AdvEngineController.IMEHFOJFKKB.IGNNHHJGMAI(IDJOLHPECMD: true);
		}
		onComplete?.Invoke();
	}

	private void OnAtomSourceSet(CriAtomSource obj)
	{
		AdvEngineController.IMEHFOJFKKB.IGNNHHJGMAI(IDJOLHPECMD: false);
		if (Wave == null)
		{
			Debug.LogWarning("找不到Canvas/Wave的gameObject");
		}
		else
		{
			Wave.GetComponent<AudioSpectrum>().IOPMAIBIDCI(obj);
		}
		AdvEngineController.IMEHFOJFKKB.OKCDJDLCAGH.GAHCMIAPJCD -= OnAtomSourceSet;
	}

	private void OnDestroy()
	{
		if (currentObject != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(currentObject);
		}
		if (effectObj != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(effectObj);
			effectObj = null;
		}
	}

	public unsafe AdvGraphicObjectCustom2DSoundOnly()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
	}
}
