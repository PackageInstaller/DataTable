using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public abstract class EffectLoadingController : ILoadingController, IReusableClass
{
	private LoadingEffectEntityView _effectEntity;

	private bool enable;

	protected abstract string effectPath { get; }

	public uint MaxStore => 1u;

	private LoadingEffectEntityView effectEntity
	{
		get
		{
			return _effectEntity;
		}
		set
		{
			if (_effectEntity != null)
			{
				LoadingEffectEntityView loadingEffectEntityView = _effectEntity;
				_effectEntity = null;
				loadingEffectEntityView.Put();
			}
			_effectEntity = value;
		}
	}

	public void Start(string customBgPath)
	{
		enable = true;
		PlayLoadingEffect().Forget();
	}

	private async UniTaskVoid PlayLoadingEffect()
	{
		if (effectEntity == null)
		{
			ManagerCenter.Entity.EnableGroup(6);
			effectEntity = ManagerCenter.Entity.Get(effectPath, 6) as LoadingEffectEntityView;
		}
		if (await effectEntity.Load() != EntityLoadState.Error && effectEntity != null && !enable)
		{
			FreeEffectEntity();
		}
	}

	public void UpdateProgress(float ratio)
	{
	}

	public void End()
	{
		enable = false;
		FreeEffectEntity();
	}

	public void OnReset()
	{
		End();
	}

	private void FreeEffectEntity()
	{
		effectEntity = null;
	}
}
