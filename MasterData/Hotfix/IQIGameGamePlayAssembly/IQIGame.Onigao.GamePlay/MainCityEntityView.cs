using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class MainCityEntityView : Entity
{
	private EntityVisibilityController _visibility;

	public override uint MaxStore => 100u;

	public override void OnGetFromPool()
	{
		base.OnGetFromPool();
	}

	public override void OnLoadComplete()
	{
		base.OnLoadComplete();
		_visibility = gameObject.GetComponent<EntityVisibilityController>();
		if (_visibility == null)
		{
			_visibility = gameObject.AddComponent<EntityVisibilityController>();
		}
		_visibility.Initialize();
	}

	public void SetTemporarilyHidden(bool hidden)
	{
		_visibility?.SetHidden(hidden);
	}

	public override void OnPutBackToPool()
	{
		_visibility?.SetHidden(hidden: false);
		base.OnPutBackToPool();
	}

	public override void OnReset()
	{
		_visibility = null;
		base.OnReset();
	}
}
