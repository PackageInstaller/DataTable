using Azur.Gameplay.Core.Play;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudPetSatietyComponent : HudSubBaseComponent
{
	public Image satiety;

	public LGraphicGroup groupColor;

	public Transform rootTransform;

	private Color _color = Color.white;

	private PetSatietyToken m_petSatietyToken;

	private int m_DelayHideTimerId;

	public override void Reset2Cache()
	{
		base.Reset2Cache();
	}

	public override void Init(HudSysView view)
	{
		base.Init(view);
		m_petSatietyToken = view.userToken as PetSatietyToken;
	}

	public override void Refresh()
	{
		int value = (int)m_petSatietyToken.satiety;
		int maxValue = 100;
		OnExecute(value, maxValue);
	}

	public void RefreshSatiety(bool isShow, int value, int maxValue)
	{
		m_View.SetVisible(isShow);
		if (isShow)
		{
			rootTransform.localScale = Vector3.one;
			float num = (float)value / (float)maxValue;
			string text = "#FFFFFF";
			satiety.fillAmount = num;
			if ((double)num <= 0.3 && (double)num > 0.1)
			{
				text = "#FFD65B";
			}
			else
			{
				text = ((!((double)num <= 0.1)) ? "#96F9FF" : "#FF7E6B");
			}
			ColorUtility.TryParseHtmlString(text, out _color);
			groupColor.color = _color;
		}
	}

	public void OnExecute(int value, int maxValue)
	{
		m_View.SetVisible(visible: true);
		rootTransform.localScale = Vector3.one;
		float num = (float)value / (float)maxValue;
		string text = "#FFFFFF";
		satiety.fillAmount = num;
		if ((double)num <= 0.3 && (double)num > 0.1)
		{
			text = "#FFD65B";
		}
		else
		{
			text = ((!((double)num <= 0.1)) ? "#96F9FF" : "#FF7E6B");
		}
		ColorUtility.TryParseHtmlString(text, out _color);
		groupColor.color = _color;
		TimerMgr.instance.Stop(m_DelayHideTimerId);
		m_DelayHideTimerId = TimerMgr.instance.Once((float d) =>
		{
			m_View.SetVisible(visible: false);
			TimerMgr.instance.Stop(m_DelayHideTimerId);
			m_DelayHideTimerId = 0;
			if (AzurWorld.HomeMgr.isInHome)
			{
				AzurWorld.HomeMgr.HudModule.OnUnRegisterHud(m_View.Uuid);
			}
		}, 2f);
	}
}
