using System.Runtime.CompilerServices;
using DarkSpace;
using UnityEngine;

public class UIAniEventReceive : GF2MonoBaseComp
{
	[CompilerGenerated]
	private readonly global::OCKAAAOJGID<DzUIAniEvent> MFGLKNOGPGL__BackingField = new global::OCKAAAOJGID<DzUIAniEvent>();

	private Animator JODIKCJCEIP;

	public global::OCKAAAOJGID<DzUIAniEvent> HCMCKJBDNGG
	{
		[CompilerGenerated]
		get
		{
			return MFGLKNOGPGL__BackingField;
		}
	}

	public bool JPMMPKGAGIC()
	{
		int layerCount = JODIKCJCEIP.layerCount;
		string text = "ReceiveDzUIAniEvent";
		int num = 1;
		for (int i = 0; i < layerCount; i++)
		{
			AnimatorClipInfo[] currentAnimatorClipInfo = JODIKCJCEIP.GetCurrentAnimatorClipInfo(i);
			foreach (AnimatorClipInfo animatorClipInfo in currentAnimatorClipInfo)
			{
				AnimationEvent[] events = animatorClipInfo.clip.events;
				foreach (AnimationEvent animationEvent in events)
				{
					if (text == animationEvent.functionName && animationEvent.intParameter == num)
					{
						return true;
					}
					ICGIBJMKKJL.HCACLDKOOCC($"aniEvent = {animationEvent.functionName} objectReferenceParameter = {animationEvent.objectReferenceParameter} {animationEvent.stringParameter}");
				}
			}
		}
		return false;
	}

	public void OnDestroy()
	{
		HCMCKJBDNGG.CLKGDNFMIEO();
	}

	private void ReceiveDzUIAniEvent(DzUIAniEvent dzUiEvent)
	{
		HCMCKJBDNGG.KPOBJBNKLJP(dzUiEvent);
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		JODIKCJCEIP = GetComponent<Animator>();
	}
}
