using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class GameSettingBlock : MonoBehaviour, IBlock, IEvent
{
	public GameObject aiNode;

	public GameObject AccNode;

	public LButton accx1;

	public LButton accx2;

	public LButton auto;

	public LButton stopAuto;

	public LButton changeCamera;

	public Sprite camera1;

	public Sprite camera2;

	public LImage cameraImg;

	public GameObject pingNode;

	public LText pingText;

	private bool m_inGlobal;

	private float m_lastUpdateTime;

	private float m_lastSampleTime;

	void IBlock.Initialize()
	{
	}

	public void OnStart()
	{
		accx1.gameObject.SetActive(Macro.timeScale == 1);
		accx2.gameObject.SetActive(Macro.timeScale == 2);
		bool flag = false;
		AccNode.SetActive(flag);
		auto.gameObject.SetActive(!flag);
		stopAuto.gameObject.SetActive(flag);
		changeCamera.gameObject.SetActive(flag);
		aiNode.SetActive(!Macro.isTeamBattle);
		pingNode.gameObject.SetActive(Macro.isTeamBattle);
		m_inGlobal = false;
		if (Macro.isTeamBattle)
		{
			m_lastUpdateTime = Time.time;
		}
	}

	void IBlock.OnUpdate()
	{
	}

	void IBlock.MonoUpdate()
	{
	}

	public void OnReset()
	{
	}

	void IBlock.Dispose()
	{
	}

	public void UpdataPingText()
	{
		m_lastSampleTime += Time.deltaTime;
		float num = Time.time - m_lastUpdateTime;
		m_lastUpdateTime = Time.time;
		if ((double)m_lastSampleTime >= 0.4)
		{
			m_lastSampleTime = 0f;
			pingText.text = Mathf.FloorToInt(num * 1000f).ToString();
		}
	}

	public void OnChangeTimeScale(int i)
	{
		accx1.gameObject.SetActive(i == 1);
		accx2.gameObject.SetActive(i == 2);
	}

	public void OnAutoClick()
	{
	}

	public void ChangeAutoCamera()
	{
		m_inGlobal = !m_inGlobal;
		cameraImg.sprite = (m_inGlobal ? camera2 : camera1);
	}

	public void OnExitButtonClicked()
	{
		ExternalManager.DispatchEvent(EExternalEventType.Close);
	}

	public void OnEvent(EEventType type, BaseEventArgs args)
	{
		if (type == EEventType.Click_AutoBtn)
		{
			OnAutoClick();
		}
	}
}
