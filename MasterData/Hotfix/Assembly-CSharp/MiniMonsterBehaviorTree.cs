using System;
using BehaviorDesigner.Runtime;
using CommonFrameWork;
using GF2.Lenna.MiniGame.AIBehaviorTree;
using LogEngine;
using UnityEngine;

public class MiniMonsterBehaviorTree : MonoBehaviour
{
	private BehaviorTree IEDKOBINEHG;

	[Header("行为树文件名字")]
	public string fileName;

	private void FixedUpdate()
	{
		if (!Singleton<IAEHKHOJJGL>.Instance.IIIDFOGAPEP())
		{
			IEDKOBINEHG?.FixedUpdate();
		}
	}

	private void OnEnable()
	{
		IEDKOBINEHG?.RestartBehavior();
	}

	public void CBBBACEDFIK(string OICLNGFHCKK)
	{
		try
		{
			IEDKOBINEHG = BehaviorTree.Create(global::MHBIAGNFBKD<MiniShootBTHelper>.EEHDNOKMDPB().LoadBehaviorSource(OICLNGFHCKK, gameObject));
			IEDKOBINEHG.ResetValuesOnRestart = true;
			IEDKOBINEHG.displayName = OICLNGFHCKK;
			IEDKOBINEHG.RestartWhenComplete = true;
			OHEBMCOGPMD();
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.ToString());
			throw;
		}
	}

	private void Start()
	{
		if (!string.IsNullOrEmpty(fileName))
		{
			CBBBACEDFIK(fileName);
		}
	}

	private void OnDisable()
	{
	}

	public void OHEBMCOGPMD()
	{
		IEDKOBINEHG?.SetDefaultVariableValues("MonsterObject", gameObject);
		IEDKOBINEHG?.Update();
	}

	public MiniMonsterBehaviorTree()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void Update()
	{
		if (!Singleton<IAEHKHOJJGL>.Instance.IIIDFOGAPEP())
		{
			IEDKOBINEHG?.Update();
		}
	}
}
