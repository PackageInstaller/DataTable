using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaHideGameObject : DramaBase
{
	private GameObject msGameObject;

	private float msDuration;

	public DramaAttachType m_attachType;

	public override bool TryGet(string p1, ref float p2)
	{
		if (p1 != null && p1 == "Duration")
		{
			p2 = msDuration;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public bool TryGet(string p1, ref GameObject p2)
	{
		if (p1 != null && p1 == "GameObject")
		{
			p2 = msGameObject;
			if (p2 == null)
			{
				base.TryGet(p1, ref p2);
			}
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public bool TryGet(string p1, ref DramaAttachType p2)
	{
		if (p1 != null && p1 == "attachType")
		{
			p2 = m_attachType;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, float p2)
	{
		if (p1 != null && p1 == "Duration")
		{
			msDuration = p2;
		}
		base.Set(p1, p2);
	}

	public void Set(string p1, GameObject p2)
	{
		if (p1 != null && p1 == "GameObject")
		{
			msGameObject = p2;
		}
		base.Set(p1, p2);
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
			msGameObject.SetActiveSafely(p2: false);
		}
		else
		{
			mbCheckEnd = true;
		}
		base.OnStart();
	}

	protected override void OnTick(float p1)
	{
		if (!IsEnd())
		{
			msDuration -= p1;
			if (msDuration <= 0f)
			{
				mbCheckEnd = true;
				msGameObject.SetActiveSafely(p2: true);
			}
		}
	}
}
