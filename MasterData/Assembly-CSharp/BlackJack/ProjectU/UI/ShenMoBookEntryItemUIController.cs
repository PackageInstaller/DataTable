using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ShenMoBookEntryItemUIController : RollScrollItem
{
	public Action<int> ActionOnItemClick;

	private ConfigDataUnrealSeaSetting m_unrealSettingInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_rdComp;

	[AutoBind("./TextGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sectionName;

	[AutoBind("./TextGroup/ValueText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterName;

	[AutoBind("./TextGroup/ValueText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterName2;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.AddClickListener(OnItemClick);
	}

	public void Init(ConfigDataTianDiCollectGodDemonStoryInfo _1)
	{
		if (_1 != null)
		{
			m_sectionName.SetTextSafely(_1.SectionName);
			m_chapterName.SetTextSafely(_1.ChapterName);
			m_chapterName2.SetTextSafely(_1.ChapterName);
			m_unrealSettingInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1.ID);
			bool flag = GameStaticVar.gamePlayer._0024vzd(GameFunctionType.GameFunctionType_TianDiCollect, m_unrealSettingInfo.ID);
			m_rdComp._0024hpb(0, m_unrealSettingInfo.ID);
			m_rdComp._0024Fpb();
			string text = Singleton<RedPointSystem>.Instance._0024spb(RedPointSystem.E_UIList.E_MAIN_TianDiJi_ShenMoBook_Chapter, m_unrealSettingInfo.ID);
			Singleton<RedPointSystem>.Instance._0024ppb(text, (!flag) ? 1 : 0);
		}
	}

	private void OnItemClick()
	{
		ActionOnItemClick?.Invoke(m_unrealSettingInfo.ID);
	}

	public override void SetSelectState(bool _1)
	{
		m_itemState.SetToUIStateExtra(_1 ? "Light" : "Normal");
	}
}
