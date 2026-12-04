using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryAction_Flip : StoryAction
{
	private int flipValue;

	protected override bool OnInitialize(GameObject root, StoryActionData data)
	{
		if (data is StoryActionData_Flip storyActionData_Flip)
		{
			flipValue = storyActionData_Flip.flipValue;
			return true;
		}
		return false;
	}

	protected override async UniTask OnStart(CancellationToken cancel)
	{
		await base.OnStart(cancel);
		Vector3 localScale = root.transform.localScale;
		if (flipValue == 0)
		{
			localScale.x = 0f - localScale.x;
		}
		else
		{
			localScale.x = Mathf.Abs(localScale.x) * (float)flipValue;
		}
		root.transform.localScale = new Vector3(localScale.x, localScale.y, localScale.z);
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}

	public override void OnReset()
	{
		base.OnReset();
		flipValue = 0;
	}
}
