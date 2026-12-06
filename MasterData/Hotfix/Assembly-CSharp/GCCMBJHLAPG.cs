using System;
using System.Collections.Generic;
using Cinemachine;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Playables;

public class GCCMBJHLAPG : Singleton<GCCMBJHLAPG>
{
	private Action AICKFMLBDFE;

	private SkipShowCtrl ADOKHIFAIKL;

	private Dictionary<string, GameObject> MNGFJLGCGNA = new Dictionary<string, GameObject>(4);

	private GameObject GDGHJHBNMLK;

	public double FIAFPBJKINO()
	{
		PlayableDirector componentInChildren = GDGHJHBNMLK.GetComponentInChildren<PlayableDirector>();
		return componentInChildren.time / componentInChildren.duration;
	}

	private void CCABIPJANKP()
	{
		PlayableDirector componentInChildren = GDGHJHBNMLK.GetComponentInChildren<PlayableDirector>();
		ELKPAGACBIP(componentInChildren);
	}

	public PlayableDirector PADJHECFOCO(string DPIGNFCONPB, Action FDMJBOPBBKA, bool CLCJEFGPACI = false)
	{
		if (ADOKHIFAIKL == null)
		{
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Combat/SkipCanvas.prefab");
			ADOKHIFAIKL = gameObject.GetComponent<SkipShowCtrl>();
			ADOKHIFAIKL.UseSkip = CLCJEFGPACI;
			ADOKHIFAIKL.onSkip = CCABIPJANKP;
		}
		NALMLFBHNBK();
		PlayableDirector componentInChildren;
		if (!MNGFJLGCGNA.TryGetValue(DPIGNFCONPB, out var value))
		{
			IMHOCDOPHBO lOADBBADNNB = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB;
			string oICLNGFHCKK = $"{DPIGNFCONPB}_{(int)lOADBBADNNB.JPAPDACHEFJ.MAOBCMLMBNE}";
			value = Singleton<JIHMNDGPNMF>.Instance.ECELDPEPMPP(oICLNGFHCKK);
			MNGFJLGCGNA.Add(DPIGNFCONPB, value);
			componentInChildren = value.GetComponentInChildren<PlayableDirector>();
			Camera main = Camera.main;
			if (main != null)
			{
				CinemachineBrain component = main.GetComponent<CinemachineBrain>();
				if (component != null)
				{
					foreach (PlayableBinding output in componentInChildren.playableAsset.outputs)
					{
						if (output.streamName == "Cinemachine Track")
						{
							componentInChildren.SetGenericBinding(output.sourceObject, component);
							break;
						}
					}
				}
				else
				{
					Debug.LogException(new NullReferenceException("Camera.main 上不存在组件CinemachineBrain"));
				}
			}
			else
			{
				Debug.LogException(new NullReferenceException("Camera.main == null"));
			}
		}
		else
		{
			componentInChildren = value.GetComponentInChildren<PlayableDirector>();
			value.gameObject.SetActive(value: true);
		}
		if (componentInChildren == null)
		{
			Debug.LogException(new NullReferenceException("无人机预设" + DPIGNFCONPB + " 找不到PlayableDirector组件"));
		}
		componentInChildren.stopped += ELKPAGACBIP;
		ADOKHIFAIKL.gameObject.SetActive(value: true);
		MonoSingleton<CameraPostEffect>.IMEHFOJFKKB.enabled = false;
		GDGHJHBNMLK = value;
		AICKFMLBDFE = FDMJBOPBBKA;
		componentInChildren.Play();
		return componentInChildren;
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<string, GameObject> item in MNGFJLGCGNA)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value);
		}
		MNGFJLGCGNA.Clear();
		if (ADOKHIFAIKL != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(ADOKHIFAIKL.gameObject);
			ADOKHIFAIKL = null;
		}
		GDGHJHBNMLK = null;
		AICKFMLBDFE = null;
	}

	private void ELKPAGACBIP(PlayableDirector DGHDEHALJAN)
	{
		ADOKHIFAIKL.gameObject.SetActive(value: false);
		MonoSingleton<CameraPostEffect>.IMEHFOJFKKB.enabled = true;
		DGHDEHALJAN.stopped -= ELKPAGACBIP;
		NALMLFBHNBK();
		AICKFMLBDFE?.Invoke();
	}

	private void NALMLFBHNBK()
	{
		if (GDGHJHBNMLK != null)
		{
			GDGHJHBNMLK.SetActive(value: false);
			GDGHJHBNMLK = null;
		}
	}
}
