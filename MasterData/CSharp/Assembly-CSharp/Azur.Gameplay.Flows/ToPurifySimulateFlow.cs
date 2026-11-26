using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using UnityEngine;

namespace Azur.Gameplay.Flows;

public class ToPurifySimulateFlow : BaseFlow
{
	protected override async UniTask OnStart()
	{
		ServiceProxy.Instance.Get<MoveService>().IsCanEnableSend(canSend: false);
		LoadingAdapter.SetLoadingUIVisible(visible: true);
		UIManager.BackToRoot();
		await UniTask.WaitForSeconds(0.6f);
		CameraManager.ActivateTactics(ECameraType.NewWorld);
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.LateCutWorldStart);
	}

	protected override void OnUpdate()
	{
		LoadingAdapter.SyncLoadingProgress(Progress);
	}

	protected override void OnComplete()
	{
		LoadingAdapter.SetLoadingUIVisible(visible: false);
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.CutWorldComplete);
		CreateLight();
		ServiceProxy.Instance.Get<MoveService>().IsCanEnableSend(canSend: true);
	}

	private void CreateLight()
	{
		if (GameObject.Find("PurifyLight") == null)
		{
			GameObject gameObject = new GameObject("PurifyLight");
			gameObject.transform.position = new Vector3(0f, 50f, 0f);
			gameObject.transform.rotation = Quaternion.Euler(new Vector3(90f, 0f, 0f));
			Light light = gameObject.AddComponent<Light>();
			light.type = LightType.Directional;
			light.intensity = 1f;
		}
	}
}
