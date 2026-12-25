using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CelebrifyStoryOriginItemUICtrl : UIControllerBase
{
	public bool m_selectState;

	public bool m_lockState = true;

	public int m_Id;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rarityStateCtrl;

	[AutoBind("./TitText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_selectBtn;

	public event Action<UIControllerBase> EventOnOriginSelectBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init()
	{
		m_selectBtn.onClick.AddListener(OnOriginBtnClick);
	}

	public void UpdateItem(int p1, bool p2)
	{
		m_Id = p1;
		ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryOriginInfo(p1);
		if (configDataCelebrifyStoryOriginInfo == null)
		{
			Debug.LogError("CelebrifyStoryOriginInfo not exist ID:", p1);
			return;
		}
		m_titleText.SetTextSafely(configDataCelebrifyStoryOriginInfo.OriginName);
		m_descText.SetTextSafely(configDataCelebrifyStoryOriginInfo.OriginDesc);
		Rarity p3 = ((configDataCelebrifyStoryOriginInfo.Rarity > Rarity.Rarity_R) ? configDataCelebrifyStoryOriginInfo.Rarity : Rarity.Rarity_R);
		m_rarityStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName(p3));
		SetSelectState(p2);
		SetLockState(m_lockState);
	}

	public void SetSelectState(bool p1)
	{
		if (m_selectState != p1)
		{
			m_selectState = p1;
			m_stateCtrl.SetToUIStateExtra(m_selectState ? "Select" : "Normal");
		}
	}

	public void SetLockState(bool p1)
	{
		m_lockState = p1;
		if (m_lockState)
		{
			m_stateCtrl.SetToUIStateExtra(m_selectState ? "Select" : "Normal");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Gray");
		}
	}

	public void ResetOriginItem()
	{
		m_selectState = false;
		m_lockState = true;
		m_stateCtrl.SetToUIStateExtra("Normal");
	}

	private void OnOriginBtnClick()
	{
		if (EventOnOriginSelectBtnClick != null)
		{
			EventOnOriginSelectBtnClick(this);
		}
	}
}
