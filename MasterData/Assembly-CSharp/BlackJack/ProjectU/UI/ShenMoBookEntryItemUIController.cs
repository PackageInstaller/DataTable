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

	public void Init(ConfigDataTianDiCollectGodDemonStoryInfo p1)
	{
		if (p1 != null)
		{
			m_sectionName.SetTextSafely(p1.SectionName);
			m_chapterName.SetTextSafely(p1.ChapterName);
			m_chapterName2.SetTextSafely(p1.ChapterName);
			m_unrealSettingInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p1.ID);
			bool flag = GameStaticVar.gamePlayer._0024xaD(GameFunctionType.GameFunctionType_TianDiCollect, m_unrealSettingInfo.ID);
			m_rdComp._0024OPb(0, m_unrealSettingInfo.ID);
			m_rdComp._0024nPb();
			string p2 = Singleton<RedPointSystem>.Instance._0024ZPb(RedPointSystem.E_UIList.E_MAIN_TianDiJi_ShenMoBook_Chapter, m_unrealSettingInfo.ID);
			Singleton<RedPointSystem>.Instance._0024WPb(p2, (!flag) ? 1 : 0);
		}
	}

	private void OnItemClick()
	{
		ActionOnItemClick?.Invoke(m_unrealSettingInfo.ID);
	}

	public override void SetSelectState(bool p1)
	{
		m_itemState.SetToUIStateExtra(p1 ? "Light" : "Normal");
	}
}
