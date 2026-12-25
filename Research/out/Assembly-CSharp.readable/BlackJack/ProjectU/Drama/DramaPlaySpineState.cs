using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Drama;

public class DramaPlaySpineState : DramaBase
{
	private int m_dramaSpineId;

	private float m_fadeTime;

	private bool m_isSPineStateLoop;

	private SpineActor m_spineActor;

	private string m_soundEffectName;

	private string m_stateName;

	private float mfDuration = 1f;

	private float mfTick;

	public override bool TryGet(string p1, ref bool p2)
	{
		if (p1 != null && p1 == "isSpineStateLoop")
		{
			p2 = m_isSPineStateLoop;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override bool TryGet(string p1, ref int p2)
	{
		if (p1 != null && p1 == "dramaSpineId")
		{
			p2 = m_dramaSpineId;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override bool TryGet(string p1, ref float p2)
	{
		switch (p1)
		{
		case "duration":
			p2 = mfDuration;
			return true;
		case "fadeTime":
			p2 = m_fadeTime;
			return true;
		default:
			return base.TryGet(p1, ref p2);
		}
	}

	public override void Set(string p1, bool p2)
	{
		if (p1 != null && p1 == "isSpineStateLoop")
		{
			m_isSPineStateLoop = p2;
		}
		base.Set(p1, p2);
	}

	public override void Set(string p1, int p2)
	{
		if (p1 != null && p1 == "dramaSpineId")
		{
			m_dramaSpineId = p2;
		}
		base.Set(p1, p2);
	}

	public override void Set(string p1, float p2)
	{
		switch (p1)
		{
		case "duration":
			mfDuration = p2;
			break;
		case "fadeTime":
			m_fadeTime = p2;
			break;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		TryGet("soundEffectName", ref m_soundEffectName);
		TryGet("stateName", ref m_stateName);
		return base.ParseData();
	}

	protected override void OnStart()
	{
		m_spineActor = Singleton<DramaSpineManager>.Instance.GetContainer(m_dramaSpineId).SpineActor;
		if (!m_spineActor)
		{
			Debug.LogError($"找不到dramaSpine id:{m_dramaSpineId}");
			mbCheckEnd = true;
		}
		else
		{
			m_spineActor.Init();
			m_spineActor.Play(m_stateName, m_fadeTime, m_isSPineStateLoop);
			AudioPlayUtility.PlaySoundIndependently(m_soundEffectName);
		}
		base.OnStart();
	}

	protected override void OnTick(float p1)
	{
		mfTick += p1;
		if (mfTick > mfDuration)
		{
			mbCheckEnd = true;
		}
	}
}
