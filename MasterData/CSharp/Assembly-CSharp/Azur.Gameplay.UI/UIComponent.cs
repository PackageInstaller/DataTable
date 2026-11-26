namespace Azur.Gameplay.UI;

public abstract class UIComponent : IUIEntity, IDestroy
{
	public IUIEntity parent { get; set; }

	public abstract void OnReset();

	public void Destroy()
	{
		OnReset();
	}

	public T GetParent<T>() where T : class, IUIEntity
	{
		return parent as T;
	}
}
