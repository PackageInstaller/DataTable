using UnityEngine;

namespace BlackJack.ProjectU.WindowsExt;

public class WinCloseComponent : MonoBehaviour
{
	[SerializeField]
	private bool m_enableConfirmMsgBox;

	private void Start()
	{
		if (m_enableConfirmMsgBox)
		{
			Singleton<WinClose>.Instance.Init();
		}
		else
		{
			enabled = false;
		}
	}
}
