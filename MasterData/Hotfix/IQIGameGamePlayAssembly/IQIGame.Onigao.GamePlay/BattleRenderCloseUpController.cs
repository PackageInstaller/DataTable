using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class BattleRenderCloseUpController : BattleRenderBaseController
{
	private bool _active;

	private bool _inCloseup;

	protected override void OnDispose()
	{
		base.OnDispose();
		if (_active)
		{
			Singleton<CommonVideoPlayManager>.Instance.StopVideo();
		}
		_active = false;
	}

	public async UniTaskVoid OnCloseUp(CloseUpParam param)
	{
		_inCloseup = true;
		if (Singleton<BattleManager>.Instance.ctrl.data.skipCloseUp)
		{
			_active = true;
			DeActive(param);
		}
	}

	private void DeActive(CloseUpParam param)
	{
		if (_active)
		{
			param.unit.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent).JumpCloseUpEnd();
			_active = false;
		}
		_inCloseup = false;
	}

	protected override void OnBeforeRestart(BattleEnterPOD result)
	{
		if (_active)
		{
			Singleton<CommonVideoPlayManager>.Instance.StopVideo();
		}
		_active = false;
		_inCloseup = false;
	}

	public void CloseUpEnd()
	{
		_inCloseup = false;
	}
}
