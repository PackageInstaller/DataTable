using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaHideGameObject : DramaBase
{
	private GameObject msGameObject;

	private float msDuration;

	public DramaAttachType m_attachType;

	public override bool TryGet(string _1, ref float _1)
	{
		if (_1 != null && _1 == "Duration")
		{
			_1 = msDuration;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public bool TryGet(string _1, ref GameObject _1)
	{
		if (_1 != null && _1 == "GameObject")
		{
			_1 = msGameObject;
			if (_1 == null)
			{
				base.TryGet(_1, ref _1);
			}
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public bool TryGet(string _1, ref DramaAttachType _1)
	{
		if (_1 != null && _1 == "attachType")
		{
			_1 = m_attachType;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, float _1)
	{
		if (_1 != null && _1 == "Duration")
		{
			msDuration = _1;
		}
		base.Set(_1, _1);
	}

	public void Set(string _1, GameObject _1)
	{
		if (_1 != null && _1 == "GameObject")
		{
			msGameObject = _1;
		}
		base.Set(_1, _1);
	}

	public override bool ParseData()
	{
		bool result = TryGet("GameObject", ref msGameObject);
		base.ParseData();
		return result;
	}

	protected override void OnStart()
	{
		if (msGameObject != null)
		{
			msGameObject.SetActiveSafely(_1: false);
		}
		else
		{
			mbCheckEnd = true;
		}
		base.OnStart();
	}

	protected override void OnTick(float _1)
	{
		if (!IsEnd())
		{
			msDuration -= _1;
			if (msDuration <= 0f)
			{
				mbCheckEnd = true;
				msGameObject.SetActiveSafely(_1: true);
			}
		}
	}
}
