using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HallRestUIItemController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	public SouShenDayPeriod SouShenDayPeriod { get; private set; }

	public event Action<SouShenDayPeriod> EventOnClick;

	public void ShowItem(SouShenDayPeriod _1)
	{
		SouShenDayPeriod = _1;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClickCb);
	}

	private void OnClickCb()
	{
		if (EventOnClick != null)
		{
			EventOnClick(SouShenDayPeriod);
		}
	}
}
