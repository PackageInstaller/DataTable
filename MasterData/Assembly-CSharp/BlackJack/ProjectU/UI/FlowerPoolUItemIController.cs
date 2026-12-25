using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlowerPoolUItemIController : UIControllerBase
{
	private FlowerPoolHomeBuilding m_homeBuilding;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./SelectedState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectedState;

	[AutoBind("./Rot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rotUICtrl;

	[AutoBind("./Rot/Item/UP/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Rot/TimeGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./Rot/TimeGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./Rot/SelectedImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectedImage;

	[AutoBind("./Rot/Item/UP/ImageSlider", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageSlider;

	[AutoBind("./Rot", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_redCmp;

	public ConfigDataFlowerPoolNodeInfo NodeInfoConf { get; private set; }

	public event Action<FlowerPoolUItemIController> EventOnClick;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowItem(ConfigDataFlowerPoolNodeInfo p1)
	{
		NodeInfoConf = p1;
		m_homeBuilding = GameStaticVar.gamePlayer._0024bce<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		List<int> list = m_homeBuilding.GetAllUnlockedNodeIds().ToList();
		int processingUnlockNode = m_homeBuilding.ProcessingUnlockNode;
		int p2;
		if (list.Contains(p1.ID))
		{
			m_panelState.SetToUIStateExtra("Blossomed");
		}
		else if (p1.ID == processingUnlockNode)
		{
			m_panelState.SetToUIStateExtra("Blossoming");
			ShowTick();
		}
		else if (GameStaticVar.gamePlayer._0024cQD(NodeInfoConf.ConditionInfos, out p2))
		{
			m_panelState.SetToUIStateExtra("CanBlossomy");
		}
		else
		{
			m_panelState.SetToUIStateExtra("Lock");
		}
		if (!string.IsNullOrEmpty(NodeInfoConf.Icon))
		{
			m_iconImage.sprite = AssetUtility.GetSprite(NodeInfoConf.Icon);
		}
		int num = p1.ID % 4 + 1;
		m_rotUICtrl.SetToUIStateExtra(num.ToString());
		UpdateRedPoint();
	}

	public void SetSelect(bool p1)
	{
		m_selectedState.SetToUIStateExtra(p1 ? "Selected" : "Normal");
	}

	public void SetSelectIng()
	{
		m_selectedState.SetToUIStateExtra("Selecting");
	}

	public void ShowTick()
	{
		if (m_homeBuilding != null && NodeInfoConf.ID == m_homeBuilding.ProcessingUnlockNode)
		{
			TimeSpan timeSpan = m_homeBuilding.ProcessingUnlockNodeEndTime - GameStaticVar.playerContext.GetCurrServerTime();
			timeSpan = ((timeSpan > TimeSpan.Zero) ? timeSpan : TimeSpan.Zero);
			m_timeText.text = UIUtility.TimeSpanToStringDay2(timeSpan);
			m_imageSlider.SetActiveSafely(p2: true);
			float num = (float)timeSpan.TotalSeconds / (float)NodeInfoConf.NeedTime;
			m_imageSlider.fillAmount = 1f - num;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnFlowerCb);
	}

	private void OnFlowerCb()
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}

	private void UpdateRedPoint()
	{
		m_redCmp._0024oPb(0, NodeInfoConf.ID.ToString());
		m_redCmp._0024nPb();
	}
}
