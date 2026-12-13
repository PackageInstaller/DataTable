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

	public override bool TryGet(string _1, ref bool _1)
	{
		if (_1 != null && _1 == "isSpineStateLoop")
		{
			_1 = m_isSPineStateLoop;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override bool TryGet(string _1, ref int _1)
	{
		if (_1 != null && _1 == "dramaSpineId")
		{
			_1 = m_dramaSpineId;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override bool TryGet(string _1, ref float _1)
	{
		switch (_1)
		{
		case "duration":
			_1 = mfDuration;
			return true;
		case "fadeTime":
			_1 = m_fadeTime;
			return true;
		default:
			return base.TryGet(_1, ref _1);
		}
	}

	public override void Set(string _1, bool _1)
	{
		if (_1 != null && _1 == "isSpineStateLoop")
		{
			m_isSPineStateLoop = _1;
		}
		base.Set(_1, _1);
	}

	public override void Set(string _1, int _1)
	{
		if (_1 != null && _1 == "dramaSpineId")
		{
			m_dramaSpineId = _1;
		}
		base.Set(_1, _1);
	}

	public override void Set(string _1, float _1)
	{
		switch (_1)
		{
		case "duration":
			mfDuration = _1;
			break;
		case "fadeTime":
			m_fadeTime = _1;
			break;
		}
		base.Set(_1, _1);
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

	protected override void OnTick(float _1)
	{
		mfTick += _1;
		if (mfTick > mfDuration)
		{
			mbCheckEnd = true;
		}
	}
}
