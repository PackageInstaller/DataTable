using Spine;
using Spine.Unity;
using UnityEngine;

public class SpineAlphaListener : HotBehaviour
{
	private Slot _slot;

	private bool _getSlotSuccess;

	private CallBackFloat _alphaChangeListener;

	public static void AddListener(GameObject spine, CallBackFloat callback)
	{
		SpineAlphaListener spineAlphaListener = spine.RequireHotComponent<SpineAlphaListener>();
		spineAlphaListener.AddListenerInternal(callback);
	}

	private void AddListenerInternal(CallBackFloat callback)
	{
		SkeletonAnimation component = GetComponent<SkeletonAnimation>();
		_slot = component.skeleton.Slots.Items[0];
		_getSlotSuccess = _slot != null && callback != null;
		_alphaChangeListener = callback;
	}

	public override void Update()
	{
		if (_getSlotSuccess)
		{
			_alphaChangeListener(_slot.GetColor().a);
		}
	}
}
