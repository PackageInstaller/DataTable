using System.Collections.Generic;
using Framework.Model;
using GF2.Timeline;
using TimelineTools.MiscellaneousParts;
using UnityEngine;
using UnityEngine.Playables;

public class NLPHEMJEDEN : PlayableBehaviour
{
	public LoadMiscEffectClip HOCCDCHHJCA;

	private readonly List<GameObject> FCLILNFKNDG = new List<GameObject>();

	private PlayableDirector DGHDEHALJAN;

	private MiscellaneousPartsLoader PKIDNMFEDKI;

	private double BILAIJGNGMJ;

	private bool OCDLPBCDEOM;

	private List<GameObject> JFFNALJJBMD => HOCCDCHHJCA?.LDNIBLDFKCJ();

	private int ONFNOIMIPFP => HOCCDCHHJCA?.MiscId ?? 0;

	private string IECHFEJPLFJ => HOCCDCHHJCA?.EffectMountKey;

	private PIMILFHPNJI KLFLCLAAAAC => HOCCDCHHJCA?.ModelType ?? PIMILFHPNJI.RightMuzzleNode;

	private Vector3 CIJKGDLJJHE => HOCCDCHHJCA?.positionOffset ?? Vector3.zero;

	private Vector3 NLOHHMDLMDA => HOCCDCHHJCA?.rotationOffset ?? Vector3.zero;

	private Vector3 NNBHOBIKGEB => HOCCDCHHJCA?.scaleOffset ?? Vector3.one;

	private List<string> JBKJLLPEDBL => HOCCDCHHJCA?.EffectTrackNameList;

	public override void OnGraphStart(Playable GJIMKFDJNAL)
	{
		OCDLPBCDEOM = false;
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (DGHDEHALJAN == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("Playable Director is null!");
			return;
		}
		List<GameObject> list = JFFNALJJBMD;
		if (list == null || list.Count == 0)
		{
			NKPCJIMOOLG.NHADPLDNKPF(DGHDEHALJAN.gameObject.name + " LoadMiscEffectBehaviour没有绑定特效Prefab!");
			return;
		}
		if (PKIDNMFEDKI == null)
		{
			NKPCJIMOOLG.NHADPLDNKPF(DGHDEHALJAN.gameObject.name + " LoadMiscEffectBehaviour: 未找到 MiscellaneousPartsLoader 组件");
			return;
		}
		int num = ONFNOIMIPFP;
		string text = IECHFEJPLFJ;
		ModelLgpBehaviour modelLgpBehaviour = PKIDNMFEDKI.INGLLAGGOHP(num, text);
		if (modelLgpBehaviour == null)
		{
			NKPCJIMOOLG.NHADPLDNKPF($"{DGHDEHALJAN.gameObject.name} LoadMiscEffectBehaviour: 未找到 miscId={num} effectMountKey={text} 对应的 ModelLgpBehaviour");
			return;
		}
		PIMILFHPNJI pIMILFHPNJI = KLFLCLAAAAC;
		Transform transform = modelLgpBehaviour.EDMBEPIGOKE(pIMILFHPNJI);
		if (transform == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC(string.Concat(pIMILFHPNJI, "点位未找到!"));
			return;
		}
		Vector3 localPosition = CIJKGDLJJHE;
		Vector3 vector = NLOHHMDLMDA;
		Vector3 localScale = NNBHOBIKGEB;
		List<string> list2 = JBKJLLPEDBL;
		for (int i = 0; i < list.Count; i++)
		{
			GameObject gameObject = list.get_Item(i);
			if (gameObject == null)
			{
				NKPCJIMOOLG.HCACLDKOOCC("特效Prefab列表存在空!");
				continue;
			}
			GameObject gameObject2 = Object.Instantiate(gameObject, transform);
			gameObject2.SetActive(value: true);
			FCLILNFKNDG.Add(gameObject2);
			gameObject2.transform.localPosition = localPosition;
			gameObject2.transform.localRotation = Quaternion.Euler(vector.x, vector.y, vector.z);
			gameObject2.transform.localScale = localScale;
			if (i >= list2.Count)
			{
				continue;
			}
			string value = list2.get_Item(i);
			foreach (PlayableBinding output in DGHDEHALJAN.playableAsset.outputs)
			{
				if (output.streamName.Contains(value))
				{
					DGHDEHALJAN.SetGenericBinding(output.sourceObject, gameObject2);
				}
			}
		}
	}

	private void LMLKMEFKMNO()
	{
		foreach (GameObject item in FCLILNFKNDG)
		{
			item.KJKHOEOBEPE(JLDANEKNAAH: false);
			item.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public override void PrepareFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		base.PrepareFrame(GJIMKFDJNAL, CBJNHMPKKCN);
		if (DGHDEHALJAN == null || DGHDEHALJAN.extrapolationMode != DirectorWrapMode.Loop || DGHDEHALJAN.state != PlayState.Playing)
		{
			return;
		}
		double time = DGHDEHALJAN.time;
		if (!OCDLPBCDEOM)
		{
			BILAIJGNGMJ = time;
			OCDLPBCDEOM = true;
			return;
		}
		if (CBJNHMPKKCN.effectiveSpeed > 0f && CBJNHMPKKCN.evaluationType == FrameData.EvaluationType.Playback && time < BILAIJGNGMJ)
		{
			LMLKMEFKMNO();
		}
		BILAIJGNGMJ = time;
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		foreach (GameObject item in FCLILNFKNDG)
		{
			Object.Destroy(item);
		}
		FCLILNFKNDG.Clear();
		base.OnBehaviourPause(GJIMKFDJNAL, CBJNHMPKKCN);
	}

	public override void OnPlayableCreate(Playable GJIMKFDJNAL)
	{
		DGHDEHALJAN = GJIMKFDJNAL.GetGraph().GetResolver() as PlayableDirector;
		if (DGHDEHALJAN != null)
		{
			PKIDNMFEDKI = DGHDEHALJAN.GetComponent<MiscellaneousPartsLoader>();
		}
	}
}
