using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIEntityView : Entity
{
	public Animator animator;

	public RawImage[] rawImage;

	public override uint MaxStore => 5u;

	public override void OnLoadComplete()
	{
		Transform transform = base.transform.Find("model");
		if ((bool)transform && animator == null)
		{
			animator = transform.GetComponent<Animator>();
		}
		if (rawImage == null)
		{
			rawImage = base.transform.GetComponentsInChildren<RawImage>();
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		animator = null;
		rawImage = null;
	}
}
