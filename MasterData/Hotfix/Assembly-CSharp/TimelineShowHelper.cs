using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(PlayableDirector))]
public class TimelineShowHelper : MonoBehaviour
{
	private PlayableDirector DGHDEHALJAN;

	public string TrackName = "Cinemachine Track";

	public bool ShowEnemy;

	public bool ShowAlly;

	public bool AllySpwanEffect = true;

	private List<GEDOJPFMCMG> LAOCNDJGLHF = new List<GEDOJPFMCMG>();

	private bool OOEACHJKAKH;

	public void OAAAHEACMDL()
	{
		List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FIODGKHBNAF(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list);
		for (int i = 0; i < LAOCNDJGLHF.Count; i++)
		{
			EFHAFGNGNDK eFHAFGNGNDK = Singleton<INILNBIPACN>.Instance.KHDPGFEPIBA("commonskill_Transfer_01_Down");
			eFHAFGNGNDK.PADJHECFOCO();
			GEDOJPFMCMG gEDOJPFMCMG = LAOCNDJGLHF.get_Item(i);
			eFHAFGNGNDK.JHBDBMCLKCK(Vector3.one);
			eFHAFGNGNDK.IKFEKJOELCN(gEDOJPFMCMG.AMPNKEIAONA);
		}
		global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(list);
	}

	private void OnDisable()
	{
		if (OOEACHJKAKH)
		{
			OOEACHJKAKH = false;
			BKILIHIFJHO(LAOCNDJGLHF, MLCFFPKNBHI: true);
			if (!ShowAlly && AllySpwanEffect)
			{
				OAAAHEACMDL();
			}
		}
	}

	private void Start()
	{
		DGHDEHALJAN = GetComponent<PlayableDirector>();
		CinemachineBrain component = Camera.main.GetComponent<CinemachineBrain>();
		if (component != null)
		{
			foreach (PlayableBinding output in DGHDEHALJAN.playableAsset.outputs)
			{
				if (output.streamName == TrackName)
				{
					DGHDEHALJAN.SetGenericBinding(output.sourceObject, component);
				}
			}
			if (!ShowAlly || !ShowEnemy)
			{
				OOEACHJKAKH = true;
				if (!ShowAlly)
				{
					Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.GNHCPMOBOMB(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, LAOCNDJGLHF, BLPBOJNOLBM: true);
				}
				if (!ShowEnemy)
				{
					Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BNAPEFONOMC(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, LAOCNDJGLHF, BLPBOJNOLBM: true);
				}
				BKILIHIFJHO(LAOCNDJGLHF, MLCFFPKNBHI: false);
				DGHDEHALJAN.stopped += (PlayableDirector GLMFLEDLPEK) =>
				{
					OnDisable();
				};
			}
		}
		else
		{
			Debug.LogError("主相机还未挂载CinemachineBrain！！！");
		}
	}

	[CompilerGenerated]
	private void BCJADHFENLH(PlayableDirector GLMFLEDLPEK)
	{
		OnDisable();
	}

	private void BKILIHIFJHO(List<GEDOJPFMCMG> LAOCNDJGLHF, bool MLCFFPKNBHI)
	{
		for (int num = LAOCNDJGLHF.Count - 1; num >= 0; num--)
		{
			if (LAOCNDJGLHF.get_Item(num).AEMIODFJKKJ is JEMOHMDKCNI jEMOHMDKCNI)
			{
				jEMOHMDKCNI.OGBAHCALEMB = !MLCFFPKNBHI;
			}
		}
	}
}
