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
		m_scrollCtrl.Init(this, p2: false);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemBaseUIController scrollCtrl = m_scrollCtrl;
		scrollCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollCtrl.EventOnUIItemNeedFill, p1);
	}

	public void UpdateItem(int p1, int p2)
	{
		if (p2 > 0)
		{
			m_lockUIState.SetToUIStateExtra("Normal");
			m_numText.SetTextSafely(p2);
			m_endingsId = p1;
			ConfigDataCelebrifyStoryEndInfo configDataCelebrifyStoryEndInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEndInfo(p1);
			if (configDataCelebrifyStoryEndInfo == null)
			{
				Debug.LogError("CelebrifyStoryOriginInfo Error ID：" + p1);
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
