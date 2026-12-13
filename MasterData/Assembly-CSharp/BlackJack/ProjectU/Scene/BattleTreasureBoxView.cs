using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleTreasureBoxView : MonoBehaviour
{
	protected bool m_isDestroyed;

	public bool isDestroyed => m_isDestroyed;

	public void Init()
	{
		OnInit();
	}

	public void Open()
	{
		OnOpen();
	}

	public void Destroy()
	{
		m_isDestroyed = true;
	}

	public void Revive()
	{
		m_isDestroyed = false;
	}

	public void Hide()
	{
		gameObject.SetActive(value: false);
	}

	public void Show()
	{
		if (!isDestroyed)
		{
			gameObject.SetActive(value: true);
			OnShow();
		}
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnOpen()
	{
	}

	protected virtual void OnShow()
	{
	}
}
