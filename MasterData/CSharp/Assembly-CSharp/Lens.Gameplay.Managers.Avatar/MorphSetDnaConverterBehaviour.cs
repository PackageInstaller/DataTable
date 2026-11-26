using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class MorphSetDnaConverterBehaviour : DynamicDNAConverterBehaviourBase
{
	public MorphSetDnaAsset morphSet;

	public override int DNATypeHash
	{
		get
		{
			if (morphSet != null)
			{
				return morphSet.dnaTypeHash;
			}
			return dnaTypeHash;
		}
	}

	public MorphSetDnaConverterBehaviour()
	{
		ApplyDnaAction = ApplyDNA;
		DNAType = typeof(DynamicDna);
	}

	public override void Prepare()
	{
	}

	public void ApplyDNA(AvatarData data, Skeleton skeleton)
	{
		if (morphSet == null)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("Missing morph set asset for: " + name);
			}
			return;
		}
		DnaBase dna = data.GetDna(dnaTypeHash);
		if (dna == null)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("Could not get DNA values for: " + name);
			}
			return;
		}
		if (morphSet.startingPose != null)
		{
			morphSet.startingPose.ApplyPose(skeleton, 1f);
		}
		if (!string.IsNullOrEmpty(morphSet.startingBlendShape))
		{
			data.SetBlendShape(morphSet.startingBlendShape, 1f);
		}
		if (dna.Count == morphSet.dnaMorphs.Length)
		{
			float[] values = dna.Values;
			for (int i = 0; i < values.Length; i++)
			{
				float dnaValue = values[i];
				MorphSetDnaAsset.DNAMorphSet morph = morphSet.dnaMorphs[i];
				ApplyMorph(dnaValue, data, skeleton, morph);
			}
			return;
		}
		_ = Debug.isDebugBuild;
		string[] names = dna.Names;
		for (int j = 0; j < morphSet.dnaMorphs.Length; j++)
		{
			if (!string.IsNullOrEmpty(morphSet.dnaMorphs[j].dnaEntryName))
			{
				int num = Array.IndexOf(names, morphSet.dnaMorphs[j].dnaEntryName);
				if (num >= 0)
				{
					float value = dna.GetValue(num);
					MorphSetDnaAsset.DNAMorphSet morph2 = morphSet.dnaMorphs[j];
					ApplyMorph(value, data, skeleton, morph2);
				}
			}
		}
	}

	private void ApplyMorph(float dnaValue, AvatarData data, Skeleton skeleton, MorphSetDnaAsset.DNAMorphSet morph)
	{
		if (dnaValue >= 0.5001f)
		{
			float weight = (dnaValue - 0.5f) * 2f;
			if (morph.poseOne != null)
			{
				morph.poseOne.ApplyPose(skeleton, weight);
			}
			if (!string.IsNullOrEmpty(morph.blendShapeOne))
			{
				data.SetBlendShape(morph.blendShapeOne, weight);
			}
			if (!string.IsNullOrEmpty(morph.blendShapeZero))
			{
				data.SetBlendShape(morph.blendShapeZero, 0f);
			}
		}
		else if (dnaValue <= 0.4999f)
		{
			float weight2 = (0.5f - dnaValue) * 2f;
			if (morph.poseZero != null)
			{
				morph.poseZero.ApplyPose(skeleton, weight2);
			}
			if (!string.IsNullOrEmpty(morph.blendShapeZero))
			{
				data.SetBlendShape(morph.blendShapeZero, weight2);
			}
			if (!string.IsNullOrEmpty(morph.blendShapeOne))
			{
				data.SetBlendShape(morph.blendShapeOne, 0f);
			}
		}
		else
		{
			if (!string.IsNullOrEmpty(morph.blendShapeOne))
			{
				data.SetBlendShape(morph.blendShapeOne, 0f);
			}
			if (!string.IsNullOrEmpty(morph.blendShapeZero))
			{
				data.SetBlendShape(morph.blendShapeZero, 0f);
			}
		}
	}
}
