using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class YunShanMapItemUIController : UIControllerBase
{
	protected YunShanBigMapAreaPointParam m_param;

	protected int m_areaId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./PosPoint", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	public int AreaId => m_areaId;

	public RectTransform RectTransform => gameObject.GetComponent<RectTransform>();

	public event Action<YunShanMapItemUIController> EventOnClick;

	public virtual void Init(YunShanBigMapAreaPointParam _1)
	{
		m_param = _1;
		m_areaId = m_param.AreaId;
		EventOnClick = null;
		if (m_button != null)
		{
			m_button.OnClick.AddListener(OnButtonClick);
		}
	}

	public virtual void UpdateItem(int _1)
	{
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(m_areaId);
		if (configDataYunShanAreaInfo != null)
		{
			m_stateCtrl.SetToUIStateExtra(GameStaticVar.gamePlayer._0024OFe(m_areaId) ? "Normal" : "Lock");
			m_selectStateCtrl.SetToUIStateExtra((m_areaId == _1) ? "Live" : "Empty");
			if (configDataYunShanAreaInfo.Type == YunShanAreaType.YunShanAreaType_Repeat)
			{
				gameObject.SetActiveSafely(GameStaticVar.gamePlayer._0024OFe(m_areaId));
			}
		}
	}

	private void OnButtonClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}
}
