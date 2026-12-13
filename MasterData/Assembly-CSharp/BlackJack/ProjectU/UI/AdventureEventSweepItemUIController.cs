using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AdventureEventSweepItemUIController : AdventureEventItemUICtrl
{
	public Action<ConfigDataWayPointEventInfo> EventOnItemClicked;

	[AutoBind("./BGImages/BGImages/SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_selectImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void SetSelected(bool _1)
	{
		m_selectImage.SetActiveSafely(_1);
	}
}
