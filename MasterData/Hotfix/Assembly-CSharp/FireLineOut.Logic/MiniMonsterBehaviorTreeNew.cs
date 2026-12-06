using System;
using BehaviorDesigner.Runtime;
using CommonFrameWork;
using GF2.Lenna.MiniGame.AIBehaviorTree;
using LogEngine;
using UnityEngine;

namespace FireLineOut.Logic;

public class MiniMonsterBehaviorTreeNew : MonoBehaviour
{
	private BehaviorTree IEDKOBINEHG;

	[Header("行为树文件名字")]
	public string fileName;

	private void Start()
	{
		if (!string.IsNullOrEmpty(fileName))
		{
			CBBBACEDFIK(fileName);
		}
	}

	private void FixedUpdate()
	{
		if (!Singleton<LLDABKLNGOM>.Instance.BJOCDONIKOC())
		{
			IEDKOBINEHG?.FixedUpdate();
		}
	}

	public MiniMonsterBehaviorTreeNew()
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

	private void OnDisable()
	{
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

	private void Update()
	{
		if (!Singleton<LLDABKLNGOM>.Instance.BJOCDONIKOC() && Time.frameCount % OMMJIBKJKGE.KLJEOLDOKFC == 0)
		{
			IEDKOBINEHG?.Update();
		}
	}

	private void OnEnable()
	{
		IEDKOBINEHG?.RestartBehavior();
	}

	public void OHEBMCOGPMD()
	{
		IEDKOBINEHG?.SetDefaultVariableValues("MonsterObject", gameObject);
		IEDKOBINEHG?.Update();
	}
}
