using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class BattleUIRootBlock : MonoBehaviour, IBlock, ITransmit
{
	public GameObject[] operateBlocks;

	void IBlock.Initialize()
	{
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		for (int i = 0; i < operateBlocks.Length; i++)
		{
			operateBlocks[i].SetActive(value: false);
		}
	}

	public void OnStart()
	{
	}

	void IBlock.OnUpdate()
	{
	}

	void IBlock.MonoUpdate()
	{
	}

	public void OnReset()
	{
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		for (int i = 0; i < operateBlocks.Length; i++)
		{
			operateBlocks[i].SetActive(value: false);
		}
	}

	public void Dispose()
	{
	}

	private void OnGameFinish(bool b)
	{
		gameObject.SetActive(value: false);
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.HideOperateBlocks)
		{
			bool active = args != null;
			for (int i = 0; i < operateBlocks.Length; i++)
			{
				if (operateBlocks[i].name.Contains("Movement"))
				{
					operateBlocks[i].SetActive(active);
				}
				else
				{
					operateBlocks[i].SetActive(value: false);
				}
			}
		}
		if (type == ETransmitType.ShowOperateBlocks)
		{
			for (int j = 0; j < operateBlocks.Length; j++)
			{
				operateBlocks[j].SetActive(value: true);
			}
		}
	}
}
