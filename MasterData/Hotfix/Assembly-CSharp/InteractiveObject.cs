using Framework.Helper;
using GameLogic.UI;
using UnityEngine;
using UnityEngine.Events;

public class InteractiveObject : MonoBehaviour
{
	public UI_Main.PageLabel page;

	public UnityEvent entrance;

	public BoxCollider col;

	private bool _isOpen = true;

	private void Awake()
	{
		col.enabled = false;
	}

	public void Activate(int current)
	{
		col.enabled = page == (UI_Main.PageLabel)current;
	}

	public void Enter()
	{
		entrance?.Invoke();
	}

	private void PlaySound()
	{
		CUWwiseEvent component = GetComponent<CUWwiseEvent>();
		if (component != null)
		{
			component.Play();
		}
	}

	public void EnterMainLine()
	{
		if (_isOpen)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
			{
				UIOpenOption.Complete,
				null,
				new string[1] { Name_UI.UI_DungeonEntrance }
			});
		}
		else
		{
			SystemOpenControl component = gameObject.GetComponent<SystemOpenControl>();
			if (component != null)
			{
				component.NotifySystemNotOpen();
			}
		}
	}

	public void EnterExplore()
	{
		PlaySound();
		if (_isOpen)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
			{
				UIOpenOption.Complete,
				null,
				new string[1] { Name_UI.UI_DailyBoss }
			});
		}
		else
		{
			SystemOpenControl component = gameObject.GetComponent<SystemOpenControl>();
			if (component != null)
			{
				component.NotifySystemNotOpen();
			}
		}
	}

	public void EnterDaily()
	{
		PlaySound();
		if (_isOpen)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailyDungeon });
			return;
		}
		SystemOpenControl component = gameObject.GetComponent<SystemOpenControl>();
		if (component != null)
		{
			component.NotifySystemNotOpen();
		}
	}

	public void EnterProfession()
	{
		PlaySound();
		if (_isOpen)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CareerDungeon });
			return;
		}
		SystemOpenControl component = gameObject.GetComponent<SystemOpenControl>();
		if (component != null)
		{
			component.NotifySystemNotOpen();
		}
	}

	public void SetSystemOpen(bool open)
	{
		_isOpen = open;
	}
}
