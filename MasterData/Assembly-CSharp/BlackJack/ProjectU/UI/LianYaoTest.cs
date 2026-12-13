using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using FixMath.NET;
using UnityEngine;
using UtilityTools.Utility;

namespace BlackJack.ProjectU.UI;

public class LianYaoTest : MonoBehaviour
{
	public RefineDemonGameInstance m_gameInstance;

	public bool m_enableAutoUpdate;

	public void OpenLianYaoEntryUI()
	{
		Debug.Log("打开炼妖入口界面");
		LianYaoEntryUITask.StartUITask(null);
	}

	public void OpenLianYaoGameUI()
	{
		Debug.Log("打开炼妖游戏界面");
		m_gameInstance = RefineDemonGameInstance._0024ioc(GameStaticVar.gamePlayer, 1, new RandomFix64(new Fix64(1)), _1: true);
		LianYaoGameUITask.StartUITask(m_gameInstance, null);
	}

	public void StartGame()
	{
		Debug.Log("开始炼妖游戏");
		m_gameInstance = RefineDemonGameInstance._0024ioc(GameStaticVar.gamePlayer, 1, new RandomFix64(new Fix64(1)), _1: true);
		m_gameInstance._0024ooc();
		Debug.Log($"dispatchInfoId: {m_gameInstance.m_context.m_orderDispatchInfo.ID}");
	}

	public void SimulateUpdate(float _1)
	{
		Debug.Log($"Update deltaTime: {_1}");
		if (m_gameInstance != null && m_gameInstance.m_state == RefineDemonGameInstance.State.Running)
		{
			m_gameInstance._0024poc((int)(_1 * 1000f));
		}
	}

	public void AddMatToFurnace(int _1, int _1)
	{
		int num = m_gameInstance._0024loc(_1, _1);
		Debug.Log($"AddMatToFurnace errorCode:{num}");
	}

	public void StartRefine(int _1)
	{
		int num = m_gameInstance._0024Loc(_1);
		Debug.Log($"StartRefine errorCode:{num}");
	}

	public void SubmitFurnace(int _1)
	{
		int num = m_gameInstance._0024moc(_1);
		Debug.Log($"StartRefine errorCode:{num}");
	}

	public void ResetFurnace(int _1)
	{
		m_gameInstance._0024Noc(_1);
	}

	private void Update()
	{
		if (m_enableAutoUpdate && m_gameInstance != null && m_gameInstance.m_state == RefineDemonGameInstance.State.Running)
		{
			Debug.Log($"Update deltaTime: {Time.deltaTime}");
			m_gameInstance._0024poc((int)(Time.deltaTime * 1000f));
		}
	}
}
