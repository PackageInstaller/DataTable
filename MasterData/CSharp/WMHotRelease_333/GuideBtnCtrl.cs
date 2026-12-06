using System;
using UnityEngine;

public class GuideBtnCtrl : HotBehaviour
{
	public int FeatureTypeNum;

	public void OnClick()
	{
		try
		{
			FeatureType featureType = (FeatureType)Enum.Parse(typeof(FeatureType), FeatureTypeNum.ToString());
			if (FeatureUnlockManager.ShouldGuideFeature(featureType))
			{
				if (FeatureUnlockManager.FinishFeatureGuide(featureType))
				{
					FeatureUnlockManager.ShowGuideDictionary(featureType);
				}
			}
			else
			{
				FeatureUnlockManager.ShowGuideDictionary(featureType);
			}
		}
		catch
		{
			Debug.LogError($"FeatureTypeNum:{FeatureTypeNum},无法转换为枚举FeatureType");
		}
	}
}
