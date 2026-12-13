using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardPackItemUICtrl : UIControllerBase
{
	public Action<int> ActionOnCardPackClick;

	private ConfigDataSouShenSelectCardPoolInfo m_cardPoolConf;

	private bool m_isSelected;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cardPackBtn;

	[AutoBind("./SelectState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectState;

	[AutoBind("./TagGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardPackName;

	[AutoBind("./ItemGroup/CardDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_cardPackImg;

	[AutoBind("./ItemGroup/TimeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_timeGroup;

	[AutoBind("./ItemGroup/TimeGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_remainTime;

	public bool Select
	{
		get
		{
			return m_isSelected;
		}
		set
		{
			m_isSelected = value;
			m_selectState.SetToUIStateExtra(m_isSelected ? "Select" : "UnSelect");
		}
	}

	public int CardPoolId => m_cardPoolConf.ID;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cardPackBtn.AddClickListener(() =>
		{
			if (ActionOnCardPackClick != null)
			{
				ActionOnCardPackClick(m_cardPoolConf.ID);
			}
		});
	}

	public void FillInfo(ConfigDataSouShenSelectCardPoolInfo _1, bool _1 = false, ILBOperationalActivityBase _1 = null)
	{
		m_cardPoolConf = _1;
		m_cardPackName.SetTextSafely(_1.Name);
		m_timeGroup.SetActiveSafely(_1 != null);
		if (_1 != null)
		{
			DateTime dateTime = _1._0024gCe();
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			int num = (int)(dateTime - currServerTime).TotalDays;
			m_remainTime.SetTextSafely(num);
		}
		m_cardPackImg.SetSpriteSafely(AssetUtility.GetSprite(_1.CardPoolIcon));
		Select = _1;
	}
}
