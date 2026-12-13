using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class LockUIController : UIControllerBase
{
	[AutoBind("./DisableInput", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_disableInputObj;

	[AutoBind("./DisableInput/Image", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_disableInputHintImage;

	[AutoBind("./NetDisableInput/", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_netDisable;

	[AutoBind("./NetDisableInput/Background", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_netDiableBg;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_disableInputObj.SetActiveSafely(_1: false);
		m_disableInputHintImage.SetActiveSafely(_1: false);
		m_netDisable.SetActiveSafely(_1: false);
		m_netDiableBg.SetActive(value: false);
	}

	public void ShowDisableInput(LockUIType _1)
	{
		m_disableInputObj.SetActiveSafely(_1: false);
		m_netDisable.SetActiveSafely(_1: false);
		m_netDiableBg.SetActive(value: false);
		if (_1 == LockUIType.GameLock)
		{
			m_disableInputObj.SetActiveSafely(_1: true);
		}
		else
		{
			m_netDisable.SetActiveSafely(_1: true);
		}
	}

	public void HideDisableInPut()
	{
		m_disableInputObj.SetActiveSafely(_1: false);
		m_netDisable.SetActiveSafely(_1: false);
	}

	public void SetNetLockBgActive(bool _1)
	{
		m_netDiableBg.SetActiveSafely(_1);
	}

	public bool IsNetLockBgActive()
	{
		return m_netDiableBg.activeSelf;
	}
}
