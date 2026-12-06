using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/GraphicObject/AdvGraphicObjectParticle")]
public class AdvGraphicObjectParticle : AdvGraphicObjectPrefabBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public AdvGraphicObjectParticle _003C_003E4__this;

		public Action onStart;

		public _003C_003Ec__DisplayClass9_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CStop_003Eb__0()
		{
			_003C_003E4__this.GetComponentInChildren<ParticleSystem>(includeInactive: true).Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
			if (onStart != null)
			{
				onStart();
			}
		}
	}

	protected ParticleSystem[] ParticleArray { get; set; }

	public override void Init(AdvGraphicObject parentObject)
	{
		base.Init(parentObject);
		parentObject.gameObject.AddComponent<ParticleAutomaticDestroyer>();
	}

	protected override void ChangeResourceOnDrawSub(AdvGraphicInfo grapic)
	{
		RectTransform component = GetComponent<RectTransform>();
		component.anchorMin = Vector2.zero;
		component.anchorMax = Vector2.one;
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
		if (currentObject.transform.childCount > 0)
		{
			for (int i = 0; i < currentObject.transform.childCount; i++)
			{
				Transform child = currentObject.transform.GetChild(i);
				if (child.name.EndsWith("_pc"))
				{
					child.gameObject.SetActive(GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC);
				}
				else if (child.name.EndsWith("_mobile"))
				{
					child.gameObject.SetActive(GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
				}
			}
		}
		SetSortingOrder(Layer.Canvas.sortingOrder, Layer.Canvas.sortingLayerName);
	}

	protected void SetSortingOrder(int sortingOrder, string sortingLayerName)
	{
		ParticleArray = currentObject.GetComponentsInChildren<ParticleSystem>();
		ParticleSystem[] particleArray = ParticleArray;
		for (int i = 0; i < particleArray.Length; i++)
		{
			Renderer component = particleArray[i].GetComponent<Renderer>();
			component.sortingOrder += sortingOrder;
			component.sortingLayerName += sortingLayerName;
		}
	}

	internal override void OnEffectColorsChange(AdvEffectColor color)
	{
		_ = (bool)currentObject;
	}

	private void FadInOut(ParticleSystem particle, float alpha)
	{
		ParticleSystem.MainModule main = particle.main;
		Color color = main.startColor.color;
		color.a = alpha;
		main.startColor = color;
	}

	internal void Stop(AdvParticleStopType stopType, float fadeTime, float delay, Action onStart, Action onComplete)
	{
		_003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass9_0();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.onStart = onStart;
		IAdvGraphicObjectParticleController componentInChildren = GetComponentInChildren<IAdvGraphicObjectParticleController>();
		if (componentInChildren == null)
		{
			if (stopType != AdvParticleStopType.Clear && stopType == AdvParticleStopType.StopEmitting)
			{
				ParentObject.FadeOut(fadeTime, delay, () =>
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.GetComponentInChildren<ParticleSystem>(includeInactive: true).Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
					if (CS_0024_003C_003E8__locals6.onStart != null)
					{
						CS_0024_003C_003E8__locals6.onStart();
					}
				}, onComplete, EaseType.Linear);
			}
			else
			{
				ParentObject.FadeOut(fadeTime, delay, CS_0024_003C_003E8__locals6.onStart, onComplete, EaseType.Linear);
			}
		}
		else
		{
			componentInChildren.Stop(stopType);
		}
	}

	internal void SkipStop()
	{
		if (ParentObject.FadeOutTimer.IsPlaying)
		{
			ParentObject.FadeOutTimer.SkipToEnd();
		}
	}

	internal override void Scale(AdvGraphicInfo graphic, bool force = false)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ != checked((byte)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	internal bool EnableSave()
	{
		return GetComponentInChildren<IAdvGraphicObjectParticleController>()?.EnableSave ?? true;
	}

	internal override void SetCommandArg(AdvCommand command, Action onComplete)
	{
		float num = command.ParseCellOptional(AdvColumnName.Arg5, 1f);
		transform.localScale = Vector3.one * num;
		int num2 = command.ParseCellOptional(AdvColumnName.Arg4, -1);
		if ((float)num2 > -1f)
		{
			ParticleArray = currentObject.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
			ParticleSystem[] particleArray = ParticleArray;
			for (int i = 0; i < particleArray.Length; i++)
			{
				Renderer component = particleArray[i].GetComponent<Renderer>();
				component.sortingOrder = num2;
				component.sortingLayerName = Layer.Canvas.sortingLayerName;
			}
		}
	}

	internal void SetForceSortingOrder(int sortingOrder)
	{
		ParticleArray = currentObject.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		ParticleSystem[] particleArray = ParticleArray;
		for (int i = 0; i < particleArray.Length; i++)
		{
			Renderer component = particleArray[i].GetComponent<Renderer>();
			component.sortingOrder = sortingOrder;
			component.sortingLayerName = Layer.Canvas.sortingLayerName;
		}
	}

	public AdvGraphicObjectParticle()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}
}
