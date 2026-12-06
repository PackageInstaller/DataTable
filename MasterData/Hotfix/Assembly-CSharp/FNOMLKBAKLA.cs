using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

internal sealed class FNOMLKBAKLA
{
	private GameObject HIBKCGELMJI;

	private PlayableDirector NADDCLNHPDK;

	private bool ADMAIBFKLNH;

	private string PKLENEOPMCN = string.Empty;

	private readonly List<CinemachineVirtualCameraBase> LFCDNFKEEMJ = new List<CinemachineVirtualCameraBase>();

	public bool JMPMDLNJKKJ => HIBKCGELMJI != null;

	public bool DFLBOCKNPIH
	{
		get
		{
			for (int i = 0; i < LFCDNFKEEMJ.Count; i++)
			{
				CinemachineVirtualCameraBase cinemachineVirtualCameraBase = LFCDNFKEEMJ.get_Item(i);
				if (cinemachineVirtualCameraBase != null && CinemachineCore.Instance.IsLive(cinemachineVirtualCameraBase))
				{
					return true;
				}
			}
			return false;
		}
	}

	public void BGEOHDGJPOC()
	{
		ADMAIBFKLNH = false;
		LFCDNFKEEMJ.Clear();
		if (NADDCLNHPDK != null)
		{
			NADDCLNHPDK.Stop();
			NADDCLNHPDK = null;
		}
		if (HIBKCGELMJI != null)
		{
			HIBKCGELMJI.SetActive(value: false);
			Object.Destroy(HIBKCGELMJI);
			HIBKCGELMJI = null;
		}
		if (!string.IsNullOrEmpty(PKLENEOPMCN))
		{
			PBBDCHLHEGL.DEAGFOOGAHP(PKLENEOPMCN);
			PKLENEOPMCN = string.Empty;
		}
	}

	public void CHBLGEFAGEE(bool LFPOKKAEMHH)
	{
		if (!(NADDCLNHPDK == null) && !ADMAIBFKLNH)
		{
			if (LFPOKKAEMHH)
			{
				NADDCLNHPDK.Pause();
			}
			else
			{
				NADDCLNHPDK.Resume();
			}
		}
	}

	public void IEKODBFPEEM(float OGOMMJKKNJA)
	{
		if (!(NADDCLNHPDK == null))
		{
			if (ADMAIBFKLNH)
			{
				ADMAIBFKLNH = false;
				HIBKCGELMJI.SetActive(value: true);
				NADDCLNHPDK.RebuildGraph();
				NADDCLNHPDK.Play();
			}
			double duration = NADDCLNHPDK.duration;
			double num = OGOMMJKKNJA;
			if (duration > 0.0 && num > duration)
			{
				num = duration;
			}
			NADDCLNHPDK.time = num;
			NADDCLNHPDK.Evaluate();
		}
	}

	private static int GEIEGGGFMGH()
	{
		int num = 0;
		CinemachineCore instance = CinemachineCore.Instance;
		int virtualCameraCount = instance.VirtualCameraCount;
		for (int i = 0; i < virtualCameraCount; i++)
		{
			CinemachineVirtualCameraBase virtualCamera = instance.GetVirtualCamera(i);
			if (virtualCamera != null && virtualCamera.Priority > num)
			{
				num = virtualCamera.Priority;
			}
		}
		return num;
	}

	private static bool NKNKIANHEPJ(PlayableDirector DGHDEHALJAN)
	{
		TimelineAsset timelineAsset = ((DGHDEHALJAN != null) ? (DGHDEHALJAN.playableAsset as TimelineAsset) : null);
		if (timelineAsset == null)
		{
			return false;
		}
		if (timelineAsset.markerTrack != null && !PLAMGFOKLBL(timelineAsset.markerTrack))
		{
			return false;
		}
		foreach (TrackAsset rootTrack in timelineAsset.GetRootTracks())
		{
			if (!PLAMGFOKLBL(rootTrack))
			{
				return false;
			}
		}
		return true;
	}

