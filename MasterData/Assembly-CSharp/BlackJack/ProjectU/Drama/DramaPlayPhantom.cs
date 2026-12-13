using BlackJack.ProjectU.Battle;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaPlayPhantom : DramaBase
{
	private float mfDuration = 1f;

	private GameObject mGameObject;

	public override bool TryGet(string _1, ref float _1)
	{
		if (_1 != null && _1 == "duration")
		{
			_1 = mfDuration;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, float _1)
	{
		if (_1 != null && _1 == "duration")
		{
			mfDuration = _1;
		}
		base.Set(_1, _1);
	}

	public override bool ParseData()
	{
		base.ParseData();
		return TryGet("root", ref mGameObject);
	}

	protected override void OnStart()
	{
		if ((bool)mGameObject)
		{
			PhantomSpawner component = mGameObject.GetComponent<PhantomSpawner>();
			if (component != null)
			{
				component.CreatePhantom(mfDuration);
			}
		}
		base.OnStart();
	}

	protected override void OnTick(float _1)
	{
		mbCheckEnd = true;
	}
}
