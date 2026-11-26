using CriWare;
using CriWare.CriMana;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CriWareMovieController : MonoBehaviour
{
	private CriManaMovieControllerForUI m_criManaMovieController;

	private ICriWareMovieManager m_criWareMovieManager;

	private int m_id;

	private void Awake()
	{
		m_criManaMovieController = GetComponent<CriManaMovieControllerForUI>();
		m_criManaMovieController.player.statusChangeCallback = StatusChangeCallback;
	}

	private void StatusChangeCallback(Player.Status status)
	{
		switch (status)
		{
		case Player.Status.PlayEnd:
			m_criWareMovieManager.OnMoviePlayEnd(m_id);
			break;
		case Player.Status.Stop:
			Prepare();
			break;
		}
	}

	public void Prepare()
	{
		m_criManaMovieController.player.PrepareForRendering();
	}

	public void Init(int id, string path, ICriWareMovieManager manager)
	{
		m_id = id;
		m_criWareMovieManager = manager;
		m_criManaMovieController.player.SetFile(null, path);
		Prepare();
	}

	public void Play(bool loop = false)
	{
		m_criManaMovieController.loop = loop;
		m_criManaMovieController.Play();
	}

	public void Stop()
	{
		m_criManaMovieController.Stop();
	}
}
