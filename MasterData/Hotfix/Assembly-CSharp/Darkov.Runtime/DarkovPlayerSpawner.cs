using System;
using Darkov.Common;
using UnityEngine;

namespace Darkov.Runtime;

public class DarkovPlayerSpawner : MonoBehaviour
{
	[Header("Config")]
	[Tooltip("当前关卡的配置")]
	public DarkovLevelConfigSO levelConfig;

	[Tooltip("玩家根节点 Transform")]
	[Header("Player")]
	public Transform playerRoot;

	public DarkovPlayerSpawner()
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

	private void Start()
	{
		IKNMFAFJLDL();
	}

	private void GBCNAIDODMD(DarkovPlayerSpawnPointConfig BDMIAGNIOPG)
	{
		if (BDMIAGNIOPG != null)
		{
			playerRoot.position = BDMIAGNIOPG.position;
		}
	}

	public void IKNMFAFJLDL()
	{
		if (levelConfig == null)
		{
			Debug.LogError("[DarkovPlayerSpawner] LevelConfig is null");
			return;
		}
		if (playerRoot == null)
		{
			Debug.LogError("[DarkovPlayerSpawner] PlayerRoot is null");
			return;
		}
		AEBAIPLMMAG aEBAIPLMMAG = new AEBAIPLMMAG();
		DarkovPlayerSpawnPointConfig bDMIAGNIOPG;
		try
		{
			bDMIAGNIOPG = aEBAIPLMMAG.GGPGAKEJOPG(levelConfig);
		}
		catch (Exception ex)
		{
			Debug.LogError("[DarkovPlayerSpawner] Spawn failed: " + ex.Message);
			return;
		}
		GBCNAIDODMD(bDMIAGNIOPG);
	}
}
