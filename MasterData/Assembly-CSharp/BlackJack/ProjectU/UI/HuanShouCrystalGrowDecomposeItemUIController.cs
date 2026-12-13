using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalGrowDecomposeItemUIController : UIControllerBase
{
	public UITask uiTask;

	private ItemInfo m_itemInfo;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImg;

	[AutoBind("./Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numTxt;

	public event Action<ItemInfo> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_itemBtn", OnItemBtnClick);
	}

	public override void Clear()
	{
		base.Clear();
		uiTask = null;
		EventOnClick = null;
		m_itemInfo = null;
	}

	public void Refresh(ItemInfo _1)
	{
		m_itemInfo = _1;
		m_rootStateCtrl.SetToUIStateExtra("Normal");
		RefreshItem();
	}

	public void PlayDecomposeAnim(Action _1 = null)
	{
		if (uiTask != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, "LevelUp", false, true);
			CommonUIStateEffectProcess commonUIStateEffectProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
			uiTask.PlayUIProcess(commonUIStateEffectProcess, _1: true, delegate
			{
				if (_1 != null)
				{
					_1();
				}
			});
			return;
		}
		m_rootStateCtrl.SetToUIStateExtra("LevelUp", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void RefreshItem()
	{
		if (m_itemInfo != null)
		{
			m_iconImg.SetSpriteSafely(UIUtility.GetItemIcon(m_itemInfo.ItemId, m_itemInfo.ItemType));
			m_numTxt.text = m_itemInfo.Count.ToString();
		}
		else
		{
			m_iconImg.SetSpriteSafely(null);
			m_numTxt.text = "0";
		}
	}

	private void OnItemBtnClick(UIControllerBase _1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_itemInfo);
		}
	}
}
