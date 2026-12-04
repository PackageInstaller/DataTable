using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryAction_L2DExpression : StoryAction
{
	private string _expression;

	private Live2D _l2D;

	protected override bool OnInitialize(GameObject root, StoryActionData data)
	{
		base.OnInitialize(root, data);
		if (data is StoryActionData_L2DExpression storyActionData_L2DExpression)
		{
			_expression = storyActionData_L2DExpression.expression;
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
		if (_l2D != null)
		{
			_l2D.PlayExpression(_expression);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		_expression = null;
		_l2D = null;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
