using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class LHJGFCDLCFA : DPKOBKNGIFK
{
	private PlayableDirector MEOLHJOOBIA;

	private Action<PlayableDirector> ENCDIAIDLAG;

	public double FHGFCABIMMN
	{
		get
		{
			return MEOLHJOOBIA.duration;
		}
		set
		{
			if (MEOLHJOOBIA.playableGraph.IsValid())
			{
				Playable rootPlayable = MEOLHJOOBIA.playableGraph.GetRootPlayable(0);
				if (rootPlayable.IsValid())
				{
					rootPlayable.SetDuration(value);
				}
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		if (MEOLHJOOBIA != null)
		{
			MEOLHJOOBIA.stopped -= IIGKNFEEDOC;
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MEOLHJOOBIA.gameObject);
		}
	}

	public LHJGFCDLCFA(PlayableDirector GJLMNAGABCP)
	{
		MEOLHJOOBIA = GJLMNAGABCP;
		MEOLHJOOBIA.stopped += IIGKNFEEDOC;
	}

	public void MBGPIAIBCJA(TrackAsset IHHBGAMECID, UnityEngine.Object BPNAMLNEDMJ)
	{
		MEOLHJOOBIA.SetGenericBinding(IHHBGAMECID, BPNAMLNEDMJ);
	}

	public void NNANHFAGKBI(float LMPKNNDBFFF)
	{
		MEOLHJOOBIA.time = LMPKNNDBFFF;
		MEOLHJOOBIA.Evaluate();
	}

	public T IKEKDHBFAEP<T>() where T : TrackAsset, new()
	{
		try
		{
			if (MEOLHJOOBIA != null)
			{
				TimelineAsset timelineAsset = (TimelineAsset)MEOLHJOOBIA.playableAsset;
				if (timelineAsset != null)
				{
					return timelineAsset.GetOutputTrack<T>();
				}
			}
			return null;
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
			throw;
		}
	}

	private void IIGKNFEEDOC(PlayableDirector DGHDEHALJAN)
	{
		ENCDIAIDLAG?.Invoke(DGHDEHALJAN);
		ENCDIAIDLAG = null;
	}

	public void FPNPPHIPMGF(bool NMBFAHLNFFF)
	{
		if (MEOLHJOOBIA != null)
		{
			MEOLHJOOBIA.gameObject.SetActive(NMBFAHLNFFF);
		}
	}

	public Transform JICBBPKPFFC(string LJOKKHADJFE)
	{
		return MEOLHJOOBIA.transform.Find(LJOKKHADJFE);
	}

	public void PADJHECFOCO(Action<PlayableDirector> IBPBJCLNBCK = null)
	{
		ENCDIAIDLAG = IBPBJCLNBCK;
		MEOLHJOOBIA.Play();
	}
}
