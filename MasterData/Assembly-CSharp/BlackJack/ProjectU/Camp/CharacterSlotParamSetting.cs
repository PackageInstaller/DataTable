using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Camp;

public class CharacterSlotParamSetting : MonoBehaviour
{
	public List<int> ParamsInt = new List<int>();

	[SerializeField]
	public List<AnimationBinder> AnimationBinders = new List<AnimationBinder>();

	[SerializeField]
	public List<CharShowReplace> CharacterShowReplaces = new List<CharShowReplace>();

	public void ClearBinder()
	{
		for (int i = 0; i < AnimationBinders.Count; i++)
		{
			AnimationBinders.get_Item(i).UnBind();
		}
	}

	public List<AnimationBinder> FindAnimationBinder(string _1)
	{
		return AnimationBinders.FindAll((AnimationBinder animationBinder) => animationBinder.BindAnimation == _1);
	}

	public void Update()
	{
		for (int i = 0; i < AnimationBinders.Count; i++)
		{
			if (AnimationBinders.get_Item(i).BindTgt != null)
			{
				AnimationBinders.get_Item(i).BindObj.transform.SetPositionAndRotation(AnimationBinders.get_Item(i).BindTgt.position, AnimationBinders.get_Item(i).BindTgt.rotation);
			}
		}
	}

	public int GetReplaceCharID(int _1)
	{
		for (int i = 0; i < CharacterShowReplaces.Count; i++)
		{
			if (CharacterShowReplaces.get_Item(i).OriginChrID == _1)
			{
				return CharacterShowReplaces.get_Item(i).ReplaceChrID;
			}
		}
		return _1;
	}
}
