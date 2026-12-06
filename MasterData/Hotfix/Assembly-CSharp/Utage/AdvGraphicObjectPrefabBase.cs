using System;
using System.IO;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

namespace Utage;

public abstract class AdvGraphicObjectPrefabBase : AdvGraphicBase
{
	private enum SaveType
	{
		Animator,
		Other
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public float delay;

		public AdvGraphicObjectPrefabBase _003C_003E4__this;

		public _003C_003Ec__DisplayClass8_0()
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

		internal void _003CChangeResourceOnDraw_003Eb__0()
		{
			if (delay > 0f)
			{
				_003C_003E4__this.currentObject.gameObject.SetActive(value: true);
			}
		}
	}

	protected GameObject currentObject;

	private Animator animator;

	private const int Version = 1;

	private string AnimationStateName { get; set; }

	public override void Init(AdvGraphicObject parentObject)
	{
		AnimationStateName = "";
		base.Init(parentObject);
	}

	internal override bool CheckFailedCrossFade(AdvGraphicInfo grapic)
	{
		if (IsOnlyChangeAnimationState(grapic))
		{
			return false;
		}
		return true;
	}

	internal override void ChangeResourceOnDraw(AdvGraphicInfo grapic, float fadeTime, float delay, Action onComplete, EaseType easeType)
	{
		_003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass8_0();
		CS_0024_003C_003E8__locals6.delay = delay;
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (!IsOnlyChangeAnimationState(grapic))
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
			LHNGKALMHLN.LBANOHBGCPI(currentObject, gameObject.layer);
			if (CS_0024_003C_003E8__locals6.delay > 0f)
			{
				currentObject.gameObject.SetActive(value: false);
			}
			animator = GetComponentInChildren<Animator>();
			ChangeResourceOnDrawSub(grapic);
		}
		if (LastResource == null)
		{
			ParentObject.FadeIn(fadeTime, CS_0024_003C_003E8__locals6.delay, () =>
			{
				if (CS_0024_003C_003E8__locals6.delay > 0f)
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.currentObject.gameObject.SetActive(value: true);
				}
			}, onComplete, easeType);
		}
		else
		{
			onComplete?.Invoke();
		}
	}

	protected virtual bool IsOnlyChangeAnimationState(AdvGraphicInfo grapic)
	{
		if (LastResource == null)
		{
			return false;
		}
		if (LastResource == grapic)
		{
			return true;
		}
		if (LastResource.File == grapic.File && LastResource.AnimationState != grapic.AnimationState)
		{
			return true;
		}
		return false;
	}

	protected abstract void ChangeResourceOnDrawSub(AdvGraphicInfo grapic);

	internal override void Scale(AdvGraphicInfo graphic, bool force = false)
	{
		transform.localScale = graphic.Scale * Layer.Manager.PixelsToUnits;
	}

	internal override void Alignment(Alignment alignment, AdvGraphicInfo graphic)
	{
		transform.localPosition = graphic.Position;
	}

	internal override void Flip(bool flipX, bool flipY)
	{
	}

	internal override void SetCommandArg(AdvCommand command, Action onComplete)
	{
		string animationStateName = GetAnimationStateName(command);
		float fadeTime = command.ParseCellOptional(AdvColumnName.Arg6, 0.2f);
		float delay = command.ParseCellOptional(AdvColumnName.Arg7, 0f);
		ChangeAnimationState(animationStateName, fadeTime, delay);
	}

	internal override void ChangeAnimationState(string animationStateName, float fadeTime, float delay)
	{
		AnimationStateName = animationStateName;
		if (string.IsNullOrEmpty(AnimationStateName))
		{
			return;
		}
		if ((bool)animator)
		{
			animator.CrossFadeInFixedTime(AnimationStateName, fadeTime);
			return;
		}
		Animation componentInChildren = GetComponentInChildren<Animation>();
		if (componentInChildren != null)
		{
			componentInChildren.CrossFade(AnimationStateName, fadeTime);
		}
	}

	private string GetAnimationStateName(AdvCommand command)
	{
		if (!string.IsNullOrEmpty(LastResource.AnimationState))
		{
			return LastResource.AnimationState;
		}
		return AdvCharacterInfo.ParsePatternOnly(command);
	}

	private bool IsAnimationState(string patternName)
	{
		if (string.IsNullOrEmpty(patternName))
		{
			return false;
		}
		if ((bool)animator)
		{
			int layerCount = animator.layerCount;
			for (int i = 0; i < layerCount; i++)
			{
				if (animator.HasState(i, Animator.StringToHash(patternName)))
				{
					return true;
				}
			}
		}
		else
		{
			Animation componentInChildren = GetComponentInChildren<Animation>();
			if (componentInChildren != null)
			{
				foreach (AnimationState item in componentInChildren)
				{
					if (item.name == patternName)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public override void RuleFadeIn(AdvEngine engine, AdvTransitionArgs data, Action onComplete)
	{
		Debug.LogError(gameObject.name + " is not support RuleFadeIn", gameObject);
		onComplete?.Invoke();
	}

	public override void RuleFadeOut(AdvEngine engine, AdvTransitionArgs data, Action onComplete)
	{
		Debug.LogError(gameObject.name + " is not support RuleFadeOut", gameObject);
		onComplete?.Invoke();
	}

	public override void Write(BinaryWriter writer)
	{
		writer.Write(1);
		if (animator != null)
		{
			writer.Write(SaveType.Animator.ToString());
			int layerCount = animator.layerCount;
			writer.Write(layerCount);
			for (int i = 0; i < layerCount; i++)
			{
				AnimatorStateInfo animatorStateInfo = (animator.IsInTransition(i) ? animator.GetNextAnimatorStateInfo(i) : animator.GetCurrentAnimatorStateInfo(i));
				writer.Write(animatorStateInfo.fullPathHash);
				writer.Write(animatorStateInfo.normalizedTime);
			}
		}
		else
		{
			writer.Write(SaveType.Other.ToString());
			writer.Write(AnimationStateName);
		}
	}

	public override void Read(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		if (num < 0 || num > 1)
		{
			Debug.LogError(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.UnknownVersion, num));
			return;
		}
		string value = reader.ReadString();
		switch ((SaveType)Enum.Parse(typeof(SaveType), value))
		{
		case SaveType.Animator:
		{
			int num2 = reader.ReadInt32();
			for (int i = 0; i < num2; i++)
			{
				int stateNameHash = reader.ReadInt32();
				int layer = i;
				float normalizedTime = reader.ReadSingle();
				animator.Play(stateNameHash, layer, normalizedTime);
			}
			break;
		}
		default:
		{
			string animationState = reader.ReadString();
			ChangeAnimationState(animationState, 0f, 0f);
			break;
		}
		}
	}

	private void OnDestroy()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(currentObject);
	}

	protected AdvGraphicObjectPrefabBase()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
