using System.Collections.Generic;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_Mail : UIController<EmptyModel>
{
	public bool onTween;

	public int onOpen;

	private UIComponent_mail currentOpenMail;

	private List<int> expiredID = new List<int>();

	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void OpenMail(UIComponent_mail mail)
	{
		if (!(currentOpenMail == mail))
		{
			if (currentOpenMail != null && currentOpenMail.IsOpen)
			{
				currentOpenMail.DoClick();
			}
			currentOpenMail = mail;
		}
	}

	public void CloseCurrent()
	{
		if (currentOpenMail != null && currentOpenMail.IsOpen)
		{
			currentOpenMail.DoClick();
		}
	}

	public void Expired(int id)
	{
		expiredID.Add(id);
	}

	public bool IsExpired(int id)
	{
		if (expiredID.Contains(id))
		{
			return true;
		}
		return false;
	}

	public void dispose()
	{
		onTween = false;
		onOpen = 0;
		currentOpenMail = null;
	}
}
