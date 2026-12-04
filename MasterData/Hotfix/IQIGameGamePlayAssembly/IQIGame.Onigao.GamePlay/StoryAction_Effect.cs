using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryAction_Effect : StoryAction
{
	private string _effectName;

	private int _bindPoint;

	private bool _remove;

	private int _sortingOrder;

	protected override bool OnInitialize(GameObject root, StoryActionData data)
	{
		base.OnInitialize(root, data);
		if (data is StoryActionData_Effect storyActionData_Effect && !string.IsNullOrEmpty(storyActionData_Effect.effect))
		{
			_effectName = storyActionData_Effect.effect;
			_bindPoint = storyActionData_Effect.bindPoint;
			_remove = storyActionData_Effect.remove;
			_sortingOrder = storyActionData_Effect.sortingOrder;
			return true;
		}
		return false;
	}

	protected override async UniTask OnStart(CancellationToken cancel)
	{
		await base.OnStart(cancel);
		UIStory curUI = Singleton<StoryManager>.Instance.playController.curUI;
		if (_remove)
		{
			curUI.HideEffect(root, _effectName);
			return;
		}
		GameObject dynamic = GetDynamic<GameObject>(EStoryActionDynamicKey.ModelRoot);
		Transform transform = ((dynamic != null) ? dynamic.transform : root.transform);
		if (_bindPoint > 0)
		{
			transform = BindPointUtil.GetBindPoint(_bindPoint, transform);
		}
		ExCanvas dynamic2 = GetDynamic<ExCanvas>(EStoryActionDynamicKey.ExCanvas);
		curUI.ShowEffect(root, transform, _effectName, dynamic2.sortingLayerName, dynamic2.sortingOrder + _sortingOrder).Forget();
	}

	public override void OnReset()
	{
		base.OnReset();
		_effectName = null;
		_bindPoint = 0;
		_remove = false;
		_sortingOrder = 0;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
