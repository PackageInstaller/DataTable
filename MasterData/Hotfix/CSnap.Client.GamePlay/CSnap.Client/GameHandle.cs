using System.Collections.Generic;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class GameHandle
{
	protected static List<HudClickState> m_HudClickStateList = new List<HudClickState>();

	protected float hibernationTime;

	protected bool InputCmd_Reload;

	public void Init(IInputService inputService)
	{
		InitHudButtonState();
		OnInit(inputService);
		Register();
	}

	private void Register()
	{
		HudConfig.InputGameHandle = this;
	}

	public void InitHudButtonState()
	{
		m_HudClickStateList.Clear();
		for (int i = 0; i < 1; i++)
		{
			m_HudClickStateList.Add(new HudClickState());
		}
	}

	public virtual void OnExecute(float deltaTime)
	{
		CalcHudButtonState();
	}

	public virtual void OnInit(IInputService inputService)
	{
	}

	public void HibernationOnLogic(float deltaTime)
	{
		hibernationTime += deltaTime;
	}

	public void HibernationOffLogic()
	{
		hibernationTime = 0f;
	}

	public float GetHibernationTime()
	{
		return hibernationTime;
	}

	public void SetExtraCommand(EInputParam eInputParam)
	{
		if (eInputParam == EInputParam.kReAmmoBtnDownInput)
		{
			InputCmd_Reload = true;
		}
	}

	public bool GetExtraCommand(EInputParam eInputParam)
	{
		if (eInputParam == EInputParam.kReAmmoBtnDownInput && InputCmd_Reload)
		{
			InputCmd_Reload = false;
			return true;
		}
		return false;
	}

	public static void SetHudButtonClickState(EHudBtnIndex index, bool isClick)
	{
		m_HudClickStateList.get_Item((int)index).isClick = isClick;
	}

	public static void SetHudButtonPressState(EHudBtnIndex index, bool isPress)
	{
		m_HudClickStateList.get_Item((int)index).isPress = isPress;
	}

	public static void SetHudButtonDown(EHudBtnIndex index, bool isDown)
	{
		m_HudClickStateList.get_Item((int)index).isDown = isDown;
	}

	public static void SetHudButtonUp(EHudBtnIndex index, bool isUp)
	{
		m_HudClickStateList.get_Item((int)index).isUp = isUp;
	}

	public static bool GetHudButtonPressState(EHudBtnIndex index)
	{
		if ((int)index > m_HudClickStateList.Count - 1)
		{
			return false;
		}
		return m_HudClickStateList.get_Item((int)index).isPress;
	}

	public static bool GetHudButtonClick(EHudBtnIndex index)
	{
		if ((int)index > m_HudClickStateList.Count - 1)
		{
			return false;
		}
		return m_HudClickStateList.get_Item((int)index).isClick;
	}

	public static bool GetHudButtonState(EHudBtnIndex index)
	{
		if ((int)index > m_HudClickStateList.Count - 1)
		{
			return false;
		}
		return m_HudClickStateList.get_Item((int)index).state;
	}

	public static bool GetIsButtonDown(EHudBtnIndex index)
	{
		if ((int)index > m_HudClickStateList.Count - 1)
		{
			return false;
		}
		return m_HudClickStateList.get_Item((int)index).isDown;
	}

	public static bool GetIsButtonUp(EHudBtnIndex index)
	{
		if ((int)index > m_HudClickStateList.Count - 1)
		{
			return false;
		}
		return m_HudClickStateList.get_Item((int)index).isUp;
	}

	public void CalcHudButtonState()
	{
		for (int i = 0; i < m_HudClickStateList.Count; i++)
		{
			if (m_HudClickStateList.get_Item(i).lastClick)
			{
				m_HudClickStateList.get_Item(i).isClick = false;
				m_HudClickStateList.get_Item(i).lastClick = false;
			}
			if (m_HudClickStateList.get_Item(i).isClick)
			{
				m_HudClickStateList.get_Item(i).state = !m_HudClickStateList.get_Item(i).state;
				m_HudClickStateList.get_Item(i).lastClick = true;
			}
			else
			{
				m_HudClickStateList.get_Item(i).param = 0u;
				m_HudClickStateList.get_Item(i).param2 = Vector2.zero;
				m_HudClickStateList.get_Item(i).param3 = null;
			}
		}
	}
}
