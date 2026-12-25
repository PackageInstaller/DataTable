using System;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.Camp;

[Serializable]
public class AnimationBinder
{
	public string BindAnimation;

	public CharacterSocketType BindNode;

	public GameObject BindObj;

	public Transform BindTgt;

	public void BindToTgt(Transform p1)
	{
		BindTgt = p1;
		BindObj.SetActiveSafely(p2: true);
	}

	public void UnBind()
	{
		BindTgt = null;
		BindObj.SetActiveSafely(p2: false);
	}
}