	public bool HLCMLHODOEA(string AIAFJJENNMK, Transform NMMILDIJDLE, bool JPJDLIOBCAB = false)
	{
		if (HIBKCGELMJI != null)
		{
			BGEOHDGJPOC();
		}
		GameObject gameObject = PBBDCHLHEGL.EOOJPPCBNLE<GameObject>(AIAFJJENNMK);
		if (gameObject == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] presentation prefab load failed path=" + AIAFJJENNMK);
			PBBDCHLHEGL.DEAGFOOGAHP(AIAFJJENNMK);
			return false;
		}
		if (JPJDLIOBCAB && !NKNKIANHEPJ(gameObject.GetComponent<PlayableDirector>()))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] Battle presentation requires visual-only Timeline tracks without notifications: " + AIAFJJENNMK);
			PBBDCHLHEGL.DEAGFOOGAHP(AIAFJJENNMK);
			return false;
		}
		int dJIDKICAMNN = GEIEGGGFMGH();
		PKLENEOPMCN = AIAFJJENNMK;
		if (JPJDLIOBCAB)
		{
			GameObject gameObject2 = new GameObject("CutscenePresentationStaging");
			gameObject2.SetActive(value: false);
			try
			{
				HIBKCGELMJI = Object.Instantiate(gameObject, gameObject2.transform, worldPositionStays: false);
				HIBKCGELMJI.SetActive(value: false);
				HIBKCGELMJI.transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
			}
			finally
			{
				Object.Destroy(gameObject2);
			}
		}
		else
		{
			HIBKCGELMJI = Object.Instantiate(gameObject, NMMILDIJDLE, worldPositionStays: false);
		}
		NADDCLNHPDK = HIBKCGELMJI.GetComponent<PlayableDirector>();
		if (NADDCLNHPDK == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] presentation prefab has no PlayableDirector path=" + AIAFJJENNMK);
			BGEOHDGJPOC();
			return false;
		}
		if (NADDCLNHPDK.playableAsset == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] presentation director has no playable asset path=" + AIAFJJENNMK);
			BGEOHDGJPOC();
			return false;
		}
		NADDCLNHPDK.Stop();
		NADDCLNHPDK.playOnAwake = false;
		NADDCLNHPDK.extrapolationMode = DirectorWrapMode.None;
		NADDCLNHPDK.timeUpdateMode = DirectorUpdateMode.Manual;
		PCJPPBPKAAM(dJIDKICAMNN);
		if (JPJDLIOBCAB)
		{
			Animator[] componentsInChildren = HIBKCGELMJI.GetComponentsInChildren<Animator>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].fireEvents = false;
			}
			ADMAIBFKLNH = true;
			return true;
		}
		NADDCLNHPDK.RebuildGraph();
		NADDCLNHPDK.Play();
		NADDCLNHPDK.time = 0.0;
		NADDCLNHPDK.Evaluate();
		return true;
	}

	private void PCJPPBPKAAM(int DJIDKICAMNN)
	{
		LFCDNFKEEMJ.Clear();
		HIBKCGELMJI.GetComponentsInChildren(includeInactive: true, LFCDNFKEEMJ);
		if (LFCDNFKEEMJ.Count == 0)
		{
			return;
		}
		int num = int.MaxValue;
		for (int i = 0; i < LFCDNFKEEMJ.Count; i++)
		{
			if (LFCDNFKEEMJ.get_Item(i) != null && LFCDNFKEEMJ.get_Item(i).Priority < num)
			{
				num = LFCDNFKEEMJ.get_Item(i).Priority;
			}
		}
		int num2 = DJIDKICAMNN + 60 - num;
		if (num2 <= 0)
		{
			return;
		}
		for (int j = 0; j < LFCDNFKEEMJ.Count; j++)
		{
			if (LFCDNFKEEMJ.get_Item(j) != null)
			{
				LFCDNFKEEMJ.get_Item(j).Priority += num2;
			}
		}
	}

	private static bool PLAMGFOKLBL(TrackAsset ELNHEKLHDIE)
	{
		using (IEnumerator<IMarker> enumerator = ELNHEKLHDIE.GetMarkers().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				_ = enumerator.Current;
				return false;
			}
		}
		if (!(ELNHEKLHDIE is AnimationTrack) && !(ELNHEKLHDIE is AudioTrack) && !(ELNHEKLHDIE is ActivationTrack) && !(ELNHEKLHDIE is GroupTrack) && !(ELNHEKLHDIE is MarkerTrack) && ELNHEKLHDIE.GetType().FullName != "Cinemachine.Timeline.CinemachineTrack")
		{
			return false;
		}
		foreach (TrackAsset childTrack in ELNHEKLHDIE.GetChildTracks())
		{
			if (!PLAMGFOKLBL(childTrack))
			{
				return false;
			}
		}
		return true;
	}
}
