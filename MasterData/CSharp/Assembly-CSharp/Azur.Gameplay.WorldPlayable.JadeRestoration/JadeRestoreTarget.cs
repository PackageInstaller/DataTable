using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.JadeRestoration;

public class JadeRestoreTarget : MonoBehaviour
{
	public float visualOffset = 1f;

	public JadeRestoreTargetData[] pieces;

	public void Restore(int spawnerId)
	{
		JadeRestoreTargetData[] array = pieces;
		foreach (JadeRestoreTargetData jadeRestoreTargetData in array)
		{
			if (jadeRestoreTargetData.matchInfo.spawnerId == spawnerId)
			{
				jadeRestoreTargetData.pieceGo.SetActive(value: true);
			}
		}
	}

	public Transform GetPieceTrans(int spawnerId)
	{
		JadeRestoreTargetData[] array = pieces;
		foreach (JadeRestoreTargetData jadeRestoreTargetData in array)
		{
			if (jadeRestoreTargetData.matchInfo.spawnerId == spawnerId)
			{
				return jadeRestoreTargetData.pieceGo.transform;
			}
		}
		return null;
	}
}
