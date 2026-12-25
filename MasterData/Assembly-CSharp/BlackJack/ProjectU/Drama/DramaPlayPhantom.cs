using BlackJack.ProjectU.Battle;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaPlayPhantom : DramaBase
{
	private float mfDuration = 1f;

	private GameObject mGameObject;

	public override bool TryGet(string p1, ref float p2)
	{
		if (p1 != null && p1 == "duration")
		{
			p2 = mfDuration;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, float p2)
	{
		if (p1 != null && p1 == "duration")
		{
			mfDuration = p2;
		}
		base.Set(p1, p2);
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

	protected override void OnTick(float p1)
	{
		mbCheckEnd = true;
	}
}
