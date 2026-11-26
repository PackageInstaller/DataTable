using System;
using System.Collections.Generic;
using Azur.Gameplay.CommonCondition;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.World.Tools;

[Serializable]
public class STPEditorData
{
	public float radius = 0.5f;

	public int capacity = 1;

	public float coolTime = 30f;

	public int isBorn;

	public int commonTag;

	[GameplayTag("STP")]
	public GameplayTag stpTag = new GameplayTag("STP");

	[GameplayTag("")]
	public GameplayTag needTag;

	public bool enablePrecisePosition;

	[SerializeReference]
	public List<CommonConditionDataBase> stpConditionList = new List<CommonConditionDataBase>();

	private bool m_IsDirty;

	public bool IsDirty => m_IsDirty;

	public void ClearDirty()
	{
		m_IsDirty = false;
	}

	private void ValueChanged()
	{
		m_IsDirty = true;
	}
}
