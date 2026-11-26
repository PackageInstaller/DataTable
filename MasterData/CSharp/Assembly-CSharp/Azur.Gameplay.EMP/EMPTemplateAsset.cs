using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.CommonCondition;
using UnityEngine;

namespace Azur.Gameplay.EMP;

[CreateAssetMenu(fileName = "EMPTemplateAsset", menuName = "Gameplay/EMPTemplateAsset")]
public class EMPTemplateAsset : ScriptableObject
{
	public float showTime = 99999f;

	[SerializeReference]
	public List<CommonConditionDataBase> empConditionList;

	[SerializeReference]
	public List<CommonActionDataBase> empActionList;
}
