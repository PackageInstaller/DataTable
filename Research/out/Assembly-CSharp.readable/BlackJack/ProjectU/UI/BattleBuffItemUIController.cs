using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleBuffItemUIController : UIControllerBase
{
	private enum EWidget
	{
		BuffBg,
		BuffIcon,
		LeftTime,
		BuffNum,
		BuffLine
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObjectInventory m_inventory;

	private CommonUIStateController m_buffBG;

	private CommonUIStateController m_buffLine;

	private Image m_buffIcon;

	private Text m_leftText;

	private Text m_buffNum;

	private int m_maxLeft;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_buffBG = m_inventory.GetComponent<CommonUIStateController>(0);
		m_buffIcon = m_inventory.GetComponent<Image>(1);
		m_leftText = m_inventory.GetComponent<Text>(2);
		m_buffNum = m_inventory.GetComponent<Text>(3);
		m_buffLine = m_inventory.GetComponent<CommonUIStateController>(4);
	}

	public void SetInfo(Buf p1)
	{
		if (p1 == null)
		{
			return;
		}
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p1.BufId);
		if (configDataActorBufInfo == null)
		{
			return;
		}
		Sprite resource = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataActorBufInfo.Icon);
		m_buffIcon.sprite = resource;
		m_maxLeft = configDataActorBufInfo.LifeTime;
		if (configDataActorBufInfo.IconBackgroundType == IconBackgroundType.IconBackgroundType_Good)
		{
			m_buffBG.SetToUIStateExtra("Blue");
			if (m_buffLine != null)
			{
				m_buffLine.SetToUIStateExtra("Blue");
			}
		}
		else if (configDataActorBufInfo.IconBackgroundType == IconBackgroundType.IconBackgroundType_Bad)
		{
			m_buffBG.SetToUIStateExtra("Red");
			if (m_buffLine != null)
			{
				m_buffLine.SetToUIStateExtra("Red");
			}
		}
		else if (configDataActorBufInfo.IconBackgroundType == IconBackgroundType.IconBackgroundType_Other || configDataActorBufInfo.IconBackgroundType == IconBackgroundType.IconBackgroundType_Special)
		{
			m_buffBG.SetToUIStateExtra("Other");
			if (m_buffLine != null)
			{
				m_buffLine.SetToUIStateExtra("Other");
			}
		}
		else
		{
			m_buffBG.SetToUIStateExtra("Green");
			if (m_buffLine != null)
			{
				m_buffLine.SetToUIStateExtra("Green");
			}
		}
		bool flag = configDataActorBufInfo.OtherBuffFlag || (!configDataActorBufInfo.OtherBuffFlag && configDataActorBufInfo.CanBeDispersed && (configDataActorBufInfo.Categories.ContainsForBufCategory(BufCategory.BufCategory_Enhance) || configDataActorBufInfo.Categories.ContainsForBufCategory(BufCategory.BufCategory_Weak)));
		m_buffLine.SetActiveSafely(!flag);
		SetLeft(p1.LifeTime);
		m_buffNum.text = ((p1.Level <= 1) ? "" : p1.Level.ToString());
	}

	public void UpdateBuffUIState(bool p1)
	{
		CommonUIStateController component = GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component.SetToUIStateExtra(p1 ? "Normal" : "Gray", p2: false, p3: false);
		}
	}

	private void SetLeft(int p1)
	{
		m_leftText.text = (BattleUtility.IsBuffLifeTimeInfinite(m_maxLeft) ? string.Empty : p1.ToString());
	}
}
