using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using UnityEngine;

public class DramaUnitTest : MonoBehaviour
{
	private DramaSequenceProcessAction mSequence;

	public DramaSequenceAnimationWrap mAnimDrama;

	private void Awake()
	{
		TaskManager.CreateTaskManager();
	}

	private void Start()
	{
		mSequence = new DramaSequenceProcessAction();
		ActionProcessCameraShake actionProcessCameraShake = new ActionProcessCameraShake(10001);
		actionProcessCameraShake.m_duration = 2f;
		actionProcessCameraShake.m_amplitude = 1f;
		actionProcessCameraShake.m_frequency = 10;
		mSequence.CreateDrama(actionProcessCameraShake);
		DramaBase dramaBase = mSequence.CreateDrama(DramaBase.E_DramaType.E_TimeDelay);
		dramaBase.Set("duration", 2f);
		dramaBase.ParseData();
		ActionProcessCameraFade actionProcessCameraFade = new ActionProcessCameraFade(10003);
		actionProcessCameraFade.m_duration = 2f;
		actionProcessCameraFade.m_mode = 0;
		actionProcessCameraFade.m_start = 1f;
		mSequence.CreateDrama(actionProcessCameraFade);
	}

	private void Update()
	{
		TaskManager.Instance.Tick();
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(220f, 40f, 100f, 30f), "Stop"))
		{
			mSequence.Stop();
		}
		if (GUI.Button(new Rect(320f, 40f, 100f, 30f), "Find"))
		{
			DramaBase dramaBase = MonoSingleton<DramaManager>.Instance.FindDramaBase(121uL, "efx");
			if (dramaBase != null)
			{
				dramaBase.Set("actorId", 10003);
				dramaBase.ParseData();
			}
		}
	}
}
