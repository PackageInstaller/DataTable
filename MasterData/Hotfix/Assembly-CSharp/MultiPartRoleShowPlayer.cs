using System.Collections.Generic;
using Framework.Model;
using GF2.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class MultiPartRoleShowPlayer : MonoBehaviour
{
	public List<TrackBindingPair> TrackBindingPairs;

	public List<EffectTrackBindingData> EffectTrackBindingDatas;

	[Header("父节点设置为模型本身")]
	public bool IsAttachModelRoot;

	[Header("节点坐标旋转归零")]
	public List<string> InitTransZeroNodeNames;

	private Dictionary<Transform, IBAOAEHEDCD> EBNAAKECLGO = new Dictionary<Transform, IBAOAEHEDCD>();

	private PlayableDirector MDPFEPCDFME;

	private JLHMKBPLDGB GDCDALOHFHG;

	public void GBEKFNNNNHD()
	{
		foreach (KeyValuePair<Transform, IBAOAEHEDCD> item in EBNAAKECLGO)
		{
			if (item.Key != null)
			{
				item.Key.localPosition = item.Value.BMPKMJAHGJB;
				item.Key.localRotation = item.Value.MBBACMGANGM;
			}
		}
		EBNAAKECLGO.Clear();
	}

	public bool FHPMLKMMEDF(JLHMKBPLDGB KOGLKMKNMPB)
	{
		Dictionary<string, Animator> dictionary = new Dictionary<string, Animator>();
		Dictionary<string, ModelLgpBehaviour> dictionary2 = new Dictionary<string, ModelLgpBehaviour>();
		if (KOGLKMKNMPB == null)
		{
			return false;
		}
		GDCDALOHFHG = KOGLKMKNMPB;
		foreach (TrackBindingPair trackBindingPair in TrackBindingPairs)
		{
			if (GDCDALOHFHG.MPFHIJHNEIP == trackBindingPair.ModelCode)
			{
				if (GDCDALOHFHG.AEMIODFJKKJ is HCHPLKAFICM hCHPLKAFICM)
				{
					dictionary.Add(trackBindingPair.TrackName, hCHPLKAFICM.GCEFOKEEOLO.GetComponent<Animator>());
				}
				continue;
			}
			foreach (GIINKEMJOJA item in GDCDALOHFHG.BONNJGHCNBD)
			{
				if (item.MPFHIJHNEIP == trackBindingPair.ModelCode)
				{
					dictionary.Add(trackBindingPair.TrackName, ((GameObject)item.KANGBKKPBOB().JLJJLHALGAD).GetComponent<Animator>());
				}
			}
		}
		foreach (EffectTrackBindingData effectTrackBindingData in EffectTrackBindingDatas)
		{
			if (GDCDALOHFHG.MPFHIJHNEIP == effectTrackBindingData.ModelCode)
			{
				dictionary2.Add(effectTrackBindingData.TrackName, GDCDALOHFHG.AEMIODFJKKJ.HFDJAMHIMAA<ModelLgpBehaviour>());
				continue;
			}
			foreach (GIINKEMJOJA item2 in GDCDALOHFHG.BONNJGHCNBD)
			{
				if (item2.MPFHIJHNEIP == effectTrackBindingData.ModelCode)
				{
					dictionary2.Add(effectTrackBindingData.TrackName, ((GameObject)item2.KANGBKKPBOB().JLJJLHALGAD).GetComponent<ModelLgpBehaviour>());
				}
			}
		}
		int num = 0;
		foreach (PlayableBinding output in MDPFEPCDFME.playableAsset.outputs)
		{
			foreach (KeyValuePair<string, Animator> item3 in dictionary)
			{
				if (output.sourceObject is AnimationTrack && output.streamName.Equals(item3.Key))
				{
					MDPFEPCDFME.SetGenericBinding(output.sourceObject, item3.Value);
					num++;
					break;
				}
			}
			foreach (KeyValuePair<string, ModelLgpBehaviour> item4 in dictionary2)
			{
				if (output.sourceObject is LoadEffectTrack && output.streamName.Equals(item4.Key))
				{
					MDPFEPCDFME.SetGenericBinding(output.sourceObject, item4.Value);
					num++;
					break;
				}
			}
		}
		if (num == TrackBindingPairs.Count + EffectTrackBindingDatas.Count)
		{
			return true;
		}
		return false;
	}

	private void OnDestroy()
	{
		GBEKFNNNNHD();
	}

	public void EMAPJLHBLCC()
	{
		Transform transform = ((base.transform.parent != null) ? base.transform.parent : base.transform);
		foreach (string initTransZeroNodeName in InitTransZeroNodeNames)
		{
			Transform transform2 = transform.Find(initTransZeroNodeName);
			if (transform2 != null && !EBNAAKECLGO.ContainsKey(transform2))
			{
				IBAOAEHEDCD value = new IBAOAEHEDCD
				{
					BMPKMJAHGJB = transform2.localPosition,
					MBBACMGANGM = transform2.localRotation
				};
				EBNAAKECLGO.set_Item(transform2, value);
				transform2.localPosition = Vector3.zero;
				transform2.localRotation = Quaternion.identity;
			}
		}
		if (IsAttachModelRoot)
		{
			Transform transform3 = transform.Find("Parent");
			if (transform3 != null)
			{
				base.transform.localRotation = transform3.localRotation;
			}
		}
	}

	private void Awake()
	{
		MDPFEPCDFME = GetComponent<PlayableDirector>();
	}
}
