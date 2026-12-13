using UnityEngine;

namespace BlackJack.ProjectU.WindowsExt;

public class WinCloseGUIWindow : MonoSingleton<WinCloseGUIWindow>
{
	public Rect windowRect = new Rect(20f, 20f, 200f, 50f);

	private bool m_isShow;

	private void Start()
	{
	}

	private void OnGUI()
	{
		if (m_isShow)
		{
			GUI.ModalWindow(0, windowRect, DoMyWindow, "My Window");
		}
		else
		{
			gameObject.SetActive(value: false);
		}
	}

	private void DoMyWindow(int _1)
	{
		if (GUI.Button(new Rect(10f, 20f, 100f, 20f), "yes"))
		{
			Application.Quit();
		}
		if (GUI.Button(new Rect(110f, 20f, 100f, 20f), "no"))
		{
			m_isShow = false;
		}
	}

	public void Show(bool _1)
	{
		m_isShow = _1;
		gameObject.SetActive(m_isShow);
	}
}
