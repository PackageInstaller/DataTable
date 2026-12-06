using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class MEPLDHENFLK
{
	public string LOFOELMBDBM;

	public PlayableDirector DGHDEHALJAN;

	public PlayableAsset PDPDNNHGBML;

	public Dictionary<string, PlayableBinding> JFECKPKINIC;

	public Dictionary<string, Dictionary<string, PlayableAsset>> BIKLMOOONNP;

	public T MIHIDOEJPDD<T>(string JANFKIIFBHG) where T : TrackAsset
	{
		return JFECKPKINIC.get_Item(JANFKIIFBHG).sourceObject as T;
	}

	public void PADJHECFOCO()
	{
		DGHDEHALJAN.Play();
	}

	public T ADBKIGENJJD<T>(string JANFKIIFBHG, string MCIGEDGMPKK) where T : PlayableAsset
	{
		if (BIKLMOOONNP.ContainsKey(JANFKIIFBHG))
		{
			Dictionary<string, PlayableAsset> dictionary = BIKLMOOONNP.get_Item(JANFKIIFBHG);
			if (dictionary.ContainsKey(MCIGEDGMPKK))
			{
				return dictionary.get_Item(MCIGEDGMPKK) as T;
			}
			Debug.LogError("GetClip Error, Track does not contain clip, trackName: " + JANFKIIFBHG + ", clipName: " + MCIGEDGMPKK);
		}
		else
		{
			Debug.LogError("GetClip Error, Track does not contain clip, trackName: " + JANFKIIFBHG + ", clipName: " + MCIGEDGMPKK);
		}
		return null;
	}

	public void LPGHBBNLIFA(string LOFOELMBDBM, PlayableDirector DGHDEHALJAN)
	{
		this.LOFOELMBDBM = LOFOELMBDBM;
		this.DGHDEHALJAN = DGHDEHALJAN;
		PDPDNNHGBML = DGHDEHALJAN.playableAsset;
		JFECKPKINIC = new Dictionary<string, PlayableBinding>();
		BIKLMOOONNP = new Dictionary<string, Dictionary<string, PlayableAsset>>();
		foreach (PlayableBinding output in PDPDNNHGBML.outputs)
		{
			string streamName = output.streamName;
			JFECKPKINIC.Add(streamName, output);
			foreach (TimelineClip clip in (output.sourceObject as TrackAsset).GetClips())
			{
				if (!BIKLMOOONNP.ContainsKey(streamName))
				{
					BIKLMOOONNP.set_Item(streamName, new Dictionary<string, PlayableAsset>());
				}
				Dictionary<string, PlayableAsset> dictionary = BIKLMOOONNP.get_Item(streamName);
				if (!dictionary.ContainsKey(clip.displayName))
				{
					dictionary.Add(clip.displayName, clip.asset as PlayableAsset);
				}
			}
		}
	}

	public MEPLDHENFLK()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void LPGHBBNLIFA(string LOFOELMBDBM, PlayableDirector DGHDEHALJAN, PlayableAsset PDPDNNHGBML)
	{
		DGHDEHALJAN.playableAsset = PDPDNNHGBML;
		LPGHBBNLIFA(LOFOELMBDBM, DGHDEHALJAN);
	}

	public void DBKELEPHIOI(string JANFKIIFBHG, Object BPHHALPPCME)
	{
		if (JFECKPKINIC.TryGetValue(JANFKIIFBHG, out var value))
		{
			DGHDEHALJAN.SetGenericBinding(value.sourceObject, BPHHALPPCME);
			return;
		}
		Debug.LogErrorFormat("can not find binding name {0}", JANFKIIFBHG);
	}
}
