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

	public void BindToTgt(Transform _1)
	{
		BindTgt = _1;
		BindObj.SetActiveSafely(_1: true);
	}

	public void UnBind()
	{
		BindTgt = null;
		BindObj.SetActiveSafely(_1: false);
	}
}
