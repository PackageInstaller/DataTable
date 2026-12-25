using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GodDemonHunLianSlotCharUIController : UIControllerBase
{
	public Action<int> EventOnSlotClick;

	private int m_slotId;

	private bool m_isLock;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickBtn;

	[AutoBind("./PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyImage;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImg;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./Loecked/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockTxt;

	protected override void OnBindFiledsCompleted()
	{
		m_clickBtn.onClick.AddListener(OnClick);
		m_lockTxt.text = string.Empty;
	}

	public void UpdateView(StaticActor p1, int p2, StaticActor p3 = null, bool p4 = false)
	{
		m_slotId = p2;
		m_isLock = p4;
		string text = ((p4 || p3 == null) ? "Empty" : "Normal");
		ConfigDataCharGodDemonLinkSlotInfo configDataCharGodDemonLinkSlotInfo = ConfigDataLoader.Instance.GetConfigDataCharGodDemonLinkSlotInfo(p2);
		if (configDataCharGodDemonLinkSlotInfo != null && !p4 && p1 != null)
		{
			m_isLock = !GodDemonUIUtil.IsSlotUnlock(p1, p2);
			text = (m_isLock ? "Locked" : text);
			if (m_isLock && string.IsNullOrEmpty(m_lockTxt.text))
			{
				m_lockTxt.text = string.Format(StringTableId.StringTableId_GodDemonUnlock.GetString(), configDataCharGodDemonLinkSlotInfo.UnLockStar);
			}
		}
		m_stateCtrl.SetToUIStateExtra(text);
		if (p3 != null)
		{
			m_propertyImage.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertySignPath(p3._0024XgC()));
			int p5 = p3?._0024JJC() ?? 0;
			m_heroImg.sprite = AssetUtility.GetSprite(p3._0024Qmd().GetCharacterCircleHeadIconPath(p5));
			UIUtility.SetCircleRarityImgByCharId(p3._0024IJC(), p3._0024aGC(), m_qualityImg);
		}
	}

	private void OnClick()
	{
		if (!m_isLock && EventOnSlotClick != null)
		{
			EventOnSlotClick(m_slotId);
		}
	}
}
