using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MiniFishGameEntrancePoolItemUIController : UIControllerBase
{
	private int m_poolId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./LogoImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./TopScoreGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_topScoreTxt;

	[AutoBind("./PurposeGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelScoreTxt;

	[AutoBind("./LockGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockTimeTxt;

	public event Action<int> EventOnLevelBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.OnClick.AddListener(OnBtnClick);
	}

	public void UpdateView(int _1)
	{
		m_poolId = _1;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataFishLevelInfo configDataFishLevelInfo = ConfigDataLoader.Instance.GetConfigDataFishLevelInfo(m_poolId);
		if (configDataFishLevelInfo != null)
		{
			m_levelScoreTxt.text = configDataFishLevelInfo.AimScore.ToString();
		}
		if (projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			bool flag = projectUPlayerContext.GamePlayer._0024Wwd(_1);
			int num = projectUPlayerContext.GamePlayer._0024wwd(_1);
			int _2 = 0;
			bool flag2 = projectUPlayerContext.GamePlayer._0024auD(_1, 0, EnumerableEmptyRefs.EmptyListInts, out _2);
			bool flag3 = configDataFishLevelInfo != null && projectUPlayerContext.GetCurrServerTime() < configDataFishLevelInfo.OpenTime;
			m_topScoreTxt.text = num.ToString();
			string text;
			if (flag)
			{
				text = "Clear";
			}
			else
			{
				text = ((!flag2) ? "Lock" : "Normal");
			}
			m_stateCtrl.SetToUIStateExtra(text);
			m_lockTimeTxt.transform.parent.SetActiveSafely(flag3);
			if (flag3)
			{
				m_lockTimeTxt.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ChasmTimeUnlock), UIUtility.TimeSpanToString(configDataFishLevelInfo.OpenTime - projectUPlayerContext.GetCurrServerTime(), true));
			}
			m_nameTxt.text = ConfigDataUtils._0024MGb(configDataFishLevelInfo.NameStrKey);
			m_icon.sprite = AssetUtility.GetSprite(configDataFishLevelInfo.ICON);
		}
	}

	private void OnBtnClick()
	{
		if (EventOnLevelBtnClick != null)
		{
			EventOnLevelBtnClick(m_poolId);
		}
	}
}
