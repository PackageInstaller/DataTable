using Azur.Core.MMap;
using Azur.Gameplay.UI;
using Azur.Gameplay.UI.Interact;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.Flows;

public class EnterGameFlow : BaseFlow
{
	protected override async UniTask OnStart()
	{
		JsonSerializeHelper.AddExporters();
		LoginMovieHelper.PauseLoginMovie().Forget();
		LoadingAdapter.SetLoadingUIVisible(visible: true);
		MMapManager.InitializeOnLoading();
		await UniTask.WaitForSeconds(0.6f);
	}

	protected override void OnComplete()
	{
		base.OnComplete();
		Resources.UnloadUnusedAssets();
		AzurWorld.Instance.EnterWorld();
		UIManager.Open<PageInteractive>();
	}
}
