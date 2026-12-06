using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/GraphicObject/AdvGraphicObjectCustom2DComm")]
public class AdvGraphicObjectCustom2DComm : AdvGraphicObjectUguiBase
{
	private GameObject currentObject;

	private GameObject effectObj;

	public RectTransform LayerRect;

	public RawImage Effect;

	public RectTransform EffectRect;

	public AdvGraphicObject ChildObj { get; private set; }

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
			LayerRect = currentObject.transform.Find("TextureLayer2").GetComponent<RectTransform>();
			Effect = currentObject.GetComponentInChildren<RawImage>();
			EffectRect = Effect.GetComponent<RectTransform>();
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

	internal void SetChild(AdvGraphicObject childObj)
	{
		ChildObj = childObj;
	}

	internal void SetParent()
	{
		if (ChildObj.RenderObject is AdvGraphicObjectRenderTextureImage advGraphicObjectRenderTextureImage)
		{
			Effect.texture = advGraphicObjectRenderTextureImage.RenderTextureSpace.RenderTexture;
			RectTransform component = advGraphicObjectRenderTextureImage.RawImage.GetComponent<RectTransform>();
			if (component != null)
			{
				EffectRect.sizeDelta = component.sizeDelta;
				EffectRect.anchoredPosition = component.anchoredPosition;
			}
		}
		ChildObj.transform.SetParent(LayerRect, worldPositionStays: false);
	}

	internal virtual void ChangeResourceOnDrawSub(AdvGraphicInfo graphic)
	{
		IAdvGraphicObjectCustom[] componentsInChildren = GetComponentsInChildren<IAdvGraphicObjectCustom>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].ChangeResourceOnDrawSub(graphic);
		}
		componentsInChildren = ChildObj.TargetObject.GetComponentsInChildren<IAdvGraphicObjectCustom>();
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
		base.SetCommandArg(command, onComplete);
		IAdvGraphicObjectCustomCommand[] componentsInChildren = GetComponentsInChildren<IAdvGraphicObjectCustomCommand>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].SetCommandArg(command, onComplete);
		}
		componentsInChildren = ChildObj.TargetObject.GetComponentsInChildren<IAdvGraphicObjectCustomCommand>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].SetCommandArg(command, onComplete);
		}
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

	public unsafe AdvGraphicObjectCustom2DComm()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
	}
}
