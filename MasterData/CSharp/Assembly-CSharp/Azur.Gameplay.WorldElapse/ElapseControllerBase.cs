using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldElapse;

public abstract class ElapseControllerBase : IElapseController
{
	protected WorldElapseManager m_ElapseMgr => AzurWorld.WorldElapseMgr;

	public void Create(ElapseBox controllerBox)
	{
		OnCreate();
	}

	public bool NeedUpdate()
	{
		return false;
	}

	public void Update(float deltaTime)
	{
		OnUpdate();
	}

	public void Translate(EElapseTranslateEvent translate)
	{
		OnTranslate(translate);
	}

	public void Destroy()
	{
		OnDestroy();
	}

	public abstract void OnCreate();

	public abstract void OnTranslate(EElapseTranslateEvent translate);

	public abstract void OnUpdate();

	public abstract void OnDestroy();
}
