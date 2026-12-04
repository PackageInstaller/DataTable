using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryAction_L2DEffect : StoryAction
{
	private string _effect;

	private Live2D _l2D;

	protected override bool OnInitialize(GameObject root, StoryActionData data)
	{
		base.OnInitialize(root, data);
		if (data is StoryActionData_L2DEffect storyActionData_L2DEffect)
		{
			_effect = storyActionData_L2DEffect.effect;
			return true;
		}
		return false;
	}

	protected override async UniTask OnStart(CancellationToken cancel)
	{
		await base.OnStart(cancel);
		int dynamic = GetDynamic<int>(EStoryActionDynamicKey.L2D);
		_l2D = Singleton<UniAnimModule>.Instance.Get<Live2D>(dynamic);
		Play(cancel);
	}

	private void Play(CancellationToken cancel)
	{
		if (_l2D != null && !string.IsNullOrEmpty(_effect))
		{
			if (_effect == "-1")
			{
				_l2D.HideEffect();
			}
			else
			{
				_l2D.PlayEffect(PathConstant.GetUIEffectPath(_effect)).Forget();
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		_l2D = null;
		_effect = null;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
