using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class YunShanReviewMapItemUIController : UIControllerBase
{
	private int m_areaId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./PlayButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_pvButton;

	private bool IsLock
	{
		get
		{
			ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(m_areaId);
			if (configDataYunShanAreaInfo != null)
			{
				return !YunShanBigMapUIUtil.HasAreaAnyEventPass(configDataYunShanAreaInfo.EntryId, m_areaId);
			}
			return true;
		}
	}

	private bool HasPv
	{
		get
		{
			ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(m_areaId);
			ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataYunShanAreaInfo.CutInVideoID);
			ConfigDataCutInVideo configDataCutInVideo2 = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataYunShanAreaInfo.OutVideoID);
			if (configDataCutInVideo == null && configDataCutInVideo2 == null)
			{
				return false;
			}
			if (YunShanBigMapUIUtil.HasAreaAnyEventPass(YunShanBigMapUIUtil.GetCurActivityEntryId(), m_areaId) && configDataCutInVideo != null)
			{
				return true;
			}
			if (YunShanBigMapUIUtil.IsAreaAllMainEventPass(m_areaId) && configDataCutInVideo2 != null)
			{
				return true;
			}
			return false;
		}
	}

	public event Action<int> EventOnAreaButtonClick;

	public event Action<int> EventOnPVButtonClick;

	public void Init(int _1)
	{
		m_areaId = _1;
		m_button.OnClick.RemoveListener(OnAreaButtonClick);
		m_button.OnClick.AddListener(OnAreaButtonClick);
		if (m_pvButton != null)
		{
			m_pvButton.OnClick.RemoveListener(OnPVButtonClick);
			m_pvButton.OnClick.AddListener(OnPVButtonClick);
		}
	}

	public void UpdateItem(int _1)
	{
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (IsLock)
		{
			text = "Lock";
		}
		else
		{
			text = ((_1 == m_areaId) ? "Activate" : "Inactivate");
		}
		stateCtrl.SetToUIStateExtra(text);
		if (m_pvButton != null)
		{
			m_pvButton.SetActiveSafely(HasPv);
		}
	}

	private void OnAreaButtonClick()
	{
		if (EventOnAreaButtonClick != null)
		{
			EventOnAreaButtonClick(m_areaId);
		}
	}

	private void OnPVButtonClick()
	{
		if (EventOnPVButtonClick != null)
		{
			EventOnPVButtonClick(m_areaId);
		}
	}
}
