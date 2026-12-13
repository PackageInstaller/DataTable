using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CelebrifyStoryEndingsItemUICtrl : UIControllerBase
{
	private int m_endingsId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollCtrl;

	[AutoBind("./TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./TextGroup/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./NumGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./TitleGroup/", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_nameUIState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lockUIState;

	public int ItemIndex => m_scrollCtrl.m_itemIndex;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public virtual void Init()
	{
		m_scrollCtrl.Init(this, _1: false);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemBaseUIController scrollCtrl = m_scrollCtrl;
		scrollCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollCtrl.EventOnUIItemNeedFill, _1);
	}

	public void UpdateItem(int _1, int _1)
	{
		if (_1 > 0)
		{
			m_lockUIState.SetToUIStateExtra("Normal");
			m_numText.SetTextSafely(_1);
			m_endingsId = _1;
			ConfigDataCelebrifyStoryEndInfo configDataCelebrifyStoryEndInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEndInfo(_1);
			if (configDataCelebrifyStoryEndInfo == null)
			{
				Debug.LogError("CelebrifyStoryOriginInfo Error ID：" + _1);
				return;
			}
			m_descText.SetTextSafely(configDataCelebrifyStoryEndInfo.EndDesc);
			m_titleText.SetTextSafely(configDataCelebrifyStoryEndInfo.EndName);
			m_nameUIState.SetToUIStateExtra(UIUtility.GetRarityStateName(configDataCelebrifyStoryEndInfo.Rarity));
		}
		else
		{
			m_lockUIState.SetToUIStateExtra("Locked");
		}
	}
}
