using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.UI;

public class UIPop_TalentActive : UIBase
{
	public UILabel uiLabel_title;

	public UILabel uiLabel_name;

	public UILabel uiLabel_levelFrom;

	public UILabel uiLabel_levelTo;

	public UILabel uiLabel_detail;

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_TalentUpgrade_RefreshData>(CallBack_RefreshData);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_TalentUpgrade_RefreshData>(CallBack_RefreshData);
	}

	private void CallBack_RefreshData(TalentNode nodeData, int levelFrom, int levelTo)
	{
		if (nodeData != null)
		{
			if (levelTo > 1)
			{
				uiLabel_title.text = Localization.Get("UI_successLv");
			}
			else
			{
				uiLabel_title.text = Localization.Get("UI_Talent_AcitveSuccess");
			}
			uiLabel_levelFrom.text = levelFrom.ToString();
			uiLabel_levelTo.text = levelTo.ToString();
			uiLabel_name.text = nodeData.Data.name;
			uiLabel_detail.text = nodeData.Data.desc;
		}
	}
}
